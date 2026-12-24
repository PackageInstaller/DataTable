namespace Cfg.Board
{
	public static class CfgBoardEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgBoardEnumReflection()
		{
			string[] array = new string[0x21E7AF9D ^ 568831959];
			array[ExprUtility.Multiply((-1691519837), (0))] = "Chljb25mL2NmZ19ib2FyZF9lbnVtLnByb3RvEgljZmcuYm9hcmQqsAEKCUVT";
			array[1] = "bG90VHlwZRIRCg1FU2xvdFR5cGVfTmFuEAASEQoNRVNsb3RUeXBlX0FsbBAB";
			array[2] = "EhUKEUVTbG90VHlwZV9GZWF0dXJlEAISFwoTRVNsb3RUeXBlX0NoYXJhY3Rl";
			array[3] = "chADEhQKEEVTbG90VHlwZV9UYWN0aWMQBBIeChpFU2xvdFR5cGVfQ2hhcmFj";
			array[4] = "dGVyRmVhdHVyZRAFEhcKE0VTbG90VHlwZV9IZXJvU2tpbGwQBiq6AQoJRUNl";
			array[5] = "bGxUeXBlEhUKEUVDZWxsVHlwZV9GZWF0dXJlEAASFwoTRUNlbGxUeXBlX0No";
			array[6] = "YXJhY3RlchABEhQKEEVDZWxsVHlwZV9UYWN0aWMQAhIeChpFQ2VsbFR5cGVf";
			array[7] = "Q2hhcmFjdGVyRmVhdHVyZRADEhEKDUVDZWxsVHlwZV9OYW4QBBIXChNFQ2Vs";
			array[8] = "bFR5cGVfSGVyb1NraWxsEAUSGwoXRUNlbGxUeXBlX0Zha2VDaGFyYWN0ZXIQ";
			array[9] = "BiqVAQoORUNoZXNzVGFnQ29sb3ISGwoXRUNoZXNzVGFnQ29sb3JfQWxsQ29s";
			array[ExprUtility.Add((-201418147), (201418157))] = "b3IQABIYChRFQ2hlc3NUYWdDb2xvcl9CbG9jaxABEhgKFEVDaGVzc1RhZ0Nv";
			array[11] = "bG9yX0RvZGdlEAISGAoURUNoZXNzVGFnQ29sb3JfRm9jdXMQAxIYChRFQ2hl";
			array[12] = "c3NUYWdDb2xvcl9DcnVzaBAEKv0BCglFQ2hlc3NUYWcSFAoQRUNoZXNzVGFn";
			array[13] = "X0FsbFRhZxAAEhMKD0VDaGVzc1RhZ19CbG9jaxABEhMKD0VDaGVzc1RhZ19E";
			array[ExprUtility.Add((1343776737), (-1343776723))] = "b2RnZRACEhMKD0VDaGVzc1RhZ19Gb2N1cxADEhMKD0VDaGVzc1RhZ19DcnVz";
			array[ExprUtility.Xor((2145438344), (2145438343))] = "aBAEEhMKDkVDaGVzc1RhZ19NYWluEOkHEhYKEUVDaGVzc1RhZ19TdXBwb3J0";
			array[16] = "EOoHEhUKEEVDaGVzc1RhZ19DaGFuZ2UQ6wcSEwoORUNoZXNzVGFnX0J1ZmYQ";
			array[17] = "7AcSFgoRRUNoZXNzVGFnX0RlYWRFbmQQ7QcSFQoQRUNoZXNzVGFnX1RhY3Rp";
			array[18] = "YxDRDyr1BwoJRUNlbGxCdWZmEhEKDUVDZWxsQnVmZl9OYW4QABIVChFFQ2Vs";
			array[ExprUtility.Add((-603827156), (603827175))] = "bEJ1ZmZfRGVmYXVsdBABEhoKFUVDZWxsQnVmZl9DaGFyYWN0ZXJfMRCRThIY";
			array[20] = "ChJFQ2VsbEJ1ZmZfVGFjdGljXzEQoZwBEhsKFUVDZWxsQnVmZl9IZXJvU2tp";
			array[ExprUtility.Add((-225272162), (225272183))] = "bGxfMRCx6gESFgoQRUNlbGxCdWZmX0lnbm9yZRCfjQYSEwoNRUNlbGxCdWZm";
			array[22] = "X0FueRCgjQYSHgoYRUNlbGxCdWZmX1Z0dWJlclJlZ2lvbjI2ENq4AhIeChhF";
			array[23] = "Q2VsbEJ1ZmZfVnR1YmVyUmVnaW9uNDYQ7rgCEh4KGEVDZWxsQnVmZl9WdHVi";
			array[24] = "ZXJSZWdpb241MBDyuAISHgoYRUNlbGxCdWZmX1Z0dWJlclJlZ2lvbjUyEPS4";
			array[25] = "AhIeChhFQ2VsbEJ1ZmZfVnR1YmVyUmVnaW9uNTMQ9bgCEh4KGEVDZWxsQnVm";
			array[26] = "Zl9WdHViZXJSZWdpb242NRCBuQISHgoYRUNlbGxCdWZmX1Z0dWJlclJlZ2lv";
			array[0x663CB294 ^ 1715253903] = "bjQ3EO+4AhIeChhFQ2VsbEJ1ZmZfVnR1YmVyUmVnaW9uNTQQ9rgCEh4KGEVD";
			array[28] = "ZWxsQnVmZl9WdHViZXJSZWdpb241NRD3uAISHgoYRUNlbGxCdWZmX1Z0dWJl";
			array[ExprUtility.Xor((886044102), (886044123))] = "clJlZ2lvbjU2EPi4AhIeChhFQ2VsbEJ1ZmZfVnR1YmVyUmVnaW9uNTcQ+bgC";
			array[ExprUtility.Xor((597055633), (597055631))] = "Eh4KGEVDZWxsQnVmZl9WdHViZXJSZWdpb241ORD7uAISHgoYRUNlbGxCdWZm";
			array[31] = "X1Z0dWJlclJlZ2lvbjYxEP24AhIeChhFQ2VsbEJ1ZmZfVnR1YmVyUmVnaW9u";
			array[32] = "NjQQgLkCEh4KGEVDZWxsQnVmZl9WdHViZXJSZWdpb243MBCGuQISHgoYRUNl";
			array[33] = "bGxCdWZmX1Z0dWJlclJlZ2lvbjY5EIW5AhIeChhFQ2VsbEJ1ZmZfVnR1YmVy";
			array[34] = "UmVnaW9uNjAQ/LgCEh4KGEVDZWxsQnVmZl9WdHViZXJSZWdpb240OBDwuAIS";
			array[35] = "HgoYRUNlbGxCdWZmX1Z0dWJlclJlZ2lvbjQ5EPG4AhIeChhFQ2VsbEJ1ZmZf";
			array[36] = "VnR1YmVyUmVnaW9uNTEQ87gCEh4KGEVDZWxsQnVmZl9WdHViZXJSZWdpb241";
			array[37] = "OBD6uAISHgoYRUNlbGxCdWZmX1Z0dWJlclJlZ2lvbjYyEP64AhIeChhFQ2Vs";
			array[38] = "bEJ1ZmZfVnR1YmVyUmVnaW9uNjMQ/7gCEh4KGEVDZWxsQnVmZl9WdHViZXJS";
			array[ExprUtility.Add((211491680), (-211491641))] = "ZWdpb242NhCCuQISHgoYRUNlbGxCdWZmX1Z0dWJlclJlZ2lvbjY3EIO5AhIe";
			array[40] = "ChhFQ2VsbEJ1ZmZfVnR1YmVyUmVnaW9uNjgQhLkCKl0KDUVBdHRyU2hvd1R5";
			array[ExprUtility.Add((589979090), (-589979049))] = "cGUSGAoURUF0dHJTaG93VHlwZV9Ob3JhbWwQABIXChNFQXR0clNob3dUeXBl";
			array[ExprUtility.Add((-890109571), (890109613))] = "X0JvbnVzEAESGQoVRUF0dHJTaG93VHlwZV9BZ2FpbnN0EAIqfgoLRVJhcml0";
			array[ExprUtility.Xor((-239410172), (-239410129))] = "eVR5cGUSEwoPRVJhcml0eVR5cGVfTmFuEAASFgoSRVJhcml0eVR5cGVfTm9y";
			array[44] = "bWFsEAESFAoQRVJhcml0eVR5cGVfUmFyZRACEhQKEEVSYXJpdHlUeXBlX0Vw";
			array[45] = "aWMQAxIWChJFUmFyaXR5VHlwZV9MZWdlbmQQBCqKAQoQRUJvYXJkUmFyaXR5";
			array[46] = "VHlwZRIWChJFQm9hcmRSYXJpdHlUeXBlX0QQABIWChJFQm9hcmRSYXJpdHlU";
			array[47] = "eXBlX0MQARIWChJFQm9hcmRSYXJpdHlUeXBlX0IQAhIWChJFQm9hcmRSYXJp";
			array[2107430259 ^ 0x7D9CD543] = "dHlUeXBlX0EQAxIWChJFQm9hcmRSYXJpdHlUeXBlX1MQBCqMCAoRRUNoZXNz";
			array[ExprUtility.Multiply((1701099547), (-457783901))] = "TnVtZXJpY1R5cGUSGgoWRUNoZXNzTnVtZXJpY1R5cGVfTm9uZRAAEhsKF0VD";
			array[ExprUtility.Multiply((204414885), (71198922))] = "aGVzc051bWVyaWNUeXBlX0RvZGdlEAESGwoXRUNoZXNzTnVtZXJpY1R5cGVf";
			array[51] = "QmxvY2sQAhIbChdFQ2hlc3NOdW1lcmljVHlwZV9Gb2N1cxADEhsKF0VDaGVz";
			array[52] = "c051bWVyaWNUeXBlX0NydXNoEAQSGQoVRUNoZXNzTnVtZXJpY1R5cGVfQXRr";
			array[53] = "EAUSGQoVRUNoZXNzTnVtZXJpY1R5cGVfRGVmEAYSGAoURUNoZXNzTnVtZXJp";
			array[ExprUtility.Xor((-246486711), (-246486657))] = "Y1R5cGVfSHAQBxIcChhFQ2hlc3NOdW1lcmljVHlwZV9BdGtQY3QQCBIcChhF";
			array[55] = "Q2hlc3NOdW1lcmljVHlwZV9EZWZQY3QQCRIbChdFQ2hlc3NOdW1lcmljVHlw";
			array[56] = "ZV9IcFBjdBAKEhoKFkVDaGVzc051bWVyaWNUeXBlX0hlYWwQCxIhCh1FQ2hl";
			array[57] = "c3NOdW1lcmljVHlwZV9QZW5ldHJhdGlvbhAMEh4KGkVDaGVzc051bWVyaWNU";
			array[58] = "eXBlX1Bvc2l0aXZlEA0SHQoZRUNoZXNzTnVtZXJpY1R5cGVfTWFuYUdldBAO";
			array[0x7D30D9B4 ^ 2100353423] = "Eh0KGUVDaGVzc051bWVyaWNUeXBlX01haW5BdGsQDxIgChxFQ2hlc3NOdW1l";
			array[60] = "cmljVHlwZV9TdXBwb3J0QXRrEBASJQohRUNoZXNzTnVtZXJpY1R5cGVfQWR2";
			array[61] = "YW50YWdlTW9kaWZ5EBESKAokRUNoZXNzTnVtZXJpY1R5cGVfRGlzQWR2YW50";
			array[ExprUtility.Add((982239153), (-982239091))] = "YWdlTW9kaWZ5EBISKQolRUNoZXNzTnVtZXJpY1R5cGVfU3VwcG9ydERhbWFn";
			array[63] = "ZVJlZHVjZRATEiIKHkVDaGVzc051bWVyaWNUeXBlX0RhbWFnZVJlZHVjZRAU";
			array[64] = "Eh4KGkVDaGVzc051bWVyaWNUeXBlX0RvZGdlUGN0EBUSHgoaRUNoZXNzTnVt";
			array[65] = "ZXJpY1R5cGVfQmxvY2tQY3QQFhIeChpFQ2hlc3NOdW1lcmljVHlwZV9Gb2N1";
			array[66] = "c1BjdBAXEh4KGkVDaGVzc051bWVyaWNUeXBlX0NydXNoUGN0EBgSHgoaRUNo";
			array[67] = "ZXNzTnVtZXJpY1R5cGVfQXRrTXVsdGkQGRIhCh1FQ2hlc3NOdW1lcmljVHlw";
			array[68] = "ZV9GaXhlZERtZ0FkZBAaEiQKIEVDaGVzc051bWVyaWNUeXBlX0ZpeGVkRG1n";
			array[69] = "UmVkdWNlEBsSIgoeRUNoZXNzTnVtZXJpY1R5cGVfTWFuYUdldFJhdGlvEBwS";
			array[70] = "KQolRUNoZXNzTnVtZXJpY1R5cGVfUHJlc3N1cmVQZW5ldHJhdGlvbhAdEicK";
			array[71] = "I0VDaGVzc051bWVyaWNUeXBlX0hwRGFtYWdlUmVkdWN0aW9uEB4qSgoPRVVu";
			array[72] = "bG9ja0NlbGxUeXBlEhsKF0VVbmxvY2tDZWxsVHlwZV9Gb3JtdWxhEAASGgoW";
			array[73] = "RVVubG9ja0NlbGxUeXBlX0N1c3RvbRABYgZwcm90bzM=";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[10];
			array4[0] = typeof(ESlotType);
			array4[1] = typeof(ECellType);
			array4[2] = typeof(EChessTagColor);
			array4[3] = typeof(EChessTag);
			array4[ExprUtility.Add((2018297415), (-2018297411))] = typeof(ECellBuff);
			array4[5] = typeof(EAttrShowType);
			array4[6] = typeof(ERarityType);
			array4[7] = typeof(EBoardRarityType);
			array4[8] = typeof(EChessNumericType);
			array4[9] = typeof(EUnlockCellType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
