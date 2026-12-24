namespace Cfg.Syscommon
{
	public static class CfgSyscommonEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgSyscommonEnumReflection()
		{
			string[] array = new string[ExprUtility.Xor((568831901), (568831959))];
			array[ExprUtility.Multiply((-1691519837), (0))] = "Ch1jb25mL2NmZ19zeXNjb21tb25fZW51bS5wcm90bxINY2ZnLnN5c2NvbW1v";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "birmCAoLRVN5c3RlbVR5cGUSFwoTRVN5c3RlbVR5cGVfVW5rbm93bhAAEh0K";
			array[2] = "GUVTeXN0ZW1UeXBlX01haW5JbnRlcmZhY2UQARIZChVFU3lzdGVtVHlwZV9D";
			array[3] = "dWx0aXZhdGUQAhIdChlFU3lzdGVtVHlwZV9DaGFyYWN0ZXJSb29tEAMSIgoe";
			array[4] = "RVN5c3RlbVR5cGVfQ2hhcmFjdGVyU3RhckNoYXJ0EAQSGwoXRVN5c3RlbVR5";
			array[5] = "cGVfQ2VydGlmaWNhdGUQBRIcChhFU3lzdGVtVHlwZV9Qcm90b2NvbENhcmQQ";
			array[6] = "BhIYChRFU3lzdGVtVHlwZV9DaGVzc0JhZxAHEhsKF0VTeXN0ZW1UeXBlX0Fj";
			array[7] = "aGlldmVtZW50EAgSGAoURVN5c3RlbVR5cGVfU2V0dGluZ3MQCRIUChBFU3lz";
			array[8] = "dGVtVHlwZV9NYWlsEAoSFQoRRVN5c3RlbVR5cGVfTXVzaWMQCxIZChVFU3lz";
			array[9] = "dGVtVHlwZV9Db21tb25CYWcQDBIcChhFU3lzdGVtVHlwZV9Bbm5vdW5jZW1l";
			array[10] = "bnQQDRIUChBFU3lzdGVtVHlwZV9NYWxsEA4SGAoURVN5c3RlbVR5cGVfQWN0";
			array[11] = "aXZpdHkQDxIXChNFU3lzdGVtVHlwZV9GYWlyUFZQEBASGQoVRVN5c3RlbVR5";
			array[12] = "cGVfQWdlUHJvbXB0EBESFgoSRVN5c3RlbVR5cGVfTGVhZGVyEBISGwoXRVN5";
			array[13] = "c3RlbVR5cGVfR2xvcnlNZW1vcnkQExIhCh1FU3lzdGVtVHlwZV9Qcm90b2Nv";
			array[14] = "bENhcmRTa2lsbBAUEhcKE0VTeXN0ZW1UeXBlX1Jvb21QdnAQFRIeChpFU3lz";
			array[0x7FE0CA88 ^ 2145438343] = "dGVtVHlwZV9Qcm9ncmVzc2lvblB2cBAWEhMKD0VTeXN0ZW1UeXBlX1B2cBAX";
			array[16] = "EhoKFkVTeXN0ZW1UeXBlX0NvbGxlY3Rpb24QGBIWChJFU3lzdGVtVHlwZV9N";
			array[17] = "eUlkb2wQGRIfChtFU3lzdGVtVHlwZV9Db2FjaFByaXZpbGVnZXMQGhIZChVF";
			array[18] = "U3lzdGVtVHlwZV9HcmFuZFNsYW0QGxIbChdFU3lzdGVtVHlwZV9DaGVzc1Jl";
			array[ExprUtility.Add((-603827156), (603827175))] = "Y29yZBAcEhwKGEVTeXN0ZW1UeXBlX0JvYXJkRmVhdHVyZRAdEh8KG0VTeXN0";
			array[20] = "ZW1UeXBlX0dpdmVVcEN1bHRpdmF0ZRAeEh4KGkVTeXN0ZW1UeXBlX0NoYWxs";
			array[21] = "ZW5nZUxldmVsEB8SFQoRRVN5c3RlbVR5cGVfUG9wdXAQIBIWChJFU3lzdGVt";
			array[22] = "VHlwZV9CYW5uZXIQIRIWChJFU3lzdGVtVHlwZV9Hcm93dGgQIhIXChNFU3lz";
			array[23] = "dGVtVHlwZV9Sb29tUHZlECMSIAocRVN5c3RlbVR5cGVfQ2hhcmFjdGVyRGV0";
			array[24] = "YWlscxAkEhsKF0VTeXN0ZW1UeXBlX1ZHYW1lU2VsZWN0ECUSHAoYRVN5c3Rl";
			array[ExprUtility.Xor((1470916642), (1470916667))] = "bVR5cGVfVkdhbWVKb3VybmV5ECYSHAoYRVN5c3RlbVR5cGVfR2xvcnlKb3Vy";
			array[ExprUtility.Add((2138361805), (-2138361779))] = "bmV5ECcqbQoSRVN5c3RlbUVudHJ5U3RhdHVzEhsKF0VTeXN0ZW1FbnRyeVN0";
			array[0x663CB294 ^ 1715253903] = "YXR1c19TaG93EAASGwoXRVN5c3RlbUVudHJ5U3RhdHVzX0hpZGUQARIdChlF";
			array[28] = "U3lzdGVtRW50cnlTdGF0dXNfRm9yYmlkEAIqxAYKEUVTeXN0ZW1Eb21haW5U";
			array[29] = "eXBlEhwKGEVTeXN0ZW1Eb21haW5UeXBlX0NvbW1vbhAAEhsKF0VTeXN0ZW1E";
			array[0x23965891 ^ 597055631] = "b21haW5UeXBlX0xvYmJ5EAESIQodRVN5c3RlbURvbWFpblR5cGVfQ3VsdGl2";
			array[31] = "YXRpb24QAhIfChtFU3lzdGVtRG9tYWluVHlwZV9DaGFyYWN0ZXIQAxIfChtF";
			array[32] = "U3lzdGVtRG9tYWluVHlwZV9Eb3JtaXRvcnkQBBIdChlFU3lzdGVtRG9tYWlu";
			array[33] = "VHlwZV9GYWlyUFZQEAUSHgoaRVN5c3RlbURvbWFpblR5cGVfU2NlbmFyaW8Q";
			array[34] = "BhIgChxFU3lzdGVtRG9tYWluVHlwZV9NZW1vcnlDYXJkEAcSJAogRVN5c3Rl";
			array[35] = "bURvbWFpblR5cGVfUmVmbGVjdGlvbkNhcmQQCBIgChxFU3lzdGVtRG9tYWlu";
			array[36] = "VHlwZV9Bc3Npc3RDYXJkEAkSHAoYRVN5c3RlbURvbWFpblR5cGVfTGVhZGVy";
			array[37] = "EAoSHgoaRVN5c3RlbURvbWFpblR5cGVfQmFja3BhY2sQCxIhCh1FU3lzdGVt";
			array[38] = "RG9tYWluVHlwZV9BY2hpZXZlbWVudBAMEhoKFkVTeXN0ZW1Eb21haW5UeXBl";
			array[ExprUtility.Add((211491680), (-211491641))] = "X01haWwQDRIbChdFU3lzdGVtRG9tYWluVHlwZV9Db2FjaBAOEhwKGEVTeXN0";
			array[40] = "ZW1Eb21haW5UeXBlX015SWRvbBAPEiEKHUVTeXN0ZW1Eb21haW5UeXBlX0ds";
			array[ExprUtility.Add((589979090), (-589979049))] = "b3J5TWVtb3J5EBASJAogRVN5c3RlbURvbWFpblR5cGVfQWN0aXZpdHlDZW50";
			array[ExprUtility.Add((-890109571), (890109613))] = "ZXIQERIeChpFU3lzdGVtRG9tYWluVHlwZV9TZXR0aW5ncxASEhsKF0VTeXN0";
			array[ExprUtility.Xor((-239410172), (-239410129))] = "ZW1Eb21haW5UeXBlX0xvZ2luEGUSHQoYRVN5c3RlbURvbWFpblR5cGVfQmF0";
			array[44] = "dGxlEMkBEh0KGEVTeXN0ZW1Eb21haW5UeXBlX05ld2JpZRCtAhIhChxFU3lz";
			array[45] = "dGVtRG9tYWluVHlwZV9TdG9yeURlYnVnEN4HEiIKHUVTeXN0ZW1Eb21haW5U";
			array[46] = "eXBlX0VmZmVjdERlYnVnEN8HEiMKFkVTeXN0ZW1Eb21haW5UeXBlX05vbmUQ";
			array[47] = "////////////ASqqAQoVRVN5c3RlbURvbWFpbkNhdGVnb3J5Eh4KGkVTeXN0";
			array[2107430259 ^ 0x7D9CD543] = "ZW1Eb21haW5DYXRlZ29yeV9CYXNlEAASJAogRVN5c3RlbURvbWFpbkNhdGVn";
			array[49] = "b3J5X0FkZGl0aW9uYWwQARIiCh5FU3lzdGVtRG9tYWluQ2F0ZWdvcnlfUmVz";
			array[50] = "aWRlbnQQAhInChpFU3lzdGVtRG9tYWluQ2F0ZWdvcnlfTm9uZRD/////////";
			array[51] = "//8BKpUBChRFRG9ybU9zc0VudGVyQ2hhbm5lbBIdChlFRG9ybU9zc0VudGVy";
			array[52] = "Q2hhbm5lbF9Ob25lEAASHwobRURvcm1Pc3NFbnRlckNoYW5uZWxfU3dpdGNo";
			array[ExprUtility.Xor((-913963586), (-913963637))] = "EAESHQoZRURvcm1Pc3NFbnRlckNoYW5uZWxfTWFpbhACEh4KGkVEb3JtT3Nz";
			array[54] = "RW50ZXJDaGFubmVsX090aGVyEAMqsgIKF0VEb3JtT3NzQ2hhcmFjdGVyU3Rh";
			array[55] = "dHVzEi0KKUVEb3JtT3NzQ2hhcmFjdGVyU3RhdHVzX0VNUFRZX1BMQUNFSE9M";
			array[56] = "REVSEAASJQohRURvcm1Pc3NDaGFyYWN0ZXJTdGF0dXNfTG9iYnlJZGxlEAES";
			array[57] = "JAogRURvcm1Pc3NDaGFyYWN0ZXJTdGF0dXNfRG9ybUlkbGUQAhIlCiFFRG9y";
			array[58] = "bU9zc0NoYXJhY3RlclN0YXR1c19Mb2JieUxpdmUQAxIkCiBFRG9ybU9zc0No";
			array[0x7D30D9B4 ^ 2100353423] = "YXJhY3RlclN0YXR1c19Eb3JtTGl2ZRAEEigKJEVEb3JtT3NzQ2hhcmFjdGVy";
			array[60] = "U3RhdHVzX0JlaW5nVmlzaXRlZBAFEiQKIEVEb3JtT3NzQ2hhcmFjdGVyU3Rh";
			array[ExprUtility.Xor((331571430), (331571419))] = "dHVzX1Zpc2l0aW5nEAYqxgIKFUVPc3NQbGF5ZXJDbGlja0FjdGlvbhIeChpF";
			array[62] = "T3NzUGxheWVyQ2xpY2tBY3Rpb25fTm9uZRAAEiQKIEVPc3NQbGF5ZXJDbGlj";
			array[ExprUtility.Add((575908696), (-575908633))] = "a0FjdGlvbl9FbnRlclJlY2FwEAESIwofRU9zc1BsYXllckNsaWNrQWN0aW9u";
			array[64] = "X0NsaWNrSXRlbRACEiAKHEVPc3NQbGF5ZXJDbGlja0FjdGlvbl9SZXBsYXkQ";
			array[65] = "AxIjCh9FT3NzUGxheWVyQ2xpY2tBY3Rpb25fQXVkaW9QbGF5EAQSJAogRU9z";
			array[66] = "c1BsYXllckNsaWNrQWN0aW9uX0F1ZGlvQnJlYWsQBRIqCiZFT3NzUGxheWVy";
			array[ExprUtility.Multiply((-2022886147), (-1018384833))] = "Q2xpY2tBY3Rpb25fRW50ZXJDdWx0aXZhdGlvbhAGEikKJUVPc3NQbGF5ZXJD";
			array[68] = "bGlja0FjdGlvbl9FeGl0Q3VsdGl2YXRpb24QByq9AQoZRU9zc1Bsb3RSZWNh";
			array[ExprUtility.Add((1442610990), (-1442610921))] = "cEVudGVyQ2hhbm5lbBIiCh5FT3NzUGxvdFJlY2FwRW50ZXJDaGFubmVsX05v";
			array[70] = "bmUQABIiCh5FT3NzUGxvdFJlY2FwRW50ZXJDaGFubmVsX0Rvcm0QARIpCiVF";
			array[71] = "T3NzUGxvdFJlY2FwRW50ZXJDaGFubmVsX1NjcmlwdFJlY2FwEAISLQopRU9z";
			array[72] = "c1Bsb3RSZWNhcEVudGVyQ2hhbm5lbF9DdWx0aXZhdGlvbk1lbnUQA2IGcHJv";
			array[73] = "dG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[ExprUtility.Multiply((-1691519837), (0))];
			System.Type[] array4 = new System.Type[8];
			array4[0] = typeof(ESystemType);
			array4[1] = typeof(ESystemEntryStatus);
			array4[2] = typeof(ESystemDomainType);
			array4[3] = typeof(ESystemDomainCategory);
			array4[4] = typeof(EDormOssEnterChannel);
			array4[5] = typeof(EDormOssCharacterStatus);
			array4[6] = typeof(EOssPlayerClickAction);
			array4[7] = typeof(EOssPlotRecapEnterChannel);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
