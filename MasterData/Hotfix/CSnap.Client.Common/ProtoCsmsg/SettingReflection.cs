using System;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class SettingReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static SettingReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChVtZXNzYWdlL3NldHRpbmcucHJvdG8SC3Byb3RvX2NzbXNnIoQBCg5DU19T" + "YXZlU2V0dGluZxI/CgphZGRTZXR0aW5nGAEgAygLMisucHJvdG9fY3Ntc2cu" + "Q1NfU2F2ZVNldHRpbmcuQWRkU2V0dGluZ0VudHJ5GjEKD0FkZFNldHRpbmdF" + "bnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiABKAk6AjgBIpcBCg5TQ19T" + "YXZlU2V0dGluZxI/CgphZGRTZXR0aW5nGAEgAygLMisucHJvdG9fY3Ntc2cu" + "U0NfU2F2ZVNldHRpbmcuQWRkU2V0dGluZ0VudHJ5EhEKCWVycm9yQ29kZRgC" + "IAEoBRoxCg9BZGRTZXR0aW5nRW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVl" + "GAIgASgJOgI4ASKOAQoTU0NfU2V0dGluZ0xvZ2luRGF0YRJECgphbGxTZXR0" + "aW5nGAEgAygLMjAucHJvdG9fY3Ntc2cuU0NfU2V0dGluZ0xvZ2luRGF0YS5B" + "bGxTZXR0aW5nRW50cnkaMQoPQWxsU2V0dGluZ0VudHJ5EgsKA2tleRgBIAEo" + "BRINCgV2YWx1ZRgCIAEoCToCOAEiDgoMQ1NfU2hhcmVHYW1lIh8KDFNDX1No" + "YXJlR2FtZRIPCgdlcnJDb2RlGAEgASgFQhZaFHB4L3Byb3RvL3Byb3RvX2Nz" + "bXNnYgZwcm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[5]
		{
			new GeneratedClrTypeInfo(typeof(CS_SaveSetting), CS_SaveSetting.Parser, new string[1] { "AddSetting" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SC_SaveSetting), SC_SaveSetting.Parser, new string[2] { "AddSetting", "ErrorCode" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SC_SettingLoginData), SC_SettingLoginData.Parser, new string[1] { "AllSetting" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(CS_ShareGame), CS_ShareGame.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ShareGame), SC_ShareGame.Parser, new string[1] { "ErrCode" }, null, null, null)
		}));
	}
}
