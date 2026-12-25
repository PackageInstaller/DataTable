using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTaiWuXiShuaiCricketPartInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTaiWuXiShuaiCricketPartInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhVGFpV3VYaVNodWFpQ3JpY2tldFBhcnRJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byLPAgolQ29uZmlnRGF0YVRhaVd1WGlT\r\n            aHVhaUNyaWNrZXRQYXJ0SW5mbxIKCgJJRBgCIAEoBRIPCgdHcm91cElEGAMg\r\n            ASgFEkIKB1BhcnRQb3MYBCABKA4yMS5CbGFja0phY2suQ29uZmlnRGF0YS5U\r\n            YWlXdVhpU2h1YWlDcmlja2V0UGFydFR5cGUSDQoFR3JhZGUYBSABKAUSFAoM\r\n            U2VsbFByaWNlQWRkGAYgASgFEhgKEENyaWNrZXRMdWNrRGVsdGEYByABKAUS\r\n            EgoKQmF0dGxlUHJvcBgIIAEoBRITCgtDcmlja2V0SWNvbhgJIAEoCRIRCglO\r\n            YW1lT3JkZXIYCiABKAUSFgoOUGFydE5hbWVTdHJLZXkYCyABKAkSFgoOUG9l\r\n            bVRleHRTdHJLZXkYDCABKAkSGgoSTmFtZUF0U2Vjb25kU3RyS2V5GA0gASgJ\r\n            YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTaiWuXiShuaiCricketPartInfo), ConfigDataTaiWuXiShuaiCricketPartInfo.Parser, new string[12]
			{
				"ID", "GroupID", "PartPos", "Grade", "SellPriceAdd", "CricketLuckDelta", "BattleProp", "CricketIcon", "NameOrder", "PartNameStrKey",
				"PoemTextStrKey", "NameAtSecondStrKey"
			}, null, null, null)
		}));
	}
}
