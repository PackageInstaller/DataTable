using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGlobalEventEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGlobalEventEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhR2xvYmFsRXZlbnRFZmZlY3RJbmZvLnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byL5AQofQ29uZmlnRGF0YUdsb2JhbEV2ZW50RWZm\n            ZWN0SW5mbxIKCgJJRBgCIAEoBRI/CgpFZmZlY3RUeXBlGAMgASgOMisuQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEuR2xvYmFsRXZlbnRFZmZlY3RUeXBlEgoKAlAx\n            GAQgASgFEgoKAlAyGAUgASgFEgoKAlAzGAYgASgJEgoKAlA0GAcgAygFEkcK\n            C1JlcGxhY2VSdWxlGAggASgOMjIuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuR2xv\n            YmFsRXZlbnRFZmZlY3RSZXBsYWNlUnVsZRIQCghQcmlvcml0eRgJIAEoBWIG\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGlobalEventEffectInfo), ConfigDataGlobalEventEffectInfo.Parser, new string[8] { "ID", "EffectType", "P1", "P2", "P3", "P4", "ReplaceRule", "Priority" }, null, null, null)
		}));
	}
}
