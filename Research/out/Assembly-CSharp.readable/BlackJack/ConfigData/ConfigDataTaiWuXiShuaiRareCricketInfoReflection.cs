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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhVGFpV3VYaVNodWFpUmFyZUNyaWNrZXRJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byK4AgolQ29uZmlnRGF0YVRhaVd1WGlT\r\n            aHVhaVJhcmVDcmlja2V0SW5mbxIKCgJJRBgCIAEoBRIPCgdHcm91cElEGAMg\r\n            ASgFEkUKCUNvbG9yVHlwZRgEIAEoDjIyLkJsYWNrSmFjay5Db25maWdEYXRh\r\n            LlRhaVd1WGlTaHVhaUNyaWNrZXRDb2xvclR5cGUSDQoFR3JhZGUYBSABKAUS\r\n            EQoJU2VsbFByaWNlGAYgASgFEhgKEENyaWNrZXRMdWNrRGVsdGEYByABKAUS\r\n            EgoKQmF0dGxlUHJvcBgIIAEoBRIPCgdJc1RyYXNoGAkgASgIEhMKC0NyaWNr\r\n            ZXRJY29uGAogASgJEh0KFVJhcmVDcmlja2V0TmFtZVN0cktleRgLIAEoCRIW\r\n            Cg5Qb2VtVGV4dFN0cktleRgMIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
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
