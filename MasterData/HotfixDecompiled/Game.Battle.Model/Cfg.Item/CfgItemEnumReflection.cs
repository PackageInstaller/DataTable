namespace Cfg.Item
{
	public static class CfgItemEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgItemEnumReflection()
		{
			string[] array = new string[25];
			array[ExprUtility.Multiply((-1691519837), (0))] = "Chhjb25mL2NmZ19pdGVtX2VudW0ucHJvdG8SCGNmZy5pdGVtKk0KCEVCYWdU";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "eXBlEhEKDUVCYWdUeXBlX01BSU4QABIaChZFQmFnVHlwZV9DVUxUSVZBVEVf";
			array[2] = "UFZFEAESEgoORUJhZ1R5cGVfQVJFTkEQAiq8AQoJRUl0ZW1UeXBlEhIKDkVJ";
			array[3] = "dGVtVHlwZV9OT05FEAASFQoRRUl0ZW1UeXBlX1ZJUlRVQUwQARIYChRFSXRl";
			array[4] = "bVR5cGVfQ09OU1VNQUJMRRACEhQKEEVJdGVtVHlwZV9SRVdBUkQQAxIdChlF";
			array[5] = "SXRlbVR5cGVfQ09MTEVDVElPTl9TSE9XEAQSHwobRUl0ZW1UeXBlX0NPTExF";
			array[6] = "Q1RJT05fTk9TSE9XEAUSFAoQRUl0ZW1UeXBlX0lOR0FNRRAGKuwCCg1FSXRl";
			array[7] = "bVNob3dUeXBlEhYKEkVJdGVtU2hvd1R5cGVfTUlTQxAAEhwKGEVJdGVtU2hv";
			array[8] = "d1R5cGVfQ09OU1VNQUJMRRABEhkKFUVJdGVtU2hvd1R5cGVfUEFDS0FHRRAC";
			array[9] = "EhYKEkVJdGVtU2hvd1R5cGVfU0tJThADEhcKE0VJdGVtU2hvd1R5cGVfVlRZ";
			array[ExprUtility.Add((-201418147), (201418157))] = "UEUQBBIeChpFSXRlbVNob3dUeXBlX1BST1RPQ09MQ0FSRBAFEh4KGkVJdGVt";
			array[11] = "U2hvd1R5cGVfU1VQUFBST1RPQ09MEAYSGgoWRUl0ZW1TaG93VHlwZV9DVVJS";
			array[12] = "RU5DWRAHEiAKHEVJdGVtU2hvd1R5cGVfUkVGTEVDVElPTkNBUkQQCBIdChlF";
			array[13] = "SXRlbVNob3dUeXBlX1ZUWVBFX1NUWUxFEAkSHQoZRUl0ZW1TaG93VHlwZV9E";
			array[14] = "T1JNX1JFV0FSRBAKEh0KGUVJdGVtU2hvd1R5cGVfR0xPUllfQkFER0UQCyrB";
			array[0x7FE0CA88 ^ 2145438343] = "AQoQRUl0ZW1RdWFsaXR5VHlwZRIZChVFSXRlbVF1YWxpdHlUeXBlX1RFU1QQ";
			array[16] = "ABIbChdFSXRlbVF1YWxpdHlUeXBlX05PUk1BTBABEh4KGkVJdGVtUXVhbGl0";
			array[17] = "eVR5cGVfRVhDRUxMRU5UEAISHQoZRUl0ZW1RdWFsaXR5VHlwZV9TVVBFUklP";
			array[18] = "UhADEhsKF0VJdGVtUXVhbGl0eVR5cGVfUVVJUVVFEAQSGQoVRUl0ZW1RdWFs";
			array[19] = "aXR5VHlwZV9SQVJFEAUqegoWRUl0ZW1Vc2VDb3VudExpbWl0VHlwZRIfChtF";
			array[ExprUtility.Multiply((-875938825), (1760768908))] = "SXRlbVVzZUNvdW50TGltaXRUeXBlX05PTkUQABIeChpFSXRlbVVzZUNvdW50";
			array[21] = "TGltaXRUeXBlX0RBWRABEh8KG0VJdGVtVXNlQ291bnRMaW1pdFR5cGVfV0VF";
			array[ExprUtility.Multiply((-1705688535), (-2088206810))] = "SxACKm8KCUVGdW5jVHlwZRISCg5FRnVuY1R5cGVfTk9ORRAAEhsKF0VGdW5j";
			array[23] = "VHlwZV9BRERfVElNRVBPV0VSEAESGQoVRUZ1bmNUeXBlX09QRU5fUkVXQVJE";
			array[24] = "EAISFgoSRUZ1bmNUeXBlX1JFRElSRUNUEANiBnByb3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[6];
			array4[ExprUtility.Multiply((-1691519837), (0))] = typeof(EBagType);
			array4[1] = typeof(EItemType);
			array4[2] = typeof(EItemShowType);
			array4[3] = typeof(EItemQualityType);
			array4[ExprUtility.Add((2018297415), (-2018297411))] = typeof(EItemUseCountLimitType);
			array4[5] = typeof(EFuncType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
