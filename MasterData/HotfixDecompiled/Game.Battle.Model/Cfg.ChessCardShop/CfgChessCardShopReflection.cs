namespace Cfg.ChessCardShop
{
	public static class CfgChessCardShopReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgChessCardShopReflection()
		{
			string[] array = new string[23];
			array[0] = "Ch5jb25mL2NmZ19jaGVzc19jYXJkX3Nob3AucHJvdG8SE2NmZy5jaGVzc19j";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "YXJkX3Nob3AiYAoSQ0FyZW5hU2hvcENhcmRDb25mEhMKC0NhcmRHcm91cElE";
			array[2] = "GAEgASgFEjUKCENhcmRMaXN0GAIgAygLMh8uY2ZnLmNoZXNzX2NhcmRfc2hv";
			array[3] = "cC5DQ2hlc3NDYXJkQgIQACJoCgpDQ2hlc3NDYXJkEg4KBkNhcmRJRBgBIAEo";
			array[4] = "BRISCgpTaG9wQ2FyZElEGAIgASgFEhUKDU9yaWdpbmFsUHJpY2UYAyABKAUS";
			array[5] = "CwoDTnVtGAQgASgFEhIKBldlaWdodBgFIAMoBUICEAEiWAoOQ0FyZW5hU2hv";
			array[6] = "cENvbmYSCgoCSUQYASABKAUSOgoNU2hvcExldmVsTGlzdBgCIAMoCzIfLmNm";
			array[7] = "Zy5jaGVzc19jYXJkX3Nob3AuQ1Nob3BMZXZlbEICEAAigwEKCkNTaG9wTGV2";
			array[8] = "ZWwSEQoJU2hvcExldmVsGAEgASgFEhQKDFJlZnJlc2hUaW1lcxgCIAEoBRIU";
			array[9] = "CgxVcGdyYWRlVGltZXMYAyABKAUSEwoLQ2FyZEdyb3VwSUQYBCABKAUSCwoD";
			array[10] = "TnVtGAUgASgFEhQKDENhcmRMZXZlbE1heBgGIAEoBSJYCgpDQ2FyZEdyb3Vw";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = "EhMKC0NhcmRHcm91cElEGAEgASgFEjUKCENhcmRMaXN0GAIgAygLMh8uY2Zn";
			array[12] = "LmNoZXNzX2NhcmRfc2hvcC5DQ2hlc3NDYXJkQgIQACJkChRDQ3VsdGl2YXRp";
			array[13] = "b25TaG9wUnVsZRIQCghTY3JpcHRJRBgBIAEoBRI6Cg1TaG9wTGV2ZWxMaXN0";
			array[ExprUtility.Add((1343776737), (-1343776723))] = "GAIgAygLMh8uY2ZnLmNoZXNzX2NhcmRfc2hvcC5DU2hvcExldmVsQgIQACJV";
			array[0x7FE0CA88 ^ 2145438343] = "ChNUYkFyZW5hU2hvcENhcmRDb25mEj4KCWRhdGFfbGlzdBgBIAMoCzInLmNm";
			array[16] = "Zy5jaGVzc19jYXJkX3Nob3AuQ0FyZW5hU2hvcENhcmRDb25mQgIQACJNCg9U";
			array[17] = "YkFyZW5hU2hvcENvbmYSOgoJZGF0YV9saXN0GAEgAygLMiMuY2ZnLmNoZXNz";
			array[18] = "X2NhcmRfc2hvcC5DQXJlbmFTaG9wQ29uZkICEAAiRQoLVGJDYXJkR3JvdXAS";
			array[ExprUtility.Add((-603827156), (603827175))] = "NgoJZGF0YV9saXN0GAEgAygLMh8uY2ZnLmNoZXNzX2NhcmRfc2hvcC5DQ2Fy";
			array[ExprUtility.Multiply((-875938825), (1760768908))] = "ZEdyb3VwQgIQACJZChVUYkN1bHRpdmF0aW9uU2hvcFJ1bGUSQAoJZGF0YV9s";
			array[21] = "aXN0GAEgAygLMikuY2ZnLmNoZXNzX2NhcmRfc2hvcC5DQ3VsdGl2YXRpb25T";
			array[22] = "aG9wUnVsZUICEABiBnByb3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[10];
			int num = ExprUtility.Multiply((-1691519837), (0));
			System.Type typeFromHandle = typeof(CArenaShopCardConf);
			MessageParser<CArenaShopCardConf> parser = Cfg.ChessCardShop.CArenaShopCardConf.Parser;
			string[] array5 = new string[2];
			array5[0] = "CardGroupID";
			array5[1] = "CardList";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = 1;
			System.Type typeFromHandle2 = typeof(CChessCard);
			MessageParser<CChessCard> parser2 = CChessCard.Parser;
			string[] array6 = new string[5];
			array6[0] = "CardID";
			array6[ExprUtility.Xor((-2097817526), (-2097817525))] = "ShopCardID";
			array6[2] = "OriginalPrice";
			array6[3] = "Num";
			array6[ExprUtility.Add((2018297415), (-2018297411))] = "Weight";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			int num3 = 2;
			System.Type typeFromHandle3 = typeof(CArenaShopConf);
			MessageParser<CArenaShopConf> parser3 = Cfg.ChessCardShop.CArenaShopConf.Parser;
			string[] array7 = new string[2];
			array7[0] = "ID";
			array7[1] = "ShopLevelList";
			array4[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array7, null, null, null, null);
			int num4 = 3;
			System.Type typeFromHandle4 = typeof(CShopLevel);
			MessageParser<CShopLevel> parser4 = Cfg.ChessCardShop.CShopLevel.Parser;
			string[] array8 = new string[6];
			array8[ExprUtility.Multiply((-1691519837), (0))] = "ShopLevel";
			array8[1] = "RefreshTimes";
			array8[2] = "UpgradeTimes";
			array8[3] = "CardGroupID";
			array8[4] = "Num";
			array8[5] = "CardLevelMax";
			array4[num4] = new GeneratedClrTypeInfo(typeFromHandle4, parser4, array8, null, null, null, null);
			int num5 = ExprUtility.Add((2018297415), (-2018297411));
			System.Type typeFromHandle5 = typeof(CCardGroup);
			MessageParser<CCardGroup> parser5 = Cfg.ChessCardShop.CCardGroup.Parser;
			string[] array9 = new string[2];
			array9[ExprUtility.Multiply((-1691519837), (0))] = "CardGroupID";
			array9[1] = "CardList";
			array4[num5] = new GeneratedClrTypeInfo(typeFromHandle5, parser5, array9, null, null, null, null);
			int num6 = 5;
			System.Type typeFromHandle6 = typeof(CCultivationShopRule);
			MessageParser<CCultivationShopRule> parser6 = Cfg.ChessCardShop.CCultivationShopRule.Parser;
			string[] array10 = new string[2];
			array10[ExprUtility.Multiply((-1691519837), (0))] = "ScriptID";
			array10[1] = "ShopLevelList";
			array4[num6] = new GeneratedClrTypeInfo(typeFromHandle6, parser6, array10, null, null, null, null);
			int num7 = 6;
			System.Type typeFromHandle7 = typeof(TbArenaShopCardConf);
			MessageParser<TbArenaShopCardConf> parser7 = Cfg.ChessCardShop.TbArenaShopCardConf.Parser;
			string[] array11 = new string[1];
			array11[0] = "DataList";
			array4[num7] = new GeneratedClrTypeInfo(typeFromHandle7, parser7, array11, null, null, null, null);
			int num8 = 7;
			System.Type typeFromHandle8 = typeof(TbArenaShopConf);
			MessageParser<TbArenaShopConf> parser8 = Cfg.ChessCardShop.TbArenaShopConf.Parser;
			string[] array12 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array12[ExprUtility.Multiply((-1691519837), (0))] = "DataList";
			array4[num8] = new GeneratedClrTypeInfo(typeFromHandle8, parser8, array12, null, null, null, null);
			int num9 = 8;
			System.Type typeFromHandle9 = typeof(TbCardGroup);
			MessageParser<TbCardGroup> parser9 = Cfg.ChessCardShop.TbCardGroup.Parser;
			string[] array13 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array13[ExprUtility.Multiply((-1691519837), (0))] = "DataList";
			array4[num9] = new GeneratedClrTypeInfo(typeFromHandle9, parser9, array13, null, null, null, null);
			int num10 = 9;
			System.Type typeFromHandle10 = typeof(TbCultivationShopRule);
			MessageParser<TbCultivationShopRule> parser10 = Cfg.ChessCardShop.TbCultivationShopRule.Parser;
			string[] array14 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array14[0] = "DataList";
			array4[num10] = new GeneratedClrTypeInfo(typeFromHandle10, parser10, array14, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
