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
			System.Runtime.CompilerServices.Unsafe.SkipInit(out AsyncTaskMethodBuilder asyncTaskMethodBuilder);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ILFixInterfaceBridge stateMachine);
			asyncTaskMethodBuilder.Start<ILFixInterfaceBridge>(ref stateMachine);
		}
	}
}
