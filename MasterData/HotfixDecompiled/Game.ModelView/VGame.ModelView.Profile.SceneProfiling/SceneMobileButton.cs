namespace VGame.ModelView.Profile.SceneProfiling
{
	public class SceneMobileButton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
	{
		[UnityEngine.Header("按钮设置")]
		public Color normalColor = Color.white;

		public Color pressedColor = Color.gray;

		public bool isToggleButton;

		[UnityEngine.Header("事件")]
		public UnityEngine.Events.UnityEvent onButtonDown;

		public UnityEngine.Events.UnityEvent onButtonUp;

		private Image buttonImage;

		private bool isPressed;

		public bool IsPressed => isPressed;

		private void Start()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					buttonImage = ((UnityEngine.Component)(this)).GetComponent<Image>();
					if ((UnityEngine.Object)(buttonImage) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((Graphic)(buttonImage)).color = (normalColor);
					return;
				}
				num = 1;
			}
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			int num = 6;
			UnityEngine.Events.UnityEvent unityEvent4 = default;
			UnityEngine.Events.UnityEvent unityEvent = default;
			UnityEngine.Events.UnityEvent unityEvent2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					isPressed = (isPressed ? 1 : 0) == 0;
					((SceneMobileButton)(this)).UpdateButtonAppearance();
					num = (isPressed ? 2 : 0);
					break;
				case 7:
				{
					isPressed = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((SceneMobileButton)(this)).UpdateButtonAppearance();
					UnityEngine.Events.UnityEvent unityEvent6 = onButtonDown;
					if (unityEvent6 == null)
					{
						unityEvent4 = unityEvent6;
						num = 4;
					}
					else
					{
						unityEvent4 = unityEvent6;
						num = 8;
					}
					break;
				}
				case 0:
				{
					UnityEngine.Events.UnityEvent unityEvent3 = onButtonUp;
					if (unityEvent3 == null)
					{
						unityEvent = unityEvent3;
						num = 3;
					}
					else
					{
						unityEvent = unityEvent3;
						num = 5;
					}
					break;
				}
				case 10:
					return;
				case 2:
				{
					UnityEngine.Events.UnityEvent unityEvent5 = onButtonDown;
					if (unityEvent5 == null)
					{
						unityEvent2 = unityEvent5;
						num = 10;
					}
					else
					{
						unityEvent2 = unityEvent5;
						num = 1;
					}
					break;
				}
				case 4:
					return;
				case 8:
					((UnityEngine.Events.UnityEvent)(unityEvent4)).Invoke();
					return;
				default:
					num = (isToggleButton ? 9 : 7);
					break;
				case 1:
					((UnityEngine.Events.UnityEvent)(unityEvent2)).Invoke();
					return;
				case 3:
					return;
				case 5:
					((UnityEngine.Events.UnityEvent)(unityEvent)).Invoke();
					return;
				}
			}
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			int num = 2;
			UnityEngine.Events.UnityEvent unityEvent = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!isToggleButton)
					{
						num = 3;
						break;
					}
					return;
				case 3:
				{
					isPressed = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((SceneMobileButton)(this)).UpdateButtonAppearance();
					UnityEngine.Events.UnityEvent unityEvent2 = onButtonUp;
					if (unityEvent2 == null)
					{
						unityEvent = unityEvent2;
						num = 0;
					}
					else
					{
						unityEvent = unityEvent2;
						num = 1;
					}
					break;
				}
				case 1:
					((UnityEngine.Events.UnityEvent)(unityEvent)).Invoke();
					return;
				case 0:
					return;
				}
			}
		}

		private void UpdateButtonAppearance()
		{
			int num = 0;
			Image image3 = default;
			Image image = default;
			Color color = default;
			while (true)
			{
				Image image2;
				Color color2;
				switch (num)
				{
				case 3:
					image2 = image3;
					color2 = pressedColor;
					goto IL_008c;
				default:
					if ((UnityEngine.Object)(buttonImage) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				case 2:
				{
					Image image4 = buttonImage;
					if (!isPressed)
					{
						image3 = image4;
						num = 1;
					}
					else
					{
						image3 = image4;
						num = 3;
					}
					break;
				}
				case 1:
					image2 = image3;
					color2 = normalColor;
					goto IL_008c;
				case 4:
					{
						((Graphic)(image)).color = (color);
						return;
					}
					IL_008c:
					color = color2;
					image = image2;
					num = 4;
					break;
				}
			}
		}

		public void SetPressed(bool pressed)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					isPressed = pressed;
					((SceneMobileButton)(this)).UpdateButtonAppearance();
					return;
				}
				if (isToggleButton)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void ResetButton()
		{
			isPressed = (byte)(0) != 0;
			((SceneMobileButton)(this)).UpdateButtonAppearance();
		}
	}
}
