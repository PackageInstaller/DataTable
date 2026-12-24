namespace IFix
{
	public class ILFixInterfaceBridge : AnonymousStorey, IAsyncStateMachine
	{
		private int methodId_0;

		private int methodId_1;

		[IDTag(0)]
		private void MoveNext()
		{
			Call call = Call.Begin();
			call.PushObject(this);
			virtualMachine.Execute(methodId_0, ref call, 1);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[IDTag(1)]
		private void SetStateMachine(IAsyncStateMachine P0)
		{
			Call call = Call.Begin();
			call.PushObject(this);
			call.PushObject(P0);
			virtualMachine.Execute(methodId_1, ref call, 2);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine P0)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(P0);
		}

		public ILFixInterfaceBridge(int fieldNum, int[] fieldTypes, int typeIndex, int[] vTable, int[] methodIdArray, VirtualMachine virtualMachine)
			: base(fieldNum, fieldTypes, typeIndex, vTable, virtualMachine)
		{
			if (methodIdArray.Length != 2)
			{
				throw new Exception("invalid length of methodId array");
			}
			methodId_0 = methodIdArray[0];
			methodId_1 = methodIdArray[1];
		}

		public void RefAwaitUnsafeOnCompleteMethod()
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<CoroutineLock> eTAsyncTaskMethodBuilder);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<CoroutineLock> awaiter);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ILFixInterfaceBridge stateMachine);
			eTAsyncTaskMethodBuilder.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<CoroutineLock> eTAsyncTaskMethodBuilder2);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<CoroutineLock> awaiter2);
			eTAsyncTaskMethodBuilder2.AwaitUnsafeOnCompleted(ref awaiter2, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<CoroutineLock> eTAsyncTaskMethodBuilder3);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<CoroutineLock> awaiter3);
			eTAsyncTaskMethodBuilder3.AwaitUnsafeOnCompleted(ref awaiter3, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<CoroutineLock> eTAsyncTaskMethodBuilder4);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<CoroutineLock> awaiter4);
			eTAsyncTaskMethodBuilder4.AwaitUnsafeOnCompleted(ref awaiter4, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder eTAsyncTaskMethodBuilder5);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask awaiter5);
			eTAsyncTaskMethodBuilder5.AwaitUnsafeOnCompleted(ref awaiter5, ref stateMachine);
		}

		public void RefAsyncBuilderStartMethod()
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder eTAsyncTaskMethodBuilder);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ILFixInterfaceBridge stateMachine);
			eTAsyncTaskMethodBuilder.Start(ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out AsyncETVoidMethodBuilder asyncETVoidMethodBuilder);
			asyncETVoidMethodBuilder.Start(ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<CoroutineLock> eTAsyncTaskMethodBuilder2);
			eTAsyncTaskMethodBuilder2.Start(ref stateMachine);
		}
	}
}
