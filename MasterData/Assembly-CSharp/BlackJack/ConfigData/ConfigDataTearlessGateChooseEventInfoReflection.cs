using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateChooseEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateChooseEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhVGVhcmxlc3NHYXRlQ2hvb3NlRXZlbnRJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byJ1CiVDb25maWdEYXRhVGVhcmxlc3NH\r\n            YXRlQ2hvb3NlRXZlbnRJbmZvEgoKAklEGAIgASgFEhgKEENob29zZUVmZmVj\r\n            dExpc3QYAyADKAUSEgoKTmFtZVN0cktleRgEIAEoCRISCgpEZXNjU3RyS2V5\r\n            GAUgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateChooseEventInfo), ConfigDataTearlessGateChooseEventInfo.Parser, new string[4] { "ID", "ChooseEffectList", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
