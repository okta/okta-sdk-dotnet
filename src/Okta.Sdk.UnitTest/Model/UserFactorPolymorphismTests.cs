// <copyright file="UserFactorPolymorphismTests.cs" company="Okta, Inc">
// Copyright (c) 2014-present Okta, Inc. All rights reserved.
// Licensed under the Apache 2.0 license. See the LICENSE file in the project root for full license information.
// </copyright>

using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Okta.Sdk.Model;
using Xunit;

namespace Okta.Sdk.UnitTest.Model
{
    /// <summary>
    /// Regression tests: FactorType, Provider and Profile must be readable through a
    /// base <see cref="UserFactor"/> reference (as returned by ListFactors), not only after casting
    /// to the concrete subtype.
    /// </summary>
    public class UserFactorPolymorphismTests
    {
        private const string ListFactorsJson = @"[
            { ""id"": ""emf1"", ""factorType"": ""email"", ""provider"": ""OKTA"", ""status"": ""ACTIVE"",
              ""profile"": { ""email"": ""z.cool@example.com"" } },
            { ""id"": ""uft1"", ""factorType"": ""token:software:totp"", ""provider"": ""GOOGLE"", ""status"": ""ACTIVE"",
              ""profile"": { ""credentialId"": ""dade.murphy@example.com"" } },
            { ""id"": ""fwf1"", ""factorType"": ""webauthn"", ""provider"": ""FIDO"", ""status"": ""ACTIVE"",
              ""profile"": { ""credentialId"": ""l3Br0n-7H3g047NqESqJynFtIgf3Ix9OfaRoNwLoloso99Xl2zS_O7EXUkmPeAIzTVtEL4dYjicJWBz7NpqhGA"", ""authenticatorName"": ""MacBook Touch ID"" } },
            { ""id"": ""sms1"", ""factorType"": ""sms"", ""provider"": ""OKTA"", ""status"": ""ACTIVE"",
              ""profile"": { ""phoneNumber"": ""+15555551234"" } },
            { ""id"": ""opf1"", ""factorType"": ""push"", ""provider"": ""OKTA"", ""status"": ""ACTIVE"",
              ""profile"": { ""name"": ""My Phone"", ""platform"": ""IOS"" } },
            { ""id"": ""ufs1"", ""factorType"": ""question"", ""provider"": ""OKTA"", ""status"": ""ACTIVE"",
              ""profile"": { ""question"": ""disliked_food"", ""questionText"": ""What is the food you least liked as a child?"" } },
            { ""id"": ""clf1"", ""factorType"": ""call"", ""provider"": ""OKTA"", ""status"": ""ACTIVE"",
              ""profile"": { ""phoneNumber"": ""+15555551234"" } },
            { ""id"": ""u2f1"", ""factorType"": ""u2f"", ""provider"": ""FIDO"", ""status"": ""ACTIVE"",
              ""profile"": { ""credentialId"": ""abc"" } }
        ]";

        private static List<UserFactor> Deserialize() =>
            JsonConvert.DeserializeObject<List<UserFactor>>(ListFactorsJson);

        [Fact]
        public void ListFactors_ShouldDeserializeToConcreteSubtypes()
        {
            var factors = Deserialize();

            factors.Select(f => f.GetType()).Should().Equal(
                typeof(UserFactorEmail), typeof(UserFactorTokenSoftwareTOTP), typeof(UserFactorWebAuthn),
                typeof(UserFactorSMS), typeof(UserFactorPush), typeof(UserFactorSecurityQuestion),
                typeof(UserFactorCall), typeof(UserFactorU2F));
        }

        [Theory]
        [InlineData(0, "email", "OKTA")]
        [InlineData(1, "token:software:totp", "GOOGLE")]
        [InlineData(2, "webauthn", "FIDO")]
        [InlineData(3, "sms", "OKTA")]
        [InlineData(4, "push", "OKTA")]
        [InlineData(5, "question", "OKTA")]
        [InlineData(6, "call", "OKTA")]
        [InlineData(7, "u2f", "FIDO")]
        public void BaseReference_ShouldExposeFactorTypeProviderAndProfile(int index, string factorType, string provider)
        {
            UserFactor factor = Deserialize()[index];

            factor.FactorType.Should().NotBeNull();
            factor.FactorType.Value.Should().Be(factorType);
            factor.Provider.Should().Be(provider);
            factor.Profile.Should().NotBeNull();
        }

