public class PerObjectShadowFeature : ScriptableRendererFeature
{
	[Serializable]
	public class PerObjectShadowSettings
	{
		public enum TextureSize
		{
			_32x32 = 0x20,
			_64x64 = 0x40,
			_128x128 = 0x80,
			_256x256 = 0x100,
			_512x512 = 0x200,
			_1024x1024 = 0x400,
			_2048x2048 = 0x800,
			_4096x4096 = 0x1000,
			_8192x8192 = 0x2000
		}

		public enum BoundsSpace
		{
			WorldSpace,
			LightSpace
		}

		public bool enable;

		[Header("开启随机采样")]
		public bool enableTemporalDitherSample = (byte)(1) != 0;

		[Header("阴影合并")]
		public bool enableShadowMerge = (byte)(1) != 0;

		[Range(0f, 10f)]
		public float mainLightDirThreshold = -2146324607;

		public bool enableVisualizeAABB;

		[Header("开启自适应Tile分配")]
		[HideInInspector]
		public bool enableAdaptiveTileAllocate = (byte)(1) != 0;

		[Header("开启时域滤波")]
		[HideInInspector]
		public bool enableTemporalBlur = (byte)(1) != 0;

		public int frameRate = 1;

		[Header("大物体 Tile 数量")]
		public int largeTileCount = 6;

		[Header("大物体单个 Tile 分辨率")]
		public TextureSize largeRoleTextureSize = (TextureSize)512;

		[Header("小物体 Tile 数量")]
		public int smallTileCount = 6;

		[Header("小物体单个 Tile 分辨率")]
		public TextureSize smallRoleTextureSize = (TextureSize)(256);

		[Header("MergeShadowMap RTScale")]
		[Range(0.2f, 1f)]
		public float mergeShadowRTScale = 1908845755;

		[Header("投影物体Layer")]
		public LayerMask layerMask;

		[Header("无主光时的默认方向")]
		public Vector3 defaultMainDir = new Vector3(-1668732347, 589906847, 1913848805);

		[Header("阴影强度")]
		[Range(0f, 1f)]
		public float ShadowIntensity = 1908845755;

		[Header("投影Depth Bias")]
		[Range(-10f, 100f)]
		public float DepthBias = 1908845755;

		[Header("投影Shadow Bias")]
		[Range(-10f, 100f)]
		public float NormalBias = 1908845755;

		[Header("阴影模糊半径")]
		[Range(0f, 4f)]
		public float PCFRadius = 1908845755;

		[Header("阴影透视矫正")]
		[Range(0f, 0.49f)]
		public float ViewFactor;

		[Min(10f)]
		public float minDistance = 1904539547;

		[HideInInspector]
		public BoundsSpace boundsSpace = (BoundsSpace)ExprUtility.Xor((-2097817526), (-2097817525));

		[HideInInspector]
		public Vector3 boundsOffset;

		[HideInInspector]
		public float boundsSize;

		[Header("MergeShader")]
		public Shader mergeShader;
	}

	public struct AtlasLayout(int lx, int ly, int sx, int sy, int ls, int ss, int soy, int tw, int th)
	{
		public int largeXNum = lx;

		public int largeYNum = ly;

		public int smallXNum = sx;

		public int smallYNum = sy;

		public int largeSize = ls;

		public int smallSize = ss;

		public int smallOriginY = soy;

		public int totalW = tw;

		public int totalH = th;
	}

	public static bool EnableOptimization = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

	private PerObjectShadowPass m_SelfShadowPass;

	public PerObjectShadowSettings settings;

	private RenderTexture targetRT;

	private Vector2Int size;

	private PerObjectShadowVolume perObjectShadowVolume;

