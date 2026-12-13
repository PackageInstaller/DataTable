using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMusicalNoteSoundEffectVOReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMusicalNoteSoundEffectVOReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhTXVzaWNhbE5vdGVTb3VuZEVmZmVjdFZPLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byLYAQoiQ29uZmlnRGF0YU11c2ljYWxOb3Rl\r\n            U291bmRFZmZlY3RWTxIKCgJJRBgCIAEoBRIMCgRMZWZ0GAMgASgJEg0KBVJp\r\n            Z2h0GAQgASgJEgwKBFBhaXIYBSABKAkSEQoJQ29tYm9MZWZ0GAYgASgJEhIK\r\n            CkNvbWJvUmlnaHQYByABKAkSFAoMTGVmdExvbmdEb3duGAggASgJEhIKCkxl\r\n            ZnRMb25nVXAYCSABKAkSFQoNUmlnaHRMb25nRG93bhgKIAEoCRITCgtSaWdo\r\n            dExvbmdVcBgLIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMusicalNoteSoundEffectVO), ConfigDataMusicalNoteSoundEffectVO.Parser, new string[10] { "ID", "Left", "Right", "Pair", "ComboLeft", "ComboRight", "LeftLongDown", "LeftLongUp", "RightLongDown", "RightLongUp" }, null, null, null)
		}));
	}
}
