using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class EveryDaySignReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static EveryDaySignReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChJFdmVyeURheVNpZ24ucHJvdG8SG0JsYWNrSmFjay5Qcm9qZWN0VS5Qcm90\r\n            b2NvbBoSQ29tbW9uRGVmaW5lLnByb3RvIhEKD0V2ZXJ5RGF5U2lnblJlcSK0\r\n            AQoPRXZlcnlEYXlTaWduQWNrEg4KBlJlc3VsdBgBIAEoBRISCgpTaWduZWRZ\r\n            ZWFyGAIgASgFEhMKC1NpZ25lZE1vbnRoGAMgASgFEhEKCVNpZ25lZERheRgE\r\n            IAEoBRISCgpTaWduZWREYXlzGAUgASgFEkEKDFNpZ25lZFJld2FyZBgGIAEo\r\n            CzIrLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5m\r\n            b2IGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(EveryDaySignReq), EveryDaySignReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(EveryDaySignAck), EveryDaySignAck.Parser, new string[6] { "Result", "SignedYear", "SignedMonth", "SignedDay", "SignedDays", "SignedReward" }, null, null, null)
		}));
	}
}
