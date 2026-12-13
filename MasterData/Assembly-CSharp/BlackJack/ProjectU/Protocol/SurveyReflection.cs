using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class SurveyReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static SurveyReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CgxTdXJ2ZXkucHJvdG8SG0JsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbBoS\r\n            Q29tbW9uRGVmaW5lLnByb3RvIjAKElNldFN1cnZleUlzSGlkZU50ZhIKCgJJ\r\n            ZBgBIAEoBRIOCgZJc0hpZGUYAiABKAgiRgoMTmV3U3VydmV5TnRmEjYKBlN1\r\n            cnZleRgBIAEoCzImLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9T\r\n            dXJ2ZXkiSQoPVXBkYXRlU3VydmV5TnRmEjYKBlN1cnZleRgBIAEoCzImLkJs\r\n            YWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9TdXJ2ZXkiGwoNT3BlblN1\r\n            cnZleVJlcRIKCgJJZBgBIAEoBSIrCg1PcGVuU3VydmV5QWNrEg4KBlJlc3Vs\r\n            dBgBIAEoBRIKCgJJZBgCIAEoBSIgChJHZXRTdXJ2ZXlSZXdhcmRSZXESCgoC\r\n            SWQYASABKAUiMAoSR2V0U3VydmV5UmV3YXJkQWNrEg4KBlJlc3VsdBgBIAEo\r\n            BRIKCgJJZBgCIAEoBWIGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[7]
		{
			new GeneratedClrTypeInfo(typeof(SetSurveyIsHideNtf), SetSurveyIsHideNtf.Parser, new string[2] { "Id", "IsHide" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(NewSurveyNtf), NewSurveyNtf.Parser, new string[1] { "Survey" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UpdateSurveyNtf), UpdateSurveyNtf.Parser, new string[1] { "Survey" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(OpenSurveyReq), OpenSurveyReq.Parser, new string[1] { "Id" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(OpenSurveyAck), OpenSurveyAck.Parser, new string[2] { "Result", "Id" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GetSurveyRewardReq), GetSurveyRewardReq.Parser, new string[1] { "Id" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GetSurveyRewardAck), GetSurveyRewardAck.Parser, new string[2] { "Result", "Id" }, null, null, null)
		}));
	}
}
