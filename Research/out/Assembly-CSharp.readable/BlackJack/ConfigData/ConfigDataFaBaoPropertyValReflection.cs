using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFaBaoPropertyValReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFaBaoPropertyValReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhRmFCYW9Qcm9wZXJ0eVZhbC5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8itgEKGkNvbmZpZ0RhdGFGYUJhb1Byb3BlcnR5VmFsEgoK\r\n            AklEGAIgASgFEhIKCkhwTWF4VmFsdWUYAyABKAUSEwoLQXR0YWNrVmFsdWUY\r\n            BCABKAUSEwoLU3Bpcml0VmFsdWUYBSABKAUSGQoRUGh5c2ljRGVmZW5kVmFs\r\n            dWUYBiABKAUSGAoQTWFnaWNEZWZlbmRWYWx1ZRgHIAEoBRIZChFDcml0aWNh\r\n            bFJhdGVWYWx1ZRgIIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFaBaoPropertyVal), ConfigDataFaBaoPropertyVal.Parser, new string[7] { "ID", "HpMaxValue", "AttackValue", "SpiritValue", "PhysicDefendValue", "MagicDefendValue", "CriticalRateValue" }, null, null, null)
		}));
	}
}
