namespace Cfg.Setting
{
	public static class CfgSettingEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgSettingEnumReflection()
		{
			string[] array = new string[28];
			array[ExprUtility.Multiply((-1691519837), (0))] = "Chtjb25mL2NmZ19zZXR0aW5nX2VudW0ucHJvdG8SC2NmZy5zZXR0aW5nKpcB";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "CgpFTWFqb3JUeXBlEhMKD0VNYWpvclR5cGVfTk9ORRAAEhcKE0VNYWpvclR5";
			array[2] = "cGVfR1JBUEhJQ1MQARIUChBFTWFqb3JUeXBlX1NPVU5EEAISFwoTRU1ham9y";
			array[3] = "VHlwZV9HQU1FUExBWRADEhQKEEVNYWpvclR5cGVfT1RIRVIQBBIWChJFTWFq";
			array[4] = "b3JUeXBlX0FQUElDT04QBSq7AQoLRU9wdGlvblR5cGUSFgoSRU9wdGlvblR5";
			array[5] = "cGVfQkFOTkVSEAASGAoURU9wdGlvblR5cGVfRFJPUERPV04QARIWChJFT3B0";
			array[6] = "aW9uVHlwZV9TTElERVIQAhIWChJFT3B0aW9uVHlwZV9TV0lUQ0gQAxIWChJF";
			array[7] = "T3B0aW9uVHlwZV9MT0dPVVQQBBITCg9FT3B0aW9uVHlwZV9VUkwQBRIdChlF";
			array[8] = "T3B0aW9uVHlwZV9JQ09OX1NFTEVDVE9SEAYqhAEKDUVQbGF0Zm9ybVR5cGUS";
			array[9] = "IwofRVBsYXRmb3JtVHlwZV9FTVBUWV9QTEFDRUhPTERFUhAAEhwKGEVQbGF0";
			array[ExprUtility.Add((-201418147), (201418157))] = "Zm9ybVR5cGVfU3RhbmRhbG9uZRABEhkKFUVQbGF0Zm9ybVR5cGVfQW5kcm9p";
			array[11] = "ZBACEhUKEUVQbGF0Zm9ybVR5cGVfSU9TEAQqxwEKCkVNaW5vclR5cGUSEwoP";
			array[12] = "RU1pbm9yVHlwZV9OT05FEAASFwoTRU1pbm9yVHlwZV9HUkFQSElDUxABEhcK";
			array[13] = "E0VNaW5vclR5cGVfQURWQU5DRUQQAhIVChFFTWlub3JUeXBlX1ZPTFVNRRAD";
			array[14] = "EhQKEEVNaW5vclR5cGVfU1RPUlkQBBIWChJFTWlub3JUeXBlX0FDQ09VTlQQ";
			array[0x7FE0CA88 ^ 2145438343] = "BRIVChFFTWlub3JUeXBlX05PVElDRRAGEhYKEkVNaW5vclR5cGVfQVBQSUNP";
			array[16] = "ThAHKvYDChBFUGVyZm9ybWFuY2VUeXBlEhkKFUVQZXJmb3JtYW5jZVR5cGVf";
			array[17] = "R1RBTxAAEiQKIEVQZXJmb3JtYW5jZVR5cGVfUGVyT2JqZWN0U2hhZG93EAIS";
			array[18] = "GAoURVBlcmZvcm1hbmNlVHlwZV9DU00QAxIkCiBFUGVyZm9ybWFuY2VUeXBl";
			array[19] = "X1ZvbHVtZXRyaWNMaWdodBAEEiIKHkVQZXJmb3JtYW5jZVR5cGVfVm9sdW1l";
			array[20] = "dHJpY0ZvZxAFEiQKIEVQZXJmb3JtYW5jZVR5cGVfU3VwZXJSZXNvbHV0aW9u";
			array[21] = "EAYSHwobRVBlcmZvcm1hbmNlVHlwZV9SZXNvbHV0aW9uEAgSHgoaRVBlcmZv";
			array[22] = "cm1hbmNlVHlwZV9TaGFkZXJMT0QQCRIfChtFUGVyZm9ybWFuY2VUeXBlX01h";
			array[23] = "Z2ljQ2xvdGgQChIlCiFFUGVyZm9ybWFuY2VUeXBlX0hpZ2hRdWFsaXR5Qmxv";
			array[24] = "b20QDBIhCh1FUGVyZm9ybWFuY2VUeXBlX01pcnJvclJlbmRlchANEhkKFUVQ";
			array[25] = "ZXJmb3JtYW5jZVR5cGVfU1NSUhAOEi4KKkVQZXJmb3JtYW5jZVR5cGVfRWZm";
			array[26] = "ZWN0T2ZmVGhlU2NyZWVuRmVhdHVyZRAPEiAKG0VQZXJmb3JtYW5jZVR5cGVf";
			array[0x663CB294 ^ 1715253903] = "R3JhZGVMZXZlbBDnB2IGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[5];
			array4[0] = typeof(EMajorType);
			array4[ExprUtility.Xor((-2097817526), (-2097817525))] = typeof(EOptionType);
			array4[2] = typeof(EPlatformType);
			array4[3] = typeof(EMinorType);
			array4[4] = typeof(EPerformanceType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
