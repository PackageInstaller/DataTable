using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class BattleTowerReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BattleTowerReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChlvYmplY3QvYmF0dGxlX3Rvd2VyLnByb3RvEgxwcm90b19vYmplY3QaEm9i" + "amVjdC90cm9vcC5wcm90bxoRb2JqZWN0L3VzZXIucHJvdG8iggEKE1dvcmxk" + "VG93ZXJMYXllckluZm8SMwoJYmFzZV9zaG93GAEgASgLMiAucHJvdG9fb2Jq" + "ZWN0LlVzZXJCYXNlU2ltcGxlU2hvdxIQCghtYXhHcmFkZRgCIAEoBRIQCghw" + "YXNzVGltZRgDIAEoBRISCgpsYXllckNmZ0lkGAQgASgFIsIBChJVc2VyVG93" + "ZXJMYXllckluZm8SEgoKbGF5ZXJDZmdJZBgBIAEoBRIMCgRwYXNzGAIgASgI" + "EhoKEmhhc0dhaW5GaXJzdFJld2FyZBgDIAEoCBI+Cgdjb2xsZWN0GAQgAygL" + "Mi0ucHJvdG9fb2JqZWN0LlVzZXJUb3dlckxheWVySW5mby5Db2xsZWN0RW50" + "cnkaLgoMQ29sbGVjdEVudHJ5EgsKA2tleRgBIAEoBRINCgV2YWx1ZRgCIAEo" + "BToCOAEiWQoNVXNlclRvd2VySW5mbxITCgttYWluVG93ZXJJZBgBIAEoBRIz" + "CglsYXllckluZm8YAiADKAsyIC5wcm90b19vYmplY3QuVXNlclRvd2VyTGF5" + "ZXJJbmZvIjQKElVzZXJUb3dlck1hdGNoSW5mbxIeChZwYXNzZWRUb3dlckxh" + "eWVyQ2ZnSWRzGAEgAygFQhdaFXB4L3Byb3RvL3Byb3RvX29iamVjdGIGcHJv" + "dG8z"), new FileDescriptor[2]
		{
			TroopReflection.Descriptor,
			UserReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[4]
		{
			new GeneratedClrTypeInfo(typeof(WorldTowerLayerInfo), WorldTowerLayerInfo.Parser, new string[4] { "BaseShow", "MaxGrade", "PassTime", "LayerCfgId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserTowerLayerInfo), UserTowerLayerInfo.Parser, new string[4] { "LayerCfgId", "Pass", "HasGainFirstReward", "Collect" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(UserTowerInfo), UserTowerInfo.Parser, new string[2] { "MainTowerId", "LayerInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserTowerMatchInfo), UserTowerMatchInfo.Parser, new string[1] { "PassedTowerLayerCfgIds" }, null, null, null)
		}));
	}
}
