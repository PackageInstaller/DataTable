namespace Cfg.Energy
{
	public static class CfgEnergyReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgEnergyReflection()
		{
			string[] array = new string[11];
			array[0] = "ChVjb25mL2NmZ19lbmVyZ3kucHJvdG8SCmNmZy5lbmVyZ3kizAEKDENFbmVy";
			array[1] = "Z3lDb25zdBISCgpVcHBlckxpbWl0GAEgASgFEhQKDEN5Y2xlU2Vjb25kcxgC";
			array[2] = "IAEoBRIZChFEYWlseVB1cmNoYXNlVGltZRgDIAEoBRIWCg5JdGVtUmVmZXJl";
			array[3] = "bmNlMBgEIAEoBRIWCg5NYXhQaHlzaWNhbENudBgFIAEoBRIUCgxDeWNsZU1p";
			array[4] = "bnV0ZXMYBiABKAUSFgoOQ29tcGVuc2F0ZUl0ZW0YByABKAUSGQoRQ29tcGVu";
			array[5] = "c2F0ZUl0ZW1DbnQYCCABKAUiaAoNQ1B1cmNoYXNlQ29uZhIaChJEYWlseVB1";
			array[6] = "cmNoYXNlSW5kZXgYASABKAUSEwoLTW9uZXlJdGVtSUQYAiABKAUSDQoFUHJp";
			array[7] = "Y2UYAyABKAUSFwoPRW5lcmd5SW5jQW1vdW50GAQgASgFIkAKDVRiRW5lcmd5";
			array[8] = "Q29uc3QSLwoJZGF0YV9saXN0GAEgAygLMhguY2ZnLmVuZXJneS5DRW5lcmd5";
			array[9] = "Q29uc3RCAhAAIkIKDlRiUHVyY2hhc2VDb25mEjAKCWRhdGFfbGlzdBgBIAMo";
			array[ExprUtility.Add((-201418147), (201418157))] = "CzIZLmNmZy5lbmVyZ3kuQ1B1cmNoYXNlQ29uZkICEABiBnByb3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[4];
			int num = 0;
			System.Type typeFromHandle = typeof(CEnergyConst);
			MessageParser<CEnergyConst> parser = Cfg.Energy.CEnergyConst.Parser;
			string[] array5 = new string[8];
			array5[0] = "UpperLimit";
			array5[1] = "CycleSeconds";
			array5[2] = "DailyPurchaseTime";
			array5[3] = "ItemReference0";
			array5[4] = "MaxPhysicalCnt";
			array5[5] = "CycleMinutes";
			array5[6] = "CompensateItem";
			array5[7] = "CompensateItemCnt";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = 1;
			System.Type typeFromHandle2 = typeof(CPurchaseConf);
			MessageParser<CPurchaseConf> parser2 = CPurchaseConf.Parser;
			string[] array6 = new string[ExprUtility.Add((2018297415), (-2018297411))];
			array6[0] = "DailyPurchaseIndex";
			array6[ExprUtility.Xor((-2097817526), (-2097817525))] = "MoneyItemID";
			array6[2] = "Price";
			array6[3] = "EnergyIncAmount";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			int num3 = 2;
			System.Type typeFromHandle3 = typeof(TbEnergyConst);
			MessageParser<TbEnergyConst> parser3 = Cfg.Energy.TbEnergyConst.Parser;
			string[] array7 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array7[0] = "DataList";
			array4[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array7, null, null, null, null);
			int num4 = 3;
			System.Type typeFromHandle4 = typeof(TbPurchaseConf);
			MessageParser<TbPurchaseConf> parser4 = TbPurchaseConf.Parser;
			string[] array8 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array8[ExprUtility.Multiply((-1691519837), (0))] = "DataList";
			array4[num4] = new GeneratedClrTypeInfo(typeFromHandle4, parser4, array8, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
