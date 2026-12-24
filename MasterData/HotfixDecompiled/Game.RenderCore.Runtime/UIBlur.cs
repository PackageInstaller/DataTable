public class UIBlur : MonoBehaviour
{
	public RenderTexture CaptureTexture;

	public Color TintColor = Color.white;

	[Range(1f, 15f)]
	public float BlurSize = -2139897853;

	[Range(1f, 5f)]
	public int BlurIteration = 5;

	[Range(0.5f, 1f)]
	public float DownSample = 1908845755;

	public int DelayCaptureFrames;

	[Tooltip("最终结果是否包含UI: 关闭则只模糊场景")]
	public bool IncludeUI = (byte)(1) != 0;

	private int UICaptureRendererIndex = 7;

	private bool FlipCapturedUI;

	public RenderTexture _uiTex;

	private bool _uiCaptured;

	private static Camera _captureCamera;

	private static GameObject _captureCameraObj;

	private static readonly HashSet<UIBlur> _capturing = new HashSet<UIBlur>();

	private Camera _uiCamera;

	private Image _image;

	private Material _mat;

	private Material _blitMat;

	private bool _hasCaptured;

	private bool _isInited;

	private int _delayCounter = -1;

	private bool _pendingWithUI;

	private static readonly int BlurSizeId = Shader.PropertyToID((string)("_BlurSize"));

	private static readonly int CaptureTexId = Shader.PropertyToID((string)("_CaptureTex"));

	private static readonly int TintColorId = Shader.PropertyToID((string)("_TintColor"));

	private static readonly int UITexId = Shader.PropertyToID((string)("_UITex"));

	private static readonly int SceneTempId = Shader.PropertyToID((string)("UIBlurSceneTex"));

	private static MethodInfo s_ReleaseRenderTargetsMethod;

	private static FieldInfo s_RendererIndexField;

	private void OnEnable()
	{
				goto __obf_state_23_default;
		__obf_state_23_0:
			Shader.SetGlobalFloat((BlurSizeId), (BlurSize));
			if (IncludeUI)
			{
				goto __obf_state_23_1;
			}
			goto IL_0022;
		__obf_state_23_1:
			if (!_uiCaptured)
			{
				goto __obf_state_23_2;
			}
			goto IL_0022;
		__obf_state_23_2:
			((UIBlur)(this)).CaptureSceneAndUI();
			return;
		__obf_state_23_default:
			((UIBlur)(this)).Init();
			if (!_isInited)
			{
				return;
			}
			goto __obf_state_23_0;
		__obf_state_23_4:
			{
				((UIBlur)(this)).RecaptureScene();
				return;
			}
		IL_0022:
			goto __obf_state_23_4;


	}

	private void OnDisable()
	{
				goto __obf_state_24_default;
		__obf_state_24_default:
			_delayCounter = -1;
			_hasCaptured = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((HashSet<UIBlur>)(_capturing)).Remove((UIBlur)(this));
			if ((UnityEngine.Object)(_captureCamera) != (UnityEngine.Object)(null))
			{
				goto __obf_state_24_1;
			}
			goto IL_008c;
		__obf_state_24_1:
			CameraCaptureBridge.RemoveCaptureAction((Camera)(_captureCamera), (Action<RenderTargetIdentifier, CommandBuffer>)(new Action<RenderTargetIdentifier, CommandBuffer>(Action)));
			goto IL_008c;
		__obf_state_24_0:
			{
				UIBlur.ReleaseCaptureCameraIfIdle();
				((UIBlur)(this)).ReleaseTextures();
				return;
			}
		IL_008c:
			goto __obf_state_24_0;


	}

	private void OnDestroy()
	{
		((UIBlur)(this)).Release();
	}

	private void Update()
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			case 3:
				((UIBlur)(this)).PostCapture();
				if ((UnityEngine.Object)(_mat) != (UnityEngine.Object)(null))
				{
					num = 4;
					break;
				}
				goto IL_00b2;
			case 2:
				if ((_delayCounter -= ExprUtility.Xor((-2097817526), (-2097817525))) > 0)
				{
					return;
				}
				num = 8;
				break;
			case 9:
				((UIBlur)(this)).Init();
				goto IL_0090;
			case 8:
				if ((UnityEngine.Object)(_captureCamera) == (UnityEngine.Object)(null))
				{
					num = 9;
					break;
				}
				goto IL_0090;
			default:
				if (!_isInited)
				{
					return;
				}
				num = 6;
				break;
			case 10:
				((Behaviour)(_image)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
				return;
			case 4:
				((Material)(_mat)).SetTexture((CaptureTexId), (Texture)(CaptureTexture));
				goto IL_00b2;
			case 5:
				if (_hasCaptured)
				{
					num = 3;
					break;
				}
				return;
			case 6:
				num = ((_delayCounter > 0) ? 2 : 5);
				break;
			case 0:
				((UIBlur)(this)).DoCapture(((_pendingWithUI ? ((byte)1) : ((byte)0))) != 0);
				return;
			case 7:
				{
					if ((UnityEngine.Object)(_image) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					return;
				}
				IL_0090:
				num = 0;
				break;
				IL_00b2:
				num = 7;
				break;
			}
		}
	}

	public void CaptureSceneAndUI()
	{
		((UIBlur)(this)).Schedule((((byte)(1))) != 0);
	}

	public void RecaptureScene()
	{
		int num = 1;
		int num2 = default;
		while (true)
		{
			int num3;
			switch (num)
			{
			case 5:
				num3 = 0;
				goto IL_00b1;
			case 6:
				num = (IncludeUI ? 0 : 5);
				continue;
			case 2:
				num3 = ((UnityEngine.Object)(_uiTex) == (UnityEngine.Object)(null) ? 1 : 0);
				goto IL_00b1;
			case 0:
				num = (_uiCaptured ? 2 : 3);
				continue;
			case 3:
				num3 = 1;
				goto IL_00b1;
			case 4:
				{
					bool flag = (byte)num2 != 0;
					((UIBlur)(this)).Schedule(((flag ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				IL_00b1:
				num2 = num3;
				num = 4;
				continue;
			}
			((UIBlur)(this)).Init();
			if (_isInited)
			{
				num = 6;
				continue;
			}
			return;
		}
	}

	private void Schedule(bool withUI)
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			case 1:
				_delayCounter = -1;
				((UIBlur)(this)).DoCapture(((_pendingWithUI ? ((byte)1) : ((byte)0))) != 0);
				return;
			case 2:
				_pendingWithUI = withUI;
				num = ((DelayCaptureFrames <= ExprUtility.Multiply((-1691519837), (0))) ? 1 : 3);
				continue;
			case 3:
				_delayCounter = DelayCaptureFrames;
				return;
			}
			((UIBlur)(this)).Init();
			if (_isInited)
			{
				num = 2;
				continue;
			}
			return;
		}
	}

	public void Release()
	{
				goto __obf_state_25_default;
		__obf_state_25_5:
			((UIBlur)(this)).ReleaseTextures();
			_image = null;
			if (((HashSet<UIBlur>)(_capturing)).Count == 0)
			{
				goto __obf_state_25_1;
			}
			return;
		__obf_state_25_default:
			_isInited = (byte)(0) != 0;
			((HashSet<UIBlur>)(_capturing)).Remove((UIBlur)(this));
			if ((UnityEngine.Object)(_captureCamera) != (UnityEngine.Object)(null))
			{
				goto __obf_state_25_2;
			}
			goto IL_00a6;
		__obf_state_25_4:
			if ((UnityEngine.Object)(_blitMat) != (UnityEngine.Object)(null))
			{
				goto __obf_state_25_0;
			}
			goto IL_003a;
		__obf_state_25_6:
			UnityEngine.Object.Destroy((UnityEngine.Object)(_mat));
			_mat = null;
			goto IL_0032;
		__obf_state_25_1:
			if ((UnityEngine.Object)(_captureCameraObj) != (UnityEngine.Object)(null))
			{
				goto __obf_state_25_7;
			}
			return;
		__obf_state_25_2:
			CameraCaptureBridge.RemoveCaptureAction((Camera)(_captureCamera), (Action<RenderTargetIdentifier, CommandBuffer>)(new Action<RenderTargetIdentifier, CommandBuffer>(Action)));
			goto IL_00a6;
		__obf_state_25_0:
			UnityEngine.Object.Destroy((UnityEngine.Object)(_blitMat));
			_blitMat = null;
			goto IL_003a;
		__obf_state_25_3:
			if ((UnityEngine.Object)(_mat) != (UnityEngine.Object)(null))
			{
				goto __obf_state_25_6;
			}
			goto IL_0032;
		__obf_state_25_7:
			{
				UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(_captureCameraObj));
				_captureCameraObj = null;
				_captureCamera = null;
				return;
			}
		IL_0032:
			goto __obf_state_25_4;
		IL_00a6:
			goto __obf_state_25_3;
		IL_003a:
			goto __obf_state_25_5;


	}

	private void Init()
	{
		int num = 10;
		float num2 = default;
		while (true)
		{
			switch (num)
			{
			case 8:
				((Behaviour)(this)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
				return;
			case 3:
				if ((UnityEngine.Object)(_image) != (UnityEngine.Object)(null))
				{
					num = 12;
					break;
				}
				goto IL_01fc;
			case 1:
				_image = ((UnityEngine.Component)(this)).GetComponent<Image>();
				goto IL_014f;
			default:
				if ((UnityEngine.Object)(_image) == (UnityEngine.Object)(null))
				{
					num = 1;
					break;
				}
				goto IL_014f;
			case 13:
				((Material)(_mat)).SetFloat((string)("_PlaneDistance"), (num2));
				if ((UnityEngine.Object)(_captureCameraObj) == (UnityEngine.Object)(null))
				{
					num = 6;
					break;
				}
				goto IL_00da;
			case 15:
				_uiCamera = ((UIBlur)(this)).FindUICamera();
				num2 = 1908845755;
				if ((UnityEngine.Object)(_uiCamera) != (UnityEngine.Object)(null))
				{
					num = 2;
					break;
				}
				goto IL_01fc;
			case 7:
				_mat = UnityEngine.Object.Instantiate((Material)(((Graphic)(_image)).material));
				((Graphic)(_image)).material = (Material)(_mat);
				goto IL_01b4;
			case 12:
				if ((UnityEngine.Object)(((Graphic)(_image)).canvas) != (UnityEngine.Object)(null))
				{
					num = 11;
					break;
				}
				goto IL_01fc;
			case 14:
				if ((UnityEngine.Object)(_mat) == (UnityEngine.Object)(null))
				{
					num = 0;
					break;
				}
				goto IL_01b4;
			case 11:
				num2 = ((Canvas)(((Graphic)(_image)).canvas)).planeDistance;
				goto IL_01fc;
			case 9:
				_blitMat = new Material(Shader.Find((string)("VGame/CaptureFrameBlit")));
				goto IL_0056;
			case 5:
				((Material)(_mat)).SetColor((TintColorId), (TintColor));
				if ((UnityEngine.Object)(_blitMat) == (UnityEngine.Object)(null))
				{
					num = 9;
					break;
				}
				goto IL_0056;
			case 2:
				if (!((Camera)(_uiCamera)).orthographic)
				{
					num = 3;
					break;
				}
				goto IL_01fc;
			case 0:
				num = ((((UnityEngine.Object)(((Material)(((Graphic)(_image)).material)).shader)).name != "VGame/UI/UIBlur") ? 8 : 7);
				break;
			case 6:
				_captureCameraObj = new GameObject("UIBlurCamera");
				UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(_captureCameraObj));
				_captureCamera = ((GameObject)(_captureCameraObj)).AddComponent<Camera>();
				goto IL_00da;
			case 4:
				{
					((GameObject)(_captureCameraObj)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					_captureCamera = ((GameObject)(_captureCameraObj)).GetComponent<Camera>();
					((UIBlur)(this)).SyncCaptureCameraToMain();
					_isInited = (byte)(1) != 0;
					return;
				}
				IL_00da:
				num = 4;
				break;
				IL_01fc:
				num = 13;
				break;
				IL_0056:
				num = 15;
				break;
				IL_014f:
				num = 14;
				break;
				IL_01b4:
				num = 5;
				break;
			}
		}
	}

	private Camera FindUICamera()
	{
		int num = 6;
		int num2 = default;
		Camera camera = default;
		UniversalAdditionalCameraData universalAdditionalCameraData = default;
		List<Camera> list = default;
		object obj3 = default;
		object obj = default;
		while (true)
		{
			object obj4;
			object obj2;
			switch (num)
			{
			case 5:
				num2 += 1;
				goto IL_006f;
			case 1:
				num2 = 0;
				goto IL_006f;
			case 9:
				obj4 = ((Camera)(camera)).GetUniversalAdditionalCameraData();
				goto IL_0135;
			case 7:
				obj2 = ((UniversalAdditionalCameraData)(universalAdditionalCameraData)).cameraStack;
				goto IL_0143;
			default:
				camera = Camera.main;
				if (!(UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
				{
					obj4 = null;
					goto IL_0135;
				}
				num = 9;
				continue;
			case 2:
				num = ((UnityEngine.Object)(list[num2]) != (UnityEngine.Object)(null) ? 0 : 5);
				continue;
			case 3:
				universalAdditionalCameraData = (UniversalAdditionalCameraData)obj3;
				if ((UnityEngine.Object)(universalAdditionalCameraData) != (UnityEngine.Object)(null))
				{
					num = 7;
					continue;
				}
				obj2 = null;
				goto IL_0143;
			case 4:
				if (num2 < list.Count)
				{
					num = 2;
					continue;
				}
				break;
			case 8:
				list = (List<Camera>)obj;
				if (list != null)
				{
					num = 1;
					continue;
				}
				break;
			case 0:
				{
					return list[num2];
				}
				IL_006f:
				num = 4;
				continue;
				IL_0143:
				obj = obj2;
				num = 8;
				continue;
				IL_0135:
				obj3 = obj4;
				num = 3;
				continue;
			}
			break;
		}
		return null;
	}

	private void SyncCaptureCameraToMain()
	{
		Camera camera = default;
		UniversalAdditionalCameraData universalAdditionalCameraData = default;
				goto __obf_state_26_default;
		__obf_state_26_default:
			camera = Camera.main;
			if ((UnityEngine.Object)(_captureCamera) == (UnityEngine.Object)(null))
			{
				return;
			}
			goto __obf_state_26_3;
		__obf_state_26_4:
			((Camera)(_captureCamera)).CopyFrom((Camera)(camera));
			((Transform)(((UnityEngine.Component)(_captureCamera)).transform)).SetPositionAndRotation((((Transform)(((UnityEngine.Component)(camera)).transform)).position), (((Transform)(((UnityEngine.Component)(camera)).transform)).rotation));
			((Camera)(_captureCamera)).depth = (-867741354);
			((Camera)(_captureCamera)).targetTexture = (RenderTexture)(null);
			universalAdditionalCameraData = ((Camera)(_captureCamera)).GetUniversalAdditionalCameraData();
			((UniversalAdditionalCameraData)(universalAdditionalCameraData)).renderPostProcessing = (((byte)(1))) != 0;
			if ((UnityEngine.Object)(_uiCamera) != (UnityEngine.Object)(null))
			{
				goto __obf_state_26_0;
			}
			return;
		__obf_state_26_0:
			if (((UniversalAdditionalCameraData)(universalAdditionalCameraData)).cameraStack.Contains(_uiCamera))
			{
				goto __obf_state_26_1;
			}
			return;
		__obf_state_26_1:
			((UniversalAdditionalCameraData)(universalAdditionalCameraData)).cameraStack.Remove(_uiCamera);
			return;
		__obf_state_26_3:
			if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
			{
				return;
			}
			goto __obf_state_26_4;


	}

	private unsafe void CaptureUIToTexture()
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				if ((UnityEngine.Object)(_uiCamera) == (UnityEngine.Object)(null))
				{
					return;
				}
				break;
			case 1:
			{
				((UIBlur)(this)).EnsureRT(ref _uiTex, (string)("UIBlur UITex"), (24), (RenderTextureFormat)(ExprUtility.Multiply((-1691519837), (0))));
				UniversalAdditionalCameraData universalAdditionalCameraData = ((Camera)(_uiCamera)).GetUniversalAdditionalCameraData();
				CameraRenderType cameraRenderType = ((UniversalAdditionalCameraData)(universalAdditionalCameraData)).renderType;
				RenderTexture renderTexture = ((Camera)(_uiCamera)).targetTexture;
				CameraClearFlags cameraClearFlags = ((Camera)(_uiCamera)).clearFlags;
				Color color = ((Camera)(_uiCamera)).backgroundColor;
				Rect rect = ((Camera)(_uiCamera)).rect;
				CameraOverrideOption cameraOverrideOption = ((UniversalAdditionalCameraData)(universalAdditionalCameraData)).requiresDepthOption;
				CameraOverrideOption cameraOverrideOption2 = ((UniversalAdditionalCameraData)(universalAdditionalCameraData)).requiresColorOption;
				int num2 = UIBlur.GetRendererIndex((UniversalAdditionalCameraData)(universalAdditionalCameraData));
				((UniversalAdditionalCameraData)(universalAdditionalCameraData)).renderType = (CameraRenderType)(0);
				((UniversalAdditionalCameraData)(universalAdditionalCameraData)).SetRenderer((UICaptureRendererIndex));
				((UniversalAdditionalCameraData)(universalAdditionalCameraData)).requiresDepthOption = (CameraOverrideOption)(0);
				((UniversalAdditionalCameraData)(universalAdditionalCameraData)).requiresColorOption = (CameraOverrideOption)(0);
				((Camera)(_uiCamera)).clearFlags = (CameraClearFlags)(2);
				((Camera)(_uiCamera)).backgroundColor = (new Color(1913848805, 1913848805, 1913848805, 1913848805));
				((Camera)(_uiCamera)).rect = (new Rect(1913848805, 1913848805, 1908845755, 1908845755));
				((Camera)(_uiCamera)).targetTexture = (RenderTexture)(_uiTex);
				try
				{
					switch (0)
					{
					}
					((Camera)(_uiCamera)).Render();
					UIBlur.ReleaseRendererTargets((ScriptableRenderer)(((UniversalAdditionalCameraData)(universalAdditionalCameraData)).scriptableRenderer));
					_uiCaptured = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				}
				finally
				{
					num = 2;
					while (true)
					{
						switch (num)
						{
						case 3:
							((Camera)(_uiCamera)).rect = (rect);
							((Camera)(_uiCamera)).targetTexture = (RenderTexture)(renderTexture);
							((Camera)(_uiCamera)).clearFlags = (CameraClearFlags)((int)cameraClearFlags);
							((Camera)(_uiCamera)).backgroundColor = (color);
							goto IL_030d;
						case 0:
							((UniversalAdditionalCameraData)(universalAdditionalCameraData)).renderType = (CameraRenderType)((int)cameraRenderType);
							((UniversalAdditionalCameraData)(universalAdditionalCameraData)).SetRenderer((num2));
							((UniversalAdditionalCameraData)(universalAdditionalCameraData)).requiresDepthOption = (CameraOverrideOption)((int)cameraOverrideOption);
							((UniversalAdditionalCameraData)(universalAdditionalCameraData)).requiresColorOption = (CameraOverrideOption)((int)cameraOverrideOption2);
							goto end_IL_0237;
						case 1:
							if ((UnityEngine.Object)(universalAdditionalCameraData) != (UnityEngine.Object)(null))
							{
								num = 0;
								break;
							}
							goto end_IL_0237;
						default:
							{
								if ((UnityEngine.Object)(_uiCamera) != (UnityEngine.Object)(null))
								{
									num = 3;
									break;
								}
								goto IL_030d;
							}
							IL_030d:
							num = 1;
							break;
						}
						continue;
						end_IL_0237:
						break;
					}
				}
			}
			}
			num = 1;
		}
	}

	private static void ReleaseRendererTargets(ScriptableRenderer renderer)
	{
		if (renderer == null)
		{
			return;
		}
		int num = 0;
		MethodInfo methodInfo = default;
		while (true)
		{
			switch (num)
			{
			case 4:
				return;
			case 3:
			{
				MethodInfo methodInfo2 = s_ReleaseRenderTargetsMethod;
				if ((object)methodInfo2 == null)
				{
					methodInfo = methodInfo2;
					num = 4;
				}
				else
				{
					methodInfo = methodInfo2;
					num = 2;
				}
				break;
			}
			default:
				if (s_ReleaseRenderTargetsMethod == null)
				{
					num = 1;
					break;
				}
				goto IL_0025;
			case 1:
				s_ReleaseRenderTargetsMethod = typeof(ScriptableRenderer).GetMethod("ReleaseRenderTargets", (BindingFlags)36);
				goto IL_0025;
			case 2:
				{
					methodInfo.Invoke(renderer, null);
					return;
				}
				IL_0025:
				num = 3;
				break;
			}
		}
	}

	private static int GetRendererIndex(UniversalAdditionalCameraData data)
	{
				goto __obf_state_27_default;
		__obf_state_27_3:
			s_RendererIndexField = typeof(UniversalAdditionalCameraData).GetField("m_RendererIndex", (BindingFlags)36);
			goto IL_007a;
		__obf_state_27_default:
			if (s_RendererIndexField == null)
			{
				goto __obf_state_27_3;
			}
			goto IL_007a;
		__obf_state_27_0:
			if (!(s_RendererIndexField != null))
			{
				return -1;
			}
			goto __obf_state_27_1;
		__obf_state_27_1:
			{
				return (int)s_RendererIndexField.GetValue(data);
			}
		IL_007a:
			goto __obf_state_27_0;


	}

	private unsafe void DoCapture(bool withUI)
	{
				goto __obf_state_28_default;
		__obf_state_28_0:
			((UIBlur)(this)).EnsureRT(ref CaptureTexture, (string)("UIBlur Texture"), (0), (RenderTextureFormat)(7));
			if ((UnityEngine.Object)(_captureCameraObj) != (UnityEngine.Object)(null))
			{
				goto __obf_state_28_5;
			}
			goto IL_003e;
		__obf_state_28_default:
			if ((UnityEngine.Object)(_image) != (UnityEngine.Object)(null))
			{
				goto __obf_state_28_4;
			}
			goto IL_014c;
		__obf_state_28_4:
			((Behaviour)(_image)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			goto IL_014c;
		__obf_state_28_2:
			((UIBlur)(this)).CaptureUIToTexture();
			goto IL_0141;
		__obf_state_28_3:
			if ((UnityEngine.Object)(_uiCamera) != (UnityEngine.Object)(null))
			{
				goto __obf_state_28_2;
			}
			goto IL_0141;
		__obf_state_28_5:
			((GameObject)(_captureCameraObj)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			goto IL_003e;
		__obf_state_28_1:
			if (IncludeUI)
			{
				goto __obf_state_28_3;
			}
			goto IL_0141;
		__obf_state_28_7:
			{
				((UIBlur)(this)).SyncCaptureCameraToMain();
				((HashSet<UIBlur>)(_capturing)).Add((UIBlur)(this));
				_hasCaptured = (byte)(0) != 0;
				CameraCaptureBridge.RemoveCaptureAction((Camera)(_captureCamera), (Action<RenderTargetIdentifier, CommandBuffer>)(new Action<RenderTargetIdentifier, CommandBuffer>(Action)));
				CameraCaptureBridge.AddCaptureAction((Camera)(_captureCamera), (Action<RenderTargetIdentifier, CommandBuffer>)(new Action<RenderTargetIdentifier, CommandBuffer>(Action)));
				return;
			}
		IL_003e:
			goto __obf_state_28_7;
		IL_0141:
			goto __obf_state_28_0;
		IL_014c:
			if (withUI)
			{
				goto __obf_state_28_1;
			}
			goto IL_0141;


	}

	private void Action(RenderTargetIdentifier identifier, CommandBuffer cmd)
	{
		int num = 7;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			switch (num)
			{
			default:
				num = ((UnityEngine.Object)(_captureCamera) == (UnityEngine.Object)(null) ? 8 : 0);
				break;
			case 6:
				((CommandBuffer)(cmd)).Blit(((RenderTargetIdentifier)(SceneTempId)), ((Texture)(CaptureTexture)));
				goto IL_01f7;
			case 9:
				((CommandBuffer)(cmd)).Blit((Texture)(CaptureTexture), ((RenderTargetIdentifier)(num2)), (Material)(_blitMat), (1));
				((CommandBuffer)(cmd)).Blit(((RenderTargetIdentifier)(num2)), ((Texture)(CaptureTexture)), (Material)(_blitMat), (2));
				num3 += 1;
				goto IL_023f;
			case 0:
				num2 = Shader.PropertyToID((string)("TempRT"));
				((CommandBuffer)(cmd)).GetTemporaryRT((num2), ((int)((float)((Camera)(_captureCamera)).pixelWidth * DownSample)), ((int)((float)((Camera)(_captureCamera)).pixelHeight * DownSample)), (0));
				((CommandBuffer)(cmd)).GetTemporaryRT((SceneTempId), (((Camera)(_captureCamera)).pixelWidth), (((Camera)(_captureCamera)).pixelHeight), (0), (FilterMode)(ExprUtility.Xor((-2097817526), (-2097817525))), (RenderTextureFormat)(7));
				((CommandBuffer)(cmd)).Blit((identifier), ((RenderTargetIdentifier)(SceneTempId)));
				if (IncludeUI)
				{
					num = 5;
					break;
				}
				goto IL_024a;
			case 8:
				_hasCaptured = (byte)(1) != 0;
				UnityEngine.Debug.LogWarning(("captureCamera已被销毁,UI模糊失效"));
				return;
			case 3:
				((CommandBuffer)(cmd)).ReleaseTemporaryRT((SceneTempId));
				num3 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_023f;
			case 5:
				if ((UnityEngine.Object)(_uiTex) != (UnityEngine.Object)(null))
				{
					num = 1;
					break;
				}
				goto IL_024a;
			case 1:
				((Material)(_blitMat)).SetTexture((UITexId), (Texture)(_uiTex));
				((CommandBuffer)(cmd)).Blit(((RenderTargetIdentifier)(SceneTempId)), ((Texture)(CaptureTexture)), (Material)(_blitMat), (ExprUtility.Add((2018297415), (-2018297411))));
				goto IL_01f7;
			case 4:
				num = ((num3 >= BlurIteration) ? 2 : 9);
				break;
			case 2:
				{
					((CommandBuffer)(cmd)).Blit((Texture)(CaptureTexture), ((RenderTargetIdentifier)(num2)), (Material)(_blitMat), (3));
					((CommandBuffer)(cmd)).Blit(((RenderTargetIdentifier)(num2)), ((Texture)(CaptureTexture)));
					((CommandBuffer)(cmd)).ReleaseTemporaryRT((num2));
					_hasCaptured = (byte)(1) != 0;
					return;
				}
				IL_023f:
				num = 4;
				break;
				IL_01f7:
				num = 3;
				break;
				IL_024a:
				num = 6;
				break;
			}
		}
	}

	private void PostCapture()
	{
		_hasCaptured = (byte)(0) != 0;
		((HashSet<UIBlur>)(_capturing)).Remove((UIBlur)(this));
		CameraCaptureBridge.RemoveCaptureAction((Camera)(_captureCamera), (Action<RenderTargetIdentifier, CommandBuffer>)(new Action<RenderTargetIdentifier, CommandBuffer>(Action)));
		UIBlur.ReleaseCaptureCameraIfIdle();
	}

	private static void ReleaseCaptureCameraIfIdle()
	{
				goto __obf_state_29_default;
		__obf_state_29_2:
			((GameObject)(_captureCameraObj)).SetActive((((byte)(0))) != 0);
			return;
		__obf_state_29_default:
			if (((HashSet<UIBlur>)(_capturing)).Count == 0)
			{
				goto __obf_state_29_1;
			}
			return;
		__obf_state_29_1:
			if ((UnityEngine.Object)(_captureCameraObj) != (UnityEngine.Object)(null))
			{
				goto __obf_state_29_2;
			}
			return;


	}

	private void EnsureRT(ref RenderTexture rt, string name, int depth, RenderTextureFormat format)
	{
				goto __obf_state_30_default;
		__obf_state_30_default:
			if (!(UnityEngine.Object)(rt) != (UnityEngine.Object)(null))
			{
				goto __obf_state_30_2;
			}
			return;
		__obf_state_30_2:
			if ((UnityEngine.Object)(_captureCamera) == (UnityEngine.Object)(null))
			{
				return;
			}
			goto __obf_state_30_0;
		__obf_state_30_0:
			rt = new RenderTexture(((Camera)(_captureCamera)).pixelWidth, ((Camera)(_captureCamera)).pixelHeight, depth, format);
			((UnityEngine.Object)(rt)).name = (string)(name);
			return;


	}

	private unsafe void ReleaseTextures()
	{
				goto __obf_state_31_default;
		__obf_state_31_default:
			if ((UnityEngine.Object)(_mat) != (UnityEngine.Object)(null))
			{
				goto __obf_state_31_2;
			}
			goto IL_0047;
		__obf_state_31_2:
			((Material)(_mat)).SetTexture((CaptureTexId), (Texture)(null));
			goto IL_0047;
		__obf_state_31_1:
			{
				UIBlur.DetachTargetTexture((Camera)(_uiCamera), (RenderTexture)(CaptureTexture));
				UIBlur.DetachTargetTexture((Camera)(_uiCamera), (RenderTexture)(_uiTex));
				UIBlur.DetachTargetTexture((Camera)(_captureCamera), (RenderTexture)(CaptureTexture));
				UIBlur.DetachTargetTexture((Camera)(_captureCamera), (RenderTexture)(_uiTex));
				UIBlur.DestroyRT(ref CaptureTexture);
				UIBlur.DestroyRT(ref _uiTex);
				_uiCaptured = (byte)(0) != 0;
				return;
			}
		IL_0047:
			goto __obf_state_31_1;


	}

	private static void DetachTargetTexture(Camera camera, RenderTexture rt)
	{
				goto __obf_state_32_default;
		__obf_state_32_3:
			if ((UnityEngine.Object)(rt) != (UnityEngine.Object)(null))
			{
				goto __obf_state_32_1;
			}
			return;
		__obf_state_32_default:
			if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
			{
				goto __obf_state_32_3;
			}
			return;
		__obf_state_32_2:
			((Camera)(camera)).targetTexture = (RenderTexture)(null);
			return;
		__obf_state_32_1:
			if ((UnityEngine.Object)(((Camera)(camera)).targetTexture) == (UnityEngine.Object)(rt))
			{
				goto __obf_state_32_2;
			}
			return;


	}

	private static void DestroyRT(ref RenderTexture rt)
	{
				goto __obf_state_33_default;
		__obf_state_33_default:
			if ((UnityEngine.Object)(rt) != (UnityEngine.Object)(null))
			{
				goto __obf_state_33_0;
			}
			return;
		__obf_state_33_0:
			if ((UnityEngine.Object)(RenderTexture.active) == (UnityEngine.Object)(rt))
			{
				goto __obf_state_33_1;
			}
			goto IL_0061;
		__obf_state_33_1:
			RenderTexture.active = (RenderTexture)(null);
			goto IL_0061;
		__obf_state_33_2:
			{
				UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(rt));
				rt = null;
				return;
			}
		IL_0061:
			goto __obf_state_33_2;


	}
}
