using System;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class SecurityReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static SecurityReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChZtZXNzYWdlL3NlY3VyaXR5LnByb3RvEgtwcm90b19jc21zZxoYbWVzc2Fn" + "ZS9lcnJvcl9jb2RlLnByb3RvIncKEkFudGlDaGVhdFNjZW5lRGF0YRITCgtn" + "YW1lVmVyc2lvbhgBIAEoCRIUCgxhc3NldFZlcnNpb24YAiABKAkSEAoIc2Vy" + "dmVySWQYAyABKAkSEgoKc2VydmVyTmFtZRgEIAEoCRIQCghnYW1lSnNvbhgF" + "IAEoCSKNAQoPQ1NfQW50aUNoZWF0UmVxEg0KBXRva2VuGAEgASgJEgoKAmlw" + "GAIgASgJEgsKA3JldBgDIAEoBRIMCgRvc0lkGAQgASgFEjIKCXNjZW5lRGF0" + "YRgFIAEoCzIfLnByb3RvX2NzbXNnLkFudGlDaGVhdFNjZW5lRGF0YRIQCghC" + "YXR0bGVJZBgGIAEoBSIxCg9TQ19BbnRpQ2hlYXRSc3ASDwoHZXJyQ29kZRgB" + "IAEoBRINCgV0b2tlbhgCIAEoCSpJCglPU0lEX1RZUEUSEgoOT1NJRF9UWVBF" + "X05VTEwQABIVChFPU0lEX1RZUEVfQU5EUk9JRBABEhEKDU9TSURfVFlQRV9J" + "T1MQAkIWWhRweC9wcm90by9wcm90b19jc21zZ2IGcHJvdG8z"), new FileDescriptor[1] { ErrorCodeReflection.Descriptor }, new GeneratedClrTypeInfo(new Type[1] { typeof(OSID_TYPE) }, new GeneratedClrTypeInfo[3]
		{
			new GeneratedClrTypeInfo(typeof(AntiCheatSceneData), AntiCheatSceneData.Parser, new string[5] { "GameVersion", "AssetVersion", "ServerId", "ServerName", "GameJson" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_AntiCheatReq), CS_AntiCheatReq.Parser, new string[6] { "Token", "Ip", "Ret", "OsId", "SceneData", "BattleId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_AntiCheatRsp), SC_AntiCheatRsp.Parser, new string[2] { "ErrCode", "Token" }, null, null, null)
		}));
	}
}
