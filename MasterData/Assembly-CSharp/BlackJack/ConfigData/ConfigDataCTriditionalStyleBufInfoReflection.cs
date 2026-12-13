using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCTriditionalStyleBufInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCTriditionalStyleBufInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CihDb25maWdEYXRhQ1RyaWRpdGlvbmFsU3R5bGVCdWZJbmZvLnByb3RvEhRC\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\n            U3ViRGF0YURlZmluZS5wcm90byKYBAoiQ29uZmlnRGF0YUNUcmlkaXRpb25h\n            bFN0eWxlQnVmSW5mbxIKCgJJRBgCIAEoBRIQCghBc3Npc3RJZBgDIAEoBRIR\n            CglUcmlnZ2VySWQYBCABKAUSDQoFTGV2ZWwYBSABKAUSPAoEVHlwZRgGIAEo\n            DjIuLkJsYWNrSmFjay5Db25maWdEYXRhLkNUcmlkaXRpb25hbFN0eWxlQnVm\n            VHlwZRISCgpQcmVCdWZMaXN0GAcgAygFEkIKB1RhZ1R5cGUYCCABKA4yMS5C\n            bGFja0phY2suQ29uZmlnRGF0YS5DVHJpZGl0aW9uYWxTdHlsZUJ1ZlRhZ1R5\n            cGUSDgoGSXRlbUlkGAkgASgFEkQKElNob3dQcm9wZXJ0aWVzTGlzdBgKIAMo\n            CzIoLkJsYWNrSmFjay5Db25maWdEYXRhLkNvbW1vblByb3BlcnR5SW5mbxJE\n            ChJTcGVjaWFsQ2hhckJ1Zkxpc3QYCyADKAsyKC5CbGFja0phY2suQ29uZmln\n            RGF0YS5TcGVjaWFsQ2hhckJ1ZkluZm8SFwoPUHJvcE5hbWUxU3RyS2V5GAwg\n            ASgJEhoKElByb3BBZGREZXNjMVN0cktleRgNIAEoCRIXCg9Qcm9wTmFtZTJT\n            dHJLZXkYDiABKAkSGgoSUHJvcEFkZERlc2MyU3RyS2V5GA8gASgJEhYKDkJ1\n            ZmZEZXNjU3RyS2V5GBAgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCTriditionalStyleBufInfo), ConfigDataCTriditionalStyleBufInfo.Parser, new string[15]
			{
				"ID", "AssistId", "TriggerId", "Level", "Type", "PreBufList", "TagType", "ItemId", "ShowPropertiesList", "SpecialCharBufList",
				"PropName1StrKey", "PropAddDesc1StrKey", "PropName2StrKey", "PropAddDesc2StrKey", "BuffDescStrKey"
			}, null, null, null)
		}));
	}
}
