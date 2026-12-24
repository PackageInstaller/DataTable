namespace Cfg.Chessbagconf
{
	public static class CfgChessbagconfReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgChessbagconfReflection()
		{
			string[] array = new string[8];
			array[ExprUtility.Multiply((-1691519837), (0))] = "Chtjb25mL2NmZ19jaGVzc2JhZ2NvbmYucHJvdG8SEGNmZy5jaGVzc2JhZ2Nv";
			array[1] = "bmYijAEKDUNDaGVzc0JhZ0NvbmYSEgoKQ2hlc3NCYWdJZBgBIAEoBRIXCg9C";
			array[2] = "YWdVbmxvY2tJdGVtSWQYAiABKAUSFgoOQmFnVW5sb2NrUHJpY2UYAyABKAUS";
			array[3] = "NgoNQ2hlc3NJbmZvTGlzdBgEIAMoCzIbLmNmZy5jaGVzc2JhZ2NvbmYuQ2hl";
			array[4] = "c3NJbmZvQgIQACI2CglDaGVzc0luZm8SDwoHQ2hlc3NJZBgBIAEoBRIYChBj";
			array[5] = "aGVzc1VubG9ja1ByaWNlGAIgASgFIkgKDlRiQ2hlc3NCYWdDb25mEjYKCWRh";
			array[6] = "dGFfbGlzdBgBIAMoCzIfLmNmZy5jaGVzc2JhZ2NvbmYuQ0NoZXNzQmFnQ29u";
			array[7] = "ZkICEABiBnByb3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[ExprUtility.Multiply((-1691519837), (0))];
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[3];
			int num = ExprUtility.Multiply((-1691519837), (0));
			System.Type typeFromHandle = typeof(CChessBagConf);
			MessageParser<CChessBagConf> parser = Cfg.Chessbagconf.CChessBagConf.Parser;
			string[] array5 = new string[ExprUtility.Add((2018297415), (-2018297411))];
			array5[0] = "ChessBagId";
			array5[ExprUtility.Xor((-2097817526), (-2097817525))] = "BagUnlockItemId";
			array5[2] = "BagUnlockPrice";
			array5[3] = "ChessInfoList";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = 1;
			System.Type typeFromHandle2 = typeof(ChessInfo);
			MessageParser<ChessInfo> parser2 = Cfg.Chessbagconf.ChessInfo.Parser;
			string[] array6 = new string[2];
			array6[0] = "ChessId";
			array6[1] = "ChessUnlockPrice";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			int num3 = 2;
			System.Type typeFromHandle3 = typeof(TbChessBagConf);
			MessageParser<TbChessBagConf> parser3 = Cfg.Chessbagconf.TbChessBagConf.Parser;
			string[] array7 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array7[0] = "DataList";
			array4[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array7, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
