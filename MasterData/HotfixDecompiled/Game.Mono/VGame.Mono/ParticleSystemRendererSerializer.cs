namespace VGame.Mono
{
	[Il2CppSetOption(Option.NullChecks, false)]
	public class ParticleSystemRendererSerializer : PrefabSerializerBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<DeSerialize>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass3_0 <>4__this;

				private ParticleSystemRenderer <>7__wrap1;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass3_0 obj = <>4__this;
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

				public <>c__DisplayClass3_0 <>4__this;

				private ParticleSystemRenderer <>7__wrap1;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass3_0 obj = <>4__this;
					try
					{
						int num2 = ((num == 0) ? 0 : 2);
						ETTask<Material> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								eTTask = (ETTask<Material>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_007b;
							case 1:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Material>*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								<>7__wrap1 = obj.script;
								eTTask = ((ETTask<Material>)(((PrefabSerializerBase)(obj.<>4__this)).DeserializeAndLoadAsset<Material>((FastBinaryReader)(obj.reader), (GameObject)(obj.data.RootObject)))).GetAwaiter();
								if (!((ETTask<Material>)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_007b;
							case 3:
								{
									Material material = ((ETTask<Material>)(eTTask)).GetResult();
									((ParticleSystemRenderer)(<>7__wrap1)).trailMaterial = (Material)(material);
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

			[StructLayout(LayoutKind.Auto)]
			private struct <<DeSerialize>b__2>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass3_0 <>4__this;

				private ParticleSystemRenderer <>7__wrap1;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass3_0 obj = <>4__this;
					try
					{
						int num2 = ((num == 0) ? 3 : 1);
						ETTask<Mesh> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								<>7__wrap1 = obj.script;
								eTTask = ((ETTask<Mesh>)(((PrefabSerializerBase)(obj.<>4__this)).DeserializeAndLoadAsset<Mesh>((FastBinaryReader)(obj.reader), (GameObject)(obj.data.RootObject)))).GetAwaiter();
								if (!((ETTask<Mesh>)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_00c9;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Mesh>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 3:
								eTTask = (ETTask<Mesh>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00c9;
							case 2:
								{
									Mesh mesh = ((ETTask<Mesh>)(eTTask)).GetResult();
									((ParticleSystemRenderer)(<>7__wrap1)).mesh = (Mesh)(mesh);
									<>7__wrap1 = null;
									break;
								}
								IL_00c9:
								num2 = 2;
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
					<>1__state = -2;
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

			public ParticleSystemRenderer script;

			public ParticleSystemRendererSerializer <>4__this;

			public FastBinaryReader reader;

			public DeSerializeData data;

			[AsyncStateMachine(typeof(<<DeSerialize>b__0>d))]
			internal unsafe ETTask <DeSerialize>b__0()
			{
				<<DeSerialize>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ParticleSystemRendererSerializer.<>c__DisplayClass3_0.<<DeSerialize>b__0>d*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}

			[AsyncStateMachine(typeof(<<DeSerialize>b__1>d))]
			internal unsafe ETTask <DeSerialize>b__1()
			{
				<<DeSerialize>b__1>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ParticleSystemRendererSerializer.<>c__DisplayClass3_0.<<DeSerialize>b__1>d*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}

			[AsyncStateMachine(typeof(<<DeSerialize>b__2>d))]
			internal unsafe ETTask <DeSerialize>b__2()
			{
				<<DeSerialize>b__2>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ParticleSystemRendererSerializer.<>c__DisplayClass3_0.<<DeSerialize>b__2>d*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		private List<ParticleSystemVertexStream> _vertexStreamTemp = new List<ParticleSystemVertexStream>();

		public ParticleSystemRendererSerializer()
		{
			((PrefabSerializerBase)(this)).SerializerType = (EPrefabSerializerType)(ExprUtility.Multiply((-1698596379), (-1555418321)));
			((PrefabSerializerBase)(this)).ComponentType = (Type)(typeof(ParticleSystemRenderer));
		}

		protected override void OnSerialize(BinaryWriter writer, GameObject obj, List<GameObject> gameObjects)
		{
			int num = 6;
			List<ParticleSystemVertexStream> list = default;
			int num3 = default;
			ParticleSystemRenderer particleSystemRenderer = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					writer.Write((byte)list[num3]);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_002f;
				case 0:
					num = ((num3 >= list.Count) ? 5 : 1);
					break;
				case 2:
					list.Clear();
					((ParticleSystemRenderer)(particleSystemRenderer)).GetActiveVertexStreams((List<ParticleSystemVertexStream>)(list));
					writer.Write((byte)list.Count);
					num3 = 0;
					goto IL_002f;
				case 3:
					num = ((num2 >= list.Count) ? 2 : 4);
					break;
				default:
					particleSystemRenderer = ((GameObject)(obj)).GetComponent<ParticleSystemRenderer>();
					((PrefabSerializerBase)(this)).SerializeAsset((UnityEngine.Object)(((Renderer)(particleSystemRenderer)).sharedMaterial), (BinaryWriter)(writer), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((PrefabSerializerBase)(this)).SerializeAsset((UnityEngine.Object)(((ParticleSystemRenderer)(particleSystemRenderer)).trailMaterial), (BinaryWriter)(writer), (((byte)(0))) != 0);
					((PrefabSerializerBase)(this)).SerializeAsset((UnityEngine.Object)(((ParticleSystemRenderer)(particleSystemRenderer)).mesh), (BinaryWriter)(writer), (((byte)(0))) != 0);
					writer.Write((byte)((Renderer)(particleSystemRenderer)).shadowCastingMode);
					writer.Write(((Renderer)(particleSystemRenderer)).receiveShadows);
					writer.Write(((Renderer)(particleSystemRenderer)).allowOcclusionWhenDynamic);
					writer.Write((byte)((Renderer)(particleSystemRenderer)).motionVectorGenerationMode);
					writer.Write((byte)((Renderer)(particleSystemRenderer)).lightProbeUsage);
					writer.Write((byte)((Renderer)(particleSystemRenderer)).reflectionProbeUsage);
					writer.Write((byte)((Renderer)(particleSystemRenderer)).rayTracingMode);
					writer.Write(((Renderer)(particleSystemRenderer)).renderingLayerMask);
					writer.Write(((Renderer)(particleSystemRenderer)).rendererPriority);
					writer.Write(((Renderer)(particleSystemRenderer)).lightmapIndex);
					writer.Write(((Renderer)(particleSystemRenderer)).realtimeLightmapIndex);
					((BinaryWriter)(writer)).Write((((Renderer)(particleSystemRenderer)).lightmapScaleOffset));
					((BinaryWriter)(writer)).Write((((Renderer)(particleSystemRenderer)).realtimeLightmapScaleOffset));
					writer.Write(((Renderer)(particleSystemRenderer)).sortingLayerID);
					writer.Write(((Renderer)(particleSystemRenderer)).sortingOrder);
					writer.Write((byte)((ParticleSystemRenderer)(particleSystemRenderer)).renderMode);
					writer.Write((byte)((ParticleSystemRenderer)(particleSystemRenderer)).sortMode);
					writer.Write(((ParticleSystemRenderer)(particleSystemRenderer)).minParticleSize);
					writer.Write(((ParticleSystemRenderer)(particleSystemRenderer)).maxParticleSize);
					writer.Write(((ParticleSystemRenderer)(particleSystemRenderer)).cameraVelocityScale);
					writer.Write(((ParticleSystemRenderer)(particleSystemRenderer)).velocityScale);
					writer.Write(((ParticleSystemRenderer)(particleSystemRenderer)).lengthScale);
					writer.Write(((ParticleSystemRenderer)(particleSystemRenderer)).sortingFudge);
					writer.Write(((ParticleSystemRenderer)(particleSystemRenderer)).normalDirection);
					writer.Write(((ParticleSystemRenderer)(particleSystemRenderer)).shadowBias);
					writer.Write((byte)((ParticleSystemRenderer)(particleSystemRenderer)).alignment);
					((BinaryWriter)(writer)).Write((((ParticleSystemRenderer)(particleSystemRenderer)).pivot));
					((BinaryWriter)(writer)).Write((((ParticleSystemRenderer)(particleSystemRenderer)).flip));
					writer.Write(((ParticleSystemRenderer)(particleSystemRenderer)).enableGPUInstancing);
					writer.Write(((ParticleSystemRenderer)(particleSystemRenderer)).allowRoll);
					writer.Write((byte)((ParticleSystemRenderer)(particleSystemRenderer)).maskInteraction);
					list = new List<ParticleSystemVertexStream>();
					((ParticleSystemRenderer)(particleSystemRenderer)).GetActiveTrailVertexStreams((List<ParticleSystemVertexStream>)(list));
					writer.Write((byte)list.Count);
					num2 = 0;
					goto IL_0038;
				case 4:
					writer.Write((byte)list[num2]);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0038;
				case 5:
					{
						writer.Write(((Renderer)(particleSystemRenderer)).enabled);
						return;
					}
					IL_0038:
					num = 3;
					break;
					IL_002f:
					num = 0;
					break;
				}
			}
		}

		public override void DeSerialize(FastBinaryReader reader, GameObject obj, DeSerializeData data)
		{
			int num = 0;
			int num4 = default;
			int num3 = default;
			<>c__DisplayClass3_0 obj2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num4 < num3) ? 7 : 4);
					break;
				case 6:
					_vertexStreamTemp.Clear();
					num3 = ((FastBinaryReader)(obj2.reader)).ReadByte();
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f7;
				case 7:
					_vertexStreamTemp.Add((ParticleSystemVertexStream)((FastBinaryReader)(obj2.reader)).ReadByte());
					num4 = ExprUtility.Add((num4), (1));
					goto IL_00f7;
				case 4:
					if (num3 > 0)
					{
						num = 8;
						break;
					}
					goto IL_00c7;
				case 3:
					if (num3 > 0)
					{
						num = 10;
						break;
					}
					goto IL_05dd;
				default:
					obj2 = new <>c__DisplayClass3_0();
					obj2.<>4__this = this;
					obj2.reader = reader;
					obj2.data = data;
					obj2.script = ((GameObject)(obj)).GetComponent<ParticleSystemRenderer>();
					obj2.data.Tasks.Add(ETTask.Create((Func<ETTask>)(new Func<ETTask>(obj2.<DeSerialize>b__0))));
					obj2.data.Tasks.Add(ETTask.Create((Func<ETTask>)(new Func<ETTask>(obj2.<DeSerialize>b__1))));
					obj2.data.Tasks.Add(ETTask.Create((Func<ETTask>)(new Func<ETTask>(obj2.<DeSerialize>b__2))));
					((Renderer)(obj2.script)).shadowCastingMode = (ShadowCastingMode)(((FastBinaryReader)(obj2.reader)).ReadByte());
					((Renderer)(obj2.script)).receiveShadows = ((((FastBinaryReader)(obj2.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((Renderer)(obj2.script)).allowOcclusionWhenDynamic = ((((FastBinaryReader)(obj2.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((Renderer)(obj2.script)).motionVectorGenerationMode = (MotionVectorGenerationMode)(((FastBinaryReader)(obj2.reader)).ReadByte());
					((Renderer)(obj2.script)).lightProbeUsage = (LightProbeUsage)(((FastBinaryReader)(obj2.reader)).ReadByte());
					((Renderer)(obj2.script)).reflectionProbeUsage = (ReflectionProbeUsage)(((FastBinaryReader)(obj2.reader)).ReadByte());
					((Renderer)(obj2.script)).rayTracingMode = (RayTracingMode)(((FastBinaryReader)(obj2.reader)).ReadByte());
					((Renderer)(obj2.script)).renderingLayerMask = (((FastBinaryReader)(obj2.reader)).ReadUInt32());
					((Renderer)(obj2.script)).rendererPriority = (((FastBinaryReader)(obj2.reader)).ReadInt());
					((Renderer)(obj2.script)).lightmapIndex = (((FastBinaryReader)(obj2.reader)).ReadInt());
					((Renderer)(obj2.script)).realtimeLightmapIndex = (((FastBinaryReader)(obj2.reader)).ReadInt());
					((Renderer)(obj2.script)).lightmapScaleOffset = (((FastBinaryReader)(obj2.reader)).ReadVector4());
					((Renderer)(obj2.script)).realtimeLightmapScaleOffset = (((FastBinaryReader)(obj2.reader)).ReadVector4());
					((Renderer)(obj2.script)).sortingLayerID = (((FastBinaryReader)(obj2.reader)).ReadInt());
					((Renderer)(obj2.script)).sortingOrder = (((FastBinaryReader)(obj2.reader)).ReadInt());
					((ParticleSystemRenderer)(obj2.script)).renderMode = (ParticleSystemRenderMode)(((FastBinaryReader)(obj2.reader)).ReadByte());
					((ParticleSystemRenderer)(obj2.script)).sortMode = (ParticleSystemSortMode)(((FastBinaryReader)(obj2.reader)).ReadByte());
					((ParticleSystemRenderer)(obj2.script)).minParticleSize = (((FastBinaryReader)(obj2.reader)).ReadSingle());
					((ParticleSystemRenderer)(obj2.script)).maxParticleSize = (((FastBinaryReader)(obj2.reader)).ReadSingle());
					((ParticleSystemRenderer)(obj2.script)).cameraVelocityScale = (((FastBinaryReader)(obj2.reader)).ReadSingle());
					((ParticleSystemRenderer)(obj2.script)).velocityScale = (((FastBinaryReader)(obj2.reader)).ReadSingle());
					((ParticleSystemRenderer)(obj2.script)).lengthScale = (((FastBinaryReader)(obj2.reader)).ReadSingle());
					((ParticleSystemRenderer)(obj2.script)).sortingFudge = (((FastBinaryReader)(obj2.reader)).ReadSingle());
					((ParticleSystemRenderer)(obj2.script)).normalDirection = (((FastBinaryReader)(obj2.reader)).ReadSingle());
					((ParticleSystemRenderer)(obj2.script)).shadowBias = (((FastBinaryReader)(obj2.reader)).ReadSingle());
					((ParticleSystemRenderer)(obj2.script)).alignment = (ParticleSystemRenderSpace)(((FastBinaryReader)(obj2.reader)).ReadByte());
					((ParticleSystemRenderer)(obj2.script)).pivot = (((FastBinaryReader)(obj2.reader)).ReadVector3());
					((ParticleSystemRenderer)(obj2.script)).flip = (((FastBinaryReader)(obj2.reader)).ReadVector3());
					((ParticleSystemRenderer)(obj2.script)).enableGPUInstancing = ((((FastBinaryReader)(obj2.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystemRenderer)(obj2.script)).allowRoll = ((((FastBinaryReader)(obj2.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystemRenderer)(obj2.script)).maskInteraction = (SpriteMaskInteraction)(((FastBinaryReader)(obj2.reader)).ReadByte());
					_vertexStreamTemp.Clear();
					num3 = ((FastBinaryReader)(obj2.reader)).ReadByte();
					num2 = 0;
					goto IL_004b;
				case 10:
					((ParticleSystemRenderer)(obj2.script)).SetActiveTrailVertexStreams((List<ParticleSystemVertexStream>)(_vertexStreamTemp));
					goto IL_05dd;
				case 8:
					((ParticleSystemRenderer)(obj2.script)).SetActiveVertexStreams((List<ParticleSystemVertexStream>)(_vertexStreamTemp));
					goto IL_00c7;
				case 9:
					_vertexStreamTemp.Add((ParticleSystemVertexStream)((FastBinaryReader)(obj2.reader)).ReadByte());
					num2 = ExprUtility.Add((num2), (1));
					goto IL_004b;
				case 5:
					num = ((num2 >= num3) ? 3 : 9);
					break;
				case 1:
					{
						((Renderer)(obj2.script)).enabled = ((((FastBinaryReader)(obj2.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						return;
					}
					IL_004b:
					num = 5;
					break;
					IL_00f7:
					num = 2;
					break;
					IL_05dd:
					num = 6;
					break;
					IL_00c7:
					num = 1;
					break;
				}
			}
		}

		protected override void OnRelease(UnityEngine.Component component)
		{
			ParticleSystemRenderer particleSystemRenderer = (ParticleSystemRenderer)component;
			_vertexStreamTemp.Clear();
			((ParticleSystemRenderer)(particleSystemRenderer)).SetActiveVertexStreams((List<ParticleSystemVertexStream>)(_vertexStreamTemp));
			((ParticleSystemRenderer)(particleSystemRenderer)).SetActiveTrailVertexStreams((List<ParticleSystemVertexStream>)(_vertexStreamTemp));
			((Renderer)(particleSystemRenderer)).sharedMaterial = (Material)(null);
		}
	}
}
