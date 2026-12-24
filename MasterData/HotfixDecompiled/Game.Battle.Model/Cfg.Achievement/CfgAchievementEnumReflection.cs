namespace Cfg.Achievement
{
	public static class CfgAchievementEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgAchievementEnumReflection()
		{
			string[] array = new string[ExprUtility.Add((-1712765078), (1712765111))];
			array[0] = "Ch9jb25mL2NmZ19hY2hpZXZlbWVudF9lbnVtLnByb3RvEg9jZmcuYWNoaWV2";
			array[1] = "ZW1lbnQqwwEKCUVTaG93VHlwZRISCg5FU2hvd1R5cGVfTm9uZRAAEhMKD0VT";
			array[2] = "aG93VHlwZV9JbnRybxABEhcKE0VTaG93VHlwZV9DaGFyYWN0ZXIQAhIVChFF";
			array[3] = "U2hvd1R5cGVfQ29sbGVjdBADEhEKDUVTaG93VHlwZV9QdlAQBBIUChBFU2hv";
			array[ExprUtility.Add((2018297415), (-2018297411))] = "d1R5cGVfSGlkZGVuEAUSGAoURVNob3dUeXBlX0RpZmZpY3VsdHkQBhIaChZF";
			array[5] = "U2hvd1R5cGVfQWNjb3VudExldmVsEAcqVQoHRVJhcml0eRIQCgxFUmFyaXR5";
			array[6] = "X05vbmUQABIQCgxFUmFyaXR5X0dvbGQQARISCg5FUmFyaXR5X1NpbHZlchAC";
			array[7] = "EhIKDkVSYXJpdHlfQnJvbnplEAMqrwEKFkVCYXR0bGVTdGF0aXN0aWNhbFR5";
			array[8] = "cGUSHwobRUJhdHRsZVN0YXRpc3RpY2FsVHlwZV9PbmNlEAASJwojRUJhdHRs";
			array[9] = "ZVN0YXRpc3RpY2FsVHlwZV9CaXRPcGVyYXRpb24QARIlCiFFQmF0dGxlU3Rh";
			array[10] = "dGlzdGljYWxUeXBlX0FjY3VtdWxhdGUQAhIkCiBFQmF0dGxlU3RhdGlzdGlj";
			array[11] = "YWxUeXBlX0RlZHVwSXBpZBADKrcHCg1FQmF0dGxlU3ViS2V5EhYKEkVCYXR0";
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = "bGVTdWJLZXlfTm9uZRAAEhsKF0VCYXR0bGVTdWJLZXlfU2V2ZW5LaWxsEAES";
			array[13] = "GwoXRUJhdHRsZVN1YktleV9TaG9yeXVrZW4QAhIcChhFQmF0dGxlU3ViS2V5";
			array[ExprUtility.Add((1343776737), (-1343776723))] = "X0NvbnRpbnVlQVAQAxIbChdFQmF0dGxlU3ViS2V5X0Rpc3BlbENudBAEEhoK";
			array[0x7FE0CA88 ^ 2145438343] = "FkVCYXR0bGVTdWJLZXlfUWlTaGFDbnQQBRIaChZFQmF0dGxlU3ViS2V5X1Bv";
			array[16] = "SnVuQ250EAYSHwobRUJhdHRsZVN1YktleV9YaW5aaGlZdWFuQ250EAcSHgoa";
			array[17] = "RUJhdHRsZVN1YktleV9TaGFaaGlIYWlDbnQQCBIaChZFQmF0dGxlU3ViS2V5";
			array[18] = "X1RpZUJpQ250EAkSHAoYRUJhdHRsZVN1YktleV9CYVNodWFpQ250EAoSGQoV";
			array[19] = "RUJhdHRsZVN1YktleV9EaVlhQ250EAsSGQoVRUJhdHRsZVN1YktleV9XdVlh";
			array[20] = "Q250EAwSIAocRUJhdHRsZVN1YktleV9aaGlHYW9aaGlUYUNudBANEh8KG0VC";
			array[21] = "YXR0bGVTdWJLZXlfQnVNaWVaaGlUYUNudBAOEiIKHkVCYXR0bGVTdWJLZXlf";
			array[22] = "VGFuTGFuWmhpWnVpSGVhbBAPEiEKHUVCYXR0bGVTdWJLZXlfRGFpRHVvWmhp";
			array[23] = "WnVpQ250EBASHwobRUJhdHRsZVN1YktleV9ZaVNoZW5SdUp1Q250EBESIQod";
			array[24] = "RUJhdHRsZVN1YktleV9ZdW5DaG91V2VpV29DbnQQEhIeChpFQmF0dGxlU3Vi";
			array[25] = "S2V5X0ppZURvdVNoaUNudBATEhwKGEVCYXR0bGVTdWJLZXlfU2hlbmdFbkNu";
			array[ExprUtility.Add((2138361805), (-2138361779))] = "dBAUEhwKGEVCYXR0bGVTdWJLZXlfV2FuZ0Rhb0NudBAVEhwKGEVCYXR0bGVT";
			array[0x663CB294 ^ 1715253903] = "dWJLZXlfWmhhbkRvdUNudBAWEhwKGEVCYXR0bGVTdWJLZXlfTmFpRG91SGVh";
			array[28] = "bBAXEiEKHUVCYXR0bGVTdWJLZXlfU2hhWmlRaWFuQmVpQ250EBgSIQodRUJh";
			array[29] = "dHRsZVN1YktleV9YaW5ZdW5CYW9CYW9DbnQQGRIgChxFQmF0dGxlU3ViS2V5";
			array[ExprUtility.Xor((597055633), (597055631))] = "X0J1TWllWmhpWmhpQ250EBoSIwofRUJhdHRsZVN1YktleV9DaG9uZ0Zlbmda";
			array[31] = "aGlRaUNudBAbEh8KG0VCYXR0bGVTdWJLZXlfRGFDaGFuSmlaaUNudBAcEhwK";
			array[32] = "GEVCYXR0bGVTdWJLZXlfSGFvRGFHZUNudBAdYgZwcm90bzM=";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[ExprUtility.Add((2018297415), (-2018297411))];
			array4[0] = typeof(EShowType);
			array4[1] = typeof(ERarity);
			array4[2] = typeof(EBattleStatisticalType);
			array4[3] = typeof(EBattleSubKey);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
