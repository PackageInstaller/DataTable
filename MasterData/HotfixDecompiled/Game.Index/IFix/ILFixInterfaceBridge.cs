namespace IFix
{
	public class ILFixInterfaceBridge : AnonymousStorey, IAsyncStateMachine, IDisposable, IEnumerator, IEnumerator<object>
	{
		private int methodId_0;

		private int methodId_1;

		private int methodId_2;

		private int methodId_3;

		private int methodId_4;

		private int methodId_5;

		private int methodId_6;

		object IEnumerator<object>.Current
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

		object IEnumerator.Current
		{
			[IDTag(6)]
			get
			{
				Call call = Call.Begin();
				call.PushObject(this);
				virtualMachine.Execute(methodId_6, ref call, 1);
				return call.GetAsType<object>();
			}
		}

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

		[IDTag(2)]
		void IDisposable.Dispose()
		{
			Call call = Call.Begin();
			call.PushObject(this);
			virtualMachine.Execute(methodId_2, ref call, 1);
		}

		[IDTag(3)]
		private bool MoveNext()
		{
			Call call = Call.Begin();
			call.PushObject(this);
			virtualMachine.Execute(methodId_3, ref call, 1);
			return call.GetBoolean();
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[IDTag(5)]
		void IEnumerator.Reset()
		{
			Call call = Call.Begin();
			call.PushObject(this);
			virtualMachine.Execute(methodId_5, ref call, 1);
		}

		public ILFixInterfaceBridge(int fieldNum, int[] fieldTypes, int typeIndex, int[] vTable, int[] methodIdArray, VirtualMachine virtualMachine)
			: base(fieldNum, fieldTypes, typeIndex, vTable, virtualMachine)
		{
			if (methodIdArray.Length != 7)
			{
				throw new Exception("invalid length of methodId array");
			}
			methodId_0 = methodIdArray[0];
			methodId_1 = methodIdArray[1];
			methodId_2 = methodIdArray[2];
			methodId_3 = methodIdArray[3];
			methodId_4 = methodIdArray[4];
			methodId_5 = methodIdArray[5];
			methodId_6 = methodIdArray[6];
		}

		public void RefAwaitUnsafeOnCompleteMethod()
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder eTAsyncTaskMethodBuilder);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TaskAwaiter awaiter);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ILFixInterfaceBridge stateMachine);
			eTAsyncTaskMethodBuilder.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<bool> eTAsyncTaskMethodBuilder2);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask awaiter2);
			eTAsyncTaskMethodBuilder2.AwaitUnsafeOnCompleted(ref awaiter2, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder eTAsyncTaskMethodBuilder3);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter3);
			eTAsyncTaskMethodBuilder3.AwaitUnsafeOnCompleted(ref awaiter3, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<string> eTAsyncTaskMethodBuilder4);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter4);
			eTAsyncTaskMethodBuilder4.AwaitUnsafeOnCompleted(ref awaiter4, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<ResDownloadWsClient.WsMessage> eTAsyncTaskMethodBuilder5);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TaskAwaiter<WebSocketReceiveResult> awaiter5);
			eTAsyncTaskMethodBuilder5.AwaitUnsafeOnCompleted(ref awaiter5, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<string> eTAsyncTaskMethodBuilder6);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<ResDownloadWsClient.WsMessage> awaiter6);
			eTAsyncTaskMethodBuilder6.AwaitUnsafeOnCompleted(ref awaiter6, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder eTAsyncTaskMethodBuilder7);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<string> awaiter7);
			eTAsyncTaskMethodBuilder7.AwaitUnsafeOnCompleted(ref awaiter7, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder eTAsyncTaskMethodBuilder8);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<string> awaiter8);
			eTAsyncTaskMethodBuilder8.AwaitUnsafeOnCompleted(ref awaiter8, ref stateMachine);
		}

		public void RefAsyncBuilderStartMethod()
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder eTAsyncTaskMethodBuilder);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ILFixInterfaceBridge stateMachine);
			eTAsyncTaskMethodBuilder.Start(ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<bool> eTAsyncTaskMethodBuilder2);
			eTAsyncTaskMethodBuilder2.Start(ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<string> eTAsyncTaskMethodBuilder3);
			eTAsyncTaskMethodBuilder3.Start(ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<ResDownloadWsClient.WsMessage> eTAsyncTaskMethodBuilder4);
			eTAsyncTaskMethodBuilder4.Start(ref stateMachine);
		}
	}
}
