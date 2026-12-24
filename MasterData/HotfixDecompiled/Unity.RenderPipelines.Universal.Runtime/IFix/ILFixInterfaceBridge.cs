namespace IFix
{
	public class ILFixInterfaceBridge : AnonymousStorey
	{
		public ILFixInterfaceBridge(int fieldNum, int[] fieldTypes, int typeIndex, int[] vTable, int[] methodIdArray, VirtualMachine virtualMachine)
			: base(fieldNum, fieldTypes, typeIndex, vTable, virtualMachine)
		{
			if (methodIdArray.Length != 0)
			{
				throw new Exception("invalid length of methodId array");
			}
		}

		public void RefAsyncBuilderStartMethod()
		{
		}
	}
}
