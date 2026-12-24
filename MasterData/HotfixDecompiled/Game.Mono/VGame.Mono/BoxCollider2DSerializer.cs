namespace VGame.Mono
{
	[Il2CppSetOption(Option.NullChecks, false)]
	public class BoxCollider2DSerializer : PrefabSerializerBase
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

				private BoxCollider2D <>7__wrap1;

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
						ETTask<PhysicsMaterial2D> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								eTTask = (ETTask<PhysicsMaterial2D>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_006f;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<PhysicsMaterial2D>*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								<>7__wrap1 = obj.script;
								eTTask = ((ETTask<PhysicsMaterial2D>)(((PrefabSerializerBase)(obj.<>4__this)).DeserializeAndLoadAsset<PhysicsMaterial2D>((FastBinaryReader)(obj.reader), (GameObject)(obj.data.RootObject)))).GetAwaiter();
								if (!((ETTask<PhysicsMaterial2D>)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_006f;
							case 1:
								{
									PhysicsMaterial2D physicsMaterial2D = ((ETTask<PhysicsMaterial2D>)(eTTask)).GetResult();
									((Collider2D)(<>7__wrap1)).sharedMaterial = (PhysicsMaterial2D)(physicsMaterial2D);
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

			public BoxCollider2D script;

			public BoxCollider2DSerializer <>4__this;

			public FastBinaryReader reader;

			public DeSerializeData data;

			[AsyncStateMachine(typeof(<<DeSerialize>b__0>d))]
			internal unsafe ETTask <DeSerialize>b__0()
			{
				<<DeSerialize>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BoxCollider2DSerializer.<>c__DisplayClass2_0.<<DeSerialize>b__0>d*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		public BoxCollider2DSerializer()
		{
			((PrefabSerializerBase)(this)).SerializerType = (EPrefabSerializerType)(9);
			((PrefabSerializerBase)(this)).ComponentType = (Type)(typeof(BoxCollider2D));
		}

		protected override void OnSerialize(BinaryWriter writer, GameObject obj, List<GameObject> gameObjects)
		{
			BoxCollider2D boxCollider2D = ((GameObject)(obj)).GetComponent<BoxCollider2D>();
			((PrefabSerializerBase)(this)).SerializeAsset((UnityEngine.Object)(((Collider2D)(boxCollider2D)).sharedMaterial), (BinaryWriter)(writer), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			writer.Write(((Collider2D)(boxCollider2D)).isTrigger);
			writer.Write(((Collider2D)(boxCollider2D)).usedByEffector);
			writer.Write(((Collider2D)(boxCollider2D)).usedByComposite);
			writer.Write(((BoxCollider2D)(boxCollider2D)).autoTiling);
			((BinaryWriter)(writer)).Write((((Collider2D)(boxCollider2D)).offset));
			((BinaryWriter)(writer)).Write((((BoxCollider2D)(boxCollider2D)).size));
			writer.Write(((BoxCollider2D)(boxCollider2D)).edgeRadius);
			writer.Write(((Behaviour)(boxCollider2D)).enabled);
		}

		public unsafe override void DeSerialize(FastBinaryReader reader, GameObject obj, DeSerializeData data)
		{
			<>c__DisplayClass2_0 CS$<>8__locals22 = new <>c__DisplayClass2_0();
			CS$<>8__locals22.<>4__this = this;
			CS$<>8__locals22.reader = reader;
			CS$<>8__locals22.data = data;
			CS$<>8__locals22.script = ((GameObject)(obj)).GetComponent<BoxCollider2D>();
			CS$<>8__locals22.data.Tasks.Add(ETTask.Create((Func<ETTask>)((Func<ETTask>)([AsyncStateMachine(typeof(<>c__DisplayClass2_0.<<DeSerialize>b__0>d))] () =>
			{
				<>c__DisplayClass2_0.<<DeSerialize>b__0>d obj2 = default;
				obj2.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj2.<>4__this = CS$<>8__locals22;
				obj2.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj2.<>t__builder)))->Start(ref *(BoxCollider2DSerializer.<>c__DisplayClass2_0.<<DeSerialize>b__0>d*)((UIntPtr)(&obj2)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj2.<>t__builder)))->Task;
			}))));
			((Collider2D)(CS$<>8__locals22.script)).isTrigger = ((((FastBinaryReader)(CS$<>8__locals22.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((Collider2D)(CS$<>8__locals22.script)).usedByEffector = ((((FastBinaryReader)(CS$<>8__locals22.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((Collider2D)(CS$<>8__locals22.script)).usedByComposite = ((((FastBinaryReader)(CS$<>8__locals22.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((BoxCollider2D)(CS$<>8__locals22.script)).autoTiling = ((((FastBinaryReader)(CS$<>8__locals22.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((Collider2D)(CS$<>8__locals22.script)).offset = (((FastBinaryReader)(CS$<>8__locals22.reader)).ReadVector2());
			((BoxCollider2D)(CS$<>8__locals22.script)).size = (((FastBinaryReader)(CS$<>8__locals22.reader)).ReadVector2());
			((BoxCollider2D)(CS$<>8__locals22.script)).edgeRadius = (((FastBinaryReader)(CS$<>8__locals22.reader)).ReadSingle());
			((Behaviour)(CS$<>8__locals22.script)).enabled = ((((FastBinaryReader)(CS$<>8__locals22.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}
	}
}
