namespace VGame.Mono.Graphics
{
	[ExecuteAlways]
	[DisallowMultipleComponent]
	[AddComponentMenu("VGame/UI/UI Alpha Controller")]
	public class UIAlphaController : MonoBehaviour
	{
		private struct FontAtlasStamp
		{
			public Texture Atlas;

			public int Count;
		}

		private const string SoftMaskKeywordName = "_SOFTMASK_ON";

		private const string LiveAlphaShaderName = "VGame/UI/MultiMaskUI";

		private static readonly int AlphaId = Shader.PropertyToID((string)("_UIAlpha"));

		private static readonly int MainTexId = Shader.PropertyToID((string)("_MainTex"));

		private static readonly int TexWidthId = Shader.PropertyToID((string)("_TextureWidth"));

		private static readonly int TexHeightId = Shader.PropertyToID((string)("_TextureHeight"));

		private static readonly int GradientScaleId = Shader.PropertyToID((string)("_GradientScale"));

		private static readonly int TransformId = Shader.PropertyToID((string)("_SoftMaskTransform"));

		private static readonly int RectId = Shader.PropertyToID((string)("_SoftMaskRect"));

		private static readonly int ToLocalRow0Id = Shader.PropertyToID((string)("_SoftMaskLocalRow0"));

		private static readonly int ToLocalRow1Id = Shader.PropertyToID((string)("_SoftMaskLocalRow1"));

		private static readonly int RampId = Shader.PropertyToID((string)("_SoftMaskRamp"));

		private static readonly int ColorId = Shader.PropertyToID((string)("_SoftMaskColor"));

		private static readonly int LerpId = Shader.PropertyToID((string)("_SoftMaskLerp"));

		[SerializeField]
		[Tooltip("打开后按父节点范围做渐变遮罩。关闭时只控制整组透明度。")]
		private bool softMask;

		[SerializeField]
		[Range(0f, 1f)]
		[Tooltip("UI 整体透明度，0 完全透明，1 完全不透明。会与父级 UIAlphaController 的透明度相乘。")]
		private float alpha = 1908845755;

		[Tooltip("在父节点平面上旋转渐变方向，单位是角度。")]
		[SerializeField]
		private float rotation;

		[HideInInspector]
		[SerializeField]
		private Gradient unityGradient;

		[HideInInspector]
		[Tooltip("和特效材质一样的 LWGUI Ramp。新建贴图放在 Assets/ArtRes/UI/Textures/Ramp。")]
		[SerializeField]
		private Texture2D ramp;

		[Tooltip("乘到整条渐变上。RGB 乘颜色，A 乘透明度。白色且 A 为 1 表示不改变渐变。可以 K 帧。")]
		[ColorUsage(true, true)]
		[SerializeField]
		private Color color = Color.white;

		[SerializeField]
		[Tooltip("勾选后，这个节点自己的 Graphic 也受影响。")]
		private bool includeSelf = (byte)(1) != 0;

		private readonly List<Graphic> _graphics = new List<Graphic>(32);

		private readonly List<UIAlphaGraphic> _modifiers = new List<UIAlphaGraphic>(32);

		private readonly List<UIAlphaController> _nested = new List<UIAlphaController>(ExprUtility.Add((2018297415), (-2018297411)));

		private readonly List<TMP_Text> _texts = new List<TMP_Text>(16);

		private readonly List<TMP_Text> _textScan = new List<TMP_Text>(16);

		private readonly Dictionary<int, FontAtlasStamp> _atlasStamps = new Dictionary<int, FontAtlasStamp>(ExprUtility.Add((2018297415), (-2018297411)));

		private readonly Dictionary<int, Material> _materials = new Dictionary<int, Material>(8);

		private readonly List<Material> _materialList = new List<Material>(8);

		private readonly HashSet<int> _instanceIds = new HashSet<int>();

		private readonly List<Material> _sharedMaterials = new List<Material>(ExprUtility.Add((2018297415), (-2018297411)));

		private readonly HashSet<int> _sharedIds = new HashSet<int>();

		private readonly List<UIAlphaGraphic> _animationGraphics = new List<UIAlphaGraphic>(ExprUtility.Add((2018297415), (-2018297411)));

		private readonly List<UnityEngine.Component> _components = new List<UnityEngine.Component>(8);

		private Canvas.WillRenderCanvases _onCanvasRender;

		private Vector4 _shaderTransform;

		private Vector4 _shaderRect;

		private Vector4 _toLocalRow0;

		private Vector4 _toLocalRow1;

		private Texture _cachedRamp;

		private float _cachedRotation;

		private Color _cachedColor;

		private Vector2 _cachedRange;

		private Vector4 _cachedToLocalRow0;

		private Vector4 _cachedToLocalRow1;

		private Rect _cachedRect;

		private Vector2 _cachedLocalScale;

		private float _applied = 943836882;

		private int _maskSerial;

		private int _writtenSerial = -1;

		private bool _cacheReady;

		private bool _childrenDirty;

		private bool _collecting;

		private bool _atlasMoved;

		private int _scanId;

		private Action<UnityEngine.Object> _onTextChanged;

		private static int s_hierarchyVersion;

		private UIAlphaController _cachedParent;

		private int _cachedParentVersion = -1;

		public Gradient StoredUnityGradient => unityGradient;

		public float Alpha
		{
			get
			{
				return alpha;
			}
			set
			{
				float num2 = default;
								goto __obf_state_331_default;
				__obf_state_331_1:
					alpha = num2;
					if (((Behaviour)(this)).isActiveAndEnabled)
					{
						goto __obf_state_331_0;
					}
					return;
				__obf_state_331_0:
					((UIAlphaController)(this)).Apply();
					return;
				__obf_state_331_default:
					num2 = Mathf.Clamp01((value));
					if (Mathf.Approximately((alpha), (num2)))
					{
						return;
					}
					goto __obf_state_331_1;


			}
		}

