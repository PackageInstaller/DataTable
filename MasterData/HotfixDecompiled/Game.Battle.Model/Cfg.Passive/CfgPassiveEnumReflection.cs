namespace Cfg.Passive
{
	public static class CfgPassiveEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgPassiveEnumReflection()
		{
			string[] array = new string[ExprUtility.Multiply((-1623632489), (-1807565381))];
			array[0] = "Chtjb25mL2NmZ19wYXNzaXZlX2VudW0ucHJvdG8SC2NmZy5wYXNzaXZlKn4K";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "C0VBZ2FpbnN0VGFnEhMKD0VBZ2FpbnN0VGFnX05hbhAAEhUKEUVBZ2FpbnN0";
			array[2] = "VGFnX0Jsb2NrEAESFQoRRUFnYWluc3RUYWdfRG9kZ2UQAhIVChFFQWdhaW5z";
			array[3] = "dFRhZ19Gb2N1cxADEhUKEUVBZ2FpbnN0VGFnX0NydXNoEAQqqwEKDUVQU2tp";
			array[4] = "bGxUYXJnZXQSFgoSRVBTa2lsbFRhcmdldF9UZWFtEAASIAocRVBTa2lsbFRh";
			array[5] = "cmdldF9DaGFyYWN0ZXJJbmRleBABEiAKHEVQU2tpbGxUYXJnZXRfQ2hhcmFj";
			array[6] = "dGVyVlR5cGUQAhIfChtFUFNraWxsVGFyZ2V0X0NoYXJhY3RlcklwSUQQAxId";
			array[7] = "ChlFUFNraWxsVGFyZ2V0X0NoYXJhY3RlckNUEAQqNQoJRUFUVGFyZ2V0EhMK";
			array[8] = "D0VBVFRhcmdldF9Cb2FyZBAAEhMKD0VBVFRhcmdldF9DaGVzcxABKjsKCkVB";
			array[9] = "ZGRUYXJnZXQSGAoURUFkZFRhcmdldF9DaGFyYWN0ZXIQABITCg9FQWRkVGFy";
			array[10] = "Z2V0X1RlYW0QASoxCghFQWRkU2lkZRIRCg1FQWRkU2lkZV9TZWxmEAASEgoO";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = "RUFkZFNpZGVfRW5lbXkQASqZAQoMRVBTa2lsbEV2ZW50EhUKEUVQU2tpbGxF";
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = "dmVudF9Ob25lEAASIAobRVBTa2lsbEV2ZW50X1RyaWdnZXJTdWNjZXNzEOkH";
			array[13] = "Eh0KGEVQU2tpbGxFdmVudF9UcmlnZ2VyRmFpbBDqBxIZChRFUFNraWxsRXZl";
			array[14] = "bnRfU3VjY2VzcxDrBxIWChFFUFNraWxsRXZlbnRfRmFpbBDsByrNAQoPRVBT";
			array[ExprUtility.Xor((2145438344), (2145438343))] = "a2lsbEV2ZW50VGFnEhgKFEVQU2tpbGxFdmVudFRhZ19Ob25lEAASIwoeRVBT";
			array[16] = "a2lsbEV2ZW50VGFnX1RyaWdnZXJTdWNjZXNzEOkHEiAKG0VQU2tpbGxFdmVu";
			array[17] = "dFRhZ19UcmlnZ2VyRmFpbBDqBxIcChdFUFNraWxsRXZlbnRUYWdfU3VjY2Vz";
			array[18] = "cxDrBxIZChRFUFNraWxsRXZlbnRUYWdfRmFpbBDsBxIgChtFUFNraWxsRXZl";
			array[19] = "bnRUYWdfTGlua1RyaWdnZXIQ0Q8qvQIKCkVQU2tpbGxUYWcSEgoORVBTa2ls";
			array[20] = "bFRhZ19EZWYQABIVChBFUFNraWxsVGFnX0RvZGdlEJFOEhUKEEVQU2tpbGxU";
			array[21] = "YWdfQmxvY2sQkk4SGAoTRVBTa2lsbFRhZ19Dcml0aWNhbBCTThITCg5FUFNr";
			array[ExprUtility.Multiply((-1705688535), (-2088206810))] = "aWxsVGFnX0hpdBCUThIWChFFUFNraWxsVGFnX0RhbWFnZRCVThIXChJFUFNr";
			array[23] = "aWxsVGFnX0RlZmVuY2UQlk4SFwoSRVBTa2lsbFRhZ19IZWFsaW5nEJdOEhIK";
			array[24] = "DUVQU2tpbGxUYWdfQXAQmE4SFgoRRVBTa2lsbFRhZ19DaGFuZ2UQmU4SGAoT";
			array[25] = "RVBTa2lsbFRhZ19KaWFuZ0NoaRCaThIXChJFUFNraWxsVGFnX1N1cHBvcnQQ";
			array[26] = "m04SFQoQRVBTa2lsbFRhZ19Ta2lsbBCcTir9AQoLRVBTa2lsbFR5cGUSFQoR";
			array[0x663CB294 ^ 1715253903] = "RVBTa2lsbFR5cGVfT3RoZXIQABIWChJFUFNraWxsVHlwZV9UYWN0aWMQARIg";
			array[28] = "ChxFUFNraWxsVHlwZV9DaGFyYWN0ZXJGZWF0dXJlEAISGwoXRVBTa2lsbFR5";
			array[ExprUtility.Xor((886044102), (886044123))] = "cGVfVGVhbUZlYXR1cmUQAxIcChhFUFNraWxsVHlwZV9TY2VuZUZlYXR1cmUQ";
			array[0x23965891 ^ 597055631] = "BBIUChBFUFNraWxsVHlwZV9CdWZmEAUSFgoSRVBTa2lsbFR5cGVfRGVidWZm";
			array[31] = "EAYSGAoURVBTa2lsbFR5cGVfVGVhbUJ1ZmYQBxIaChZFUFNraWxsVHlwZV9U";
			array[32] = "ZWFtRGVidWZmEAgqlwIKEUVQU2tpbGxFZmZlY3RUeXBlEhsKF0VQU2tpbGxF";
			array[33] = "ZmZlY3RUeXBlX090aGVyEAASIQodRVBTa2lsbEVmZmVjdFR5cGVfT25seU51";
			array[34] = "bWVyaWMQARIdChlFUFNraWxsRWZmZWN0VHlwZV9QZXJmb3JtEAISHAoYRVBT";
			array[35] = "a2lsbEVmZmVjdFR5cGVfQ2hhbmdlEAQSHQoZRVBTa2lsbEVmZmVjdFR5cGVf";
			array[36] = "U3VwcG9ydBAIEiIKHkVQU2tpbGxFZmZlY3RUeXBlX0VuYWJsZU9uRGVhZBAQ";
			array[37] = "EiYKIkVQU2tpbGxFZmZlY3RUeXBlX0VuYWJsZU9uU2lsZW5jZWQQIBIaChZF";
			array[38] = "UFNraWxsRWZmZWN0VHlwZV9FeGl0EEAqXQoNRVRhY3RpY1VJVHlwZRIWChJF";
			array[39] = "VGFjdGljVUlUeXBlX0hhbG8QABIYChRFVGFjdGljVUlUeXBlX051bWJlchAB";
			array[ExprUtility.Add((878968331), (-878968291))] = "EhoKFkVUYWN0aWNVSVR5cGVfUHJvZ3Jlc3MQAipzChNFU2NlbmVQYXNzaXZl";
			array[41] = "VUlUeXBlEiAKHEVTY2VuZVBhc3NpdmVVSVR5cGVfRmlnaHRGb3IQABIcChhF";
			array[42] = "U2NlbmVQYXNzaXZlVUlUeXBlX0hhbG8QARIcChhFU2NlbmVQYXNzaXZlVUlU";
			array[43] = "eXBlX1Rhc2sQAiqKAQoXRUNoYXJhY3RlclBhc3NpdmVVSVR5cGUSIwofRUNo";
			array[ExprUtility.Xor((-1719841873), (-1719841917))] = "YXJhY3RlclBhc3NpdmVVSVR5cGVfRGVmYXVsdBAAEiAKHEVDaGFyYWN0ZXJQ";
			array[45] = "YXNzaXZlVUlUeXBlX0hpZGUQARIoCiRFQ2hhcmFjdGVyUGFzc2l2ZVVJVHlw";
			array[ExprUtility.Xor((-1358065151), (-1358065105))] = "ZV9Db250aW51b3VzbHkQAiqEAgoVRUNoYXJhY3RlclBhc3NpdmVUeXBlEh8K";
			array[47] = "G0VDaGFyYWN0ZXJQYXNzaXZlVHlwZV9PdGhlchAAEh8KG0VDaGFyYWN0ZXJQ";
			array[2107430259 ^ 0x7D9CD543] = "YXNzaXZlVHlwZV9TdGF0ZRABEh8KG0VDaGFyYWN0ZXJQYXNzaXZlVHlwZV9D";
			array[49] = "aGVzcxACEiEKHUVDaGFyYWN0ZXJQYXNzaXZlVHlwZV9QYXNzaXZlEAMSIAoc";
			array[ExprUtility.Multiply((204414885), (71198922))] = "RUNoYXJhY3RlclBhc3NpdmVUeXBlX05vcm1hbBAEEh8KG0VDaGFyYWN0ZXJQ";
			array[51] = "YXNzaXZlVHlwZV9TdXBlchAFEiIKHkVDaGFyYWN0ZXJQYXNzaXZlVHlwZV9T";
			array[52] = "dHJhdGVneRAGKpgBChFFUFNraWxsQ2hhcmdlVHlwZRIaChZFUFNraWxsQ2hh";
			array[53] = "cmdlVHlwZV9Ob25lEAASHQoZRVBTa2lsbENoYXJnZVR5cGVfQ3VycmVudBAB";
			array[ExprUtility.Xor((-246486711), (-246486657))] = "EiMKH0VQU2tpbGxDaGFyZ2VUeXBlX0FjY3VtdWxhdGVBZGQQAhIjCh9FUFNr";
			array[55] = "aWxsQ2hhcmdlVHlwZV9BY2N1bXVsYXRlU3ViEAMqVgoTRVBTa2lsbENoYXJn";
			array[56] = "ZVNvdXJjZRIhCh1FUFNraWxsQ2hhcmdlU291cmNlX0NoYXJhY3RlchAAEhwK";
			array[57] = "GEVQU2tpbGxDaGFyZ2VTb3VyY2VfVGVhbRABKrECChZFUFNraWxsQXR0ckNo";
			array[58] = "ZWNrU291cmNlEiAKHEVQU2tpbGxBdHRyQ2hlY2tTb3VyY2VfRG9kZ2UQABIg";
			array[0x7D30D9B4 ^ 2100353423] = "ChxFUFNraWxsQXR0ckNoZWNrU291cmNlX0Jsb2NrEAESJwojRVBTa2lsbEF0";
			array[60] = "dHJDaGVja1NvdXJjZV9CcmVha0RlZmVuc2UQAhIgChxFUFNraWxsQXR0ckNo";
			array[61] = "ZWNrU291cmNlX0ZvY3VzEAMSJAogRVBTa2lsbEF0dHJDaGVja1NvdXJjZV9B";
			array[62] = "ZHZhbnRhZ2UQBBIiCh5FUFNraWxsQXR0ckNoZWNrU291cmNlX0ZvdXJTdW0Q";
			array[63] = "BRIeChpFUFNraWxsQXR0ckNoZWNrU291cmNlX0FueRAGEh4KGkVQU2tpbGxB";
			array[64] = "dHRyQ2hlY2tTb3VyY2VfQWxsEAcquQEKEkVQU2tpbGxBdHRyQ2hlY2tPcBIZ";
			array[ExprUtility.Add((-253563510), (253563575))] = "ChVFUFNraWxsQXR0ckNoZWNrT3BfRXEQABIcChhFUFNraWxsQXR0ckNoZWNr";
			array[66] = "T3BfTm90RXEQARIZChVFUFNraWxsQXR0ckNoZWNrT3BfR3QQAhIZChVFUFNr";
			array[67] = "aWxsQXR0ckNoZWNrT3BfR2UQAxIZChVFUFNraWxsQXR0ckNoZWNrT3BfTHQQ";
			array[68] = "BBIZChVFUFNraWxsQXR0ckNoZWNrT3BfTGUQBSrQAQoWRVBTa2lsbEF0dHJD";
			array[ExprUtility.Add((1442610990), (-1442610921))] = "aGVja1RhcmdldBIkCiBFUFNraWxsQXR0ckNoZWNrVGFyZ2V0X0VuZW15TWFp";
			array[70] = "bhAAEiMKH0VQU2tpbGxBdHRyQ2hlY2tUYXJnZXRfRW5lbXlBbnkQARIjCh9F";
			array[ExprUtility.Add((1804370304), (-1804370233))] = "UFNraWxsQXR0ckNoZWNrVGFyZ2V0X0VuZW15QWxsEAISIgoeRVBTa2lsbEF0";
			array[72] = "dHJDaGVja1RhcmdldF9NYXRlQW55EAMSIgoeRVBTa2lsbEF0dHJDaGVja1Rh";
			array[73] = "cmdldF9NYXRlQWxsEAQqhwEKDEVQU2tpbGxMZXZlbBIWChJFUFNraWxsTGV2";
			array[0x21E7AF9D ^ 568831959] = "ZWxfV2hpdGUQABIWChJFUFNraWxsTGV2ZWxfR3JlZW4QARIVChFFUFNraWxs";
			array[75] = "TGV2ZWxfQmx1ZRACEhcKE0VQU2tpbGxMZXZlbF9QdXJwbGUQAxIXChNFUFNr";
			array[76] = "aWxsTGV2ZWxfT3JhbmdlEARiBnByb3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[ExprUtility.Multiply((-875938825), (1760768908))];
			array4[ExprUtility.Multiply((-1691519837), (0))] = typeof(EAgainstTag);
			array4[1] = typeof(EPSkillTarget);
			array4[2] = typeof(EATTarget);
			array4[3] = typeof(EAddTarget);
			array4[ExprUtility.Add((2018297415), (-2018297411))] = typeof(EAddSide);
			array4[5] = typeof(EPSkillEvent);
			array4[6] = typeof(EPSkillEventTag);
			array4[7] = typeof(EPSkillTag);
			array4[8] = typeof(EPSkillType);
			array4[9] = typeof(EPSkillEffectType);
			array4[ExprUtility.Add((-201418147), (201418157))] = typeof(ETacticUIType);
			array4[ExprUtility.Multiply((-1698596379), (-1555418321))] = typeof(EScenePassiveUIType);
			array4[12] = typeof(ECharacterPassiveUIType);
			array4[13] = typeof(ECharacterPassiveType);
			array4[ExprUtility.Add((1343776737), (-1343776723))] = typeof(EPSkillChargeType);
			array4[0x7FE0CA88 ^ 2145438343] = typeof(EPSkillChargeSource);
			array4[16] = typeof(EPSkillAttrCheckSource);
			array4[17] = typeof(EPSkillAttrCheckOp);
			array4[18] = typeof(EPSkillAttrCheckTarget);
			array4[ExprUtility.Add((-603827156), (603827175))] = typeof(EPSkillLevel);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
