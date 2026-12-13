using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataClimbTowerActivityInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataClimbTowerActivityInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhQ2xpbWJUb3dlckFjdGl2aXR5SW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8ieAogQ29uZmlnRGF0YUNsaW1iVG93ZXJBY3Rp\n            dml0eUluZm8SCgoCSUQYAiABKAUSDAoETmFtZRgDIAEoCRIPCgdUb3dlcklE\n            GAQgAygFEhMKC01pc3Npb25MaXN0GAUgAygFEhQKDEN1dEluVmlkZW9JRBgG\n            IAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataClimbTowerActivityInfo), ConfigDataClimbTowerActivityInfo.Parser, new string[5] { "ID", "Name", "TowerID", "MissionList", "CutInVideoID" }, null, null, null)
		}));
	}
}
