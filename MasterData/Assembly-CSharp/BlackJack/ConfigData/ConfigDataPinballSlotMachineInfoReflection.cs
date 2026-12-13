using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPinballSlotMachineInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPinballSlotMachineInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhUGluYmFsbFNsb3RNYWNoaW5lSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8ijQIKIENvbmZpZ0RhdGFQaW5iYWxsU2xvdE1h\r\n            Y2hpbmVJbmZvEgoKAklEGAIgASgFEhgKEFByaXplUG9vbEdyb3VwSWQYAyAB\r\n            KAUSGAoQU3RhcnRQcml6ZVBvb2xJZBgEIAEoBRIxCglNYXRlcmlhbHMYBSAD\r\n            KAsyHi5CbGFja0phY2suQ29uZmlnRGF0YS5JdGVtSW5mbxIbChNTaWduYWxS\r\n            YWZmbGVNYXhDb3V0GAYgASgFEjsKEFJlY3ljbGVNYXRlcmlhbHMYByADKAsy\r\n            IS5CbGFja0phY2suQ29uZmlnRGF0YS5SZWN5Y2xlSW5mbxIcChRJc0NvbnRh\r\n            aW5VbmxpbWl0UG9vbBgIIAEoCGIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPinballSlotMachineInfo), ConfigDataPinballSlotMachineInfo.Parser, new string[7] { "ID", "PrizePoolGroupId", "StartPrizePoolId", "Materials", "SignalRaffleMaxCout", "RecycleMaterials", "IsContainUnlimitPool" }, null, null, null)
		}));
	}
}
