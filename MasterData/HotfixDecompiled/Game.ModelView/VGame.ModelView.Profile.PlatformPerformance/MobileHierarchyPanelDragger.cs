namespace VGame.ModelView.Profile.PlatformPerformance
{
	public class MobileHierarchyPanelDragger : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
	{
		public const float BarHeight = 28f;

		private const int NoPointer = int.MinValue;

		private RectTransform _panel;

		private int _pointerId = -2147483648;

		private Vector2 _lastLocalPoint;

		public static void Create(RectTransform panel, string title)
		{
			System.Type[] array = new System.Type[4];
			array[0] = typeof(RectTransform);
			array[1] = typeof(Image);
			array[2] = typeof(LayoutElement);
			array[3] = typeof(MobileHierarchyPanelDragger);
			GameObject gameObject = new GameObject("DragBar", array);
			((GameObject)(gameObject)).layer = (((GameObject)(((UnityEngine.Component)(panel)).gameObject)).layer);
			((LayoutElement)(((GameObject)(gameObject)).GetComponent<LayoutElement>())).ignoreLayout = (((byte)(1))) != 0;
			RectTransform rectTransform = (RectTransform)((GameObject)(gameObject)).transform;
			((Transform)(rectTransform)).SetParent((Transform)(panel), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((RectTransform)(rectTransform)).anchorMin = (new Vector2(1913848805, 1908845755));
			((RectTransform)(rectTransform)).anchorMax = (new Vector2(1908845755, 1908845755));
			((RectTransform)(rectTransform)).pivot = (new Vector2(1671585825, 1913848805));
			((RectTransform)(rectTransform)).sizeDelta = (new Vector2(1913848805, -1758035220));
			((RectTransform)(rectTransform)).anchoredPosition = (Vector2.zero);
			((Graphic)(((GameObject)(gameObject)).GetComponent<Image>())).color = (new Color(-1104588808, -1104588808, -1104588808, -1032117084));
			((GameObject)(gameObject)).GetComponent<MobileHierarchyPanelDragger>()._panel = panel;
			System.Type[] array2 = new System.Type[2];
			array2[0] = typeof(RectTransform);
			array2[1] = typeof(UnityEngine.UI.Text);
			GameObject gameObject2 = new GameObject("Title", array2);
			((GameObject)(gameObject2)).layer = (((GameObject)(gameObject)).layer);
			RectTransform rectTransform2 = (RectTransform)((GameObject)(gameObject2)).transform;
			((Transform)(rectTransform2)).SetParent((Transform)(rectTransform), (((byte)(0))) != 0);
			((RectTransform)(rectTransform2)).anchorMin = (Vector2.zero);
			((RectTransform)(rectTransform2)).anchorMax = (Vector2.one);
			((RectTransform)(rectTransform2)).offsetMin = (new Vector2(-2021744766, 1913848805));
			((RectTransform)(rectTransform2)).offsetMax = (new Vector2(1095921998, 1913848805));
			UnityEngine.UI.Text text = ((GameObject)(gameObject2)).GetComponent<UnityEngine.UI.Text>();
			((UnityEngine.UI.Text)(text)).font = (Font)(Resources.GetBuiltinResource<Font>((string)("LegacyRuntime.ttf")));
			((UnityEngine.UI.Text)(text)).fontSize = (16);
			((UnityEngine.UI.Text)(text)).alignment = (TextAnchor)(ExprUtility.Add((2018297415), (-2018297411)));
			((Graphic)(text)).color = (new Color(-2076121464, -2076121464, -2076121464, 1908845755));
			((Graphic)(text)).raycastTarget = (((byte)(0))) != 0;
			((UnityEngine.UI.Text)(text)).text = (string)(title);
		}

		public unsafe static void ClampToParent(RectTransform panel)
		{
			Vector2 vector2 = default;
			Vector2 vector = default;
			Rect rect = default;
			RectTransform rectTransform = default;
			Vector2 vector4 = default;
						goto __obf_state_1164_default;
			__obf_state_1164_6:
				if (vector2.x + vector.x < ((Rect*)((nint)(&rect)))->xMin)
				{
					goto __obf_state_1164_1;
				}
				goto IL_028a;
			__obf_state_1164_11:
				if (vector2.y < ((Rect*)((nint)(&rect)))->yMin)
				{
					goto __obf_state_1164_3;
				}
				goto IL_01ab;
			__obf_state_1164_default:
				rectTransform = ((Transform)(panel)).parent as RectTransform;
				if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1164_10;
			__obf_state_1164_8:
				if (ExprUtility.Add((vector4.y), (vector.y)) > ((Rect*)((nint)(&rect)))->yMax)
				{
					goto __obf_state_1164_4;
				}
				goto IL_00fb;
			__obf_state_1164_1:
				vector.x = ExprUtility.Subtract((((Rect*)((nint)(&rect)))->xMin), (vector2.x));
				goto IL_028a;
			__obf_state_1164_7:
				vector.x = ((Rect*)((nint)(&rect)))->xMax - vector4.x;
				goto IL_0087;
			__obf_state_1164_4:
				vector.y = ExprUtility.Subtract((((Rect*)((nint)(&rect)))->yMax), (vector4.y));
				goto IL_00fb;
			__obf_state_1164_10:
				rect = ((RectTransform)(rectTransform)).rect;
				if (((Rect*)((nint)(&rect)))->width <= 1913848805)
				{
					return;
				}
				goto __obf_state_1164_5;
			__obf_state_1164_3:
				vector.y = ((Rect*)((nint)(&rect)))->yMin - vector2.y;
				goto IL_01ab;
			__obf_state_1164_9:
				{
					Rect rect2 = ((RectTransform)(panel)).rect;
					Vector2 vector3 = (Vector2)(((Transform)(panel)).localPosition);
					vector2 = (vector3) + (((Rect*)((nint)(&rect2)))->min);
					vector4 = ((vector3) + (((Rect*)((nint)(&rect2)))->max)) + (new Vector2(1913848805, -1758035220));
					vector = Vector2.zero;
					if (vector4.x > ((Rect*)((nint)(&rect)))->xMax)
					{
						goto __obf_state_1164_7;
					}
					goto IL_0087;
				}
			__obf_state_1164_5:
				if (((Rect*)((nint)(&rect)))->height <= 1913848805)
				{
					return;
				}
				goto __obf_state_1164_9;
			__obf_state_1164_2:
				{
					((RectTransform)(panel)).anchoredPosition = ((((RectTransform)(panel)).anchoredPosition) + (vector));
					return;
				}
			IL_028a:
				goto __obf_state_1164_11;
			IL_0087:
				goto __obf_state_1164_6;
			IL_01ab:
				goto __obf_state_1164_8;
			IL_00fb:
				goto __obf_state_1164_2;


		}

		public unsafe void OnBeginDrag(PointerEventData eventData)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 5:
					((PointerEventData)(eventData)).pointerDrag = (GameObject)(null);
					return;
				case 1:
					((PointerEventData)(eventData)).pointerDrag = (GameObject)(null);
					return;
				case 2:
					num = ((!((MobileHierarchyPanelDragger)(this)).TryGetParentLocalPoint((PointerEventData)(eventData), out _lastLocalPoint)) ? 5 : 4);
					break;
				case 0:
					if ((UnityEngine.Object)(_panel) == (UnityEngine.Object)(null))
					{
						goto IL_0058;
					}
					num = 2;
					break;
				default:
					if (_pointerId == -2147483648)
					{
						num = 0;
						break;
					}
					goto IL_0058;
				case 4:
					{
						_pointerId = ((PointerEventData)(eventData)).pointerId;
						((Transform)(_panel)).SetAsLastSibling();
						return;
					}
					IL_0058:
					num = 1;
					break;
				}
			}
		}

		public unsafe void OnDrag(PointerEventData eventData)
		{
			Vector2 vector = default;
						goto __obf_state_1165_default;
			__obf_state_1165_1:
				if (((MobileHierarchyPanelDragger)(this)).TryGetParentLocalPoint((PointerEventData)(eventData), out *(Vector2*)((UIntPtr)(&vector))))
				{
					goto __obf_state_1165_2;
				}
				return;
			__obf_state_1165_default:
				if (((PointerEventData)(eventData)).pointerId != _pointerId)
				{
					return;
				}
				goto __obf_state_1165_1;
			__obf_state_1165_2:
				{
					RectTransform panel = _panel;
					((RectTransform)(panel)).anchoredPosition = ((((RectTransform)(panel)).anchoredPosition) + ((vector) - (_lastLocalPoint)));
					_lastLocalPoint = vector;
					MobileHierarchyPanelDragger.ClampToParent((RectTransform)(_panel));
					return;
				}


		}

		public void OnEndDrag(PointerEventData eventData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((PointerEventData)(eventData)).pointerId == _pointerId)
					{
						break;
					}
					return;
				case 1:
					_pointerId = -2147483648;
					return;
				}
				num = 1;
			}
		}

		private void OnDisable()
		{
			_pointerId = -2147483648;
		}

		private unsafe bool TryGetParentLocalPoint(PointerEventData eventData, out Vector2 localPoint)
		{
			int num = 2;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					localPoint = default;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					rectTransform = ((Transform)(_panel)).parent as RectTransform;
					num = ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null) ? 1 : 0);
					break;
				case 0:
					return RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(rectTransform), (((PointerEventData)(eventData)).position), (Camera)(((PointerEventData)(eventData)).pressEventCamera), out localPoint);
				}
			}
		}
	}
}
