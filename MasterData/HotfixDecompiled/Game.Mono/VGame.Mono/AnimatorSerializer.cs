namespace VGame.Mono
{
	[Il2CppSetOption(Option.NullChecks, false)]
	public class AnimatorSerializer : PrefabSerializerBase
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

				private Animator <>7__wrap1;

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
						ETTask<RuntimeAnimatorController> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								eTTask = (ETTask<RuntimeAnimatorController>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_006f;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<RuntimeAnimatorController>*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								<>7__wrap1 = obj.animator;
								eTTask = ((ETTask<RuntimeAnimatorController>)(((PrefabSerializerBase)(obj.<>4__this)).DeserializeAndLoadAsset<RuntimeAnimatorController>((FastBinaryReader)(obj.reader), (GameObject)(obj.data.RootObject)))).GetAwaiter();
								if (!((ETTask<RuntimeAnimatorController>)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_006f;
							case 1:
								{
									RuntimeAnimatorController runtimeAnimatorController = ((ETTask<RuntimeAnimatorController>)(eTTask)).GetResult();
									((Animator)(<>7__wrap1)).runtimeAnimatorController = (RuntimeAnimatorController)(runtimeAnimatorController);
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

			[StructLayout(LayoutKind.Auto)]
			private struct <<DeSerialize>b__1>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass2_0 <>4__this;

				private Animator <>7__wrap1;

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
						int num2 = ((num == 0) ? 0 : 2);
						ETTask<UnityEngine.Avatar> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								eTTask = (ETTask<UnityEngine.Avatar>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_007b;
							case 1:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Avatar>*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								<>7__wrap1 = obj.animator;
								eTTask = ((ETTask<Avatar>)(((PrefabSerializerBase)(obj.<>4__this)).DeserializeAndLoadAsset<Avatar>((FastBinaryReader)(obj.reader), (GameObject)(obj.data.RootObject)))).GetAwaiter();
								if (!((ETTask<Avatar>)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_007b;
							case 3:
								{
									UnityEngine.Avatar avatar = ((ETTask<Avatar>)(eTTask)).GetResult();
									((Animator)(<>7__wrap1)).avatar = (Avatar)(avatar);
									<>7__wrap1 = null;
									break;
								}
								IL_007b:
								num2 = 3;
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

			public Animator animator;

			public AnimatorSerializer <>4__this;

			public FastBinaryReader reader;

			public DeSerializeData data;

			[AsyncStateMachine(typeof(<<DeSerialize>b__0>d))]
			internal unsafe ETTask <DeSerialize>b__0()
			{
				<<DeSerialize>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(AnimatorSerializer.<>c__DisplayClass2_0.<<DeSerialize>b__0>d*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}

			[AsyncStateMachine(typeof(<<DeSerialize>b__1>d))]
			internal unsafe ETTask <DeSerialize>b__1()
			{
				<<DeSerialize>b__1>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(AnimatorSerializer.<>c__DisplayClass2_0.<<DeSerialize>b__1>d*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		public AnimatorSerializer()
		{
			((PrefabSerializerBase)(this)).SerializerType = (EPrefabSerializerType)(5);
			((PrefabSerializerBase)(this)).ComponentType = (Type)(typeof(Animator));
		}

		protected override void OnSerialize(BinaryWriter writer, GameObject obj, List<GameObject> gameObjects)
		{
			Animator animator = ((GameObject)(obj)).GetComponent<Animator>();
			((PrefabSerializerBase)(this)).SerializeAsset((UnityEngine.Object)(((Animator)(animator)).runtimeAnimatorController), (BinaryWriter)(writer), (((byte)(0))) != 0);
			((PrefabSerializerBase)(this)).SerializeAsset((UnityEngine.Object)(((Animator)(animator)).avatar), (BinaryWriter)(writer), (((byte)(0))) != 0);
			writer.Write(((Animator)(animator)).applyRootMotion);
			writer.Write((byte)((Animator)(animator)).updateMode);
			writer.Write((byte)((Animator)(animator)).cullingMode);
			writer.Write(((Behaviour)(animator)).enabled);
		}

		public unsafe override void DeSerialize(FastBinaryReader reader, GameObject obj, DeSerializeData data)
		{
			<>c__DisplayClass2_0 CS$<>8__locals16 = new <>c__DisplayClass2_0();
			CS$<>8__locals16.<>4__this = this;
			CS$<>8__locals16.reader = reader;
			CS$<>8__locals16.data = data;
			CS$<>8__locals16.animator = ((GameObject)(obj)).GetComponent<Animator>();
			CS$<>8__locals16.data.Tasks.Add(ETTask.Create((Func<ETTask>)((Func<ETTask>)([AsyncStateMachine(typeof(<>c__DisplayClass2_0.<<DeSerialize>b__0>d))] () =>
			{
				<>c__DisplayClass2_0.<<DeSerialize>b__0>d obj2 = default;
				obj2.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj2.<>4__this = CS$<>8__locals16;
				obj2.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj2.<>t__builder)))->Start(ref *(AnimatorSerializer.<>c__DisplayClass2_0.<<DeSerialize>b__0>d*)((UIntPtr)(&obj2)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj2.<>t__builder)))->Task;
			}))));
			CS$<>8__locals16.data.Tasks.Add(ETTask.Create((Func<ETTask>)((Func<ETTask>)([AsyncStateMachine(typeof(<>c__DisplayClass2_0.<<DeSerialize>b__1>d))] () =>
			{
				<>c__DisplayClass2_0.<<DeSerialize>b__1>d obj2 = default;
				obj2.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj2.<>4__this = CS$<>8__locals16;
				obj2.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj2.<>t__builder)))->Start(ref *(AnimatorSerializer.<>c__DisplayClass2_0.<<DeSerialize>b__1>d*)((UIntPtr)(&obj2)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj2.<>t__builder)))->Task;
			}))));
			((Animator)(CS$<>8__locals16.animator)).applyRootMotion = ((((FastBinaryReader)(CS$<>8__locals16.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((Animator)(CS$<>8__locals16.animator)).updateMode = (AnimatorUpdateMode)(((FastBinaryReader)(CS$<>8__locals16.reader)).ReadByte());
			((Animator)(CS$<>8__locals16.animator)).cullingMode = (AnimatorCullingMode)(((FastBinaryReader)(CS$<>8__locals16.reader)).ReadByte());
			((Behaviour)(CS$<>8__locals16.animator)).enabled = ((((FastBinaryReader)(CS$<>8__locals16.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		protected override void OnRelease(UnityEngine.Component component)
		{
			Animator animator = (Animator)component;
			((Animator)(animator)).runtimeAnimatorController = (RuntimeAnimatorController)(null);
			((Animator)(animator)).avatar = (Avatar)(null);
			((Behaviour)(animator)).enabled = (((byte)(0))) != 0;
		}
	}
}
