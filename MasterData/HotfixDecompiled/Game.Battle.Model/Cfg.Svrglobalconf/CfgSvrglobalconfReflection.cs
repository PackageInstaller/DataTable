namespace Cfg.Svrglobalconf
{
	public static class CfgSvrglobalconfReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgSvrglobalconfReflection()
		{
			string[] array = new string[18];
			array[0] = "Chxjb25mL2NmZ19zdnJnbG9iYWxjb25mLnByb3RvEhFjZmcuc3ZyZ2xvYmFs";
			array[1] = "Y29uZhohY29uZi9jZmdfc3ZyZ2xvYmFsY29uZl9lbnVtLnByb3RvIi4KEUNT";
			array[2] = "dnJGaXJzdE5hbWVDb25mEgoKAklEGAEgASgFEg0KBVZhbHVlGAIgASgJImsK";
			array[3] = "DkNTdnJHbG9iYWxDb25mEgoKAklEGAEgASgJEg0KBVZhbHVlGAIgASgJEjAK";
			array[4] = "CVZhbHVlVHlwZRgDIAEoDjIdLmNmZy5zdnJnbG9iYWxjb25mLkVWYWx1ZVR5";
			array[5] = "cGUSDAoEZGVzYxgEIAEoCSJuChNDU3ZyUGxheWVyU3RhdGVDb25mEg0KBVN0";
			array[6] = "YXRlGAEgASgFEhMKC1Byb3RlY3RUaW1lGAIgASgFEjMKC1RvU3RhdGVMaXN0";
			array[7] = "GAMgAygLMhouY2ZnLnN2cmdsb2JhbGNvbmYuVG9TdGF0ZUICEAAiKQoHVG9T";
			array[8] = "dGF0ZRINCgVTdGF0ZRgBIAEoBRIPCgdZZXNPck5vGAIgASgFIi8KEkNTdnJT";
			array[9] = "ZWNvbmROYW1lQ29uZhIKCgJJRBgBIAEoBRINCgVWYWx1ZRgCIAEoCSJRChJU";
			array[ExprUtility.Add((-201418147), (201418157))] = "YlN2ckZpcnN0TmFtZUNvbmYSOwoJZGF0YV9saXN0GAEgAygLMiQuY2ZnLnN2";
			array[11] = "cmdsb2JhbGNvbmYuQ1N2ckZpcnN0TmFtZUNvbmZCAhAAIksKD1RiU3ZyR2xv";
			array[12] = "YmFsQ29uZhI4CglkYXRhX2xpc3QYASADKAsyIS5jZmcuc3ZyZ2xvYmFsY29u";
			array[13] = "Zi5DU3ZyR2xvYmFsQ29uZkICEAAiVQoUVGJTdnJQbGF5ZXJTdGF0ZUNvbmYS";
			array[14] = "PQoJZGF0YV9saXN0GAEgAygLMiYuY2ZnLnN2cmdsb2JhbGNvbmYuQ1N2clBs";
			array[0x7FE0CA88 ^ 2145438343] = "YXllclN0YXRlQ29uZkICEAAiUwoTVGJTdnJTZWNvbmROYW1lQ29uZhI8Cglk";
			array[16] = "YXRhX2xpc3QYASADKAsyJS5jZmcuc3ZyZ2xvYmFsY29uZi5DU3ZyU2Vjb25k";
			array[17] = "TmFtZUNvbmZCAhAAYgZwcm90bzM=";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[1];
			array3[ExprUtility.Multiply((-1691519837), (0))] = CfgSvrglobalconfEnumReflection.Descriptor;
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[9];
			int num = 0;
			System.Type typeFromHandle = typeof(CSvrFirstNameConf);
			MessageParser<CSvrFirstNameConf> parser = CSvrFirstNameConf.Parser;
			string[] array5 = new string[2];
			array5[ExprUtility.Multiply((-1691519837), (0))] = "ID";
			array5[1] = "Value";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = 1;
			System.Type typeFromHandle2 = typeof(CSvrGlobalConf);
			MessageParser<CSvrGlobalConf> parser2 = CSvrGlobalConf.Parser;
			string[] array6 = new string[4];
			array6[0] = "ID";
			array6[ExprUtility.Xor((-2097817526), (-2097817525))] = "Value";
			array6[2] = "ValueType";
			array6[3] = "Desc";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			int num3 = 2;
			System.Type typeFromHandle3 = typeof(CSvrPlayerStateConf);
			MessageParser<CSvrPlayerStateConf> parser3 = CSvrPlayerStateConf.Parser;
			string[] array7 = new string[3];
			array7[0] = "State";
			array7[1] = "ProtectTime";
			array7[2] = "ToStateList";
			array4[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array7, null, null, null, null);
			int num4 = 3;
			System.Type typeFromHandle4 = typeof(ToState);
			MessageParser<ToState> parser4 = ToState.Parser;
			string[] array8 = new string[2];
			array8[0] = "State";
			array8[ExprUtility.Xor((-2097817526), (-2097817525))] = "YesOrNo";
			array4[num4] = new GeneratedClrTypeInfo(typeFromHandle4, parser4, array8, null, null, null, null);
			int num5 = 4;
			System.Type typeFromHandle5 = typeof(CSvrSecondNameConf);
			MessageParser<CSvrSecondNameConf> parser5 = CSvrSecondNameConf.Parser;
			string[] array9 = new string[2];
			array9[0] = "ID";
			array9[1] = "Value";
			array4[num5] = new GeneratedClrTypeInfo(typeFromHandle5, parser5, array9, null, null, null, null);
			int num6 = 5;
			System.Type typeFromHandle6 = typeof(TbSvrFirstNameConf);
			MessageParser<TbSvrFirstNameConf> parser6 = TbSvrFirstNameConf.Parser;
			string[] array10 = new string[1];
			array10[0] = "DataList";
			array4[num6] = new GeneratedClrTypeInfo(typeFromHandle6, parser6, array10, null, null, null, null);
			int num7 = 6;
			System.Type typeFromHandle7 = typeof(TbSvrGlobalConf);
			MessageParser<TbSvrGlobalConf> parser7 = TbSvrGlobalConf.Parser;
			string[] array11 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array11[ExprUtility.Multiply((-1691519837), (0))] = "DataList";
			array4[num7] = new GeneratedClrTypeInfo(typeFromHandle7, parser7, array11, null, null, null, null);
			int num8 = 7;
			System.Type typeFromHandle8 = typeof(TbSvrPlayerStateConf);
			MessageParser<TbSvrPlayerStateConf> parser8 = TbSvrPlayerStateConf.Parser;
			string[] array12 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array12[0] = "DataList";
			array4[num8] = new GeneratedClrTypeInfo(typeFromHandle8, parser8, array12, null, null, null, null);
			int num9 = 8;
			System.Type typeFromHandle9 = typeof(TbSvrSecondNameConf);
			MessageParser<TbSvrSecondNameConf> parser9 = TbSvrSecondNameConf.Parser;
			string[] array13 = new string[1];
			array13[ExprUtility.Multiply((-1691519837), (0))] = "DataList";
			array4[num9] = new GeneratedClrTypeInfo(typeFromHandle9, parser9, array13, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
