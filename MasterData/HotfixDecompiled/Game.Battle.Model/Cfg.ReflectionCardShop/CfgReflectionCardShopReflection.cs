namespace Cfg.ReflectionCardShop
{
	public static class CfgReflectionCardShopReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgReflectionCardShopReflection()
		{
			string[] array = new string[24];
			array[0] = "CiNjb25mL2NmZ19yZWZsZWN0aW9uX2NhcmRfc2hvcC5wcm90bxIYY2ZnLnJl";
			array[1] = "ZmxlY3Rpb25fY2FyZF9zaG9wImoKEkNBcmVuYVNob3BDYXJkQ29uZhITCgtD";
			array[2] = "YXJkR3JvdXBJRBgBIAEoBRI/CghDYXJkTGlzdBgCIAMoCzIpLmNmZy5yZWZs";
			array[3] = "ZWN0aW9uX2NhcmRfc2hvcC5DUmVmbGVjdGlvbkNhcmRCAhAAIoQBCg9DUmVm";
			array[ExprUtility.Add((2018297415), (-2018297411))] = "bGVjdGlvbkNhcmQSDgoGQ2FyZElEGAEgASgFEhIKClNob3BDYXJkSUQYAiAB";
			array[5] = "KAUSFQoNT3JpZ2luYWxQcmljZRgDIAEoBRIVCg1EZWZhdWx0VW5sb2NrGAQg";
			array[6] = "ASgFEgsKA051bRgFIAEoBRISCgZXZWlnaHQYBiADKAVCAhABIl0KDkNBcmVu";
			array[7] = "YVNob3BDb25mEgoKAklEGAEgASgFEj8KDVNob3BMZXZlbExpc3QYAiADKAsy";
			array[8] = "JC5jZmcucmVmbGVjdGlvbl9jYXJkX3Nob3AuQ1Nob3BMZXZlbEICEAAiVAoK";
			array[9] = "Q1Nob3BMZXZlbBIRCglTaG9wTGV2ZWwYASABKAUSEwoLQ2FyZEdyb3VwSUQY";
			array[10] = "AiABKAUSCwoDTnVtGAMgASgFEhEKBVVzZVBUGAQgAygFQgIQASJiCgpDQ2Fy";
			array[11] = "ZEdyb3VwEhMKC0NhcmRHcm91cElEGAEgASgFEj8KCENhcmRMaXN0GAIgAygL";
			array[12] = "MikuY2ZnLnJlZmxlY3Rpb25fY2FyZF9zaG9wLkNSZWZsZWN0aW9uQ2FyZEIC";
			array[13] = "EAAiaQoUQ0N1bHRpdmF0aW9uU2hvcFJ1bGUSEAoIU2NyaXB0SUQYASABKAUS";
			array[14] = "PwoNU2hvcExldmVsTGlzdBgCIAMoCzIkLmNmZy5yZWZsZWN0aW9uX2NhcmRf";
			array[0x7FE0CA88 ^ 2145438343] = "c2hvcC5DU2hvcExldmVsQgIQACJaChNUYkFyZW5hU2hvcENhcmRDb25mEkMK";
			array[16] = "CWRhdGFfbGlzdBgBIAMoCzIsLmNmZy5yZWZsZWN0aW9uX2NhcmRfc2hvcC5D";
			array[17] = "QXJlbmFTaG9wQ2FyZENvbmZCAhAAIlIKD1RiQXJlbmFTaG9wQ29uZhI/Cglk";
			array[18] = "YXRhX2xpc3QYASADKAsyKC5jZmcucmVmbGVjdGlvbl9jYXJkX3Nob3AuQ0Fy";
			array[19] = "ZW5hU2hvcENvbmZCAhAAIkoKC1RiQ2FyZEdyb3VwEjsKCWRhdGFfbGlzdBgB";
			array[ExprUtility.Multiply((-875938825), (1760768908))] = "IAMoCzIkLmNmZy5yZWZsZWN0aW9uX2NhcmRfc2hvcC5DQ2FyZEdyb3VwQgIQ";
			array[ExprUtility.Add((-225272162), (225272183))] = "ACJeChVUYkN1bHRpdmF0aW9uU2hvcFJ1bGUSRQoJZGF0YV9saXN0GAEgAygL";
			array[ExprUtility.Multiply((-1705688535), (-2088206810))] = "Mi4uY2ZnLnJlZmxlY3Rpb25fY2FyZF9zaG9wLkNDdWx0aXZhdGlvblNob3BS";
			array[23] = "dWxlQgIQAGIGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[10];
			int num = ExprUtility.Multiply((-1691519837), (0));
			System.Type typeFromHandle = typeof(CArenaShopCardConf);
			MessageParser<CArenaShopCardConf> parser = Cfg.ReflectionCardShop.CArenaShopCardConf.Parser;
			string[] array5 = new string[2];
			array5[0] = "CardGroupID";
			array5[ExprUtility.Xor((-2097817526), (-2097817525))] = "CardList";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = 1;
			System.Type typeFromHandle2 = typeof(CReflectionCard);
			MessageParser<CReflectionCard> parser2 = CReflectionCard.Parser;
			string[] array6 = new string[6];
			array6[ExprUtility.Multiply((-1691519837), (0))] = "CardID";
			array6[1] = "ShopCardID";
			array6[2] = "OriginalPrice";
			array6[3] = "DefaultUnlock";
			array6[4] = "Num";
			array6[5] = "Weight";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			int num3 = 2;
			System.Type typeFromHandle3 = typeof(CArenaShopConf);
			MessageParser<CArenaShopConf> parser3 = Cfg.ReflectionCardShop.CArenaShopConf.Parser;
			string[] array7 = new string[2];
			array7[ExprUtility.Multiply((-1691519837), (0))] = "ID";
			array7[1] = "ShopLevelList";
			array4[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array7, null, null, null, null);
			int num4 = 3;
			System.Type typeFromHandle4 = typeof(CShopLevel);
			MessageParser<CShopLevel> parser4 = Cfg.ReflectionCardShop.CShopLevel.Parser;
			string[] array8 = new string[ExprUtility.Add((2018297415), (-2018297411))];
			array8[0] = "ShopLevel";
			array8[1] = "CardGroupID";
			array8[2] = "Num";
			array8[3] = "UsePT";
			array4[num4] = new GeneratedClrTypeInfo(typeFromHandle4, parser4, array8, null, null, null, null);
			int num5 = ExprUtility.Add((2018297415), (-2018297411));
			System.Type typeFromHandle5 = typeof(CCardGroup);
			MessageParser<CCardGroup> parser5 = Cfg.ReflectionCardShop.CCardGroup.Parser;
			string[] array9 = new string[2];
			array9[0] = "CardGroupID";
			array9[ExprUtility.Xor((-2097817526), (-2097817525))] = "CardList";
			array4[num5] = new GeneratedClrTypeInfo(typeFromHandle5, parser5, array9, null, null, null, null);
			int num6 = 5;
			System.Type typeFromHandle6 = typeof(CCultivationShopRule);
			MessageParser<CCultivationShopRule> parser6 = Cfg.ReflectionCardShop.CCultivationShopRule.Parser;
			string[] array10 = new string[2];
			array10[0] = "ScriptID";
			array10[1] = "ShopLevelList";
			array4[num6] = new GeneratedClrTypeInfo(typeFromHandle6, parser6, array10, null, null, null, null);
			int num7 = 6;
			System.Type typeFromHandle7 = typeof(TbArenaShopCardConf);
			MessageParser<TbArenaShopCardConf> parser7 = Cfg.ReflectionCardShop.TbArenaShopCardConf.Parser;
			string[] array11 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array11[0] = "DataList";
			array4[num7] = new GeneratedClrTypeInfo(typeFromHandle7, parser7, array11, null, null, null, null);
			int num8 = 7;
			System.Type typeFromHandle8 = typeof(TbArenaShopConf);
			MessageParser<TbArenaShopConf> parser8 = Cfg.ReflectionCardShop.TbArenaShopConf.Parser;
			string[] array12 = new string[1];
			array12[0] = "DataList";
			array4[num8] = new GeneratedClrTypeInfo(typeFromHandle8, parser8, array12, null, null, null, null);
			int num9 = 8;
			System.Type typeFromHandle9 = typeof(TbCardGroup);
			MessageParser<TbCardGroup> parser9 = Cfg.ReflectionCardShop.TbCardGroup.Parser;
			string[] array13 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array13[0] = "DataList";
			array4[num9] = new GeneratedClrTypeInfo(typeFromHandle9, parser9, array13, null, null, null, null);
			int num10 = 9;
			System.Type typeFromHandle10 = typeof(TbCultivationShopRule);
			MessageParser<TbCultivationShopRule> parser10 = Cfg.ReflectionCardShop.TbCultivationShopRule.Parser;
			string[] array14 = new string[1];
			array14[0] = "DataList";
			array4[num10] = new GeneratedClrTypeInfo(typeFromHandle10, parser10, array14, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
