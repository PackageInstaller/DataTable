using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCelebrifyStoryEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCelebrifyStoryEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CidDb25maWdEYXRhQ2VsZWJyaWZ5U3RvcnlFdmVudEluZm8ucHJvdG8SFEJs\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\n            dWJEYXRhRGVmaW5lLnByb3RvIqoDCiFDb25maWdEYXRhQ2VsZWJyaWZ5U3Rv\n            cnlFdmVudEluZm8SCgoCSUQYAiABKAUSFAoMRW50cnlHcm91cElkGAMgASgF\n            EhQKDFJhdGVHcm91cElkcxgEIAMoBRISCgpUcmlnZ2VPbmNlGAUgASgIEhcK\n            D1ByZUNvbmRpdGlvbklkcxgGIAMoBRI7CglBZ2VSYW5nZXMYByADKAsyKC5C\n            bGFja0phY2suQ29uZmlnRGF0YS5DU3RvcnlBZ2VSYW5nZUluZm8SFQoNRXZl\n            bnRSYXRlQmFzZRgIIAEoBRIPCgdLZWVwQWdlGAkgASgFEhIKCklzRWZmZWN0\n            T3IYCiABKAgSEQoJRWZmZWN0SWRzGAsgAygFEhQKDFNob3dBdFJlc3VsdBgM\n            IAEoCBIsCgZSYXJpdHkYDSABKA4yHC5CbGFja0phY2suQ29uZmlnRGF0YS5S\n            YXJpdHkSDgoGUGFyYW1zGA4gAygFEg0KBVNvdW5kGA8gASgFEhcKD0V2ZW50\n            RGVzY1N0cktleRgQIAEoCRIYChBFZmZlY3REZXNjU3RyS2V5GBEgASgJYgZw\n            cm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCelebrifyStoryEventInfo), ConfigDataCelebrifyStoryEventInfo.Parser, new string[16]
			{
				"ID", "EntryGroupId", "RateGroupIds", "TriggeOnce", "PreConditionIds", "AgeRanges", "EventRateBase", "KeepAge", "IsEffectOr", "EffectIds",
				"ShowAtResult", "Rarity", "Params", "Sound", "EventDescStrKey", "EffectDescStrKey"
			}, null, null, null)
		}));
	}
}
