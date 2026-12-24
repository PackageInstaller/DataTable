namespace VGame.Mono
{
	[Il2CppSetOption(Option.NullChecks, false)]
	public class SpriteRendererSerializer : PrefabSerializerDelayBindReference<SpriteRenderer>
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

				private SpriteRenderer <>7__wrap1;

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
						ETTask<Material> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								eTTask = (ETTask<Material>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_006f;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Material>*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								<>7__wrap1 = obj.script;
								eTTask = ((ETTask<Material>)(((PrefabSerializerBase)(obj.<>4__this)).DeserializeAndLoadAsset<Material>((FastBinaryReader)(obj.reader), (GameObject)(obj.data.RootObject)))).GetAwaiter();
								if (!((ETTask<Material>)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_006f;
							case 1:
								{
									Material material = ((ETTask<Material>)(eTTask)).GetResult();
									((Renderer)(<>7__wrap1)).sharedMaterial = (Material)(material);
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

				private SpriteRenderer <>7__wrap1;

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
						ETTask<Sprite> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								eTTask = (ETTask<Sprite>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_007b;
							case 1:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Sprite>*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								<>7__wrap1 = obj.script;
								eTTask = ((ETTask<Sprite>)(((PrefabSerializerBase)(obj.<>4__this)).DeserializeAndLoadSprite((FastBinaryReader)(obj.reader), (GameObject)(obj.data.RootObject)))).GetAwaiter();
								if (!((ETTask<Sprite>)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_007b;
							case 3:
								{
									Sprite sprite = ((ETTask<Sprite>)(eTTask)).GetResult();
									((SpriteRenderer)(<>7__wrap1)).sprite = (Sprite)(sprite);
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

			public SpriteRenderer script;

			public SpriteRendererSerializer <>4__this;

			public FastBinaryReader reader;

			public DeSerializeData data;

			[AsyncStateMachine(typeof(<<DeSerialize>b__0>d))]
			internal unsafe ETTask <DeSerialize>b__0()
			{
				<<DeSerialize>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SpriteRendererSerializer.<>c__DisplayClass2_0.<<DeSerialize>b__0>d*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}

			[AsyncStateMachine(typeof(<<DeSerialize>b__1>d))]
			internal unsafe ETTask <DeSerialize>b__1()
			{
				<<DeSerialize>b__1>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SpriteRendererSerializer.<>c__DisplayClass2_0.<<DeSerialize>b__1>d*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		public SpriteRendererSerializer()
		{
			((PrefabSerializerBase)(this)).SerializerType = (EPrefabSerializerType)(8);
		}

		protected override void OnSerialize(BinaryWriter writer, GameObject obj, List<GameObject> gameObjects)
		{
			SpriteRenderer spriteRenderer = ((GameObject)(obj)).GetComponent<SpriteRenderer>();
			((PrefabSerializerBase)(this)).SerializeAsset((UnityEngine.Object)(((Renderer)(spriteRenderer)).sharedMaterial), (BinaryWriter)(writer), (((byte)(0))) != 0);
			((PrefabSerializerBase)(this)).SerializeSpriteAsset((Sprite)(((SpriteRenderer)(spriteRenderer)).sprite), (BinaryWriter)(writer));
			UnityEngine.Object[] array = new UnityEngine.Object[2];
			array[ExprUtility.Multiply((-1691519837), (0))] = ((Renderer)(spriteRenderer)).probeAnchor;
			array[1] = ((Renderer)(spriteRenderer)).lightProbeProxyVolumeOverride;
			((PrefabSerializerDelayBindReference<SpriteRenderer>)(this)).SerializeReference((BinaryWriter)(writer), (List<GameObject>)(gameObjects), (array));
			writer.Write((byte)((Renderer)(spriteRenderer)).shadowCastingMode);
			writer.Write(((Renderer)(spriteRenderer)).receiveShadows);
			writer.Write(((Renderer)(spriteRenderer)).allowOcclusionWhenDynamic);
			writer.Write((byte)((Renderer)(spriteRenderer)).motionVectorGenerationMode);
			writer.Write((byte)((Renderer)(spriteRenderer)).lightProbeUsage);
			writer.Write((byte)((Renderer)(spriteRenderer)).reflectionProbeUsage);
			writer.Write((byte)((Renderer)(spriteRenderer)).rayTracingMode);
			writer.Write(((Renderer)(spriteRenderer)).renderingLayerMask);
			writer.Write(((Renderer)(spriteRenderer)).rendererPriority);
			writer.Write(((Renderer)(spriteRenderer)).lightmapIndex);
			writer.Write(((Renderer)(spriteRenderer)).realtimeLightmapIndex);
			((BinaryWriter)(writer)).Write((((Renderer)(spriteRenderer)).lightmapScaleOffset));
			((BinaryWriter)(writer)).Write((((Renderer)(spriteRenderer)).realtimeLightmapScaleOffset));
			writer.Write(((Renderer)(spriteRenderer)).sortingLayerID);
			writer.Write(((Renderer)(spriteRenderer)).sortingOrder);
			((BinaryWriter)(writer)).Write((((SpriteRenderer)(spriteRenderer)).color));
			writer.Write(((SpriteRenderer)(spriteRenderer)).flipX);
			writer.Write(((SpriteRenderer)(spriteRenderer)).flipY);
			((BinaryWriter)(writer)).Write((((SpriteRenderer)(spriteRenderer)).size));
			writer.Write(((SpriteRenderer)(spriteRenderer)).adaptiveModeThreshold);
			writer.Write((byte)((SpriteRenderer)(spriteRenderer)).tileMode);
			writer.Write((byte)((SpriteRenderer)(spriteRenderer)).maskInteraction);
			writer.Write((byte)((SpriteRenderer)(spriteRenderer)).spriteSortPoint);
			writer.Write(((Renderer)(spriteRenderer)).enabled);
		}

		public unsafe override void DeSerialize(FastBinaryReader reader, GameObject obj, DeSerializeData data)
		{
			<>c__DisplayClass2_0 CS$<>8__locals59 = new <>c__DisplayClass2_0();
			CS$<>8__locals59.<>4__this = this;
			CS$<>8__locals59.reader = reader;
			CS$<>8__locals59.data = data;
			CS$<>8__locals59.script = ((GameObject)(obj)).GetComponent<SpriteRenderer>();
			CS$<>8__locals59.data.Tasks.Add(ETTask.Create((Func<ETTask>)((Func<ETTask>)([AsyncStateMachine(typeof(<>c__DisplayClass2_0.<<DeSerialize>b__0>d))] () =>
			{
				<>c__DisplayClass2_0.<<DeSerialize>b__0>d obj2 = default;
				obj2.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj2.<>4__this = CS$<>8__locals59;
				obj2.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj2.<>t__builder)))->Start(ref *(SpriteRendererSerializer.<>c__DisplayClass2_0.<<DeSerialize>b__0>d*)((UIntPtr)(&obj2)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj2.<>t__builder)))->Task;
			}))));
			CS$<>8__locals59.data.Tasks.Add(ETTask.Create((Func<ETTask>)((Func<ETTask>)([AsyncStateMachine(typeof(<>c__DisplayClass2_0.<<DeSerialize>b__1>d))] () =>
			{
				<>c__DisplayClass2_0.<<DeSerialize>b__1>d obj2 = default;
				obj2.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj2.<>4__this = CS$<>8__locals59;
				obj2.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj2.<>t__builder)))->Start(ref *(SpriteRendererSerializer.<>c__DisplayClass2_0.<<DeSerialize>b__1>d*)((UIntPtr)(&obj2)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj2.<>t__builder)))->Task;
			}))));
			((PrefabSerializerDelayBindReference<SpriteRenderer>)(this)).ReadReferences((SpriteRenderer)(CS$<>8__locals59.script), (FastBinaryReader)(CS$<>8__locals59.reader), (DeSerializeData)(CS$<>8__locals59.data));
			((Renderer)(CS$<>8__locals59.script)).shadowCastingMode = (ShadowCastingMode)(((FastBinaryReader)(CS$<>8__locals59.reader)).ReadByte());
			((Renderer)(CS$<>8__locals59.script)).receiveShadows = ((((FastBinaryReader)(CS$<>8__locals59.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((Renderer)(CS$<>8__locals59.script)).allowOcclusionWhenDynamic = ((((FastBinaryReader)(CS$<>8__locals59.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((Renderer)(CS$<>8__locals59.script)).motionVectorGenerationMode = (MotionVectorGenerationMode)(((FastBinaryReader)(CS$<>8__locals59.reader)).ReadByte());
			((Renderer)(CS$<>8__locals59.script)).lightProbeUsage = (LightProbeUsage)(((FastBinaryReader)(CS$<>8__locals59.reader)).ReadByte());
			((Renderer)(CS$<>8__locals59.script)).reflectionProbeUsage = (ReflectionProbeUsage)(((FastBinaryReader)(CS$<>8__locals59.reader)).ReadByte());
			((Renderer)(CS$<>8__locals59.script)).rayTracingMode = (RayTracingMode)(((FastBinaryReader)(CS$<>8__locals59.reader)).ReadByte());
			((Renderer)(CS$<>8__locals59.script)).renderingLayerMask = (((FastBinaryReader)(CS$<>8__locals59.reader)).ReadUInt32());
			((Renderer)(CS$<>8__locals59.script)).rendererPriority = (((FastBinaryReader)(CS$<>8__locals59.reader)).ReadInt());
			((Renderer)(CS$<>8__locals59.script)).lightmapIndex = (((FastBinaryReader)(CS$<>8__locals59.reader)).ReadInt());
			((Renderer)(CS$<>8__locals59.script)).realtimeLightmapIndex = (((FastBinaryReader)(CS$<>8__locals59.reader)).ReadInt());
			((Renderer)(CS$<>8__locals59.script)).lightmapScaleOffset = (((FastBinaryReader)(CS$<>8__locals59.reader)).ReadVector4());
			((Renderer)(CS$<>8__locals59.script)).realtimeLightmapScaleOffset = (((FastBinaryReader)(CS$<>8__locals59.reader)).ReadVector4());
			((Renderer)(CS$<>8__locals59.script)).sortingLayerID = (((FastBinaryReader)(CS$<>8__locals59.reader)).ReadInt());
			((Renderer)(CS$<>8__locals59.script)).sortingOrder = (((FastBinaryReader)(CS$<>8__locals59.reader)).ReadInt());
			((SpriteRenderer)(CS$<>8__locals59.script)).color = (((FastBinaryReader)(CS$<>8__locals59.reader)).ReadColor());
			((SpriteRenderer)(CS$<>8__locals59.script)).flipX = ((((FastBinaryReader)(CS$<>8__locals59.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((SpriteRenderer)(CS$<>8__locals59.script)).flipY = ((((FastBinaryReader)(CS$<>8__locals59.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((SpriteRenderer)(CS$<>8__locals59.script)).size = (((FastBinaryReader)(CS$<>8__locals59.reader)).ReadVector2());
			((SpriteRenderer)(CS$<>8__locals59.script)).adaptiveModeThreshold = (((FastBinaryReader)(CS$<>8__locals59.reader)).ReadSingle());
			((SpriteRenderer)(CS$<>8__locals59.script)).tileMode = (SpriteTileMode)(((FastBinaryReader)(CS$<>8__locals59.reader)).ReadByte());
			((SpriteRenderer)(CS$<>8__locals59.script)).maskInteraction = (SpriteMaskInteraction)(((FastBinaryReader)(CS$<>8__locals59.reader)).ReadByte());
			((SpriteRenderer)(CS$<>8__locals59.script)).spriteSortPoint = (SpriteSortPoint)(((FastBinaryReader)(CS$<>8__locals59.reader)).ReadByte());
			((Renderer)(CS$<>8__locals59.script)).enabled = ((((FastBinaryReader)(CS$<>8__locals59.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		protected override void DelayBindReference(SpriteRenderer obj, DelayBindReferenceDatas referenceDatas, DeSerializeData data)
		{
			((PrefabSerializerDelayBindReference<SpriteRenderer>)(this)).DelayBindReference((SpriteRenderer)(obj), (PrefabSerializerDelayBindReference<SpriteRenderer>.DelayBindReferenceDatas)(referenceDatas), (DeSerializeData)(data));
			((Renderer)(obj)).probeAnchor = (Transform)(((PrefabSerializerDelayBindReference<SpriteRenderer>)(this)).DeSerializeNextComponent<Transform>((PrefabSerializerDelayBindReference<SpriteRenderer>.DelayBindReferenceDatas)(referenceDatas), (DeSerializeData)(data)));
			((Renderer)(obj)).lightProbeProxyVolumeOverride = (GameObject)(((PrefabSerializerDelayBindReference<SpriteRenderer>)(this)).DeSerializeNextGameObject((PrefabSerializerDelayBindReference<SpriteRenderer>.DelayBindReferenceDatas)(referenceDatas), (DeSerializeData)(data)));
		}
	}
}
