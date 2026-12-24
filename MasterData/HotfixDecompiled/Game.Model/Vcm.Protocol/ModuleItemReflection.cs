namespace Vcm.Protocol
{
	public static class ModuleItemReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static ModuleItemReflection()
		{
			string[] array = new string[17];
			array[ExprUtility.Multiply((-1691519837), (0))] = "Ch5tb2R1bGVfcHJvdG8vbW9kdWxlX2l0ZW0ucHJvdG8SDHZjbS5wcm90b2Nv";
			array[1] = "bBoRcGJwX29wdGlvbnMucHJvdG8aEWNvbW1vbl9kYXRhLnByb3RvIhQKElpv";
			array[2] = "bmVJdGVtQXJyYW5nZVJlcSI+ChNab25lSXRlbUFycmFuZ2VSZXNwEicKCHJl";
			array[3] = "dF9pbmZvGAEgASgLMhUudmNtLnByb3RvY29sLlJldEluZm8iPAoWWm9uZUl0";
			array[4] = "ZW1DbGVhclJlY2VudFJlcRIQCghiYWdfdHlwZRgBIAEoBRIQCghwb3NfbGlz";
			array[5] = "dBgCIAMoBSJCChdab25lSXRlbUNsZWFyUmVjZW50UmVzcBInCghyZXRfaW5m";
			array[6] = "bxgBIAEoCzIVLnZjbS5wcm90b2NvbC5SZXRJbmZvIlYKDlpvbmVJdGVtVXNl";
			array[7] = "UmVxEgsKA3BvcxgBIAEoBRIRCgl1c2VfY291bnQYAiABKAUSEAoIaXNfY2hl";
			array[8] = "Y2sYAyABKAgSEgoKaW50X3BhcmFtcxgEIAMoBSKLAQoPWm9uZUl0ZW1Vc2VS";
			array[9] = "ZXNwEicKCHJldF9pbmZvGAEgASgLMhUudmNtLnByb3RvY29sLlJldEluZm8S";
			array[10] = "CwoDcG9zGAIgASgNEhEKCXVzZV9jb3VudBgDIAEoBRIvCgxhd2FyZF9ub3Rp";
			array[11] = "ZnkYBCABKAsyGS52Y20ucHJvdG9jb2wuQXdhcmROb3RpZnkiIwoPWm9uZUl0";
			array[12] = "ZW1MaXN0UmVxEhAKCGJhZ190eXBlGAEgASgFIpcBChBab25lSXRlbUxpc3RS";
			array[13] = "ZXNwEicKCHJldF9pbmZvGAEgASgLMhUudmNtLnByb3RvY29sLlJldEluZm8S";
			array[ExprUtility.Add((1343776737), (-1343776723))] = "MAoRdmlydHVhbF9pdGVtX2xpc3QYAiADKAsyFS52Y20ucHJvdG9jb2wuSXRl";
			array[0x7FE0CA88 ^ 2145438343] = "bU1zZxIoCglpdGVtX2xpc3QYAyADKAsyFS52Y20ucHJvdG9jb2wuSXRlbU1z";
			array[16] = "Z0IZkoIZFWNvbV9pbmNsdWRlL2NvbV9kZWYuaGIGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[2];
			array3[ExprUtility.Multiply((-1691519837), (0))] = PbpOptionsReflection.Descriptor;
			array3[1] = CommonDataReflection.Descriptor;
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[8];
			array4[0] = new GeneratedClrTypeInfo(typeof(ZoneItemArrangeReq), ZoneItemArrangeReq.Parser, null, null, null, null, null);
			int num = ExprUtility.Xor((-2097817526), (-2097817525));
			Type typeFromHandle = typeof(ZoneItemArrangeResp);
			MessageParser<ZoneItemArrangeResp> parser = ZoneItemArrangeResp.Parser;
			string[] array5 = new string[1];
			array5[0] = "RetInfo";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = 2;
			Type typeFromHandle2 = typeof(ZoneItemClearRecentReq);
			MessageParser<ZoneItemClearRecentReq> parser2 = ZoneItemClearRecentReq.Parser;
			string[] array6 = new string[2];
			array6[ExprUtility.Multiply((-1691519837), (0))] = "BagType";
			array6[1] = "PosList";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			int num3 = 3;
			Type typeFromHandle3 = typeof(ZoneItemClearRecentResp);
			MessageParser<ZoneItemClearRecentResp> parser3 = ZoneItemClearRecentResp.Parser;
			string[] array7 = new string[1];
			array7[0] = "RetInfo";
			array4[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array7, null, null, null, null);
			int num4 = 4;
			Type typeFromHandle4 = typeof(ZoneItemUseReq);
			MessageParser<ZoneItemUseReq> parser4 = ZoneItemUseReq.Parser;
			string[] array8 = new string[4];
			array8[ExprUtility.Multiply((-1691519837), (0))] = "Pos";
			array8[1] = "UseCount";
			array8[2] = "IsCheck";
			array8[3] = "IntParams";
			array4[num4] = new GeneratedClrTypeInfo(typeFromHandle4, parser4, array8, null, null, null, null);
			int num5 = 5;
			Type typeFromHandle5 = typeof(ZoneItemUseResp);
			MessageParser<ZoneItemUseResp> parser5 = ZoneItemUseResp.Parser;
			string[] array9 = new string[4];
			array9[ExprUtility.Multiply((-1691519837), (0))] = "RetInfo";
			array9[1] = "Pos";
			array9[2] = "UseCount";
			array9[3] = "AwardNotify";
			array4[num5] = new GeneratedClrTypeInfo(typeFromHandle5, parser5, array9, null, null, null, null);
			int num6 = 6;
			Type typeFromHandle6 = typeof(ZoneItemListReq);
			MessageParser<ZoneItemListReq> parser6 = ZoneItemListReq.Parser;
			string[] array10 = new string[1];
			array10[0] = "BagType";
			array4[num6] = new GeneratedClrTypeInfo(typeFromHandle6, parser6, array10, null, null, null, null);
			int num7 = 7;
			Type typeFromHandle7 = typeof(ZoneItemListResp);
			MessageParser<ZoneItemListResp> parser7 = ZoneItemListResp.Parser;
			string[] array11 = new string[3];
			array11[0] = "RetInfo";
			array11[1] = "VirtualItemList";
			array11[2] = "ItemList";
			array4[num7] = new GeneratedClrTypeInfo(typeFromHandle7, parser7, array11, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
