using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTaiWuXiShuaiMasterNodeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTaiWuXiShuaiMasterNodeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhVGFpV3VYaVNodWFpTWFzdGVyTm9kZUluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIpQCCiRDb25maWdEYXRhVGFpV3VYaVNo\r\n            dWFpTWFzdGVyTm9kZUluZm8SCgoCSUQYAiABKAUSGQoRRmlyc3RSZXdhcmRE\r\n            cm9wSWQYAyABKAUSRgoOQmF0dGxlQ3JpY2tldHMYBCADKAsyLi5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5UYWlXdVhTQmF0dGxlQ3JpY2tldEluZm8SDwoHQ29u\r\n            c3RJZBgFIAEoBRIWCg5NYXN0ZXJQb3J0cmFpdBgGIAEoCRIbChNEaXNwbGF5\r\n            Q3JpY2tldEluZGV4GAcgASgFEhEKCUNoYXJTcGluZRgIIAEoBRIOCgZEaWFs\r\n            b2cYCSABKAUSFAoMTWFzdGVyU3RyS2V5GAogASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTaiWuXiShuaiMasterNodeInfo), ConfigDataTaiWuXiShuaiMasterNodeInfo.Parser, new string[9] { "ID", "FirstRewardDropId", "BattleCrickets", "ConstId", "MasterPortrait", "DisplayCricketIndex", "CharSpine", "Dialog", "MasterStrKey" }, null, null, null)
		}));
	}
}
