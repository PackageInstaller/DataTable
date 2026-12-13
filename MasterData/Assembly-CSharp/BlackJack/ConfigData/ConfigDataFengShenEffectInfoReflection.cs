using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFengShenEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFengShenEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhRmVuZ1NoZW5FZmZlY3RJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byKlAgocQ29uZmlnRGF0YUZlbmdTaGVuRWZmZWN0SW5m\r\n            bxIKCgJJRBgCIAEoBRI6CghGdW5jVHlwZRgDIAEoDjIoLkJsYWNrSmFjay5D\r\n            b25maWdEYXRhLkZlbmdTaGVuRWZmZWN0VHlwZRIKCgJQMRgEIAEoBRIKCgJQ\r\n            MhgFIAEoBRIKCgJQMxgGIAEoBRIKCgJQNBgHIAMoBRIKCgJQNRgIIAMoBRJN\r\n            ChFQcm9wZXJ0eVZhbHVlTGlzdBgJIAMoCzIyLkJsYWNrSmFjay5Db25maWdE\r\n            YXRhLkZlbmdTaGVuVHJhaW5pbmdQcm9wZXJ0eUluZm8SGAoQRWZmZWN0TmFt\r\n            ZVN0cktleRgKIAEoCRIYChBFZmZlY3REZXNjU3RyS2V5GAsgASgJYgZwcm90\r\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFengShenEffectInfo), ConfigDataFengShenEffectInfo.Parser, new string[10] { "ID", "FuncType", "P1", "P2", "P3", "P4", "P5", "PropertyValueList", "EffectNameStrKey", "EffectDescStrKey" }, null, null, null)
		}));
	}
}
