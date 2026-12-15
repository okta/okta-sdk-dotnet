# Okta.Sdk.Model.UserFactorTokenHardware

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Created** | **DateTimeOffset** | Timestamp when the factor was enrolled | [optional] [readonly] 
**FactorType** | [**UserFactorType**](UserFactorType.md) |  | [optional] 
**Id** | **string** | ID of the factor | [optional] [readonly] 
**LastUpdated** | **DateTimeOffset** | Timestamp when the factor was last updated | [optional] [readonly] 
**Status** | [**UserFactorStatus**](UserFactorStatus.md) |  | [optional] 
**VendorName** | **string** | Name of the factor vendor. This is usually the same as the provider except for On-Prem MFA, which depends on admin settings. | [optional] [readonly] 
**Embedded** | **Dictionary&lt;string, Object&gt;** |  | [optional] [readonly] 
**Links** | [**UserFactorLinks**](UserFactorLinks.md) |  | [optional] 
**Profile** | [**UserFactorTokenProfile**](UserFactorTokenProfile.md) |  | [optional] 
**Provider** | **string** |  | [optional] 
**Verify** | [**UserFactorTokenHardwareAllOfVerify**](UserFactorTokenHardwareAllOfVerify.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

