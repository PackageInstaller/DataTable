using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class BattleTowerReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BattleTowerReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChVkYi9iYXR0bGVfdG93ZXIucHJvdG8SCHByb3RvX2RiIugBChJVc2VyVG93" + "ZXJMYXllckluZm8SEgoKbGF5ZXJDZmdJZBgBIAEoBRIMCgRwYXNzGAIgASgI" + "EhEKCWxhc3RHcmFkZRgDIAEoBRIUCgxsYXN0UGFzc1RpbWUYBCABKAUSGwoT" + "Zmlyc3RQYXNzUmV3YXJkVGltZRgFIAEoAxI6Cgdjb2xsZWN0GAYgAygLMiku" + "cHJvdG9fZGIuVXNlclRvd2VyTGF5ZXJJbmZvLkNvbGxlY3RFbnRyeRouCgxD" + "b2xsZWN0RW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgFOgI4ASLh" + "AQoKVXNlclRvd2VycxIvCglsYXllckluZm8YASADKAsyHC5wcm90b19kYi5V" + "c2VyVG93ZXJMYXllckluZm8STAoUaGFzR2FpbmVkTWFpblRvd2VySWQYAyAD" + "KAsyLi5wcm90b19kYi5Vc2VyVG93ZXJzLkhhc0dhaW5lZE1haW5Ub3dlcklk" + "RW50cnkSFwoPZGFpbHlSZXdhcmRUaW1lGAQgASgDGjsKGUhhc0dhaW5lZE1h" + "aW5Ub3dlcklkRW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgDOgI4" + "ASJrChNXb3JsZFRvd2VyTGF5ZXJJbmZvEg4KBnVzZXJJZBgBIAEoDRIQCght" + "YXhHcmFkZRgCIAEoBRIQCghwYXNzVGltZRgDIAEoBRISCgpsYXllckNmZ0lk" + "GAQgASgFEgwKBHRpbWUYBSABKANCE1oRcHgvcHJvdG8vcHJvdG9fZGJiBnBy" + "b3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[3]
		{
			new GeneratedClrTypeInfo(typeof(UserTowerLayerInfo), UserTowerLayerInfo.Parser, new string[6] { "LayerCfgId", "Pass", "LastGrade", "LastPassTime", "FirstPassRewardTime", "Collect" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(UserTowers), UserTowers.Parser, new string[3] { "LayerInfo", "HasGainedMainTowerId", "DailyRewardTime" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(WorldTowerLayerInfo), WorldTowerLayerInfo.Parser, new string[5] { "UserId", "MaxGrade", "PassTime", "LayerCfgId", "Time" }, null, null, null)
		}));
	}
}
