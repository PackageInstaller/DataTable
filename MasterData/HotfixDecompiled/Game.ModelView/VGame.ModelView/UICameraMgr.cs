namespace VGame.ModelView
{
	public class UICameraMgr
	{
		public delegate void OnCameraChangedDelegate();

		private static UICameraMgr _instance;

		private Camera mainCamera;

		public OnCameraChangedDelegate OnCameraChanged;

		private Camera _indexMainCamera;

		private Camera _uiCamera;

		private Canvas _canvas;

		private RectTransform _canvasRectTransform;

		public Camera IndexMainCamera
		{
			get
			{
				int num = 3;
				GameObject gameObject2 = default;
				UICameraMgr uICameraMgr = default;
				UICameraMgr uICameraMgr2 = default;
				object indexMainCamera = default;
				while (true)
				{
					UICameraMgr uICameraMgr3;
					object obj;
					switch (num)
					{
					case 1:
					{
						GameObject gameObject = GameObject.Find((string)("Index/Global/MainCamera"));
						if ((object)gameObject == null)
						{
							gameObject2 = gameObject;
							uICameraMgr = this;
							num = 2;
						}
						else
						{
							gameObject2 = gameObject;
							uICameraMgr = this;
							num = 4;
						}
						break;
					}
					case 4:
						uICameraMgr3 = uICameraMgr;
						obj = ((GameObject)(gameObject2)).GetComponent<Camera>();
						goto IL_00a0;
					case 2:
						uICameraMgr3 = uICameraMgr;
						obj = null;
						goto IL_00a0;
					case 5:
						uICameraMgr2._indexMainCamera = (Camera)indexMainCamera;
						goto IL_005f;
					default:
						if ((UnityEngine.Object)(_indexMainCamera) == (UnityEngine.Object)(null))
						{
							num = 1;
							break;
						}
						goto IL_005f;
					case 0:
						{
							return _indexMainCamera;
						}
						IL_005f:
						num = 0;
						break;
						IL_00a0:
						indexMainCamera = obj;
						uICameraMgr2 = uICameraMgr3;
						num = 5;
						break;
					}
				}
			}
		}

		public Camera CurrentCamera => mainCamera;

		public Camera uiCamera
		{
			get
			{
				int num = 6;
				PanelMgr panelMgr = default;
				UICameraMgr uICameraMgr5 = default;
				UICameraMgr uICameraMgr6 = default;
				GameObject gameObject = default;
				UICameraMgr uICameraMgr2 = default;
				object obj2 = default;
				UICameraMgr uICameraMgr = default;
				object obj = default;
				while (true)
				{
					UICameraMgr uICameraMgr4;
					object obj4;
					UICameraMgr uICameraMgr3;
					object obj3;
					switch (num)
					{
					case 5:
					{
						PanelMgr panelMgr2 = YIUIFramework.Singleton<PanelMgr>.Inst;
						if (panelMgr2 == null)
						{
							panelMgr = panelMgr2;
							uICameraMgr5 = this;
							num = 2;
						}
						else
						{
							panelMgr = panelMgr2;
							uICameraMgr5 = this;
							num = 0;
						}
						break;
					}
					case 2:
						uICameraMgr4 = uICameraMgr5;
						obj4 = null;
						goto IL_0110;
					case 3:
						uICameraMgr3 = uICameraMgr6;
						obj3 = null;
						goto IL_0139;
					case 8:
						gameObject = GameObject.Find((string)("YIUIRoot"));
						if ((object)gameObject == null)
						{
							uICameraMgr6 = this;
							num = 3;
						}
						else
						{
							uICameraMgr6 = this;
							num = 9;
						}
						break;
					case 0:
						uICameraMgr4 = uICameraMgr5;
						obj4 = panelMgr.UICamera;
						goto IL_0110;
					case 9:
						uICameraMgr3 = uICameraMgr6;
						obj3 = ((GameObject)(gameObject)).GetComponentInChildren<Camera>();
						goto IL_0139;
					default:
						if (!(UnityEngine.Object)(_uiCamera))
						{
							num = 5;
							break;
						}
						goto IL_00ce;
					case 7:
						uICameraMgr2._uiCamera = (Camera)obj2;
						goto IL_00ce;
					case 1:
						uICameraMgr._uiCamera = (Camera)obj;
						if (!(UnityEngine.Object)(_uiCamera))
						{
							num = 8;
							break;
						}
						goto IL_00ce;
					case 4:
						{
							return _uiCamera;
						}
						IL_0139:
						obj2 = obj3;
						uICameraMgr2 = uICameraMgr3;
						num = 7;
						break;
						IL_00ce:
						num = 4;
						break;
						IL_0110:
						obj = obj4;
						uICameraMgr = uICameraMgr4;
						num = 1;
						break;
					}
				}
			}
		}

		public Canvas Canvas
		{
			get
			{
								goto __obf_state_877_default;
				__obf_state_877_default:
					if (!(UnityEngine.Object)(_canvas))
					{
						goto __obf_state_877_1;
					}
					goto IL_001a;
				__obf_state_877_1:
					{
						GameObject gameObject = GameObject.Find((string)("YIUIRoot"));
						_canvas = ((UnityEngine.Component)(((Transform)(((GameObject)(gameObject)).transform)).Find((string)("YIUICanvas")))).GetComponent<Canvas>();
						goto IL_001a;
					}
				__obf_state_877_2:
					{
						return _canvas;
					}
				IL_001a:
					goto __obf_state_877_2;


			}
		}

		private RectTransform CanvasRectTransform
		{
			get
			{
								goto __obf_state_878_default;
				__obf_state_878_1:
					_canvasRectTransform = ((UnityEngine.Component)(((UICameraMgr)(this)).Canvas)).GetComponent<RectTransform>();
					goto IL_003f;
				__obf_state_878_default:
					if (!(UnityEngine.Object)(_canvasRectTransform))
					{
						goto __obf_state_878_1;
					}
					goto IL_003f;
				__obf_state_878_2:
					{
						return _canvasRectTransform;
					}
				IL_003f:
					goto __obf_state_878_2;


			}
		}

		private Rect UIViewport
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return new Rect(1913848805, 1913848805, Screen.width, Screen.height);
					case 1:
						return ((Camera)(((UICameraMgr)(this)).uiCamera)).pixelRect;
					}
					num = ((UnityEngine.Object)(((UICameraMgr)(this)).uiCamera) != (UnityEngine.Object)(null) ? 1 : 2);
				}
			}
		}

		public static UICameraMgr Instance
		{
			get
			{
				if (_instance == null)
				{
					switch (0)
					{
					}
					_instance = new UICameraMgr();
					_instance.mainCamera = Camera.main;
				}
				return _instance;
			}
		}

		public void ReloadMainCamera(Camera cam = null)
		{
			int num = 13;
			UniversalAdditionalCameraData universalAdditionalCameraData2 = default;
			OnCameraChangedDelegate onCameraChangedDelegate = default;
			UniversalAdditionalCameraData universalAdditionalCameraData = default;
			Transform transform = default;
			Camera camera = default;
			UICameraMgr uICameraMgr3 = default;
			Camera camera3 = default;
			UICameraMgr uICameraMgr = default;
			object obj8 = default;
			int num5 = default;
			object obj7 = default;
			object obj6 = default;
			object obj2 = default;
			int num3 = default;
			object obj = default;
			while (true)
			{
				UICameraMgr uICameraMgr2;
				Camera camera2;
				object obj3;
				int num4;
				object obj4;
				object obj5;
				switch (num)
				{
				case 11:
					if ((UnityEngine.Object)(mainCamera) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 5:
					((GameObject)(((UnityEngine.Component)(mainCamera)).gameObject)).Active((((byte)(1))) != 0);
					((UnityEngine.Component)(mainCamera)).tag = (string)("MainCamera");
					universalAdditionalCameraData2 = ((Camera)(mainCamera)).GetUniversalAdditionalCameraData();
					if ((UnityEngine.Object)(universalAdditionalCameraData2) != (UnityEngine.Object)(null))
					{
						num = 17;
						break;
					}
					goto IL_022c;
				case 0:
					onCameraChangedDelegate();
					goto case 2;
				case 8:
					((UniversalAdditionalCameraData)(universalAdditionalCameraData)).cameraStack.Add(((UICameraMgr)(this)).uiCamera);
					goto IL_02ee;
				case 6:
					transform = ((UnityEngine.Component)(mainCamera)).transform;
					if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_02fa;
				case 4:
				{
					uICameraMgr3.mainCamera = camera3;
					OnCameraChangedDelegate onCameraChanged = OnCameraChanged;
					if (onCameraChanged == null)
					{
						onCameraChangedDelegate = onCameraChanged;
						num = 2;
					}
					else
					{
						onCameraChangedDelegate = onCameraChanged;
						num = 0;
					}
					break;
				}
				case 2:
					num = 11;
					break;
				case 7:
					((UniversalAdditionalCameraData)(((Camera)(camera)).GetUniversalAdditionalCameraData())).cameraStack.Remove(((UICameraMgr)(this)).uiCamera);
					((GameObject)(((UnityEngine.Component)(camera)).gameObject)).Active((((byte)(0))) != 0);
					goto IL_02fa;
				case 9:
					uICameraMgr2 = uICameraMgr;
					camera2 = cam;
					goto IL_03fc;
				case 16:
					universalAdditionalCameraData = ((Camera)(mainCamera)).GetUniversalAdditionalCameraData();
					if (!((UniversalAdditionalCameraData)(universalAdditionalCameraData)).cameraStack.Contains(((UICameraMgr)(this)).uiCamera))
					{
						num = 8;
						break;
					}
					goto IL_02ee;
				case 1:
					((Camera)(((UICameraMgr)(this)).uiCamera)).depth = (((Camera)(mainCamera)).depth + 1908845755);
					goto IL_00f1;
				case 17:
					((UniversalAdditionalCameraData)(universalAdditionalCameraData2)).stopNaN = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					goto IL_022c;
				case 15:
					Log.LogInfo((string)(obj8), (num5), (string)(obj7), (string)(obj6), (string)(((Transform)(((UnityEngine.Component)(mainCamera)).transform)).ToCompactString()));
					RenderUtility.SetupActiveCameraSuperResolution((Camera)(mainCamera));
					UnityEngine.Rendering.Universal.RenderManager.currentCamera = mainCamera;
					((DeviceProfileManager)(DeviceProfileManager.Instance)).OnDeviceGradeChange((-1));
					return;
				case 18:
					obj3 = obj2;
					num4 = num3;
					obj4 = obj;
					obj5 = null;
					goto IL_044c;
				case 19:
					obj3 = obj2;
					num4 = num3;
					obj4 = obj;
					obj5 = ((Transform)(((UnityEngine.Component)(transform)).transform)).ToCompactString();
					goto IL_044c;
				case 12:
				{
					int num2 = Time.frameCount;
					string text = VGame.Mono.TransformExtensions.GetHierarchyPath((Transform)(((UnityEngine.Component)(mainCamera)).transform));
					if ((object)transform == null)
					{
						obj = text;
						num3 = num2;
						obj2 = "[{0}]ReloadMainCamera {1} {2} -> {3}";
						num = 18;
					}
					else
					{
						obj = text;
						num3 = num2;
						obj2 = "[{0}]ReloadMainCamera {1} {2} -> {3}";
						num = 19;
					}
					break;
				}
				case 10:
					uICameraMgr2 = uICameraMgr;
					camera2 = ((UICameraMgr)(this)).IndexMainCamera;
					goto IL_03fc;
				case 14:
					if ((UnityEngine.Object)(((UICameraMgr)(this)).uiCamera) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_00f1;
				default:
					camera = Camera.main;
					if (!(UnityEngine.Object)(cam) == (UnityEngine.Object)(null))
					{
						uICameraMgr = this;
						num = 9;
					}
					else
					{
						uICameraMgr = this;
						num = 10;
					}
					break;
				case 3:
					{
						if ((UnityEngine.Object)(mainCamera) != (UnityEngine.Object)(camera))
						{
							num = 6;
							break;
						}
						return;
					}
					IL_022c:
					num = 12;
					break;
					IL_02fa:
					num = 16;
					break;
					IL_02ee:
					num = 14;
					break;
					IL_044c:
					obj6 = obj5;
					obj7 = obj4;
					num5 = num4;
					obj8 = obj3;
					num = 15;
					break;
					IL_00f1:
					num = 5;
					break;
					IL_03fc:
					camera3 = camera2;
					uICameraMgr3 = uICameraMgr2;
					num = 4;
					break;
				}
			}
		}

		public Vector2 UIPosToCanvasPos(Vector3 worldPos)
		{
			Vector2 vector = RectTransformUtility.WorldToScreenPoint((Camera)(((UICameraMgr)(this)).uiCamera), (worldPos));
			return ((UICameraMgr)(this)).ScreenPosToCanvasPos((vector));
		}

		public Vector2 WorldToLocalPoint(Vector3 worldPos)
		{
			return ((UICameraMgr)(this)).WorldToLocalPoint((worldPos), (RectTransform)(((UICameraMgr)(this)).CanvasRectTransform));
		}

		public unsafe Vector2 WorldToLocalPoint(Vector3 worldPos, RectTransform rect)
		{
			int num = 1;
			Vector2 result = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!(UnityEngine.Object)(rect) == (UnityEngine.Object)(null)) ? 4 : 3);
					break;
				case 2:
					return Vector2.zero;
				case 3:
					return Vector2.zero;
				default:
					num = ((!(UnityEngine.Object)(mainCamera) == (UnityEngine.Object)(null)) ? 0 : 2);
					break;
				case 4:
				{
					Vector3 vector = ((Camera)(mainCamera)).WorldToScreenPoint((worldPos));
					RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(rect), ((Vector2)(vector)), (Camera)(((UICameraMgr)(this)).uiCamera), out *(Vector2*)((UIntPtr)(&result)));
					return result;
				}
				}
			}
		}

		public Vector2 WorldToScreenPos(Vector3 worldPos)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return Vector2.zero;
				default:
					num = ((UnityEngine.Object)(mainCamera) ? 1 : 2);
					break;
				case 1:
				{
					Vector3 vector = ((Camera)(mainCamera)).WorldToViewportPoint((worldPos));
					return ((UICameraMgr)(this)).ViewPosToCanvasPos(((Vector2)(vector)));
				}
				}
			}
		}

		public Vector2 UIWorldToScreenPos(Vector3 worldPos)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(((UICameraMgr)(this)).uiCamera) ? 2 : 1);
					break;
				case 1:
					return Vector2.zero;
				case 2:
				{
					Vector3 vector = ((Camera)(((UICameraMgr)(this)).uiCamera)).WorldToViewportPoint((worldPos));
					return ((UICameraMgr)(this)).ViewPosToCanvasPos(((Vector2)(vector)));
				}
				}
			}
		}

		public Vector2 ViewPosToCanvasPos(Vector2 viewPos)
		{
			Vector2 result = ((RectTransform)(((UICameraMgr)(this)).CanvasRectTransform)).sizeDelta;
			result.x *= viewPos.x;
			result.y *= viewPos.y;
			return result;
		}

		public unsafe Vector2 ScreenPosToCanvasPos(Vector2 screenPos)
		{
			Vector2 result = ((RectTransform)(((UICameraMgr)(this)).CanvasRectTransform)).sizeDelta;
			Rect rect = ((UICameraMgr)(this)).UIViewport;
			result.x *= ExprUtility.Divide((screenPos.x - ((Rect*)((nint)(&rect)))->x), (((Rect*)((nint)(&rect)))->width));
			result.y *= ExprUtility.Subtract((screenPos.y), (((Rect*)((nint)(&rect)))->y)) / ((Rect*)((nint)(&rect)))->height;
			return result;
		}

		public Vector2 CalcAroundAnchorsCanvasSize(Vector2 min, Vector2 max, Vector2 offsetMin, Vector2 offsetMax)
		{
			Vector2 vector = ((RectTransform)(((UICameraMgr)(this)).CanvasRectTransform)).sizeDelta;
			Vector2 vector2 = (max) - (min);
			vector.x *= vector2.x;
			ref float y = ref vector.y;
			y = ExprUtility.Multiply((y), (vector2.y));
			vector = (vector) - (offsetMin);
			return (vector) + (offsetMax);
		}

		public Vector2 CalcAroundAnchorsCanvasSize(RectTransform rectTransform)
		{
			return ((UICameraMgr)(this)).CalcAroundAnchorsCanvasSize((((RectTransform)(rectTransform)).anchorMin), (((RectTransform)(rectTransform)).anchorMax), (((RectTransform)(rectTransform)).offsetMin), (((RectTransform)(rectTransform)).offsetMax));
		}

		public Vector2 GetCanvasSize()
		{
			return ((RectTransform)(((UICameraMgr)(this)).CanvasRectTransform)).sizeDelta;
		}

		public unsafe float ScreenWidthToCanvasWidth(float x)
		{
			Vector2 vector = ((RectTransform)(((UICameraMgr)(this)).CanvasRectTransform)).sizeDelta;
			Rect rect = ((UICameraMgr)(this)).UIViewport;
			return x / ((Rect*)((nint)(&rect)))->width * vector.x;
		}

		public unsafe float ScreenHeightToCanvasHeight(float y)
		{
			Vector2 vector = ((RectTransform)(((UICameraMgr)(this)).CanvasRectTransform)).sizeDelta;
			Rect rect = ((UICameraMgr)(this)).UIViewport;
			return ExprUtility.Divide((y), (((Rect*)((nint)(&rect)))->height)) * vector.y;
		}

		public Camera GetMainCamera()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(mainCamera))
					{
						return null;
					}
					break;
				case 0:
					return mainCamera;
				}
				num = 0;
			}
		}

		public Vector2 GetSafeCanvasCoordinate(Vector2 screenCoordinate, float left, float right, float top, float bottom)
		{
			left = ((UICameraMgr)(this)).ScreenWidthToCanvasWidth((left));
			right = ((UICameraMgr)(this)).ScreenWidthToCanvasWidth((right));
			top = ((UICameraMgr)(this)).ScreenHeightToCanvasHeight((top));
			bottom = ((UICameraMgr)(this)).ScreenHeightToCanvasHeight((bottom));
			float x = ((RectTransform)(((UICameraMgr)(this)).CanvasRectTransform)).sizeDelta.x;
			float y = ((RectTransform)(((UICameraMgr)(this)).CanvasRectTransform)).sizeDelta.y;
			float num = left;
			float num2 = ExprUtility.Subtract((x), (right));
			float num3 = bottom;
			float num4 = y - top;
			float x2 = Mathf.Clamp((screenCoordinate.x), (num), (num2));
			float y2 = Mathf.Clamp((screenCoordinate.y), (num3), (num4));
			return new Vector2(x2, y2);
		}

		public static void ShowUIOnWorldPosition(Vector3 pos, RectTransform ui)
		{
			Canvas canvas = default;
			Camera camera = default;
			Vector3 vector2 = default;
						goto __obf_state_879_default;
			__obf_state_879_default:
				if ((UnityEngine.Object)(ui) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_879_6;
			__obf_state_879_4:
				if ((UnityEngine.Object)(((Canvas)(canvas)).rootCanvas) != (UnityEngine.Object)(null))
				{
					goto __obf_state_879_1;
				}
				goto IL_0091;
			__obf_state_879_1:
				if ((UnityEngine.Object)(((Canvas)(canvas)).rootCanvas) != (UnityEngine.Object)(canvas))
				{
					goto __obf_state_879_0;
				}
				goto IL_0091;
			__obf_state_879_2:
				{
					Vector3 vector3 = ((Camera)(camera)).WorldToScreenPoint((pos));
					vector2 = ((Camera)(((UICameraMgr)(UICameraMgr.Instance)).uiCamera)).ScreenToViewportPoint((vector3));
					canvas = ((UnityEngine.Component)(ui)).GetComponentInParent<Canvas>();
					goto IL_0085;
				}
			__obf_state_879_6:
				camera = UICameraMgr.Instance.mainCamera;
				if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_879_2;
			__obf_state_879_0:
				canvas = ((Canvas)(canvas)).rootCanvas;
				goto IL_0085;
			__obf_state_879_5:
				{
					Vector2 vector = ((RectTransform)(((UnityEngine.Component)(canvas)).GetComponent<RectTransform>())).sizeDelta;
					((RectTransform)(ui)).anchoredPosition = (new Vector2(vector2.x * vector.x, vector2.y * vector.y));
					return;
				}
			IL_0085:
				goto __obf_state_879_4;
			IL_0091:
				goto __obf_state_879_5;


		}
	}
}
