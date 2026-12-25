using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTaiWuXiShuaiBattleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTaiWuXiShuaiBattleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhVGFpV3VYaVNodWFpQmF0dGxlSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8i+AIKIENvbmZpZ0RhdGFUYWlXdVhpU2h1YWlC\r\n            YXR0bGVJbmZvEgoKAklEGAIgASgFEgoKAkhwGAMgASgFEgoKAlNwGAQgASgF\r\n            Eg0KBVZpZ29yGAUgASgFEhAKCFN0cmVuZ3RoGAYgASgFEgwKBEJpdGUYByAB\r\n            KAUSEgoKRGVhZGxpbmVzcxgIIAEoBRIOCgZEYW1hZ2UYCSABKAUSDwoHQ3Jp\r\n            cHBsZRgKIAEoBRIPCgdEZWZlbnNlGAsgASgFEhQKDERhbWFnZVJlZHVjZRgM\r\n            IAEoBRIPCgdDb3VudGVyGA0gASgFEhIKCkR1cmFiaWxpdHkYDiABKAUSFQoN\r\n            TWF4RHVyYWJpbGl0eRgPIAEoBRJECglTa2lsbFR5cGUYECABKA4yMS5CbGFj\r\n            a0phY2suQ29uZmlnRGF0YS5UYWlXdVhpU2h1YWlCYXR0bGVTa2lsbFR5cGUS\r\n            EQoJU2luZ1BpdGNoGBEgASgFEhAKCFNpbmdTaXplGBIgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTaiWuXiShuaiBattleInfo), ConfigDataTaiWuXiShuaiBattleInfo.Parser, new string[17]
			{
				"ID", "Hp", "Sp", "Vigor", "Strength", "Bite", "Deadliness", "Damage", "Cripple", "Defense",
				"DamageReduce", "Counter", "Durability", "MaxDurability", "SkillType", "SingPitch", "SingSize"
			}, null, null, null)
		}));
	}
}
