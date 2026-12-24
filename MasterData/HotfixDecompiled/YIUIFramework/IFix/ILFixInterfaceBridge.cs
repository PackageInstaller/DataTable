namespace IFix
{
	public class ILFixInterfaceBridge : AnonymousStorey, IDisposable, IEnumerator, IEnumerator<float>, IEnumerator<object>, IAsyncStateMachine
	{
		private int methodId_0;

		private int methodId_1;

		private int methodId_2;

		private int methodId_3;

		private int methodId_4;

		private int methodId_5;

		private int methodId_6;

		private int methodId_7;

		float IEnumerator<float>.Current
		{
			[IDTag(2)]
			get
			{
				Call call = Call.Begin();
				call.PushObject(this);
				virtualMachine.Execute(methodId_2, ref call, 1);
				return call.GetSingle();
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

		object IEnumerator<object>.Current
		{
			[IDTag(5)]
			get
			{
				Call call = Call.Begin();
				call.PushObject(this);
				virtualMachine.Execute(methodId_5, ref call, 1);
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

		[IDTag(6)]
		private void MoveNext()
		{
			Call call = Call.Begin();
			call.PushObject(this);
			virtualMachine.Execute(methodId_6, ref call, 1);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[IDTag(7)]
		private void SetStateMachine(IAsyncStateMachine P0)
		{
			Call call = Call.Begin();
			call.PushObject(this);
			call.PushObject(P0);
			virtualMachine.Execute(methodId_7, ref call, 2);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine P0)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(P0);
		}

		public ILFixInterfaceBridge(int fieldNum, int[] fieldTypes, int typeIndex, int[] vTable, int[] methodIdArray, VirtualMachine virtualMachine)
			: base(fieldNum, fieldTypes, typeIndex, vTable, virtualMachine)
		{
			if (methodIdArray.Length != 8)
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
			methodId_7 = methodIdArray[7];
		}

		public void RefAwaitUnsafeOnCompleteMethod()
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder eTAsyncTaskMethodBuilder);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask awaiter);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ILFixInterfaceBridge stateMachine);
			eTAsyncTaskMethodBuilder.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<GameObject> eTAsyncTaskMethodBuilder2);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<GameObject> awaiter2);
			eTAsyncTaskMethodBuilder2.AwaitUnsafeOnCompleted(ref awaiter2, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<AsyncLockComponent> eTAsyncTaskMethodBuilder3);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TaskAwaiter<bool> awaiter3);
			eTAsyncTaskMethodBuilder3.AwaitUnsafeOnCompleted(ref awaiter3, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<AsyncLockComponent> eTAsyncTaskMethodBuilder4);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<AsyncLockComponent> awaiter4);
			eTAsyncTaskMethodBuilder4.AwaitUnsafeOnCompleted(ref awaiter4, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<BaseView> eTAsyncTaskMethodBuilder5);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<AsyncLockComponent> awaiter5);
			eTAsyncTaskMethodBuilder5.AwaitUnsafeOnCompleted(ref awaiter5, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<BaseView> eTAsyncTaskMethodBuilder6);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<BaseView> awaiter6);
			eTAsyncTaskMethodBuilder6.AwaitUnsafeOnCompleted(ref awaiter6, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<BaseView> eTAsyncTaskMethodBuilder7);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<BaseView> awaiter7);
			eTAsyncTaskMethodBuilder7.AwaitUnsafeOnCompleted(ref awaiter7, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<bool> eTAsyncTaskMethodBuilder8);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter8);
			eTAsyncTaskMethodBuilder8.AwaitUnsafeOnCompleted(ref awaiter8, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<BaseView> eTAsyncTaskMethodBuilder9);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter9);
			eTAsyncTaskMethodBuilder9.AwaitUnsafeOnCompleted(ref awaiter9, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder eTAsyncTaskMethodBuilder10);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<AsyncLockComponent> awaiter10);
			eTAsyncTaskMethodBuilder10.AwaitUnsafeOnCompleted(ref awaiter10, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder eTAsyncTaskMethodBuilder11);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<AsyncLockComponent> awaiter11);
			eTAsyncTaskMethodBuilder11.AwaitUnsafeOnCompleted(ref awaiter11, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<PanelInfo> eTAsyncTaskMethodBuilder12);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<AsyncLockComponent> awaiter12);
			eTAsyncTaskMethodBuilder12.AwaitUnsafeOnCompleted(ref awaiter12, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<PanelInfo> eTAsyncTaskMethodBuilder13);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<BasePanel> awaiter13);
			eTAsyncTaskMethodBuilder13.AwaitUnsafeOnCompleted(ref awaiter13, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder eTAsyncTaskMethodBuilder14);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<PanelInfo> awaiter14);
			eTAsyncTaskMethodBuilder14.AwaitUnsafeOnCompleted(ref awaiter14, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<bool> eTAsyncTaskMethodBuilder15);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter15);
			eTAsyncTaskMethodBuilder15.AwaitUnsafeOnCompleted(ref awaiter15, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<bool> eTAsyncTaskMethodBuilder16);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter16);
			eTAsyncTaskMethodBuilder16.AwaitUnsafeOnCompleted(ref awaiter16, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<bool> eTAsyncTaskMethodBuilder17);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter17);
			eTAsyncTaskMethodBuilder17.AwaitUnsafeOnCompleted(ref awaiter17, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<bool> eTAsyncTaskMethodBuilder18);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter18);
			eTAsyncTaskMethodBuilder18.AwaitUnsafeOnCompleted(ref awaiter18, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<bool> eTAsyncTaskMethodBuilder19);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter19);
			eTAsyncTaskMethodBuilder19.AwaitUnsafeOnCompleted(ref awaiter19, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<bool> eTAsyncTaskMethodBuilder20);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter20);
			eTAsyncTaskMethodBuilder20.AwaitUnsafeOnCompleted(ref awaiter20, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<bool> eTAsyncTaskMethodBuilder21);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter21);
			eTAsyncTaskMethodBuilder21.AwaitUnsafeOnCompleted(ref awaiter21, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<bool> eTAsyncTaskMethodBuilder22);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter22);
			eTAsyncTaskMethodBuilder22.AwaitUnsafeOnCompleted(ref awaiter22, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<bool> eTAsyncTaskMethodBuilder23);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter23);
			eTAsyncTaskMethodBuilder23.AwaitUnsafeOnCompleted(ref awaiter23, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<bool> eTAsyncTaskMethodBuilder24);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter24);
			eTAsyncTaskMethodBuilder24.AwaitUnsafeOnCompleted(ref awaiter24, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<bool> eTAsyncTaskMethodBuilder25);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter25);
			eTAsyncTaskMethodBuilder25.AwaitUnsafeOnCompleted(ref awaiter25, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<bool> eTAsyncTaskMethodBuilder26);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter26);
			eTAsyncTaskMethodBuilder26.AwaitUnsafeOnCompleted(ref awaiter26, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder eTAsyncTaskMethodBuilder27);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter27);
			eTAsyncTaskMethodBuilder27.AwaitUnsafeOnCompleted(ref awaiter27, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<bool> eTAsyncTaskMethodBuilder28);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter28);
			eTAsyncTaskMethodBuilder28.AwaitUnsafeOnCompleted(ref awaiter28, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<bool> eTAsyncTaskMethodBuilder29);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter29);
			eTAsyncTaskMethodBuilder29.AwaitUnsafeOnCompleted(ref awaiter29, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<BaseView> eTAsyncTaskMethodBuilder30);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<BaseView> awaiter30);
			eTAsyncTaskMethodBuilder30.AwaitUnsafeOnCompleted(ref awaiter30, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<BaseView> eTAsyncTaskMethodBuilder31);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<BaseView> awaiter31);
			eTAsyncTaskMethodBuilder31.AwaitUnsafeOnCompleted(ref awaiter31, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<BaseView> eTAsyncTaskMethodBuilder32);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter32);
			eTAsyncTaskMethodBuilder32.AwaitUnsafeOnCompleted(ref awaiter32, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<bool> eTAsyncTaskMethodBuilder33);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter33);
			eTAsyncTaskMethodBuilder33.AwaitUnsafeOnCompleted(ref awaiter33, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<bool> eTAsyncTaskMethodBuilder34);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter34);
			eTAsyncTaskMethodBuilder34.AwaitUnsafeOnCompleted(ref awaiter34, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<bool> eTAsyncTaskMethodBuilder35);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<GameObject> awaiter35);
			eTAsyncTaskMethodBuilder35.AwaitUnsafeOnCompleted(ref awaiter35, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<bool> eTAsyncTaskMethodBuilder36);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter36);
			eTAsyncTaskMethodBuilder36.AwaitUnsafeOnCompleted(ref awaiter36, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<bool> eTAsyncTaskMethodBuilder37);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter37);
			eTAsyncTaskMethodBuilder37.AwaitUnsafeOnCompleted(ref awaiter37, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder eTAsyncTaskMethodBuilder38);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<AsyncLockComponent> awaiter38);
			eTAsyncTaskMethodBuilder38.AwaitUnsafeOnCompleted(ref awaiter38, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<BasePanel> eTAsyncTaskMethodBuilder39);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<AsyncLockComponent> awaiter39);
			eTAsyncTaskMethodBuilder39.AwaitUnsafeOnCompleted(ref awaiter39, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder eTAsyncTaskMethodBuilder40);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<PanelInfo> awaiter40);
			eTAsyncTaskMethodBuilder40.AwaitUnsafeOnCompleted(ref awaiter40, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder eTAsyncTaskMethodBuilder41);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter41);
			eTAsyncTaskMethodBuilder41.AwaitUnsafeOnCompleted(ref awaiter41, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder eTAsyncTaskMethodBuilder42);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<GameObject> awaiter42);
			eTAsyncTaskMethodBuilder42.AwaitUnsafeOnCompleted(ref awaiter42, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<GameObject> eTAsyncTaskMethodBuilder43);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<GameObject> awaiter43);
			eTAsyncTaskMethodBuilder43.AwaitUnsafeOnCompleted(ref awaiter43, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<GameObject> eTAsyncTaskMethodBuilder44);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<GameObject> awaiter44);
			eTAsyncTaskMethodBuilder44.AwaitUnsafeOnCompleted(ref awaiter44, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<GameObject> eTAsyncTaskMethodBuilder45);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<GameObject> awaiter45);
			eTAsyncTaskMethodBuilder45.AwaitUnsafeOnCompleted(ref awaiter45, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<GameObject> eTAsyncTaskMethodBuilder46);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<GameObject> awaiter46);
			eTAsyncTaskMethodBuilder46.AwaitUnsafeOnCompleted(ref awaiter46, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<GameObject> eTAsyncTaskMethodBuilder47);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<GameObject> awaiter47);
			eTAsyncTaskMethodBuilder47.AwaitUnsafeOnCompleted(ref awaiter47, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<GameObject> eTAsyncTaskMethodBuilder48);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<GameObject> awaiter48);
			eTAsyncTaskMethodBuilder48.AwaitUnsafeOnCompleted(ref awaiter48, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<bool> eTAsyncTaskMethodBuilder49);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter49);
			eTAsyncTaskMethodBuilder49.AwaitUnsafeOnCompleted(ref awaiter49, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<bool> eTAsyncTaskMethodBuilder50);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter50);
			eTAsyncTaskMethodBuilder50.AwaitUnsafeOnCompleted(ref awaiter50, ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<bool> eTAsyncTaskMethodBuilder51);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETTask<bool> awaiter51);
			eTAsyncTaskMethodBuilder51.AwaitUnsafeOnCompleted(ref awaiter51, ref stateMachine);
		}

		public void RefAsyncBuilderStartMethod()
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder eTAsyncTaskMethodBuilder);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ILFixInterfaceBridge stateMachine);
			eTAsyncTaskMethodBuilder.Start(ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<GameObject> eTAsyncTaskMethodBuilder2);
			eTAsyncTaskMethodBuilder2.Start(ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<YIUIAsyncMatchResult> eTAsyncTaskMethodBuilder3);
			eTAsyncTaskMethodBuilder3.Start(ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<bool> eTAsyncTaskMethodBuilder4);
			eTAsyncTaskMethodBuilder4.Start(ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<BaseView> eTAsyncTaskMethodBuilder5);
			eTAsyncTaskMethodBuilder5.Start(ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<BasePanel> eTAsyncTaskMethodBuilder6);
			eTAsyncTaskMethodBuilder6.Start(ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<PanelInfo> eTAsyncTaskMethodBuilder7);
			eTAsyncTaskMethodBuilder7.Start(ref stateMachine);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ETAsyncTaskMethodBuilder<AsyncLockComponent> eTAsyncTaskMethodBuilder8);
			eTAsyncTaskMethodBuilder8.Start(ref stateMachine);
		}
	}
}
