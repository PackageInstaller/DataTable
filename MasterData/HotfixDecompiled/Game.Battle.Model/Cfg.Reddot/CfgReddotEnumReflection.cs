namespace Cfg.Reddot
{
	public static class CfgReddotEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgReddotEnumReflection()
		{
			string[] array = new string[49];
			array[0] = "Chpjb25mL2NmZ19yZWRkb3RfZW51bS5wcm90bxIKY2ZnLnJlZGRvdCq2DgoH";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "RVJlZERvdBIQCgxFUmVkRG90X05vbmUQABIQCgxFUmVkRG90X01haW4QARIT";
			array[2] = "Cg9FUmVkRG90X0FjaGlldmUQAhIcChhFUmVkRG90X0FjaGlldmVfT3ZlcnZp";
			array[3] = "ZXcQAxIZChVFUmVkRG90X0FjaGlldmVfU3RvcnkQBBIYChRFUmVkRG90X0Fj";
			array[4] = "aGlldmVfUm9sZRAFEhsKF0VSZWREb3RfQWNoaWV2ZV9Db2xsZWN0EAYSGQoV";
			array[5] = "RVJlZERvdF9BY2hpZXZlX0V2ZW50EAcSGQoVRVJlZERvdF9BY2hpZXZlX0Zp";
			array[6] = "bmFsEAgSFwoTRVJlZERvdF9NYWluX0xlYWRlchAJEh0KGUVSZWREb3RfTWFp";
			array[7] = "bl9MZWFkZXJfU3BhY2UQChIQCgxFUmVkRG90X01haWwQCxISCg5FUmVkRG90";
			array[8] = "X05vdGljZRAMEhAKDEVSZWREb3RfRG9ybRANEhUKEUVSZWREb3RfTWFpbl9D";
			array[9] = "YXJkEA4SFAoQRVJlZERvdF9NYWluX0JhZxAPEhsKF0VSZWREb3RfTWFpbl9C";
			array[10] = "YWdfUmVjZW50EBASGgoWRVJlZERvdF9BY2hpZXZlX0hlbHBlchAREhsKF0VS";
			array[11] = "ZWREb3RfTWFpbl9CYWdfSGVscGVyEBISFQoRRVJlZERvdF9Eb3JtT3RoZXIQ";
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = "ExIXChNFUmVkRG90X0Rvcm1DdXJyZW50EBQSFwoTRVJlZERvdF9HbG9yeU1l";
			array[13] = "bW9yeRAVEhQKEEVSZWREb3RfTmV3SW50ZWwQFhITCg9FUmVkRG90X1Nob3BC";
			array[ExprUtility.Add((1343776737), (-1343776723))] = "dXkQFxIfChtFUmVkRG90X0dsb3J5TWVtb3J5VGVtcFRlYW0QGBIcChhFUmVk";
			array[ExprUtility.Xor((2145438344), (2145438343))] = "RG90X0dsb3J5TWVtb3J5QmFkZ2UQGRIeChpFUmVkRG90X0dsb3J5TWVtb3J5";
			array[16] = "Q2hhcHRlchAaEhEKDUVSZWREb3RfQ29hY2gQGxIbChdFUmVkRG90X0NvYWNo";
			array[17] = "X0NoYWxsZW5nZRAcEhsKF0VSZWREb3RfQ29hY2hfUHJpdmlsZWdlEB0SGAoU";
			array[18] = "RVJlZERvdF9Db2FjaF9TdXBwbHkQHhISCg5FUmVkRG90X015aWRvbBAfEhkK";
			array[19] = "FUVSZWREb3RfTXlpZG9sX1RpY2tldBAgEhwKGEVSZWREb3RfTXlpZG9sX1dl";
			array[20] = "ZWtDbGVhchAhEhAKDEVSZWREb3RfR3JvdxAiEhwKGEVSZWREb3RfR3Jvd19B";
			array[ExprUtility.Add((-225272162), (225272183))] = "c3Npc3RTa2lsbBAjEhIKDkVSZWREb3RfU2NyaXB0ECQSHAoYRVJlZERvdF9T";
			array[ExprUtility.Multiply((-1705688535), (-2088206810))] = "Y3JpcHRfTmV3U2NyaXB0ECUSHwobRVJlZERvdF9TY3JpcHRfU3VydmV5UmV3";
			array[23] = "YXJkECYSIQodRVJlZERvdF9SdWJiaW5nQXNzaXN0T3ZlckxvYWQQJxIWChJF";
			array[24] = "UmVkRG90X0NvbW1pc3Npb24QKBITCg9FUmVkRG90X0ZhaXJQVlAQKRIbChdF";
			array[ExprUtility.Xor((1470916642), (1470916667))] = "UmVkRG90X0N1bHRpTWVudV9Ta2lsbBAqEhsKF0VSZWREb3RfQ3VsdGlNZW51";
			array[26] = "X0JvYXJkECsSGgoWRVJlZERvdF9GYWlyUFZQX0ludml0ZRAsEhgKFEVSZWRE";
			array[0x663CB294 ^ 1715253903] = "b3RfRmFpclBWUF9QZWFrEC0SGwoXRVJlZERvdF9GYWlyUFZQX0JhbGFuY2UQ";
			array[28] = "LhIaChZFUmVkRG90X0dyb3dBc3Npc3RSb290EC8SHAoYRVJlZERvdF9Mb2Ji";
			array[29] = "eU5vRW5lcmd5VGlwEDASIAocRVJlZERvdF9Hcm93Um9vdEFzc2lzdFVubG9j";
			array[0x23965891 ^ 597055631] = "axAxEhsKF0VSZWREb3RfVnR1YmVyQ2hhbGxlbmdlEDISFAoQRVJlZERvdF9B";
			array[31] = "Y3Rpdml0eRAzEhwKGEVSZWREb3RfQ29tbWlzc2lvblVubG9jaxA0EhoKFkVS";
			array[32] = "ZWREb3RfTWVtb3J5Q2FyZEZ1bGwQNRIcChhFUmVkRG90X0Fzc2lzdENhcmRT";
			array[ExprUtility.Add((-1712765078), (1712765111))] = "dGFyVXAQNhIZChVFUmVkRG90X0Fzc2lzdENhcmROZXcQNxIfChtFUmVkRG90";
			array[34] = "X1Z0dWJlckNoYWxsZW5nZVRhc2sQOBIiCh5FUmVkRG90X0xvYmJ5Q2hhbGxl";
			array[35] = "bmdlTGV2ZWxUaXAQORIWChJFUmVkRG90X0NvbGxlY3Rpb24QOhIiCh5FUmVk";
			array[36] = "RG90X0dyb3dVbmxvY2tOZXdDaGFyYWN0ZXIQOxIdChlFUmVkRG90X0Rvcm1W";
			array[37] = "dHViZXJVcGdyYWRlEDwSHgoaRVJlZERvdF9BY2hpZXZlX0RpZmZpY3VsdHkQ";
			array[38] = "PRIgChxFUmVkRG90X0FjaGlldmVfQWNjb3VudExldmVsED4SHAoYRVJlZERv";
			array[39] = "dF9Mb2JieUNvYWNoTHYzVGlwED8SJgoiRVJlZERvdF9Mb2JieUN1bHRpdmF0";
			array[40] = "ZUZpcnN0RG9uZVRpcBBAEiYKIkVSZWREb3RfTG9iYnlDdWx0aXZhdGVUcnlI";
			array[ExprUtility.Add((589979090), (-589979049))] = "YXJkZXJUaXAQQRIgChxFUmVkRG90X0xvYmJ5TmV3U2NyaXB0VW5sb2NrEEIq";
			array[ExprUtility.Add((-890109571), (890109613))] = "5AEKDEVSZWREb3RTdHlsZRIYChRFUmVkRG90U3R5bGVfRGVmYXVsdBAAEhYK";
			array[43] = "EkVSZWREb3RTdHlsZV9Db3VudBABEh4KGkVSZWREb3RTdHlsZV9CdWJibGVE";
			array[ExprUtility.Xor((-1719841873), (-1719841917))] = "ZWZhdWx0EAISGwoXRVJlZERvdFN0eWxlX0J1YmJsZVRpbWUQAxIUChBFUmVk";
			array[ExprUtility.Multiply((-2142949513), (1299177083))] = "RG90U3R5bGVfTmV3EAQSHQoZRVJlZERvdFN0eWxlX015aWRvbEJ1YmJsZRAF";
			array[46] = "EhUKEUVSZWREb3RTdHlsZV9GdWxsEAYSGQoVRVJlZERvdFN0eWxlX092ZXJM";
			array[47] = "b2FkEAcqQAoNRVJlZERvdFN0YXR1cxIXChNFUmVkRG90U3RhdHVzX0Nsb3Nl";
			array[2107430259 ^ 0x7D9CD543] = "EAASFgoSRVJlZERvdFN0YXR1c19PcGVuEAFiBnByb3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[3];
			array4[0] = typeof(ERedDot);
			array4[ExprUtility.Xor((-2097817526), (-2097817525))] = typeof(ERedDotStyle);
			array4[2] = typeof(ERedDotStatus);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
