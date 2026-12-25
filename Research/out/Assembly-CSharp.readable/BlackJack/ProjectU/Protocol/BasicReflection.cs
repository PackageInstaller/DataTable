using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class BasicReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BasicReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CgtCYXNpYy5wcm90bxIbQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sGhJD\r\n            b21tb25EZWZpbmUucHJvdG8iWgoQUmVjb3ZlckVuZXJneU50ZhIOCgZFbmVy\r\n            Z3kYASABKAUSEQoJQm94RW5lcmd5GAIgASgFEhEKCUZsdXNoVGltZRgDIAEo\r\n            AxIQCghCb3hGbHVzaBgEIAEoCCIzCh1TZXJ2ZXJDcmVhdGVUaW1lU2V0dGxl\r\n            RG93bk50ZhISCgpDcmVhdGVUaW1lGAEgASgDIg4KDEdldEVuZXJneVJlcSJm\r\n            CgxHZXRFbmVyZ3lBY2sSDgoGUmVzdWx0GAEgASgFEg4KBkVuZXJneRgCIAEo\r\n            BRIRCglCb3hFbmVyZ3kYAyABKAUSEQoJRmx1c2hUaW1lGAQgASgDEhAKCEJv\r\n            eEZsdXNoGAUgASgIIiIKEEVuZXJneUJveE1vdmVSZXESDgoGRW5lcmd5GAIg\r\n            ASgFIjIKEEVuZXJneUJveE1vdmVBY2sSDgoGUmVzdWx0GAEgASgFEg4KBkVu\r\n            ZXJneRgCIAEoBSIjCg5SZWRQb2ludFNldFJlcRIRCglSZWRQb2ludHMYAiAD\r\n            KAUiMwoOUmVkUG9pbnRTZXRBY2sSDgoGUmVzdWx0GAEgASgFEhEKCVJlZFBv\r\n            aW50cxgCIAMoBWIGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[8]
		{
			new GeneratedClrTypeInfo(typeof(RecoverEnergyNtf), RecoverEnergyNtf.Parser, new string[4] { "Energy", "BoxEnergy", "FlushTime", "BoxFlush" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ServerCreateTimeSettleDownNtf), ServerCreateTimeSettleDownNtf.Parser, new string[1] { "CreateTime" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GetEnergyReq), GetEnergyReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(GetEnergyAck), GetEnergyAck.Parser, new string[5] { "Result", "Energy", "BoxEnergy", "FlushTime", "BoxFlush" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(EnergyBoxMoveReq), EnergyBoxMoveReq.Parser, new string[1] { "Energy" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(EnergyBoxMoveAck), EnergyBoxMoveAck.Parser, new string[2] { "Result", "Energy" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RedPointSetReq), RedPointSetReq.Parser, new string[1] { "RedPoints" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RedPointSetAck), RedPointSetAck.Parser, new string[2] { "Result", "RedPoints" }, null, null, null)
		}));
	}
}
