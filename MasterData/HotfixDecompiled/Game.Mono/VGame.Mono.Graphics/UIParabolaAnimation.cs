namespace VGame.Mono.Graphics
{
	[ExecuteInEditMode]
	[RequireComponent(typeof(RectTransform))]
	public class UIParabolaAnimation : MonoBehaviour
	{
		[Header("动画配置")]
		[Tooltip("动画结束后相对于原始位置的X/Y偏移量")]
		public Vector2 targetOffset = Vector2.zero;

		[Tooltip("抛物线运动的最高点高度，值越大弧度越高")]
		public float parabolaHeight = -1148162845;

		[Tooltip("动画播放的总持续时间")]
		public float duration = 1852678144;

		[Tooltip("控制动画进度的时间曲线，可调整动画缓入缓出效果")]
		public AnimationCurve timingCurve = AnimationCurve.EaseInOut((1913848805), (1913848805), (1908845755), (1908845755));

		[Header("调试信息(只读)")]
		public float currentOffsetX;

		public float currentOffsetY;

		public float animationProgress;

		private const string SHADER_PROP_OFFSET_X = "_VertexOffsetX";

		private const string SHADER_PROP_OFFSET_Y = "_VertexOffsetY";

		private const string INSTANCE_SUFFIX = " (Instance)";

		private int _shaderPropIdOffsetX;

		private int _shaderPropIdOffsetY;

		private bool _shaderPropsCached;

		private List<Graphic> _cachedGraphics = new List<Graphic>();

		private bool _graphicsCacheValid;

		private Dictionary<Graphic, Material> _materialInstanceCache = new Dictionary<Graphic, Material>();

		private bool _isAnimating;

		private float _elapsedTime;

		private float _currentParabolaHeight;

		private float _startOffsetX;

		private float _startOffsetY;

		private float _originalOffsetX;

		private float _originalOffsetY;

		private bool _hasOriginalValues;

		private void PlayAnimation()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!((UIParabolaAnimation)(this)).EnsureShaderPropsCached()) ? 2 : 1);
					break;
				case 2:
					UnityEngine.Debug.LogError(("[UIParabolaAnimation] Shader属性缓存失败！对象：" + ((UnityEngine.Object)(this)).name), (UnityEngine.Object)(this));
					return;
				case 1:
					((UIParabolaAnimation)(this)).StartAnimation((targetOffset), (parabolaHeight));
					return;
				}
			}
		}

		public void ResetToOriginal()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_hasOriginalValues)
					{
						return;
					}
					break;
				case 1:
					((UIParabolaAnimation)(this)).StopAnimationInternal();
					((UIParabolaAnimation)(this)).ApplyShaderValues((_originalOffsetX), (_originalOffsetY));
					((UIParabolaAnimation)(this)).UpdateDebugDisplay((_originalOffsetX), (_originalOffsetY), (1913848805));
					return;
				}
				num = 1;
			}
		}

		public unsafe void SetCurrentAsOrigin()
		{
			int num = 0;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_hasOriginalValues)
					{
						return;
					}
					break;
				case 1:
					((UIParabolaAnimation)(this)).StopAnimationInternal();
					((UIParabolaAnimation)(this)).GetCurrentShaderValues(out *(float*)((UIntPtr)(&num2)), out *(float*)((UIntPtr)(&num3)));
					_originalOffsetX = num2;
					_originalOffsetY = num3;
					((UIParabolaAnimation)(this)).UpdateDebugDisplay((num2), (num3), (1913848805));
					return;
				}
				num = 1;
			}
		}

		public void RefreshGraphicsCache()
		{
			_graphicsCacheValid = (byte)(0) != 0;
			((UIParabolaAnimation)(this)).CacheChildGraphics();
		}

		private void Awake()
		{
			((UIParabolaAnimation)(this)).InitializeCache();
			((UIParabolaAnimation)(this)).ResetDebugDisplay();
		}

		private void OnEnable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					timingCurve = AnimationCurve.EaseInOut((1913848805), (1913848805), (1908845755), (1908845755));
					return;
				}
				((UIParabolaAnimation)(this)).EnsureShaderPropsCached();
				((UIParabolaAnimation)(this)).RecordOriginalValues();
				if (((AnimationCurve)(timingCurve)).keys.Length == 0)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void OnDisable()
		{
			((UIParabolaAnimation)(this)).ResetToOriginal();
			((UIParabolaAnimation)(this)).StopAnimationInternal();
			((UIParabolaAnimation)(this)).ClearMaterialInstanceCache();
		}

		private void OnDestroy()
		{
			((UIParabolaAnimation)(this)).ResetToOriginal();
			((UIParabolaAnimation)(this)).StopAnimationInternal();
			((UIParabolaAnimation)(this)).ClearMaterialInstanceCache();
		}

		private void OnValidate()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_hasOriginalValues)
					{
						break;
					}
					return;
				case 1:
					((UIParabolaAnimation)(this)).EnsureShaderPropsCached();
					((UIParabolaAnimation)(this)).RecordOriginalValues();
					return;
				}
				num = 1;
			}
		}

		private void Update()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					((UIParabolaAnimation)(this)).FinishAnimation();
					return;
				case 0:
					_elapsedTime += Time.deltaTime;
					num = ((_elapsedTime >= duration) ? 3 : 1);
					continue;
				case 1:
					((UIParabolaAnimation)(this)).UpdateAnimationProgress();
					return;
				}
				if (!_isAnimating)
				{
					return;
				}
				num = 0;
			}
		}

		public unsafe void StartAnimation(Vector2 targetOffset, float customHeight = -1f)
		{
			int num = 5;
			UIParabolaAnimation uIParabolaAnimation2 = default;
			UIParabolaAnimation uIParabolaAnimation = default;
			float currentParabolaHeight = default;
			while (true)
			{
				UIParabolaAnimation uIParabolaAnimation3;
				float num2;
				switch (num)
				{
				case 1:
					((UIParabolaAnimation)(this)).StopAnimationInternal();
					if (!_hasOriginalValues)
					{
						num = 0;
						break;
					}
					goto IL_0047;
				case 3:
					uIParabolaAnimation3 = uIParabolaAnimation2;
					num2 = parabolaHeight;
					goto IL_00af;
				case 2:
					uIParabolaAnimation3 = uIParabolaAnimation2;
					num2 = customHeight;
					goto IL_00af;
				case 0:
					((UIParabolaAnimation)(this)).RecordOriginalValues();
					goto IL_0047;
				default:
					if (!((UIParabolaAnimation)(this)).EnsureShaderPropsCached())
					{
						return;
					}
					num = 1;
					break;
				case 6:
					if (!(customHeight >= 1913848805))
					{
						uIParabolaAnimation2 = this;
						num = 3;
					}
					else
					{
						uIParabolaAnimation2 = this;
						num = 2;
					}
					break;
				case 4:
					{
						uIParabolaAnimation._currentParabolaHeight = currentParabolaHeight;
						((UIParabolaAnimation)(this)).GetCurrentShaderValues(out _startOffsetX, out _startOffsetY);
						_isAnimating = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						_elapsedTime = 1913848805;
						((UIParabolaAnimation)(this)).UpdateDebugDisplay((_startOffsetX), (_startOffsetY), (1913848805));
						return;
					}
					IL_00af:
					currentParabolaHeight = num2;
					uIParabolaAnimation = uIParabolaAnimation3;
					num = 4;
					break;
					IL_0047:
					num = 6;
					break;
				}
			}
		}

		public void StopAnimation()
		{
			((UIParabolaAnimation)(this)).StopAnimationInternal();
		}

		private void StopAnimationInternal()
		{
			_isAnimating = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_elapsedTime = 1913848805;
		}

		private void FinishAnimation()
		{
			((UIParabolaAnimation)(this)).StopAnimationInternal();
			float num = _startOffsetX + targetOffset.x;
			float num2 = _startOffsetY + targetOffset.y;
			((UIParabolaAnimation)(this)).UpdateDebugDisplay((num), (num2), (1908845755));
			((UIParabolaAnimation)(this)).ApplyShaderValues((num), (num2));
		}

		private void UpdateAnimationProgress()
		{
			float num = Mathf.Clamp01((_elapsedTime / duration));
			float num2 = Mathf.Clamp01((((AnimationCurve)(timingCurve)).Evaluate((num))));
			Vector2 vector = ((UIParabolaAnimation)(this)).CalculateCurrentOffset((num2));
			float num3 = _startOffsetX + vector.x;
			float num4 = _startOffsetY + vector.y;
			((UIParabolaAnimation)(this)).UpdateDebugDisplay((num3), (num4), (num2));
			((UIParabolaAnimation)(this)).ApplyShaderValues((num3), (num4));
		}

		private Vector2 CalculateCurrentOffset(float progress)
		{
			Vector2 vector = Vector2.Lerp((Vector2.zero), (targetOffset), (progress));
			float num = ExprUtility.Add((128890694 * _currentParabolaHeight * Mathf.Pow((progress - 1671585825), (-1492999995))), (_currentParabolaHeight));
			return new Vector2(vector.x, vector.y + num);
		}

		private void ApplyShaderValues(float offsetX, float offsetY)
		{
			int num = 0;
			Graphic current = default;
			Material material = default;
			Material material3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_graphicsCacheValid)
					{
						num = 1;
						break;
					}
					goto IL_004d;
				case 2:
					if (_cachedGraphics.Count != 0)
					{
						num = 3;
						break;
					}
					return;
				case 1:
					((UIParabolaAnimation)(this)).CacheChildGraphics();
					goto IL_004d;
				case 3:
					{
						List<Graphic>.Enumerator enumerator = _cachedGraphics.GetEnumerator();
						try
						{
							while (true)
							{
								num = 5;
								while (true)
								{
									Material material2;
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
										{
											num = 0;
											continue;
										}
										break;
									case 5:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									case 2:
										material = material3;
										if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
										{
											num = 3;
											continue;
										}
										break;
									case 4:
										material2 = ((Graphic)(current)).material;
										goto IL_016e;
									case 0:
										material2 = ((Graphic)(current)).materialForRendering;
										if ((object)material2 == null)
										{
											material3 = material2;
											num = 4;
											continue;
										}
										goto IL_016e;
									case 3:
										{
											((UIParabolaAnimation)(this)).EnsureMaterialInstance((Graphic)(current), (Material)(material));
											((Material)(((Graphic)(current)).material)).SetFloat((_shaderPropIdOffsetX), (offsetX));
											((Material)(((Graphic)(current)).material)).SetFloat((_shaderPropIdOffsetY), (offsetY));
											break;
										}
										IL_016e:
										material3 = material2;
										num = 2;
										continue;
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
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_004d:
					num = 2;
					break;
				}
			}
		}

		private void GetCurrentShaderValues(out float offsetX, out float offsetY)
		{
			int num = 0;
			Material material3 = default;
			Material material2 = default;
			Graphic graphic = default;
			while (true)
			{
				Material material;
				switch (num)
				{
				case 6:
					material3 = material2;
					if ((UnityEngine.Object)(material3) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					return;
				case 1:
					material = ((Graphic)(graphic)).materialForRendering;
					if ((object)material == null)
					{
						material2 = material;
						num = 2;
						break;
					}
					goto IL_014f;
				case 3:
					if (_cachedGraphics.Count == 0)
					{
						return;
					}
					num = 5;
					break;
				case 5:
					graphic = _cachedGraphics[ExprUtility.Multiply((-1691519837), (0))];
					if ((UnityEngine.Object)(graphic) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 4:
					((UIParabolaAnimation)(this)).CacheChildGraphics();
					goto IL_0138;
				case 7:
					offsetX = ((Material)(material3)).GetFloat((_shaderPropIdOffsetX));
					offsetY = ((Material)(material3)).GetFloat((_shaderPropIdOffsetY));
					return;
				default:
					offsetX = 1913848805;
					offsetY = 1913848805;
					if (!_graphicsCacheValid)
					{
						num = 4;
						break;
					}
					goto IL_0138;
				case 2:
					{
						material = ((Graphic)(graphic)).material;
						goto IL_014f;
					}
					IL_0138:
					num = 3;
					break;
					IL_014f:
					material2 = material;
					num = 6;
					break;
				}
			}
		}

		private void EnsureMaterialInstance(Graphic graphic, Material sourceMaterial)
		{
			int num = 7;
			Material value = default;
			Material material = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					UnityEngine.Debug.LogWarning(("[UIParabolaAnimation] EnsureMaterialInstance: Graphic参数为空"));
					return;
				case 3:
					_materialInstanceCache = new Dictionary<Graphic, Material>();
					goto IL_006e;
				case 13:
					((Graphic)(graphic)).material = (Material)(value);
					return;
				case 8:
					num = ((!(UnityEngine.Object)(sourceMaterial) == (UnityEngine.Object)(null)) ? 5 : 1);
					break;
				default:
					num = ((!(UnityEngine.Object)(graphic) == (UnityEngine.Object)(null)) ? 8 : 9);
					break;
				case 12:
					_materialInstanceCache.Remove(graphic);
					goto IL_0083;
				case 5:
					if (_materialInstanceCache == null)
					{
						num = 3;
						break;
					}
					goto IL_006e;
				case 4:
					if (!((UnityEngine.Object)(material)).name.EndsWith(" (Instance)"))
					{
						goto IL_0066;
					}
					num = 6;
					break;
				case 10:
					if (_materialInstanceCache.TryGetValue(graphic, out value))
					{
						num = 11;
						break;
					}
					goto IL_0083;
				case 0:
				{
					Material material2 = new Material(sourceMaterial);
					((Graphic)(graphic)).material = (Material)(material2);
					_materialInstanceCache[graphic] = material2;
					return;
				}
				case 1:
					UnityEngine.Debug.LogWarning(("[UIParabolaAnimation] EnsureMaterialInstance: SourceMaterial为空，Graphic=" + ((UnityEngine.Object)(graphic)).name));
					return;
				case 11:
					num = ((!(UnityEngine.Object)(value) != (UnityEngine.Object)(null)) ? 12 : 13);
					break;
				case 2:
					material = ((Graphic)(graphic)).material;
					if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0066;
				case 6:
					{
						_materialInstanceCache[graphic] = material;
						return;
					}
					IL_0066:
					num = 0;
					break;
					IL_006e:
					num = 10;
					break;
					IL_0083:
					num = 2;
					break;
				}
			}
		}

		private void InitializeCache()
		{
			_cachedGraphics = new List<Graphic>();
			_materialInstanceCache = new Dictionary<Graphic, Material>();
			_graphicsCacheValid = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_hasOriginalValues = (byte)(0) != 0;
		}

		private bool EnsureShaderPropsCached()
		{
			int num = 0;
			UIParabolaAnimation uIParabolaAnimation = default;
			UIParabolaAnimation uIParabolaAnimation3 = default;
			int shaderPropsCached = default;
			while (true)
			{
				UIParabolaAnimation uIParabolaAnimation2;
				int num2;
				switch (num)
				{
				default:
					if (!_shaderPropsCached)
					{
						num = 4;
						break;
					}
					goto IL_0063;
				case 2:
					uIParabolaAnimation2 = uIParabolaAnimation;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ce;
				case 1:
					uIParabolaAnimation3._shaderPropsCached = (byte)shaderPropsCached != 0;
					goto IL_0063;
				case 5:
					uIParabolaAnimation2 = uIParabolaAnimation;
					num2 = (((uint)_shaderPropIdOffsetY > (uint)(0)) ? 1 : 0);
					goto IL_00ce;
				case 4:
					_shaderPropIdOffsetX = Shader.PropertyToID((string)("_VertexOffsetX"));
					_shaderPropIdOffsetY = Shader.PropertyToID((string)("_VertexOffsetY"));
					if (_shaderPropIdOffsetX != 0)
					{
						uIParabolaAnimation = this;
						num = 5;
					}
					else
					{
						uIParabolaAnimation = this;
						num = 2;
					}
					break;
				case 3:
					{
						return _shaderPropsCached;
					}
					IL_0063:
					num = 3;
					break;
					IL_00ce:
					shaderPropsCached = num2;
					uIParabolaAnimation3 = uIParabolaAnimation2;
					num = 1;
					break;
				}
			}
		}

		private void CacheChildGraphics()
		{
						goto __obf_state_380_default;
			__obf_state_380_3:
				if (_cachedGraphics == null)
				{
					goto __obf_state_380_2;
				}
				goto IL_00c0;
			__obf_state_380_2:
				_cachedGraphics = new List<Graphic>();
				goto IL_00c0;
			__obf_state_380_0:
				_cachedGraphics.Clear();
				((UIParabolaAnimation)(this)).AddGraphic((GameObject)(((UnityEngine.Component)(this)).gameObject));
				_graphicsCacheValid = (byte)(1) != 0;
				if (_cachedGraphics.Count == 0)
				{
					goto __obf_state_380_4;
				}
				return;
			__obf_state_380_4:
				UnityEngine.Debug.LogWarning(("[UIParabolaAnimation] 未找到支持_VertexOffsetX和_VertexOffsetY属性的UI组件！对象：" + ((UnityEngine.Object)(this)).name), (UnityEngine.Object)(this));
				return;
			__obf_state_380_default:
				{
					if (((UIParabolaAnimation)(this)).EnsureShaderPropsCached())
					{
						goto __obf_state_380_3;
					}
					return;
				}
			IL_00c0:
				goto __obf_state_380_0;


		}

		public void AddGraphic(List<GameObject> goList)
		{
			int num2 = default;
						goto __obf_state_381_default;
			__obf_state_381_2:
				if (num2 < goList.Count)
				{
					goto __obf_state_381_0;
				}
				return;
			__obf_state_381_default:
				num2 = 0;
				goto IL_001a;
			__obf_state_381_0:
				{
					((UIParabolaAnimation)(this)).AddGraphic((GameObject)(goList[num2]));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_381_2;


		}

		public void AddGraphic(GameObject obj)
		{
			Material material = default;
			Graphic graphic = default;
			Graphic[] array = default;
			int num2 = default;
						goto __obf_state_382_default;
			__obf_state_382_10:
				if (!((Material)(material)).HasProperty((_shaderPropIdOffsetY)))
				{
					goto IL_0107;
				}
				goto IL_016d;
			__obf_state_382_4:
				_cachedGraphics.Add(graphic);
				if (Application.isPlaying)
				{
					goto __obf_state_382_11;
				}
				goto IL_005e;
			__obf_state_382_3:
				if (((Material)(material)).HasProperty((_shaderPropIdOffsetX)))
				{
					goto __obf_state_382_10;
				}
				goto IL_0107;
			__obf_state_382_6:
				graphic = array[num2];
				if (!(UnityEngine.Object)(graphic) == (UnityEngine.Object)(null))
				{
					goto __obf_state_382_8;
				}
				goto IL_005e;
			__obf_state_382_11:
				((UIParabolaAnimation)(this)).EnsureMaterialInstance((Graphic)(graphic), (Material)(material));
				goto IL_005e;
			__obf_state_382_0:
				if (((Material)(material)).HasProperty((_shaderPropIdOffsetX)))
				{
					goto __obf_state_382_9;
				}
				goto IL_005e;
			__obf_state_382_9:
				if (!((Material)(material)).HasProperty((_shaderPropIdOffsetY)))
				{
					goto IL_005e;
				}
				goto IL_016d;
			__obf_state_382_5:
				if (num2 >= array.Length)
				{
					return;
				}
				goto __obf_state_382_6;
			__obf_state_382_1:
				material = ((Graphic)(graphic)).material;
				if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
				{
					goto __obf_state_382_0;
				}
				goto IL_005e;
			__obf_state_382_2:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0081;
			__obf_state_382_default:
				array = ((GameObject)(obj)).GetComponentsInChildren<Graphic>((((byte)(1))) != 0);
				num2 = 0;
				goto IL_0081;
			__obf_state_382_8:
				{
					material = ((Graphic)(graphic)).materialForRendering;
					if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
					{
						goto __obf_state_382_3;
					}
					goto IL_0107;
				}
			IL_0107:
				goto __obf_state_382_1;
			IL_0081:
				goto __obf_state_382_5;
			IL_016d:
				goto __obf_state_382_4;
			IL_005e:
				goto __obf_state_382_2;


		}

		private unsafe void RecordOriginalValues()
		{
						goto __obf_state_383_default;
			__obf_state_383_1:
				if (((UIParabolaAnimation)(this)).EnsureShaderPropsCached())
				{
					goto __obf_state_383_0;
				}
				return;
			__obf_state_383_0:
				((UIParabolaAnimation)(this)).GetCurrentShaderValues(out _originalOffsetX, out _originalOffsetY);
				_hasOriginalValues = (byte)(1) != 0;
				((UIParabolaAnimation)(this)).UpdateDebugDisplay((_originalOffsetX), (_originalOffsetY), (1913848805));
				return;
			__obf_state_383_default:
				if (!_hasOriginalValues)
				{
					goto __obf_state_383_1;
				}
				return;


		}

		private void UpdateDebugDisplay(float offsetX, float offsetY, float progress)
		{
			currentOffsetX = offsetX;
			currentOffsetY = offsetY;
			animationProgress = progress;
		}

		private void ResetDebugDisplay()
		{
			currentOffsetX = 1913848805;
			currentOffsetY = 1913848805;
			animationProgress = 1913848805;
		}

		private void ClearMaterialInstanceCache()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_materialInstanceCache != null)
					{
						break;
					}
					return;
				case 1:
					_materialInstanceCache.Clear();
					return;
				}
				num = 1;
			}
		}
	}
}