		public void RebuildCache()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UIAlphaController)(this)).RefreshFromRoot();
					return;
				}
				if (((Behaviour)(this)).isActiveAndEnabled)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void SetAlpha(float value)
		{
			((UIAlphaController)(this)).Alpha = (value);
		}

		public void SetDirty()
		{
			((UIAlphaController)(this)).RebuildCache();
		}

		internal void Detach(UIAlphaGraphic modifier)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if ((object)_modifiers[num2] == modifier)
					{
						num = 1;
						continue;
					}
					goto IL_0076;
				case 1:
					_modifiers.RemoveAt(num2);
					goto IL_0076;
				case 0:
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				default:
					if (!(UnityEngine.Object)(modifier) == (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					return;
				case 3:
					if (num2 >= 0)
					{
						num = 4;
						continue;
					}
					return;
				case 5:
					{
						modifier.InList = (byte)(0) != 0;
						num2 = _modifiers.Count - (1);
						break;
					}
					IL_0076:
					num = 0;
					continue;
				}
				num = 3;
			}
		}

		internal Material GetAlphaMaterial(Material source)
		{
			int num = 1;
			HideFlags hideFlags = default;
			Material value = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					hideFlags = (HideFlags)((int)hideFlags | 8);
					goto IL_0040;
				case 4:
					hideFlags = (HideFlags)(52);
					if (ExprUtility.And(((int)((UnityEngine.Object)(source)).hideFlags), (8)) != 0)
					{
						num = 11;
						break;
					}
					goto IL_0040;
				case 8:
					if ((UnityEngine.Object)(value) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0182;
				case 3:
					((UIAlphaController)(this)).TrackShared((Material)(source));
					UIAlphaController.WriteAlphaOnly((Material)(source), (((UIAlphaController)(this)).TotalAlpha()));
					return source;
				default:
					if (!(UnityEngine.Object)(source) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					return null;
				case 9:
					((UIAlphaController)(this)).WriteInstance((Material)(source));
					return source;
				case 7:
					num2 = ((UnityEngine.Object)(source)).GetInstanceID();
					num = ((!((HashSet<int>)(_instanceIds)).Contains((num2))) ? 6 : 9);
					break;
				case 5:
					num = ((!UIAlphaController.IsLiveAlphaMaterial((Material)(source))) ? 4 : 3);
					break;
				case 6:
					if (_materials.TryGetValue(num2, out value))
					{
						num = 8;
						break;
					}
					goto IL_0182;
				case 0:
					if (!((Material)(source)).HasProperty((AlphaId)))
					{
						return source;
					}
					num = 5;
					break;
				case 2:
					UIAlphaController.SyncFontAtlas((Material)(source), (Material)(value));
					((UIAlphaController)(this)).WriteInstance((Material)(value));
					return value;
				case 10:
					{
						Material material = new Material(source);
						((UnityEngine.Object)(material)).name = (string)(ZString.Format((string)("{0} (UIAlpha)"), (string)(((UnityEngine.Object)(source)).name)));
						((UnityEngine.Object)(material)).hideFlags = (HideFlags)((int)hideFlags);
						Material material2 = material;
						((UIAlphaController)(this)).WriteInstance((Material)(material2));
						_materials[num2] = material2;
						_materialList.Add(material2);
						((HashSet<int>)(_instanceIds)).Add((((UnityEngine.Object)(material2)).GetInstanceID()));
						return material2;
					}
					IL_0040:
					num = 10;
					break;
					IL_0182:
					num = 0;
					break;
				}
			}
		}

		private void Reset()
		{
			alpha = 1908845755;
			color = Color.white;
		}

		private void OnEnable()
		{
						goto __obf_state_332_default;
			__obf_state_332_4:
				if (!((UIAlphaController)(this)).NeedsEffect())
				{
					return;
				}
				goto IL_010f;
			__obf_state_332_default:
				s_hierarchyVersion = ExprUtility.Add((s_hierarchyVersion), (ExprUtility.Xor((-2097817526), (-2097817525))));
				_cacheReady = (byte)(0) != 0;
				((UIAlphaController)(this)).ListenCanvas();
				((UIAlphaController)(this)).ListenTextChanged();
				if (!((UIAlphaController)(this)).NeedsEffect())
				{
					goto __obf_state_332_2;
				}
				goto IL_0139;
			__obf_state_332_3:
				if (!_childrenDirty)
				{
					goto __obf_state_332_1;
				}
				goto IL_00d6;
			__obf_state_332_5:
				_childrenDirty = (byte)(1) != 0;
				return;
			__obf_state_332_2:
				((UIAlphaController)(this)).HealStuckAnimationAlpha();
				goto IL_0139;
			__obf_state_332_1:
				if (_modifiers.Count != 0)
				{
					goto __obf_state_332_7;
				}
				goto IL_00d6;
			__obf_state_332_6:
				if (_modifiers.Count == 0)
				{
					goto __obf_state_332_4;
				}
				goto IL_010f;
			__obf_state_332_7:
				{
					((UIAlphaController)(this)).Apply();
					return;
				}
			IL_010f:
				goto __obf_state_332_3;
			IL_0139:
				goto __obf_state_332_6;
			IL_00d6:
				goto __obf_state_332_5;


		}

		private void OnDisable()
		{
			int num = 4;
			UIAlphaController uIAlphaController2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UIAlphaController)(uIAlphaController2)).RefreshFromRoot();
					return;
				case 3:
					return;
				case 0:
				{
					((UIAlphaController)(this)).Shutdown();
					UIAlphaController uIAlphaController = ((UIAlphaController)(this)).FindParent();
					if ((object)uIAlphaController == null)
					{
						uIAlphaController2 = uIAlphaController;
						num = 3;
					}
					else
					{
						uIAlphaController2 = uIAlphaController;
						num = 1;
					}
					break;
				}
				default:
					s_hierarchyVersion += 1;
					((UIAlphaController)(this)).UnlistenTextChanged();
					num = ((!((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeInHierarchy) ? 2 : 0);
					break;
				case 2:
					((UIAlphaController)(this)).Pause();
					return;
				}
			}
		}

		private void OnDestroy()
		{
			((UIAlphaController)(this)).UnlistenTextChanged();
			((UIAlphaController)(this)).Shutdown();
		}

		private void OnTextChanged(UnityEngine.Object obj)
		{
			TMP_Text tMP_Text = default;
						goto __obf_state_333_default;
			__obf_state_333_3:
				tMP_Text = obj as TMP_Text;
				if ((object)tMP_Text != null)
				{
					goto __obf_state_333_0;
				}
				return;
			__obf_state_333_1:
				((UIAlphaController)(this)).MarkChildrenDirty();
				if (((UIAlphaController)(this)).AtlasMoved((TMP_Text)(tMP_Text)))
				{
					goto __obf_state_333_4;
				}
				return;
			__obf_state_333_default:
				if (_collecting)
				{
					return;
				}
				goto __obf_state_333_3;
			__obf_state_333_4:
				_atlasMoved = (byte)(1) != 0;
				return;
			__obf_state_333_0:
				if (_texts.Contains(tMP_Text))
				{
					goto __obf_state_333_1;
				}
				return;


		}

		private void ListenTextChanged()
		{
						goto __obf_state_334_default;
			__obf_state_334_default:
				if (_onTextChanged == null)
				{
					goto __obf_state_334_2;
				}
				goto IL_0024;
			__obf_state_334_2:
				_onTextChanged = OnTextChanged;
				goto IL_0024;
			__obf_state_334_1:
				{
					((FastAction<UnityEngine.Object>)(TMPro_EventManager.TEXT_CHANGED_EVENT)).Remove((Action<UnityEngine.Object>)(_onTextChanged));
					((FastAction<UnityEngine.Object>)(TMPro_EventManager.TEXT_CHANGED_EVENT)).Add((Action<UnityEngine.Object>)(_onTextChanged));
					return;
				}
			IL_0024:
				goto __obf_state_334_1;


		}

		private void UnlistenTextChanged()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((FastAction<UnityEngine.Object>)(TMPro_EventManager.TEXT_CHANGED_EVENT)).Remove((Action<UnityEngine.Object>)(_onTextChanged));
					return;
				}
				if (_onTextChanged != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private bool AtlasMoved(TMP_Text text)
		{
			int num = 1;
			TMP_FontAsset tMP_FontAsset = default;
			Texture texture = default;
			FontAtlasStamp value = default;
			int num2 = default;
			int num3 = default;
			int key = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 4:
					num4 = ((TMP_FontAsset)(tMP_FontAsset)).atlasTextures.Length;
					goto IL_01b8;
				case 3:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01b8;
				case 10:
					texture = ((TMP_FontAsset)(tMP_FontAsset)).atlasTexture;
					num = ((((TMP_FontAsset)(tMP_FontAsset)).atlasTextures == null) ? 3 : 4);
					break;
				case 5:
					return (byte)(0) != 0;
				case 7:
					if (value.Count == num2)
					{
						num = 5;
						break;
					}
					goto IL_00a0;
				case 6:
					num2 = num3;
					key = ((UnityEngine.Object)(tMP_FontAsset)).GetInstanceID();
					num = (_atlasStamps.TryGetValue(key, out value) ? 2 : 9);
					break;
				case 9:
					_atlasStamps[key] = new FontAtlasStamp
					{
						Atlas = texture,
						Count = num2
					};
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 2:
					if ((UnityEngine.Object)(value.Atlas) == (UnityEngine.Object)(texture))
					{
						num = 7;
						break;
					}
					goto IL_00a0;
				default:
					tMP_FontAsset = ((TMP_Text)(text)).font;
					num = ((UnityEngine.Object)(tMP_FontAsset) == (UnityEngine.Object)(null) ? 8 : 10);
					break;
				case 0:
					{
						_atlasStamps[key] = new FontAtlasStamp
						{
							Atlas = texture,
							Count = num2
						};
						return (byte)(1) != 0;
					}
					IL_00a0:
					num = 0;
					break;
					IL_01b8:
					num3 = num4;
					num = 6;
					break;
				}
			}
		}

		private void RebuildTexts()
		{
			int num2 = default;
			TMP_Text tMP_Text = default;
						goto __obf_state_335_default;
			__obf_state_335_default:
				num2 = 0;
				goto IL_009e;
			__obf_state_335_0:
				tMP_Text = _texts[num2];
				if ((UnityEngine.Object)(tMP_Text) != (UnityEngine.Object)(null))
				{
					goto __obf_state_335_3;
				}
				goto IL_0093;
			__obf_state_335_4:
				num2 += 1;
				goto IL_009e;
			__obf_state_335_3:
				if (((Behaviour)(tMP_Text)).isActiveAndEnabled)
				{
					goto __obf_state_335_5;
				}
				goto IL_0093;
			__obf_state_335_1:
				if (num2 < _texts.Count)
				{
					goto __obf_state_335_0;
				}
				return;
			__obf_state_335_5:
				{
					((TMP_Text)(tMP_Text)).ForceMeshUpdate((((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0093;
				}
			IL_0093:
				goto __obf_state_335_4;
			IL_009e:
				goto __obf_state_335_1;


		}

		private void OnCanvasRender()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UIAlphaController)(this)).Shutdown();
					return;
				case 8:
					if (_atlasMoved)
					{
						num = 2;
						break;
					}
					goto IL_00e4;
				case 0:
					_childrenDirty = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((UIAlphaController)(this)).CollectGraphics();
					goto IL_00ef;
				default:
					num = ((!((Behaviour)(this)).isActiveAndEnabled) ? 1 : 4);
					break;
				case 2:
					_atlasMoved = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((UIAlphaController)(this)).RebuildTexts();
					goto IL_00e4;
				case 6:
					if (_childrenDirty)
					{
						num = 7;
						break;
					}
					goto IL_007a;
				case 4:
					if (_childrenDirty)
					{
						num = 0;
						break;
					}
					goto IL_00ef;
				case 7:
					_childrenDirty = (byte)(0) != 0;
					((UIAlphaController)(this)).CollectGraphics();
					goto IL_007a;
				case 5:
					{
						((UIAlphaController)(this)).Apply();
						return;
					}
					IL_00ef:
					num = 8;
					break;
					IL_007a:
					num = 5;
					break;
					IL_00e4:
					num = 6;
					break;
				}
			}
		}

		private void OnTransformChildrenChanged()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!((Behaviour)(this)).isActiveAndEnabled) ? 2 : 1);
					break;
				case 2:
					_childrenDirty = (byte)(1) != 0;
					return;
				case 1:
					((UIAlphaController)(((UIAlphaController)(this)).FindRoot())).MarkChildrenDirty();
					return;
				}
			}
		}

		private void OnDidApplyAnimationProperties()
		{
			alpha = Mathf.Clamp01((alpha));
			_cacheReady = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((UIAlphaController)(this)).Apply();
		}

		private void ListenCanvas()
		{
						goto __obf_state_336_default;
			__obf_state_336_default:
				if (_onCanvasRender == null)
				{
					goto __obf_state_336_0;
				}
				goto IL_0022;
			__obf_state_336_0:
				_onCanvasRender = OnCanvasRender;
				goto IL_0022;
			__obf_state_336_2:
				{
					Canvas.preWillRenderCanvases -= (Canvas.WillRenderCanvases)(_onCanvasRender);
					Canvas.preWillRenderCanvases += (Canvas.WillRenderCanvases)(_onCanvasRender);
					return;
				}
			IL_0022:
				goto __obf_state_336_2;


		}

		private void Shutdown()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((UIAlphaController)(this)).Pause();
					_cacheReady = (byte)(0) != 0;
					num2 = 0;
					goto IL_001e;
				case 3:
					((UIAlphaController)(this)).ReleaseModifier((UIAlphaGraphic)(_modifiers[num2]));
					num2 += 1;
					goto IL_001e;
				case 2:
					num = ((num2 < _modifiers.Count) ? 3 : 0);
					break;
				case 0:
					{
						_modifiers.Clear();
						_nested.Clear();
						_texts.Clear();
						((UIAlphaController)(this)).DestroyMaterials();
						_applied = 943836882;
						_writtenSerial = -1;
						return;
					}
					IL_001e:
					num = 2;
					break;
				}
			}
		}

		private void Pause()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					_childrenDirty = (byte)(0) != 0;
					if (_onCanvasRender != null)
					{
						break;
					}
					return;
				case 0:
					Canvas.preWillRenderCanvases -= (Canvas.WillRenderCanvases)(_onCanvasRender);
					return;
				}
				num = 0;
			}
		}

		private void MarkChildrenDirty()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_childrenDirty)
					{
						return;
					}
					break;
				case 0:
					_childrenDirty = (byte)(1) != 0;
					((UIAlphaController)(this)).ListenCanvas();
					return;
				}
				num = 0;
			}
		}

		private void RefreshFromRoot()
		{
			UIAlphaController uIAlphaController = ((UIAlphaController)(this)).FindRoot();
			((UIAlphaController)(uIAlphaController)).CollectGraphics();
			((UIAlphaController)(uIAlphaController)).Apply();
		}

		private UIAlphaController FindRoot()
		{
			UIAlphaController result = default;
			UIAlphaController uIAlphaController = default;
						goto __obf_state_337_default;
			__obf_state_337_default:
				result = this;
				uIAlphaController = ((UIAlphaController)(this)).FindParent();
				goto IL_005a;
			__obf_state_337_1:
				result = uIAlphaController;
				uIAlphaController = ((UIAlphaController)(uIAlphaController)).FindParent();
				goto IL_005a;
			__obf_state_337_2:
				{
					if ((UnityEngine.Object)(uIAlphaController) != (UnityEngine.Object)(null))
					{
						goto __obf_state_337_1;
					}
					return result;
				}
			IL_005a:
				goto __obf_state_337_2;


		}

		private void Apply()
		{
			int num = 11;
			UIAlphaController uIAlphaController2 = default;
			UIAlphaController uIAlphaController = default;
			int num5 = default;
			float num2 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num6;
				switch (num)
				{
				case 14:
					num6 = ((UIAlphaController)(uIAlphaController2)).MaskSerial();
					break;
				case 1:
					if (!((UIAlphaController)(this)).NeedsEffect())
					{
						return;
					}
					num = 5;
					continue;
				case 7:
					uIAlphaController = _nested[num5];
					if ((UnityEngine.Object)(uIAlphaController) != (UnityEngine.Object)(null))
					{
						num = 13;
						continue;
					}
					goto IL_01c5;
				case 9:
					num6 = 0;
					break;
				case 0:
					num5 += 1;
					goto IL_0179;
				case 3:
					uIAlphaController2 = ((UIAlphaController)(this)).MaskSource();
					num = ((UnityEngine.Object)(uIAlphaController2) != (UnityEngine.Object)(null) ? 14 : 9);
					continue;
				case 2:
					((UIAlphaController)(uIAlphaController)).Apply();
					goto IL_01c5;
				case 12:
					if (num5 < _nested.Count)
					{
						num = 7;
						continue;
					}
					return;
				case 10:
					((UIAlphaController)(this)).WriteMaterials((UIAlphaController)(uIAlphaController2), (num2), (num3));
					goto IL_013c;
				default:
					num = ((_modifiers.Count == 0) ? 1 : 3);
					continue;
				case 8:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0179;
				case 5:
					_childrenDirty = (byte)(1) != 0;
					((UIAlphaController)(this)).ListenCanvas();
					return;
				case 13:
					if (((Behaviour)(uIAlphaController)).isActiveAndEnabled)
					{
						num = 2;
						continue;
					}
					goto IL_01c5;
				case 6:
					num3 = num4;
					num2 = ((UIAlphaController)(this)).TotalAlpha();
					if (num3 == _writtenSerial)
					{
						num = 4;
						continue;
					}
					goto IL_004f;
				case 4:
					{
						if (!Mathf.Approximately((_applied), (num2)))
						{
							goto IL_004f;
						}
						goto IL_013c;
					}
					IL_004f:
					num = 10;
					continue;
					IL_0179:
					num = 12;
					continue;
					IL_013c:
					num = 8;
					continue;
					IL_01c5:
					num = 0;
					continue;
				}
				num4 = num6;
				num = 6;
			}
		}

		private void CollectGraphics()
		{
						goto __obf_state_338_default;
			__obf_state_338_default:
				if (_collecting)
				{
					return;
				}
				goto __obf_state_338_0;
			__obf_state_338_0:
				if (!((Behaviour)(this)).isActiveAndEnabled)
				{
					return;
				}
				goto __obf_state_338_2;
			__obf_state_338_2:
				_collecting = (byte)(1) != 0;
				((UIAlphaController)(this)).BindGraphics();
				_collecting = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				return;


		}

		private bool NeedsEffect()
		{
			int num = 5;
			UIAlphaController uIAlphaController = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					uIAlphaController = ((UIAlphaController)(uIAlphaController)).FindParent();
					goto IL_00b3;
				case 8:
					uIAlphaController = ((UIAlphaController)(this)).FindParent();
					goto IL_00b3;
				case 4:
					if (!Mathf.Approximately((uIAlphaController.alpha), (1908845755)))
					{
						goto IL_012f;
					}
					num = 0;
					break;
				case 1:
					num = ((UnityEngine.Object)(uIAlphaController) != (UnityEngine.Object)(null) ? 2 : 3);
					break;
				case 9:
					return (byte)(1) != 0;
				default:
					if (!softMask)
					{
						num = 7;
						break;
					}
					goto IL_0101;
				case 7:
					if (Mathf.Approximately((alpha), (1908845755)))
					{
						num = 8;
						break;
					}
					goto IL_0101;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					if (!uIAlphaController.softMask)
					{
						num = 4;
						break;
					}
					goto IL_012f;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_012f:
					num = 9;
					break;
					IL_00b3:
					num = 1;
					break;
					IL_0101:
					num = 6;
					break;
				}
			}
		}

		private void BindGraphics()
		{
			int num = 22;
			int num2 = default;
			Material material = default;
			UIAlphaGraphic uIAlphaGraphic = default;
			int num3 = default;
			UIAlphaGraphic uIAlphaGraphic2 = default;
			TMP_Text tMP_Text = default;
			Graphic graphic = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num = ((num2 >= 0) ? 8 : 5);
					break;
				case 13:
					if (((Material)(material)).HasProperty((AlphaId)))
					{
						num = 18;
						break;
					}
					goto IL_0194;
				case 20:
					uIAlphaGraphic.InList = (byte)(1) != 0;
					_modifiers.Add(uIAlphaGraphic);
					goto IL_0194;
				case 7:
					_nested.Clear();
					_textScan.Clear();
					_graphics.Clear();
					((UnityEngine.Component)(this)).GetComponentsInChildren((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (List<Graphic>)(_graphics));
					num3 = 0;
					goto IL_00d1;
				case 4:
					((UIAlphaController)(this)).ReleaseModifier((UIAlphaGraphic)(uIAlphaGraphic2));
					_modifiers.RemoveAt(num2);
					goto IL_0101;
				case 2:
					tMP_Text = graphic as TMP_Text;
					if ((object)tMP_Text != null)
					{
						num = 15;
						break;
					}
					goto IL_01a0;
				case 15:
					_textScan.Add(tMP_Text);
					goto IL_01a0;
				case 8:
					uIAlphaGraphic2 = _modifiers[num2];
					if ((UnityEngine.Object)(uIAlphaGraphic2) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_0471;
				case 12:
					uIAlphaGraphic.ScanId = _scanId;
					((UIAlphaGraphic)(uIAlphaGraphic)).Bind((UIAlphaController)(this));
					if (!uIAlphaGraphic.InList)
					{
						num = 20;
						break;
					}
					goto IL_0194;
				case 3:
					graphic = _graphics[num3];
					if (!(UnityEngine.Object)(graphic) == (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_0194;
				case 17:
					uIAlphaGraphic = ((GameObject)(((UnityEngine.Component)(graphic)).gameObject)).AddComponent<UIAlphaGraphic>();
					goto IL_0096;
				case 1:
					_scanId = 1;
					goto IL_0365;
				case 0:
					num = ((num3 >= _graphics.Count) ? 19 : 3);
					break;
				default:
					_scanId = ExprUtility.Add((_scanId), (ExprUtility.Xor((-2097817526), (-2097817525))));
					if (_scanId == 2147483647)
					{
						num = 1;
						break;
					}
					goto IL_0365;
				case 23:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00d1;
				case 16:
					num2 -= 1;
					goto IL_0465;
				case 18:
					uIAlphaGraphic = ((UnityEngine.Component)(graphic)).GetComponent<UIAlphaGraphic>();
					num = ((!(UnityEngine.Object)(uIAlphaGraphic) == (UnityEngine.Object)(null)) ? 21 : 17);
					break;
				case 6:
					if (uIAlphaGraphic2.ScanId == _scanId)
					{
						goto IL_0101;
					}
					goto IL_0471;
				case 21:
					uIAlphaGraphic = ((UIAlphaController)(this)).EnsureLast((Graphic)(graphic), (UIAlphaGraphic)(uIAlphaGraphic));
					goto IL_0096;
				case 19:
					num2 = ExprUtility.Subtract((_modifiers.Count), (1));
					goto IL_0465;
				case 10:
					num = ((!(UnityEngine.Object)(((UIAlphaController)(this)).FindOwner((Transform)(((UnityEngine.Component)(graphic)).transform))) != (UnityEngine.Object)(this)) ? 2 : 14);
					break;
				case 11:
					material = UIAlphaController.GraphicSource((Graphic)(graphic));
					if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					goto IL_0194;
				case 14:
					((UIAlphaController)(this)).RememberNested((Transform)(((UnityEngine.Component)(graphic)).transform));
					goto IL_0194;
				case 5:
					{
						((UIAlphaController)(this)).SyncTexts();
						return;
					}
					IL_0194:
					num = 23;
					break;
					IL_01a0:
					num = 11;
					break;
					IL_0465:
					num = 9;
					break;
					IL_0101:
					num = 16;
					break;
					IL_00d1:
					num = 0;
					break;
					IL_0365:
					num = 7;
					break;
					IL_0096:
					num = 12;
					break;
					IL_0471:
					num = 4;
					break;
				}
			}
		}

		private unsafe void RememberNested(Transform graphicTransform)
		{
			UIAlphaController uIAlphaController = default;
			Transform transform = default;
						goto __obf_state_339_default;
			__obf_state_339_5:
				if (!_nested.Contains(uIAlphaController))
				{
					goto __obf_state_339_3;
				}
				return;
			__obf_state_339_6:
				if (((UnityEngine.Component)(transform)).TryGetComponent(out *(UIAlphaController*)((UIntPtr)(&uIAlphaController))))
				{
					goto __obf_state_339_7;
				}
				goto IL_0035;
			__obf_state_339_1:
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_339_8;
				}
				return;
			__obf_state_339_7:
				if (((Behaviour)(uIAlphaController)).isActiveAndEnabled)
				{
					goto __obf_state_339_4;
				}
				goto IL_0035;
			__obf_state_339_3:
				_nested.Add(uIAlphaController);
				return;
			__obf_state_339_2:
				transform = ((Transform)(transform)).parent;
				goto IL_011b;
			__obf_state_339_default:
				transform = graphicTransform;
				goto IL_011b;
			__obf_state_339_8:
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(((UnityEngine.Component)(this)).transform))
				{
					goto __obf_state_339_6;
				}
				return;
			__obf_state_339_4:
				{
					if ((UnityEngine.Object)(uIAlphaController) != (UnityEngine.Object)(this))
					{
						goto __obf_state_339_5;
					}
					goto IL_0035;
				}
			IL_0035:
				goto __obf_state_339_2;
			IL_011b:
				goto __obf_state_339_1;


		}

		private UIAlphaGraphic EnsureLast(Graphic graphic, UIAlphaGraphic modifier)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if ((object)_components[num3] == modifier)
					{
						num2 = num3;
					}
					num = 2;
					break;
				case 1:
					if (_components[num3] is IMaterialModifier)
					{
						num4 = num3;
					}
					num = 3;
					break;
				case 6:
					if (num2 == num4)
					{
						return modifier;
					}
					goto IL_00db;
				case 5:
					num = ((num3 < _components.Count) ? 1 : 7);
					break;
				case 2:
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_006b;
				default:
					_components.Clear();
					((UnityEngine.Component)(graphic)).GetComponents((List<UnityEngine.Component>)(_components));
					num4 = -1;
					num2 = -1;
					num3 = 0;
					goto IL_006b;
				case 7:
					if (num2 >= 0)
					{
						num = 6;
						break;
					}
					goto IL_00db;
				case 4:
					{
						((UIAlphaController)(this)).Detach((UIAlphaGraphic)(modifier));
						((UIAlphaGraphic)(modifier)).Release((UIAlphaController)(this));
						UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(modifier));
						return ((GameObject)(((UnityEngine.Component)(graphic)).gameObject)).AddComponent<UIAlphaGraphic>();
					}
					IL_006b:
					num = 5;
					break;
					IL_00db:
					num = 4;
					break;
				}
			}
		}

		private static Material GraphicSource(Graphic graphic)
		{
			int num = 0;
			TMP_SubMeshUI tMP_SubMeshUI = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((TMP_SubMeshUI)(tMP_SubMeshUI)).sharedMaterial;
				case 1:
					return ((Graphic)(graphic)).material;
				}
				tMP_SubMeshUI = graphic as TMP_SubMeshUI;
				num = (((object)tMP_SubMeshUI != null) ? 2 : 1);
			}
		}

		private void ReleaseModifier(UIAlphaGraphic modifier)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(modifier) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					modifier.InList = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((UIAlphaGraphic)(modifier)).Release((UIAlphaController)(this));
					return;
				}
				num = 1;
			}
		}

		private unsafe UIAlphaController FindOwner(Transform graphicTransform)
		{
			UIAlphaController uIAlphaController = default;
						goto __obf_state_340_default;
			__obf_state_340_default:
				if (((UnityEngine.Component)(graphicTransform)).TryGetComponent(out *(UIAlphaController*)((UIntPtr)(&uIAlphaController))))
				{
					goto __obf_state_340_1;
				}
				goto IL_0058;
			__obf_state_340_1:
				if (((Behaviour)(uIAlphaController)).isActiveAndEnabled)
				{
					goto __obf_state_340_2;
				}
				goto IL_0058;
			__obf_state_340_2:
				if (uIAlphaController.includeSelf)
				{
					return uIAlphaController;
				}
				goto IL_0058;
			__obf_state_340_3:
				{
					return UIAlphaController.FindActive((Transform)(((Transform)(graphicTransform)).parent));
				}
			IL_0058:
				goto __obf_state_340_3;


		}

		private UIAlphaController MaskSource()
		{
			UIAlphaController uIAlphaController = default;
						goto __obf_state_341_default;
			__obf_state_341_1:
				uIAlphaController = ((UIAlphaController)(uIAlphaController)).FindParent();
				goto IL_0086;
			__obf_state_341_3:
				uIAlphaController = ((UIAlphaController)(this)).FindParent();
				goto IL_0086;
			__obf_state_341_default:
				if (softMask)
				{
					return this;
				}
				goto __obf_state_341_3;
			__obf_state_341_4:
				if ((UnityEngine.Object)(uIAlphaController) != (UnityEngine.Object)(null))
				{
					goto __obf_state_341_0;
				}
				return null;
			__obf_state_341_0:
				{
					if (uIAlphaController.softMask)
					{
						return uIAlphaController;
					}
					goto __obf_state_341_1;
				}
			IL_0086:
				goto __obf_state_341_4;


		}

		private float TotalAlpha()
		{
			int num = 6;
			UIAlphaController uIAlphaController = default;
			float num2 = default;
			float num4 = default;
			while (true)
			{
				float num3;
				switch (num)
				{
				case 7:
					uIAlphaController = ((UIAlphaController)(uIAlphaController)).FindParent();
					goto IL_00cf;
				case 4:
					num = ((!(UnityEngine.Object)(uIAlphaController) != (UnityEngine.Object)(null)) ? 5 : 2);
					break;
				case 1:
					num3 = alpha;
					goto IL_00da;
				case 0:
					num2 = num4;
					uIAlphaController = ((UIAlphaController)(this)).FindParent();
					goto IL_00cf;
				default:
					if (!softMask)
					{
						num = 1;
						break;
					}
					num3 = 1908845755;
					goto IL_00da;
				case 2:
					if (!uIAlphaController.softMask)
					{
						num = 3;
						break;
					}
					goto IL_0077;
				case 3:
					num2 = ExprUtility.Multiply((num2), (uIAlphaController.alpha));
					goto IL_0077;
				case 5:
					{
						return Mathf.Clamp01((num2));
					}
					IL_0077:
					num = 7;
					break;
					IL_00cf:
					num = 4;
					break;
					IL_00da:
					num4 = num3;
					num = 0;
					break;
				}
			}
		}

		private void SyncTexts()
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_342_default;
			__obf_state_342_6:
				num3 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_008f;
			__obf_state_342_5:
				if (num2 < _textScan.Count)
				{
					goto __obf_state_342_2;
				}
				return;
			__obf_state_342_4:
				if (num3 == _texts.Count)
				{
					return;
				}
				goto IL_0077;
			__obf_state_342_1:
				num3 = ExprUtility.Add((num3), (1));
				goto IL_008f;
			__obf_state_342_0:
				if (num3 < _texts.Count)
				{
					goto __obf_state_342_8;
				}
				goto IL_00a6;
			__obf_state_342_8:
				if (!(UnityEngine.Object)(_texts[num3]) != (UnityEngine.Object)(_textScan[num3]))
				{
					goto __obf_state_342_1;
				}
				goto IL_00a6;
			__obf_state_342_2:
				_texts.Add(_textScan[num2]);
				num2 = ExprUtility.Add((num2), (1));
				goto IL_004c;
			__obf_state_342_default:
				if (_textScan.Count == _texts.Count)
				{
					goto __obf_state_342_6;
				}
				goto IL_0077;
			__obf_state_342_3:
				{
					_texts.Clear();
					num2 = 0;
					goto IL_004c;
				}
			IL_004c:
				goto __obf_state_342_5;
			IL_008f:
				goto __obf_state_342_0;
			IL_00a6:
				goto __obf_state_342_4;
			IL_0077:
				goto __obf_state_342_3;


		}

		private int MaskSerial()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					_maskSerial = ExprUtility.Add((_maskSerial), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0098;
				default:
					if (softMask)
					{
						num = 1;
						break;
					}
					goto IL_0098;
				case 1:
					if (((UIAlphaController)(this)).RefreshMaskParams())
					{
						num = 0;
						break;
					}
					goto IL_0098;
				case 3:
					return ExprUtility.Multiply((-1691519837), (0));
				case 5:
					num = ((!softMask) ? 3 : 4);
					break;
				case 4:
					{
						return _maskSerial;
					}
					IL_0098:
					num = 5;
					break;
				}
			}
		}

		private unsafe bool RefreshMaskParams()
		{
			int num = 23;
			int num21 = default;
			int num10 = default;
			int num15 = default;
			int num17 = default;
			bool flag2 = default;
			int num18 = default;
			int num19 = default;
			Rect rect = default;
			Vector4 vector3 = default;
			int num28 = default;
			int num27 = default;
			bool flag = default;
			int num7 = default;
			float num2 = default;
			float num3 = default;
			Vector2 cachedRange = default;
			RectTransform rectTransform = default;
			Vector4 vector2 = default;
			Vector2 vector = default;
			int num5 = default;
			int num13 = default;
			int num14 = default;
			while (true)
			{
				int num20;
				int num25;
				int num26;
				int num9;
				int num11;
				int num6;
				int num22;
				int num23;
				int num4;
				switch (num)
				{
				case 4:
					num20 = num21;
					if (_cacheReady)
					{
						num10 = num20;
						num = 11;
						break;
					}
					goto IL_0413;
				case 21:
					num25 = num15;
					num26 = ((_cachedColor) != (color) ? 1 : 0);
					goto IL_0479;
				case 12:
				{
					int num16 = num17;
					flag2 = (byte)num18 != 0;
					if (_cacheReady)
					{
						num19 = num16;
						num = 9;
					}
					else
					{
						num19 = num16;
						num = 20;
					}
					break;
				}
				case 13:
					if (!(_cachedRect) != (rect))
					{
						num = 15;
						break;
					}
					goto IL_0300;
				case 0:
					num9 = num10;
					num11 = ((_cachedToLocalRow1) != (vector3) ? 1 : 0);
					goto IL_0421;
				case 3:
				{
					int num29 = num28;
					bool flag3 = (byte)num27 != 0;
					num = ((num29 == 0 && !flag && !flag2 && !flag3) ? 22 : 17);
					break;
				}
				case 8:
					num6 = num7;
					num2 = _shaderTransform.z;
					num3 = _shaderTransform.w;
					cachedRange = _cachedRange;
					goto IL_03e9;
				case 19:
					num25 = num15;
					num26 = 1;
					goto IL_0479;
				default:
					if (softMask)
					{
						num = 16;
						break;
					}
					goto IL_0073;
				case 20:
					num22 = num19;
					num23 = 1;
					goto IL_044d;
				case 16:
					rectTransform = ((UnityEngine.Component)(this)).transform as RectTransform;
					if ((object)rectTransform == null)
					{
						goto IL_0073;
					}
					num = 6;
					break;
				case 11:
					num20 = num10;
					if (!(_cachedToLocalRow0) != (vector2))
					{
						num10 = num20;
						num = 0;
						break;
					}
					goto IL_0413;
				case 6:
				{
					Matrix4x4 matrix4x = ((Transform)(rectTransform)).worldToLocalMatrix;
					vector2 = ((Matrix4x4*)((nint)(&matrix4x)))->GetRow((0));
					vector3 = ((Matrix4x4*)((nint)(&matrix4x)))->GetRow((1));
					rect = ((RectTransform)(rectTransform)).rect;
					vector = (Vector2)(((Transform)(rectTransform)).localScale);
					if (_cacheReady)
					{
						num = 7;
						break;
					}
					goto IL_0300;
				}
				case 10:
				{
					int num24 = num5;
					if (num24 != 0)
					{
						num7 = num24;
						num = 18;
					}
					else
					{
						num7 = num24;
						num = 8;
					}
					break;
				}
				case 22:
					return (byte)(0) != 0;
				case 9:
					num22 = num19;
					num23 = ((UnityEngine.Object)(_cachedRamp) != (UnityEngine.Object)(ramp) ? 1 : 0);
					goto IL_044d;
				case 7:
					if (_cachedRotation == rotation)
					{
						num = 13;
						break;
					}
					goto IL_0300;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
				{
					int num12 = num13;
					flag = (byte)num14 != 0;
					if (_cacheReady)
					{
						num15 = num12;
						num = 21;
					}
					else
					{
						num15 = num12;
						num = 19;
					}
					break;
				}
				case 5:
					num9 = num10;
					num11 = 1;
					goto IL_0421;
				case 18:
				{
					num6 = num7;
					Rect rect2 = UIAlphaController.ScaleIndependentRect((rect), (vector));
					float num8 = rotation * -290689601;
					num2 = Mathf.Sin((num8));
					num3 = Mathf.Cos((num8));
					cachedRange = UIAlphaController.MeasureParentRange((rect2), (num2), (num3));
					_shaderRect = new Vector4(((Rect*)((nint)(&rect2)))->xMin, ((Rect*)((nint)(&rect2)))->yMin, ((Rect*)((nint)(&rect2)))->xMax, ((Rect*)((nint)(&rect2)))->yMax);
					goto IL_03e9;
				}
				case 15:
					num4 = ((_cachedLocalScale) != (vector) ? 1 : 0);
					goto IL_03bf;
				case 2:
					num4 = 1;
					goto IL_03bf;
				case 17:
					{
						_cacheReady = (byte)(1) != 0;
						_cachedRotation = rotation;
						_cachedRect = rect;
						_cachedLocalScale = vector;
						_cachedRange = cachedRange;
						_cachedRamp = ramp;
						_cachedColor = color;
						_cachedToLocalRow0 = vector2;
						_cachedToLocalRow1 = vector3;
						_toLocalRow0 = vector2;
						_toLocalRow1 = vector3;
						_shaderTransform = new Vector4(cachedRange.x, cachedRange.y, num2, num3);
						return (byte)(1) != 0;
					}
					IL_03bf:
					num5 = num4;
					num = 10;
					break;
					IL_0413:
					num10 = num20;
					num = 5;
					break;
					IL_0300:
					num = 2;
					break;
					IL_0421:
					num18 = num11;
					num17 = num9;
					num = 12;
					break;
					IL_044d:
					num14 = num23;
					num13 = num22;
					num = 14;
					break;
					IL_0479:
					num27 = num26;
					num28 = num25;
					num = 3;
					break;
					IL_0073:
					num = 1;
					break;
					IL_03e9:
					num21 = num6;
					num = 4;
					break;
				}
			}
		}

		private unsafe static Rect ScaleIndependentRect(Rect rect, Vector2 localScale)
		{
			float num9 = default;
			float num5 = default;
			float num3 = default;
						goto __obf_state_343_default;
			__obf_state_343_default:
				num9 = ((Mathf.Abs((localScale.x)) > 240918158) ? localScale.x : 1908845755);
				goto __obf_state_343_2;
			__obf_state_343_2:
				num5 = num9;
				num3 = ((Mathf.Abs((localScale.y)) > 240918158) ? localScale.y : 1908845755);
				goto __obf_state_343_1;
			__obf_state_343_1:
				{
					float num2 = num3;
					float num4 = ((Rect*)((nint)(&rect)))->xMin / num5;
					float num6 = ((Rect*)((nint)(&rect)))->xMax / num5;
					float num7 = ((Rect*)((nint)(&rect)))->yMin / num2;
					float num8 = ((Rect*)((nint)(&rect)))->yMax / num2;
					return Rect.MinMaxRect((Mathf.Min((num4), (num6))), (Mathf.Min((num7), (num8))), (Mathf.Max((num4), (num6))), (Mathf.Max((num7), (num8))));
				}


		}

		private unsafe static Vector2 MeasureParentRange(Rect rect, float sin, float cos)
		{
			float num = UIAlphaController.Axis((((Rect*)((nint)(&rect)))->xMin), (((Rect*)((nint)(&rect)))->yMin), (sin), (cos));
			float y = num;
			UIAlphaController.Include((UIAlphaController.Axis((((Rect*)((nint)(&rect)))->xMin), (((Rect*)((nint)(&rect)))->yMax), (sin), (cos))), ref *(float*)((UIntPtr)(&num)), ref *(float*)((UIntPtr)(&y)));
			UIAlphaController.Include((UIAlphaController.Axis((((Rect*)((nint)(&rect)))->xMax), (((Rect*)((nint)(&rect)))->yMin), (sin), (cos))), ref *(float*)((UIntPtr)(&num)), ref *(float*)((UIntPtr)(&y)));
			UIAlphaController.Include((UIAlphaController.Axis((((Rect*)((nint)(&rect)))->xMax), (((Rect*)((nint)(&rect)))->yMax), (sin), (cos))), ref *(float*)((UIntPtr)(&num)), ref *(float*)((UIntPtr)(&y)));
			return new Vector2(num, y);
		}

		private static float Axis(float x, float y, float sin, float cos)
		{
			return x * cos - ExprUtility.Multiply((y), (sin));
		}

		private static void Include(float value, ref float min, ref float max)
		{
						goto __obf_state_344_default;
			__obf_state_344_default:
				if (value < min)
				{
					goto __obf_state_344_0;
				}
				goto IL_0035;
			__obf_state_344_1:
				if (value > max)
				{
					goto __obf_state_344_2;
				}
				return;
			__obf_state_344_0:
				min = value;
				goto IL_0035;
			__obf_state_344_2:
				{
					max = value;
					return;
				}
			IL_0035:
				goto __obf_state_344_1;


		}

		private void WriteMaterials(UIAlphaController mask, float value, int serial)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			Material material = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((num2 >= _materialList.Count) ? 9 : 8);
					break;
				case 2:
					num3 -= 1;
					goto IL_00f7;
				case 9:
					num3 = _sharedMaterials.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00f7;
				case 8:
					((UIAlphaController)(this)).WriteInstance((Material)(_materialList[num2]), (UIAlphaController)(mask), (value), (((byte)(1))) != 0);
					num2 += 1;
					goto IL_0118;
				case 3:
					material = _sharedMaterials[num3];
					num = ((!(UnityEngine.Object)(material) == (UnityEngine.Object)(null)) ? 7 : 1);
					break;
				case 7:
					UIAlphaController.WriteAlphaOnly((Material)(material), (value));
					goto IL_00ec;
				case 1:
					_sharedMaterials.RemoveAt(num3);
					goto IL_00ec;
				case 4:
					num = ((num3 >= 0) ? 3 : 5);
					break;
				default:
					num2 = 0;
					goto IL_0118;
				case 5:
					{
						((UIAlphaController)(this)).WriteAnimationAlphas((UIAlphaController)(mask), (value));
						_applied = value;
						_writtenSerial = serial;
						return;
					}
					IL_00ec:
					num = 2;
					break;
					IL_00f7:
					num = 4;
					break;
					IL_0118:
					num = 6;
					break;
				}
			}
		}

		internal void UseLiveMaterial(UIAlphaGraphic graphic, Material source)
		{
			((UIAlphaController)(this)).WriteLiveAlpha((Material)(source), (UIAlphaController)(((UIAlphaController)(this)).MaskSource()), (((UIAlphaController)(this)).TotalAlpha()));
			((UIAlphaController)(this)).TrackAnimation((UIAlphaGraphic)(graphic), (Material)(source));
		}

		internal void TrackAnimation(UIAlphaGraphic graphic, Material live)
		{
						goto __obf_state_345_default;
			__obf_state_345_default:
				if ((UnityEngine.Object)(graphic) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_345_2;
			__obf_state_345_0:
				((UIAlphaGraphic)(graphic)).SetLiveMaterial((Material)(live));
				if (graphic.AnimationTracked)
				{
					return;
				}
				goto __obf_state_345_3;
			__obf_state_345_2:
				if ((UnityEngine.Object)(live) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_345_0;
			__obf_state_345_3:
				graphic.AnimationTracked = (byte)(1) != 0;
				_animationGraphics.Add(graphic);
				return;


		}

		internal void UntrackAnimation(UIAlphaGraphic graphic)
		{
			int num2 = default;
						goto __obf_state_346_default;
			__obf_state_346_6:
				if ((object)_animationGraphics[num2] == graphic)
				{
					goto __obf_state_346_0;
				}
				goto IL_0046;
			__obf_state_346_3:
				if (!graphic.AnimationTracked)
				{
					return;
				}
				goto __obf_state_346_5;
			__obf_state_346_5:
				graphic.AnimationTracked = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				((UIAlphaGraphic)(graphic)).SetLiveMaterial((Material)(null));
				num2 = _animationGraphics.Count - (1);
				goto IL_004e;
			__obf_state_346_0:
				_animationGraphics.RemoveAt(num2);
				goto IL_0046;
			__obf_state_346_default:
				if (!(UnityEngine.Object)(graphic) == (UnityEngine.Object)(null))
				{
					goto __obf_state_346_3;
				}
				return;
			__obf_state_346_4:
				num2 -= 1;
				goto IL_004e;
			__obf_state_346_2:
				{
					if (num2 < 0)
					{
						return;
					}
					goto __obf_state_346_6;
				}
			IL_0046:
				goto __obf_state_346_4;
			IL_004e:
				goto __obf_state_346_2;


		}

		private void WriteAnimationAlphas(UIAlphaController mask, float value)
		{
			int num = 3;
			int num2 = default;
			UIAlphaGraphic uIAlphaGraphic = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (num2 < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 0;
					continue;
				case 1:
					_animationGraphics.RemoveAt(num2);
					goto IL_006c;
				case 2:
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				case 0:
					uIAlphaGraphic = _animationGraphics[num2];
					num = ((!(UnityEngine.Object)(uIAlphaGraphic) == (UnityEngine.Object)(null)) ? 4 : 1);
					continue;
				case 4:
					((UIAlphaGraphic)(uIAlphaGraphic)).WriteAnimationAlpha((UIAlphaController)(this), (UIAlphaController)(mask), (value));
					goto IL_006c;
				default:
					{
						num2 = _animationGraphics.Count - (1);
						break;
					}
					IL_006c:
					num = 2;
					continue;
				}
				num = 5;
			}
		}

		internal void WriteLiveAlpha(Material source, UIAlphaController mask, float alphaValue)
		{
						goto __obf_state_347_default;
			__obf_state_347_4:
				if ((UnityEngine.Object)(mask) != (UnityEngine.Object)(null))
				{
					goto __obf_state_347_1;
				}
				goto IL_0065;
			__obf_state_347_2:
				((UIAlphaController)(this)).WriteInstance((Material)(source), (UIAlphaController)(mask), (alphaValue), (((byte)(1))) != 0);
				return;
			__obf_state_347_default:
				if (!(UnityEngine.Object)(source) == (UnityEngine.Object)(null))
				{
					goto __obf_state_347_4;
				}
				return;
			__obf_state_347_1:
				if (((Material)(source)).HasProperty((LerpId)))
				{
					goto __obf_state_347_2;
				}
				goto IL_0065;
			__obf_state_347_3:
				{
					UIAlphaController.WriteAlphaOnly((Material)(source), (alphaValue));
					return;
				}
			IL_0065:
				goto __obf_state_347_3;


		}

		private void HealStuckAnimationAlpha()
		{
			int num = 1;
			UIAnimationAssistant uIAnimationAssistant = default;
			int num2 = default;
			Graphic graphic = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((UIAnimationAssistant)(uIAnimationAssistant)).RestoreUiAlpha((Material)(uIAnimationAssistant.material));
					break;
				case 5:
					num2 += 1;
					goto IL_002a;
				case 3:
					graphic = _graphics[num2];
					if (!(UnityEngine.Object)(graphic) == (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					break;
				default:
					_graphics.Clear();
					((UnityEngine.Component)(this)).GetComponentsInChildren((((byte)(1))) != 0, (List<Graphic>)(_graphics));
					num2 = 0;
					goto IL_002a;
				case 4:
					uIAnimationAssistant = ((UnityEngine.Component)(graphic)).GetComponent<UIAnimationAssistant>();
					if ((UnityEngine.Object)(uIAnimationAssistant) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					break;
				case 6:
					if (num2 < _graphics.Count)
					{
						num = 3;
						continue;
					}
					return;
				case 0:
					{
						if (!(UnityEngine.Object)(((UIAlphaController)(this)).FindOwner((Transform)(((UnityEngine.Component)(graphic)).transform))) != (UnityEngine.Object)(this))
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_002a:
					num = 6;
					continue;
				}
				num = 5;
			}
		}

		private static void WriteAlphaOnly(Material instance, float alphaValue)
		{
						goto __obf_state_348_default;
			__obf_state_348_2:
				if (((Material)(instance)).HasProperty((AlphaId)))
				{
					goto __obf_state_348_0;
				}
				return;
			__obf_state_348_default:
				if ((UnityEngine.Object)(instance) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_348_2;
			__obf_state_348_0:
				((Material)(instance)).SetFloat((AlphaId), (alphaValue));
				return;


		}

		private void WriteInstance(Material instance)
		{
			((UIAlphaController)(this)).WriteInstance((Material)(instance), (UIAlphaController)(((UIAlphaController)(this)).MaskSource()), (((UIAlphaController)(this)).TotalAlpha()), (((byte)(1))) != 0);
		}

		internal bool UsesFontAtlas(Material source)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((Material)(source)).HasProperty((TexWidthId));
				case 1:
					return (byte)(0) != 0;
				}
				num = ((UnityEngine.Object)(source) != (UnityEngine.Object)(null) ? 2 : 1);
			}
		}

		internal void WatchFontAtlas(Material source, Material instance, out bool tracksAtlas, out Texture atlas)
		{
			int num = 3;
			ref Texture reference5 = default;
			ref bool reference3 = default;
			ref bool reference6 = default;
			int num3 = default;
			ref Texture reference = default;
			object obj = default;
			while (true)
			{
				ref Texture reference4;
				object obj2;
				ref bool reference2;
				int num2;
				switch (num)
				{
				case 2:
					reference4 = ref reference5;
					obj2 = ((Material)(source)).GetTexture((MainTexId));
					goto IL_00b6;
				case 4:
					reference2 = ref reference3;
					num2 = 0;
					goto IL_008f;
				default:
					if ((object)source != instance)
					{
						reference3 = ref tracksAtlas;
						num = 6;
					}
					else
					{
						reference3 = ref tracksAtlas;
						num = 4;
					}
					break;
				case 0:
					reference6 = (byte)num3 != 0;
					if (!tracksAtlas)
					{
						reference5 = ref atlas;
						num = 5;
					}
					else
					{
						reference5 = ref atlas;
						num = 2;
					}
					break;
				case 5:
					reference4 = ref reference5;
					obj2 = null;
					goto IL_00b6;
				case 6:
					reference2 = ref reference3;
					num2 = (((UIAlphaController)(this)).UsesFontAtlas((Material)(source)) ? 1 : 0);
					goto IL_008f;
				case 1:
					{
						reference = (Texture)obj;
						return;
					}
					IL_008f:
					num3 = num2;
					reference6 = ref reference2;
					num = 0;
					break;
					IL_00b6:
					obj = obj2;
					reference = ref reference4;
					num = 1;
					break;
				}
			}
		}

		internal void CopyFontAtlas(Material source, Material instance, ref Texture cachedAtlas)
		{
			Texture texture = default;
						goto __obf_state_349_default;
			__obf_state_349_3:
				texture = ((Material)(source)).GetTexture((MainTexId));
				if (!(UnityEngine.Object)(texture) == (UnityEngine.Object)(cachedAtlas))
				{
					goto __obf_state_349_1;
				}
				return;
			__obf_state_349_default:
				if (!(UnityEngine.Object)(source) == (UnityEngine.Object)(null))
				{
					goto __obf_state_349_2;
				}
				return;
			__obf_state_349_2:
				if (!(UnityEngine.Object)(instance) == (UnityEngine.Object)(null))
				{
					goto __obf_state_349_3;
				}
				return;
			__obf_state_349_1:
				UIAlphaController.SyncFontAtlas((Material)(source), (Material)(instance));
				cachedAtlas = texture;
				return;


		}

		private static void SyncFontAtlas(Material source, Material instance)
		{
			Texture texture = default;
						goto __obf_state_350_default;
			__obf_state_350_default:
				if (!(UnityEngine.Object)(source) == (UnityEngine.Object)(null))
				{
					goto __obf_state_350_1;
				}
				return;
			__obf_state_350_6:
				if ((UnityEngine.Object)(((Material)(instance)).GetTexture((MainTexId))) != (UnityEngine.Object)(texture))
				{
					goto __obf_state_350_0;
				}
				goto IL_0033;
			__obf_state_350_5:
				if (!((Material)(instance)).HasProperty((MainTexId)))
				{
					return;
				}
				goto __obf_state_350_4;
			__obf_state_350_8:
				if (!((Material)(source)).HasProperty((MainTexId)))
				{
					return;
				}
				goto __obf_state_350_5;
			__obf_state_350_4:
				texture = ((Material)(source)).GetTexture((MainTexId));
				if ((UnityEngine.Object)(texture) != (UnityEngine.Object)(null))
				{
					goto __obf_state_350_6;
				}
				goto IL_0033;
			__obf_state_350_7:
				if ((object)source == instance)
				{
					return;
				}
				goto __obf_state_350_8;
			__obf_state_350_1:
				if (!(UnityEngine.Object)(instance) == (UnityEngine.Object)(null))
				{
					goto __obf_state_350_7;
				}
				return;
			__obf_state_350_0:
				((Material)(instance)).SetTexture((MainTexId), (Texture)(texture));
				goto IL_0033;
			__obf_state_350_3:
				{
					UIAlphaController.CopyFloat((Material)(source), (Material)(instance), (TexWidthId));
					UIAlphaController.CopyFloat((Material)(source), (Material)(instance), (TexHeightId));
					UIAlphaController.CopyFloat((Material)(source), (Material)(instance), (GradientScaleId));
					return;
				}
			IL_0033:
				goto __obf_state_350_3;


		}

		private static void CopyFloat(Material source, Material instance, int id)
		{
			float num2 = default;
						goto __obf_state_351_default;
			__obf_state_351_1:
				if (!((Material)(instance)).HasProperty((id)))
				{
					return;
				}
				goto __obf_state_351_3;
			__obf_state_351_default:
				if (((Material)(source)).HasProperty((id)))
				{
					goto __obf_state_351_1;
				}
				return;
			__obf_state_351_2:
				((Material)(instance)).SetFloat((id), (num2));
				return;
			__obf_state_351_3:
				num2 = ((Material)(source)).GetFloat((id));
				if (((Material)(instance)).GetFloat((id)) != num2)
				{
					goto __obf_state_351_2;
				}
				return;


		}

		private unsafe void WriteInstance(Material instance, UIAlphaController mask, float alphaValue, bool writeAlpha)
		{
			int num = 2;
			Material material2 = default;
			int num3 = default;
			Material material3 = default;
			int num4 = default;
			Texture2D texture2D2 = default;
			bool flag2 = default;
			bool flag = default;
			LocalKeyword localKeyword = default;
			while (true)
			{
				Material material;
				int num2;
				Texture2D texture2D;
				switch (num)
				{
				case 3:
					material = material2;
					num2 = num3;
					texture2D = Texture2D.whiteTexture;
					goto IL_0215;
				case 0:
					((Material)(material3)).SetTexture((num4), (Texture)(texture2D2));
					((Material)(instance)).SetColor((ColorId), (mask.color));
					goto IL_01b7;
				case 7:
				{
					((Material)(instance)).SetVector((ToLocalRow0Id), (mask._toLocalRow0));
					((Material)(instance)).SetVector((ToLocalRow1Id), (mask._toLocalRow1));
					((Material)(instance)).SetVector((TransformId), (mask._shaderTransform));
					((Material)(instance)).SetVector((RectId), (mask._shaderRect));
					((Material)(instance)).SetFloat((LerpId), (1908845755));
					int rampId = RampId;
					if (!(UnityEngine.Object)(mask.ramp) != (UnityEngine.Object)(null))
					{
						num3 = rampId;
						material2 = instance;
						num = 3;
					}
					else
					{
						num3 = rampId;
						material2 = instance;
						num = 1;
					}
					break;
				}
				default:
					if (!(UnityEngine.Object)(instance) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					return;
				case 6:
					flag2 = ((Material)(instance)).HasProperty((LerpId));
					flag = (byte)ExprUtility.And(((UnityEngine.Object)(mask) != (UnityEngine.Object)(null) ? 1 : 0), (flag2 ? 1 : 0)) != 0;
					if (UIAlphaController.TrySoftMaskKeyword((Shader)(((Material)(instance)).shader), out *(LocalKeyword*)((UIntPtr)(&localKeyword))))
					{
						num = 4;
						break;
					}
					goto IL_003d;
				case 8:
					((Material)(instance)).SetFloat((AlphaId), (alphaValue));
					return;
				case 4:
					((Material)(instance)).SetKeyword(in *(LocalKeyword*)((UIntPtr)(&localKeyword)), ((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_003d;
				case 5:
					((Material)(instance)).SetFloat((LerpId), (1913848805));
					goto IL_01b7;
				case 1:
					{
						material = material2;
						num2 = num3;
						texture2D = mask.ramp;
						goto IL_0215;
					}
					IL_003d:
					if (!flag)
					{
						if (flag2)
						{
							num = 5;
							break;
						}
						goto IL_01b7;
					}
					num = 7;
					break;
					IL_0215:
					texture2D2 = texture2D;
					num4 = num2;
					material3 = material;
					num = 0;
					break;
					IL_01b7:
					if (writeAlpha)
					{
						num = 8;
						break;
					}
					return;
				}
			}
		}

		private unsafe static bool TrySoftMaskKeyword(Shader shader, out LocalKeyword keyword)
		{
			int num = 1;
			LocalKeyword localKeyword = default;
			while (true)
			{
				switch (num)
				{
				default:
					keyword = default;
					num = ((UnityEngine.Object)(shader) == (UnityEngine.Object)(null) ? 0 : 2);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 2:
				{
					LocalKeywordSpace localKeywordSpace = ((Shader)(shader)).keywordSpace;
					localKeyword = ((LocalKeywordSpace*)((nint)(&localKeywordSpace)))->FindKeyword((string)("_SOFTMASK_ON"));
					num = (((LocalKeyword*)((nint)(&localKeyword)))->isValid ? 3 : 4);
					break;
				}
				case 3:
					keyword = localKeyword;
					return (byte)(1) != 0;
				}
			}
		}

		private void DestroyMaterials()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					UIAlphaController.DestroyMaterialObject((UnityEngine.Object)(_materialList[num2]));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0073;
				default:
					num2 = 0;
					goto IL_0073;
				case 2:
					num = ((num2 < _materialList.Count) ? 0 : 3);
					break;
				case 3:
					{
						_materialList.Clear();
						_materials.Clear();
						((HashSet<int>)(_instanceIds)).Clear();
						_sharedMaterials.Clear();
						((HashSet<int>)(_sharedIds)).Clear();
						_animationGraphics.Clear();
						return;
					}
					IL_0073:
					num = 2;
					break;
				}
			}
		}

		private static bool IsLiveAlphaMaterial(Material source)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((UnityEngine.Object)(((Material)(source)).shader)).name == "VGame/UI/MultiMaskUI";
				case 2:
					return (byte)(0) != 0;
				}
				num = ((!(UnityEngine.Object)(((Material)(source)).shader) != (UnityEngine.Object)(null)) ? 2 : 0);
			}
		}

		private void TrackShared(Material source)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					int num2 = ((UnityEngine.Object)(source)).GetInstanceID();
					if (((HashSet<int>)(_sharedIds)).Add((num2)))
					{
						break;
					}
					return;
				}
				case 0:
					_sharedMaterials.Add(source);
					return;
				}
				num = 0;
			}
		}

		private static void DestroyMaterialObject(UnityEngine.Object target)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(target) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					UnityEngine.Object.Destroy((UnityEngine.Object)(target));
					return;
				}
				num = 0;
			}
		}

		private UIAlphaController FindParent()
		{
						goto __obf_state_352_default;
			__obf_state_352_default:
				if (_cachedParentVersion != s_hierarchyVersion)
				{
					goto __obf_state_352_1;
				}
				goto IL_006b;
			__obf_state_352_1:
				_cachedParent = UIAlphaController.FindActive((Transform)(((Transform)(((UnityEngine.Component)(this)).transform)).parent));
				_cachedParentVersion = s_hierarchyVersion;
				goto IL_006b;
			__obf_state_352_2:
				{
					return _cachedParent;
				}
			IL_006b:
				goto __obf_state_352_2;


		}

		private void OnTransformParentChanged()
		{
			s_hierarchyVersion = ExprUtility.Add((s_hierarchyVersion), (1));
		}

		private unsafe static UIAlphaController FindActive(Transform node)
		{
			UIAlphaController uIAlphaController = default;
			while (true)
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						if (((UnityEngine.Component)(node)).TryGetComponent(out *(UIAlphaController*)((UIntPtr)(&uIAlphaController))))
						{
							num = 1;
							continue;
						}
						goto IL_0049;
					case 1:
						if (((Behaviour)(uIAlphaController)).isActiveAndEnabled)
						{
							return uIAlphaController;
						}
						goto IL_0049;
					case 2:
						if ((UnityEngine.Object)(node) != (UnityEngine.Object)(null))
						{
							num = 0;
							continue;
						}
						return null;
					case 3:
						break;
						IL_0049:
						num = 3;
						continue;
					}
					break;
				}
				node = ((Transform)(node)).parent;
			}
		}
	}
}
