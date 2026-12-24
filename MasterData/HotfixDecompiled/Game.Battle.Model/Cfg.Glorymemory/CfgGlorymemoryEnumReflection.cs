namespace Cfg.Glorymemory
{
	public static class CfgGlorymemoryEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgGlorymemoryEnumReflection()
		{
			string[] array = new string[9];
			array[ExprUtility.Multiply((-1691519837), (0))] = "Ch9jb25mL2NmZ19nbG9yeW1lbW9yeV9lbnVtLnByb3RvEg9jZmcuZ2xvcnlt";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "ZW1vcnkqdwoGU2xvdElEEhQKEFNsb3RJRF9GaXJzdFNsb3QQABIVChFTbG90";
			array[2] = "SURfU2Vjb25kU2xvdBABEhQKEFNsb3RJRF9UaHJpZFNsb3QQAhIVChFTbG90";
			array[3] = "SURfRm91cnRoU2xvdBADEhMKD1Nsb3RJRF9UZW1wU2xvdBAEKlUKEUVCYXR0";
			array[4] = "bGVTdGF0dXNUeXBlEiIKHkVCYXR0bGVTdGF0dXNUeXBlX0dsb3J5TnVtZXJp";
			array[5] = "YxAAEhwKGEVCYXR0bGVTdGF0dXNUeXBlX1BTa2lsbBABKl4KD0VCYWRnZUF3";
			array[6] = "YXJkVHlwZRIYChRFQmFkZ2VBd2FyZFR5cGVfSXRlbRAAEhgKFEVCYWRnZUF3";
			array[7] = "YXJkVHlwZV9UYXNrEAESFwoTRUJhZGdlQXdhcmRUeXBlX0FueRACYgZwcm90";
			array[8] = "bzM=";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[3];
			array4[ExprUtility.Multiply((-1691519837), (0))] = typeof(SlotID);
			array4[ExprUtility.Xor((-2097817526), (-2097817525))] = typeof(EBattleStatusType);
			array4[2] = typeof(EBadgeAwardType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