        [Fact]
        public void BaseAndSubtypeViews_ShouldBeConsistent()
        {
            var factors = Deserialize();

            var email = (UserFactorEmail)factors[0];
            email.Provider.Should().Be(UserFactorEmail.ProviderEnum.OKTA);
            email.Profile.Email.Should().Be("z.cool@example.com");
            ((UserFactor)email).Profile.Should().BeSameAs(email.Profile);

            var totp = (UserFactorTokenSoftwareTOTP)factors[1];
            totp.Provider.Value.Should().Be("GOOGLE");
            totp.Profile.CredentialId.Should().Be("dade.murphy@example.com");

            var webAuthn = (UserFactorWebAuthn)factors[2];
            webAuthn.Provider.Should().Be(UserFactorWebAuthn.ProviderEnum.FIDO);
            webAuthn.Profile.AuthenticatorName.Should().Be("MacBook Touch ID");
            ((UserFactor)webAuthn).Profile.Should().BeOfType<UserFactorWebAuthnProfile>();
        }

        [Fact]
        public void SettingSubtypeProperties_ShouldBeVisibleOnBaseAndSerializeOnce()
        {
            var factor = new UserFactorEmail
            {
                FactorType = UserFactorType.Email,
                Provider = UserFactorEmail.ProviderEnum.OKTA,
                Profile = new UserFactorEmailProfile { Email = "a@example.com" },
            };

            UserFactor baseRef = factor;
            baseRef.Provider.Should().Be("OKTA");
            baseRef.Profile.Should().BeSameAs(factor.Profile);

            var json = JObject.Parse(JsonConvert.SerializeObject(factor));
            json["factorType"].Value<string>().Should().Be("email");
            json["provider"].Value<string>().Should().Be("OKTA");
            json["profile"]["email"].Value<string>().Should().Be("a@example.com");
        }

        [Fact]
        public void SettingBaseProperties_ShouldBeVisibleOnSubtype()
        {
            var factor = new UserFactorWebAuthn();
            UserFactor baseRef = factor;

            baseRef.Provider = "FIDO";
            baseRef.Profile = new UserFactorWebAuthnProfile { AuthenticatorName = "YubiKey" };

            factor.Provider.Should().Be(UserFactorWebAuthn.ProviderEnum.FIDO);
            factor.Profile.AuthenticatorName.Should().Be("YubiKey");
        }

        [Fact]
        public void SubtypeFactorType_ShouldStayObjectTypedForBinaryCompatibility()
        {
            typeof(UserFactorEmail).GetProperty(nameof(UserFactorEmail.FactorType), typeof(object))
                .Should().NotBeNull("the subtype FactorType property shipped as Object in 10.x");
        }

        [Fact]
        public void SubtypeFactorType_ShouldReadThroughToBase()
        {
            var email = (UserFactorEmail)Deserialize()[0];
            UserFactor baseRef = email;

            email.FactorType.Should().BeSameAs(baseRef.FactorType);
            email.FactorType.Should().Be(UserFactorType.Email);
        }

        [Theory]
        [InlineData("email")]
        [InlineData(null)]
        public void SettingSubtypeFactorTypeFromString_ShouldUpdateBase(string value)
        {
            var email = new UserFactorEmail();
            UserFactor baseRef = email;

            email.FactorType = value;

            if (value == null)
            {
                baseRef.FactorType.Should().BeNull();
            }
            else
            {
                baseRef.FactorType.Should().Be(UserFactorType.Email);
            }
        }

        [Fact]
        public void SettingBaseFactorType_ShouldBeVisibleOnSubtype()
        {
            var totp = new UserFactorTokenSoftwareTOTP();
            ((UserFactor)totp).FactorType = UserFactorType.Tokensoftwaretotp;

            totp.FactorType.Should().Be(UserFactorType.Tokensoftwaretotp);
        }

        [Fact]
        public void SubtypeProfile_ShouldConvertRawBaseProfileOnceAndKeepMutations()
        {
            var email = new UserFactorEmail();
            ((UserFactor)email).Profile = JObject.Parse(@"{ ""email"": ""raw@example.com"" }");

            var first = email.Profile;
            first.Email.Should().Be("raw@example.com");
            email.Profile.Should().BeSameAs(first);

            first.Email = "changed@example.com";
            email.Profile.Email.Should().Be("changed@example.com");
        }
    }
}