	public static AtlasLayout CalcAtlasLayout(PerObjectShadowSettings s)
	{
		int num = 3;
		int num4 = default;
		int num6 = default;
		int smallRoleTextureSize = default;
		int num5 = default;
		int num3 = default;
		int num2 = default;
		int item = default;
		int item2 = default;
		int largeRoleTextureSize = default;
		while (true)
		{
			switch (num)
			{
			case 0:
				num4 = Mathf.Max((ExprUtility.Xor((-2097817526), (-2097817525))), (num6 / smallRoleTextureSize));
				num5 = Mathf.CeilToInt((ExprUtility.Divide((s.smallTileCount), (num4))));
				num3 = num5 * smallRoleTextureSize;
				goto IL_010f;
			case 1:
				num4 = 1;
				num5 = 0;
				num3 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_010f;
			case 2:
				{
					int th = num2 + num3;
					return new AtlasLayout(item, item2, num4, num5, largeRoleTextureSize, smallRoleTextureSize, num2, num6, th);
				}
				IL_010f:
				num = 2;
				continue;
			}
			(int, int) tuple = PerObjectShadowFeature.BestTileLayout((s.largeTileCount));
			item = tuple.Item1;
			item2 = tuple.Item2;
			largeRoleTextureSize = (int)s.largeRoleTextureSize;
			smallRoleTextureSize = (int)s.smallRoleTextureSize;
			num2 = item2 * largeRoleTextureSize;
			num6 = item * largeRoleTextureSize;
			num = ((s.smallTileCount <= 0) ? 1 : 0);
		}
	}

	private static (int x, int y) BestTileLayout(int n)
	{
		int num = 7;
		int num2 = default;
		int num4 = default;
		int num3 = default;
		int num7 = default;
		int num10 = default;
		int num9 = default;
		int num8 = default;
		int num11 = default;
		while (true)
		{
			int num6;
			switch (num)
			{
			case 15:
				num2 = num4;
				num3 = num7;
				num10 = num9;
				goto IL_0069;
			case 0:
				if (num8 != 0)
				{
					num = 15;
					break;
				}
				goto IL_0069;
			case 5:
				num6 = 0;
				goto IL_0286;
			case 3:
				return (x: 1, y: 1);
			case 10:
				num7 = Mathf.CeilToInt(((float)n / (float)num4));
				num9 = num4 * num7 - n;
				num = ((num9 >= num10) ? 16 : 4);
				break;
			case 13:
				return (x: 1, y: ExprUtility.Xor((-2097817526), (-2097817525)));
			case 9:
				num = ((num4 <= num11 + (1)) ? 10 : 12);
				break;
			default:
				num = ((n <= 0) ? 13 : 2);
				break;
			case 14:
				num2 = ExprUtility.Xor((-2097817526), (-2097817525));
				num3 = n;
				num10 = ExprUtility.Subtract((n), (1));
				num11 = Mathf.CeilToInt((Mathf.Sqrt((n))));
				num4 = 1;
				goto IL_025c;
			case 16:
				num = ((num9 == num10) ? 11 : 5);
				break;
			case 12:
				if (num2 > num3)
				{
					num = 1;
					break;
				}
				goto IL_01f0;
			case 2:
				num = ((n != (1)) ? 14 : 3);
				break;
			case 4:
				num6 = 1;
				goto IL_0286;
			case 11:
				num6 = ((Mathf.Abs((num4 - num7)) < Mathf.Abs((ExprUtility.Subtract((num2), (num3))))) ? 1 : 0);
				goto IL_0286;
			case 1:
			{
				int num5 = num2;
				num2 = num3;
				num3 = num5;
				goto IL_01f0;
			}
			case 8:
				num4 += 1;
				goto IL_025c;
			case 6:
				{
					return (x: num2, y: num3);
				}
				IL_01f0:
				num = 6;
				break;
				IL_0069:
				num = 8;
				break;
				IL_025c:
				num = 9;
				break;
				IL_0286:
				num8 = num6;
				num = 0;
				break;
			}
		}
	}

