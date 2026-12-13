using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCooperateAttackPerformanceReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCooperateAttackPerformanceReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CipDb25maWdEYXRhQ29vcGVyYXRlQXR0YWNrUGVyZm9ybWFuY2UucHJvdG8S\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIvIBCiRDb25maWdEYXRhQ29vcGVyYXRl\n            QXR0YWNrUGVyZm9ybWFuY2USCgoCSUQYAiABKAUSOgoNQ29vcGVyYXRlVHlw\n            ZRgDIAEoDjIjLkJsYWNrSmFjay5Db25maWdEYXRhLkNvb3BlcmF0ZVR5cGUS\n            GQoRRHJhbWFCZWhhdmlvck5hbWUYBCABKAkSFwoPRHJhbWFCZWh2aW9ySWRz\n            GAUgAygFEg8KB09mZnNldFgYBiABKAUSDwoHT2Zmc2V0WRgHIAEoBRIPCgdP\n            ZmZzZXRaGAggASgFEhsKE092ZXJyaWRlSGl0RWZmZWN0SWQYCSABKAViBnBy\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCooperateAttackPerformance), ConfigDataCooperateAttackPerformance.Parser, new string[8] { "ID", "CooperateType", "DramaBehaviorName", "DramaBehviorIds", "OffsetX", "OffsetY", "OffsetZ", "OverrideHitEffectId" }, null, null, null)
		}));
	}
}
