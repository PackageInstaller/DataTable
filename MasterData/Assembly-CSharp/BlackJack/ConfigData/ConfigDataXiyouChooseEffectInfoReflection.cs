using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXiyouChooseEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXiyouChooseEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhWGl5b3VDaG9vc2VFZmZlY3RJbmZvLnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byKkAgofQ29uZmlnRGF0YVhpeW91Q2hvb3NlRWZm\n            ZWN0SW5mbxIKCgJJRBgCIAEoBRI/Cg1Db25kaXRpb25MaXN0GAMgAygLMigu\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuWGl5b3VDb25kaXRpb25JbmZvEkMKCkVm\n            ZmVjdExpc3QYBCADKAsyLy5CbGFja0phY2suQ29uZmlnRGF0YS5YaXlvdUNo\n            b29zZUVmZmVjdEl0ZW1JbmZvEhMKC1Bvc3RFdmVudElkGAUgASgFEhIKCkRp\n            YWxvZ0lkSWQYBiABKAUSEgoKTmFtZVN0cktleRgHIAEoCRIYChBOb3JtYWxE\n            ZXNjU3RyS2V5GAggASgJEhgKEFNlbGVjdERlc2NTdHJLZXkYCSABKAliBnBy\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouChooseEffectInfo), ConfigDataXiyouChooseEffectInfo.Parser, new string[8] { "ID", "ConditionList", "EffectList", "PostEventId", "DialogIdId", "NameStrKey", "NormalDescStrKey", "SelectDescStrKey" }, null, null, null)
		}));
	}
}
