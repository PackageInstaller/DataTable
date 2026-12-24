namespace Cfg.Chapter
{
	public static class CfgChapterEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgChapterEnumReflection()
		{
			string[] array = new string[8];
			array[0] = "Chtjb25mL2NmZ19jaGFwdGVyX2VudW0ucHJvdG8SC2NmZy5jaGFwdGVyKooC";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "Cg9FQ2hhcHRlckV2dFR5cGUSGgoWRUNoYXB0ZXJFdnRUeXBlX05vcm1hbBAA";
			array[2] = "EhkKFUVDaGFwdGVyRXZ0VHlwZV9CZWdpbhABEhsKF0VDaGFwdGVyRXZ0VHlw";
			array[3] = "ZV9UaW1lT3V0EAISHQoZRUNoYXB0ZXJFdnRUeXBlX0JhdHRsZUVuZBADEhwK";
			array[ExprUtility.Add((2018297415), (-2018297411))] = "GEVDaGFwdGVyRXZ0VHlwZV9Sb3VuZEVuZBAEEiEKHUVDaGFwdGVyRXZ0VHlw";
			array[5] = "ZV9TcENoYXB0ZXJFeGl0EAUSIgoeRUNoYXB0ZXJFdnRUeXBlX1NwQ2hhcHRl";
			array[6] = "ckVudGVyEAYSHwobRUNoYXB0ZXJFdnRUeXBlX0JhdHRsZVBvaW50EAdiBnBy";
			array[7] = "b3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[ExprUtility.Multiply((-1691519837), (0))];
			System.Type[] array4 = new System.Type[1];
			array4[ExprUtility.Multiply((-1691519837), (0))] = typeof(EChapterEvtType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
