using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRelicBattleRelicInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRelicBattleRelicInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhUmVsaWNCYXR0bGVSZWxpY0luZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIsABCh5Db25maWdEYXRhUmVsaWNCYXR0bGVSZWxp\r\n            Y0luZm8SCgoCSUQYAiABKAUSEAoIUmVmQnVmSWQYAyABKAUSDwoHUmVzUGF0\r\n            aBgEIAEoCRITCgtTaG93U2tpbGxJZBgFIAEoBRIUCgxTaG93QnVmZkxpc3QY\r\n            BiADKAUSHAoUU2hvd0JhdHRsZUFzc2lzdExpc3QYByADKAUSEgoKcHJlZmFi\r\n            UGF0aBgIIAEoCRISCgpOYW1lU3RyS2V5GAkgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRelicBattleRelicInfo), ConfigDataRelicBattleRelicInfo.Parser, new string[8] { "ID", "RefBufId", "ResPath", "ShowSkillId", "ShowBuffList", "ShowBattleAssistList", "prefabPath", "NameStrKey" }, null, null, null)
		}));
	}
}
