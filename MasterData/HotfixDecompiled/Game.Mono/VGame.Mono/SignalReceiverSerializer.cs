namespace VGame.Mono
{
	[Il2CppSetOption(Option.NullChecks, false)]
	public class SignalReceiverSerializer : PrefabSerializerBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<DeSerialize>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass2_0 <>4__this;

				private SignalReceiver <>7__wrap1;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass2_0 obj = <>4__this;
					try
					{
						int num2 = ((num == 0) ? 0 : 3);
						ETTask<SignalAsset> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								eTTask = (ETTask<SignalAsset>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_006f;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<SignalAsset>*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								<>7__wrap1 = obj.script;
								eTTask = ((ETTask<SignalAsset>)(((PrefabSerializerBase)(obj.<>4__this)).DeserializeAndLoadAsset<SignalAsset>((FastBinaryReader)(obj.reader), (GameObject)(obj.obj)))).GetAwaiter();
								if (!((ETTask<SignalAsset>)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_006f;
							case 1:
								{
									SignalAsset signalAsset = ((ETTask<SignalAsset>)(eTTask)).GetResult();
									((SignalReceiver)(<>7__wrap1)).AddReaction((SignalAsset)(signalAsset), (UnityEngine.Events.UnityEvent)(null));
									<>7__wrap1 = null;
									break;
								}
								IL_006f:
								num2 = 1;
								continue;
							}
							break;
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						}
						Exception ex2 = ex;
						<>1__state = -2;
						((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
						return;
					}
					switch (0)
					{
					}
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				[DebuggerHidden]
				private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			public SignalReceiver script;

			public SignalReceiverSerializer <>4__this;

			public FastBinaryReader reader;

			public GameObject obj;

			public Func<ETTask> <>9__0;

			[AsyncStateMachine(typeof(<<DeSerialize>b__0>d))]
			internal unsafe ETTask <DeSerialize>b__0()
			{
				<<DeSerialize>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SignalReceiverSerializer.<>c__DisplayClass2_0.<<DeSerialize>b__0>d*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		public SignalReceiverSerializer()
		{
			((PrefabSerializerBase)(this)).SerializerType = (EPrefabSerializerType)(13);
			((PrefabSerializerBase)(this)).ComponentType = (Type)(typeof(SignalReceiver));
		}

		protected override void OnSerialize(BinaryWriter writer, GameObject obj, List<GameObject> gameObjects)
		{
			int num = 1;
			SignalReceiver signalReceiver = default;
			List<SignalAsset> list = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					signalReceiver = ((GameObject)(obj)).GetComponent<SignalReceiver>();
					list = (List<SignalAsset>)((SignalReceiver)(signalReceiver)).GetRegisteredSignals();
					num3 = ((SignalReceiver)(signalReceiver)).Count();
					writer.Write(num3);
					num2 = 0;
					goto IL_0020;
				case 0:
					num = ((num2 >= num3) ? 2 : 3);
					break;
				case 3:
					((PrefabSerializerBase)(this)).SerializeAsset((UnityEngine.Object)(list[num2]), (BinaryWriter)(writer), (((byte)(0))) != 0);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0020;
				case 2:
					{
						writer.Write(((Behaviour)(signalReceiver)).enabled);
						return;
					}
					IL_0020:
					num = 0;
					break;
				}
			}
		}

		public override void DeSerialize(FastBinaryReader reader, GameObject obj, DeSerializeData data)
		{
			int num = 3;
			List<ETTask> list2 = default;
			Func<ETTask> func2 = default;
			int num3 = default;
			<>c__DisplayClass2_0 obj2 = default;
			int num2 = default;
			while (true)
			{
				List<ETTask> list;
				Func<ETTask> func;
				switch (num)
				{
				case 5:
					list2.Add(ETTask.Create((Func<ETTask>)(func2)));
					num3 += 1;
					goto IL_00f2;
				default:
					obj2 = new <>c__DisplayClass2_0();
					obj2.<>4__this = this;
					obj2.reader = reader;
					obj2.obj = obj;
					obj2.script = ((GameObject)(obj2.obj)).GetComponent<SignalReceiver>();
					num2 = ((FastBinaryReader)(obj2.reader)).ReadInt();
					num3 = 0;
					goto IL_00f2;
				case 0:
					list = list2;
					func = (obj2.<>9__0 = obj2.<DeSerialize>b__0);
					goto IL_010e;
				case 4:
					num = ((num3 >= num2) ? 1 : 2);
					break;
				case 2:
					list = data.Tasks;
					func = obj2.<>9__0;
					if (func == null)
					{
						func2 = func;
						list2 = list;
						num = 0;
						break;
					}
					goto IL_010e;
				case 1:
					{
						((Behaviour)(obj2.script)).enabled = ((((FastBinaryReader)(obj2.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						return;
					}
					IL_00f2:
					num = 4;
					break;
					IL_010e:
					func2 = func;
					list2 = list;
					num = 5;
					break;
				}
			}
		}
	}
}
