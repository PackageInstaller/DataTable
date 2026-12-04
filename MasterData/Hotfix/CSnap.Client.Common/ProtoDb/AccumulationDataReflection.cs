using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class AccumulationDataReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static AccumulationDataReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChpkYi9hY2N1bXVsYXRpb25fZGF0YS5wcm90bxIIcHJvdG9fZGIilwEKFFVz" + "ZXJBY2N1bXVsYXRpb25EYXRhEjYKBGRhdGEYASADKAsyKC5wcm90b19kYi5V" + "c2VyQWNjdW11bGF0aW9uRGF0YS5EYXRhRW50cnkaRwoJRGF0YUVudHJ5EgsK" + "A2tleRgBIAEoBRIpCgV2YWx1ZRgCIAEoCzIaLnByb3RvX2RiLkFjY3VtdWxh" + "dGlvbkRhdGE6AjgBIp0BChBBY2N1bXVsYXRpb25EYXRhEg4KBmludFZhbBgB" + "IAEoAxISCgppbnRMaXN0VmFsGAIgAygDEjYKBm1hcFZhbBgDIAMoCzImLnBy" + "b3RvX2RiLkFjY3VtdWxhdGlvbkRhdGEuTWFwVmFsRW50cnkaLQoLTWFwVmFs" + "RW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgDOgI4AUITWhFweC9w" + "cm90by9wcm90b19kYmIGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(UserAccumulationData), UserAccumulationData.Parser, new string[1] { "Data" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(AccumulationData), AccumulationData.Parser, new string[3] { "IntVal", "IntListVal", "MapVal" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
