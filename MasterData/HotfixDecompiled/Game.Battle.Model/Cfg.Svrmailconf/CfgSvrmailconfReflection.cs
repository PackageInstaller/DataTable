namespace Cfg.Svrmailconf
{
	public static class CfgSvrmailconfReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgSvrmailconfReflection()
		{
			string[] array = new string[0x663CB294 ^ 1715253903];
			array[0] = "Chpjb25mL2NmZ19zdnJtYWlsY29uZi5wcm90bxIPY2ZnLnN2cm1haWxjb25m";
			array[1] = "GhJjb25mL2NmZ19hbGwucHJvdG8aH2NvbmYvY2ZnX3N2cm1haWxjb25mX2Vu";
			array[2] = "dW0ucHJvdG8i/AMKEUNTdnJFeGNlbE1haWxDb25mEgoKAmlkGAEgASgFEg4K";
			array[3] = "BnNlbmRlchgCIAEoCRIPCgdhZGRyZXNzGAMgASgJEhIKCm1haWxfdGl0bGUY";
			array[4] = "BCABKAkSFAoMbWFpbF9jb250ZW50GAUgASgJEhIKCmJlZ2luX3RpbWUYBiAB";
			array[5] = "KAMSEAoIZW5kX3RpbWUYByABKAMSFgoOcmVnX2JlZ2luX3RpbWUYCCABKAMS";
			array[6] = "FAoMcmVnX2VuZF90aW1lGAkgASgDEhMKC2V4cGlyZV90eXBlGAogASgFEhcK";
			array[7] = "D3JlbF9leHBpcmVfdGltZRgLIAEoBRIXCg9hYnNfZXhwaXJlX3RpbWUYDCAB";
			array[8] = "KAMSEgoKYmxhY2tfbGlzdBgNIAEoCRISCgp3aGl0ZV9saXN0GA4gASgJEhAK";
			array[9] = "CHpvbmVfYWxsGA8gASgFEicKCXpvbmVfbGlzdBgQIAMoCzIQLmNmZy5hbGwu";
			array[10] = "VmVjdG9yMkICEAASFgoObWluX2NsaWVudF92ZXIYESABKAUSFgoObWF4X2Ns";
			array[11] = "aWVudF92ZXIYEiABKAUSEAoIc3lzX2p1bXAYEyABKAUSFwoPY2xpZW50X3dl";
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = "Yl9qdW1wGBQgASgJEjcKDkF0dGFjaG1lbnRMaXN0GBUgAygLMhsuY2ZnLnN2";
			array[13] = "cm1haWxjb25mLkF0dGFjaG1lbnRCAhAAIicKCkF0dGFjaG1lbnQSCgoCaWQY";
			array[14] = "ASABKAUSDQoFY291bnQYAiABKAUi+AIKFENTdnJUZW1wbGF0ZU1haWxDb25m";
			array[0x7FE0CA88 ^ 2145438343] = "Eg4KBnRwbF9pZBgBIAEoBRIOCgZzZW5kZXIYAiABKAkSDwoHYWRkcmVzcxgD";
			array[16] = "IAEoCRISCgptYWlsX3RpdGxlGAQgASgJEhQKDG1haWxfY29udGVudBgFIAEo";
			array[17] = "CRIvCghzcmNfdHlwZRgGIAEoDjIdLmNmZy5zdnJtYWlsY29uZi5FTWFpbFNy";
			array[18] = "Y1R5cGUSEAoIc3JjX25hbWUYByABKAkSEwoLZXhwaXJlX3R5cGUYCCABKAUS";
			array[ExprUtility.Add((-603827156), (603827175))] = "FwoPcmVsX2V4cGlyZV90aW1lGAkgASgFEhwKD2Fic19leHBpcmVfdGltZRgK";
			array[20] = "IAEoA0gAiAEBEhAKCHN5c19qdW1wGAsgASgFEhcKD2NsaWVudF93ZWJfanVt";
			array[21] = "cBgMIAEoCRI3Cg5BdHRhY2htZW50TGlzdBgNIAMoCzIbLmNmZy5zdnJtYWls";
			array[ExprUtility.Multiply((-1705688535), (-2088206810))] = "Y29uZi5BdHRhY2htZW50QgIQAEISChBfYWJzX2V4cGlyZV90aW1lIk8KElRi";
			array[23] = "U3ZyRXhjZWxNYWlsQ29uZhI5CglkYXRhX2xpc3QYASADKAsyIi5jZmcuc3Zy";
			array[ExprUtility.Xor((-1461353317), (-1461353341))] = "bWFpbGNvbmYuQ1N2ckV4Y2VsTWFpbENvbmZCAhAAIlUKFVRiU3ZyVGVtcGxh";
			array[ExprUtility.Xor((1470916642), (1470916667))] = "dGVNYWlsQ29uZhI8CglkYXRhX2xpc3QYASADKAsyJS5jZmcuc3ZybWFpbGNv";
			array[26] = "bmYuQ1N2clRlbXBsYXRlTWFpbENvbmZCAhAAYgZwcm90bzM=";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[2];
			array3[ExprUtility.Multiply((-1691519837), (0))] = CfgAllReflection.Descriptor;
			array3[1] = CfgSvrmailconfEnumReflection.Descriptor;
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[5];
			int num = 0;
			System.Type typeFromHandle = typeof(CSvrExcelMailConf);
			MessageParser<CSvrExcelMailConf> parser = CSvrExcelMailConf.Parser;
			string[] array5 = new string[21];
			array5[0] = "Id";
			array5[ExprUtility.Xor((-2097817526), (-2097817525))] = "Sender";
			array5[2] = "Address";
			array5[3] = "MailTitle";
			array5[4] = "MailContent";
			array5[5] = "BeginTime";
			array5[6] = "EndTime";
			array5[7] = "RegBeginTime";
			array5[8] = "RegEndTime";
			array5[9] = "ExpireType";
			array5[ExprUtility.Add((-201418147), (201418157))] = "RelExpireTime";
			array5[ExprUtility.Multiply((-1698596379), (-1555418321))] = "AbsExpireTime";
			array5[12] = "BlackList";
			array5[13] = "WhiteList";
			array5[14] = "ZoneAll";
			array5[ExprUtility.Xor((2145438344), (2145438343))] = "ZoneList";
			array5[16] = "MinClientVer";
			array5[17] = "MaxClientVer";
			array5[18] = "SysJump";
			array5[ExprUtility.Add((-603827156), (603827175))] = "ClientWebJump";
			array5[ExprUtility.Multiply((-875938825), (1760768908))] = "AttachmentList";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = 1;
			System.Type typeFromHandle2 = typeof(Attachment);
			MessageParser<Attachment> parser2 = Attachment.Parser;
			string[] array6 = new string[2];
			array6[0] = "Id";
			array6[1] = "Count";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			int num3 = 2;
			System.Type typeFromHandle3 = typeof(CSvrTemplateMailConf);
			MessageParser<CSvrTemplateMailConf> parser3 = CSvrTemplateMailConf.Parser;
			string[] array7 = new string[13];
			array7[ExprUtility.Multiply((-1691519837), (0))] = "TplId";
			array7[ExprUtility.Xor((-2097817526), (-2097817525))] = "Sender";
			array7[2] = "Address";
			array7[3] = "MailTitle";
			array7[4] = "MailContent";
			array7[5] = "SrcType";
			array7[6] = "SrcName";
			array7[7] = "ExpireType";
			array7[8] = "RelExpireTime";
			array7[9] = "AbsExpireTime";
			array7[10] = "SysJump";
			array7[11] = "ClientWebJump";
			array7[12] = "AttachmentList";
			string[] array8 = new string[1];
			array8[ExprUtility.Multiply((-1691519837), (0))] = "AbsExpireTime";
			array4[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array7, array8, null, null, null);
			int num4 = 3;
			System.Type typeFromHandle4 = typeof(TbSvrExcelMailConf);
			MessageParser<TbSvrExcelMailConf> parser4 = TbSvrExcelMailConf.Parser;
			string[] array9 = new string[1];
			array9[ExprUtility.Multiply((-1691519837), (0))] = "DataList";
			array4[num4] = new GeneratedClrTypeInfo(typeFromHandle4, parser4, array9, null, null, null, null);
			int num5 = 4;
			System.Type typeFromHandle5 = typeof(TbSvrTemplateMailConf);
			MessageParser<TbSvrTemplateMailConf> parser5 = TbSvrTemplateMailConf.Parser;
			string[] array10 = new string[1];
			array10[ExprUtility.Multiply((-1691519837), (0))] = "DataList";
			array4[num5] = new GeneratedClrTypeInfo(typeFromHandle5, parser5, array10, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
