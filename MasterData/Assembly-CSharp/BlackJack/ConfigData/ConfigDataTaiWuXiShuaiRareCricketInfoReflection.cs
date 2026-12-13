using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTaiWuXiShuaiRareCricketInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTaiWuXiShuaiRareCricketInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CitDb25maWdEYXRhVGFpV3VYaVNodWFpUmFyZUNyaWNrZXRJbmZvLnByb3Rv\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\n            bxoTU3ViRGF0YURlZmluZS5wcm90byK4AgolQ29uZmlnRGF0YVRhaVd1WGlT\n            aHVhaVJhcmVDcmlja2V0SW5mbxIKCgJJRBgCIAEoBRIPCgdHcm91cElEGAMg\n            ASgFEkUKCUNvbG9yVHlwZRgEIAEoDjIyLkJsYWNrSmFjay5Db25maWdEYXRh\n            LlRhaVd1WGlTaHVhaUNyaWNrZXRDb2xvclR5cGUSDQoFR3JhZGUYBSABKAUS\n            EQoJU2VsbFByaWNlGAYgASgFEhgKEENyaWNrZXRMdWNrRGVsdGEYByABKAUS\n            EgoKQmF0dGxlUHJvcBgIIAEoBRIPCgdJc1RyYXNoGAkgASgIEhMKC0NyaWNr\n            ZXRJY29uGAogASgJEh0KFVJhcmVDcmlja2V0TmFtZVN0cktleRgLIAEoCRIW\n            Cg5Qb2VtVGV4dFN0cktleRgMIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTaiWuXiShuaiRareCricketInfo), ConfigDataTaiWuXiShuaiRareCricketInfo.Parser, new string[11]
			{
				"ID", "GroupID", "ColorType", "Grade", "SellPrice", "CricketLuckDelta", "BattleProp", "IsTrash", "CricketIcon", "RareCricketNameStrKey",
				"PoemTextStrKey"
			}, null, null, null)
		}));
	}
}
