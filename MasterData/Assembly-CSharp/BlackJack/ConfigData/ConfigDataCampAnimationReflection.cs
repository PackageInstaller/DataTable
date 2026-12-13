using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCampAnimationReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCampAnimationReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhQ2FtcEFuaW1hdGlvbi5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8iZwoXQ29uZmlnRGF0YUNhbXBBbmltYXRpb24SCgoCSUQYAiAB\r\n            KAUSDAoETmFtZRgDIAEoCRIWCg5QaGFzZUFuaW1hdGlvbhgEIAMoCRIaChJQ\r\n            aGFzZUFuaW1hdGlvblRpbWUYBSADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCampAnimation), ConfigDataCampAnimation.Parser, new string[4] { "ID", "Name", "PhaseAnimation", "PhaseAnimationTime" }, null, null, null)
		}));
	}
}
