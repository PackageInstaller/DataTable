using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataYunShanCharSkillInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataYunShanCharSkillInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhWXVuU2hhbkNoYXJTa2lsbEluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIp0BCh5Db25maWdEYXRhWXVuU2hhbkNoYXJTa2ls\r\n            bEluZm8SCgoCSUQYAiABKAUSDgoGQ2hhcklkGAMgASgFEg0KBUxldmVsGAQg\r\n            ASgFEg4KBlNraWxscxgFIAMoBRIVCg1QYXNzaXZlU2tpbGxzGAYgAygFEhAK\r\n            CE5ld1NraWxsGAcgASgFEhcKD05ld1Bhc3NpdmVTa2lsbBgIIAEoBWIGcHJv\r\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataYunShanCharSkillInfo), ConfigDataYunShanCharSkillInfo.Parser, new string[7] { "ID", "CharId", "Level", "Skills", "PassiveSkills", "NewSkill", "NewPassiveSkill" }, null, null, null)
		}));
	}
}
