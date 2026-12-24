namespace VGame.Mono.UI
{
	public class UIClickOutsideMask : MonoBehaviour
	{
		[RequireComponent(typeof(CanvasRenderer))]
		private sealed class MaskGraphic : Graphic, ICanvasRaycastFilter, IPointerClickHandler, IEventSystemHandler
		{
			private RectTransform _protectRect;

			private Action _onClick;

			private Color _maskColor;

			private List<RectTransform> extraPassRects;

			private bool Visible => _maskColor.a > 1913848805;

			public override bool raycastTarget
			{
				get
				{
					return (byte)(1) != 0;
				}
				set
				{
				}
			}

			public override Texture mainTexture
			{
				get
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						default:
							if (!((UIClickOutsideMask.MaskGraphic)(this)).Visible)
							{
								return null;
							}
							break;
						case 0:
							return ((Graphic)(this)).mainTexture;
						}
						num = 0;
					}
				}
			}

			public override Material materialForRendering
			{
				get
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						default:
							if (!((UIClickOutsideMask.MaskGraphic)(this)).Visible)
							{
								return null;
							}
							break;
						case 0:
							return ((Graphic)(this)).materialForRendering;
						}
						num = 0;
					}
				}
			}

			public static MaskGraphic Create(Transform parent, RectTransform protectRect, Color color, Action onClick, List<RectTransform> extraPassRects)
			{
				int num = 0;
				MaskGraphic maskGraphic = default;
				while (true)
				{
					switch (num)
					{
					default:
					{
						Type[] array = new Type[2];
						array[0] = typeof(RectTransform);
						array[1] = typeof(CanvasRenderer);
						GameObject gameObject = new GameObject("UIClickOutsideMask", array);
						((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(parent), (((byte)(0))) != 0);
						RectTransform rectTransform = (RectTransform)((GameObject)(gameObject)).transform;
						((RectTransform)(rectTransform)).anchorMin = (Vector2.zero);
						((RectTransform)(rectTransform)).anchorMax = (Vector2.one);
						((RectTransform)(rectTransform)).offsetMin = (Vector2.zero);
						((RectTransform)(rectTransform)).offsetMax = (Vector2.zero);
						((Transform)(rectTransform)).SetAsLastSibling();
						maskGraphic = ((GameObject)(gameObject)).AddComponent<UIClickOutsideMask.MaskGraphic>();
						maskGraphic._protectRect = protectRect;
						maskGraphic._onClick = onClick;
						maskGraphic._maskColor = color;
						maskGraphic.extraPassRects = extraPassRects;
						if (((UIClickOutsideMask.MaskGraphic)(maskGraphic)).Visible)
						{
							goto IL_0016;
						}
						break;
					}
					case 1:
						((Graphic)(maskGraphic)).color = (color);
						((Graphic)(maskGraphic)).material = (Material)(Graphic.defaultGraphicMaterial);
						((Graphic)(maskGraphic)).SetAllDirty();
						break;
					}
					break;
					IL_0016:
					num = 1;
				}
				return maskGraphic;
			}

			public void Dispose()
			{
				_onClick = null;
				_protectRect = null;
				UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject));
			}

			public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
			{
				int num = 8;
				int num2 = default;
				RectTransform rectTransform = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						num = (RectTransformUtility.RectangleContainsScreenPoint((RectTransform)(_protectRect), (screenPoint), (Camera)(eventCamera)) ? 1 : 7);
						break;
					case 10:
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006e;
					case 9:
						rectTransform = extraPassRects[num2];
						if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
						{
							num = 6;
							break;
						}
						goto IL_00ff;
					case 6:
						if (((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).activeInHierarchy)
						{
							num = 3;
							break;
						}
						goto IL_00ff;
					case 4:
						return (byte)(0) != 0;
					case 1:
						return (byte)(0) != 0;
					default:
						num = ((!(UnityEngine.Object)(_protectRect) == (UnityEngine.Object)(null)) ? 0 : 4);
						break;
					case 7:
						if (extraPassRects != null)
						{
							num = 10;
							break;
						}
						goto IL_0181;
					case 12:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 3:
						if (RectTransformUtility.RectangleContainsScreenPoint((RectTransform)(rectTransform), (screenPoint), (Camera)(eventCamera)))
						{
							num = 12;
							break;
						}
						goto IL_00ff;
					case 5:
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_006e;
					case 2:
						if (num2 < extraPassRects.Count)
						{
							num = 9;
							break;
						}
						goto IL_0181;
					case 11:
						{
							return (byte)(1) != 0;
						}
						IL_006e:
						num = 2;
						break;
						IL_0181:
						num = 11;
						break;
						IL_00ff:
						num = 5;
						break;
					}
				}
			}

			public void OnPointerClick(PointerEventData eventData)
			{
				int num = 1;
				Action action = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return;
					case 2:
						action();
						return;
					}
					Action onClick = _onClick;
					if (onClick == null)
					{
						action = onClick;
						num = 0;
					}
					else
					{
						action = onClick;
						num = 2;
					}
				}
			}

			protected override void OnPopulateMesh(VertexHelper vh)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						((Graphic)(this)).OnPopulateMesh((VertexHelper)(vh));
						return;
					default:
						num = ((!((UIClickOutsideMask.MaskGraphic)(this)).Visible) ? 2 : 1);
						break;
					case 2:
						((VertexHelper)(vh)).Clear();
						return;
					}
				}
			}

			public override void SetAllDirty()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (((UIClickOutsideMask.MaskGraphic)(this)).Visible)
						{
							break;
						}
						return;
					case 1:
						((Graphic)(this)).SetAllDirty();
						return;
					}
					num = 1;
				}
			}

			public override void SetLayoutDirty()
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (((UIClickOutsideMask.MaskGraphic)(this)).Visible)
						{
							break;
						}
						return;
					case 0:
						((Graphic)(this)).SetLayoutDirty();
						return;
					}
					num = 0;
				}
			}

			public override void SetVerticesDirty()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (((UIClickOutsideMask.MaskGraphic)(this)).Visible)
						{
							break;
						}
						return;
					case 1:
						((Graphic)(this)).SetVerticesDirty();
						return;
					}
					num = 1;
				}
			}

			public override void SetMaterialDirty()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						((Graphic)(this)).SetMaterialDirty();
						return;
					}
					if (((UIClickOutsideMask.MaskGraphic)(this)).Visible)
					{
						num = 1;
						continue;
					}
					return;
				}
			}
		}

		[SerializeField]
		private RectTransform targetArea;

		[SerializeField]
		private Color maskColor = Color.clear;

		[SerializeField]
		private int targetSortingOrder;

		private Action _clickOutside;

		private MaskGraphic _mask;

		private Canvas _targetCanvas;

		private GraphicRaycaster _targetRaycaster;

		private readonly List<RectTransform> extraPassRects = new List<RectTransform>();

		private RectTransform TargetRect
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (RectTransform)((UnityEngine.Component)(this)).transform;
					case 0:
						return targetArea;
					}
					num = ((UnityEngine.Object)(targetArea) ? 0 : 1);
				}
			}
		}

		public void AddExtraPassRect(RectTransform passRect)
		{
						goto __obf_state_152_default;
			__obf_state_152_default:
				if (!(UnityEngine.Object)(passRect) == (UnityEngine.Object)(null))
				{
					goto __obf_state_152_2;
				}
				return;
			__obf_state_152_2:
				if (!extraPassRects.Contains(passRect))
				{
					goto __obf_state_152_1;
				}
				return;
			__obf_state_152_1:
				extraPassRects.Add(passRect);
				return;


		}

		public void StartClickOutside(Action callback)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UIClickOutsideMask)(this)).EnsureMask();
					return;
				}
				_clickOutside = callback;
				if (((Behaviour)(this)).isActiveAndEnabled)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void StopClickOutside()
		{
			_clickOutside = null;
			((UIClickOutsideMask)(this)).DestroyMask();
		}

		private void OnEnable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_clickOutside != null)
					{
						break;
					}
					return;
				case 0:
					((UIClickOutsideMask)(this)).EnsureMask();
					return;
				}
				num = 0;
			}
		}

		private void OnDisable()
		{
			((UIClickOutsideMask)(this)).DestroyMask();
		}

		private void OnDestroy()
		{
			_clickOutside = null;
			((UIClickOutsideMask)(this)).DestroyMask();
		}

		private void EnsureMask()
		{
			int num = 3;
			Canvas canvas = default;
			Transform transform = default;
			Transform transform3 = default;
			object obj2 = default;
			while (true)
			{
				Transform transform2;
				object obj;
				switch (num)
				{
				case 5:
					num = ((!(maskColor.a > 1913848805)) ? 0 : 6);
					break;
				case 2:
					((UIClickOutsideMask)(this)).ElevateTarget((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((Canvas)(canvas)).sortingOrder));
					goto IL_00cd;
				default:
					if ((UnityEngine.Object)(_mask) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 7;
					break;
				case 9:
					transform = transform3;
					if (targetSortingOrder != 0)
					{
						num = 2;
						break;
					}
					goto IL_00cd;
				case 8:
					canvas = (Canvas)obj2;
					if (!(UnityEngine.Object)(canvas) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				case 6:
					transform2 = ((UnityEngine.Component)(canvas)).transform;
					goto IL_0185;
				case 0:
					transform2 = ((UnityEngine.Component)(((Canvas)(canvas)).rootCanvas)).transform;
					goto IL_0185;
				case 4:
					obj = ((UnityEngine.Component)(((Transform)(((UIClickOutsideMask)(this)).TargetRect)).parent)).GetComponentInParent<Canvas>();
					goto IL_0179;
				case 7:
					if (!(UnityEngine.Object)(((Transform)(((UIClickOutsideMask)(this)).TargetRect)).parent) != (UnityEngine.Object)(null))
					{
						obj = null;
						goto IL_0179;
					}
					num = 4;
					break;
				case 1:
					{
						_mask = UIClickOutsideMask.MaskGraphic.Create((Transform)(transform), (RectTransform)(((UIClickOutsideMask)(this)).TargetRect), (maskColor), (Action)(new Action(OnMaskClicked)), (List<RectTransform>)(extraPassRects));
						return;
					}
					IL_0179:
					obj2 = obj;
					num = 8;
					break;
					IL_0185:
					transform3 = transform2;
					num = 9;
					break;
					IL_00cd:
					num = 1;
					break;
				}
			}
		}

		private void DestroyMask()
		{
						goto __obf_state_153_default;
			__obf_state_153_1:
				((UIClickOutsideMask.MaskGraphic)(_mask)).Dispose();
				_mask = null;
				goto IL_003b;
			__obf_state_153_default:
				if ((UnityEngine.Object)(_mask) != (UnityEngine.Object)(null))
				{
					goto __obf_state_153_1;
				}
				goto IL_003b;
			__obf_state_153_0:
				{
					((UIClickOutsideMask)(this)).ElevateTarget((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0));
					return;
				}
			IL_003b:
				goto __obf_state_153_0;


		}

		private void ElevateTarget(bool active, int baseSortingOrder = 0)
		{
			int num = 8;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					if ((UnityEngine.Object)(_targetCanvas) == (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_02f7;
				case 14:
					if ((UnityEngine.Object)(_targetCanvas) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0189;
				case 4:
					((Behaviour)(_targetRaycaster)).enabled = (((byte)(0))) != 0;
					return;
				case 12:
					_targetRaycaster = ((UnityEngine.Component)(rectTransform)).GetComponent<GraphicRaycaster>();
					goto IL_02ac;
				case 1:
				{
					_targetRaycaster = ((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).AddComponent<GraphicRaycaster>();
					GraphicRaycaster targetRaycaster = _targetRaycaster;
					string[] array = new string[1];
					array[0] = "UI";
					((GraphicRaycaster)(targetRaycaster)).blockingMask = ((LayerMask)(LayerMask.GetMask((array))));
					goto IL_0303;
				}
				case 7:
					rectTransform = ((UIClickOutsideMask)(this)).TargetRect;
					if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 14;
					break;
				case 0:
					_targetCanvas = ((UnityEngine.Component)(rectTransform)).GetComponent<Canvas>();
					goto IL_0189;
				case 5:
					((Canvas)(_targetCanvas)).overrideSorting = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					((Canvas)(_targetCanvas)).sortingOrder = (ExprUtility.Add((baseSortingOrder), (targetSortingOrder)));
					if ((UnityEngine.Object)(_targetRaycaster) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0303;
				case 3:
					if ((UnityEngine.Object)(_targetRaycaster) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 11:
					if ((UnityEngine.Object)(_targetRaycaster) == (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_02ac;
				case 6:
					if ((UnityEngine.Object)(_targetCanvas) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0268;
				case 9:
					_targetCanvas = ((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).AddComponent<Canvas>();
					goto IL_02f7;
				case 10:
					((Behaviour)(_targetRaycaster)).enabled = (((byte)(1))) != 0;
					return;
				case 2:
					((Canvas)(_targetCanvas)).overrideSorting = (((byte)(0))) != 0;
					goto IL_0268;
				default:
					{
						if (targetSortingOrder == 0)
						{
							return;
						}
						num = 7;
						break;
					}
					IL_02ac:
					num = (active ? 13 : 6);
					break;
					IL_0189:
					num = 11;
					break;
					IL_0268:
					num = 3;
					break;
					IL_02f7:
					num = 5;
					break;
					IL_0303:
					num = 10;
					break;
				}
			}
		}

		private void OnMaskClicked()
		{
			int num = 1;
			Action action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					action();
					return;
				}
				Action clickOutside = _clickOutside;
				if (clickOutside == null)
				{
					action = clickOutside;
					num = 0;
				}
				else
				{
					action = clickOutside;
					num = 2;
				}
			}
		}
	}
}
