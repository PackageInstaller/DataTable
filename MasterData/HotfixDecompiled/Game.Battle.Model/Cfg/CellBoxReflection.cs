namespace Cfg
{
	public static class CellBoxReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CellBoxReflection()
		{
			string[] array = new string[10];
			array[0] = "ChJjb25mL0NlbGxCb3gucHJvdG8SA2NmZyIiCgpWZWN0b3IyaW50EgkKAXgY";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "ASABKAUSCQoBeRgCIAEoBSJfCgdCb3hDZWxsEgwKBHR5cGUYASABKAUSDQoF";
			array[2] = "Z3JvdXAYAiABKAUSEQoJYnVmZlN0YXRlGAMgASgFEhAKCGJIYXNMb2NrGAQg";
			array[3] = "ASgIEhIKCnVubG9ja0Nvc3QYBSABKAUiKAoGQm94Um93Eh4KCGVsZW1lbnRz";
			array[4] = "GAEgAygLMgwuY2ZnLkJveENlbGwitQEKB0JveERhdGESHQoEc2l6ZRgBIAEo";
			array[5] = "CzIPLmNmZy5WZWN0b3IyaW50EhkKBGRhdGEYAiADKAsyCy5jZmcuQm94Um93";
			array[6] = "EiUKCGxvY2tUeXBlGAMgASgOMhMuY2ZnLkNlbGxVbmxvY2tUeXBlEhcKD1Vu";
			array[7] = "bG9ja0Zvcm11bGFfQRgEIAEoBRIXCg9VbmxvY2tGb3JtdWxhX0IYBSABKAUS";
			array[8] = "FwoPVW5sb2NrRm9ybXVsYV9DGAYgASgFKikKDkNlbGxVbmxvY2tUeXBlEgsK";
			array[9] = "B0Zvcm11bGEQABIKCgZDdXN0b20QAWIGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[1];
			array4[0] = typeof(CellUnlockType);
			GeneratedClrTypeInfo[] array5 = new GeneratedClrTypeInfo[ExprUtility.Add((2018297415), (-2018297411))];
			int num = 0;
			System.Type typeFromHandle = typeof(Vector2int);
			MessageParser<Vector2int> parser = Vector2int.Parser;
			string[] array6 = new string[2];
			array6[0] = "X";
			array6[1] = "Y";
			array5[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array6, null, null, null, null);
			int num2 = 1;
			System.Type typeFromHandle2 = typeof(BoxCell);
			MessageParser<BoxCell> parser2 = BoxCell.Parser;
			string[] array7 = new string[5];
			array7[0] = "Type";
			array7[1] = "Group";
			array7[2] = "BuffState";
			array7[3] = "BHasLock";
			array7[4] = "UnlockCost";
			array5[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array7, null, null, null, null);
			int num3 = 2;
			System.Type typeFromHandle3 = typeof(BoxRow);
			MessageParser<BoxRow> parser3 = BoxRow.Parser;
			string[] array8 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array8[0] = "Elements";
			array5[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array8, null, null, null, null);
			int num4 = 3;
			System.Type typeFromHandle4 = typeof(BoxData);
			MessageParser<BoxData> parser4 = BoxData.Parser;
			string[] array9 = new string[6];
			array9[ExprUtility.Multiply((-1691519837), (0))] = "Size";
			array9[1] = "Data";
			array9[2] = "LockType";
			array9[3] = "UnlockFormulaA";
			array9[ExprUtility.Add((2018297415), (-2018297411))] = "UnlockFormulaB";
			array9[5] = "UnlockFormulaC";
			array5[num4] = new GeneratedClrTypeInfo(typeFromHandle4, parser4, array9, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, array5)));
		}
	}
}
