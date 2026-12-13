using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class RaffleReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static RaffleReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CgxSYWZmbGUucHJvdG8SG0JsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbBoS\r\n            Q29tbW9uRGVmaW5lLnByb3RvImUKHURyYXdGcm9tUGluQmFsbFNsb3RNYWNo\r\n            aW5lUmVxEhwKFFBpbkJhbGxTbG90TWFjaGluZUlkGAEgASgFEhEKCURyYXdD\r\n            b3VudBgCIAEoBRITCgtQcml6ZVBvb2xJZBgDIAEoBSKBAwodRHJhd0Zyb21Q\r\n            aW5CYWxsU2xvdE1hY2hpbmVBY2sSDgoGUmVzdWx0GAEgASgFEhwKFFBpbkJh\r\n            bGxTbG90TWFjaGluZUlkGAIgASgFEl4KCkRyYXdSZXN1bHQYAyADKAsySi5C\r\n            bGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuRHJhd0Zyb21QaW5CYWxsU2xv\r\n            dE1hY2hpbmVBY2suRHJhd1Jlc3VsdEVudHJ5EkcKElByb0JhZ0l0ZW1JbmZv\r\n            TGlzdBgEIAMoCzIrLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9C\r\n            YWdJdGVtSW5mbxJBCgxQcml6ZVJlY29yZHMYBSADKAsyKy5CbGFja0phY2su\r\n            UHJvamVjdFUuUHJvdG9jb2wuUHJvUHJpemVSZWNvcmQSEwoLUHJpemVQb29s\r\n            SWQYBiABKAUaMQoPRHJhd1Jlc3VsdEVudHJ5EgsKA2tleRgBIAEoBRINCgV2\r\n            YWx1ZRgCIAEoBToCOAFiBnByb3RvMw=="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(DrawFromPinBallSlotMachineReq), DrawFromPinBallSlotMachineReq.Parser, new string[3] { "PinBallSlotMachineId", "DrawCount", "PrizePoolId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(DrawFromPinBallSlotMachineAck), DrawFromPinBallSlotMachineAck.Parser, new string[6] { "Result", "PinBallSlotMachineId", "DrawResult", "ProBagItemInfoList", "PrizeRecords", "PrizePoolId" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
