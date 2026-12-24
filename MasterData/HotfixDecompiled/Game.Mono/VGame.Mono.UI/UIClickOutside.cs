namespace VGame.Mono.UI
{
	public class UIClickOutside : MonoBehaviour
	{
		[SerializeField]
		private RectTransform targetArea;

		[SerializeField]
		private bool includeChildren = (byte)(1) != 0;

		private Action _clickOutside;

		public void StartClickOutside(Action callback)
		{
			_clickOutside = callback;
		}

		public void StopClickOutside()
		{
			_clickOutside = null;
		}

		private void Update()
		{
			int num = 2;
			Action action = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (_clickOutside != null)
					{
						num = 5;
						break;
					}
					return;
				case 1:
					action();
					return;
				case 5:
					if (!((UIClickOutside)(this)).IsClickInsideTargetArea(((Vector2)(Input.mousePosition))))
					{
						num = 3;
						break;
					}
					return;
				default:
					if (Input.GetMouseButtonDown((ExprUtility.Multiply((-1691519837), (0)))))
					{
						num = 4;
						break;
					}
					return;
				case 0:
					return;
				case 3:
				{
					Action clickOutside = _clickOutside;
					if (clickOutside == null)
					{
						action = clickOutside;
						num = 0;
					}
					else
					{
						action = clickOutside;
						num = 1;
					}
					break;
				}
				}
			}
		}

		private unsafe bool IsClickInsideTargetArea(Vector2 screenPosition)
		{
			int num = 3;
			Vector2 vector = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 1:
					num = (includeChildren ? 0 : 4);
					continue;
				case 0:
					return ((UIClickOutside)(this)).IsClickInsideAnyChild((screenPosition));
				case 4:
					return (byte)(0) != 0;
				}
				RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(targetArea), (screenPosition), (Camera)(((UIClickOutside)(this)).GetEventCamera()), out *(Vector2*)((UIntPtr)(&vector)));
				Rect rect = ((RectTransform)(targetArea)).rect;
				num = ((!((Rect*)((nint)(&rect)))->Contains((vector))) ? 1 : 2);
			}
		}

		private unsafe bool IsClickInsideAnyChild(Vector2 screenPosition)
		{
			int num = 3;
			RectTransform[] array = default;
			int num2 = default;
			RectTransform rectTransform = default;
			Vector2 vector = default;
			while (true)
			{
				switch (num)
				{
				default:
					array = ((UnityEngine.Component)(targetArea)).GetComponentsInChildren<RectTransform>();
					num2 = 0;
					goto IL_005d;
				case 0:
				{
					RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(rectTransform), (screenPosition), (Camera)(((UIClickOutside)(this)).GetEventCamera()), out *(Vector2*)((UIntPtr)(&vector)));
					Rect rect = ((RectTransform)(rectTransform)).rect;
					if (((Rect*)((nint)(&rect)))->Contains((vector)))
					{
						num = 2;
						break;
					}
					goto IL_002c;
				}
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_005d;
				case 1:
					rectTransform = array[num2];
					if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(targetArea))
					{
						num = 0;
						break;
					}
					goto IL_002c;
				case 2:
					return (byte)(1) != 0;
				case 6:
					num = ((num2 < array.Length) ? 1 : 4);
					break;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_005d:
					num = 6;
					break;
					IL_002c:
					num = 5;
					break;
				}
			}
		}

		private Camera GetEventCamera()
		{
			Canvas canvas = default;
						goto __obf_state_151_default;
			__obf_state_151_default:
				canvas = ((UnityEngine.Component)(this)).GetComponentInParent<Canvas>();
				if ((UnityEngine.Object)(canvas) != (UnityEngine.Object)(null))
				{
					goto __obf_state_151_2;
				}
				goto IL_001a;
			__obf_state_151_2:
				if (((Canvas)(canvas)).renderMode == RenderMode.ScreenSpaceOverlay)
				{
					return null;
				}
				goto IL_001a;
			__obf_state_151_0:
				{
					return ((Canvas)(canvas)).worldCamera;
				}
			IL_001a:
				if ((object)canvas == null)
				{
					return null;
				}
				goto __obf_state_151_0;


		}
	}
}
