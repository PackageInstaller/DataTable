namespace Cfg.Sound
{
	public static class CfgSoundEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgSoundEnumReflection()
		{
			string[] array = new string[ExprUtility.Add((-1712765078), (1712765111))];
			array[0] = "Chljb25mL2NmZ19zb3VuZF9lbnVtLnByb3RvEgljZmcuc291bmQqOAoKRVNv";
			array[1] = "dW5kVHlwZRIUChBFU291bmRUeXBlX1BsYW5lEAASFAoQRVNvdW5kVHlwZV9T";
			array[2] = "cGFjZRABKk8KEEVTb3VuZEZvbGxvd1R5cGUSHgoaRVNvdW5kRm9sbG93VHlw";
			array[3] = "ZV9Ob3RGb2xsb3cQABIbChdFU291bmRGb2xsb3dUeXBlX0ZvbGxvdxABKukJ";
			array[ExprUtility.Add((2018297415), (-2018297411))] = "ChBFVlR5cGVXZWFwb25UeXBlEhkKFUVWVHlwZVdlYXBvblR5cGVfTnVsbBAA";
			array[5] = "EiUKIUVWVHlwZVdlYXBvblR5cGVfeGluZ3RvbmdfY29tYm9fMRAEEiYKIkVW";
			array[6] = "VHlwZVdlYXBvblR5cGVfeGluZ3Rvbmdfd2VhcG9uXzEQARIiCh5FVlR5cGVX";
			array[7] = "ZWFwb25UeXBlX3FpaGFpX2NvbWJvXzEQAxIjCh9FVlR5cGVXZWFwb25UeXBl";
			array[8] = "X3FpaGFpX3dlYXBvbl8xEAISKAokRVZUeXBlV2VhcG9uVHlwZV94dWFueGlh";
			array[9] = "b3poaV9jb21ib18xEAUSKQolRVZUeXBlV2VhcG9uVHlwZV94dWFueGlhb3po";
			array[10] = "aV93ZWFwb25fMRAGEikKJUVWVHlwZVdlYXBvblR5cGVfeHVhbnhpYW96aGlf";
			array[11] = "d2VhcG9uXzIQBxIiCh5FVlR5cGVXZWFwb25UeXBlX3RhZmVpX2NvbWJvXzEQ";
			array[12] = "CBIjCh9FVlR5cGVXZWFwb25UeXBlX3RhZmVpX3dlYXBvbl8xEAkSIwofRVZU";
			array[13] = "eXBlV2VhcG9uVHlwZV90YWZlaV93ZWFwb25fMhAKEiMKH0VWVHlwZVdlYXBv";
			array[14] = "blR5cGVfdGFmZWlfd2VhcG9uXzMQCxIjCh9FVlR5cGVXZWFwb25UeXBlX3h1";
			array[0x7FE0CA88 ^ 2145438343] = "ZWdhb19jb21ib18xEAwSJAogRVZUeXBlV2VhcG9uVHlwZV94dWVnYW9fd2Vh";
			array[16] = "cG9uXzEQDRIkCiBFVlR5cGVXZWFwb25UeXBlX3h1ZWdhb193ZWFwb25fMhAO";
			array[17] = "EiIKHkVWVHlwZVdlYXBvblR5cGVfeWl3YW5fY29tYm9fMRAPEiMKH0VWVHlw";
			array[18] = "ZVdlYXBvblR5cGVfeWl3YW5fd2VhcG9uXzEQEBIlCiFFVlR5cGVXZWFwb25U";
			array[19] = "eXBlX3phb2Rhb2ppX2NvbWJvXzEQERImCiJFVlR5cGVXZWFwb25UeXBlX3ph";
			array[20] = "b2Rhb2ppX3dlYXBvbl8xEBISJwojRVZUeXBlV2VhcG9uVHlwZV9iYWlzaGVu";
			array[ExprUtility.Add((-225272162), (225272183))] = "eWFvX2NvbWJvXzEQExIoCiRFVlR5cGVXZWFwb25UeXBlX2JhaXNoZW55YW9f";
			array[22] = "d2VhcG9uXzEQFBIlCiFFVlR5cGVXZWFwb25UeXBlX2RvbmdhaWxpX2NvbWJv";
			array[23] = "XzEQFRImCiJFVlR5cGVXZWFwb25UeXBlX2RvbmdhaWxpX3dlYXBvbl8xEBYS";
			array[ExprUtility.Xor((-1461353317), (-1461353341))] = "IwofRVZUeXBlV2VhcG9uVHlwZV9uYWx1bHVfY29tYm9fMRAXEiQKIEVWVHlw";
			array[ExprUtility.Xor((1470916642), (1470916667))] = "ZVdlYXBvblR5cGVfbmFsdWx1X3dlYXBvbl8xEBgSJQohRVZUeXBlV2VhcG9u";
			array[26] = "VHlwZV90aWFuZG91X3dlYXBvbl8xEBkSKAokRVZUeXBlV2VhcG9uVHlwZV96";
			array[ExprUtility.Xor((1715253908), (1715253903))] = "aGV5dWFubHVsdV9jb21ib18xEBoSKQolRVZUeXBlV2VhcG9uVHlwZV96aGV5";
			array[28] = "dWFubHVsdV93ZWFwb25fMRAbEikKJUVWVHlwZVdlYXBvblR5cGVfemhleXVh";
			array[29] = "bmx1bHVfd2VhcG9uXzIQHBIkCiBFVlR5cGVXZWFwb25UeXBlX3NoYW5iYW9f";
			array[0x23965891 ^ 597055631] = "Y29tYm9fMRAdEiUKIUVWVHlwZVdlYXBvblR5cGVfc2hhbmJhb193ZWFwb25f";
			array[ExprUtility.Add((-883016648), (883016679))] = "MRAeEiUKIUVWVHlwZVdlYXBvblR5cGVfc2hhbmJhb193ZWFwb25fMhAfYgZw";
			array[32] = "cm90bzM=";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[3];
			array4[0] = typeof(ESoundType);
			array4[ExprUtility.Xor((-2097817526), (-2097817525))] = typeof(ESoundFollowType);
			array4[2] = typeof(EVTypeWeaponType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
