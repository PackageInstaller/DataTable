namespace IFix
{
	public class ILFixInterfaceBridge : AnonymousStorey, IDisposable, IEnumerator, IEnumerator<object>
	{
		private int methodId_0;

		private int methodId_1;

		private int methodId_2;

		private int methodId_3;

		private int methodId_4;

		object IEnumerator<object>.Current
		{
			[IDTag(2)]
			get
			{
				Call call = Call.Begin();
				call.PushObject(this);
				virtualMachine.Execute(methodId_2, ref call, 1);
				return call.GetAsType<object>();
			}
		}

		object IEnumerator.Current
		{
			[IDTag(4)]
			get
			{
				Call call = Call.Begin();
				call.PushObject(this);
				virtualMachine.Execute(methodId_4, ref call, 1);
				return call.GetAsType<object>();
			}
		}

		[IDTag(0)]
		void IDisposable.Dispose()
		{
			Call call = Call.Begin();
			call.PushObject(this);
			virtualMachine.Execute(methodId_0, ref call, 1);
		}

		[IDTag(1)]
		private bool MoveNext()
		{
			Call call = Call.Begin();
			call.PushObject(this);
			virtualMachine.Execute(methodId_1, ref call, 1);
			return call.GetBoolean();
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[IDTag(3)]
		void IEnumerator.Reset()
		{
			Call call = Call.Begin();
			call.PushObject(this);
			virtualMachine.Execute(methodId_3, ref call, 1);
		}

		public ILFixInterfaceBridge(int fieldNum, int[] fieldTypes, int typeIndex, int[] vTable, int[] methodIdArray, VirtualMachine virtualMachine)
			: base(fieldNum, fieldTypes, typeIndex, vTable, virtualMachine)
		{
			if (methodIdArray.Length != 5)
			{
				throw new Exception("invalid length of methodId array");
			}
			methodId_0 = methodIdArray[0];
			methodId_1 = methodIdArray[1];
			methodId_2 = methodIdArray[2];
			methodId_3 = methodIdArray[3];
			methodId_4 = methodIdArray[4];
		}

		public void RefAsyncBuilderStartMethod()
		{
		}
	}
}
