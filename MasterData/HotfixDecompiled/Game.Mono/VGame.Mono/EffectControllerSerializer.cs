namespace VGame.Mono
{
	[Il2CppSetOption(Option.NullChecks, false)]
	public class EffectControllerSerializer : PrefabSerializerDelayBindReference<EffectController>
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

				private EffectController <>7__wrap1;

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
									<>7__wrap1.animationClip = animationClip;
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

			public EffectController script;

			public EffectControllerSerializer <>4__this;

			public FastBinaryReader reader;

			public DeSerializeData data;

			[AsyncStateMachine(typeof(<<DeSerialize>b__0>d))]
			internal unsafe ETTask <DeSerialize>b__0()
			{
				<<DeSerialize>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(EffectControllerSerializer.<>c__DisplayClass2_0.<<DeSerialize>b__0>d*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		public EffectControllerSerializer()
		{
			((PrefabSerializerBase)(this)).SerializerType = (EPrefabSerializerType)(ExprUtility.Add((1343776737), (-1343776723)));
		}

		protected override void OnSerialize(BinaryWriter writer, GameObject obj, List<GameObject> gameObjects)
		{
			EffectController effectController = ((GameObject)(obj)).GetComponent<EffectController>();
			((PrefabSerializerBase)(this)).SerializeAsset((UnityEngine.Object)(effectController.animationClip), (BinaryWriter)(writer), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			UnityEngine.Object[] array = new UnityEngine.Object[2];
			array[0] = effectController.timeline;
			array[1] = effectController.animator;
			((PrefabSerializerDelayBindReference<EffectController>)(this)).SerializeReference((BinaryWriter)(writer), (List<GameObject>)(gameObjects), (array));
			writer.Write(effectController.id);
			writer.Write(effectController.initTime);
			writer.Write(effectController.timelineTime);
			writer.Write(effectController.isCustomEffectTime);
			writer.Write(effectController.customEffectTime);
			writer.Write(effectController.isAutoDestroy);
			writer.Write(effectController.alwayLookAtCamera);
			writer.Write(effectController.isAllowInterrupt);
			writer.Write(effectController.isLightEffect);
			writer.Write(effectController.isRandomRotateRangeOnZ);
			writer.Write(effectController.isFollow);
			writer.Write(effectController.lockYPos);
			writer.Write(effectController.lockRot);
			writer.Write(effectController.isDynamicAngleCorrection);
			writer.Write(effectController.isSyncUnitLayer);
			writer.Write(effectController.expectLayer);
			writer.Write((byte)((EffectController)(effectController)).updateMode);
			writer.Write(((Behaviour)(effectController)).enabled);
		}

		public unsafe override void DeSerialize(FastBinaryReader reader, GameObject obj, DeSerializeData data)
		{
			<>c__DisplayClass2_0 CS$<>8__locals45 = new <>c__DisplayClass2_0();
			CS$<>8__locals45.<>4__this = this;
			CS$<>8__locals45.reader = reader;
			CS$<>8__locals45.data = data;
			CS$<>8__locals45.script = ((GameObject)(obj)).GetComponent<EffectController>();
			CS$<>8__locals45.data.Tasks.Add(ETTask.Create((Func<ETTask>)((Func<ETTask>)([AsyncStateMachine(typeof(<>c__DisplayClass2_0.<<DeSerialize>b__0>d))] () =>
			{
				<>c__DisplayClass2_0.<<DeSerialize>b__0>d obj2 = default;
				obj2.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj2.<>4__this = CS$<>8__locals45;
				obj2.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj2.<>t__builder)))->Start(ref *(EffectControllerSerializer.<>c__DisplayClass2_0.<<DeSerialize>b__0>d*)((UIntPtr)(&obj2)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj2.<>t__builder)))->Task;
			}))));
			((PrefabSerializerDelayBindReference<EffectController>)(this)).ReadReferences((EffectController)(CS$<>8__locals45.script), (FastBinaryReader)(CS$<>8__locals45.reader), (DeSerializeData)(CS$<>8__locals45.data));
			CS$<>8__locals45.script.id = ((FastBinaryReader)(CS$<>8__locals45.reader)).ReadInt();
			CS$<>8__locals45.script.initTime = ((FastBinaryReader)(CS$<>8__locals45.reader)).ReadSingle();
			CS$<>8__locals45.script.timelineTime = ((FastBinaryReader)(CS$<>8__locals45.reader)).ReadSingle();
			CS$<>8__locals45.script.isCustomEffectTime = ((FastBinaryReader)(CS$<>8__locals45.reader)).ReadBool();
			CS$<>8__locals45.script.customEffectTime = ((FastBinaryReader)(CS$<>8__locals45.reader)).ReadSingle();
			CS$<>8__locals45.script.isAutoDestroy = ((FastBinaryReader)(CS$<>8__locals45.reader)).ReadBool();
			CS$<>8__locals45.script.alwayLookAtCamera = ((FastBinaryReader)(CS$<>8__locals45.reader)).ReadBool();
			CS$<>8__locals45.script.isAllowInterrupt = ((FastBinaryReader)(CS$<>8__locals45.reader)).ReadBool();
			CS$<>8__locals45.script.isLightEffect = ((FastBinaryReader)(CS$<>8__locals45.reader)).ReadBool();
			CS$<>8__locals45.script.isRandomRotateRangeOnZ = ((FastBinaryReader)(CS$<>8__locals45.reader)).ReadSingle();
			CS$<>8__locals45.script.isFollow = ((FastBinaryReader)(CS$<>8__locals45.reader)).ReadBool();
			CS$<>8__locals45.script.lockYPos = ((FastBinaryReader)(CS$<>8__locals45.reader)).ReadBool();
			CS$<>8__locals45.script.lockRot = ((FastBinaryReader)(CS$<>8__locals45.reader)).ReadBool();
			CS$<>8__locals45.script.isDynamicAngleCorrection = ((FastBinaryReader)(CS$<>8__locals45.reader)).ReadBool();
			CS$<>8__locals45.script.isSyncUnitLayer = ((FastBinaryReader)(CS$<>8__locals45.reader)).ReadBool();
			CS$<>8__locals45.script.expectLayer = ((FastBinaryReader)(CS$<>8__locals45.reader)).ReadInt();
			((EffectController)(CS$<>8__locals45.script)).updateMode = (EffectUpdateMode)(((FastBinaryReader)(CS$<>8__locals45.reader)).ReadByte());
			((Behaviour)(CS$<>8__locals45.script)).enabled = ((((FastBinaryReader)(CS$<>8__locals45.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		protected override void OnRelease(UnityEngine.Component component)
		{
			EffectController effectController = (EffectController)component;
			effectController.animationClip = null;
			effectController.timeline = null;
			effectController._particleSystems.Clear();
			((EffectController)(effectController)).OnCreate = (Action<GameObject, GameObject>)(null);
			((Behaviour)(effectController)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
		}

		protected override void DelayBindReference(EffectController obj, DelayBindReferenceDatas referenceDatas, DeSerializeData data)
		{
			((PrefabSerializerDelayBindReference<EffectController>)(this)).DelayBindReference((EffectController)(obj), (PrefabSerializerDelayBindReference<EffectController>.DelayBindReferenceDatas)(referenceDatas), (DeSerializeData)(data));
			obj.timeline = ((PrefabSerializerDelayBindReference<EffectController>)(this)).DeSerializeNextComponent<PlayableDirector>((PrefabSerializerDelayBindReference<EffectController>.DelayBindReferenceDatas)(referenceDatas), (DeSerializeData)(data));
			obj.animator = ((PrefabSerializerDelayBindReference<EffectController>)(this)).DeSerializeNextComponent<Animator>((PrefabSerializerDelayBindReference<EffectController>.DelayBindReferenceDatas)(referenceDatas), (DeSerializeData)(data));
		}
	}
}
