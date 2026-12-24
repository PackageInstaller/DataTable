namespace VGame.Mono.Graphics
{
	[DisallowMultipleComponent]
	[AddComponentMenu("")]
	public class UIAlphaGraphic : MonoBehaviour, IMaterialModifier
	{
		private UIAlphaController _owner;

		private Graphic _graphic;

		private Material _cachedBase;

		private Material _cachedResult;

		private Texture _cachedAtlas;

		private bool _tracksAtlas;

		internal int ScanId;

		internal bool InList;

		private UIAnimationAssistant _assistant;

		private Material _live;

		private Material _maskCopy;

		internal bool AnimationTracked;

		internal void Bind(UIAlphaController owner)
		{
			int num = 2;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
					num2 = num3;
					if ((UnityEngine.Object)(_owner) != (UnityEngine.Object)(null))
					{
						num3 = num2;
						num = 3;
						break;
					}
					goto IL_00e4;
				case 1:
				{
					int num4 = num3;
					_owner = owner;
					((UnityEngine.Object)(this)).hideFlags = (HideFlags)(54);
					if (num4 != 0)
					{
						num = 4;
						break;
					}
					return;
				}
				case 4:
					((UIAlphaGraphic)(this)).ClearMaterialCache();
					((UIAlphaGraphic)(this)).DirtyMaterial();
					return;
				case 3:
					num2 = num3;
					((UIAlphaController)(_owner)).UntrackAnimation((UIAlphaGraphic)(this));
					((UIAlphaController)(_owner)).Detach((UIAlphaGraphic)(this));
					goto IL_00e4;
				default:
					{
						num2 = ((UnityEngine.Object)(_owner) != (UnityEngine.Object)(owner) ? 1 : 0);
						if (num2 != 0)
						{
							num3 = num2;
							num = 0;
							break;
						}
						goto IL_00e4;
					}
					IL_00e4:
					num3 = num2;
					num = 1;
					break;
				}
			}
		}

		internal void Release(UIAlphaController owner)
		{
			UIAnimationAssistant uIAnimationAssistant = default;
						goto __obf_state_353_default;
			__obf_state_353_0:
				((UIAnimationAssistant)(uIAnimationAssistant)).ReleaseAlphaInstance();
				goto IL_009a;
			__obf_state_353_2:
				_owner = null;
				uIAnimationAssistant = ((UIAlphaGraphic)(this)).Animation();
				if ((UnityEngine.Object)(uIAnimationAssistant) != (UnityEngine.Object)(null))
				{
					goto __obf_state_353_0;
				}
				goto IL_009a;
			__obf_state_353_4:
				if ((UnityEngine.Object)(_owner) != (UnityEngine.Object)(null))
				{
					goto __obf_state_353_1;
				}
				goto IL_0072;
			__obf_state_353_1:
				((UIAlphaController)(_owner)).UntrackAnimation((UIAlphaGraphic)(this));
				goto IL_0072;
			__obf_state_353_default:
				if (!(UnityEngine.Object)(_owner) != (UnityEngine.Object)(owner))
				{
					goto __obf_state_353_4;
				}
				return;
			__obf_state_353_5:
				{
					((UIAlphaGraphic)(this)).ClearMaterialCache();
					((UIAlphaGraphic)(this)).DirtyMaterial();
					return;
				}
			IL_009a:
				goto __obf_state_353_5;
			IL_0072:
				goto __obf_state_353_2;


		}

		public unsafe Material GetModifiedMaterial(Material baseMaterial)
		{
			int num = 6;
			Material material3 = default;
			UIAlphaGraphic uIAlphaGraphic3 = default;
			Material material2 = default;
			UIAlphaGraphic uIAlphaGraphic = default;
			Material cachedResult = default;
			while (true)
			{
				UIAlphaGraphic uIAlphaGraphic2;
				Material material;
				switch (num)
				{
				case 9:
					_cachedBase = baseMaterial;
					_cachedResult = material3;
					_tracksAtlas = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					_cachedAtlas = null;
					((UIAlphaController)(_owner)).UseLiveMaterial((UIAlphaGraphic)(this), (Material)(material3));
					return material3;
				default:
					if (((Behaviour)(this)).isActiveAndEnabled)
					{
						num = 1;
						break;
					}
					goto IL_0220;
				case 11:
					material3 = ((UIAlphaGraphic)(this)).AnimationMaterial((Material)(baseMaterial));
					num = ((UnityEngine.Object)(material3) != (UnityEngine.Object)(null) ? 9 : 12);
					break;
				case 3:
					if ((UnityEngine.Object)(baseMaterial) == (UnityEngine.Object)(null))
					{
						goto IL_0220;
					}
					num = 11;
					break;
				case 5:
					uIAlphaGraphic2 = uIAlphaGraphic3;
					material = baseMaterial;
					goto IL_023a;
				case 1:
					if (!(UnityEngine.Object)(_owner) == (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					goto IL_0220;
				case 10:
					uIAlphaGraphic2 = uIAlphaGraphic3;
					material = material2;
					goto IL_023a;
				case 2:
					if (_tracksAtlas)
					{
						num = 8;
						break;
					}
					goto IL_01a2;
				case 0:
					return _cachedResult;
				case 12:
					if ((UnityEngine.Object)(_cachedBase) == (UnityEngine.Object)(baseMaterial))
					{
						num = 14;
						break;
					}
					goto IL_0215;
				case 14:
					if ((UnityEngine.Object)(_cachedResult) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0215;
				case 7:
					_cachedBase = baseMaterial;
					material2 = ((UIAlphaController)(_owner)).GetAlphaMaterial((Material)(baseMaterial));
					if (!(UnityEngine.Object)(material2) != (UnityEngine.Object)(null))
					{
						uIAlphaGraphic3 = this;
						num = 5;
					}
					else
					{
						uIAlphaGraphic3 = this;
						num = 10;
					}
					break;
				case 13:
					if (((Behaviour)(_owner)).isActiveAndEnabled)
					{
						num = 3;
						break;
					}
					goto IL_0220;
				case 8:
					((UIAlphaController)(_owner)).CopyFontAtlas((Material)(baseMaterial), (Material)(_cachedResult), ref _cachedAtlas);
					goto IL_01a2;
				case 4:
					{
						uIAlphaGraphic._cachedResult = cachedResult;
						((UIAlphaController)(_owner)).WatchFontAtlas((Material)(baseMaterial), (Material)(_cachedResult), out _tracksAtlas, out _cachedAtlas);
						return _cachedResult;
					}
					IL_023a:
					cachedResult = material;
					uIAlphaGraphic = uIAlphaGraphic2;
					num = 4;
					break;
					IL_0215:
					num = 7;
					break;
					IL_01a2:
					num = 0;
					break;
					IL_0220:
					return baseMaterial;
				}
			}
		}

		private Material AnimationMaterial(Material source)
		{
			UIAnimationAssistant uIAnimationAssistant = default;
						goto __obf_state_354_default;
			__obf_state_354_1:
				if (!((UIAnimationAssistant)(uIAnimationAssistant)).WritesMaterial((Material)(source)))
				{
					goto IL_005e;
				}
				goto __obf_state_354_2;
			__obf_state_354_default:
				uIAnimationAssistant = ((UIAlphaGraphic)(this)).Animation();
				if (!(UnityEngine.Object)(uIAnimationAssistant) == (UnityEngine.Object)(null))
				{
					goto __obf_state_354_1;
				}
				goto IL_005e;
			__obf_state_354_2:
				{
					return ((UIAnimationAssistant)(uIAnimationAssistant)).GetAlphaInstance((Material)(source));
				}
			IL_005e:
				return null;


		}

		internal void SetLiveMaterial(Material live)
		{
						goto __obf_state_355_default;
			__obf_state_355_0:
				_maskCopy = null;
				goto IL_001a;
			__obf_state_355_default:
				if ((object)_live != live)
				{
					goto __obf_state_355_0;
				}
				goto IL_001a;
			__obf_state_355_1:
				{
					_live = live;
					return;
				}
			IL_001a:
				goto __obf_state_355_1;


		}

		internal void WriteAnimationAlpha(UIAlphaController owner, UIAlphaController mask, float value)
		{
			int num = 1;
			Material material = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((UIAlphaController)(owner)).WriteLiveAlpha((Material)(material), (UIAlphaController)(mask), (value));
					return;
				}
				((UIAlphaController)(owner)).WriteLiveAlpha((Material)(_live), (UIAlphaController)(mask), (value));
				material = ((UIAlphaGraphic)(this)).MaskCopy();
				if ((UnityEngine.Object)(material) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private Material MaskCopy()
		{
			int num = 4;
			Material material = default;
			UIAnimationAssistant uIAnimationAssistant = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					material = ((Graphic)(_graphic)).materialForRendering;
					if ((UnityEngine.Object)(material) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_0182;
				default:
					uIAnimationAssistant = ((UIAlphaGraphic)(this)).Animation();
					if (!(UnityEngine.Object)(uIAnimationAssistant) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_018d;
				case 6:
					if ((object)material != _live)
					{
						num = 9;
						break;
					}
					goto IL_0182;
				case 9:
					_maskCopy = material;
					goto IL_0182;
				case 0:
					if ((UnityEngine.Object)(_graphic) == (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_0177;
				case 10:
					_graphic = ((UnityEngine.Component)(this)).GetComponent<Graphic>();
					goto IL_0177;
				case 7:
					num = ((!(UnityEngine.Object)(_maskCopy) != (UnityEngine.Object)(null)) ? 0 : 3);
					break;
				case 11:
					_maskCopy = null;
					return null;
				case 8:
					if (((UIAnimationAssistant)(uIAnimationAssistant)).HasActiveMask())
					{
						num = 7;
						break;
					}
					goto IL_018d;
				case 3:
					return _maskCopy;
				case 5:
					if (!(UnityEngine.Object)(_graphic) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return null;
				case 1:
					{
						return _maskCopy;
					}
					IL_0182:
					num = 1;
					break;
					IL_018d:
					num = 11;
					break;
					IL_0177:
					num = 5;
					break;
				}
			}
		}

		private UIAnimationAssistant Animation()
		{
						goto __obf_state_356_default;
			__obf_state_356_0:
				_assistant = ((UnityEngine.Component)(this)).GetComponent<UIAnimationAssistant>();
				goto IL_003d;
			__obf_state_356_default:
				if ((UnityEngine.Object)(_assistant) == (UnityEngine.Object)(null))
				{
					goto __obf_state_356_0;
				}
				goto IL_003d;
			__obf_state_356_1:
				{
					return _assistant;
				}
			IL_003d:
				goto __obf_state_356_1;


		}

		private void ClearMaterialCache()
		{
			_cachedBase = null;
			_cachedResult = null;
			_cachedAtlas = null;
			_tracksAtlas = (byte)(0) != 0;
		}

		private void OnEnable()
		{
			((UIAlphaGraphic)(this)).DirtyMaterial();
		}

		private void OnDisable()
		{
						goto __obf_state_357_default;
			__obf_state_357_1:
				((UIAlphaController)(_owner)).UntrackAnimation((UIAlphaGraphic)(this));
				((UIAlphaGraphic)(this)).ClearMaterialCache();
				goto IL_004c;
			__obf_state_357_2:
				if ((UnityEngine.Object)(_owner) != (UnityEngine.Object)(null))
				{
					goto __obf_state_357_1;
				}
				goto IL_004c;
			__obf_state_357_default:
				if (AnimationTracked)
				{
					goto __obf_state_357_2;
				}
				goto IL_004c;
			__obf_state_357_0:
				{
					((UIAlphaGraphic)(this)).DirtyMaterial();
					return;
				}
			IL_004c:
				goto __obf_state_357_0;


		}

		private void DirtyMaterial()
		{
						goto __obf_state_358_default;
			__obf_state_358_0:
				((Graphic)(_graphic)).SetMaterialDirty();
				return;
			__obf_state_358_2:
				_graphic = ((UnityEngine.Component)(this)).GetComponent<Graphic>();
				goto IL_004b;
			__obf_state_358_default:
				_maskCopy = null;
				if ((UnityEngine.Object)(_graphic) == (UnityEngine.Object)(null))
				{
					goto __obf_state_358_2;
				}
				goto IL_004b;
			__obf_state_358_3:
				{
					if ((UnityEngine.Object)(_graphic) != (UnityEngine.Object)(null))
					{
						goto __obf_state_358_0;
					}
					return;
				}
			IL_004b:
				goto __obf_state_358_3;


		}
	}
}
