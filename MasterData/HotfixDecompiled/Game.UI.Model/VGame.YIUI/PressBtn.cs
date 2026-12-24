namespace VGame.YIUI
{
	[DisallowMultipleComponent]
	public class PressBtn : Button
	{
		public class PointEvent : UnityEvent
		{
		}

		[SerializeField]
		private ButtonClickedEvent _onLongPress = new ButtonClickedEvent();

		private bool _pressed;

		private int? _activePointerId;

		private int? _tapPointerId;

		private float _pressedTime;

		public float LongPressDuration = 1674237483;

		[SerializeField]
		private PointEvent m_OnPointDown = new PointEvent();

		[SerializeField]
		private PointEvent m_OnPointUp = new PointEvent();

		public bool SeparateTapAndLongPress { get; set; }

		public ButtonClickedEvent onLongPress
		{
			get
			{
				return _onLongPress;
			}
			set
			{
				_onLongPress = value;
			}
		}

		public PointEvent OnPointDown
		{
			get
			{
				return m_OnPointDown;
			}
			set
			{
				m_OnPointDown = value;
			}
		}

		public PointEvent OnPointUp
		{
			get
			{
				return m_OnPointUp;
			}
			set
			{
				m_OnPointUp = value;
			}
		}

		private void Update()
		{
						goto __obf_state_11_default;
			__obf_state_11_2:
				_pressed = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				((UnityEvent)(((PressBtn)(this)).onLongPress)).Invoke();
				return;
			__obf_state_11_default:
				if (!_pressed)
				{
					return;
				}
				goto __obf_state_11_1;
			__obf_state_11_1:
				if (Time.realtimeSinceStartup - _pressedTime >= LongPressDuration)
				{
					goto __obf_state_11_2;
				}
				return;


		}

		protected override void OnDisable()
		{
						goto __obf_state_12_default;
			__obf_state_12_default:
				if (((PressBtn)(this)).SeparateTapAndLongPress)
				{
					goto __obf_state_12_1;
				}
				goto IL_005c;
			__obf_state_12_1:
				_pressed = (byte)(0) != 0;
				_activePointerId = null;
				_tapPointerId = null;
				goto IL_005c;
			__obf_state_12_2:
				{
					((Selectable)(this)).OnDisable();
					return;
				}
			IL_005c:
				goto __obf_state_12_2;


		}

		public override void OnPointerDown(PointerEventData eventData)
		{
						goto __obf_state_13_default;
			__obf_state_13_4:
				((Selectable)(this)).OnPointerDown((PointerEventData)(eventData));
				_pressed = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				if (((PressBtn)(this)).OnPointDown != null)
				{
					goto __obf_state_13_5;
				}
				return;
			__obf_state_13_0:
				if (((Selectable)(this)).IsInteractable())
				{
					goto __obf_state_13_2;
				}
				return;
			__obf_state_13_5:
				((UnityEvent)(((PressBtn)(this)).OnPointDown)).Invoke();
				return;
			__obf_state_13_3:
				if (!_activePointerId.HasValue)
				{
					goto __obf_state_13_1;
				}
				return;
			__obf_state_13_default:
				if (((PressBtn)(this)).SeparateTapAndLongPress)
				{
					goto __obf_state_13_3;
				}
				goto IL_003d;
			__obf_state_13_2:
				_activePointerId = ((PointerEventData)(eventData)).pointerId;
				_tapPointerId = null;
				_pressedTime = Time.realtimeSinceStartup;
				goto IL_003d;
			__obf_state_13_1:
				{
					if (((PointerEventData)(eventData)).button == PointerEventData.InputButton.Left)
					{
						goto __obf_state_13_0;
					}
					return;
				}
			IL_003d:
				goto __obf_state_13_4;


		}

		public void TryClickOnBeginDrag(PointerEventData eventData)
		{
						goto __obf_state_14_default;
			__obf_state_14_3:
				if (!_pressed)
				{
					return;
				}
				goto __obf_state_14_0;
			__obf_state_14_0:
				if (_activePointerId == ((PointerEventData)(eventData)).pointerId)
				{
					goto __obf_state_14_4;
				}
				return;
			__obf_state_14_default:
				if (!((PressBtn)(this)).SeparateTapAndLongPress)
				{
					return;
				}
				goto __obf_state_14_3;
			__obf_state_14_4:
				if (((PointerEventData)(eventData)).button == PointerEventData.InputButton.Left)
				{
					goto __obf_state_14_1;
				}
				return;
			__obf_state_14_1:
				_pressed = (byte)(0) != 0;
				((PointerEventData)(eventData)).eligibleForClick = (((byte)(0))) != 0;
				((Button)(this)).OnPointerClick((PointerEventData)(eventData));
				return;


		}

		public override void OnPointerClick(PointerEventData eventData)
		{
						goto __obf_state_15_default;
			__obf_state_15_default:
				if (((PressBtn)(this)).SeparateTapAndLongPress)
				{
					goto __obf_state_15_2;
				}
				goto IL_0063;
			__obf_state_15_2:
				if (_tapPointerId != ((PointerEventData)(eventData)).pointerId)
				{
					return;
				}
				goto IL_0063;
			__obf_state_15_0:
				{
					((Button)(this)).OnPointerClick((PointerEventData)(eventData));
					return;
				}
			IL_0063:
				goto __obf_state_15_0;


		}

		public override void OnPointerUp(PointerEventData eventData)
		{
			int num = 5;
			PressBtn pressBtn3 = default;
			int? tapPointerId = default;
			PressBtn pressBtn = default;
			while (true)
			{
				PressBtn pressBtn2;
				int? num3;
				switch (num)
				{
				default:
					if (((PressBtn)(this)).SeparateTapAndLongPress)
					{
						num = 3;
						break;
					}
					goto IL_012f;
				case 6:
					((Selectable)(this)).OnPointerUp((PointerEventData)(eventData));
					_pressed = (byte)(0) != 0;
					if (((PressBtn)(this)).OnPointUp != null)
					{
						num = 1;
						break;
					}
					return;
				case 3:
					if (((PointerEventData)(eventData)).button == PointerEventData.InputButton.Left)
					{
						num = 2;
						break;
					}
					return;
				case 1:
					((UnityEvent)(((PressBtn)(this)).OnPointUp)).Invoke();
					return;
				case 0:
					pressBtn3._tapPointerId = tapPointerId;
					_activePointerId = null;
					goto IL_012f;
				case 8:
					pressBtn2 = pressBtn;
					num3 = _activePointerId;
					goto IL_015d;
				case 4:
					pressBtn2 = pressBtn;
					num3 = null;
					goto IL_015d;
				case 2:
				{
					int? activePointerId = _activePointerId;
					int num2 = ((PointerEventData)(eventData)).pointerId;
					if (ExprUtility.And(((activePointerId.GetValueOrDefault() == num2) ? 1 : 0), (activePointerId.HasValue ? 1 : 0)) != 0)
					{
						num = 7;
						break;
					}
					return;
				}
				case 7:
					{
						if (!_pressed)
						{
							pressBtn = this;
							num = 4;
						}
						else
						{
							pressBtn = this;
							num = 8;
						}
						break;
					}
					IL_012f:
					num = 6;
					break;
					IL_015d:
					tapPointerId = num3;
					pressBtn3 = pressBtn2;
					num = 0;
					break;
				}
			}
		}
	}
}
