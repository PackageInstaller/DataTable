using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateBattleEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateBattleEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhVGVhcmxlc3NHYXRlQmF0dGxlRXZlbnRJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byLpAgolQ29uZmlnRGF0YVRlYXJsZXNz\r\n            R2F0ZUJhdHRsZUV2ZW50SW5mbxIKCgJJRBgCIAEoBRIVCg1CYXR0bGVTY2Vu\r\n            ZUlkGAMgASgFEkIKC01vbnN0ZXJUeXBlGAQgASgOMi0uQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEuVGVhcmxlc3NHYXRlTW9uc3RlclR5cGUSMAoHQWN0U2lnbhgF\r\n            IAEoDjIfLkJsYWNrSmFjay5Db25maWdEYXRhLkFjdG9yU2lnbhIRCglNb25z\r\n            dGVySHAYBiABKAUSDgoGRHJvcElkGAcgASgFEgwKBEJ1ZnMYCCADKAUSEwoL\r\n            SXNGcm9tRXZlbnQYCSABKAgSEAoIU2lnbkljb24YCiABKAkSGAoQSHBEaXNw\r\n            bGF5WU9mZnNldBgLIAEoBRINCgVTY29yZRgMIAEoBRISCgpOYW1lU3RyS2V5\r\n            GA0gASgJEhIKCkRlc2NTdHJLZXkYDiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateBattleEventInfo), ConfigDataTearlessGateBattleEventInfo.Parser, new string[13]
			{
				"ID", "BattleSceneId", "MonsterType", "ActSign", "MonsterHp", "DropId", "Bufs", "IsFromEvent", "SignIcon", "HpDisplayYOffset",
				"Score", "NameStrKey", "DescStrKey"
			}, null, null, null)
		}));
	}
}
