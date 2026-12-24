namespace VGame.YIUI.PlotRecap
{
	public sealed class PlotRecapPanZoomController : MonoBehaviour
	{
		private enum XEdgeMode
		{
			None,
			Left,
			Right
		}

		private const float ScaleStep = 0.1f;

		private const float DefaultMinScale = 0.3f;

		private const float DefaultMaxScale = 3f;

		private const string PlotRecapMinScaleKey = "PlotRecapScaleMin";

		private const string PlotRecapMaxScaleKey = "PlotRecapScaleMax";

		private const float EdgeSnapEpsilon = 0.01f;

		private const float EdgeScrollableThreshold = 1f;

		private const float MovePositionEpsilon = 0.01f;

		private const float MoveStopDelay = 0.08f;

		private PanZoomCanvas _panZoom;

		private RectTransform _viewRect;

		private RectTransform _content;

		private Canvas _canvas;

		private bool _isPinching;

		private float _pinchStartDistance;

		private float _pinchStartScale;

		private bool _zoomDisabledOnPanZoom;

		private Vector3 _lastContentPosition;

		private bool _contentPositionInited;

		private bool _isContentMoving;

		private float _lastMoveTime;

		private bool _panSessionActive;

		[CompilerGenerated]
		private Action<bool> m_OnContentMoveStateChanged;

		public event Action<bool> OnContentMoveStateChanged
		{
			[CompilerGenerated]
			add
			{
				int num = 0;
				Action<bool> action = default;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						Action<bool> action2 = action;
						Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange(ref this.m_OnContentMoveStateChanged, value2, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_OnContentMoveStateChanged;
						break;
					}
					num = 1;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 1;
				Action<bool> action = default;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						Action<bool> action2 = action;
						Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange(ref this.m_OnContentMoveStateChanged, value2, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_OnContentMoveStateChanged;
						break;
					}
					num = 0;
				}
			}
		}

		public void Bind(PanZoomCanvas panZoom)
		{
						goto __obf_state_377_default;
			__obf_state_377_default:
				if ((UnityEngine.Object)(panZoom) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_377_0;
			__obf_state_377_4:
				{
					float num2 = ((PanZoomCanvas)(_panZoom)).CurrentScale;
					((PanZoomCanvas)(_panZoom)).SetEnableZoom((((byte)(0))) != 0);
					((PanZoomCanvas)(_panZoom)).SetScale((num2));
					_zoomDisabledOnPanZoom = (byte)(1) != 0;
					return;
				}
			__obf_state_377_2:
				_lastContentPosition = ((Transform)(_content)).localPosition;
				_contentPositionInited = (byte)(1) != 0;
				_isContentMoving = (byte)(0) != 0;
				_lastMoveTime = Time.unscaledTime;
				goto IL_013a;
			__obf_state_377_0:
				_panZoom = panZoom;
				((PlotRecapPanZoomController)(this)).ApplyScaleLimitFromConfig();
				_viewRect = ((UnityEngine.Component)(panZoom)).transform as RectTransform;
				_content = ((PanZoomCanvas)(panZoom)).Content;
				_canvas = ((UnityEngine.Component)(panZoom)).GetComponentInParent<Canvas>();
				if ((UnityEngine.Object)(_content) != (UnityEngine.Object)(null))
				{
					goto __obf_state_377_2;
				}
				goto IL_013a;
			__obf_state_377_3:
				{
					if (!_zoomDisabledOnPanZoom)
					{
						goto __obf_state_377_4;
					}
					return;
				}
			IL_013a:
				goto __obf_state_377_3;


		}

		private void ApplyScaleLimitFromConfig()
		{
			float num2 = default;
			float num3 = default;
			float num5 = default;
			float num4 = default;
						goto __obf_state_378_default;
			__obf_state_378_default:
				if ((UnityEngine.Object)(_panZoom) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_378_2;
			__obf_state_378_1:
				{
					float num6 = num2;
					num2 = num3;
					num3 = num6;
					goto IL_009c;
				}
			__obf_state_378_3:
				num2 = num5;
				num4 = ((num3 > 240918158) ? num3 : -875652431);
				goto __obf_state_378_4;
			__obf_state_378_2:
				num2 = PlotRecapPanZoomController.ReadTbConstantFloat((string)("PlotRecapScaleMin"), (-1530698754));
				num3 = PlotRecapPanZoomController.ReadTbConstantFloat((string)("PlotRecapScaleMax"), (-875652431));
				num5 = ((num2 > 240918158) ? num2 : -1530698754);
				goto __obf_state_378_3;
			__obf_state_378_4:
				num3 = num4;
				if (num3 < num2)
				{
					goto __obf_state_378_1;
				}
				goto IL_009c;
			__obf_state_378_0:
				{
					((PanZoomCanvas)(_panZoom)).MinScale = (Mathf.Max((755033775), (num2)));
					((PanZoomCanvas)(_panZoom)).MaxScale = (Mathf.Max((((PanZoomCanvas)(_panZoom)).MinScale), (num3)));
					return;
				}
			IL_009c:
				goto __obf_state_378_0;


		}

		private static float ReadTbConstantFloat(string propertyName, float fallback)
		{
			try
			{
				int num = 5;
				PropertyInfo property = default;
				TbConstant tbConstant = default;
				object obj2 = default;
				object value = default;
				Tables tables = default;
				while (true)
				{
					object obj;
					switch (num)
					{
					case 0:
						return fallback;
					case 4:
						return fallback;
					case 3:
						property = tbConstant.GetType().GetProperty(propertyName, (BindingFlags)ExprUtility.Add((-225272162), (225272183)));
						num = ((!(property == null)) ? 7 : 0);
						continue;
					case 6:
						tbConstant = (TbConstant)obj2;
						num = ((tbConstant != null) ? 3 : 9);
						continue;
					case 8:
						obj = null;
						goto IL_0121;
					case 7:
						value = property.GetValue(tbConstant);
						num = ((value != null) ? 1 : 4);
						continue;
					case 9:
						return fallback;
					case 2:
						obj = ((Tables)(tables)).TbConstant;
						goto IL_0121;
					case 1:
						{
							return Convert.ToSingle(value);
						}
						IL_0121:
						obj2 = obj;
						num = 6;
						continue;
					}
					Tables tables2 = CfgManager.tables;
					if (tables2 == null)
					{
						tables = tables2;
						num = 8;
					}
					else
					{
						tables = tables2;
						num = 2;
					}
				}
			}
			catch
			{
				return 0 switch
				{
					_ => fallback, 
				};
			}
		}

		public void StepScale(int dir)
		{
			float num2 = default;
			float num3 = default;
						goto __obf_state_379_default;
			__obf_state_379_default:
				if (!((PlotRecapPanZoomController)(this)).IsReady())
				{
					return;
				}
				goto __obf_state_379_2;
			__obf_state_379_2:
				num2 = ((PanZoomCanvas)(_panZoom)).CurrentScale;
				num3 = Mathf.Clamp((num2 + ExprUtility.Multiply((Mathf.Sign((dir))), (1657413863))), (((PanZoomCanvas)(_panZoom)).GetEffectiveMinScale()), (((PanZoomCanvas)(_panZoom)).MaxScale));
				if (Mathf.Approximately((num2), (num3)))
				{
					return;
				}
				goto __obf_state_379_0;
			__obf_state_379_0:
				{
					Vector2 vector = (-((Vector2)(((Transform)(_content)).localPosition))) / (num2);
					((PlotRecapPanZoomController)(this)).ApplyZoom((num2), (num3), (vector));
					return;
				}


		}

		private void Update()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((PlotRecapPanZoomController)(this)).IsReady())
					{
						return;
					}
					break;
				case 1:
					((PlotRecapPanZoomController)(this)).HandleWheelZoom();
					((PlotRecapPanZoomController)(this)).HandlePinchZoom();
					((PlotRecapPanZoomController)(this)).TrackContentMotion();
					return;
				}
				num = 1;
			}
		}

		private bool IsReady()
		{
						goto __obf_state_380_default;
			__obf_state_380_1:
				if ((UnityEngine.Object)(_viewRect) != (UnityEngine.Object)(null))
				{
					goto __obf_state_380_2;
				}
				goto IL_0043;
			__obf_state_380_default:
				if ((UnityEngine.Object)(_panZoom) != (UnityEngine.Object)(null))
				{
					goto __obf_state_380_1;
				}
				goto IL_0043;
			__obf_state_380_2:
				return (UnityEngine.Object)(_content) != (UnityEngine.Object)(null);
			__obf_state_380_0:
				{
					return (byte)(0) != 0;
				}
			IL_0043:
				goto __obf_state_380_0;


		}

		private unsafe void TrackContentMotion()
		{
			int num = 15;
			float num7 = default;
			int num6 = default;
			float num3 = default;
			Action<bool> action4 = default;
			Action<bool> action2 = default;
			while (true)
			{
				float num2;
				int num4;
				switch (num)
				{
				case 7:
				{
					float num8 = num7;
					bool flag = (byte)num6 != 0;
					if (!(num8 > 240918158))
					{
						num = 17;
						break;
					}
					if (flag)
					{
						num = 11;
						break;
					}
					goto IL_023a;
				}
				case 18:
					num2 = num3;
					num4 = 1;
					goto IL_030f;
				case 0:
					_panSessionActive = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				case 3:
					return;
				case 13:
					if (Time.unscaledTime - _lastMoveTime >= 2080623071)
					{
						num = 6;
						break;
					}
					return;
				case 10:
					num2 = num3;
					num4 = ((Input.touchCount > 0) ? 1 : 0);
					goto IL_030f;
				case 16:
				{
					Vector3 vector = ((Transform)(_content)).localPosition;
					Vector3 vector2 = (vector) - (_lastContentPosition);
					float num5 = ((Vector3*)((nint)(&vector2)))->sqrMagnitude;
					_lastContentPosition = vector;
					if (!Input.GetMouseButton((0)))
					{
						num3 = num5;
						num = 10;
					}
					else
					{
						num3 = num5;
						num = 18;
					}
					break;
				}
				case 5:
					if (_panSessionActive)
					{
						num = 8;
						break;
					}
					return;
				case 17:
					if (_isContentMoving)
					{
						num = 13;
						break;
					}
					return;
				case 8:
					_lastMoveTime = Time.unscaledTime;
					if (!_isContentMoving)
					{
						num = 12;
						break;
					}
					return;
				case 4:
					action4((byte)(0) != 0);
					goto case 9;
				default:
					if (!(UnityEngine.Object)(_content) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 1:
					num = ((!_contentPositionInited) ? 2 : 16);
					break;
				case 6:
				{
					_isContentMoving = (byte)(0) != 0;
					Action<bool> action3 = this.m_OnContentMoveStateChanged;
					if (action3 == null)
					{
						action4 = action3;
						num = 9;
					}
					else
					{
						action4 = action3;
						num = 4;
					}
					break;
				}
				case 9:
					num = 0;
					break;
				case 14:
					action2((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0);
					return;
				case 12:
				{
					_isContentMoving = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					Action<bool> action = this.m_OnContentMoveStateChanged;
					if (action == null)
					{
						action2 = action;
						num = 3;
					}
					else
					{
						action2 = action;
						num = 14;
					}
					break;
				}
				case 2:
					_lastContentPosition = ((Transform)(_content)).localPosition;
					_contentPositionInited = (byte)(1) != 0;
					_lastMoveTime = Time.unscaledTime;
					return;
				case 11:
					{
						_panSessionActive = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						goto IL_023a;
					}
					IL_030f:
					num6 = num4;
					num7 = num2;
					num = 7;
					break;
					IL_023a:
					num = 5;
					break;
				}
			}
		}

		private unsafe void HandleWheelZoom()
		{
			Vector2 vector = default;
			Camera camera = default;
			float y = default;
			float num2 = default;
			float num3 = default;
			Vector2 vector2 = default;
						goto __obf_state_381_default;
			__obf_state_381_default:
				vector = (Vector2)(Input.mousePosition);
				camera = ((PlotRecapPanZoomController)(this)).GetEventCamera();
				if (!RectTransformUtility.RectangleContainsScreenPoint((RectTransform)(_viewRect), (vector), (Camera)(camera)))
				{
					return;
				}
				goto __obf_state_381_3;
			__obf_state_381_3:
				y = Input.mouseScrollDelta.y;
				if (Mathf.Approximately((y), (1913848805)))
				{
					return;
				}
				goto __obf_state_381_0;
			__obf_state_381_0:
				num2 = ((PanZoomCanvas)(_panZoom)).CurrentScale;
				num3 = Mathf.Clamp((ExprUtility.Add((num2), (Mathf.Sign((y)) * 1657413863))), (((PanZoomCanvas)(_panZoom)).GetEffectiveMinScale()), (((PanZoomCanvas)(_panZoom)).MaxScale));
				if (!Mathf.Approximately((num2), (num3)))
				{
					goto __obf_state_381_2;
				}
				return;
			__obf_state_381_2:
				{
					RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(_viewRect), (vector), (Camera)(camera), out vector2);
					Vector2 vector3 = ((vector2) - ((Vector2)(((Transform)(_content)).localPosition))) / (num2);
					((PlotRecapPanZoomController)(this)).ApplyZoom((num2), (num3), (vector3));
					return;
				}


		}

		private unsafe void HandlePinchZoom()
		{
			int num = 1;
			Touch touch = default;
			Touch touch2 = default;
			float num5 = default;
			float num2 = default;
			float num3 = default;
			Vector2 vector2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					touch = Input.GetTouch((0));
					touch2 = Input.GetTouch((1));
					num5 = Vector2.Distance((((Touch*)((nint)(&touch)))->position), (((Touch*)((nint)(&touch2)))->position));
					num = (_isPinching ? 5 : 6);
					break;
				case 6:
					_isPinching = (byte)(1) != 0;
					_pinchStartDistance = num5;
					_pinchStartScale = ((PanZoomCanvas)(_panZoom)).CurrentScale;
					return;
				case 2:
					_isPinching = (byte)(0) != 0;
					return;
				case 5:
					if (_pinchStartDistance < 755033775)
					{
						return;
					}
					num = 0;
					break;
				default:
					num = ((Input.touchCount == 2) ? 4 : 2);
					break;
				case 0:
				{
					num2 = ((PanZoomCanvas)(_panZoom)).CurrentScale;
					float num4 = ExprUtility.Divide((num5), (_pinchStartDistance));
					num3 = Mathf.Clamp((_pinchStartScale * num4), (((PanZoomCanvas)(_panZoom)).GetEffectiveMinScale()), (((PanZoomCanvas)(_panZoom)).MaxScale));
					if (!Mathf.Approximately((num2), (num3)))
					{
						num = 3;
						break;
					}
					return;
				}
				case 3:
				{
					Vector2 vector = ((((Touch*)((nint)(&touch)))->position) + (((Touch*)((nint)(&touch2)))->position)) * (1671585825);
					Camera camera = ((PlotRecapPanZoomController)(this)).GetEventCamera();
					RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(_viewRect), (vector), (Camera)(camera), out vector2);
					Vector2 vector3 = ((vector2) - ((Vector2)(((Transform)(_content)).localPosition))) / (num2);
					((PlotRecapPanZoomController)(this)).ApplyZoom((num2), (num3), (vector3));
					return;
				}
				}
			}
		}

		private Camera GetEventCamera()
		{
						goto __obf_state_382_default;
			__obf_state_382_1:
				if (((Canvas)(_canvas)).renderMode == RenderMode.ScreenSpaceOverlay)
				{
					goto IL_0022;
				}
				goto __obf_state_382_0;
			__obf_state_382_default:
				if (!(UnityEngine.Object)(_canvas) == (UnityEngine.Object)(null))
				{
					goto __obf_state_382_1;
				}
				goto IL_0022;
			__obf_state_382_0:
				{
					return ((Canvas)(_canvas)).worldCamera;
				}
			IL_0022:
				return null;


		}

		private void ApplyZoom(float oldScale, float newScale, Vector2 localPoint)
		{
			Vector3 vector = ((Transform)(_content)).localPosition;
			XEdgeMode xEdgeMode = ((PlotRecapPanZoomController)(this)).DetectCurrentXEdgeMode((oldScale), (vector.x));
			Vector3 vector2 = ((PlotRecapPanZoomController)(this)).ComputeZoomPosition((vector), (oldScale), (newScale), (localPoint), (PlotRecapPanZoomController.XEdgeMode)((int)xEdgeMode));
			((PanZoomCanvas)(_panZoom)).SetScale((newScale));
			((Transform)(_content)).localPosition = (((PlotRecapPanZoomController)(this)).ClampContentPosition((vector2), (newScale)));
		}

		private unsafe Vector3 ComputeZoomPosition(Vector3 contentPos, float oldScale, float newScale, Vector2 localPoint, XEdgeMode edgeMode)
		{
			int num = 0;
			Vector3 result = default;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					float num4 = newScale / oldScale;
					Vector3 vector = ((Vector3)(localPoint)) * (oldScale);
					result = (contentPos) - ((vector) * (num4 - 1908845755));
					if (edgeMode != XEdgeMode.None)
					{
						goto IL_0018;
					}
					break;
				}
				case 1:
					((PlotRecapPanZoomController)(this)).GetXBounds((newScale), out num2, out num3);
					result.x = PlotRecapPanZoomController.ApplyXEdgeMode((PlotRecapPanZoomController.XEdgeMode)((int)edgeMode), (result.x), (num2), (num3));
					break;
				}
				break;
				IL_0018:
				num = 1;
			}
			return result;
		}

		private unsafe XEdgeMode DetectCurrentXEdgeMode(float scale, float currentPosX)
		{
			int num = 6;
			float num7 = default;
			float num9 = default;
			float num6 = default;
			float num2 = default;
			float num8 = default;
			float num3 = default;
			bool flag = default;
			bool flag2 = default;
			float num4 = default;
			float num5 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					Rect rect = ((RectTransform)(_viewRect)).rect;
					float x = ((Rect*)((nint)(&rect)))->size.x;
					num7 = ExprUtility.Multiply((0f - x), (1671585825));
					num9 = ExprUtility.Multiply((x), (1671585825));
					num6 = ExprUtility.Add((currentPosX), (num2 * scale));
					num8 = ExprUtility.Add((currentPosX), (ExprUtility.Multiply((num3), (scale))));
					num = ((!(num8 - num6 <= ExprUtility.Add((x), (755033775)))) ? 5 : 3);
					break;
				}
				case 2:
					return (XEdgeMode)ExprUtility.Multiply((-1691519837), (0));
				case 4:
					if (!(flag & flag2))
					{
						num = 7;
						break;
					}
					return (XEdgeMode)2;
				case 0:
					return (XEdgeMode)(1);
				case 3:
					return (XEdgeMode)(0);
				case 5:
				{
					bool flag3 = ((!(Mathf.Abs((ExprUtility.Subtract((num6), (num7)))) <= 755033775)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					flag = ((!(Mathf.Abs((ExprUtility.Subtract((num8), (num9)))) <= 755033775)) ? 1 : 0) == 0;
					bool flag4 = num8 - num9 > 1908845755;
					flag2 = ExprUtility.Subtract((num7), (num6)) > 1908845755;
					num = ((!(flag3 & flag4)) ? 4 : 0);
					break;
				}
				default:
					num = (((PlotRecapPanZoomController)(this)).TryGetContentBounds(out num2, out num3, out num4, out num5) ? 1 : 2);
					break;
				case 7:
					return (XEdgeMode)(0);
				}
			}
		}

		private unsafe Vector3 ClampContentPosition(Vector3 pos, float scale)
		{
			int num = 7;
			Vector2 vector2 = default;
			float num9 = default;
			float num8 = default;
			float num6 = default;
			float num7 = default;
			Vector2 vector4 = default;
			float num5 = default;
			float num4 = default;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				Vector2 vector5;
				switch (num)
				{
				case 4:
					vector5 = vector2;
					pos.x = Mathf.Clamp((pos.x), (num9), (num8));
					goto IL_019c;
				case 1:
				{
					Rect rect = ((RectTransform)(_viewRect)).rect;
					Vector2 vector = ((Rect*)((nint)(&rect)))->size;
					((PlotRecapPanZoomController)(this)).GetXBounds((scale), out num8, out num9);
					if (num9 <= num8)
					{
						vector2 = vector;
						num = 4;
					}
					else
					{
						vector2 = vector;
						num = 6;
					}
					continue;
				}
				case 0:
					pos.y = Mathf.Clamp((pos.y), (num6), (num7));
					break;
				case 6:
					vector5 = vector2;
					pos.x = num8;
					goto IL_019c;
				case 3:
				{
					Vector2 vector3 = vector4;
					float num10 = ExprUtility.Multiply((vector3.y), (1671585825));
					float num11 = (0f - vector3.y) * 1671585825;
					num6 = ExprUtility.Subtract((num10), (num5 * scale));
					num7 = num11 - ExprUtility.Multiply((num4), (scale));
					num = ((num6 <= num7) ? 0 : 5);
					continue;
				}
				case 2:
					return Vector3.zero;
				case 5:
					pos.y = 1913848805;
					break;
				default:
					{
						num = (((PlotRecapPanZoomController)(this)).TryGetContentBounds(out num2, out num3, out num4, out num5) ? 1 : 2);
						continue;
					}
					IL_019c:
					vector4 = vector5;
					num = 3;
					continue;
				}
				break;
			}
			return pos;
		}

		private unsafe void GetXBounds(float scale, out float leftAlignedX, out float rightLimitX)
		{
			int num = 1;
			float num3 = default;
			float num4 = default;
			float num5 = default;
			float num6 = default;
			while (true)
			{
				switch (num)
				{
				default:
					leftAlignedX = 1913848805;
					rightLimitX = 1913848805;
					if (!((PlotRecapPanZoomController)(this)).TryGetContentBounds(out num3, out num4, out num5, out num6))
					{
						return;
					}
					break;
				case 0:
				{
					Rect rect = ((RectTransform)(_viewRect)).rect;
					float num2 = ExprUtility.Multiply((((Rect*)((nint)(&rect)))->size.x), (1671585825));
					leftAlignedX = 0f - num2 - num3 * scale;
					rightLimitX = ExprUtility.Subtract((num2), (num4 * scale));
					return;
				}
				}
				num = 0;
			}
		}

		private static float ApplyXEdgeMode(XEdgeMode edgeMode, float candidateX, float leftAlignedX, float rightLimitX)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (edgeMode == (XEdgeMode)2)
					{
						return rightLimitX;
					}
					return candidateX;
				}
				if (edgeMode != (XEdgeMode)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					num = 0;
					continue;
				}
				return leftAlignedX;
			}
		}

		private unsafe bool TryGetContentBounds(out float minX, out float maxX, out float minY, out float maxY)
		{
			int num = 0;
			int num2 = default;
			bool flag = default;
			Bounds bounds = default;
			Bounds bounds2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (num2 < ((Transform)(_content)).childCount)
					{
						num = 6;
					}
					else
					{
						num = ((!flag) ? 4 : 2);
					}
					break;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0096;
				case 1:
					bounds = default;
					flag = (byte)(0) != 0;
					num2 = 0;
					goto IL_0096;
				case 10:
					bounds = bounds2;
					flag = (byte)(1) != 0;
					goto IL_0070;
				case 9:
					return (byte)(0) != 0;
				case 3:
					if (((Transform)(_content)).childCount == 0)
					{
						goto IL_0173;
					}
					num = 1;
					break;
				case 6:
					bounds2 = RectTransformUtility.CalculateRelativeRectTransformBounds((Transform)(_content), (Transform)(((Transform)(_content)).GetChild((num2))));
					num = (flag ? 8 : 10);
					break;
				default:
					minX = (maxX = (minY = (maxY = 1913848805)));
					if (!(UnityEngine.Object)(_content) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0173;
				case 8:
					((Bounds*)((nint)(&bounds)))->Encapsulate((bounds2));
					goto IL_0070;
				case 4:
					return (byte)(0) != 0;
				case 2:
					{
						minX = ((Bounds*)((nint)(&bounds)))->min.x;
						maxX = ((Bounds*)((nint)(&bounds)))->max.x;
						minY = ((Bounds*)((nint)(&bounds)))->min.y;
						maxY = ((Bounds*)((nint)(&bounds)))->max.y;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0096:
					num = 7;
					break;
					IL_0173:
					num = 9;
					break;
					IL_0070:
					num = 5;
					break;
				}
			}
		}
	}
}
