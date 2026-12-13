using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataExtraHpBarInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataExtraHpBarInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch5Db25maWdEYXRhRXh0cmFIcEJhckluZm8ucHJvdG8SFEJsYWNrSmFjay5D\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\n            aW5lLnByb3RvIo4CChhDb25maWdEYXRhRXh0cmFIcEJhckluZm8SCgoCSUQY\n            AiABKAUSFAoMRXh0cmFIcFZhbHVlGAMgASgFEiQKHFNjZW5lQWN0aW9uR3Jv\n            dXBJZFdoZW5IcExvc3QYBCADKAUSHwoXRXh0cmFTa2lsbFNob3dDb25kaXRp\n            b24YBSABKAUSJAocRXh0cmFTa2lsbERpc2FwcGVhckNvbmRpdGlvbhgGIAEo\n            BRIPCgdIcENvbG9yGAcgASgJEhYKDkhwVHJpZ2dlckl0ZW1zGAggAygFEhIK\n            Ckxvb3BFZmZlY3QYCSABKAkSEAoISHBCYXJFZngYCiABKAkSFAoMRXh0cmFT\n            a2lsbElkGAsgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataExtraHpBarInfo), ConfigDataExtraHpBarInfo.Parser, new string[10] { "ID", "ExtraHpValue", "SceneActionGroupIdWhenHpLost", "ExtraSkillShowCondition", "ExtraSkillDisappearCondition", "HpColor", "HpTriggerItems", "LoopEffect", "HpBarEfx", "ExtraSkillId" }, null, null, null)
		}));
	}
}
