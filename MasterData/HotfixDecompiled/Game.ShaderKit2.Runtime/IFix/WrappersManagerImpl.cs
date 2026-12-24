namespace IFix
{
	public class WrappersManagerImpl : WrappersManager
	{
		private VirtualMachine virtualMachine;

		public WrappersManagerImpl(VirtualMachine virtualMachine)
		{
			this.virtualMachine = virtualMachine;
		}

		public static ILFixDynamicMethodWrapper GetPatch(int id)
		{
			return ILFixDynamicMethodWrapper.wrapperArray[id];
		}

		public static bool IsPatched(int id)
		{
			return id < ILFixDynamicMethodWrapper.wrapperArray.Length && ILFixDynamicMethodWrapper.wrapperArray[id] != null;
		}

		public Delegate CreateDelegate(Type type, int id, object anon)
		{
			ILFixDynamicMethodWrapper obj = new ILFixDynamicMethodWrapper(virtualMachine, id, anon);
			return IFix.Core.Utils.TryAdapterToDelegate(obj, type, "__Gen_Wrap_");
		}

		public object CreateWrapper(int id)
		{
			return new ILFixDynamicMethodWrapper(virtualMachine, id, null);
		}

		public object InitWrapperArray(int len)
		{
			ILFixDynamicMethodWrapper.wrapperArray = new ILFixDynamicMethodWrapper[len];
			return ILFixDynamicMethodWrapper.wrapperArray;
		}

		public AnonymousStorey CreateBridge(int fieldNum, int[] fieldTypes, int typeIndex, int[] vTable, int[] slots, VirtualMachine virtualMachine)
		{
			return new ILFixInterfaceBridge(fieldNum, fieldTypes, typeIndex, vTable, slots, virtualMachine);
		}
	}
}
