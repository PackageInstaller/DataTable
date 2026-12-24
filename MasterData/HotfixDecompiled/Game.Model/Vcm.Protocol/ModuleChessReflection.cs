namespace Vcm.Protocol
{
	public static class ModuleChessReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static ModuleChessReflection()
		{
			string[] array = new string[19];
			array[ExprUtility.Multiply((-1691519837), (0))] = "Ch9tb2R1bGVfcHJvdG8vbW9kdWxlX2NoZXNzLnByb3RvEgx2Y20ucHJvdG9j";
			array[1] = "b2waEXBicF9vcHRpb25zLnByb3RvGhFjb21tb25fZGF0YS5wcm90byIyChVa";
			array[2] = "b25lQ2hlc3NCYWdDaGVzc0luZm8SCgoCaWQYASABKAUSDQoFbGV2ZWwYAiAB";
			array[3] = "KAUiXAoTWm9uZUNoZXNzQmFnQmFnSW5mbxI3CgpjaGVzc19saXN0GAEgAygL";
			array[ExprUtility.Add((2018297415), (-2018297411))] = "MiMudmNtLnByb3RvY29sLlpvbmVDaGVzc0JhZ0NoZXNzSW5mbxIMCgRuYW1l";
			array[5] = "GAIgASgJIkcKEFpvbmVDaGVzc0JhZ0luZm8SMwoIYmFnX2xpc3QYASADKAsy";
			array[6] = "IS52Y20ucHJvdG9jb2wuWm9uZUNoZXNzQmFnQmFnSW5mbyIVChNab25lQ2hl";
			array[7] = "c3NCYWdJbmZvUmVxIm0KFFpvbmVDaGVzc0JhZ0luZm9SZXNwEicKCHJldF9p";
			array[8] = "bmZvGAEgASgLMhUudmNtLnByb3RvY29sLlJldEluZm8SLAoEaW5mbxgCIAEo";
			array[9] = "CzIeLnZjbS5wcm90b2NvbC5ab25lQ2hlc3NCYWdJbmZvIikKFVpvbmVDaGVz";
			array[10] = "c0JhZ1VubG9ja1JlcRIQCghiYWdfc2xvdBgBIAEoBSKgAQoWWm9uZUNoZXNz";
			array[11] = "QmFnVW5sb2NrUmVzcBInCghyZXRfaW5mbxgBIAEoCzIVLnZjbS5wcm90b2Nv";
			array[12] = "bC5SZXRJbmZvEiwKBGluZm8YAiABKAsyHi52Y20ucHJvdG9jb2wuWm9uZUNo";
			array[13] = "ZXNzQmFnSW5mbxIvCgxhd2FyZF9ub3RpZnkYAyABKAsyGS52Y20ucHJvdG9j";
			array[ExprUtility.Add((1343776737), (-1343776723))] = "b2wuQXdhcmROb3RpZnkiNwoVWm9uZUNoZXNzQmFnUmVuYW1lUmVxEhAKCGJh";
			array[0x7FE0CA88 ^ 2145438343] = "Z19zbG90GAEgASgFEgwKBG5hbWUYAiABKAkiYQoWWm9uZUNoZXNzQmFnUmVu";
			array[16] = "YW1lUmVzcBInCghyZXRfaW5mbxgBIAEoCzIVLnZjbS5wcm90b2NvbC5SZXRJ";
			array[17] = "bmZvEhAKCGJhZ19zbG90GAIgASgFEgwKBG5hbWUYAyABKAlCGZKCGRVjb21f";
			array[18] = "aW5jbHVkZS9jb21fZGVmLmhiBnByb3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[2];
			array3[ExprUtility.Multiply((-1691519837), (0))] = PbpOptionsReflection.Descriptor;
			array3[1] = CommonDataReflection.Descriptor;
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[9];
			int num = 0;
			Type typeFromHandle = typeof(ZoneChessBagChessInfo);
			MessageParser<ZoneChessBagChessInfo> parser = ZoneChessBagChessInfo.Parser;
			string[] array5 = new string[2];
			array5[0] = "Id";
			array5[1] = "Level";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = ExprUtility.Xor((-2097817526), (-2097817525));
			Type typeFromHandle2 = typeof(ZoneChessBagBagInfo);
			MessageParser<ZoneChessBagBagInfo> parser2 = ZoneChessBagBagInfo.Parser;
			string[] array6 = new string[2];
			array6[ExprUtility.Multiply((-1691519837), (0))] = "ChessList";
			array6[1] = "Name";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			int num3 = 2;
			Type typeFromHandle3 = typeof(ZoneChessBagInfo);
			MessageParser<ZoneChessBagInfo> parser3 = ZoneChessBagInfo.Parser;
			string[] array7 = new string[1];
			array7[0] = "BagList";
			array4[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array7, null, null, null, null);
			array4[3] = new GeneratedClrTypeInfo(typeof(ZoneChessBagInfoReq), ZoneChessBagInfoReq.Parser, null, null, null, null, null);
			int num4 = 4;
			Type typeFromHandle4 = typeof(ZoneChessBagInfoResp);
			MessageParser<ZoneChessBagInfoResp> parser4 = ZoneChessBagInfoResp.Parser;
			string[] array8 = new string[2];
			array8[0] = "RetInfo";
			array8[1] = "Info";
			array4[num4] = new GeneratedClrTypeInfo(typeFromHandle4, parser4, array8, null, null, null, null);
			int num5 = 5;
			Type typeFromHandle5 = typeof(ZoneChessBagUnlockReq);
			MessageParser<ZoneChessBagUnlockReq> parser5 = ZoneChessBagUnlockReq.Parser;
			string[] array9 = new string[1];
			array9[0] = "BagSlot";
			array4[num5] = new GeneratedClrTypeInfo(typeFromHandle5, parser5, array9, null, null, null, null);
			int num6 = 6;
			Type typeFromHandle6 = typeof(ZoneChessBagUnlockResp);
			MessageParser<ZoneChessBagUnlockResp> parser6 = ZoneChessBagUnlockResp.Parser;
			string[] array10 = new string[3];
			array10[ExprUtility.Multiply((-1691519837), (0))] = "RetInfo";
			array10[ExprUtility.Xor((-2097817526), (-2097817525))] = "Info";
			array10[2] = "AwardNotify";
			array4[num6] = new GeneratedClrTypeInfo(typeFromHandle6, parser6, array10, null, null, null, null);
			int num7 = 7;
			Type typeFromHandle7 = typeof(ZoneChessBagRenameReq);
			MessageParser<ZoneChessBagRenameReq> parser7 = ZoneChessBagRenameReq.Parser;
			string[] array11 = new string[2];
			array11[ExprUtility.Multiply((-1691519837), (0))] = "BagSlot";
			array11[1] = "Name";
			array4[num7] = new GeneratedClrTypeInfo(typeFromHandle7, parser7, array11, null, null, null, null);
			int num8 = 8;
			Type typeFromHandle8 = typeof(ZoneChessBagRenameResp);
			MessageParser<ZoneChessBagRenameResp> parser8 = ZoneChessBagRenameResp.Parser;
			string[] array12 = new string[3];
			array12[ExprUtility.Multiply((-1691519837), (0))] = "RetInfo";
			array12[1] = "BagSlot";
			array12[2] = "Name";
			array4[num8] = new GeneratedClrTypeInfo(typeFromHandle8, parser8, array12, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
