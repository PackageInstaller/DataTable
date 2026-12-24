namespace Vcm.Protocol
{
	public static class ModuleChatReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static ModuleChatReflection()
		{
			string[] array = new string[10];
			array[0] = "Ch5tb2R1bGVfcHJvdG8vbW9kdWxlX2NoYXQucHJvdG8SDHZjbS5wcm90b2Nv";
			array[1] = "bBoRcGJwX29wdGlvbnMucHJvdG8aEWNvbW1vbl9kYXRhLnByb3RvIkIKD1pv";
			array[2] = "bmVDaGF0U2VuZFJlcRIvCghjaGF0X21zZxgBIAEoCzIdLnZjbS5wcm90b2Nv";
			array[3] = "bC5ab25lQ2hhdEluZm9Nc2cibAoQWm9uZUNoYXRTZW5kUmVzcBInCghyZXRf";
			array[4] = "aW5mbxgBIAEoCzIVLnZjbS5wcm90b2NvbC5SZXRJbmZvEi8KCGNoYXRfbXNn";
			array[5] = "GAIgASgLMh0udmNtLnByb3RvY29sLlpvbmVDaGF0SW5mb01zZypICg9FbnVt";
			array[6] = "Q2hhdENoYW5uZWwSGgoWRV9DSEFUX0NIQU5ORUxfSU5WQUxJRBAAEhkKFUVf";
			array[7] = "Q0hBVF9DSEFOTkVMX0ZSSUVORBABKkcKD0VudW1DaGF0TXNnVHlwZRIbChdF";
			array[8] = "X0NIQVRfTVNHX1RZUEVfSU5WQUxJRBAAEhcKE0VfQ0hBVF9NU0dfVFlQRV9N";
			array[9] = "U0cQAWIGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[2];
			array3[0] = PbpOptionsReflection.Descriptor;
			array3[1] = CommonDataReflection.Descriptor;
			Type[] array4 = new Type[2];
			array4[0] = typeof(EnumChatChannel);
			array4[1] = typeof(EnumChatMsgType);
			GeneratedClrTypeInfo[] array5 = new GeneratedClrTypeInfo[2];
			int num = ExprUtility.Multiply((-1691519837), (0));
			Type typeFromHandle = typeof(ZoneChatSendReq);
			MessageParser<ZoneChatSendReq> parser = ZoneChatSendReq.Parser;
			string[] array6 = new string[1];
			array6[0] = "ChatMsg";
			array5[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array6, null, null, null, null);
			int num2 = 1;
			Type typeFromHandle2 = typeof(ZoneChatSendResp);
			MessageParser<ZoneChatSendResp> parser2 = ZoneChatSendResp.Parser;
			string[] array7 = new string[2];
			array7[ExprUtility.Multiply((-1691519837), (0))] = "RetInfo";
			array7[1] = "ChatMsg";
			array5[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array7, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, array5)));
		}
	}
}
