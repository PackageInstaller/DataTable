namespace Cfg.Common
{
	public static class CfgCommonEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgCommonEnumReflection()
		{
			string[] array = new string[39];
			array[0] = "Chpjb25mL2NmZ19jb21tb25fZW51bS5wcm90bxIKY2ZnLmNvbW1vbiqhAwoI";
			array[1] = "SWNvblR5cGUSHgoaSWNvblR5cGVfRU1QVFlfUExBQ0VIT0xERVIQABIZChJJ";
			array[2] = "Y29uVHlwZV9DaGFyYWN0ZXIQgJX1KhIWCg5JY29uVHlwZV9Ta2lsbBCA54jY";
			array[3] = "AxIUCg1JY29uVHlwZV9CdWZmEICHpw4SFAoNSWNvblR5cGVfQm9uZBCAtIkT";
			array[4] = "EhUKDkljb25UeXBlX0JvYXJkEIDaxAkSEwoMSWNvblR5cGVfTnVtEICt4gQS";
			array[5] = "GQoSSWNvblR5cGVfQ3VsdGl2YXRlEIDh6xcSJgofSWNvblR5cGVfQ3VsdGl2";
			array[6] = "YXRpb25TdGF0dXNCcmllZhDAiZEcEhQKDUljb25UeXBlX0l0ZW0QgI7OHBIf";
			array[7] = "ChhJY29uVHlwZV9BY2hpZXZlbWVudEljb24QwLbzIBIhChpJY29uVHlwZV9D";
			array[8] = "dXJyZW5jeVNtYWxsSWNvbhCAu7AhEhUKDkljb25UeXBlX0JhZGdlEMDj1SUS";
			array[9] = "GAoRSWNvblR5cGVfVGVhbUxvZ28QgOiSJhIcChVJY29uVHlwZV9UZWFtTG9n";
			array[10] = "b19CaWcQgeiSJipmCg5CdWZmU291cmNlVHlwZRIZChVCdWZmU291cmNlVHlw";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = "ZV9UYWN0aWMQABIYChRCdWZmU291cmNlVHlwZV9Ta2lsbBABEh8KG0J1ZmZT";
			array[12] = "b3VyY2VUeXBlX1NjZW5lRmVhdHVyZRACKloKDkVDb25kaXRpb25UeXBlEiQK";
			array[13] = "IEVDb25kaXRpb25UeXBlX0VNUFRZX1BMQUNFSE9MREVSEAASIgodRUNvbmRp";
			array[14] = "dGlvblR5cGVfQ1NfUFJPQkFCSUxJVFkQrk4q0AEKCkVUZXh0U3R5bGUSFQoR";
			array[0x7FE0CA88 ^ 2145438343] = "RVRleHRTdHlsZV9Db21tb24QABIfChtFVGV4dFN0eWxlX0JsYWNrTm90SW5C";
			array[16] = "YXR0bGUQARIfChtFVGV4dFN0eWxlX1doaXRlTm90SW5CYXR0bGUQAhIcChhF";
			array[17] = "VGV4dFN0eWxlX0JsYWNrSW5CYXR0bGUQAxIcChhFVGV4dFN0eWxlX1doaXRl";
			array[18] = "SW5CYXR0bGUQBBIYChRFVGV4dFN0eWxlX1ByZWJhdHRsZRAFEhMKD0VUZXh0";
			array[19] = "U3R5bGVfR3JheRAGKo4ECgpFR3JhZGVUeXBlEhUKEUVHcmFkZVR5cGVfR3Jh";
			array[20] = "ZGVGEAASFQoRRUdyYWRlVHlwZV9HcmFkZUUQAxIVChFFR3JhZGVUeXBlX0dy";
			array[ExprUtility.Add((-225272162), (225272183))] = "YWRlRBAGEhkKFUVHcmFkZVR5cGVfR3JhZGVEUGx1cxAHEhUKEUVHcmFkZVR5";
			array[22] = "cGVfR3JhZGVDEAkSGQoVRUdyYWRlVHlwZV9HcmFkZUNQbHVzEAoSFQoRRUdy";
			array[23] = "YWRlVHlwZV9HcmFkZUIQDBIZChVFR3JhZGVUeXBlX0dyYWRlQlBsdXMQDRIV";
			array[ExprUtility.Xor((-1461353317), (-1461353341))] = "ChFFR3JhZGVUeXBlX0dyYWRlQRAPEhkKFUVHcmFkZVR5cGVfR3JhZGVBUGx1";
			array[25] = "cxAQEhUKEUVHcmFkZVR5cGVfR3JhZGVTEBESFgoSRUdyYWRlVHlwZV9HcmFk";
			array[26] = "ZVNTEBMSGQoVRUdyYWRlVHlwZV9HcmFkZUZQbHVzEAESGgoWRUdyYWRlVHlw";
			array[ExprUtility.Xor((1715253908), (1715253903))] = "ZV9HcmFkZUVNaW51cxACEhkKFUVHcmFkZVR5cGVfR3JhZGVFUGx1cxAEEhoK";
			array[28] = "FkVHcmFkZVR5cGVfR3JhZGVETWludXMQBRIaChZFR3JhZGVUeXBlX0dyYWRl";
			array[29] = "Q01pbnVzEAgSGgoWRUdyYWRlVHlwZV9HcmFkZUJNaW51cxALEhoKFkVHcmFk";
			array[0x23965891 ^ 597055631] = "ZVR5cGVfR3JhZGVBTWludXMQDhIZChVFR3JhZGVUeXBlX0dyYWRlU1BsdXMQ";
			array[31] = "EiqmAQoJRUdhbWVNb2RlEhIKDkVHYW1lTW9kZV9Ob25lEAASFQoRRUdhbWVN";
			array[32] = "b2RlX0RlZmF1bHQQARISCg5FR2FtZU1vZGVfQ29vaxACEhIKDkVHYW1lTW9k";
			array[ExprUtility.Add((-1712765078), (1712765111))] = "ZV9GYXJtEAMSFwoTRUdhbWVNb2RlX0Nvb2tTdGFydBAEEhMKD0VHYW1lTW9k";
			array[34] = "ZV9EcmVhbRAFEhgKFEVHYW1lTW9kZV9GYXJtTWV0cmljEAcqsgEKCkVTY2Vu";
			array[35] = "ZVR5cGUSEwoPRVNjZW5lVHlwZV9Ob25lEAASFgoSRVNjZW5lVHlwZV9EZWZh";
			array[36] = "dWx0EAESEwoPRVNjZW5lVHlwZV9Cb290EAISFAoQRVNjZW5lVHlwZV9Mb2Ji";
			array[37] = "eRADEhUKEUVTY2VuZVR5cGVfQmF0dGxlEAQSGQoVRVNjZW5lVHlwZV9TdG9y";
			array[38] = "eURlYnVnEFoSGgoWRVNjZW5lVHlwZV9FZmZlY3REZWJ1ZxBbYgZwcm90bzM=";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[ExprUtility.Multiply((-1691519837), (0))];
			System.Type[] array4 = new System.Type[7];
			array4[ExprUtility.Multiply((-1691519837), (0))] = typeof(IconType);
			array4[1] = typeof(BuffSourceType);
			array4[2] = typeof(EConditionType);
			array4[3] = typeof(ETextStyle);
			array4[4] = typeof(EGradeType);
			array4[5] = typeof(EGameMode);
			array4[6] = typeof(ESceneType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
