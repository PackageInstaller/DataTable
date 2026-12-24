namespace VGame.RenderCore.DynamicSmear
{
	internal sealed class DynamicSmearPass : ScriptableRenderPass, IDisposable
	{
		private struct Clock
		{
			public bool initialized;

			public float lastTime;

			public float nextTime;

			public void Reset()
			{
				initialized = (byte)(0) != 0;
				lastTime = 943836882;
				nextTime = 1913848805;
			}

			public unsafe bool Tick(float now, float interval)
			{
				int num = 2;
				ref Clock reference2 = default;
				ref Clock reference = default;
				float num2 = default;
				while (true)
				{
					ref Clock reference3;
					float num3;
					switch (num)
					{
					case 9:
						if (initialized)
						{
							num = 8;
							break;
						}
						goto IL_0124;
					case 7:
						if (!initialized)
						{
							reference2 = ref this;
							num = 6;
						}
						else
						{
							reference2 = ref this;
							num = 3;
						}
						break;
					case 6:
						reference3 = ref reference2;
						num3 = now + interval;
						goto IL_015d;
					case 5:
						if (now < lastTime)
						{
							num = 1;
							break;
						}
						goto IL_012f;
					case 4:
						return (byte)(0) != 0;
					case 3:
						reference3 = ref reference2;
						num3 = nextTime + (Mathf.Floor((ExprUtility.Divide((ExprUtility.Subtract((now), (nextTime)) + -1114971619), (interval)))) + 1908845755) * interval;
						goto IL_015d;
					case 8:
						if (now + -1114971619 < nextTime)
						{
							num = 4;
							break;
						}
						goto IL_0124;
					default:
						interval = Mathf.Max((-690702318), (interval));
						if (initialized)
						{
							num = 5;
							break;
						}
						goto IL_012f;
					case 1:
						((DynamicSmearPass.Clock*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Reset();
						goto IL_012f;
					case 0:
						{
							reference.nextTime = num2;
							lastTime = now;
							initialized = (byte)(1) != 0;
							return (byte)(1) != 0;
						}
						IL_0124:
						num = 7;
						break;
						IL_012f:
						num = 9;
						break;
						IL_015d:
						num2 = num3;
						reference = ref reference3;
						num = 0;
						break;
					}
				}
			}
		}

		private sealed class Group : IDisposable
		{
			public DynamicSmearRuntime runtime;

			public DynamicSmearProfile profile;

			public int historyRevision;

			public int revision;

			public bool seen;

			public bool tick;

			public Clock clock;

			public Field temporary;

			public Field delayed;

			public readonly MaterialPropertyBlock block = new MaterialPropertyBlock();

			public void Capture(Field current)
			{
				int num = 1;
				MaterialPropertyBlock materialPropertyBlock3 = default;
				int num4 = default;
				MaterialPropertyBlock materialPropertyBlock5 = default;
				int num6 = default;
				MaterialPropertyBlock materialPropertyBlock6 = default;
				int num7 = default;
				Texture texture2 = default;
				MaterialPropertyBlock materialPropertyBlock = default;
				int num2 = default;
				Texture texture = default;
				while (true)
				{
					MaterialPropertyBlock materialPropertyBlock2;
					int num3;
					object obj;
					MaterialPropertyBlock materialPropertyBlock4;
					int num5;
					object obj2;
					switch (num)
					{
					case 4:
						materialPropertyBlock2 = materialPropertyBlock3;
						num3 = num4;
						obj = delayed.motion;
						goto IL_0162;
					case 7:
						materialPropertyBlock4 = materialPropertyBlock5;
						num5 = num6;
						obj2 = Texture2D.blackTexture;
						goto IL_0190;
					case 6:
						materialPropertyBlock4 = materialPropertyBlock5;
						num5 = num6;
						obj2 = delayed.identity;
						goto IL_0190;
					case 2:
					{
						delayed = temporary;
						temporary = current;
						current.users += ExprUtility.Xor((-2097817526), (-2097817525));
						MaterialPropertyBlock materialPropertyBlock8 = block;
						int delayedId = DynamicSmearPass.delayedId;
						if (delayed == null)
						{
							num4 = delayedId;
							materialPropertyBlock3 = materialPropertyBlock8;
							num = 0;
						}
						else
						{
							num4 = delayedId;
							materialPropertyBlock3 = materialPropertyBlock8;
							num = 4;
						}
						break;
					}
					case 5:
					{
						((MaterialPropertyBlock)(materialPropertyBlock6)).SetTexture((num7), (Texture)(texture2));
						MaterialPropertyBlock materialPropertyBlock7 = block;
						int delayedIdentityId = DynamicSmearPass.delayedIdentityId;
						if (delayed == null)
						{
							num6 = delayedIdentityId;
							materialPropertyBlock5 = materialPropertyBlock7;
							num = 7;
						}
						else
						{
							num6 = delayedIdentityId;
							materialPropertyBlock5 = materialPropertyBlock7;
							num = 6;
						}
						break;
					}
					default:
						if (delayed != null)
						{
							num = 3;
							break;
						}
						goto IL_00fc;
					case 3:
					{
						Field field = delayed;
						field.users = ExprUtility.Subtract((field.users), (1));
						goto IL_00fc;
					}
					case 0:
						materialPropertyBlock2 = materialPropertyBlock3;
						num3 = num4;
						obj = Texture2D.blackTexture;
						goto IL_0162;
					case 8:
						{
							((MaterialPropertyBlock)(materialPropertyBlock)).SetTexture((num2), (Texture)(texture));
							return;
						}
						IL_00fc:
						num = 2;
						break;
						IL_0190:
						texture = (Texture)obj2;
						num2 = num5;
						materialPropertyBlock = materialPropertyBlock4;
						num = 8;
						break;
						IL_0162:
						texture2 = (Texture)obj;
						num7 = num3;
						materialPropertyBlock6 = materialPropertyBlock2;
						num = 5;
						break;
					}
				}
			}

			public unsafe void Dispose()
			{
								goto __obf_state_98_default;
				__obf_state_98_default:
					if (temporary != null)
					{
						goto __obf_state_98_3;
					}
					goto IL_0077;
				__obf_state_98_2:
					if (delayed != null)
					{
						goto __obf_state_98_4;
					}
					goto IL_006f;
				__obf_state_98_3:
					{
						Field field2 = temporary;
						field2.users = ExprUtility.Subtract((field2.users), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_0077;
					}
				__obf_state_98_4:
					{
						Field field = delayed;
						field.users = ExprUtility.Subtract((field.users), (1));
						goto IL_006f;
					}
				__obf_state_98_0:
					{
						temporary = (delayed = null);
						((DynamicSmearPass.Clock*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref clock)))->Reset();
						return;
					}
				IL_0077:
					goto __obf_state_98_2;
				IL_006f:
					goto __obf_state_98_0;


			}
		}

		private sealed class Field : IDisposable
		{
			public readonly RenderTexture motion;

			public readonly RenderTexture identity;

			public readonly RenderTargetIdentifier[] targets;

			public int users;

			public Field(int width, int height)
			{
				int num = 3;
				Field field3 = default;
				object obj3 = default;
				int num6 = default;
				int num8 = default;
				Field field = default;
				object obj = default;
				int num2 = default;
				int num3 = default;
				int num4 = default;
				while (true)
				{
					Field field2;
					object obj2;
					int num5;
					int num7;
					int num9;
					switch (num)
					{
					case 2:
						field2 = field3;
						obj2 = obj3;
						num5 = num6;
						num7 = num8;
						num9 = 13;
						goto IL_009b;
					case 1:
						field2 = field3;
						obj2 = obj3;
						num5 = num6;
						num7 = num8;
						num9 = 2;
						goto IL_009b;
					case 0:
						{
							field.identity = DynamicSmearPass.Make((string)(obj), (num2), (num3), (RenderTextureFormat)(num4));
							RenderTargetIdentifier[] array = new RenderTargetIdentifier[2];
							array[0] = (Texture)(motion);
							array[1] = (Texture)(identity);
							targets = array;
							return;
						}
						IL_009b:
						num4 = num9;
						num3 = num7;
						num2 = num5;
						obj = obj2;
						field = field2;
						num = 0;
						continue;
					}
					base..ctor();
					motion = DynamicSmearPass.Make((string)("DynamicSmear Motion"), (width), (height), (RenderTextureFormat)(2));
					if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)(13)))
					{
						num8 = height;
						num6 = width;
						obj3 = "DynamicSmear Identity";
						field3 = this;
						num = 1;
					}
					else
					{
						num8 = height;
						num6 = width;
						obj3 = "DynamicSmear Identity";
						field3 = this;
						num = 2;
					}
				}
			}

			public void Dispose()
			{
				DynamicSmearPass.Release((RenderTexture)(motion));
				DynamicSmearPass.Release((RenderTexture)(identity));
			}
		}

		private sealed class CameraState : IDisposable
		{
			public readonly List<Group> groups = new List<Group>();

			private readonly List<Field> fields = new List<Field>();

			public RenderTexture depth;

			public int width;

			public int height;

			public int fullWidth;

			public int fullHeight;

			public int frame = -1;

			private float realtime;

			private Matrix4x4 projection;

			private Vector3 position;

			private Quaternion rotation;

			public unsafe void Ensure(int w, int h, in RenderTextureDescriptor descriptor)
			{
								goto __obf_state_99_default;
				__obf_state_99_0:
					if (fullWidth == ((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->width)
					{
						goto __obf_state_99_1;
					}
					goto IL_0083;
				__obf_state_99_1:
					if (fullHeight == ((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->height)
					{
						return;
					}
					goto IL_0083;
				__obf_state_99_4:
					if (height == h)
					{
						goto __obf_state_99_0;
					}
					goto IL_0083;
				__obf_state_99_default:
					if (width == w)
					{
						goto __obf_state_99_4;
					}
					goto IL_0083;
				__obf_state_99_2:
					{
						((DynamicSmearPass.CameraState)(this)).Dispose();
						width = w;
						height = h;
						fullWidth = ((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->width;
						fullHeight = ((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->height;
						RenderTexture renderTexture = new RenderTexture(w, h, 24, (RenderTextureFormat)ExprUtility.Xor((-2097817526), (-2097817525)));
						((UnityEngine.Object)(renderTexture)).name = (string)("DynamicSmear Depth");
						((UnityEngine.Object)(renderTexture)).hideFlags = (HideFlags)(ExprUtility.Xor((331571430), (331571419)));
						depth = renderTexture;
						((RenderTexture)(depth)).Create();
						return;
					}
				IL_0083:
					goto __obf_state_99_2;


			}

			public unsafe Field Draw(ScriptableRenderContext context, CommandBuffer cmd, ref RenderingData renderingData)
			{
				Field field;
				int num;
				switch (0)
				{
				default:
					{
						field = null;
						List<Field>.Enumerator enumerator = fields.GetEnumerator();
						try
						{
							Field current = default;
							while (true)
							{
								IL_0052:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_0034;
									case 1:
										field = current;
										goto end_IL_0034;
									}
									current = enumerator.Current;
									if (current.users == 0)
									{
										num = 1;
										continue;
									}
									goto IL_0052;
									continue;
									end_IL_0034:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						if (field == null)
						{
							num = 1;
							goto IL_00c0;
						}
						goto IL_00d1;
					}
					IL_00d1:
					num = 0;
					goto IL_00c0;
					IL_00c0:
					switch (num)
					{
					case 0:
					{
						((CommandBuffer)(cmd)).SetGlobalVector((fieldSizeId), (new Vector4(width, height, ExprUtility.Divide((1908845755), (width)), ExprUtility.Divide((1908845755), (height)))));
						((CommandBuffer)(cmd)).SetRenderTarget((field.targets), ((Texture)(depth)));
						((CommandBuffer)(cmd)).SetViewport((new Rect(1913848805, 1913848805, width, height)));
						((CommandBuffer)(cmd)).ClearRenderTarget((((byte)(1))) != 0, (((byte)(1))) != 0, (Color.clear));
						((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(cmd));
						((CommandBuffer)(cmd)).Clear();
						DrawingSettings drawingSettings = RenderingUtils.CreateDrawingSettings((motionDataTag), ref renderingData, (SortingCriteria)(0x7D30D9B4 ^ 2100353423));
						((DrawingSettings*)((nint)(&drawingSettings)))->enableDynamicBatching = (((byte)(0))) != 0;
						FilteringSettings filteringSettings = new FilteringSettings(RenderQueueRange.all, -1, (uint)-2147483648, 0);
						((ScriptableRenderContext*)((nint)(&context)))->DrawRenderers((renderingData.cullResults), ref *(DrawingSettings*)((UIntPtr)(&drawingSettings)), ref *(FilteringSettings*)((UIntPtr)(&filteringSettings)));
						return field;
					}
					}
					field = new Field(width, height);
					fields.Add(field);
					goto IL_00d1;
				}
			}

			public void Trim()
			{
				int num = 0;
				bool flag = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						flag = (byte)(0) != 0;
						num2 = fields.Count - (1);
						goto IL_00ef;
					case 1:
						num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_00ef;
					case 3:
						((DynamicSmearPass.Field)(fields[num2])).Dispose();
						fields.RemoveAt(num2);
						goto IL_00c0;
					case 5:
						if (fields[num2].users == 0)
						{
							num = ((!flag) ? 4 : 3);
							break;
						}
						goto IL_00c0;
					case 2:
						if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 5;
							break;
						}
						return;
					case 4:
						{
							flag = (byte)(1) != 0;
							goto IL_00c0;
						}
						IL_00c0:
						num = 1;
						break;
						IL_00ef:
						num = 2;
						break;
					}
				}
			}

			public unsafe bool Jumped(Camera camera)
			{
				int num = 4;
				Transform transform = default;
				Matrix4x4 matrix4x = default;
				float num3 = default;
				bool flag3 = default;
				int num6 = default;
				int num4 = default;
				int num2 = default;
				while (true)
				{
					int num7;
					int num5;
					bool flag;
					switch (num)
					{
					case 1:
					{
						Vector3 vector = (position) - (((Transform)(transform)).position);
						if (!(((Vector3*)((nint)(&vector)))->sqrMagnitude > -1569235081))
						{
							num = 5;
							break;
						}
						goto IL_019a;
					}
					case 7:
						num7 = 1;
						goto IL_0282;
					case 11:
						num5 = 1;
						goto IL_0274;
					default:
						transform = ((UnityEngine.Component)(camera)).transform;
						matrix4x = ((Camera)(camera)).nonJitteredProjectionMatrix;
						num3 = Time.realtimeSinceStartup;
						num = ((!Application.isPlaying) ? 6 : 3);
						break;
					case 0:
						num5 = ((((matrix4x.m33 == projection.m33) ? 1 : 0) == 0) ? 1 : 0);
						goto IL_0274;
					case 8:
						if (!(Mathf.Abs((matrix4x.m11 - projection.m11)) > Mathf.Abs((projection.m11)) * -950000248))
						{
							num = 0;
							break;
						}
						goto IL_0040;
					case 3:
						flag = Time.frameCount - frame > (1);
						goto IL_0266;
					case 5:
						num7 = ((Quaternion.Angle((rotation), (((Transform)(transform)).rotation)) > -954085569) ? 1 : 0);
						goto IL_0282;
					case 10:
						flag3 = (byte)num6 != 0;
						if (!(Mathf.Abs((matrix4x.m00 - projection.m00)) > ExprUtility.Multiply((Mathf.Abs((projection.m00))), (-950000248))))
						{
							num = 8;
							break;
						}
						goto IL_0040;
					case 2:
					{
						bool flag2 = (byte)num4 != 0;
						if (!((frame < 0) | flag3 | flag2))
						{
							num = 1;
							break;
						}
						goto IL_019a;
					}
					case 6:
						flag = num3 - realtime > 645235676;
						goto IL_0266;
					case 9:
						{
							int result = num2;
							frame = Time.frameCount;
							realtime = num3;
							projection = matrix4x;
							position = ((Transform)(transform)).position;
							rotation = ((Transform)(transform)).rotation;
							return (byte)result != 0;
						}
						IL_0274:
						num4 = num5;
						num = 2;
						break;
						IL_0266:
						num6 = (flag ? 1 : 0);
						num = 10;
						break;
						IL_0282:
						num2 = num7;
						num = 9;
						break;
						IL_0040:
						num = 11;
						break;
						IL_019a:
						num = 7;
						break;
					}
				}
			}

			public bool Dead(Camera camera)
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 1:
						return Time.realtimeSinceStartup - realtime > -1492999995;
					case 0:
						num = ((!Application.isPlaying) ? 1 : 3);
						break;
					case 3:
						return Time.frameCount - frame > ExprUtility.Add((-171522565), (171522685));
					default:
						num = ((!(UnityEngine.Object)(camera) == (UnityEngine.Object)(null)) ? 0 : 2);
						break;
					case 2:
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
				}
			}

			public void Dispose()
			{
				switch (0)
				{
				}
				List<Group>.Enumerator enumerator = groups.GetEnumerator();
				try
				{
					while (true)
					{
						IL_005b:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_002e;
							}
							((DynamicSmearPass.Group)(enumerator.Current)).Dispose();
							goto IL_005b;
							continue;
							end_IL_002e:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				switch (0)
				{
				}
				groups.Clear();
				List<Field>.Enumerator enumerator2 = fields.GetEnumerator();
				try
				{
					while (true)
					{
						IL_00ff:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator2.MoveNext())
								{
									goto end_IL_00d1;
								}
								num = 1;
								continue;
							}
							((DynamicSmearPass.Field)(enumerator2.Current)).Dispose();
							goto IL_00ff;
							continue;
							end_IL_00d1:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				switch (0)
				{
				}
				fields.Clear();
				DynamicSmearPass.Release((RenderTexture)(depth));
				depth = null;
				width = (height = (fullWidth = (fullHeight = 0)));
				frame = -1;
			}
		}

		private readonly Dictionary<Camera, CameraState> cameras = new Dictionary<Camera, CameraState>();

		private readonly List<Camera> dead = new List<Camera>();

		private readonly Material material;

		private readonly ProfilingSampler sampler = new ProfilingSampler("DynamicSmear.Composite");

		private static readonly int currentId = Shader.PropertyToID((string)("_FieldCurrent"));

		private static readonly int identityId = Shader.PropertyToID((string)("_FieldIdentity"));

		private static readonly int velocityXId = Shader.PropertyToID((string)("_FieldVelocityX"));

		private static readonly int velocityYId = Shader.PropertyToID((string)("_FieldVelocityY"));

		private static readonly int outputSizeId = Shader.PropertyToID((string)("_FieldOutputSize"));

		private static readonly int lineColorId = Shader.PropertyToID((string)("_FieldLineColor"));

		private static readonly int paramsId = Shader.PropertyToID((string)("_FieldParams"));

		private static readonly int colorId = Shader.PropertyToID((string)("_FieldColor"));

		private static readonly int noiseId = Shader.PropertyToID((string)("_FieldNoise"));

		private static readonly int denseId = Shader.PropertyToID((string)("_FieldDense"));

		private static readonly int actorId = Shader.PropertyToID((string)("_FieldActor"));

		private static readonly int delayedId = Shader.PropertyToID((string)("_FieldDelayed"));

		private static readonly int delayedIdentityId = Shader.PropertyToID((string)("_FieldDelayedIdentity"));

		private static readonly int fieldSizeId = Shader.PropertyToID((string)("_SmearFieldSize"));

		private static readonly ShaderTagId motionDataTag = new ShaderTagId("DynamicSmearData");

		private bool highQuality;

		private static RenderTexture Make(string name, int width, int height, RenderTextureFormat format)
		{
			RenderTexture renderTexture = new RenderTexture(width, height, 0, format, (RenderTextureReadWrite)(1));
			((UnityEngine.Object)(renderTexture)).name = (string)(name);
			((Texture)(renderTexture)).filterMode = (FilterMode)(ExprUtility.Multiply((-1691519837), (0)));
			((Texture)(renderTexture)).wrapMode = (TextureWrapMode)(ExprUtility.Xor((-2097817526), (-2097817525)));
			((UnityEngine.Object)(renderTexture)).hideFlags = (HideFlags)(ExprUtility.Xor((331571430), (331571419)));
			((RenderTexture)(renderTexture)).Create();
			return renderTexture;
		}

		private static void Release(RenderTexture rt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					CoreUtils.Destroy((UnityEngine.Object)(rt));
					return;
				}
				if ((UnityEngine.Object)(rt) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public DynamicSmearPass(Shader shader)
		{
			material = CoreUtils.CreateEngineMaterial((Shader)(shader));
			((ScriptableRenderPass)(this)).renderPassEvent = (RenderPassEvent)(ExprUtility.Multiply((-203015299), (1827092031)));
		}

		public void Setup(bool sceneColor, bool highQuality)
		{
			int num = 1;
			DynamicSmearPass dynamicSmearPass3 = default;
			DynamicSmearPass dynamicSmearPass = default;
			int num2 = default;
			while (true)
			{
				DynamicSmearPass dynamicSmearPass2;
				int num3;
				switch (num)
				{
				case 4:
					if (!sceneColor)
					{
						dynamicSmearPass3 = this;
						num = 0;
					}
					else
					{
						dynamicSmearPass3 = this;
						num = 2;
					}
					break;
				default:
					if (this.highQuality != highQuality)
					{
						num = 3;
						break;
					}
					goto IL_003f;
				case 2:
					dynamicSmearPass2 = dynamicSmearPass3;
					num3 = 5;
					goto IL_009c;
				case 3:
					this.highQuality = highQuality;
					CoreUtils.SetKeyword((Material)(material), (string)("_SMEAR_HIGH"), ((highQuality ? ((byte)1) : ((byte)0))) != 0);
					goto IL_003f;
				case 0:
					dynamicSmearPass2 = dynamicSmearPass3;
					num3 = 1;
					goto IL_009c;
				case 5:
					{
						((ScriptableRenderPass)(dynamicSmearPass)).ConfigureInput((ScriptableRenderPassInput)(num2));
						return;
					}
					IL_009c:
					num2 = num3;
					dynamicSmearPass = dynamicSmearPass2;
					num = 5;
					break;
					IL_003f:
					num = 4;
					break;
				}
			}
		}

		private unsafe void Gather(CameraState state, bool reset, int cullingMask)
		{
			switch (0)
			{
			default:
			{
				List<Group>.Enumerator enumerator = state.groups.GetEnumerator();
				try
				{
					while (true)
					{
						IL_004c:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_0032;
							}
							enumerator.Current.seen = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							goto IL_004c;
							continue;
							end_IL_0032:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				switch (0)
				{
				default:
				{
					List<DynamicSmearRuntime>.Enumerator enumerator2 = DynamicSmearRuntime.Active.GetEnumerator();
					int num;
					try
					{
						Group obj = default;
						DynamicSmearProfile dynamicSmearProfile = default;
						DynamicSmearRuntime current = default;
						bool flag = default;
						int num5 = default;
						Group current2 = default;
						int num3 = default;
						while (true)
						{
							IL_029e:
							num = 12;
							while (true)
							{
								int num4;
								int num2;
								switch (num)
								{
								case 6:
									obj.profile = dynamicSmearProfile;
									obj.revision = dynamicSmearProfile.editRevision;
									DynamicSmearPass.Configure((DynamicSmearPass.Group)(obj));
									goto IL_03f9;
								case 5:
									num4 = ((((obj.historyRevision == ((DynamicSmearRuntime)(current)).HistoryRevision) ? 1 : 0) == 0) ? 1 : 0);
									goto IL_04db;
								case 9:
									flag = (byte)num5 != 0;
									num = (reset ? 4 : 5);
									continue;
								case 3:
									obj.historyRevision = ((DynamicSmearRuntime)(current)).HistoryRevision;
									obj.tick = ((DynamicSmearPass.Clock*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.clock)))->Tick((((DynamicSmearRuntime)(current)).TimeSeconds), (ExprUtility.Multiply((dynamicSmearProfile.stroke.intervalMilliseconds), (269102542))));
									obj.seen = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									break;
								default:
									obj = new Group
									{
										runtime = current,
										profile = dynamicSmearProfile,
										revision = dynamicSmearProfile.editRevision
									};
									DynamicSmearPass.Configure((DynamicSmearPass.Group)(obj));
									state.groups.Add(obj);
									goto IL_04c1;
								case 12:
									if (!enumerator2.MoveNext())
									{
										goto end_IL_0210;
									}
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 2:
											break;
										default:
											goto IL_0126;
										case 0:
											goto end_IL_00e2;
										}
										if (!((DynamicSmearRuntime)(current)).IsVisible(((highQuality ? ((byte)1) : ((byte)0))) != 0))
										{
											goto end_IL_0212;
										}
										num = 0;
										continue;
										IL_0126:
										current = enumerator2.Current;
										if (ExprUtility.And((cullingMask), (((DynamicSmearRuntime)(current)).Layers)) == 0)
										{
											goto end_IL_0212;
										}
										num = 2;
										continue;
										end_IL_00e2:
										break;
									}
									dynamicSmearProfile = ((DynamicSmearRuntime)(current)).Profile;
									obj = null;
									enumerator = state.groups.GetEnumerator();
									try
									{
										while (true)
										{
											IL_01c2:
											num = 0;
											while (true)
											{
												switch (num)
												{
												case 1:
													obj = current2;
													goto end_IL_0179;
												case 0:
													if (enumerator.MoveNext())
													{
														num = 2;
														continue;
													}
													goto end_IL_0179;
												}
												current2 = enumerator.Current;
												if (current2.runtime == current)
												{
													num = 1;
													continue;
												}
												goto IL_01c2;
												continue;
												end_IL_0179:
												break;
											}
											break;
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									if (obj == null)
									{
										num = 2;
										continue;
									}
									goto IL_04c1;
								case 4:
									num4 = 1;
									goto IL_04db;
								case 10:
									num = ((UnityEngine.Object)(obj.profile) != (UnityEngine.Object)(dynamicSmearProfile) ? 8 : 0);
									continue;
								case 1:
									if (((DynamicSmearRuntime)(current)).TimeSeconds < obj.clock.lastTime)
									{
										goto IL_02ce;
									}
									goto IL_038b;
								case 8:
									num2 = ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_04cd;
								case 11:
									((DynamicSmearPass.Group)(obj)).Dispose();
									((MaterialPropertyBlock)(obj.block)).SetFloat((actorId), (((DynamicSmearRuntime)(current)).ActorSlot * 17));
									goto IL_038b;
								case 7:
									if (((uint)num3 | (flag ? 1u : 0u)) == 0)
									{
										num = 1;
										continue;
									}
									goto IL_02ce;
								case 0:
									{
										num2 = ((((obj.revision == dynamicSmearProfile.editRevision) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
										goto IL_04cd;
									}
									IL_04db:
									num3 = num4;
									num = 7;
									continue;
									IL_04cd:
									num5 = num2;
									num = 9;
									continue;
									IL_02ce:
									num = 11;
									continue;
									IL_038b:
									if (flag)
									{
										num = 6;
										continue;
									}
									goto IL_03f9;
									IL_04c1:
									num = 10;
									continue;
									IL_03f9:
									num = 3;
									continue;
									end_IL_0212:
									break;
								}
								goto IL_029e;
								continue;
								end_IL_0210:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					num = 0;
					int num6 = default;
					bool flag2 = default;
					while (true)
					{
						switch (num)
						{
						case 4:
							if (num6 < ExprUtility.Multiply((-1691519837), (0)))
							{
								if (!flag2)
								{
									return;
								}
								num = 1;
							}
							else
							{
								num = 3;
							}
							continue;
						case 3:
							if (!state.groups[num6].seen)
							{
								num = 5;
								continue;
							}
							break;
						case 1:
							((DynamicSmearPass.CameraState)(state)).Trim();
							return;
						case 5:
							((DynamicSmearPass.Group)(state.groups[num6])).Dispose();
							state.groups.RemoveAt(num6);
							flag2 = (byte)(1) != 0;
							break;
						case 2:
							num6 -= 1;
							goto IL_0619;
						default:
							{
								flag2 = (byte)(0) != 0;
								num6 = ExprUtility.Subtract((state.groups.Count), (1));
								goto IL_0619;
							}
							IL_0619:
							num = 4;
							continue;
						}
						num = 2;
					}
				}
				}
			}
			}
		}

		private static void Configure(Group group)
		{
			int num = 7;
			MaterialPropertyBlock materialPropertyBlock10 = default;
			MaterialPropertyBlock materialPropertyBlock9 = default;
			int num7 = default;
			DynamicSmearStrokeSettings stroke = default;
			MaterialPropertyBlock materialPropertyBlock22 = default;
			MaterialPropertyBlock materialPropertyBlock21 = default;
			int num14 = default;
			Color color2 = default;
			bool flag2 = default;
			int num4 = default;
			MaterialPropertyBlock materialPropertyBlock5 = default;
			MaterialPropertyBlock materialPropertyBlock3 = default;
			MaterialPropertyBlock materialPropertyBlock16 = default;
			MaterialPropertyBlock materialPropertyBlock18 = default;
			int num11 = default;
			MaterialPropertyBlock materialPropertyBlock20 = default;
			int num13 = default;
			MaterialPropertyBlock materialPropertyBlock13 = default;
			MaterialPropertyBlock materialPropertyBlock11 = default;
			int num8 = default;
			Texture2D texture2D2 = default;
			MaterialPropertyBlock materialPropertyBlock7 = default;
			MaterialPropertyBlock materialPropertyBlock8 = default;
			int num5 = default;
			Vector4 vector2 = default;
			bool flag = default;
			MaterialPropertyBlock materialPropertyBlock = default;
			int num2 = default;
			Texture2D texture2D = default;
			while (true)
			{
				MaterialPropertyBlock materialPropertyBlock14;
				MaterialPropertyBlock materialPropertyBlock12;
				int num9;
				Texture2D texture2D3;
				MaterialPropertyBlock materialPropertyBlock15;
				MaterialPropertyBlock materialPropertyBlock17;
				int num10;
				Color color;
				MaterialPropertyBlock materialPropertyBlock24;
				int num16;
				Texture2D texture2D4;
				MaterialPropertyBlock materialPropertyBlock2;
				MaterialPropertyBlock materialPropertyBlock4;
				int num3;
				Vector4 vector;
				switch (num)
				{
				case 1:
					materialPropertyBlock14 = materialPropertyBlock10;
					materialPropertyBlock12 = materialPropertyBlock9;
					num9 = num7;
					texture2D3 = stroke.noiseLine;
					goto IL_02b4;
				case 5:
				{
					MaterialPropertyBlock materialPropertyBlock23 = materialPropertyBlock22;
					((MaterialPropertyBlock)(materialPropertyBlock21)).SetColor((num14), (color2));
					((MaterialPropertyBlock)(materialPropertyBlock23)).SetVector((paramsId), (new Vector4(stroke.sensitivity / -1327110102, 479382049 / stroke.fullness, 1904539547 / stroke.colorCoverage, ExprUtility.Divide((1908845755), (1908845755 + ExprUtility.Multiply((stroke.expansionPercent), (755033775)))))));
					int num15 = colorId;
					if (!flag2)
					{
						num4 = num15;
						materialPropertyBlock5 = materialPropertyBlock23;
						materialPropertyBlock3 = materialPropertyBlock23;
						num = 2;
					}
					else
					{
						num4 = num15;
						materialPropertyBlock5 = materialPropertyBlock23;
						materialPropertyBlock3 = materialPropertyBlock23;
						num = 3;
					}
					continue;
				}
				case 11:
					materialPropertyBlock15 = materialPropertyBlock16;
					materialPropertyBlock17 = materialPropertyBlock18;
					num10 = num11;
					color = Color.clear;
					goto IL_024a;
				case 0:
					materialPropertyBlock24 = materialPropertyBlock20;
					num16 = num13;
					texture2D4 = stroke.noiseColor;
					goto IL_02e5;
				case 2:
					materialPropertyBlock2 = materialPropertyBlock3;
					materialPropertyBlock4 = materialPropertyBlock5;
					num3 = num4;
					vector = Vector4.zero;
					goto IL_027f;
				case 9:
					materialPropertyBlock24 = materialPropertyBlock20;
					num16 = num13;
					texture2D4 = Texture2D.whiteTexture;
					goto IL_02e5;
				case 4:
					materialPropertyBlock15 = materialPropertyBlock16;
					materialPropertyBlock17 = materialPropertyBlock18;
					num10 = num11;
					color = stroke.lineColor;
					goto IL_024a;
				case 10:
				{
					MaterialPropertyBlock materialPropertyBlock19 = materialPropertyBlock13;
					((MaterialPropertyBlock)(materialPropertyBlock11)).SetTexture((num8), (Texture)(texture2D2));
					int num12 = denseId;
					if (!flag2)
					{
						num13 = num12;
						materialPropertyBlock20 = materialPropertyBlock19;
						num = 9;
					}
					else
					{
						num13 = num12;
						materialPropertyBlock20 = materialPropertyBlock19;
						num = 0;
					}
					continue;
				}
				case 8:
					materialPropertyBlock14 = materialPropertyBlock10;
					materialPropertyBlock12 = materialPropertyBlock9;
					num9 = num7;
					texture2D3 = Texture2D.whiteTexture;
					goto IL_02b4;
				case 12:
				{
					MaterialPropertyBlock materialPropertyBlock6 = materialPropertyBlock7;
					((MaterialPropertyBlock)(materialPropertyBlock8)).SetVector((num5), (vector2));
					int num6 = noiseId;
					if (!flag)
					{
						num7 = num6;
						materialPropertyBlock9 = materialPropertyBlock6;
						materialPropertyBlock10 = materialPropertyBlock6;
						num = 8;
					}
					else
					{
						num7 = num6;
						materialPropertyBlock9 = materialPropertyBlock6;
						materialPropertyBlock10 = materialPropertyBlock6;
						num = 1;
					}
					continue;
				}
				case 3:
					materialPropertyBlock2 = materialPropertyBlock3;
					materialPropertyBlock4 = materialPropertyBlock5;
					num3 = num4;
					vector = new Vector4(ExprUtility.Multiply((645235676), (stroke.colorStrength)), -2021744766 * stroke.colorLength, ExprUtility.Multiply((-1446002369), (stroke.colorStrength)), 1547964127 * stroke.colorLength);
					goto IL_027f;
				case 6:
					{
						((MaterialPropertyBlock)(materialPropertyBlock)).SetTexture((num2), (Texture)(texture2D));
						return;
					}
					IL_02b4:
					texture2D2 = texture2D3;
					num8 = num9;
					materialPropertyBlock11 = materialPropertyBlock12;
					materialPropertyBlock13 = materialPropertyBlock14;
					num = 10;
					continue;
					IL_024a:
					color2 = color;
					num14 = num10;
					materialPropertyBlock21 = materialPropertyBlock17;
					materialPropertyBlock22 = materialPropertyBlock15;
					num = 5;
					continue;
					IL_027f:
					vector2 = vector;
					num5 = num3;
					materialPropertyBlock8 = materialPropertyBlock4;
					materialPropertyBlock7 = materialPropertyBlock2;
					num = 12;
					continue;
					IL_02e5:
					texture2D = texture2D4;
					num2 = num16;
					materialPropertyBlock = materialPropertyBlock24;
					num = 6;
					continue;
				}
				stroke = group.profile.stroke;
				MaterialPropertyBlock block = group.block;
				flag = ((DynamicSmearStrokeSettings)(stroke)).LineOn;
				flag2 = ((DynamicSmearStrokeSettings)(stroke)).ColorOn;
				int num17 = lineColorId;
				if (!flag)
				{
					num11 = num17;
					materialPropertyBlock18 = block;
					materialPropertyBlock16 = block;
					num = 11;
				}
				else
				{
					num11 = num17;
					materialPropertyBlock18 = block;
					materialPropertyBlock16 = block;
					num = 4;
				}
			}
		}

		public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			int num = 5;
			float num5 = default;
			float num7 = default;
			Camera camera = default;
			CameraState value = default;
			RenderTextureDescriptor cameraTargetDescriptor = default;
			float num3 = default;
			float num4 = default;
			Group current = default;
			KeyValuePair<Camera, CameraState> current3 = default;
			while (true)
			{
				float num6;
				float num8;
				switch (num)
				{
				case 2:
					num5 = ((!Application.isMobilePlatform) ? 1908845755 : 1671585825);
					num = 3;
					break;
				case 4:
					num6 = num7;
					num8 = 1671585825;
					goto IL_00f6;
				case 3:
				{
					float num9 = num5;
					if (!highQuality)
					{
						num7 = num9;
						num = 4;
					}
					else
					{
						num7 = num9;
						num = 6;
					}
					break;
				}
				case 1:
					cameras.Add(camera, value = new CameraState());
					goto IL_00b7;
				default:
					camera = renderingData.cameraData.camera;
					cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
					if (!cameras.TryGetValue(camera, out value))
					{
						num = 1;
						break;
					}
					goto IL_00b7;
				case 6:
					num6 = num7;
					num8 = 1908845755;
					goto IL_00f6;
				case 0:
					{
						float num2 = ExprUtility.Multiply((num3), (num4));
						((DynamicSmearPass.CameraState)(value)).Ensure((Mathf.Max((ExprUtility.Xor((-2097817526), (-2097817525))), (Mathf.CeilToInt((ExprUtility.Multiply((((RenderTextureDescriptor*)((nint)(&cameraTargetDescriptor)))->width), (num2))))))), (Mathf.Max((1), (Mathf.CeilToInt(((float)((RenderTextureDescriptor*)((nint)(&cameraTargetDescriptor)))->height * num2))))), in *(RenderTextureDescriptor*)((UIntPtr)(&cameraTargetDescriptor)));
						((DynamicSmearPass)(this)).Gather((DynamicSmearPass.CameraState)(value), ((((DynamicSmearPass.CameraState)(value)).Jumped((Camera)(camera)) ? ((byte)1) : ((byte)0))) != 0, (((Camera)(camera)).cullingMask));
						ScriptableRenderer renderer = renderingData.cameraData.renderer;
						CommandBuffer commandBuffer = CommandBufferPool.Get();
						ProfilingScope profilingScope = new ProfilingScope(commandBuffer, sampler);
						try
						{
							switch (0)
							{
							default:
							{
								Field field = ((DynamicSmearPass.CameraState)(value)).Draw((context), (CommandBuffer)(commandBuffer), ref renderingData);
								List<Group>.Enumerator enumerator = value.groups.GetEnumerator();
								try
								{
									while (true)
									{
										IL_026c:
										num = 2;
										while (true)
										{
											switch (num)
											{
											default:
												current = enumerator.Current;
												if (current.tick)
												{
													num = 0;
													continue;
												}
												break;
											case 0:
												((DynamicSmearPass.Group)(current)).Capture((DynamicSmearPass.Field)(field));
												break;
											case 2:
												if (enumerator.MoveNext())
												{
													num = 1;
													continue;
												}
												goto end_IL_021f;
											}
											goto IL_026c;
											continue;
											end_IL_021f:
											break;
										}
										break;
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								switch (0)
								{
								default:
								{
									((CommandBuffer)(commandBuffer)).SetGlobalTexture((currentId), ((Texture)(field.motion)));
									((CommandBuffer)(commandBuffer)).SetGlobalTexture((identityId), ((Texture)(field.identity)));
									Matrix4x4 matrix4x = ((CameraData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderingData.cameraData)))->GetViewMatrix((0));
									((CommandBuffer)(commandBuffer)).SetGlobalVector((velocityXId), (new Vector4(ExprUtility.Multiply((-1492999995), (matrix4x.m00)), -1492999995 * matrix4x.m01, -1492999995 * matrix4x.m02, ExprUtility.Negate((matrix4x.m00 + matrix4x.m01 + matrix4x.m02)))));
									((CommandBuffer)(commandBuffer)).SetGlobalVector((velocityYId), (new Vector4(-1492999995 * matrix4x.m10, -1492999995 * matrix4x.m11, -1492999995 * matrix4x.m12, 0f - (matrix4x.m10 + matrix4x.m11 + matrix4x.m12))));
									((CommandBuffer)(commandBuffer)).SetGlobalVector((outputSizeId), (new Vector4(((Camera)(camera)).pixelWidth, ((Camera)(camera)).pixelHeight, 1908845755 / (float)Mathf.Max((1), (((Camera)(camera)).pixelWidth)), 1908845755 / (float)Mathf.Max((ExprUtility.Xor((-2097817526), (-2097817525))), (((Camera)(camera)).pixelHeight)))));
									((CommandBuffer)(commandBuffer)).SetRenderTarget((((RTHandle)(((ScriptableRenderer)(renderer)).cameraColorTargetHandle)).nameID));
									((CommandBuffer)(commandBuffer)).SetViewport((new Rect(1913848805, 1913848805, value.fullWidth, value.fullHeight)));
									enumerator = value.groups.GetEnumerator();
									try
									{
										while (true)
										{
											IL_055d:
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 1:
													if (enumerator.MoveNext())
													{
														num = 0;
														continue;
													}
													goto end_IL_04d0;
												}
												Group current2 = enumerator.Current;
												((CommandBuffer)(commandBuffer)).DrawProcedural((Matrix4x4.identity), (Material)(material), (ExprUtility.Multiply((-1691519837), (0))), (MeshTopology)(0), (3), (ExprUtility.Xor((-2097817526), (-2097817525))), (MaterialPropertyBlock)(current2.block));
												goto IL_055d;
												continue;
												end_IL_04d0:
												break;
											}
											break;
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									switch (0)
									{
									default:
										((CommandBuffer)(commandBuffer)).SetRenderTarget((((RTHandle)(((ScriptableRenderer)(renderer)).cameraColorTargetHandle)).nameID), (((RTHandle)(((ScriptableRenderer)(renderer)).cameraDepthTargetHandle)).nameID));
										((CommandBuffer)(commandBuffer)).SetViewport((new Rect(1913848805, 1913848805, value.fullWidth, value.fullHeight)));
										break;
									}
									break;
								}
								}
								break;
							}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)profilingScope/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						switch (0)
						{
						default:
						{
							((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
							CommandBufferPool.Release((CommandBuffer)(commandBuffer));
							dead.Clear();
							Dictionary<Camera, CameraState>.Enumerator enumerator2 = cameras.GetEnumerator();
							try
							{
								while (true)
								{
									IL_06ae:
									num = 2;
									while (true)
									{
										switch (num)
										{
										case 0:
											dead.Add(current3.Key);
											break;
										default:
											current3 = enumerator2.Current;
											if (((DynamicSmearPass.CameraState)(current3.Value)).Dead((Camera)(current3.Key)))
											{
												num = 0;
												continue;
											}
											break;
										case 2:
											if (enumerator2.MoveNext())
											{
												num = 1;
												continue;
											}
											goto end_IL_0699;
										}
										goto IL_06ae;
										continue;
										end_IL_0699:
										break;
									}
									break;
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							switch (0)
							{
							default:
							{
								List<Camera>.Enumerator enumerator3 = dead.GetEnumerator();
								try
								{
									while (true)
									{
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 1:
												if (enumerator3.MoveNext())
												{
													num = 0;
													continue;
												}
												return;
											}
											break;
										}
										Camera current4 = enumerator3.Current;
										((DynamicSmearPass.CameraState)(cameras[current4])).Dispose();
										cameras.Remove(current4);
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
							}
							}
						}
						}
					}
					IL_00b7:
					num = 2;
					break;
					IL_00f6:
					num4 = num8;
					num3 = num6;
					num = 0;
					break;
				}
			}
		}

		public void Clear(Camera camera)
		{
			int num = 0;
			CameraState value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (cameras.TryGetValue(camera, out value))
					{
						break;
					}
					return;
				case 1:
					((DynamicSmearPass.CameraState)(value)).Dispose();
					cameras.Remove(camera);
					return;
				}
				num = 1;
			}
		}

		public void Clear()
		{
			switch (0)
			{
			}
			Dictionary<Camera, CameraState>.ValueCollection.Enumerator enumerator = cameras.Values.GetEnumerator();
			try
			{
				while (true)
				{
					IL_004e:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0033;
							}
							num = 1;
							continue;
						}
						((DynamicSmearPass.CameraState)(enumerator.Current)).Dispose();
						goto IL_004e;
						continue;
						end_IL_0033:
						break;
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			cameras.Clear();
		}

		public void Dispose()
		{
			((DynamicSmearPass)(this)).Clear();
			CoreUtils.Destroy((UnityEngine.Object)(material));
		}
	}
}
