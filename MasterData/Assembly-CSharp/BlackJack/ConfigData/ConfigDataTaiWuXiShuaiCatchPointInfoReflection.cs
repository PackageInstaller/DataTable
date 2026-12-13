using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTaiWuXiShuaiCatchPointInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTaiWuXiShuaiCatchPointInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CipDb25maWdEYXRhVGFpV3VYaVNodWFpQ2F0Y2hQb2ludEluZm8ucHJvdG8S\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIp8CCiRDb25maWdEYXRhVGFpV3VYaVNo\n            dWFpQ2F0Y2hQb2ludEluZm8SCgoCSUQYAiABKAUSDgoGV2VpZ2h0GAMgASgF\n            EjwKDENvbG9yV2VpZ2h0cxgEIAMoCzImLkJsYWNrSmFjay5Db25maWdEYXRh\n            LlRhaVd1WFNDb2xvckluZm8SGgoSTm9ybWFsQ29sb3JHcm91cElkGAUgASgF\n            EhkKEU5vcm1hbFBhcnRHcm91cElkGAYgASgFEhgKEFRydWVDb2xvckdyb3Vw\n            SWQYByABKAUSGgoSUmFyZUNyaWNrZXRHcm91cElkGAggASgFEhYKDkNhdGNo\n            UG9pbnRJY29uGAkgASgJEhgKEENhdGNoUG9pbnRQcmVmYWIYCiABKAliBnBy\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTaiWuXiShuaiCatchPointInfo), ConfigDataTaiWuXiShuaiCatchPointInfo.Parser, new string[9] { "ID", "Weight", "ColorWeights", "NormalColorGroupId", "NormalPartGroupId", "TrueColorGroupId", "RareCricketGroupId", "CatchPointIcon", "CatchPointPrefab" }, null, null, null)
		}));
	}
}
