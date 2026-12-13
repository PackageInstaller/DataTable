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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhQ2hhcmFjdGVyU2tpbkluZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvIs8EChtDb25maWdEYXRhQ2hhcmFjdGVyU2tpbkluZm8S\n            CgoCSUQYAiABKAUSEwoLSXNGb3JjZVNob3cYAyABKAgSOgoNRm9yY2VTaG93\n            Q29uZBgEIAMoCzIjLkJsYWNrSmFjay5Db25maWdEYXRhLkNvbmRpdGlvbklu\n            Zm8SFgoOSXNBc3NldFJlcGxhY2UYBSABKAgSDAoESWNvbhgGIAEoCRIPCgdJ\n            Y29uTkhYGAcgASgJEg8KB09wZW5HTVQYCCABKAkSEwoLSGVhZFJlc1BhdGgY\n            CSABKAkSDQoFRnJhbWUYCiABKAUSFwoPSGVhZFNpZ25SZXNQYXRoGAsgASgJ\n            EhUKDUhlYWRTaWduU3RhdGUYDCABKAkSEQoJU21hbGxJY29uGA0gASgJEhEK\n            CU1pc3Npb25JZBgOIAEoBRIWCg5QZWFrTGFiZWxJbWFnZRgPIAEoCRIOCgZJ\n            c1N3aW0YECABKAgSGAoQUHV0SW5JZGVudGl0eVRhZxgRIAEoBRIUCgxVbmxv\n            Y2tJdGVtSWQYEiABKAUSEwoLU3ViVGFiSW5kZXgYEyABKAUSDwoHVmlkZW9J\n            ZBgUIAEoBRISCgpOYW1lU3RyS2V5GBUgASgJEhQKDFNvdXJjZVN0cktleRgW\n            IAEoCRISCgpEZXNjU3RyS2V5GBcgASgJEhoKEkhlYWRTaWduTmFtZVN0cktl\n            eRgYIAEoCRIcChRTdG9yZUxhYmVsTmFtZVN0cktleRgZIAEoCRIbChNQZWFr\n            TGFiZWxEZXNjU3RyS2V5GBogASgJYgZwcm90bzM="), new FileDescriptor[2]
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
