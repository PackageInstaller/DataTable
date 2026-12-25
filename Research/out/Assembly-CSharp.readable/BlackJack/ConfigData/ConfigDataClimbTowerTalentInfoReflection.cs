using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataClimbTowerTalentInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataClimbTowerTalentInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhQ2xpbWJUb3dlclRhbGVudEluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIpICCh5Db25maWdEYXRhQ2xpbWJUb3dlclRhbGVu\r\n            dEluZm8SCgoCSUQYAiABKAUSDgoGTmV4dElEGAMgASgFEhgKEFVzZWRUYWxl\r\n            bnRQb2ludHMYBCABKAUSGAoQTmVlZFRhbGVudFBvaW50cxgFIAEoBRI+CgpF\r\n            ZmZlY3RUeXBlGAYgASgOMiouQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ2xpbWJU\r\n            b3dlclRhbGVudFR5cGUSRgoLRWZmZWN0UGFyYW0YByADKAsyMS5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5DbGltYlRvd2VyVGFsZW50RWZmZWN0UGFyYW0SGAoQ\r\n            RWZmZWN0RGVzY1N0cktleRgIIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataClimbTowerTalentInfo), ConfigDataClimbTowerTalentInfo.Parser, new string[7] { "ID", "NextID", "UsedTalentPoints", "NeedTalentPoints", "EffectType", "EffectParam", "EffectDescStrKey" }, null, null, null)
		}));
	}
}
