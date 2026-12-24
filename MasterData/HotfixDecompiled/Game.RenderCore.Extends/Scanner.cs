public class Scanner : ScriptableRendererFeature
{
	private class ScannerPass : ScriptableRenderPass
	{
		private Material _material;

		private Color _lineColor;

		private Vector3 _centerPos;

		private float _width;

		private float _bias;

		private Texture2D _maskTex;

		private Vector2 _maskTilling;

		private static int tempRT = Shader.PropertyToID((string)("Depth2WorldPosTempRT"));

		private RenderTargetIdentifier _colorAttachment;

		private Color LineColor
		{
			get
			{
				return _lineColor;
			}
			set
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						_lineColor = value;
						((Material)(_material)).SetColor((LineColorPara), (_lineColor));
						return;
					}
					if ((_lineColor) != (value))
					{
						num = 1;
						continue;
					}
					return;
				}
			}
		}

		private Vector3 CenterPos
		{
			get
			{
				return _centerPos;
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if ((_centerPos) != (value))
						{
							break;
						}
						return;
					case 0:
						_centerPos = value;
						((Material)(_material)).SetVector((CenterPosPara), ((Vector4)(_centerPos)));
						return;
					}
					num = 0;
				}
			}
		}

		private float Width
		{
			get
			{
				return _width;
			}
			set
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (_width != value)
						{
							break;
						}
						return;
					case 1:
						_width = value;
						((Material)(_material)).SetFloat((WidthPara), (_width));
						return;
					}
					num = 1;
				}
			}
		}

		private float Bias
		{
			get
			{
				return _bias;
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (_bias != value)
						{
							break;
						}
						return;
					case 0:
						_bias = value;
						((Material)(_material)).SetFloat((BiasPara), (_bias));
						return;
					}
					num = 0;
				}
			}
		}

		private Texture2D MaskTex
		{
			get
			{
				return _maskTex;
			}
			set
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(_maskTex) != (UnityEngine.Object)(value))
						{
							break;
						}
						return;
					case 1:
						_maskTex = value;
						((Material)(_material)).SetTexture((MaskTexPara), (Texture)(_maskTex));
						return;
					}
					num = 1;
				}
			}
		}

		private Vector2 MaskTilling
		{
			get
			{
				return _maskTilling;
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if ((_maskTilling) != (value))
						{
							break;
						}
						return;
					case 0:
						_maskTilling = value;
						((Material)(_material)).SetVector((MaskTillingPara), ((Vector4)(_maskTilling)));
						return;
					}
					num = 0;
				}
			}
		}

		public ScannerPass(Shader scannerShader)
		{
			_material = new Material(scannerShader);
		}

		public void Setup(Color lineColor, Vector3 centerPos, float width, float bias, Texture2D maskTex, Vector2 maskTilling)
		{
						goto __obf_state_38_default;
			__obf_state_38_default:
				if ((UnityEngine.Object)(_material) == (UnityEngine.Object)(null))
				{
					goto __obf_state_38_1;
				}
				goto IL_002f;
			__obf_state_38_1:
				_material = new Material(Shader.Find((string)("Hidden/Scanner")));
				goto IL_002f;
			__obf_state_38_0:
				{
					((Scanner.ScannerPass)(this)).LineColor = (lineColor);
					((Scanner.ScannerPass)(this)).CenterPos = (centerPos);
					((Scanner.ScannerPass)(this)).Width = (width);
					((Scanner.ScannerPass)(this)).Bias = (bias);
					((Scanner.ScannerPass)(this)).MaskTex = (Texture2D)(maskTex);
					((Scanner.ScannerPass)(this)).MaskTilling = (maskTilling);
					return;
				}
			IL_002f:
				goto __obf_state_38_0;


		}

		public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
		{
			_colorAttachment = ((ScriptableRenderer)(renderingData.cameraData.renderer)).cameraColorTarget;
		}

		public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
			((CommandBuffer)(cmd)).GetTemporaryRT((tempRT), (cameraTextureDescriptor));
			((ScriptableRenderPass)(this)).ConfigureTarget(((tempRT)));
			((ScriptableRenderPass)(this)).ConfigureClear((ClearFlag)(7), (Color.clear));
			((ScriptableRenderPass)(this)).ConfigureDepthStoreAction((RenderBufferStoreAction)(3));
		}

		public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			CommandBuffer commandBuffer = CommandBufferPool.Get((string)("Scan"));
			((CommandBuffer)(commandBuffer)).Blit((_colorAttachment), ((tempRT)), (Material)(_material), (0));
			((CommandBuffer)(commandBuffer)).Blit(((tempRT)), (_colorAttachment));
			((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
			CommandBufferPool.Release((CommandBuffer)(commandBuffer));
		}

		public override void OnCameraCleanup(CommandBuffer cmd)
		{
			((CommandBuffer)(cmd)).ReleaseTemporaryRT((tempRT));
		}
	}

	private ScannerPass _scannerPass;

	private static readonly int LineColorPara = Shader.PropertyToID((string)("_LineColor"));

	private static readonly int WidthPara = Shader.PropertyToID((string)("_Width"));

	private static readonly int BiasPara = Shader.PropertyToID((string)("_Bias"));

	private static readonly int MaskTexPara = Shader.PropertyToID((string)("_MaskTex"));

	private static readonly int MaskTillingPara = Shader.PropertyToID((string)("_MaskTilling"));

	private static readonly int CenterPosPara = Shader.PropertyToID((string)("_CenterPos"));

	public bool enable;

	public Vector3 centerPos;

	public float width = 1908845755;

	[Range(0f, 1000f)]
	public float bias;

	[ColorUsage(true, true)]
	public Color lineColor = Color.blue;

	public Texture2D maskTex;

	public Vector2 maskTilling;

	public RenderPassEvent passEvent = (RenderPassEvent)300;

	public Shader scannerShader;

	public override void Create()
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				num = ((UnityEngine.Object)(scannerShader) == (UnityEngine.Object)(null) ? 1 : 2);
				break;
			case 1:
				UnityEngine.Debug.LogError(("Scanner没有自动挂上，需要手动处理"));
				return;
			case 2:
			{
				ScannerPass scannerPass = new ScannerPass(scannerShader);
				((ScriptableRenderPass)(scannerPass)).renderPassEvent = (RenderPassEvent)((int)passEvent);
				_scannerPass = scannerPass;
				return;
			}
			}
		}
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			default:
				if (!enable)
				{
					return;
				}
				break;
			case 0:
				((Scanner.ScannerPass)(_scannerPass)).Setup((lineColor), (centerPos), (width), (bias), (Texture2D)(maskTex), (maskTilling));
				((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(_scannerPass));
				return;
			}
			num = 0;
		}
	}
}
