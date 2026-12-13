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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CitDb25maWdEYXRhVGVhcmxlc3NHYXRlQmF0dGxlRXZlbnRJbmZvLnByb3Rv\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\n            bxoTU3ViRGF0YURlZmluZS5wcm90byLpAgolQ29uZmlnRGF0YVRlYXJsZXNz\n            R2F0ZUJhdHRsZUV2ZW50SW5mbxIKCgJJRBgCIAEoBRIVCg1CYXR0bGVTY2Vu\n            ZUlkGAMgASgFEkIKC01vbnN0ZXJUeXBlGAQgASgOMi0uQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEuVGVhcmxlc3NHYXRlTW9uc3RlclR5cGUSMAoHQWN0U2lnbhgF\n            IAEoDjIfLkJsYWNrSmFjay5Db25maWdEYXRhLkFjdG9yU2lnbhIRCglNb25z\n            dGVySHAYBiABKAUSDgoGRHJvcElkGAcgASgFEgwKBEJ1ZnMYCCADKAUSEwoL\n            SXNGcm9tRXZlbnQYCSABKAgSEAoIU2lnbkljb24YCiABKAkSGAoQSHBEaXNw\n            bGF5WU9mZnNldBgLIAEoBRINCgVTY29yZRgMIAEoBRISCgpOYW1lU3RyS2V5\n            GA0gASgJEhIKCkRlc2NTdHJLZXkYDiABKAliBnByb3RvMw=="), new FileDescriptor[2]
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
