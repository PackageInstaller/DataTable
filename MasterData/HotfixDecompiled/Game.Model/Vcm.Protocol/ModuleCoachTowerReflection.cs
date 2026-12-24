namespace Vcm.Protocol
{
	public static class ModuleCoachTowerReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static ModuleCoachTowerReflection()
		{
			string[] array = new string[28];
			array[0] = "CiVtb2R1bGVfcHJvdG8vbW9kdWxlX2NvYWNoX3Rvd2VyLnByb3RvEgx2Y20u";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "cHJvdG9jb2waEXBicF9vcHRpb25zLnByb3RvGhFjb21tb25fZGF0YS5wcm90";
			array[2] = "bxoUY29uZi9jZmdfY29hY2gucHJvdG8iGwoZWm9uZUNvYWNoVG93ZXJNYWlu";
			array[3] = "SW5mb1JlcSLQAQobWm9uZUNvYWNoVG93ZXJQcml2aWxlZ2VJbmZvEhQKDHBy";
			array[4] = "aXZpbGVnZV9pZBgBIAEoBRIRCglpc19lbmFibGUYAiABKAgSFgoObmV4dF9l";
			array[5] = "bmFibGVfdHMYAyABKAMSDwoHbmVlZF9sdhgLIAEoBRISCgpuZWVkX3BvaW50";
			array[6] = "GAwgASgFEjcKBmVmZmVjdBgNIAEoCzInLmNmZy5jb2FjaC5Db2FjaEV2YWx1";
			array[7] = "YXRpb25Qcml2aWxlZ2VCYXNlEhIKCm5lZWRfY291bnQYDiABKAUi9gMKGlpv";
			array[8] = "bmVDb2FjaFRvd2VyTWFpbkluZm9SZXNwEicKCHJldF9pbmZvGAEgASgLMhUu";
			array[9] = "dmNtLnByb3RvY29sLlJldEluZm8SEAoIY29hY2hfbHYYAiABKAUSEAoIcmFu";
			array[10] = "a19wZXIYAyABKAUSGgoSdG9kYXlfc3VwcGx5X3RpbWVzGAQgASgFEhYKDmxh";
			array[11] = "c3Rfc3VwcGx5X3RzGAUgASgDEhYKDmlzX3N1cHBseV9zZW5kGAYgASgIEhYK";
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = "Dmxhc3Rfc2Vhc29uX2x2GAcgASgFEhwKFGxhc3Rfc2Vhc29uX3JhbmtfcGVy";
			array[13] = "GAggASgFEhcKD25ld19zZWFzb25fZmxhZxgJIAEoBRIbChNtYXhfcHJpdmls";
			array[ExprUtility.Add((1343776737), (-1343776723))] = "ZWdlX3BvaW50GAsgASgFEhkKEW1heF9wcml2aWxlZ2VfbnVtGAwgASgFEhwK";
			array[0x7FE0CA88 ^ 2145438343] = "FHN1cHBseV9kZWxpdmVyeV90aW1lGA0gASgFEh8KF3N1cHBseV9kZWxpdmVy";
			array[16] = "eV9pdGVtX2lkGA4gASgFEiIKGnN1cHBseV9kZWxpdmVyeV9pdGVtX2NvdW50";
			array[17] = "GA8gASgFEhIKCm5vX3JhbmtpbmcYECABKAUSQQoOcHJpdmlsZWdlX2xpc3QY";
			array[18] = "FSADKAsyKS52Y20ucHJvdG9jb2wuWm9uZUNvYWNoVG93ZXJQcml2aWxlZ2VJ";
			array[19] = "bmZvIksKIFpvbmVDb2FjaFRvd2VyUHJpdmlsZWdlU3dpdGNoUmVxEhQKDHBy";
			array[20] = "aXZpbGVnZV9pZBgBIAEoBRIRCglpc19lbmFibGUYAiABKAgipwEKIVpvbmVD";
			array[21] = "b2FjaFRvd2VyUHJpdmlsZWdlU3dpdGNoUmVzcBInCghyZXRfaW5mbxgBIAEo";
			array[22] = "CzIVLnZjbS5wcm90b2NvbC5SZXRJbmZvEkEKDnByaXZpbGVnZV9pbmZvGAIg";
			array[23] = "ASgLMikudmNtLnByb3RvY29sLlpvbmVDb2FjaFRvd2VyUHJpdmlsZWdlSW5m";
			array[ExprUtility.Xor((-1461353317), (-1461353341))] = "bxIWCg5sYXN0X3N1cHBseV90cxgDIAEoAyIgCh5ab25lQ29hY2hUb3dlckNs";
			array[ExprUtility.Xor((1470916642), (1470916667))] = "ZWFyUmVkUG9pbnRSZXEiSgofWm9uZUNvYWNoVG93ZXJDbGVhclJlZFBvaW50";
			array[26] = "UmVzcBInCghyZXRfaW5mbxgBIAEoCzIVLnZjbS5wcm90b2NvbC5SZXRJbmZv";
			array[ExprUtility.Xor((1715253908), (1715253903))] = "QhmSghkVY29tX2luY2x1ZGUvY29tX2RlZi5oYgZwcm90bzM=";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[3];
			array3[0] = PbpOptionsReflection.Descriptor;
			array3[ExprUtility.Xor((-2097817526), (-2097817525))] = CommonDataReflection.Descriptor;
			array3[2] = CfgCoachReflection.Descriptor;
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[7];
			array4[ExprUtility.Multiply((-1691519837), (0))] = new GeneratedClrTypeInfo(typeof(ZoneCoachTowerMainInfoReq), ZoneCoachTowerMainInfoReq.Parser, null, null, null, null, null);
			int num = 1;
			Type typeFromHandle = typeof(ZoneCoachTowerPrivilegeInfo);
			MessageParser<ZoneCoachTowerPrivilegeInfo> parser = ZoneCoachTowerPrivilegeInfo.Parser;
			string[] array5 = new string[7];
			array5[ExprUtility.Multiply((-1691519837), (0))] = "PrivilegeId";
			array5[ExprUtility.Xor((-2097817526), (-2097817525))] = "IsEnable";
			array5[2] = "NextEnableTs";
			array5[3] = "NeedLv";
			array5[ExprUtility.Add((2018297415), (-2018297411))] = "NeedPoint";
			array5[5] = "Effect";
			array5[6] = "NeedCount";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = 2;
			Type typeFromHandle2 = typeof(ZoneCoachTowerMainInfoResp);
			MessageParser<ZoneCoachTowerMainInfoResp> parser2 = ZoneCoachTowerMainInfoResp.Parser;
			string[] array6 = new string[16];
			array6[0] = "RetInfo";
			array6[1] = "CoachLv";
			array6[2] = "RankPer";
			array6[3] = "TodaySupplyTimes";
			array6[4] = "LastSupplyTs";
			array6[5] = "IsSupplySend";
			array6[6] = "LastSeasonLv";
			array6[7] = "LastSeasonRankPer";
			array6[8] = "NewSeasonFlag";
			array6[9] = "MaxPrivilegePoint";
			array6[10] = "MaxPrivilegeNum";
			array6[ExprUtility.Multiply((-1698596379), (-1555418321))] = "SupplyDeliveryTime";
			array6[ExprUtility.Xor((-2121671537), (-2121671549))] = "SupplyDeliveryItemId";
			array6[13] = "SupplyDeliveryItemCount";
			array6[14] = "NoRanking";
			array6[0x7FE0CA88 ^ 2145438343] = "PrivilegeList";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			int num3 = 3;
			Type typeFromHandle3 = typeof(ZoneCoachTowerPrivilegeSwitchReq);
			MessageParser<ZoneCoachTowerPrivilegeSwitchReq> parser3 = ZoneCoachTowerPrivilegeSwitchReq.Parser;
			string[] array7 = new string[2];
			array7[ExprUtility.Multiply((-1691519837), (0))] = "PrivilegeId";
			array7[1] = "IsEnable";
			array4[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array7, null, null, null, null);
			int num4 = ExprUtility.Add((2018297415), (-2018297411));
			Type typeFromHandle4 = typeof(ZoneCoachTowerPrivilegeSwitchResp);
			MessageParser<ZoneCoachTowerPrivilegeSwitchResp> parser4 = ZoneCoachTowerPrivilegeSwitchResp.Parser;
			string[] array8 = new string[3];
			array8[ExprUtility.Multiply((-1691519837), (0))] = "RetInfo";
			array8[1] = "PrivilegeInfo";
			array8[2] = "LastSupplyTs";
			array4[num4] = new GeneratedClrTypeInfo(typeFromHandle4, parser4, array8, null, null, null, null);
			array4[5] = new GeneratedClrTypeInfo(typeof(ZoneCoachTowerClearRedPointReq), ZoneCoachTowerClearRedPointReq.Parser, null, null, null, null, null);
			int num5 = 6;
			Type typeFromHandle5 = typeof(ZoneCoachTowerClearRedPointResp);
			MessageParser<ZoneCoachTowerClearRedPointResp> parser5 = ZoneCoachTowerClearRedPointResp.Parser;
			string[] array9 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array9[ExprUtility.Multiply((-1691519837), (0))] = "RetInfo";
			array4[num5] = new GeneratedClrTypeInfo(typeFromHandle5, parser5, array9, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
