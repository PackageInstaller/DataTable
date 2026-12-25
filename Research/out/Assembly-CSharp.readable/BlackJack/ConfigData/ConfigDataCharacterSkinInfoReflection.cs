using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterSkinInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterSkinInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhQ2hhcmFjdGVyU2tpbkluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvIs8EChtDb25maWdEYXRhQ2hhcmFjdGVyU2tpbkluZm8S\r\n            CgoCSUQYAiABKAUSEwoLSXNGb3JjZVNob3cYAyABKAgSOgoNRm9yY2VTaG93\r\n            Q29uZBgEIAMoCzIjLkJsYWNrSmFjay5Db25maWdEYXRhLkNvbmRpdGlvbklu\r\n            Zm8SFgoOSXNBc3NldFJlcGxhY2UYBSABKAgSDAoESWNvbhgGIAEoCRIPCgdJ\r\n            Y29uTkhYGAcgASgJEg8KB09wZW5HTVQYCCABKAkSEwoLSGVhZFJlc1BhdGgY\r\n            CSABKAkSDQoFRnJhbWUYCiABKAUSFwoPSGVhZFNpZ25SZXNQYXRoGAsgASgJ\r\n            EhUKDUhlYWRTaWduU3RhdGUYDCABKAkSEQoJU21hbGxJY29uGA0gASgJEhEK\r\n            CU1pc3Npb25JZBgOIAEoBRIWCg5QZWFrTGFiZWxJbWFnZRgPIAEoCRIOCgZJ\r\n            c1N3aW0YECABKAgSGAoQUHV0SW5JZGVudGl0eVRhZxgRIAEoBRIUCgxVbmxv\r\n            Y2tJdGVtSWQYEiABKAUSEwoLU3ViVGFiSW5kZXgYEyABKAUSDwoHVmlkZW9J\r\n            ZBgUIAEoBRISCgpOYW1lU3RyS2V5GBUgASgJEhQKDFNvdXJjZVN0cktleRgW\r\n            IAEoCRISCgpEZXNjU3RyS2V5GBcgASgJEhoKEkhlYWRTaWduTmFtZVN0cktl\r\n            eRgYIAEoCRIcChRTdG9yZUxhYmVsTmFtZVN0cktleRgZIAEoCRIbChNQZWFr\r\n            TGFiZWxEZXNjU3RyS2V5GBogASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterSkinInfo), ConfigDataCharacterSkinInfo.Parser, new string[25]
			{
				"ID", "IsForceShow", "ForceShowCond", "IsAssetReplace", "Icon", "IconNHX", "OpenGMT", "HeadResPath", "Frame", "HeadSignResPath",
				"HeadSignState", "SmallIcon", "MissionId", "PeakLabelImage", "IsSwim", "PutInIdentityTag", "UnlockItemId", "SubTabIndex", "VideoId", "NameStrKey",
				"SourceStrKey", "DescStrKey", "HeadSignNameStrKey", "StoreLabelNameStrKey", "PeakLabelDescStrKey"
			}, null, null, null)
		}));
	}
}
