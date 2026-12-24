namespace VGame.RenderCore.DynamicSmear
{
	public sealed class DynamicSmearRenderFeature : ScriptableRendererFeature
	{
		public const string ShaderName = "Hidden/VGame/DynamicSmear/Composite";

		[SerializeField]
		[Tooltip("由 Smear 活跃状态自动控制；性能档位控制 Feature 总开关。")]
		private bool enable;

		[SerializeField]
		private Shader shader;

		[SerializeField]
		private bool renderSceneViewInPlayMode;

		private static DynamicSmearRenderFeature instance;

		private DynamicSmearPass pass;

		private bool highQuality = (byte)(1) != 0;

		internal static void SetSmearActive(bool active)
		{
			int num = 3;
			DynamicSmearPass dynamicSmearPass2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(instance) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 0:
					((DynamicSmearPass)(dynamicSmearPass2)).Clear();
					return;
				case 2:
				{
					DynamicSmearPass dynamicSmearPass = instance.pass;
					if (dynamicSmearPass == null)
					{
						dynamicSmearPass2 = dynamicSmearPass;
						num = 4;
					}
					else
					{
						dynamicSmearPass2 = dynamicSmearPass;
						num = 0;
					}
					break;
				}
				case 4:
					return;
				case 1:
					instance.enable = active;
					if (!active)
					{
						num = 2;
						break;
					}
					return;
				}
			}
		}

		public void SetQuality(bool enabled, bool highQuality)
		{
			int num = 5;
			int num2 = default;
			DynamicSmearPass dynamicSmearPass = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = 3;
					break;
				default:
					this.highQuality = highQuality;
					DynamicSmearRuntime.QualityEnabled = ((enabled ? ((byte)1) : ((byte)0))) != 0;
					if (!enabled)
					{
						num = 1;
						break;
					}
					goto case 4;
				case 7:
					((DynamicSmearRuntime)(DynamicSmearRuntime.Active[num2])).Dispose();
					num2 -= 1;
					goto IL_009d;
				case 0:
					num = ((num2 >= 0) ? 7 : 6);
					break;
				case 6:
				{
					DynamicSmearPass dynamicSmearPass2 = pass;
					if (dynamicSmearPass2 == null)
					{
						dynamicSmearPass = dynamicSmearPass2;
						num = 4;
					}
					else
					{
						dynamicSmearPass = dynamicSmearPass2;
						num = 2;
					}
					break;
				}
				case 1:
					num2 = ExprUtility.Subtract((DynamicSmearRuntime.Active.Count), (1));
					goto IL_009d;
				case 2:
					((DynamicSmearPass)(dynamicSmearPass)).Clear();
					goto case 4;
				case 3:
					{
						((ScriptableRendererFeature)(this)).SetActive(((enabled ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_009d:
					num = 0;
					break;
				}
			}
		}

		public override void Create()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((ScriptableRendererFeature)(this)).Dispose((((byte)(1))) != 0);
					instance = this;
					enable = DynamicSmearRuntime.Active.Count > 0;
					if ((UnityEngine.Object)(shader) == (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					shader = Shader.Find((string)("Hidden/VGame/DynamicSmear/Composite"));
					return;
				}
				num = 1;
			}
		}

		public unsafe override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
			int num = 8;
			CameraData cameraData = default;
			DynamicSmearRuntime current = default;
			int num4 = default;
			DynamicSmearPass dynamicSmearPass = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (Application.isPlaying)
					{
						num = 5;
						break;
					}
					goto IL_00e0;
				default:
					if (!enable)
					{
						return;
					}
					num = 4;
					break;
				case 7:
					if (cameraData.cameraType == (CameraType)(4))
					{
						return;
					}
					num = 3;
					break;
				case 4:
					cameraData = renderingData.cameraData;
					if (cameraData.renderType != CameraRenderType.Base)
					{
						return;
					}
					num = 7;
					break;
				case 6:
					if (((Camera)(cameraData.camera)).cullingMask == 32)
					{
						return;
					}
					num = 1;
					break;
				case 5:
					if (((CameraData*)((nint)(&cameraData)))->isSceneViewCamera)
					{
						num = 2;
						break;
					}
					goto IL_00e0;
				case 2:
					if (!renderSceneViewInPlayMode)
					{
						return;
					}
					goto IL_00e0;
				case 3:
					if (cameraData.cameraType == (CameraType)16)
					{
						return;
					}
					num = 6;
					break;
				case 0:
					{
						bool flag = (byte)(0) != 0;
						bool flag2 = (byte)(0) != 0;
						int num2 = ((Camera)(cameraData.camera)).cullingMask;
						List<DynamicSmearRuntime>.Enumerator enumerator = DynamicSmearRuntime.Active.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0228:
								num = 5;
								while (true)
								{
									int num3;
									switch (num)
									{
									case 6:
										num3 = ExprUtility.Multiply((-1691519837), (0));
										goto IL_0287;
									case 5:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_016f;
									default:
										current = enumerator.Current;
										if ((num2 & ((DynamicSmearRuntime)(current)).Layers) != 0)
										{
											num = 1;
											continue;
										}
										break;
									case 1:
										if (((DynamicSmearRuntime)(current)).IsVisible(((highQuality ? ((byte)1) : ((byte)0))) != 0))
										{
											num = 3;
											continue;
										}
										break;
									case 4:
										flag2 = (byte)num4 != 0;
										if (ExprUtility.Or((((highQuality ? 1 : 0) == 0) ? 1 : 0), (flag2 ? 1 : 0)) == 0)
										{
											break;
										}
										goto end_IL_016f;
									case 3:
										flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
										num = ((!highQuality) ? 6 : 2);
										continue;
									case 2:
										{
											num3 = (((DynamicSmearRuntime)(current)).SceneColor ? 1 : 0);
											goto IL_0287;
										}
										IL_0287:
										num4 = num3;
										num = 4;
										continue;
									}
									goto IL_0228;
									continue;
									end_IL_016f:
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
						num = (flag ? 0 : 4);
						while (true)
						{
							switch (num)
							{
							case 6:
								if (SystemInfo.supportedRenderTargetCount < 2)
								{
									return;
								}
								num = 5;
								continue;
							case 2:
								pass = new DynamicSmearPass(shader);
								goto IL_03b2;
							case 7:
								((DynamicSmearPass)(dynamicSmearPass)).Clear((Camera)(cameraData.camera));
								return;
							case 5:
								if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)(2)))
								{
									return;
								}
								num = 2;
								continue;
							case 8:
								if ((UnityEngine.Object)(shader) == (UnityEngine.Object)(null))
								{
									return;
								}
								num = 6;
								continue;
							case 1:
								return;
							case 0:
								if (pass == null)
								{
									num = 8;
									continue;
								}
								goto IL_03b2;
							case 3:
								{
									((DynamicSmearPass)(pass)).Setup(((flag2 ? ((byte)1) : ((byte)0))) != 0, ((highQuality ? ((byte)1) : ((byte)0))) != 0);
									((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(pass));
									return;
								}
								IL_03b2:
								num = 3;
								continue;
							}
							DynamicSmearPass dynamicSmearPass2 = pass;
							if (dynamicSmearPass2 == null)
							{
								dynamicSmearPass = dynamicSmearPass2;
								num = 1;
							}
							else
							{
								dynamicSmearPass = dynamicSmearPass2;
								num = 7;
							}
						}
					}
					IL_00e0:
					num = 0;
					break;
				}
			}
		}

		protected override void Dispose(bool disposing)
		{
			int num = 2;
			DynamicSmearPass dynamicSmearPass = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((DynamicSmearPass)(dynamicSmearPass)).Dispose();
					goto case 3;
				case 0:
					pass = null;
					enable = (byte)(0) != 0;
					if ((UnityEngine.Object)(instance) == (UnityEngine.Object)(this))
					{
						instance = null;
					}
					return;
				case 3:
					num = 0;
					continue;
				}
				DynamicSmearPass dynamicSmearPass2 = pass;
				if (dynamicSmearPass2 == null)
				{
					dynamicSmearPass = dynamicSmearPass2;
					num = 3;
				}
				else
				{
					dynamicSmearPass = dynamicSmearPass2;
					num = 1;
				}
			}
		}
	}
}