	public override void Create()
	{
				goto __obf_state_33_default;
		__obf_state_33_1:
			settings.mergeShader = Shader.Find((string)("Athena/PerObjectShadowAndShadowCacheMerge"));
			goto IL_001a;
		__obf_state_33_default:
			if ((UnityEngine.Object)(settings.mergeShader) == (UnityEngine.Object)(null))
			{
				goto __obf_state_33_1;
			}
			goto IL_001a;
		__obf_state_33_2:
			{
				Shader.SetGlobalTexture((string)("_MergeShadowMap"), (Texture)(Texture2D.whiteTexture));
				Matrix4x4[] array = new Matrix4x4[ExprUtility.Xor((-1461353317), (-1461353341))];
				float[] array2 = new float[24];
				Shader.SetGlobalMatrixArray((string)("_PerObjectShadowVPArray"), (array));
				Shader.SetGlobalFloatArray((string)("_PerObjectShadowDitherFadeArray"), (array2));
				Shader.SetGlobalFloatArray((string)("_PerObjectShadowRoleIndexes"), (array2));
				return;
			}
		IL_001a:
			goto __obf_state_33_2;


	}

	public void OnDestroy()
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				UnityEngine.Debug.Log(("PerObjectShadowFeature Destroy"));
				Shader.DisableKeyword((string)("_PEROBJECT_SHADOW_RECEIVER"));
				Shader.DisableKeyword((string)("_PEROBJECT_SHADOW_RECEIVER_PV_VERSION"));
				if ((UnityEngine.Object)(targetRT) != (UnityEngine.Object)(null))
				{
					break;
				}
				return;
			case 1:
				((RenderTexture)(targetRT)).Release();
				return;
			}
			num = 1;
		}
	}

	protected override void Dispose(bool disposing)
	{
		int num = 3;
		while (true)
		{
			switch (num)
			{
			case 1:
				((RenderTexture)(targetRT)).Release();
				return;
			case 0:
				if ((UnityEngine.Object)(targetRT) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			default:
				((ScriptableRendererFeature)(this)).Dispose(((disposing ? ((byte)1) : ((byte)0))) != 0);
				Shader.DisableKeyword((string)("_PEROBJECT_SHADOW_RECEIVER"));
				Shader.DisableKeyword((string)("_PEROBJECT_SHADOW_RECEIVER_PV_VERSION"));
				if (m_SelfShadowPass != null)
				{
					num = 2;
					continue;
				}
				break;
			case 2:
				((PerObjectShadowPass)(m_SelfShadowPass)).DisposeNativeCollections();
				break;
			}
			num = 0;
		}
	}

	private void FetchVolumeComponent()
	{
		perObjectShadowVolume = ((VolumeStack)(((VolumeManager)(VolumeManager.instance)).stack)).GetComponent<PerObjectShadowVolume>();
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		int num = 0;
		AtlasLayout atlasLayout = default;
		Vector2Int vector2Int = default;
		bool flag = default;
		int num2 = default;
		while (true)
		{
			int num4;
			switch (num)
			{
			case 14:
			{
				int num3 = 32;
				num3 = 16;
				targetRT = ShadowUtils.GetTemporaryShadowTexture((atlasLayout.totalW), (atlasLayout.totalH), (num3));
				((UnityEngine.Object)(targetRT)).name = (string)("_PerObjectShadowMap");
				size = vector2Int;
				goto IL_03a2;
			}
			case 3:
				((PerObjectShadowMgr)(PerObjectShadowMgr.Instance)).PurgeDestroyedRoles();
				if (PerObjectShadowMgr.Instance.rolesRenderers.Count > 0)
				{
					num = 5;
					break;
				}
				goto IL_0396;
			case 11:
				Shader.DisableKeyword((string)("_USE_TEMPORTAL_DITHER_SAMPLE"));
				goto IL_0283;
			case 8:
				if (((VolumeParameter<bool>)(perObjectShadowVolume.specialControl)).value)
				{
					num = 9;
					break;
				}
				goto IL_010c;
			case 4:
				m_SelfShadowPass = new PerObjectShadowPass((RenderPassEvent)(200));
				goto IL_0314;
			case 17:
				settings.ShadowIntensity = ((VolumeParameter<float>)(perObjectShadowVolume.shadowIntensity)).value;
				settings.DepthBias = ((VolumeParameter<float>)(perObjectShadowVolume.depthBias)).value;
				settings.NormalBias = ((VolumeParameter<float>)(perObjectShadowVolume.normalBias)).value;
				goto IL_0320;
			case 19:
				Shader.SetGlobalTexture((string)("_PerObjectShadowMap"), (Texture)(targetRT));
				goto IL_01d4;
			case 1:
				RenderTexture.ReleaseTemporary((RenderTexture)(targetRT));
				targetRT = null;
				goto IL_0063;
			case 12:
				atlasLayout = PerObjectShadowFeature.CalcAtlasLayout((PerObjectShadowFeature.PerObjectShadowSettings)(settings));
				vector2Int = new Vector2Int(atlasLayout.totalW, atlasLayout.totalH);
				if ((size) != (vector2Int))
				{
					num = 10;
					break;
				}
				goto IL_03a2;
			case 6:
				num4 = 0;
				goto IL_0439;
			case 15:
				num = ((settings.enableTemporalDitherSample && EnableOptimization) ? 2 : 11);
				break;
			case 9:
				settings.largeTileCount = ((VolumeParameter<int>)(perObjectShadowVolume.largeTileCount)).value;
				settings.smallTileCount = ((VolumeParameter<int>)(perObjectShadowVolume.smallTileCount)).value;
				settings.largeRoleTextureSize = ((VolumeParameter<PerObjectShadowFeature.PerObjectShadowSettings.TextureSize>)(perObjectShadowVolume.largeRoleTextureSize)).value;
				settings.smallRoleTextureSize = ((VolumeParameter<PerObjectShadowFeature.PerObjectShadowSettings.TextureSize>)(perObjectShadowVolume.smallRoleTextureSize)).value;
				goto IL_010c;
			default:
				if (m_SelfShadowPass == null)
				{
					num = 4;
					break;
				}
				goto IL_0314;
			case 10:
				if ((UnityEngine.Object)(targetRT))
				{
					num = 1;
					break;
				}
				goto IL_0063;
			case 7:
				num4 = ((settings.ShadowIntensity > 755033775) ? 1 : 0);
				goto IL_0439;
			case 2:
				Shader.EnableKeyword((string)("_USE_TEMPORTAL_DITHER_SAMPLE"));
				goto IL_0283;
			case 16:
				((PerObjectShadowFeature)(this)).FetchVolumeComponent();
				if ((UnityEngine.Object)(perObjectShadowVolume) != (UnityEngine.Object)(null))
				{
					num = 8;
					break;
				}
				goto IL_0320;
			case 13:
				flag = (byte)num2 != 0;
				if (flag)
				{
					num = 12;
					break;
				}
				goto IL_01d4;
			case 5:
				if (settings.enable)
				{
					num = 7;
					break;
				}
				goto IL_0396;
			case 18:
				{
					((PerObjectShadowPass)(m_SelfShadowPass)).SetUp((PerObjectShadowFeature.PerObjectShadowSettings)(settings), (RenderTexture)(targetRT), ((flag ? ((byte)1) : ((byte)0))) != 0);
					((ScriptableRenderPass)(m_SelfShadowPass)).ConfigureInput((ScriptableRenderPassInput)(ExprUtility.Xor((-2097817526), (-2097817525))));
					((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(m_SelfShadowPass));
					return;
				}
				IL_0314:
				num = 16;
				break;
				IL_010c:
				num = 17;
				break;
				IL_03a2:
				num = 15;
				break;
				IL_0283:
				num = 19;
				break;
				IL_0439:
				num2 = num4;
				num = 13;
				break;
				IL_0396:
				num = 6;
				break;
				IL_0063:
				num = 14;
				break;
				IL_01d4:
				num = 18;
				break;
				IL_0320:
				num = 3;
				break;
			}
		}
	}
}
