namespace Vcm.Protocol
{
	public static class ModuleFriendReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static ModuleFriendReflection()
		{
			string[] array = new string[31];
			array[0] = "CiBtb2R1bGVfcHJvdG8vbW9kdWxlX2ZyaWVuZC5wcm90bxIMdmNtLnByb3Rv";
			array[1] = "Y29sGhFwYnBfb3B0aW9ucy5wcm90bxoRY29tbW9uX2RhdGEucHJvdG8iQwoU";
			array[2] = "Wm9uZUZyaWVuZEdldExpc3RSZXESDAoEdHlwZRgBIAEoBRIOCgZvZmZzZXQY";
			array[3] = "AiABKAUSDQoFbGltaXQYAyABKAUiiAEKFVpvbmVGcmllbmRHZXRMaXN0UmVz";
			array[4] = "cBInCghyZXRfaW5mbxgBIAEoCzIVLnZjbS5wcm90b2NvbC5SZXRJbmZvEjMK";
			array[5] = "CWxpc3RfaXRlbRgCIAMoCzIgLnZjbS5wcm90b2NvbC5ab25lRnJpZW5kTGlz";
			array[6] = "dEl0ZW0SEQoJdG90YWxfY250GAMgASgNIj4KE1pvbmVGcmllbmRTZWFyY2hS";
			array[7] = "ZXESDAoEdHlwZRgBIAEoBRILCgNnaWQYAiABKAQSDAoEbmFtZRgDIAEoCSJ0";
			array[8] = "ChRab25lRnJpZW5kU2VhcmNoUmVzcBInCghyZXRfaW5mbxgBIAEoCzIVLnZj";
			array[9] = "bS5wcm90b2NvbC5SZXRJbmZvEjMKCWxpc3RfaXRlbRgCIAEoCzIgLnZjbS5w";
			array[ExprUtility.Add((-201418147), (201418157))] = "cm90b2NvbC5ab25lRnJpZW5kTGlzdEl0ZW0iNQoUWm9uZUZyaWVuZE9wZXJh";
			array[11] = "dGVSZXESEAoIb3B0X3R5cGUYASABKAUSCwoDZ2lkGAIgASgEIk0KFVpvbmVG";
			array[12] = "cmllbmRPcGVyYXRlUmVzcBInCghyZXRfaW5mbxgBIAEoCzIVLnZjbS5wcm90";
			array[13] = "b2NvbC5SZXRJbmZvEgsKA2dpZBgCIAEoBCqVAgoVRW51bUZyaWVuZE9wZXJh";
			array[14] = "dGVUeXBlEiEKHUVfRlJJRU5EX09QRVJBVEVfVFlQRV9JTlZBTElEEAASHQoZ";
			array[0x7FE0CA88 ^ 2145438343] = "RV9GUklFTkRfT1BFUkFURV9UWVBFX0FERBABEiEKHUVfRlJJRU5EX09QRVJB";
			array[16] = "VEVfVFlQRV9DT05GSVJNEAISIAocRV9GUklFTkRfT1BFUkFURV9UWVBFX0RF";
			array[17] = "TEVURRADEiMKH0VfRlJJRU5EX09QRVJBVEVfVFlQRV9BRERfQkxBQ0sQBBIm";
			array[18] = "CiJFX0ZSSUVORF9PUEVSQVRFX1RZUEVfREVMRVRFX0JMQUNLEAUSKAokRV9G";
			array[19] = "UklFTkRfT1BFUkFURV9UWVBFX0NMRUFSX1JFUV9MSVNUEAYqkQEKEkVudW1G";
			array[ExprUtility.Multiply((-875938825), (1760768908))] = "cmllbmRMaXN0VHlwZRIeChpFX0ZSSUVORF9MSVNUX1RZUEVfSU5WQUxJRBAA";
			array[ExprUtility.Add((-225272162), (225272183))] = "Eh0KGUVfRlJJRU5EX0xJU1RfVFlQRV9GUklFTkQQARIeChpFX0ZSSUVORF9M";
			array[22] = "SVNUX1RZUEVfUkVRVUVTVBACEhwKGEVfRlJJRU5EX0xJU1RfVFlQRV9CTEFD";
			array[23] = "SxADKnUKFEVudW1GcmllbmRTZWFyY2hUeXBlEiAKHEVfRlJJRU5EX1NFQVJD";
			array[24] = "SF9UWVBFX0lOVkFMSUQQABIcChhFX0ZSSUVORF9TRUFSQ0hfVFlQRV9HSUQQ";
			array[25] = "ARIdChlFX0ZSSUVORF9TRUFSQ0hfVFlQRV9OQU1FEAIqtwEKFEVudW1Gcmll";
			array[26] = "bmROb3RpZnlUeXBlEiAKHEVfRlJJRU5EX05PVElGWV9UWVBFX0lOVkFMSUQQ";
			array[ExprUtility.Xor((1715253908), (1715253903))] = "ABIdChlFX0ZSSUVORF9OT1RJRllfVFlQRV9MSVNUEAESHAoYRV9GUklFTkRf";
			array[28] = "Tk9USUZZX1RZUEVfQUREEAISHwobRV9GUklFTkRfTk9USUZZX1RZUEVfQUND";
			array[ExprUtility.Xor((886044102), (886044123))] = "RVBUEAMSHwobRV9GUklFTkRfTk9USUZZX1RZUEVfREVMRVRFEARiBnByb3Rv";
			array[0x23965891 ^ 597055631] = "Mw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[2];
			array3[ExprUtility.Multiply((-1691519837), (0))] = PbpOptionsReflection.Descriptor;
			array3[1] = CommonDataReflection.Descriptor;
			Type[] array4 = new Type[4];
			array4[0] = typeof(EnumFriendOperateType);
			array4[1] = typeof(EnumFriendListType);
			array4[2] = typeof(EnumFriendSearchType);
			array4[3] = typeof(EnumFriendNotifyType);
			GeneratedClrTypeInfo[] array5 = new GeneratedClrTypeInfo[6];
			int num = 0;
			Type typeFromHandle = typeof(ZoneFriendGetListReq);
			MessageParser<ZoneFriendGetListReq> parser = ZoneFriendGetListReq.Parser;
			string[] array6 = new string[3];
			array6[ExprUtility.Multiply((-1691519837), (0))] = "Type";
			array6[1] = "Offset";
			array6[2] = "Limit";
			array5[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array6, null, null, null, null);
			int num2 = 1;
			Type typeFromHandle2 = typeof(ZoneFriendGetListResp);
			MessageParser<ZoneFriendGetListResp> parser2 = ZoneFriendGetListResp.Parser;
			string[] array7 = new string[3];
			array7[ExprUtility.Multiply((-1691519837), (0))] = "RetInfo";
			array7[1] = "ListItem";
			array7[2] = "TotalCnt";
			array5[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array7, null, null, null, null);
			int num3 = 2;
			Type typeFromHandle3 = typeof(ZoneFriendSearchReq);
			MessageParser<ZoneFriendSearchReq> parser3 = ZoneFriendSearchReq.Parser;
			string[] array8 = new string[3];
			array8[ExprUtility.Multiply((-1691519837), (0))] = "Type";
			array8[ExprUtility.Xor((-2097817526), (-2097817525))] = "Gid";
			array8[2] = "Name";
			array5[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array8, null, null, null, null);
			int num4 = 3;
			Type typeFromHandle4 = typeof(ZoneFriendSearchResp);
			MessageParser<ZoneFriendSearchResp> parser4 = ZoneFriendSearchResp.Parser;
			string[] array9 = new string[2];
			array9[0] = "RetInfo";
			array9[ExprUtility.Xor((-2097817526), (-2097817525))] = "ListItem";
			array5[num4] = new GeneratedClrTypeInfo(typeFromHandle4, parser4, array9, null, null, null, null);
			int num5 = ExprUtility.Add((2018297415), (-2018297411));
			Type typeFromHandle5 = typeof(ZoneFriendOperateReq);
			MessageParser<ZoneFriendOperateReq> parser5 = ZoneFriendOperateReq.Parser;
			string[] array10 = new string[2];
			array10[0] = "OptType";
			array10[1] = "Gid";
			array5[num5] = new GeneratedClrTypeInfo(typeFromHandle5, parser5, array10, null, null, null, null);
			int num6 = 5;
			Type typeFromHandle6 = typeof(ZoneFriendOperateResp);
			MessageParser<ZoneFriendOperateResp> parser6 = ZoneFriendOperateResp.Parser;
			string[] array11 = new string[2];
			array11[0] = "RetInfo";
			array11[1] = "Gid";
			array5[num6] = new GeneratedClrTypeInfo(typeFromHandle6, parser6, array11, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, array5)));
		}
	}
}
