namespace VGame.Mono
{
	[Il2CppSetOption(Option.NullChecks, false)]
	public class AnimationSerializer : PrefabSerializerBase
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

				private UnityEngine.Animation <>7__wrap1;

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
						ETTask<AnimationClip> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								eTTask = (ETTask<AnimationClip>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_006f;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<AnimationClip>*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								<>7__wrap1 = obj.script;
								eTTask = ((ETTask<AnimationClip>)(((PrefabSerializerBase)(obj.<>4__this)).DeserializeAndLoadAsset<AnimationClip>((FastBinaryReader)(obj.reader), (GameObject)(obj.data.RootObject)))).GetAwaiter();
								if (!((ETTask<AnimationClip>)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_006f;
							case 1:
								{
									AnimationClip animationClip = ((ETTask<AnimationClip>)(eTTask)).GetResult();
									((Animation)(<>7__wrap1)).clip = (AnimationClip)(animationClip);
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

			public UnityEngine.Animation script;

			public AnimationSerializer <>4__this;

			public FastBinaryReader reader;

			public DeSerializeData data;

			[AsyncStateMachine(typeof(<<DeSerialize>b__0>d))]
			internal unsafe ETTask <DeSerialize>b__0()
			{
				<<DeSerialize>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(AnimationSerializer.<>c__DisplayClass2_0.<<DeSerialize>b__0>d*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		public AnimationSerializer()
		{
			((PrefabSerializerBase)(this)).SerializerType = (EPrefabSerializerType)(6);
			((PrefabSerializerBase)(this)).ComponentType = (Type)(typeof(UnityEngine.Animation));
		}

		protected override void OnSerialize(BinaryWriter writer, GameObject obj, List<GameObject> gameObjects)
		{
			UnityEngine.Animation animation = ((GameObject)(obj)).GetComponent<Animation>();
			((PrefabSerializerBase)(this)).SerializeAsset((UnityEngine.Object)(((Animation)(animation)).clip), (BinaryWriter)(writer), (((byte)(0))) != 0);
			writer.Write(((Animation)(animation)).playAutomatically);
			writer.Write(((Animation)(animation)).animatePhysics);
			writer.Write((byte)((Animation)(animation)).cullingType);
			writer.Write(((Behaviour)(animation)).enabled);
		}

		public unsafe override void DeSerialize(FastBinaryReader reader, GameObject obj, DeSerializeData data)
		{
			<>c__DisplayClass2_0 CS$<>8__locals14 = new <>c__DisplayClass2_0();
			CS$<>8__locals14.<>4__this = this;
			CS$<>8__locals14.reader = reader;
			CS$<>8__locals14.data = data;
			CS$<>8__locals14.script = ((GameObject)(obj)).GetComponent<Animation>();
			CS$<>8__locals14.data.Tasks.Add(ETTask.Create((Func<ETTask>)((Func<ETTask>)([AsyncStateMachine(typeof(<>c__DisplayClass2_0.<<DeSerialize>b__0>d))] () =>
			{
				<>c__DisplayClass2_0.<<DeSerialize>b__0>d obj2 = default;
				obj2.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj2.<>4__this = CS$<>8__locals14;
				obj2.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj2.<>t__builder)))->Start(ref *(AnimationSerializer.<>c__DisplayClass2_0.<<DeSerialize>b__0>d*)((UIntPtr)(&obj2)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj2.<>t__builder)))->Task;
			}))));
			((Animation)(CS$<>8__locals14.script)).playAutomatically = ((((FastBinaryReader)(CS$<>8__locals14.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((Animation)(CS$<>8__locals14.script)).animatePhysics = ((((FastBinaryReader)(CS$<>8__locals14.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((Animation)(CS$<>8__locals14.script)).cullingType = (AnimationCullingType)(((FastBinaryReader)(CS$<>8__locals14.reader)).ReadByte());
			((Behaviour)(CS$<>8__locals14.script)).enabled = ((((FastBinaryReader)(CS$<>8__locals14.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}
	}
}
