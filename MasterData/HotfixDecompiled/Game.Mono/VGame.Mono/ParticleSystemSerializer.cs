namespace VGame.Mono
{
	[Il2CppSetOption(Option.NullChecks, false)]
	public class ParticleSystemSerializer : PrefabSerializerDelayBindReference<ParticleSystem>
	{
		private struct SubEmitterData
		{
			public ParticleSystemSubEmitterType SubEmitterType;

			public ParticleSystemSubEmitterProperties Properties;

			public float Probability;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass36_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<DeSerializeShapeModule>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass36_0 <>4__this;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass36_0 obj = <>4__this;
					try
					{
						int num2 = ((num != 0) ? 2 : 0);
						ETTask<Texture2D> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								eTTask = (ETTask<Texture2D>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_004d;
							default:
								eTTask = ((ETTask<Texture2D>)(((PrefabSerializerBase)(obj.<>4__this)).DeserializeAndLoadAsset<Texture2D>((FastBinaryReader)(obj.reader), (GameObject)(obj.data.RootObject)))).GetAwaiter();
								if (!((ETTask<Texture2D>)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_004d;
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Texture2D>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 1:
								{
									Texture2D texture2D = ((ETTask<Texture2D>)(eTTask)).GetResult();
									((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->texture = (Texture2D)(texture2D);
									break;
								}
								IL_004d:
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
						<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

			[StructLayout(LayoutKind.Auto)]
			private struct <<DeSerializeShapeModule>b__1>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass36_0 <>4__this;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass36_0 obj = <>4__this;
					try
					{
						int num2 = ((num != 0) ? 3 : 2);
						ETTask<Mesh> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Mesh>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 2:
								eTTask = (ETTask<Mesh>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0059;
							default:
								eTTask = ((ETTask<Mesh>)(((PrefabSerializerBase)(obj.<>4__this)).DeserializeAndLoadAsset<Mesh>((FastBinaryReader)(obj.reader), (GameObject)(obj.data.RootObject)))).GetAwaiter();
								if (!((ETTask<Mesh>)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0059;
							case 1:
								{
									Mesh mesh = ((ETTask<Mesh>)(eTTask)).GetResult();
									((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->mesh = (Mesh)(mesh);
									break;
								}
								IL_0059:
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

			[StructLayout(LayoutKind.Auto)]
			private struct <<DeSerializeShapeModule>b__2>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass36_0 <>4__this;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass36_0 obj = <>4__this;
					try
					{
						int num2 = ((num == 0) ? 0 : 2);
						ETTask<Sprite> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Sprite>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 0:
								eTTask = (ETTask<Sprite>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0088;
							default:
								eTTask = ((ETTask<Sprite>)(((PrefabSerializerBase)(obj.<>4__this)).DeserializeAndLoadSprite((FastBinaryReader)(obj.reader), (GameObject)(obj.data.RootObject)))).GetAwaiter();
								if (!((ETTask<Sprite>)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0088;
							case 3:
								{
									Sprite sprite = ((ETTask<Sprite>)(eTTask)).GetResult();
									((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->sprite = (Sprite)(sprite);
									break;
								}
								IL_0088:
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

			public ParticleSystemSerializer <>4__this;

			public FastBinaryReader reader;

			public DeSerializeData data;

			public ParticleSystem.ShapeModule module;

			[AsyncStateMachine(typeof(<<DeSerializeShapeModule>b__1>d))]
			internal unsafe ETTask <DeSerializeShapeModule>b__1()
			{
				<<DeSerializeShapeModule>b__1>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ParticleSystemSerializer.<>c__DisplayClass36_0.<<DeSerializeShapeModule>b__1>d*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}

			[AsyncStateMachine(typeof(<<DeSerializeShapeModule>b__2>d))]
			internal unsafe ETTask <DeSerializeShapeModule>b__2()
			{
				<<DeSerializeShapeModule>b__2>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ParticleSystemSerializer.<>c__DisplayClass36_0.<<DeSerializeShapeModule>b__2>d*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}

			[AsyncStateMachine(typeof(<<DeSerializeShapeModule>b__0>d))]
			internal unsafe ETTask <DeSerializeShapeModule>b__0()
			{
				<<DeSerializeShapeModule>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ParticleSystemSerializer.<>c__DisplayClass36_0.<<DeSerializeShapeModule>b__0>d*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass54_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<DeSerializeTextureSheetAnimationModule>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass54_0 <>4__this;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass54_0 obj = <>4__this;
					try
					{
						int num2 = ((num == 0) ? 2 : 3);
						ETTask<Sprite> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Sprite>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 2:
								eTTask = (ETTask<Sprite>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00ed;
							default:
								eTTask = ((ETTask<Sprite>)(((PrefabSerializerBase)(obj.<>4__this)).DeserializeAndLoadSprite((FastBinaryReader)(obj.reader), (GameObject)(obj.data.RootObject)))).GetAwaiter();
								if (!((ETTask<Sprite>)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_00ed;
							case 1:
								{
									Sprite sprite = ((ETTask<Sprite>)(eTTask)).GetResult();
									((ParticleSystem.TextureSheetAnimationModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->AddSprite((Sprite)(sprite));
									break;
								}
								IL_00ed:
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
						<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

			public ParticleSystemSerializer <>4__this;

			public FastBinaryReader reader;

			public DeSerializeData data;

			public ParticleSystem.TextureSheetAnimationModule module;

			public Func<ETTask> <>9__0;

			[AsyncStateMachine(typeof(<<DeSerializeTextureSheetAnimationModule>b__0>d))]
			internal unsafe ETTask <DeSerializeTextureSheetAnimationModule>b__0()
			{
				<<DeSerializeTextureSheetAnimationModule>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ParticleSystemSerializer.<>c__DisplayClass54_0.<<DeSerializeTextureSheetAnimationModule>b__0>d*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		private static Stack<List<SubEmitterData>> _listPool = new Stack<List<SubEmitterData>>();

		private static Dictionary<ParticleSystem, List<SubEmitterData>> _subEmitterDatas = new Dictionary<ParticleSystem, List<SubEmitterData>>();

		public ParticleSystemSerializer()
		{
			((PrefabSerializerBase)(this)).SerializerType = (EPrefabSerializerType)(ExprUtility.Add((-201418147), (201418157)));
		}

		private List<SubEmitterData> GetSubEmitterData(ParticleSystem particle)
		{
			switch (0)
			{
			default:
			{
				if (_subEmitterDatas.TryGetValue(particle, out var value))
				{
					return value;
				}
				return null;
			}
			}
		}

		private void AddSubEmitterData(ParticleSystem particle, SubEmitterData data)
		{
			List<SubEmitterData> value = default;
						goto __obf_state_125_default;
			__obf_state_125_default:
				if (!_subEmitterDatas.TryGetValue(particle, out value))
				{
					goto __obf_state_125_2;
				}
				goto IL_0033;
			__obf_state_125_2:
				value = ((ParticleSystemSerializer)(this)).GetFromPool();
				_subEmitterDatas[particle] = value;
				goto IL_0033;
			__obf_state_125_1:
				{
					value.Add(data);
					return;
				}
			IL_0033:
				goto __obf_state_125_1;


		}

		private void RemoveSubEmitterData(ParticleSystem particle)
		{
			int num = 0;
			List<SubEmitterData> value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_subEmitterDatas.TryGetValue(particle, out value))
					{
						break;
					}
					return;
				case 1:
					((ParticleSystemSerializer)(this)).ReleaseToPool((List<ParticleSystemSerializer.SubEmitterData>)(value));
					_subEmitterDatas.Remove(particle);
					return;
				}
				num = 1;
			}
		}

		private List<SubEmitterData> GetFromPool()
		{
			int num2 = default;
						goto __obf_state_126_default;
			__obf_state_126_1:
				num2 = 0;
				goto IL_0022;
			__obf_state_126_2:
				if (num2 < 10)
				{
					goto __obf_state_126_3;
				}
				goto IL_002a;
			__obf_state_126_3:
				_listPool.Push(new List<SubEmitterData>());
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0022;
			__obf_state_126_default:
				if (_listPool.Count == 0)
				{
					goto __obf_state_126_1;
				}
				goto IL_002a;
			__obf_state_126_4:
				{
					return _listPool.Pop();
				}
			IL_002a:
				goto __obf_state_126_4;
			IL_0022:
				goto __obf_state_126_2;


		}

		private void ReleaseToPool(List<SubEmitterData> list)
		{
			list.Clear();
			_listPool.Push(list);
		}

		protected override void OnSerialize(BinaryWriter writer, GameObject obj, List<GameObject> gameObjects)
		{
			ParticleSystem particleSystem = ((GameObject)(obj)).GetComponent<ParticleSystem>();
			writer.Write(((ParticleSystem)(particleSystem)).useAutoRandomSeed);
			writer.Write(((ParticleSystem)(particleSystem)).randomSeed);
			((ParticleSystemSerializer)(this)).SerializeMainModule((BinaryWriter)(writer), (((ParticleSystem)(particleSystem)).main));
			((ParticleSystemSerializer)(this)).SerializeShapeModule((BinaryWriter)(writer), (((ParticleSystem)(particleSystem)).shape), (List<GameObject>)(gameObjects));
			((ParticleSystemSerializer)(this)).SerializeEmissionModule((BinaryWriter)(writer), (((ParticleSystem)(particleSystem)).emission));
			((ParticleSystemSerializer)(this)).SerializeVelocityOverLifetimeModule((BinaryWriter)(writer), (((ParticleSystem)(particleSystem)).velocityOverLifetime));
			((ParticleSystemSerializer)(this)).SerializeLimitVelocityOverLifetimeModule((BinaryWriter)(writer), (((ParticleSystem)(particleSystem)).limitVelocityOverLifetime));
			((ParticleSystemSerializer)(this)).SerializeInheritVelocityModule((BinaryWriter)(writer), (((ParticleSystem)(particleSystem)).inheritVelocity));
			((ParticleSystemSerializer)(this)).SerializeLifetimeByEmitterSpeedModule((BinaryWriter)(writer), (((ParticleSystem)(particleSystem)).lifetimeByEmitterSpeed));
			((ParticleSystemSerializer)(this)).SerializeForceOverLifetimeModule((BinaryWriter)(writer), (((ParticleSystem)(particleSystem)).forceOverLifetime));
			((ParticleSystemSerializer)(this)).SerializeColorOverLifetimeModule((BinaryWriter)(writer), (((ParticleSystem)(particleSystem)).colorOverLifetime));
			((ParticleSystemSerializer)(this)).SerializeColorBySpeedModule((BinaryWriter)(writer), (((ParticleSystem)(particleSystem)).colorBySpeed));
			((ParticleSystemSerializer)(this)).SerializeSizeOverLifetimeModule((BinaryWriter)(writer), (((ParticleSystem)(particleSystem)).sizeOverLifetime));
			((ParticleSystemSerializer)(this)).SerializeSizeBySpeedModule((BinaryWriter)(writer), (((ParticleSystem)(particleSystem)).sizeBySpeed));
			((ParticleSystemSerializer)(this)).SerializeRotationOverLifetimeModule((BinaryWriter)(writer), (((ParticleSystem)(particleSystem)).rotationOverLifetime));
			((ParticleSystemSerializer)(this)).SerializeRotationBySpeedModule((BinaryWriter)(writer), (((ParticleSystem)(particleSystem)).rotationBySpeed));
			((ParticleSystemSerializer)(this)).SerializeExternalForcesModule((BinaryWriter)(writer), (((ParticleSystem)(particleSystem)).externalForces));
			((ParticleSystemSerializer)(this)).SerializeNoiseModule((BinaryWriter)(writer), (((ParticleSystem)(particleSystem)).noise));
			((ParticleSystemSerializer)(this)).SerializeCollisionModule((BinaryWriter)(writer), (((ParticleSystem)(particleSystem)).collision), (List<GameObject>)(gameObjects));
			((ParticleSystemSerializer)(this)).SerializeTriggerModule((BinaryWriter)(writer), (((ParticleSystem)(particleSystem)).trigger));
			((ParticleSystemSerializer)(this)).SerializeSubEmittersModule((BinaryWriter)(writer), (((ParticleSystem)(particleSystem)).subEmitters), (List<GameObject>)(gameObjects));
			((ParticleSystemSerializer)(this)).SerializeTextureSheetAnimationModule((BinaryWriter)(writer), (((ParticleSystem)(particleSystem)).textureSheetAnimation));
			((ParticleSystemSerializer)(this)).SerializeLightsModule((BinaryWriter)(writer), (((ParticleSystem)(particleSystem)).lights), (List<GameObject>)(gameObjects));
			((ParticleSystemSerializer)(this)).SerializeTrailModule((BinaryWriter)(writer), (((ParticleSystem)(particleSystem)).trails));
			((ParticleSystemSerializer)(this)).SerializeCustomDataModule((BinaryWriter)(writer), (((ParticleSystem)(particleSystem)).customData));
		}

		private unsafe void SerializeMainModule(BinaryWriter writer, ParticleSystem.MainModule module)
		{
			writer.Write(((ParticleSystem.MainModule*)((nint)(&module)))->duration);
			writer.Write(((ParticleSystem.MainModule*)((nint)(&module)))->simulationSpeed);
			writer.Write((byte)((ParticleSystem.MainModule*)((nint)(&module)))->stopAction);
			writer.Write((byte)((ParticleSystem.MainModule*)((nint)(&module)))->cullingMode);
			writer.Write((byte)((ParticleSystem.MainModule*)((nint)(&module)))->ringBufferMode);
			((BinaryWriter)(writer)).Write((((ParticleSystem.MainModule*)((nint)(&module)))->ringBufferLoopRange));
			writer.Write(((ParticleSystem.MainModule*)((nint)(&module)))->loop);
			writer.Write(((ParticleSystem.MainModule*)((nint)(&module)))->prewarm);
			writer.Write(((ParticleSystem.MainModule*)((nint)(&module)))->playOnAwake);
			writer.Write(((ParticleSystem.MainModule*)((nint)(&module)))->useUnscaledTime);
			((BinaryWriter)(writer)).Write((((ParticleSystem.MainModule*)((nint)(&module)))->startDelay));
			writer.Write((byte)((ParticleSystem.MainModule*)((nint)(&module)))->scalingMode);
			((BinaryWriter)(writer)).Write((((ParticleSystem.MainModule*)((nint)(&module)))->startLifetime));
			((BinaryWriter)(writer)).Write((((ParticleSystem.MainModule*)((nint)(&module)))->startSpeed));
			((BinaryWriter)(writer)).Write((((ParticleSystem.MainModule*)((nint)(&module)))->startColor));
			((BinaryWriter)(writer)).Write((((ParticleSystem.MainModule*)((nint)(&module)))->startSizeX));
			((BinaryWriter)(writer)).Write((((ParticleSystem.MainModule*)((nint)(&module)))->startSizeY));
			((BinaryWriter)(writer)).Write((((ParticleSystem.MainModule*)((nint)(&module)))->startSizeZ));
			((BinaryWriter)(writer)).Write((((ParticleSystem.MainModule*)((nint)(&module)))->startRotationX));
			((BinaryWriter)(writer)).Write((((ParticleSystem.MainModule*)((nint)(&module)))->startRotationY));
			((BinaryWriter)(writer)).Write((((ParticleSystem.MainModule*)((nint)(&module)))->startRotationZ));
			writer.Write(((ParticleSystem.MainModule*)((nint)(&module)))->flipRotation);
			writer.Write(((ParticleSystem.MainModule*)((nint)(&module)))->maxParticles);
			writer.Write(((ParticleSystem.MainModule*)((nint)(&module)))->startSize3D);
			((BinaryWriter)(writer)).Write((((ParticleSystem.MainModule*)((nint)(&module)))->gravityModifier));
		}

		private unsafe void SerializeShapeModule(BinaryWriter writer, ParticleSystem.ShapeModule module, List<GameObject> gameObjects)
		{
			int num = 9;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((ParticleSystem.ShapeModule*)((nint)(&module)))->enabled;
					writer.Write(flag);
					if (!flag)
					{
						return;
					}
					num = 4;
					break;
				}
				case 3:
				{
					UnityEngine.Object[] array3 = new UnityEngine.Object[ExprUtility.Xor((-2097817526), (-2097817525))];
					array3[0] = ((ParticleSystem.ShapeModule*)((nint)(&module)))->spriteRenderer;
					((PrefabSerializerDelayBindReference<ParticleSystem>)(this)).SerializeReference((BinaryWriter)(writer), (List<GameObject>)(gameObjects), (array3));
					writer.Write((byte)((ParticleSystem.ShapeModule*)((nint)(&module)))->meshShapeType);
					writer.Write((byte)((ParticleSystem.ShapeModule*)((nint)(&module)))->meshSpawnMode);
					writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->meshSpawnSpread);
					((BinaryWriter)(writer)).Write((((ParticleSystem.ShapeModule*)((nint)(&module)))->meshSpawnSpeed));
					writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->normalOffset);
					goto IL_01d6;
				}
				case 2:
				{
					UnityEngine.Object[] array2 = new UnityEngine.Object[1];
					array2[0] = ((ParticleSystem.ShapeModule*)((nint)(&module)))->skinnedMeshRenderer;
					((PrefabSerializerDelayBindReference<ParticleSystem>)(this)).SerializeReference((BinaryWriter)(writer), (List<GameObject>)(gameObjects), (array2));
					writer.Write((byte)((ParticleSystem.ShapeModule*)((nint)(&module)))->meshShapeType);
					writer.Write((byte)((ParticleSystem.ShapeModule*)((nint)(&module)))->meshSpawnMode);
					writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->meshSpawnSpread);
					((BinaryWriter)(writer)).Write((((ParticleSystem.ShapeModule*)((nint)(&module)))->meshSpawnSpeed));
					writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->meshMaterialIndex);
					writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->useMeshMaterialIndex);
					writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->useMeshColors);
					goto IL_01d6;
				}
				case 0:
					((PrefabSerializerBase)(this)).SerializeAsset((UnityEngine.Object)(((ParticleSystem.ShapeModule*)((nint)(&module)))->sprite), (BinaryWriter)(writer), (((byte)(0))) != 0);
					writer.Write((byte)((ParticleSystem.ShapeModule*)((nint)(&module)))->meshShapeType);
					writer.Write((byte)((ParticleSystem.ShapeModule*)((nint)(&module)))->meshSpawnMode);
					writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->meshSpawnSpread);
					((BinaryWriter)(writer)).Write((((ParticleSystem.ShapeModule*)((nint)(&module)))->meshSpawnSpeed));
					writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->normalOffset);
					goto IL_01d6;
				case 8:
					((PrefabSerializerBase)(this)).SerializeAsset((UnityEngine.Object)(((ParticleSystem.ShapeModule*)((nint)(&module)))->mesh), (BinaryWriter)(writer), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					writer.Write((byte)((ParticleSystem.ShapeModule*)((nint)(&module)))->meshShapeType);
					writer.Write((byte)((ParticleSystem.ShapeModule*)((nint)(&module)))->meshSpawnMode);
					writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->meshSpawnSpread);
					((BinaryWriter)(writer)).Write((((ParticleSystem.ShapeModule*)((nint)(&module)))->meshSpawnSpeed));
					writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->meshMaterialIndex);
					writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->useMeshMaterialIndex);
					writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->useMeshColors);
					goto IL_01d6;
				case 4:
					writer.Write((byte)((ParticleSystem.ShapeModule*)((nint)(&module)))->shapeType);
					switch (((ParticleSystem.ShapeModule*)((nint)(&module)))->shapeType)
					{
					case ParticleSystemShapeType.SkinnedMeshRenderer:
						num = 2;
						goto end_IL_0007;
					case ParticleSystemShapeType.SpriteRenderer:
						num = 3;
						goto end_IL_0007;
					case ParticleSystemShapeType.Box:
						num = 7;
						goto end_IL_0007;
					case ParticleSystemShapeType.MeshRenderer:
						num = 5;
						goto end_IL_0007;
					case ParticleSystemShapeType.Mesh:
						num = 8;
						goto end_IL_0007;
					case ParticleSystemShapeType.Sprite:
						num = 0;
						goto end_IL_0007;
					case ParticleSystemShapeType.Sphere:
					case ParticleSystemShapeType.Hemisphere:
					case ParticleSystemShapeType.Cone:
					case ParticleSystemShapeType.Circle:
					case ParticleSystemShapeType.SingleSidedEdge:
					case ParticleSystemShapeType.Donut:
						num = 1;
						goto end_IL_0007;
					}
					goto IL_01d6;
				case 7:
					((BinaryWriter)(writer)).Write((((ParticleSystem.ShapeModule*)((nint)(&module)))->boxThickness));
					goto IL_01d6;
				case 1:
					writer.Write((byte)((ParticleSystem.ShapeModule*)((nint)(&module)))->radiusMode);
					writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->radius);
					writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->radiusThickness);
					writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->radiusSpread);
					((BinaryWriter)(writer)).Write((((ParticleSystem.ShapeModule*)((nint)(&module)))->radiusSpeed));
					writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->donutRadius);
					writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->arc);
					writer.Write((byte)((ParticleSystem.ShapeModule*)((nint)(&module)))->arcMode);
					writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->arcSpread);
					((BinaryWriter)(writer)).Write((((ParticleSystem.ShapeModule*)((nint)(&module)))->arcSpeed));
					writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->angle);
					goto IL_01d6;
				case 5:
				{
					UnityEngine.Object[] array = new UnityEngine.Object[1];
					array[0] = ((ParticleSystem.ShapeModule*)((nint)(&module)))->meshRenderer;
					((PrefabSerializerDelayBindReference<ParticleSystem>)(this)).SerializeReference((BinaryWriter)(writer), (List<GameObject>)(gameObjects), (array));
					writer.Write((byte)((ParticleSystem.ShapeModule*)((nint)(&module)))->meshShapeType);
					writer.Write((byte)((ParticleSystem.ShapeModule*)((nint)(&module)))->meshSpawnMode);
					writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->meshSpawnSpread);
					((BinaryWriter)(writer)).Write((((ParticleSystem.ShapeModule*)((nint)(&module)))->meshSpawnSpeed));
					writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->meshMaterialIndex);
					writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->useMeshMaterialIndex);
					writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->useMeshColors);
					goto IL_01d6;
				}
				case 6:
					{
						((PrefabSerializerBase)(this)).SerializeAsset((UnityEngine.Object)(((ParticleSystem.ShapeModule*)((nint)(&module)))->texture), (BinaryWriter)(writer), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->length);
						((BinaryWriter)(writer)).Write((((ParticleSystem.ShapeModule*)((nint)(&module)))->position));
						((BinaryWriter)(writer)).Write((((ParticleSystem.ShapeModule*)((nint)(&module)))->rotation));
						((BinaryWriter)(writer)).Write((((ParticleSystem.ShapeModule*)((nint)(&module)))->scale));
						writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->alignToDirection);
						writer.Write((byte)((ParticleSystem.ShapeModule*)((nint)(&module)))->textureClipChannel);
						writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->textureClipThreshold);
						writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->textureUVChannel);
						writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->textureColorAffectsParticles);
						writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->textureAlphaAffectsParticles);
						writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->textureBilinearFiltering);
						writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->randomDirectionAmount);
						writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->sphericalDirectionAmount);
						writer.Write(((ParticleSystem.ShapeModule*)((nint)(&module)))->randomPositionAmount);
						return;
					}
					IL_01d6:
					num = 6;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		private unsafe void SerializeEmissionModule(BinaryWriter writer, ParticleSystem.EmissionModule module)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((ParticleSystem.EmissionModule*)((nint)(&module)))->enabled;
					writer.Write(flag);
					if (!flag)
					{
						return;
					}
					num = 0;
					continue;
				}
				case 2:
					((BinaryWriter)(writer)).Write((((ParticleSystem.EmissionModule*)((nint)(&module)))->GetBurst((num2))));
					num2 = ExprUtility.Add((num2), (1));
					break;
				case 3:
					if (num2 >= ((ParticleSystem.EmissionModule*)((nint)(&module)))->burstCount)
					{
						return;
					}
					num = 2;
					continue;
				case 0:
					((BinaryWriter)(writer)).Write((((ParticleSystem.EmissionModule*)((nint)(&module)))->rateOverTime));
					((BinaryWriter)(writer)).Write((((ParticleSystem.EmissionModule*)((nint)(&module)))->rateOverDistance));
					writer.Write(((ParticleSystem.EmissionModule*)((nint)(&module)))->burstCount);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				}
				num = 3;
			}
		}

		private unsafe void SerializeVelocityOverLifetimeModule(BinaryWriter writer, ParticleSystem.VelocityOverLifetimeModule module)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->enabled;
					writer.Write(flag);
					if (!flag)
					{
						return;
					}
					break;
				}
				case 0:
					writer.Write((byte)((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->space);
					((BinaryWriter)(writer)).Write((((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->x));
					((BinaryWriter)(writer)).Write((((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->y));
					((BinaryWriter)(writer)).Write((((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->z));
					writer.Write(((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->xMultiplier);
					writer.Write(((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->yMultiplier);
					writer.Write(((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->zMultiplier);
					((BinaryWriter)(writer)).Write((((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->orbitalX));
					((BinaryWriter)(writer)).Write((((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->orbitalY));
					((BinaryWriter)(writer)).Write((((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->orbitalZ));
					writer.Write(((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->orbitalXMultiplier);
					writer.Write(((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->orbitalYMultiplier);
					writer.Write(((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->orbitalZMultiplier);
					((BinaryWriter)(writer)).Write((((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->orbitalOffsetX));
					((BinaryWriter)(writer)).Write((((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->orbitalOffsetY));
					((BinaryWriter)(writer)).Write((((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->orbitalOffsetZ));
					writer.Write(((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->orbitalOffsetXMultiplier);
					writer.Write(((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->orbitalOffsetYMultiplier);
					writer.Write(((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->orbitalOffsetZMultiplier);
					((BinaryWriter)(writer)).Write((((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->speedModifier));
					writer.Write(((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->speedModifierMultiplier);
					return;
				}
				num = 0;
			}
		}

		private unsafe void SerializeLimitVelocityOverLifetimeModule(BinaryWriter writer, ParticleSystem.LimitVelocityOverLifetimeModule module)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->enabled;
					writer.Write(flag);
					if (!flag)
					{
						return;
					}
					break;
				}
				case 0:
					writer.Write((byte)((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->space);
					writer.Write(((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->separateAxes);
					((BinaryWriter)(writer)).Write((((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->limitX));
					((BinaryWriter)(writer)).Write((((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->limitY));
					((BinaryWriter)(writer)).Write((((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->limitZ));
					writer.Write(((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->limitXMultiplier);
					writer.Write(((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->limitYMultiplier);
					writer.Write(((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->limitZMultiplier);
					writer.Write(((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->dampen);
					((BinaryWriter)(writer)).Write((((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->drag));
					writer.Write(((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->dragMultiplier);
					writer.Write(((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->multiplyDragByParticleSize);
					writer.Write(((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->multiplyDragByParticleVelocity);
					return;
				}
				num = 0;
			}
		}

		private unsafe void SerializeInheritVelocityModule(BinaryWriter writer, ParticleSystem.InheritVelocityModule module)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((ParticleSystem.InheritVelocityModule*)((nint)(&module)))->enabled;
					writer.Write(flag);
					if (!flag)
					{
						return;
					}
					break;
				}
				case 0:
					writer.Write((byte)((ParticleSystem.InheritVelocityModule*)((nint)(&module)))->mode);
					writer.Write(((ParticleSystem.InheritVelocityModule*)((nint)(&module)))->curveMultiplier);
					((BinaryWriter)(writer)).Write((((ParticleSystem.InheritVelocityModule*)((nint)(&module)))->curve));
					return;
				}
				num = 0;
			}
		}

		private unsafe void SerializeLifetimeByEmitterSpeedModule(BinaryWriter writer, ParticleSystem.LifetimeByEmitterSpeedModule module)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((ParticleSystem.LifetimeByEmitterSpeedModule*)((nint)(&module)))->enabled;
					writer.Write(flag);
					if (!flag)
					{
						return;
					}
					break;
				}
				case 0:
					((BinaryWriter)(writer)).Write((((ParticleSystem.LifetimeByEmitterSpeedModule*)((nint)(&module)))->range));
					writer.Write(((ParticleSystem.LifetimeByEmitterSpeedModule*)((nint)(&module)))->curveMultiplier);
					((BinaryWriter)(writer)).Write((((ParticleSystem.LifetimeByEmitterSpeedModule*)((nint)(&module)))->curve));
					return;
				}
				num = 0;
			}
		}

		private unsafe void SerializeForceOverLifetimeModule(BinaryWriter writer, ParticleSystem.ForceOverLifetimeModule module)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((ParticleSystem.ForceOverLifetimeModule*)((nint)(&module)))->enabled;
					writer.Write(flag);
					if (!flag)
					{
						return;
					}
					break;
				}
				case 1:
					writer.Write((byte)((ParticleSystem.ForceOverLifetimeModule*)((nint)(&module)))->space);
					((BinaryWriter)(writer)).Write((((ParticleSystem.ForceOverLifetimeModule*)((nint)(&module)))->x));
					((BinaryWriter)(writer)).Write((((ParticleSystem.ForceOverLifetimeModule*)((nint)(&module)))->y));
					((BinaryWriter)(writer)).Write((((ParticleSystem.ForceOverLifetimeModule*)((nint)(&module)))->z));
					writer.Write(((ParticleSystem.ForceOverLifetimeModule*)((nint)(&module)))->randomized);
					writer.Write(((ParticleSystem.ForceOverLifetimeModule*)((nint)(&module)))->xMultiplier);
					writer.Write(((ParticleSystem.ForceOverLifetimeModule*)((nint)(&module)))->yMultiplier);
					writer.Write(((ParticleSystem.ForceOverLifetimeModule*)((nint)(&module)))->zMultiplier);
					return;
				}
				num = 1;
			}
		}

		private unsafe void SerializeColorOverLifetimeModule(BinaryWriter writer, ParticleSystem.ColorOverLifetimeModule module)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((ParticleSystem.ColorOverLifetimeModule*)((nint)(&module)))->enabled;
					writer.Write(flag);
					if (!flag)
					{
						return;
					}
					break;
				}
				case 1:
					((BinaryWriter)(writer)).Write((((ParticleSystem.ColorOverLifetimeModule*)((nint)(&module)))->color));
					return;
				}
				num = 1;
			}
		}

		private unsafe void SerializeColorBySpeedModule(BinaryWriter writer, ParticleSystem.ColorBySpeedModule module)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((ParticleSystem.ColorBySpeedModule*)((nint)(&module)))->enabled;
					writer.Write(flag);
					if (!flag)
					{
						return;
					}
					break;
				}
				case 0:
					((BinaryWriter)(writer)).Write((((ParticleSystem.ColorBySpeedModule*)((nint)(&module)))->color));
					((BinaryWriter)(writer)).Write((((ParticleSystem.ColorBySpeedModule*)((nint)(&module)))->range));
					return;
				}
				num = 0;
			}
		}

		private unsafe void SerializeSizeOverLifetimeModule(BinaryWriter writer, ParticleSystem.SizeOverLifetimeModule module)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((ParticleSystem.SizeOverLifetimeModule*)((nint)(&module)))->enabled;
					writer.Write(flag);
					if (!flag)
					{
						return;
					}
					break;
				}
				case 0:
					writer.Write(((ParticleSystem.SizeOverLifetimeModule*)((nint)(&module)))->separateAxes);
					((BinaryWriter)(writer)).Write((((ParticleSystem.SizeOverLifetimeModule*)((nint)(&module)))->x));
					((BinaryWriter)(writer)).Write((((ParticleSystem.SizeOverLifetimeModule*)((nint)(&module)))->y));
					((BinaryWriter)(writer)).Write((((ParticleSystem.SizeOverLifetimeModule*)((nint)(&module)))->z));
					writer.Write(((ParticleSystem.SizeOverLifetimeModule*)((nint)(&module)))->xMultiplier);
					writer.Write(((ParticleSystem.SizeOverLifetimeModule*)((nint)(&module)))->yMultiplier);
					writer.Write(((ParticleSystem.SizeOverLifetimeModule*)((nint)(&module)))->zMultiplier);
					return;
				}
				num = 0;
			}
		}

		private unsafe void SerializeSizeBySpeedModule(BinaryWriter writer, ParticleSystem.SizeBySpeedModule module)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((ParticleSystem.SizeBySpeedModule*)((nint)(&module)))->enabled;
					writer.Write(flag);
					if (!flag)
					{
						return;
					}
					break;
				}
				case 0:
					((BinaryWriter)(writer)).Write((((ParticleSystem.SizeBySpeedModule*)((nint)(&module)))->x));
					((BinaryWriter)(writer)).Write((((ParticleSystem.SizeBySpeedModule*)((nint)(&module)))->y));
					((BinaryWriter)(writer)).Write((((ParticleSystem.SizeBySpeedModule*)((nint)(&module)))->z));
					writer.Write(((ParticleSystem.SizeBySpeedModule*)((nint)(&module)))->xMultiplier);
					writer.Write(((ParticleSystem.SizeBySpeedModule*)((nint)(&module)))->yMultiplier);
					writer.Write(((ParticleSystem.SizeBySpeedModule*)((nint)(&module)))->zMultiplier);
					writer.Write(((ParticleSystem.SizeBySpeedModule*)((nint)(&module)))->separateAxes);
					((BinaryWriter)(writer)).Write((((ParticleSystem.SizeBySpeedModule*)((nint)(&module)))->range));
					return;
				}
				num = 0;
			}
		}

		private unsafe void SerializeRotationOverLifetimeModule(BinaryWriter writer, ParticleSystem.RotationOverLifetimeModule module)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((ParticleSystem.RotationOverLifetimeModule*)((nint)(&module)))->enabled;
					writer.Write(flag);
					if (!flag)
					{
						return;
					}
					break;
				}
				case 0:
					((BinaryWriter)(writer)).Write((((ParticleSystem.RotationOverLifetimeModule*)((nint)(&module)))->x));
					((BinaryWriter)(writer)).Write((((ParticleSystem.RotationOverLifetimeModule*)((nint)(&module)))->y));
					((BinaryWriter)(writer)).Write((((ParticleSystem.RotationOverLifetimeModule*)((nint)(&module)))->z));
					writer.Write(((ParticleSystem.RotationOverLifetimeModule*)((nint)(&module)))->xMultiplier);
					writer.Write(((ParticleSystem.RotationOverLifetimeModule*)((nint)(&module)))->yMultiplier);
					writer.Write(((ParticleSystem.RotationOverLifetimeModule*)((nint)(&module)))->zMultiplier);
					writer.Write(((ParticleSystem.RotationOverLifetimeModule*)((nint)(&module)))->separateAxes);
					return;
				}
				num = 0;
			}
		}

		private unsafe void SerializeRotationBySpeedModule(BinaryWriter writer, ParticleSystem.RotationBySpeedModule module)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((ParticleSystem.RotationBySpeedModule*)((nint)(&module)))->enabled;
					writer.Write(flag);
					if (!flag)
					{
						return;
					}
					break;
				}
				case 0:
					((BinaryWriter)(writer)).Write((((ParticleSystem.RotationBySpeedModule*)((nint)(&module)))->x));
					((BinaryWriter)(writer)).Write((((ParticleSystem.RotationBySpeedModule*)((nint)(&module)))->y));
					((BinaryWriter)(writer)).Write((((ParticleSystem.RotationBySpeedModule*)((nint)(&module)))->z));
					writer.Write(((ParticleSystem.RotationBySpeedModule*)((nint)(&module)))->xMultiplier);
					writer.Write(((ParticleSystem.RotationBySpeedModule*)((nint)(&module)))->yMultiplier);
					writer.Write(((ParticleSystem.RotationBySpeedModule*)((nint)(&module)))->zMultiplier);
					writer.Write(((ParticleSystem.RotationBySpeedModule*)((nint)(&module)))->separateAxes);
					((BinaryWriter)(writer)).Write((((ParticleSystem.RotationBySpeedModule*)((nint)(&module)))->range));
					return;
				}
				num = 0;
			}
		}

		private unsafe void SerializeExternalForcesModule(BinaryWriter writer, ParticleSystem.ExternalForcesModule module)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((ParticleSystem.ExternalForcesModule*)((nint)(&module)))->enabled;
					writer.Write(flag);
					if (!flag)
					{
						return;
					}
					break;
				}
				case 0:
				{
					writer.Write(((ParticleSystem.ExternalForcesModule*)((nint)(&module)))->multiplier);
					((BinaryWriter)(writer)).Write((((ParticleSystem.ExternalForcesModule*)((nint)(&module)))->multiplierCurve));
					writer.Write((byte)((ParticleSystem.ExternalForcesModule*)((nint)(&module)))->influenceFilter);
					LayerMask layerMask = ((ParticleSystem.ExternalForcesModule*)((nint)(&module)))->influenceMask;
					writer.Write(((LayerMask*)((nint)(&layerMask)))->value);
					return;
				}
				}
				num = 0;
			}
		}

		private unsafe void SerializeNoiseModule(BinaryWriter writer, ParticleSystem.NoiseModule module)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((ParticleSystem.NoiseModule*)((nint)(&module)))->enabled;
					writer.Write(flag);
					if (!flag)
					{
						return;
					}
					break;
				}
				case 0:
					writer.Write(((ParticleSystem.NoiseModule*)((nint)(&module)))->separateAxes);
					((BinaryWriter)(writer)).Write((((ParticleSystem.NoiseModule*)((nint)(&module)))->strengthX));
					((BinaryWriter)(writer)).Write((((ParticleSystem.NoiseModule*)((nint)(&module)))->strengthY));
					((BinaryWriter)(writer)).Write((((ParticleSystem.NoiseModule*)((nint)(&module)))->strengthZ));
					writer.Write(((ParticleSystem.NoiseModule*)((nint)(&module)))->strengthXMultiplier);
					writer.Write(((ParticleSystem.NoiseModule*)((nint)(&module)))->strengthYMultiplier);
					writer.Write(((ParticleSystem.NoiseModule*)((nint)(&module)))->strengthZMultiplier);
					writer.Write(((ParticleSystem.NoiseModule*)((nint)(&module)))->frequency);
					((BinaryWriter)(writer)).Write((((ParticleSystem.NoiseModule*)((nint)(&module)))->scrollSpeed));
					writer.Write(((ParticleSystem.NoiseModule*)((nint)(&module)))->scrollSpeedMultiplier);
					writer.Write(((ParticleSystem.NoiseModule*)((nint)(&module)))->damping);
					writer.Write(((ParticleSystem.NoiseModule*)((nint)(&module)))->octaveCount);
					writer.Write(((ParticleSystem.NoiseModule*)((nint)(&module)))->octaveMultiplier);
					writer.Write(((ParticleSystem.NoiseModule*)((nint)(&module)))->octaveScale);
					writer.Write((byte)((ParticleSystem.NoiseModule*)((nint)(&module)))->quality);
					writer.Write(((ParticleSystem.NoiseModule*)((nint)(&module)))->remapEnabled);
					((BinaryWriter)(writer)).Write((((ParticleSystem.NoiseModule*)((nint)(&module)))->remapX));
					((BinaryWriter)(writer)).Write((((ParticleSystem.NoiseModule*)((nint)(&module)))->remapY));
					((BinaryWriter)(writer)).Write((((ParticleSystem.NoiseModule*)((nint)(&module)))->remapZ));
					writer.Write(((ParticleSystem.NoiseModule*)((nint)(&module)))->remapXMultiplier);
					writer.Write(((ParticleSystem.NoiseModule*)((nint)(&module)))->remapYMultiplier);
					writer.Write(((ParticleSystem.NoiseModule*)((nint)(&module)))->remapZMultiplier);
					((BinaryWriter)(writer)).Write((((ParticleSystem.NoiseModule*)((nint)(&module)))->positionAmount));
					((BinaryWriter)(writer)).Write((((ParticleSystem.NoiseModule*)((nint)(&module)))->rotationAmount));
					((BinaryWriter)(writer)).Write((((ParticleSystem.NoiseModule*)((nint)(&module)))->sizeAmount));
					return;
				}
				num = 0;
			}
		}

		private unsafe void SerializeCollisionModule(BinaryWriter writer, ParticleSystem.CollisionModule module, List<GameObject> gameObjects)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					UnityEngine.Object[] array = new UnityEngine.Object[ExprUtility.Xor((-2097817526), (-2097817525))];
					array[0] = ((ParticleSystem.CollisionModule*)((nint)(&module)))->GetPlane((num2));
					((PrefabSerializerDelayBindReference<ParticleSystem>)(this)).SerializeReference((BinaryWriter)(writer), (List<GameObject>)(gameObjects), (array));
					num2 += 1;
					goto IL_0072;
				}
				default:
				{
					bool flag = ((ParticleSystem.CollisionModule*)((nint)(&module)))->enabled;
					writer.Write(flag);
					if (!flag)
					{
						return;
					}
					num = 2;
					break;
				}
				case 4:
					num = ((num2 >= ((ParticleSystem.CollisionModule*)((nint)(&module)))->planeCount) ? 0 : 3);
					break;
				case 2:
					writer.Write((byte)((ParticleSystem.CollisionModule*)((nint)(&module)))->type);
					writer.Write((byte)((ParticleSystem.CollisionModule*)((nint)(&module)))->mode);
					writer.Write(((ParticleSystem.CollisionModule*)((nint)(&module)))->colliderForce);
					writer.Write(((ParticleSystem.CollisionModule*)((nint)(&module)))->multiplyColliderForceByParticleSize);
					writer.Write(((ParticleSystem.CollisionModule*)((nint)(&module)))->multiplyColliderForceByParticleSpeed);
					writer.Write(((ParticleSystem.CollisionModule*)((nint)(&module)))->multiplyColliderForceByCollisionAngle);
					writer.Write(((ParticleSystem.CollisionModule*)((nint)(&module)))->planeCount);
					num2 = 0;
					goto IL_0072;
				case 0:
					{
						((BinaryWriter)(writer)).Write((((ParticleSystem.CollisionModule*)((nint)(&module)))->dampen));
						writer.Write(((ParticleSystem.CollisionModule*)((nint)(&module)))->dampenMultiplier);
						((BinaryWriter)(writer)).Write((((ParticleSystem.CollisionModule*)((nint)(&module)))->bounce));
						writer.Write(((ParticleSystem.CollisionModule*)((nint)(&module)))->bounceMultiplier);
						((BinaryWriter)(writer)).Write((((ParticleSystem.CollisionModule*)((nint)(&module)))->lifetimeLoss));
						writer.Write(((ParticleSystem.CollisionModule*)((nint)(&module)))->lifetimeLossMultiplier);
						writer.Write(((ParticleSystem.CollisionModule*)((nint)(&module)))->minKillSpeed);
						writer.Write(((ParticleSystem.CollisionModule*)((nint)(&module)))->maxKillSpeed);
						writer.Write(((ParticleSystem.CollisionModule*)((nint)(&module)))->radiusScale);
						LayerMask layerMask = ((ParticleSystem.CollisionModule*)((nint)(&module)))->collidesWith;
						writer.Write(((LayerMask*)((nint)(&layerMask)))->value);
						writer.Write(((ParticleSystem.CollisionModule*)((nint)(&module)))->maxCollisionShapes);
						writer.Write((byte)((ParticleSystem.CollisionModule*)((nint)(&module)))->quality);
						writer.Write(((ParticleSystem.CollisionModule*)((nint)(&module)))->voxelSize);
						writer.Write(((ParticleSystem.CollisionModule*)((nint)(&module)))->sendCollisionMessages);
						writer.Write(((ParticleSystem.CollisionModule*)((nint)(&module)))->enableDynamicColliders);
						return;
					}
					IL_0072:
					num = 4;
					break;
				}
			}
		}

		private unsafe void SerializeTriggerModule(BinaryWriter writer, ParticleSystem.TriggerModule module)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((ParticleSystem.TriggerModule*)((nint)(&module)))->enabled;
					writer.Write(flag);
					if (!flag)
					{
						return;
					}
					break;
				}
				case 1:
					writer.Write((byte)((ParticleSystem.TriggerModule*)((nint)(&module)))->inside);
					writer.Write((byte)((ParticleSystem.TriggerModule*)((nint)(&module)))->outside);
					writer.Write((byte)((ParticleSystem.TriggerModule*)((nint)(&module)))->enter);
					writer.Write((byte)((ParticleSystem.TriggerModule*)((nint)(&module)))->exit);
					writer.Write((byte)((ParticleSystem.TriggerModule*)((nint)(&module)))->colliderQueryMode);
					writer.Write(((ParticleSystem.TriggerModule*)((nint)(&module)))->radiusScale);
					return;
				}
				num = 1;
			}
		}

		private unsafe void SerializeSubEmittersModule(BinaryWriter writer, ParticleSystem.SubEmittersModule module, List<GameObject> gameObjects)
		{
			int num2 = default;
						goto __obf_state_127_default;
			__obf_state_127_2:
				{
					ParticleSystem particleSystem = ((ParticleSystem.SubEmittersModule*)((nint)(&module)))->GetSubEmitterSystem((num2));
					ParticleSystemSubEmitterProperties particleSystemSubEmitterProperties = ((ParticleSystem.SubEmittersModule*)((nint)(&module)))->GetSubEmitterProperties((num2));
					float value = ((ParticleSystem.SubEmittersModule*)((nint)(&module)))->GetSubEmitterEmitProbability((num2));
					ParticleSystemSubEmitterType particleSystemSubEmitterType = ((ParticleSystem.SubEmittersModule*)((nint)(&module)))->GetSubEmitterType((num2));
					UnityEngine.Object[] array = new UnityEngine.Object[1];
					array[0] = particleSystem;
					((PrefabSerializerDelayBindReference<ParticleSystem>)(this)).SerializeReference((BinaryWriter)(writer), (List<GameObject>)(gameObjects), (array));
					writer.Write((byte)particleSystemSubEmitterType);
					writer.Write((byte)particleSystemSubEmitterProperties);
					writer.Write(value);
					num2 += 1;
					goto IL_0023;
				}
			__obf_state_127_3:
				if (num2 >= ((ParticleSystem.SubEmittersModule*)((nint)(&module)))->subEmittersCount)
				{
					return;
				}
				goto __obf_state_127_2;
			__obf_state_127_default:
				{
					bool flag = ((ParticleSystem.SubEmittersModule*)((nint)(&module)))->enabled;
					writer.Write(flag);
					if (!flag)
					{
						return;
					}
					goto __obf_state_127_0;
				}
			__obf_state_127_0:
				{
					writer.Write(((ParticleSystem.SubEmittersModule*)((nint)(&module)))->subEmittersCount);
					num2 = 0;
					goto IL_0023;
				}
			IL_0023:
				goto __obf_state_127_3;


		}

		private unsafe void SerializeTextureSheetAnimationModule(BinaryWriter writer, ParticleSystem.TextureSheetAnimationModule module)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					writer.Write(((ParticleSystem.TextureSheetAnimationModule*)((nint)(&module)))->spriteCount);
					num2 = 0;
					goto IL_01d4;
				case 7:
					((PrefabSerializerBase)(this)).SerializeAsset((UnityEngine.Object)(((ParticleSystem.TextureSheetAnimationModule*)((nint)(&module)))->GetSprite((num2))), (BinaryWriter)(writer), (((byte)(0))) != 0);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_01d4;
				case 8:
					writer.Write((byte)((ParticleSystem.TextureSheetAnimationModule*)((nint)(&module)))->animation);
					if (((ParticleSystem.TextureSheetAnimationModule*)((nint)(&module)))->animation == (ParticleSystemAnimationType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 11;
						break;
					}
					goto IL_01a0;
				case 11:
					writer.Write((byte)((ParticleSystem.TextureSheetAnimationModule*)((nint)(&module)))->rowMode);
					writer.Write(((ParticleSystem.TextureSheetAnimationModule*)((nint)(&module)))->rowIndex);
					goto IL_01a0;
				case 1:
					writer.Write(((ParticleSystem.TextureSheetAnimationModule*)((nint)(&module)))->numTilesX);
					writer.Write(((ParticleSystem.TextureSheetAnimationModule*)((nint)(&module)))->numTilesY);
					goto IL_01f6;
				case 9:
					writer.Write((byte)((ParticleSystem.TextureSheetAnimationModule*)((nint)(&module)))->mode);
					num = ((((ParticleSystem.TextureSheetAnimationModule*)((nint)(&module)))->mode != ParticleSystemAnimationMode.Grid) ? 0 : 1);
					break;
				case 10:
					if (num2 < ((ParticleSystem.TextureSheetAnimationModule*)((nint)(&module)))->spriteCount)
					{
						num = 7;
						break;
					}
					goto IL_01f6;
				default:
				{
					bool flag = ((ParticleSystem.TextureSheetAnimationModule*)((nint)(&module)))->enabled;
					writer.Write(flag);
					if (!flag)
					{
						return;
					}
					num = 9;
					break;
				}
				case 12:
					((BinaryWriter)(writer)).Write((((ParticleSystem.TextureSheetAnimationModule*)((nint)(&module)))->speedRange));
					writer.Write(((ParticleSystem.TextureSheetAnimationModule*)((nint)(&module)))->cycleCount);
					goto IL_01df;
				case 3:
					writer.Write(((ParticleSystem.TextureSheetAnimationModule*)((nint)(&module)))->fps);
					goto IL_01df;
				case 4:
					((BinaryWriter)(writer)).Write((((ParticleSystem.TextureSheetAnimationModule*)((nint)(&module)))->frameOverTime));
					writer.Write(((ParticleSystem.TextureSheetAnimationModule*)((nint)(&module)))->frameOverTimeMultiplier);
					writer.Write(((ParticleSystem.TextureSheetAnimationModule*)((nint)(&module)))->cycleCount);
					goto IL_01df;
				case 6:
					writer.Write((byte)((ParticleSystem.TextureSheetAnimationModule*)((nint)(&module)))->timeMode);
					switch (((ParticleSystem.TextureSheetAnimationModule*)((nint)(&module)))->timeMode)
					{
					case ParticleSystemAnimationTimeMode.Lifetime:
						num = 4;
						goto end_IL_0007;
					case ParticleSystemAnimationTimeMode.FPS:
						num = 3;
						goto end_IL_0007;
					case ParticleSystemAnimationTimeMode.Speed:
						num = 12;
						goto end_IL_0007;
					}
					goto IL_01df;
				case 5:
					{
						((BinaryWriter)(writer)).Write((((ParticleSystem.TextureSheetAnimationModule*)((nint)(&module)))->startFrame));
						writer.Write((byte)((ParticleSystem.TextureSheetAnimationModule*)((nint)(&module)))->uvChannelMask);
						return;
					}
					IL_01df:
					num = 5;
					break;
					IL_01d4:
					num = 10;
					break;
					IL_01a0:
					num = 6;
					break;
					IL_01f6:
					num = 8;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		private unsafe void SerializeLightsModule(BinaryWriter writer, ParticleSystem.LightsModule module, List<GameObject> gameObjects)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((ParticleSystem.LightsModule*)((nint)(&module)))->enabled;
					writer.Write(flag);
					if (!flag)
					{
						return;
					}
					break;
				}
				case 0:
				{
					writer.Write(((ParticleSystem.LightsModule*)((nint)(&module)))->ratio);
					UnityEngine.Object[] array = new UnityEngine.Object[1];
					array[0] = ((ParticleSystem.LightsModule*)((nint)(&module)))->light;
					((PrefabSerializerDelayBindReference<ParticleSystem>)(this)).SerializeReference((BinaryWriter)(writer), (List<GameObject>)(gameObjects), (array));
					writer.Write(((ParticleSystem.LightsModule*)((nint)(&module)))->useRandomDistribution);
					writer.Write(((ParticleSystem.LightsModule*)((nint)(&module)))->useParticleColor);
					writer.Write(((ParticleSystem.LightsModule*)((nint)(&module)))->sizeAffectsRange);
					writer.Write(((ParticleSystem.LightsModule*)((nint)(&module)))->alphaAffectsIntensity);
					((BinaryWriter)(writer)).Write((((ParticleSystem.LightsModule*)((nint)(&module)))->range));
					writer.Write(((ParticleSystem.LightsModule*)((nint)(&module)))->rangeMultiplier);
					((BinaryWriter)(writer)).Write((((ParticleSystem.LightsModule*)((nint)(&module)))->intensity));
					writer.Write(((ParticleSystem.LightsModule*)((nint)(&module)))->intensityMultiplier);
					writer.Write(((ParticleSystem.LightsModule*)((nint)(&module)))->maxLights);
					return;
				}
				}
				num = 0;
			}
		}

		private unsafe void SerializeTrailModule(BinaryWriter writer, ParticleSystem.TrailModule module)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((ParticleSystem.TrailModule*)((nint)(&module)))->enabled;
					writer.Write(flag);
					if (!flag)
					{
						return;
					}
					break;
				}
				case 0:
					writer.Write((byte)((ParticleSystem.TrailModule*)((nint)(&module)))->mode);
					writer.Write(((ParticleSystem.TrailModule*)((nint)(&module)))->ratio);
					((BinaryWriter)(writer)).Write((((ParticleSystem.TrailModule*)((nint)(&module)))->lifetime));
					writer.Write(((ParticleSystem.TrailModule*)((nint)(&module)))->lifetimeMultiplier);
					writer.Write(((ParticleSystem.TrailModule*)((nint)(&module)))->minVertexDistance);
					writer.Write((byte)((ParticleSystem.TrailModule*)((nint)(&module)))->textureMode);
					writer.Write(((ParticleSystem.TrailModule*)((nint)(&module)))->ribbonCount);
					writer.Write(((ParticleSystem.TrailModule*)((nint)(&module)))->shadowBias);
					writer.Write(((ParticleSystem.TrailModule*)((nint)(&module)))->worldSpace);
					writer.Write(((ParticleSystem.TrailModule*)((nint)(&module)))->dieWithParticles);
					writer.Write(((ParticleSystem.TrailModule*)((nint)(&module)))->sizeAffectsWidth);
					writer.Write(((ParticleSystem.TrailModule*)((nint)(&module)))->sizeAffectsLifetime);
					writer.Write(((ParticleSystem.TrailModule*)((nint)(&module)))->inheritParticleColor);
					writer.Write(((ParticleSystem.TrailModule*)((nint)(&module)))->generateLightingData);
					writer.Write(((ParticleSystem.TrailModule*)((nint)(&module)))->splitSubEmitterRibbons);
					writer.Write(((ParticleSystem.TrailModule*)((nint)(&module)))->attachRibbonsToTransform);
					((BinaryWriter)(writer)).Write((((ParticleSystem.TrailModule*)((nint)(&module)))->colorOverLifetime));
					((BinaryWriter)(writer)).Write((((ParticleSystem.TrailModule*)((nint)(&module)))->widthOverTrail));
					((BinaryWriter)(writer)).Write((((ParticleSystem.TrailModule*)((nint)(&module)))->colorOverTrail));
					return;
				}
				num = 0;
			}
		}

		private unsafe void SerializeCustomDataModule(BinaryWriter writer, ParticleSystem.CustomDataModule module)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((ParticleSystem.CustomDataModule*)((nint)(&module)))->enabled;
					writer.Write(flag);
					if (!flag)
					{
						return;
					}
					break;
				}
				case 0:
					((ParticleSystemSerializer)(this)).WriteCustomData((BinaryWriter)(writer), (module), (ParticleSystemCustomData)(0));
					((ParticleSystemSerializer)(this)).WriteCustomData((BinaryWriter)(writer), (module), (ParticleSystemCustomData)(1));
					return;
				}
				num = 0;
			}
		}

		private unsafe void WriteCustomData(BinaryWriter writer, ParticleSystem.CustomDataModule module, ParticleSystemCustomData data)
		{
			int num = 0;
			ParticleSystemCustomDataMode particleSystemCustomDataMode = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					particleSystemCustomDataMode = ((ParticleSystem.CustomDataModule*)((nint)(&module)))->GetMode((ParticleSystemCustomData)((int)data));
					writer.Write((byte)particleSystemCustomDataMode);
					num = ((particleSystemCustomDataMode == (ParticleSystemCustomDataMode)(1)) ? 5 : 4);
					break;
				case 1:
					((BinaryWriter)(writer)).Write((((ParticleSystem.CustomDataModule*)((nint)(&module)))->GetVector((ParticleSystemCustomData)((int)data), (num3))));
					num3 = ExprUtility.Add((num3), (1));
					goto IL_00e9;
				case 2:
					if (num3 < num2)
					{
						num = 1;
						break;
					}
					return;
				case 5:
					num2 = ((ParticleSystem.CustomDataModule*)((nint)(&module)))->GetVectorComponentCount((ParticleSystemCustomData)((int)data));
					writer.Write(num2);
					num3 = 0;
					goto IL_00e9;
				case 3:
					((BinaryWriter)(writer)).Write((((ParticleSystem.CustomDataModule*)((nint)(&module)))->GetColor((ParticleSystemCustomData)((int)data))));
					return;
				case 4:
					{
						if (particleSystemCustomDataMode == (ParticleSystemCustomDataMode)2)
						{
							num = 3;
							break;
						}
						return;
					}
					IL_00e9:
					num = 2;
					break;
				}
			}
		}

		public override void DeSerialize(FastBinaryReader reader, GameObject obj, DeSerializeData data)
		{
			ParticleSystem particleSystem = ((GameObject)(obj)).GetComponent<ParticleSystem>();
			((ParticleSystem)(particleSystem)).Stop();
			((ParticleSystem)(particleSystem)).useAutoRandomSeed = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((ParticleSystem)(particleSystem)).randomSeed = (((FastBinaryReader)(reader)).ReadUInt32());
			((ParticleSystemSerializer)(this)).DeSerializeMainModule((FastBinaryReader)(reader), (((ParticleSystem)(particleSystem)).main));
			((ParticleSystemSerializer)(this)).DeSerializeShapeModule((FastBinaryReader)(reader), (((ParticleSystem)(particleSystem)).shape), (ParticleSystem)(particleSystem), (DeSerializeData)(data));
			((ParticleSystemSerializer)(this)).DeSerializeEmissionModule((FastBinaryReader)(reader), (((ParticleSystem)(particleSystem)).emission));
			((ParticleSystemSerializer)(this)).DeSerializeVelocityOverLifetimeModule((FastBinaryReader)(reader), (((ParticleSystem)(particleSystem)).velocityOverLifetime));
			((ParticleSystemSerializer)(this)).DeSerializeLimitVelocityOverLifetimeModule((FastBinaryReader)(reader), (((ParticleSystem)(particleSystem)).limitVelocityOverLifetime));
			((ParticleSystemSerializer)(this)).DeSerializeInheritVelocityModule((FastBinaryReader)(reader), (((ParticleSystem)(particleSystem)).inheritVelocity));
			((ParticleSystemSerializer)(this)).DeSerializeLifetimeByEmitterSpeedModule((FastBinaryReader)(reader), (((ParticleSystem)(particleSystem)).lifetimeByEmitterSpeed));
			((ParticleSystemSerializer)(this)).DeSerializeForceOverLifetimeModule((FastBinaryReader)(reader), (((ParticleSystem)(particleSystem)).forceOverLifetime));
			((ParticleSystemSerializer)(this)).DeSerializeColorOverLifetimeModule((FastBinaryReader)(reader), (((ParticleSystem)(particleSystem)).colorOverLifetime));
			((ParticleSystemSerializer)(this)).DeSerializeColorBySpeedModule((FastBinaryReader)(reader), (((ParticleSystem)(particleSystem)).colorBySpeed));
			((ParticleSystemSerializer)(this)).DeSerializeSizeOverLifetimeModule((FastBinaryReader)(reader), (((ParticleSystem)(particleSystem)).sizeOverLifetime));
			((ParticleSystemSerializer)(this)).DeSerializeSizeBySpeedModule((FastBinaryReader)(reader), (((ParticleSystem)(particleSystem)).sizeBySpeed));
			((ParticleSystemSerializer)(this)).DeSerializeRotationOverLifetimeModule((FastBinaryReader)(reader), (((ParticleSystem)(particleSystem)).rotationOverLifetime));
			((ParticleSystemSerializer)(this)).DeSerializeRotationBySpeedModule((FastBinaryReader)(reader), (((ParticleSystem)(particleSystem)).rotationBySpeed));
			((ParticleSystemSerializer)(this)).DeSerializeExternalForcesModule((FastBinaryReader)(reader), (((ParticleSystem)(particleSystem)).externalForces));
			((ParticleSystemSerializer)(this)).DeSerializeNoiseModule((FastBinaryReader)(reader), (((ParticleSystem)(particleSystem)).noise));
			((ParticleSystemSerializer)(this)).DeSerializeCollisionModule((FastBinaryReader)(reader), (((ParticleSystem)(particleSystem)).collision), (ParticleSystem)(particleSystem), (DeSerializeData)(data));
			((ParticleSystemSerializer)(this)).DeSerializeTriggerModule((FastBinaryReader)(reader), (((ParticleSystem)(particleSystem)).trigger));
			((ParticleSystemSerializer)(this)).DeSerializeSubEmittersModule((FastBinaryReader)(reader), (((ParticleSystem)(particleSystem)).subEmitters), (ParticleSystem)(particleSystem), (DeSerializeData)(data));
			((ParticleSystemSerializer)(this)).DeSerializeTextureSheetAnimationModule((FastBinaryReader)(reader), (((ParticleSystem)(particleSystem)).textureSheetAnimation), (DeSerializeData)(data));
			((ParticleSystemSerializer)(this)).DeSerializeLightsModule((FastBinaryReader)(reader), (((ParticleSystem)(particleSystem)).lights), (ParticleSystem)(particleSystem), (DeSerializeData)(data));
			((ParticleSystemSerializer)(this)).DeSerializeTrailModule((FastBinaryReader)(reader), (((ParticleSystem)(particleSystem)).trails));
			((ParticleSystemSerializer)(this)).DeSerializeCustomDataModule((FastBinaryReader)(reader), (((ParticleSystem)(particleSystem)).customData));
		}

		private unsafe void DeSerializeMainModule(FastBinaryReader reader, ParticleSystem.MainModule module)
		{
			((ParticleSystem.MainModule*)((nint)(&module)))->duration = (((FastBinaryReader)(reader)).ReadSingle());
			((ParticleSystem.MainModule*)((nint)(&module)))->simulationSpeed = (((FastBinaryReader)(reader)).ReadSingle());
			((ParticleSystem.MainModule*)((nint)(&module)))->stopAction = (ParticleSystemStopAction)(((FastBinaryReader)(reader)).ReadByte());
			((ParticleSystem.MainModule*)((nint)(&module)))->cullingMode = (ParticleSystemCullingMode)(((FastBinaryReader)(reader)).ReadByte());
			((ParticleSystem.MainModule*)((nint)(&module)))->ringBufferMode = (ParticleSystemRingBufferMode)(((FastBinaryReader)(reader)).ReadByte());
			((ParticleSystem.MainModule*)((nint)(&module)))->ringBufferLoopRange = (((FastBinaryReader)(reader)).ReadVector2());
			((ParticleSystem.MainModule*)((nint)(&module)))->loop = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((ParticleSystem.MainModule*)((nint)(&module)))->prewarm = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((ParticleSystem.MainModule*)((nint)(&module)))->playOnAwake = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((ParticleSystem.MainModule*)((nint)(&module)))->useUnscaledTime = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((ParticleSystem.MainModule*)((nint)(&module)))->startDelay = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
			((ParticleSystem.MainModule*)((nint)(&module)))->scalingMode = (ParticleSystemScalingMode)(((FastBinaryReader)(reader)).ReadByte());
			((ParticleSystem.MainModule*)((nint)(&module)))->startLifetime = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
			((ParticleSystem.MainModule*)((nint)(&module)))->startSpeed = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
			((ParticleSystem.MainModule*)((nint)(&module)))->startColor = (((FastBinaryReader)(reader)).ReadMinMaxGradient());
			((ParticleSystem.MainModule*)((nint)(&module)))->startSizeX = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
			((ParticleSystem.MainModule*)((nint)(&module)))->startSizeY = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
			((ParticleSystem.MainModule*)((nint)(&module)))->startSizeZ = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
			((ParticleSystem.MainModule*)((nint)(&module)))->startRotationX = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
			((ParticleSystem.MainModule*)((nint)(&module)))->startRotationY = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
			((ParticleSystem.MainModule*)((nint)(&module)))->startRotationZ = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
			((ParticleSystem.MainModule*)((nint)(&module)))->flipRotation = (((FastBinaryReader)(reader)).ReadSingle());
			((ParticleSystem.MainModule*)((nint)(&module)))->maxParticles = (((FastBinaryReader)(reader)).ReadInt());
			((ParticleSystem.MainModule*)((nint)(&module)))->startSize3D = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((ParticleSystem.MainModule*)((nint)(&module)))->gravityModifier = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
		}

		private unsafe void DeSerializeShapeModule(FastBinaryReader reader, ParticleSystem.ShapeModule module, ParticleSystem script, DeSerializeData data)
		{
			int num = 3;
			<>c__DisplayClass36_0 obj = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					obj = new <>c__DisplayClass36_0();
					obj.<>4__this = this;
					obj.reader = reader;
					obj.data = data;
					obj.module = module;
					bool flag = ((FastBinaryReader)(obj.reader)).ReadBool();
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
					if (!flag)
					{
						return;
					}
					num = 9;
					break;
				}
				case 9:
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->shapeType = (ParticleSystemShapeType)(((FastBinaryReader)(obj.reader)).ReadByte());
					switch (((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->shapeType)
					{
					case ParticleSystemShapeType.MeshRenderer:
						num = 6;
						goto end_IL_0007;
					case ParticleSystemShapeType.Sphere:
					case ParticleSystemShapeType.Hemisphere:
					case ParticleSystemShapeType.Cone:
					case ParticleSystemShapeType.Circle:
					case ParticleSystemShapeType.SingleSidedEdge:
					case ParticleSystemShapeType.Donut:
						num = 7;
						goto end_IL_0007;
					case ParticleSystemShapeType.SkinnedMeshRenderer:
						num = 4;
						goto end_IL_0007;
					case ParticleSystemShapeType.SpriteRenderer:
						num = 1;
						goto end_IL_0007;
					case ParticleSystemShapeType.Sprite:
						num = 5;
						goto end_IL_0007;
					case ParticleSystemShapeType.Box:
						num = 0;
						goto end_IL_0007;
					case ParticleSystemShapeType.Mesh:
						num = 8;
						goto end_IL_0007;
					}
					goto IL_003e;
				case 6:
					((PrefabSerializerDelayBindReference<ParticleSystem>)(this)).ReadReferences((ParticleSystem)(script), (FastBinaryReader)(obj.reader), (DeSerializeData)(obj.data));
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->meshShapeType = (ParticleSystemMeshShapeType)(((FastBinaryReader)(obj.reader)).ReadByte());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->meshSpawnMode = (ParticleSystemShapeMultiModeValue)(((FastBinaryReader)(obj.reader)).ReadByte());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->meshSpawnSpread = (((FastBinaryReader)(obj.reader)).ReadSingle());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->meshSpawnSpeed = (((FastBinaryReader)(obj.reader)).ReadMinMaxCurve());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->meshMaterialIndex = (((FastBinaryReader)(obj.reader)).ReadInt());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->useMeshMaterialIndex = ((((FastBinaryReader)(obj.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->useMeshColors = ((((FastBinaryReader)(obj.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					goto IL_003e;
				case 4:
					((PrefabSerializerDelayBindReference<ParticleSystem>)(this)).ReadReferences((ParticleSystem)(script), (FastBinaryReader)(obj.reader), (DeSerializeData)(obj.data));
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->meshShapeType = (ParticleSystemMeshShapeType)(((FastBinaryReader)(obj.reader)).ReadByte());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->meshSpawnMode = (ParticleSystemShapeMultiModeValue)(((FastBinaryReader)(obj.reader)).ReadByte());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->meshSpawnSpread = (((FastBinaryReader)(obj.reader)).ReadSingle());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->meshSpawnSpeed = (((FastBinaryReader)(obj.reader)).ReadMinMaxCurve());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->meshMaterialIndex = (((FastBinaryReader)(obj.reader)).ReadInt());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->useMeshMaterialIndex = ((((FastBinaryReader)(obj.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->useMeshColors = ((((FastBinaryReader)(obj.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					goto IL_003e;
				case 1:
					((PrefabSerializerDelayBindReference<ParticleSystem>)(this)).ReadReferences((ParticleSystem)(script), (FastBinaryReader)(obj.reader), (DeSerializeData)(obj.data));
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->meshShapeType = (ParticleSystemMeshShapeType)(((FastBinaryReader)(obj.reader)).ReadByte());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->meshSpawnMode = (ParticleSystemShapeMultiModeValue)(((FastBinaryReader)(obj.reader)).ReadByte());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->meshSpawnSpread = (((FastBinaryReader)(obj.reader)).ReadSingle());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->meshSpawnSpeed = (((FastBinaryReader)(obj.reader)).ReadMinMaxCurve());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->normalOffset = (((FastBinaryReader)(obj.reader)).ReadSingle());
					goto IL_003e;
				case 0:
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->boxThickness = (((FastBinaryReader)(obj.reader)).ReadVector3());
					goto IL_003e;
				case 8:
					obj.data.Tasks.Add(ETTask.Create((Func<ETTask>)(new Func<ETTask>(obj.<DeSerializeShapeModule>b__1))));
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->meshShapeType = (ParticleSystemMeshShapeType)(((FastBinaryReader)(obj.reader)).ReadByte());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->meshSpawnMode = (ParticleSystemShapeMultiModeValue)(((FastBinaryReader)(obj.reader)).ReadByte());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->meshSpawnSpread = (((FastBinaryReader)(obj.reader)).ReadSingle());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->meshSpawnSpeed = (((FastBinaryReader)(obj.reader)).ReadMinMaxCurve());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->meshMaterialIndex = (((FastBinaryReader)(obj.reader)).ReadInt());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->useMeshMaterialIndex = ((((FastBinaryReader)(obj.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->useMeshColors = ((((FastBinaryReader)(obj.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					goto IL_003e;
				case 7:
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->radiusMode = (ParticleSystemShapeMultiModeValue)(((FastBinaryReader)(obj.reader)).ReadByte());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->radius = (((FastBinaryReader)(obj.reader)).ReadSingle());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->radiusThickness = (((FastBinaryReader)(obj.reader)).ReadSingle());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->radiusSpread = (((FastBinaryReader)(obj.reader)).ReadSingle());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->radiusSpeed = (((FastBinaryReader)(obj.reader)).ReadMinMaxCurve());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->donutRadius = (((FastBinaryReader)(obj.reader)).ReadSingle());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->arc = (((FastBinaryReader)(obj.reader)).ReadSingle());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->arcMode = (ParticleSystemShapeMultiModeValue)(((FastBinaryReader)(obj.reader)).ReadByte());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->arcSpread = (((FastBinaryReader)(obj.reader)).ReadSingle());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->arcSpeed = (((FastBinaryReader)(obj.reader)).ReadMinMaxCurve());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->angle = (((FastBinaryReader)(obj.reader)).ReadSingle());
					goto IL_003e;
				case 5:
					obj.data.Tasks.Add(ETTask.Create((Func<ETTask>)(new Func<ETTask>(obj.<DeSerializeShapeModule>b__2))));
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->meshShapeType = (ParticleSystemMeshShapeType)(((FastBinaryReader)(obj.reader)).ReadByte());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->meshSpawnMode = (ParticleSystemShapeMultiModeValue)(((FastBinaryReader)(obj.reader)).ReadByte());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->meshSpawnSpread = (((FastBinaryReader)(obj.reader)).ReadSingle());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->meshSpawnSpeed = (((FastBinaryReader)(obj.reader)).ReadMinMaxCurve());
					((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->normalOffset = (((FastBinaryReader)(obj.reader)).ReadSingle());
					goto IL_003e;
				case 2:
					{
						obj.data.Tasks.Add(ETTask.Create((Func<ETTask>)(new Func<ETTask>(obj.<DeSerializeShapeModule>b__0))));
						((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->length = (((FastBinaryReader)(obj.reader)).ReadSingle());
						((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->position = (((FastBinaryReader)(obj.reader)).ReadVector3());
						((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->rotation = (((FastBinaryReader)(obj.reader)).ReadVector3());
						((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->scale = (((FastBinaryReader)(obj.reader)).ReadVector3());
						((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->alignToDirection = ((((FastBinaryReader)(obj.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->textureClipChannel = (ParticleSystemShapeTextureChannel)(((FastBinaryReader)(obj.reader)).ReadByte());
						((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->textureClipThreshold = (((FastBinaryReader)(obj.reader)).ReadSingle());
						((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->textureUVChannel = (((FastBinaryReader)(obj.reader)).ReadInt());
						((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->textureColorAffectsParticles = ((((FastBinaryReader)(obj.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->textureAlphaAffectsParticles = ((((FastBinaryReader)(obj.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->textureBilinearFiltering = ((((FastBinaryReader)(obj.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->randomDirectionAmount = (((FastBinaryReader)(obj.reader)).ReadSingle());
						((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->sphericalDirectionAmount = (((FastBinaryReader)(obj.reader)).ReadSingle());
						((ParticleSystem.ShapeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->randomPositionAmount = (((FastBinaryReader)(obj.reader)).ReadSingle());
						return;
					}
					IL_003e:
					num = 2;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		private unsafe void DeSerializeEmissionModule(FastBinaryReader reader, ParticleSystem.EmissionModule module)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= ((ParticleSystem.EmissionModule*)((nint)(&module)))->burstCount)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					((ParticleSystem.EmissionModule*)((nint)(&module)))->SetBurst((num2), (((FastBinaryReader)(reader)).ReadBurst()));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0066;
				case 2:
					{
						((ParticleSystem.EmissionModule*)((nint)(&module)))->rateOverTime = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
						((ParticleSystem.EmissionModule*)((nint)(&module)))->rateOverDistance = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
						((ParticleSystem.EmissionModule*)((nint)(&module)))->burstCount = (((FastBinaryReader)(reader)).ReadInt());
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0066;
					}
					IL_0066:
					num = 0;
					continue;
				}
				bool flag = ((FastBinaryReader)(reader)).ReadBool();
				((ParticleSystem.EmissionModule*)((nint)(&module)))->enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
				if (flag)
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		private unsafe void DeSerializeVelocityOverLifetimeModule(FastBinaryReader reader, ParticleSystem.VelocityOverLifetimeModule module)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((FastBinaryReader)(reader)).ReadBool();
					((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
					if (!flag)
					{
						return;
					}
					break;
				}
				case 1:
					((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->space = (ParticleSystemSimulationSpace)(((FastBinaryReader)(reader)).ReadByte());
					((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->x = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->y = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->z = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->xMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->yMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->zMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->orbitalX = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->orbitalY = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->orbitalZ = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->orbitalXMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->orbitalYMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->orbitalZMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->orbitalOffsetX = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->orbitalOffsetY = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->orbitalOffsetZ = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->orbitalOffsetXMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->orbitalOffsetYMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->orbitalOffsetZMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->speedModifier = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.VelocityOverLifetimeModule*)((nint)(&module)))->speedModifierMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					return;
				}
				num = 1;
			}
		}

		private unsafe void DeSerializeLimitVelocityOverLifetimeModule(FastBinaryReader reader, ParticleSystem.LimitVelocityOverLifetimeModule module)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((FastBinaryReader)(reader)).ReadBool();
					((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
					if (!flag)
					{
						return;
					}
					break;
				}
				case 1:
					((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->space = (ParticleSystemSimulationSpace)(((FastBinaryReader)(reader)).ReadByte());
					((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->separateAxes = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->limitX = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->limitY = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->limitZ = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->limitXMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->limitYMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->limitZMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->dampen = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->drag = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->dragMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->multiplyDragByParticleSize = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystem.LimitVelocityOverLifetimeModule*)((nint)(&module)))->multiplyDragByParticleVelocity = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					return;
				}
				num = 1;
			}
		}

		private unsafe void DeSerializeInheritVelocityModule(FastBinaryReader reader, ParticleSystem.InheritVelocityModule module)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((FastBinaryReader)(reader)).ReadBool();
					((ParticleSystem.InheritVelocityModule*)((nint)(&module)))->enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
					if (!flag)
					{
						return;
					}
					break;
				}
				case 1:
					((ParticleSystem.InheritVelocityModule*)((nint)(&module)))->mode = (ParticleSystemInheritVelocityMode)(((FastBinaryReader)(reader)).ReadByte());
					((ParticleSystem.InheritVelocityModule*)((nint)(&module)))->curveMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.InheritVelocityModule*)((nint)(&module)))->curve = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					return;
				}
				num = 1;
			}
		}

		private unsafe void DeSerializeLifetimeByEmitterSpeedModule(FastBinaryReader reader, ParticleSystem.LifetimeByEmitterSpeedModule module)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((FastBinaryReader)(reader)).ReadBool();
					((ParticleSystem.LifetimeByEmitterSpeedModule*)((nint)(&module)))->enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
					if (!flag)
					{
						return;
					}
					break;
				}
				case 1:
					((ParticleSystem.LifetimeByEmitterSpeedModule*)((nint)(&module)))->range = (((FastBinaryReader)(reader)).ReadVector2());
					((ParticleSystem.LifetimeByEmitterSpeedModule*)((nint)(&module)))->curveMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.LifetimeByEmitterSpeedModule*)((nint)(&module)))->curve = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					return;
				}
				num = 1;
			}
		}

		private unsafe void DeSerializeForceOverLifetimeModule(FastBinaryReader reader, ParticleSystem.ForceOverLifetimeModule module)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((FastBinaryReader)(reader)).ReadBool();
					((ParticleSystem.ForceOverLifetimeModule*)((nint)(&module)))->enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
					if (!flag)
					{
						return;
					}
					break;
				}
				case 0:
					((ParticleSystem.ForceOverLifetimeModule*)((nint)(&module)))->space = (ParticleSystemSimulationSpace)(((FastBinaryReader)(reader)).ReadByte());
					((ParticleSystem.ForceOverLifetimeModule*)((nint)(&module)))->x = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.ForceOverLifetimeModule*)((nint)(&module)))->y = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.ForceOverLifetimeModule*)((nint)(&module)))->z = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.ForceOverLifetimeModule*)((nint)(&module)))->randomized = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystem.ForceOverLifetimeModule*)((nint)(&module)))->xMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.ForceOverLifetimeModule*)((nint)(&module)))->yMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.ForceOverLifetimeModule*)((nint)(&module)))->zMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					return;
				}
				num = 0;
			}
		}

		private unsafe void DeSerializeColorOverLifetimeModule(FastBinaryReader reader, ParticleSystem.ColorOverLifetimeModule module)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((FastBinaryReader)(reader)).ReadBool();
					((ParticleSystem.ColorOverLifetimeModule*)((nint)(&module)))->enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
					if (!flag)
					{
						return;
					}
					break;
				}
				case 0:
					((ParticleSystem.ColorOverLifetimeModule*)((nint)(&module)))->color = (((FastBinaryReader)(reader)).ReadMinMaxGradient());
					return;
				}
				num = 0;
			}
		}

		private unsafe void DeSerializeColorBySpeedModule(FastBinaryReader reader, ParticleSystem.ColorBySpeedModule module)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((FastBinaryReader)(reader)).ReadBool();
					((ParticleSystem.ColorBySpeedModule*)((nint)(&module)))->enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
					if (!flag)
					{
						return;
					}
					break;
				}
				case 1:
					((ParticleSystem.ColorBySpeedModule*)((nint)(&module)))->color = (((FastBinaryReader)(reader)).ReadMinMaxGradient());
					((ParticleSystem.ColorBySpeedModule*)((nint)(&module)))->range = (((FastBinaryReader)(reader)).ReadVector2());
					return;
				}
				num = 1;
			}
		}

		private unsafe void DeSerializeSizeOverLifetimeModule(FastBinaryReader reader, ParticleSystem.SizeOverLifetimeModule module)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((FastBinaryReader)(reader)).ReadBool();
					((ParticleSystem.SizeOverLifetimeModule*)((nint)(&module)))->enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
					if (!flag)
					{
						return;
					}
					break;
				}
				case 0:
					((ParticleSystem.SizeOverLifetimeModule*)((nint)(&module)))->separateAxes = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystem.SizeOverLifetimeModule*)((nint)(&module)))->x = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.SizeOverLifetimeModule*)((nint)(&module)))->y = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.SizeOverLifetimeModule*)((nint)(&module)))->z = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.SizeOverLifetimeModule*)((nint)(&module)))->xMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.SizeOverLifetimeModule*)((nint)(&module)))->yMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.SizeOverLifetimeModule*)((nint)(&module)))->zMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					return;
				}
				num = 0;
			}
		}

		private unsafe void DeSerializeSizeBySpeedModule(FastBinaryReader reader, ParticleSystem.SizeBySpeedModule module)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((FastBinaryReader)(reader)).ReadBool();
					((ParticleSystem.SizeBySpeedModule*)((nint)(&module)))->enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
					if (!flag)
					{
						return;
					}
					break;
				}
				case 0:
					((ParticleSystem.SizeBySpeedModule*)((nint)(&module)))->x = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.SizeBySpeedModule*)((nint)(&module)))->y = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.SizeBySpeedModule*)((nint)(&module)))->z = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.SizeBySpeedModule*)((nint)(&module)))->xMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.SizeBySpeedModule*)((nint)(&module)))->yMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.SizeBySpeedModule*)((nint)(&module)))->zMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.SizeBySpeedModule*)((nint)(&module)))->separateAxes = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystem.SizeBySpeedModule*)((nint)(&module)))->range = (((FastBinaryReader)(reader)).ReadVector2());
					return;
				}
				num = 0;
			}
		}

		private unsafe void DeSerializeRotationOverLifetimeModule(FastBinaryReader reader, ParticleSystem.RotationOverLifetimeModule module)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((FastBinaryReader)(reader)).ReadBool();
					((ParticleSystem.RotationOverLifetimeModule*)((nint)(&module)))->enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
					if (!flag)
					{
						return;
					}
					break;
				}
				case 1:
					((ParticleSystem.RotationOverLifetimeModule*)((nint)(&module)))->x = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.RotationOverLifetimeModule*)((nint)(&module)))->y = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.RotationOverLifetimeModule*)((nint)(&module)))->z = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.RotationOverLifetimeModule*)((nint)(&module)))->xMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.RotationOverLifetimeModule*)((nint)(&module)))->yMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.RotationOverLifetimeModule*)((nint)(&module)))->zMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.RotationOverLifetimeModule*)((nint)(&module)))->separateAxes = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					return;
				}
				num = 1;
			}
		}

		private unsafe void DeSerializeRotationBySpeedModule(FastBinaryReader reader, ParticleSystem.RotationBySpeedModule module)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((FastBinaryReader)(reader)).ReadBool();
					((ParticleSystem.RotationBySpeedModule*)((nint)(&module)))->enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
					if (!flag)
					{
						return;
					}
					break;
				}
				case 1:
					((ParticleSystem.RotationBySpeedModule*)((nint)(&module)))->x = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.RotationBySpeedModule*)((nint)(&module)))->y = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.RotationBySpeedModule*)((nint)(&module)))->z = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.RotationBySpeedModule*)((nint)(&module)))->xMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.RotationBySpeedModule*)((nint)(&module)))->yMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.RotationBySpeedModule*)((nint)(&module)))->zMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.RotationBySpeedModule*)((nint)(&module)))->separateAxes = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystem.RotationBySpeedModule*)((nint)(&module)))->range = (((FastBinaryReader)(reader)).ReadVector2());
					return;
				}
				num = 1;
			}
		}

		private unsafe void DeSerializeExternalForcesModule(FastBinaryReader reader, ParticleSystem.ExternalForcesModule module)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((FastBinaryReader)(reader)).ReadBool();
					((ParticleSystem.ExternalForcesModule*)((nint)(&module)))->enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
					if (!flag)
					{
						return;
					}
					break;
				}
				case 1:
					((ParticleSystem.ExternalForcesModule*)((nint)(&module)))->multiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.ExternalForcesModule*)((nint)(&module)))->multiplierCurve = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.ExternalForcesModule*)((nint)(&module)))->influenceFilter = (ParticleSystemGameObjectFilter)(((FastBinaryReader)(reader)).ReadByte());
					((ParticleSystem.ExternalForcesModule*)((nint)(&module)))->influenceMask = ((LayerMask)(((FastBinaryReader)(reader)).ReadInt()));
					return;
				}
				num = 1;
			}
		}

		private unsafe void DeSerializeNoiseModule(FastBinaryReader reader, ParticleSystem.NoiseModule module)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((FastBinaryReader)(reader)).ReadBool();
					((ParticleSystem.NoiseModule*)((nint)(&module)))->enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
					if (!flag)
					{
						return;
					}
					break;
				}
				case 1:
					((ParticleSystem.NoiseModule*)((nint)(&module)))->separateAxes = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystem.NoiseModule*)((nint)(&module)))->strengthX = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.NoiseModule*)((nint)(&module)))->strengthY = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.NoiseModule*)((nint)(&module)))->strengthZ = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.NoiseModule*)((nint)(&module)))->strengthXMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.NoiseModule*)((nint)(&module)))->strengthYMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.NoiseModule*)((nint)(&module)))->strengthZMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.NoiseModule*)((nint)(&module)))->frequency = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.NoiseModule*)((nint)(&module)))->scrollSpeed = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.NoiseModule*)((nint)(&module)))->scrollSpeedMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.NoiseModule*)((nint)(&module)))->damping = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystem.NoiseModule*)((nint)(&module)))->octaveCount = (((FastBinaryReader)(reader)).ReadInt());
					((ParticleSystem.NoiseModule*)((nint)(&module)))->octaveMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.NoiseModule*)((nint)(&module)))->octaveScale = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.NoiseModule*)((nint)(&module)))->quality = (ParticleSystemNoiseQuality)(((FastBinaryReader)(reader)).ReadByte());
					((ParticleSystem.NoiseModule*)((nint)(&module)))->remapEnabled = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystem.NoiseModule*)((nint)(&module)))->remapX = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.NoiseModule*)((nint)(&module)))->remapY = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.NoiseModule*)((nint)(&module)))->remapZ = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.NoiseModule*)((nint)(&module)))->remapXMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.NoiseModule*)((nint)(&module)))->remapYMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.NoiseModule*)((nint)(&module)))->remapZMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.NoiseModule*)((nint)(&module)))->positionAmount = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.NoiseModule*)((nint)(&module)))->rotationAmount = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.NoiseModule*)((nint)(&module)))->sizeAmount = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					return;
				}
				num = 1;
			}
		}

		private unsafe void DeSerializeCollisionModule(FastBinaryReader reader, ParticleSystem.CollisionModule module, ParticleSystem script, DeSerializeData data)
		{
			int num = 4;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((PrefabSerializerDelayBindReference<ParticleSystem>)(this)).ReadReferences((ParticleSystem)(script), (FastBinaryReader)(reader), (DeSerializeData)(data));
					num3 += 1;
					goto IL_0025;
				case 1:
					num = ((num3 < num2) ? 0 : 3);
					break;
				case 2:
					((ParticleSystem.CollisionModule*)((nint)(&module)))->type = (ParticleSystemCollisionType)(((FastBinaryReader)(reader)).ReadByte());
					((ParticleSystem.CollisionModule*)((nint)(&module)))->mode = (ParticleSystemCollisionMode)(((FastBinaryReader)(reader)).ReadByte());
					((ParticleSystem.CollisionModule*)((nint)(&module)))->colliderForce = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.CollisionModule*)((nint)(&module)))->multiplyColliderForceByParticleSize = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystem.CollisionModule*)((nint)(&module)))->multiplyColliderForceByParticleSpeed = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystem.CollisionModule*)((nint)(&module)))->multiplyColliderForceByCollisionAngle = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					num2 = ((FastBinaryReader)(reader)).ReadInt();
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0025;
				default:
				{
					bool flag = ((FastBinaryReader)(reader)).ReadBool();
					((ParticleSystem.CollisionModule*)((nint)(&module)))->enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
					if (!flag)
					{
						return;
					}
					num = 2;
					break;
				}
				case 3:
					{
						((ParticleSystem.CollisionModule*)((nint)(&module)))->dampen = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
						((ParticleSystem.CollisionModule*)((nint)(&module)))->dampenMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
						((ParticleSystem.CollisionModule*)((nint)(&module)))->bounce = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
						((ParticleSystem.CollisionModule*)((nint)(&module)))->bounceMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
						((ParticleSystem.CollisionModule*)((nint)(&module)))->lifetimeLoss = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
						((ParticleSystem.CollisionModule*)((nint)(&module)))->lifetimeLossMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
						((ParticleSystem.CollisionModule*)((nint)(&module)))->minKillSpeed = (((FastBinaryReader)(reader)).ReadSingle());
						((ParticleSystem.CollisionModule*)((nint)(&module)))->maxKillSpeed = (((FastBinaryReader)(reader)).ReadSingle());
						((ParticleSystem.CollisionModule*)((nint)(&module)))->radiusScale = (((FastBinaryReader)(reader)).ReadSingle());
						((ParticleSystem.CollisionModule*)((nint)(&module)))->collidesWith = ((LayerMask)(((FastBinaryReader)(reader)).ReadInt()));
						((ParticleSystem.CollisionModule*)((nint)(&module)))->maxCollisionShapes = (((FastBinaryReader)(reader)).ReadInt());
						((ParticleSystem.CollisionModule*)((nint)(&module)))->quality = (ParticleSystemCollisionQuality)(((FastBinaryReader)(reader)).ReadByte());
						((ParticleSystem.CollisionModule*)((nint)(&module)))->voxelSize = (((FastBinaryReader)(reader)).ReadSingle());
						((ParticleSystem.CollisionModule*)((nint)(&module)))->sendCollisionMessages = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						((ParticleSystem.CollisionModule*)((nint)(&module)))->enableDynamicColliders = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						return;
					}
					IL_0025:
					num = 1;
					break;
				}
			}
		}

		private unsafe void DeSerializeTriggerModule(FastBinaryReader reader, ParticleSystem.TriggerModule module)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((FastBinaryReader)(reader)).ReadBool();
					((ParticleSystem.TriggerModule*)((nint)(&module)))->enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
					if (!flag)
					{
						return;
					}
					break;
				}
				case 0:
					((ParticleSystem.TriggerModule*)((nint)(&module)))->inside = (ParticleSystemOverlapAction)(((FastBinaryReader)(reader)).ReadByte());
					((ParticleSystem.TriggerModule*)((nint)(&module)))->outside = (ParticleSystemOverlapAction)(((FastBinaryReader)(reader)).ReadByte());
					((ParticleSystem.TriggerModule*)((nint)(&module)))->enter = (ParticleSystemOverlapAction)(((FastBinaryReader)(reader)).ReadByte());
					((ParticleSystem.TriggerModule*)((nint)(&module)))->exit = (ParticleSystemOverlapAction)(((FastBinaryReader)(reader)).ReadByte());
					((ParticleSystem.TriggerModule*)((nint)(&module)))->colliderQueryMode = (ParticleSystemColliderQueryMode)(((FastBinaryReader)(reader)).ReadByte());
					((ParticleSystem.TriggerModule*)((nint)(&module)))->radiusScale = (((FastBinaryReader)(reader)).ReadSingle());
					return;
				}
				num = 0;
			}
		}

		private unsafe void DeSerializeSubEmittersModule(FastBinaryReader reader, ParticleSystem.SubEmittersModule module, ParticleSystem script, DeSerializeData data)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_128_default;
			__obf_state_128_0:
				if (num3 >= num2)
				{
					return;
				}
				goto __obf_state_128_3;
			__obf_state_128_default:
				{
					bool flag = ((FastBinaryReader)(reader)).ReadBool();
					((ParticleSystem.SubEmittersModule*)((nint)(&module)))->enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
					if (!flag)
					{
						return;
					}
					goto __obf_state_128_1;
				}
			__obf_state_128_3:
				((PrefabSerializerDelayBindReference<ParticleSystem>)(this)).ReadReferences((ParticleSystem)(script), (FastBinaryReader)(reader), (DeSerializeData)(data));
				((ParticleSystemSerializer)(this)).AddSubEmitterData((ParticleSystem)(script), (new SubEmitterData
				{
					SubEmitterType = (ParticleSystemSubEmitterType)((FastBinaryReader)(reader)).ReadByte(),
					Properties = (ParticleSystemSubEmitterProperties)((FastBinaryReader)(reader)).ReadByte(),
					Probability = ((FastBinaryReader)(reader)).ReadSingle()
				}));
				num3 += 1;
				goto IL_0035;
			__obf_state_128_1:
				{
					num2 = ((FastBinaryReader)(reader)).ReadInt();
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0035;
				}
			IL_0035:
				goto __obf_state_128_0;


		}

		private unsafe void DeSerializeTextureSheetAnimationModule(FastBinaryReader reader, ParticleSystem.TextureSheetAnimationModule module, DeSerializeData data)
		{
			int num = 14;
			<>c__DisplayClass54_0 obj = default;
			Func<ETTask> func = default;
			List<ETTask> list = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				List<ETTask> list2;
				Func<ETTask> func2;
				switch (num)
				{
				case 13:
					list2 = obj.data.Tasks;
					func2 = obj.<>9__0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 4;
						break;
					}
					goto IL_03eb;
				case 8:
					((ParticleSystem.TextureSheetAnimationModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->frameOverTime = (((FastBinaryReader)(obj.reader)).ReadMinMaxCurve());
					((ParticleSystem.TextureSheetAnimationModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->frameOverTimeMultiplier = (((FastBinaryReader)(obj.reader)).ReadSingle());
					((ParticleSystem.TextureSheetAnimationModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->cycleCount = (((FastBinaryReader)(obj.reader)).ReadInt());
					goto IL_039d;
				case 4:
					list2 = list;
					func2 = (obj.<>9__0 = obj.<DeSerializeTextureSheetAnimationModule>b__0);
					goto IL_03eb;
				case 9:
					((ParticleSystem.TextureSheetAnimationModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->timeMode = (ParticleSystemAnimationTimeMode)(((FastBinaryReader)(obj.reader)).ReadByte());
					switch (((ParticleSystem.TextureSheetAnimationModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->timeMode)
					{
					case ParticleSystemAnimationTimeMode.FPS:
						num = 0;
						goto end_IL_0009;
					case ParticleSystemAnimationTimeMode.Speed:
						num = 11;
						goto end_IL_0009;
					case ParticleSystemAnimationTimeMode.Lifetime:
						num = 8;
						goto end_IL_0009;
					}
					goto IL_039d;
				default:
				{
					obj = new <>c__DisplayClass54_0();
					obj.<>4__this = this;
					obj.reader = reader;
					obj.data = data;
					obj.module = module;
					bool flag = ((FastBinaryReader)(obj.reader)).ReadBool();
					((ParticleSystem.TextureSheetAnimationModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
					if (flag)
					{
						num = 12;
						break;
					}
					return;
				}
				case 0:
					((ParticleSystem.TextureSheetAnimationModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->fps = (((FastBinaryReader)(obj.reader)).ReadSingle());
					goto IL_039d;
				case 5:
					((ParticleSystem.TextureSheetAnimationModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->animation = (ParticleSystemAnimationType)(((FastBinaryReader)(obj.reader)).ReadByte());
					if (((ParticleSystem.TextureSheetAnimationModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->animation == (ParticleSystemAnimationType)(1))
					{
						num = 7;
						break;
					}
					goto IL_03a9;
				case 7:
					((ParticleSystem.TextureSheetAnimationModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->rowMode = (ParticleSystemAnimationRowMode)(((FastBinaryReader)(obj.reader)).ReadByte());
					((ParticleSystem.TextureSheetAnimationModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->rowIndex = (((FastBinaryReader)(obj.reader)).ReadInt());
					goto IL_03a9;
				case 10:
					((ParticleSystem.TextureSheetAnimationModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->numTilesX = (((FastBinaryReader)(obj.reader)).ReadInt());
					((ParticleSystem.TextureSheetAnimationModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->numTilesY = (((FastBinaryReader)(obj.reader)).ReadInt());
					goto IL_0309;
				case 3:
					num3 = ((FastBinaryReader)(obj.reader)).ReadInt();
					num2 = 0;
					goto IL_02d2;
				case 12:
					((ParticleSystem.TextureSheetAnimationModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->mode = (ParticleSystemAnimationMode)(((FastBinaryReader)(obj.reader)).ReadByte());
					num = ((((ParticleSystem.TextureSheetAnimationModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->mode == ParticleSystemAnimationMode.Grid) ? 10 : 3);
					break;
				case 1:
					if (num2 < num3)
					{
						num = 13;
						break;
					}
					goto IL_0309;
				case 11:
					((ParticleSystem.TextureSheetAnimationModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->speedRange = (((FastBinaryReader)(obj.reader)).ReadVector2());
					((ParticleSystem.TextureSheetAnimationModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->cycleCount = (((FastBinaryReader)(obj.reader)).ReadInt());
					goto IL_039d;
				case 2:
					list.Add(ETTask.Create((Func<ETTask>)(func)));
					num2 += 1;
					goto IL_02d2;
				case 6:
					{
						((ParticleSystem.TextureSheetAnimationModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->startFrame = (((FastBinaryReader)(obj.reader)).ReadMinMaxCurve());
						((ParticleSystem.TextureSheetAnimationModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.module)))->uvChannelMask = (UVChannelFlags)(((FastBinaryReader)(obj.reader)).ReadByte());
						return;
					}
					IL_039d:
					num = 6;
					break;
					IL_02d2:
					num = 1;
					break;
					IL_0309:
					num = 5;
					break;
					IL_03a9:
					num = 9;
					break;
					IL_03eb:
					func = func2;
					list = list2;
					num = 2;
					break;
					end_IL_0009:
					break;
				}
			}
		}

		private unsafe void DeSerializeLightsModule(FastBinaryReader reader, ParticleSystem.LightsModule module, ParticleSystem script, DeSerializeData data)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((FastBinaryReader)(reader)).ReadBool();
					((ParticleSystem.LightsModule*)((nint)(&module)))->enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
					if (!flag)
					{
						return;
					}
					break;
				}
				case 1:
					((ParticleSystem.LightsModule*)((nint)(&module)))->ratio = (((FastBinaryReader)(reader)).ReadSingle());
					((PrefabSerializerDelayBindReference<ParticleSystem>)(this)).ReadReferences((ParticleSystem)(script), (FastBinaryReader)(reader), (DeSerializeData)(data));
					((ParticleSystem.LightsModule*)((nint)(&module)))->useRandomDistribution = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystem.LightsModule*)((nint)(&module)))->useParticleColor = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystem.LightsModule*)((nint)(&module)))->sizeAffectsRange = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystem.LightsModule*)((nint)(&module)))->alphaAffectsIntensity = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystem.LightsModule*)((nint)(&module)))->range = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.LightsModule*)((nint)(&module)))->rangeMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.LightsModule*)((nint)(&module)))->intensity = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.LightsModule*)((nint)(&module)))->intensityMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.LightsModule*)((nint)(&module)))->maxLights = (((FastBinaryReader)(reader)).ReadInt());
					return;
				}
				num = 1;
			}
		}

		private unsafe void DeSerializeTrailModule(FastBinaryReader reader, ParticleSystem.TrailModule module)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((FastBinaryReader)(reader)).ReadBool();
					((ParticleSystem.TrailModule*)((nint)(&module)))->enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
					if (!flag)
					{
						return;
					}
					break;
				}
				case 1:
					((ParticleSystem.TrailModule*)((nint)(&module)))->mode = (ParticleSystemTrailMode)(((FastBinaryReader)(reader)).ReadByte());
					((ParticleSystem.TrailModule*)((nint)(&module)))->ratio = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.TrailModule*)((nint)(&module)))->lifetime = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.TrailModule*)((nint)(&module)))->lifetimeMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.TrailModule*)((nint)(&module)))->minVertexDistance = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.TrailModule*)((nint)(&module)))->textureMode = (ParticleSystemTrailTextureMode)(((FastBinaryReader)(reader)).ReadByte());
					((ParticleSystem.TrailModule*)((nint)(&module)))->ribbonCount = (((FastBinaryReader)(reader)).ReadInt());
					((ParticleSystem.TrailModule*)((nint)(&module)))->shadowBias = (((FastBinaryReader)(reader)).ReadSingle());
					((ParticleSystem.TrailModule*)((nint)(&module)))->worldSpace = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystem.TrailModule*)((nint)(&module)))->dieWithParticles = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystem.TrailModule*)((nint)(&module)))->sizeAffectsWidth = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystem.TrailModule*)((nint)(&module)))->sizeAffectsLifetime = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystem.TrailModule*)((nint)(&module)))->inheritParticleColor = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystem.TrailModule*)((nint)(&module)))->generateLightingData = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystem.TrailModule*)((nint)(&module)))->splitSubEmitterRibbons = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystem.TrailModule*)((nint)(&module)))->attachRibbonsToTransform = ((((FastBinaryReader)(reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((ParticleSystem.TrailModule*)((nint)(&module)))->colorOverLifetime = (((FastBinaryReader)(reader)).ReadMinMaxGradient());
					((ParticleSystem.TrailModule*)((nint)(&module)))->widthOverTrail = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
					((ParticleSystem.TrailModule*)((nint)(&module)))->colorOverTrail = (((FastBinaryReader)(reader)).ReadMinMaxGradient());
					return;
				}
				num = 1;
			}
		}

		private unsafe void DeSerializeCustomDataModule(FastBinaryReader reader, ParticleSystem.CustomDataModule module)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((FastBinaryReader)(reader)).ReadBool();
					((ParticleSystem.CustomDataModule*)((nint)(&module)))->enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
					if (!flag)
					{
						return;
					}
					break;
				}
				case 1:
					((ParticleSystemSerializer)(this)).ReadCustomData((FastBinaryReader)(reader), (module), (ParticleSystemCustomData)(0));
					((ParticleSystemSerializer)(this)).ReadCustomData((FastBinaryReader)(reader), (module), (ParticleSystemCustomData)(1));
					return;
				}
				num = 1;
			}
		}

		private unsafe void ReadCustomData(FastBinaryReader reader, ParticleSystem.CustomDataModule module, ParticleSystemCustomData data)
		{
			int num = 3;
			ParticleSystemCustomDataMode particleSystemCustomDataMode = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (particleSystemCustomDataMode == (ParticleSystemCustomDataMode)2)
					{
						num = 0;
						break;
					}
					return;
				default:
					particleSystemCustomDataMode = (ParticleSystemCustomDataMode)((FastBinaryReader)(reader)).ReadByte();
					((ParticleSystem.CustomDataModule*)((nint)(&module)))->SetMode((ParticleSystemCustomData)((int)data), (ParticleSystemCustomDataMode)((int)particleSystemCustomDataMode));
					num = ((particleSystemCustomDataMode != (ParticleSystemCustomDataMode)(1)) ? 5 : 4);
					break;
				case 0:
					((ParticleSystem.CustomDataModule*)((nint)(&module)))->SetColor((ParticleSystemCustomData)((int)data), ((ParticleSystem.MinMaxGradient)(((FastBinaryReader)(reader)).ReadColor())));
					return;
				case 4:
					num3 = ((FastBinaryReader)(reader)).ReadInt();
					((ParticleSystem.CustomDataModule*)((nint)(&module)))->SetVectorComponentCount((ParticleSystemCustomData)((int)data), (num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0061;
				case 2:
					if (num2 >= num3)
					{
						return;
					}
					num = 1;
					break;
				case 1:
					{
						((ParticleSystem.CustomDataModule*)((nint)(&module)))->SetVector((ParticleSystemCustomData)((int)data), (num2), (((FastBinaryReader)(reader)).ReadMinMaxCurve()));
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0061;
					}
					IL_0061:
					num = 2;
					break;
				}
			}
		}

		protected unsafe override void DelayBindReference(ParticleSystem obj, DelayBindReferenceDatas referenceDatas, DeSerializeData data)
		{
			int num = 8;
			List<SubEmitterData> list = default;
			int num2 = default;
			ParticleSystem.ShapeModule shapeModule = default;
			ParticleSystem.SubEmittersModule subEmittersModule = default;
			ParticleSystem particleSystem = default;
			SubEmitterData subEmitterData = default;
			int num3 = default;
			ParticleSystem.CollisionModule collisionModule = default;
			ParticleSystem.LightsModule lightsModule = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					list = ((ParticleSystemSerializer)(this)).GetSubEmitterData((ParticleSystem)(obj));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0213;
				default:
					shapeModule = ((ParticleSystem)(obj)).shape;
					if (((ParticleSystem.ShapeModule*)((nint)(&shapeModule)))->enabled)
					{
						num = 3;
						break;
					}
					goto IL_0164;
				case 5:
					((ParticleSystem.SubEmittersModule*)((nint)(&subEmittersModule)))->AddSubEmitter((ParticleSystem)(particleSystem), (ParticleSystemSubEmitterType)((int)subEmitterData.SubEmitterType), (ParticleSystemSubEmitterProperties)((int)subEmitterData.Properties), (subEmitterData.Probability));
					goto IL_0191;
				case 4:
					if (num3 >= ((ParticleSystem.CollisionModule*)((nint)(&collisionModule)))->planeCount)
					{
						goto IL_00e9;
					}
					num = 6;
					break;
				case 6:
					((ParticleSystem.CollisionModule*)((nint)(&collisionModule)))->SetPlane((num3), (Transform)(((PrefabSerializerDelayBindReference<ParticleSystem>)(this)).DeSerializeNextComponent<Transform>((PrefabSerializerDelayBindReference<ParticleSystem>.DelayBindReferenceDatas)(referenceDatas), (DeSerializeData)(data))));
					num3 += 1;
					goto IL_0207;
				case 1:
					((ParticleSystem.LightsModule*)((nint)(&lightsModule)))->light = (Light)(((PrefabSerializerDelayBindReference<ParticleSystem>)(this)).DeSerializeNextComponent<Light>((PrefabSerializerDelayBindReference<ParticleSystem>.DelayBindReferenceDatas)(referenceDatas), (DeSerializeData)(data)));
					return;
				case 9:
					num = ((num2 >= list.Count) ? 7 : 2);
					break;
				case 7:
					((ParticleSystemSerializer)(this)).RemoveSubEmitterData((ParticleSystem)(obj));
					goto IL_00a9;
				case 0:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0213;
				case 14:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0207;
				case 10:
					lightsModule = ((ParticleSystem)(obj)).lights;
					if (((ParticleSystem.LightsModule*)((nint)(&lightsModule)))->enabled)
					{
						num = 1;
						break;
					}
					return;
				case 12:
					collisionModule = ((ParticleSystem)(obj)).collision;
					if (((ParticleSystem.CollisionModule*)((nint)(&collisionModule)))->enabled)
					{
						num = 14;
						break;
					}
					goto IL_00e9;
				case 3:
					((ParticleSystem.ShapeModule*)((nint)(&shapeModule)))->meshRenderer = (MeshRenderer)(((PrefabSerializerDelayBindReference<ParticleSystem>)(this)).DeSerializeNextComponent<MeshRenderer>((PrefabSerializerDelayBindReference<ParticleSystem>.DelayBindReferenceDatas)(referenceDatas), (DeSerializeData)(data)));
					((ParticleSystem.ShapeModule*)((nint)(&shapeModule)))->skinnedMeshRenderer = (SkinnedMeshRenderer)(((PrefabSerializerDelayBindReference<ParticleSystem>)(this)).DeSerializeNextComponent<SkinnedMeshRenderer>((PrefabSerializerDelayBindReference<ParticleSystem>.DelayBindReferenceDatas)(referenceDatas), (DeSerializeData)(data)));
					((ParticleSystem.ShapeModule*)((nint)(&shapeModule)))->spriteRenderer = (SpriteRenderer)(((PrefabSerializerDelayBindReference<ParticleSystem>)(this)).DeSerializeNextComponent<SpriteRenderer>((PrefabSerializerDelayBindReference<ParticleSystem>.DelayBindReferenceDatas)(referenceDatas), (DeSerializeData)(data)));
					goto IL_0164;
				case 11:
					subEmittersModule = ((ParticleSystem)(obj)).subEmitters;
					if (((ParticleSystem.SubEmittersModule*)((nint)(&subEmittersModule)))->enabled)
					{
						num = 13;
						break;
					}
					goto IL_00a9;
				case 2:
					{
						subEmitterData = list[num2];
						particleSystem = ((PrefabSerializerDelayBindReference<ParticleSystem>)(this)).DeSerializeNextComponent<ParticleSystem>((PrefabSerializerDelayBindReference<ParticleSystem>.DelayBindReferenceDatas)(referenceDatas), (DeSerializeData)(data));
						if ((UnityEngine.Object)(particleSystem) != (UnityEngine.Object)(null))
						{
							num = 5;
							break;
						}
						goto IL_0191;
					}
					IL_0191:
					num = 0;
					break;
					IL_00a9:
					num = 10;
					break;
					IL_0213:
					num = 9;
					break;
					IL_0164:
					num = 12;
					break;
					IL_0207:
					num = 4;
					break;
					IL_00e9:
					num = 11;
					break;
				}
			}
		}

		protected override void OnRelease(UnityEngine.Component component)
		{
			((ParticleSystem)((ParticleSystem)component)).Stop();
		}
	}
}
