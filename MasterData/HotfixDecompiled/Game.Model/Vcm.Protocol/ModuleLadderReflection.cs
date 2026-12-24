namespace Vcm.Protocol
{
	public static class ModuleLadderReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static ModuleLadderReflection()
		{
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "CiBtb2R1bGVfcHJvdG8vbW9kdWxlX2xhZGRlci5wcm90bxIMdmNtLnByb3Rv";
			array[1] = "Y29sGhFjb21tb25fZGF0YS5wcm90byI/Chtab25lTGFkZGVyU2V0R2xvcnlN";
			array[2] = "ZW1vcnlSZXESDwoHdGVhbV9pZBgBIAEoBRIPCgdzbG90X2lkGAIgASgFIkcK";
			array[3] = "HFpvbmVMYWRkZXJTZXRHbG9yeU1lbW9yeVJlc3ASJwoIcmV0X2luZm8YASAB";
			array[4] = "KAsyFS52Y20ucHJvdG9jb2wuUmV0SW5mb2IGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[1];
			array3[0] = CommonDataReflection.Descriptor;
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[2];
			int num = 0;
			Type typeFromHandle = typeof(ZoneLadderSetGloryMemoryReq);
			MessageParser<ZoneLadderSetGloryMemoryReq> parser = ZoneLadderSetGloryMemoryReq.Parser;
			string[] array5 = new string[2];
			array5[0] = "TeamId";
			array5[1] = "SlotId";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = 1;
			Type typeFromHandle2 = typeof(ZoneLadderSetGloryMemoryResp);
			MessageParser<ZoneLadderSetGloryMemoryResp> parser2 = ZoneLadderSetGloryMemoryResp.Parser;
			string[] array6 = new string[1];
			array6[0] = "RetInfo";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
