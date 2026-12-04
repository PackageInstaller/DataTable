using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class TroopReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static TroopReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChNtZXNzYWdlL3Ryb29wLnByb3RvEgtwcm90b19jc21zZxoSb2JqZWN0L3Ry" + "b29wLnByb3RvGhhtZXNzYWdlL2Vycm9yX2NvZGUucHJvdG8iYQoXU0NfVHJv" + "b3BMb2dpbkRhdGFOb3RpZnkSEAoIb3V0SW5kZXgYAiABKAUSNAoLdHJvb3Bz" + "X2Jhc2UYAyADKAsyHy5wcm90b19vYmplY3QuVXNlclRyb29wU2hvd0Jhc2Ui" + "WgoVQ1NfUmVwbGFjZVRyb29wTWVtYmVyEhIKCnRyb29wSW5kZXgYASABKAUS" + "EwoLbWVtYmVySW5kZXgYAiABKAUSGAoQcmVwbGFjZVJvbGVDZmdJZBgDIAEo" + "BSI+ChVTQ19SZXBsYWNlVHJvb3BNZW1iZXISEgoKdHJvb3BJbmRleBgBIAEo" + "BRIRCgllcnJvckNvZGUYAiABKAUiXgoSU0NfVXBkYXRlVHJvb3BEYXRhEhIK" + "CnRyb29wSW5kZXgYAiABKAUSNAoLdHJvb3BzX2Jhc2UYAyABKAsyHy5wcm90" + "b19vYmplY3QuVXNlclRyb29wU2hvd0Jhc2UiZAoOQ1NfUmVuYW1lVHJvb3AS" + "EgoKdHJvb3BJbmRleBgBIAEoBRIMCgRuYW1lGAIgASgJEjAKEGludmFsaWRQ" + "YXJzZUNvZGUYAyABKA4yFi5wcm90b19jc21zZy5FcnJvckNvZGUiNwoOU0Nf" + "UmVuYW1lVHJvb3ASEgoKdHJvb3BJbmRleBgBIAEoBRIRCgllcnJvckNvZGUY" + "AiABKAUiIQoLQ1NfVHJvb3BPdXQSEgoKdHJvb3BJbmRleBgBIAEoBSI0CgtT" + "Q19Ucm9vcE91dBISCgp0cm9vcEluZGV4GAEgASgFEhEKCWVycm9yQ29kZRgC" + "IAEoBUIWWhRweC9wcm90by9wcm90b19jc21zZ2IGcHJvdG8z"), new FileDescriptor[2]
		{
			ProtoObject.TroopReflection.Descriptor,
			ErrorCodeReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[8]
		{
			new GeneratedClrTypeInfo(typeof(SC_TroopLoginDataNotify), SC_TroopLoginDataNotify.Parser, new string[2] { "OutIndex", "TroopsBase" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_ReplaceTroopMember), CS_ReplaceTroopMember.Parser, new string[3] { "TroopIndex", "MemberIndex", "ReplaceRoleCfgId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ReplaceTroopMember), SC_ReplaceTroopMember.Parser, new string[2] { "TroopIndex", "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_UpdateTroopData), SC_UpdateTroopData.Parser, new string[2] { "TroopIndex", "TroopsBase" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_RenameTroop), CS_RenameTroop.Parser, new string[3] { "TroopIndex", "Name", "InvalidParseCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_RenameTroop), SC_RenameTroop.Parser, new string[2] { "TroopIndex", "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_TroopOut), CS_TroopOut.Parser, new string[1] { "TroopIndex" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_TroopOut), SC_TroopOut.Parser, new string[2] { "TroopIndex", "ErrorCode" }, null, null, null)
		}));
	}
}
