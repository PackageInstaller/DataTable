using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCloudGalleryLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCloudGalleryLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhQ2xvdWRHYWxsZXJ5TGV2ZWxJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byKqAQofQ29uZmlnRGF0YUNsb3VkR2FsbGVyeUxl\r\n            dmVsSW5mbxIKCgJJRBgCIAEoBRIVCg1CYXR0bGVTY2VuZUlkGAMgASgFEhIK\r\n            CkVuZXJneUNvc3QYBCABKAUSEQoJUGxheWVyRXhwGAUgASgFEhQKDENoYXJh\r\n            Y3RlckV4cBgGIAEoBRISCgpFbmVteUNoYUlkGAcgASgFEhMKC0VuZW15SGVp\r\n            Z2h0GAggASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCloudGalleryLevelInfo), ConfigDataCloudGalleryLevelInfo.Parser, new string[7] { "ID", "BattleSceneId", "EnergyCost", "PlayerExp", "CharacterExp", "EnemyChaId", "EnemyHeight" }, null, null, null)
		}));
	}
}
