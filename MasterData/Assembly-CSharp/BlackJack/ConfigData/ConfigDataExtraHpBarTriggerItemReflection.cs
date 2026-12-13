using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataExtraHpBarTriggerItemReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataExtraHpBarTriggerItemReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhRXh0cmFIcEJhclRyaWdnZXJJdGVtLnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byKgAQofQ29uZmlnRGF0YUV4dHJhSHBCYXJUcmln\n            Z2VySXRlbRIKCgJJRBgCIAEoBRIRCglIcFBlcmNlbnQYAyABKAUSIQoZVHJp\n            Z2dlclNjZW5lQWN0aW9uR3JvdXBJZBgEIAMoBRIMCgRJY29uGAUgASgJEhIK\n            Ckxvb3BFZmZlY3QYBiABKAkSGQoRRGlzcGxheUluZm9TdHJLZXkYByABKAli\n            BnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataExtraHpBarTriggerItem), ConfigDataExtraHpBarTriggerItem.Parser, new string[6] { "ID", "HpPercent", "TriggerSceneActionGroupId", "Icon", "LoopEffect", "DisplayInfoStrKey" }, null, null, null)
		}));
	}
}
