namespace VGame.YIUI
{
	[AddComponentMenu("YIUI/UIButton")]
	public class UIButton : Button
	{
		[SerializeField]
		private bool playBtnAudio = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[SerializeField]
		private string btnAudioName;

		[SerializeField]
		public int btnAudioId;

		[SerializeField]
		private bool crazyClickDetect = (byte)(1) != 0;

		private float crazyClickTimer;

		[SerializeField]
		private float crazyClickInterval = -300083321;

		[SerializeField]
		private bool pressDetect;

		[SerializeField]
		private float pressInterval = 1671585825;

		[CompilerGenerated]
		private Action<BaseEventData> m_OnClickEvent;

		[CompilerGenerated]
		private System.Action m_OnPointerEnterEvent;

		[CompilerGenerated]
		private System.Action m_OnPointerExitEvent;

		public event Action<BaseEventData> OnClickEvent
		{
			[CompilerGenerated]
			add
			{
				int num = 0;
				Action<BaseEventData> action = default;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						Action<BaseEventData> action2 = action;
						Action<BaseEventData> value2 = (Action<BaseEventData>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange(ref this.m_OnClickEvent, value2, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_OnClickEvent;
						break;
					}
					num = 1;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 1;
				Action<BaseEventData> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_OnClickEvent;
						break;
					case 0:
					{
						Action<BaseEventData> action = action2;
						Action<BaseEventData> value2 = (Action<BaseEventData>)Delegate.Remove(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_OnClickEvent, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 0;
				}
			}
		}

		public event System.Action OnPointerEnterEvent
		{
			[CompilerGenerated]
			add
			{
				int num = 1;
				System.Action action = default;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						System.Action action2 = action;
						System.Action value2 = (System.Action)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange(ref this.m_OnPointerEnterEvent, value2, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_OnPointerEnterEvent;
						break;
					}
					num = 0;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 0;
				System.Action action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_OnPointerEnterEvent;
						break;
					case 1:
					{
						System.Action action = action2;
						System.Action value2 = (System.Action)Delegate.Remove(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_OnPointerEnterEvent, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 1;
				}
			}
		}

		public event System.Action OnPointerExitEvent
		{
			[CompilerGenerated]
			add
			{
				int num = 1;
				System.Action action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_OnPointerExitEvent;
						break;
					case 0:
					{
						System.Action action = action2;
						System.Action value2 = (System.Action)Delegate.Combine(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_OnPointerExitEvent, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 0;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 0;
				System.Action action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_OnPointerExitEvent;
						break;
					case 1:
					{
						System.Action action = action2;
						System.Action value2 = (System.Action)Delegate.Remove(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_OnPointerExitEvent, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 1;
				}
			}
		}

		protected override void Awake()
		{
			((Selectable)(this)).Awake();
		}

		public override void OnPointerClick(PointerEventData eventData)
		{
			int num = 11;
			int num3 = default;
			float num4 = default;
			Action<BaseEventData> action = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 0:
				{
					int num2 = num3;
					((Button)(this)).OnPointerClick((PointerEventData)(eventData));
					if (num2 != 0)
					{
						num = 5;
						break;
					}
					return;
				}
				case 4:
					if (!((Selectable)(this)).interactable)
					{
						return;
					}
					num = 9;
					break;
				case 16:
					num5 = (((Selectable)(this)).IsInteractable() ? 1 : 0);
					goto IL_0237;
				case 7:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0237;
				case 8:
					if (btnAudioId == 0)
					{
						num = 12;
						break;
					}
					goto IL_0140;
				case 13:
					num4 = Time.realtimeSinceStartup;
					if (num4 - crazyClickTimer >= crazyClickInterval)
					{
						num = 1;
						break;
					}
					return;
				case 5:
				{
					Action<BaseEventData> action2 = this.m_OnClickEvent;
					if (action2 == null)
					{
						action = action2;
						num = 10;
					}
					else
					{
						action = action2;
						num = 15;
					}
					break;
				}
				case 15:
					action(eventData);
					return;
				case 6:
					if (this.m_OnClickEvent != null)
					{
						num = 2;
						break;
					}
					goto IL_022b;
				case 14:
					if (playBtnAudio)
					{
						num = 8;
						break;
					}
					goto IL_018d;
				case 10:
					return;
				case 1:
					crazyClickTimer = num4;
					goto IL_006c;
				case 9:
					if (crazyClickDetect)
					{
						num = 13;
						break;
					}
					goto IL_006c;
				case 2:
					if (((UIBehaviour)(this)).IsActive())
					{
						num = 16;
						break;
					}
					goto IL_022b;
				default:
					if (((PointerEventData)(eventData)).button == PointerEventData.InputButton.Left)
					{
						num = 4;
						break;
					}
					return;
				case 3:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((btnAudioId), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					goto IL_018d;
				case 12:
					{
						btnAudioId = 9999;
						goto IL_0140;
					}
					IL_006c:
					num = 14;
					break;
					IL_0140:
					num = 3;
					break;
					IL_018d:
					num = 6;
					break;
					IL_022b:
					num = 7;
					break;
					IL_0237:
					num3 = num5;
					num = 0;
					break;
				}
			}
		}

		public override void OnSubmit(BaseEventData eventData)
		{
			int num = 0;
			Action<BaseEventData> action2 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 5:
					action2(eventData);
					return;
				default:
					if (this.m_OnClickEvent != null)
					{
						num = 1;
						break;
					}
					goto IL_0072;
				case 6:
					return;
				case 4:
				{
					Action<BaseEventData> action = this.m_OnClickEvent;
					if (action == null)
					{
						action2 = action;
						num = 6;
					}
					else
					{
						action2 = action;
						num = 5;
					}
					break;
				}
				case 7:
					num4 = (((Selectable)(this)).IsInteractable() ? 1 : 0);
					goto IL_00bd;
				case 1:
					if (((UIBehaviour)(this)).IsActive())
					{
						num = 7;
						break;
					}
					goto IL_0072;
				case 2:
					num4 = 0;
					goto IL_00bd;
				case 3:
					{
						int num2 = num3;
						((Button)(this)).OnSubmit((BaseEventData)(eventData));
						if (num2 != 0)
						{
							num = 4;
							break;
						}
						return;
					}
					IL_0072:
					num = 2;
					break;
					IL_00bd:
					num3 = num4;
					num = 3;
					break;
				}
			}
		}

		public override void OnPointerEnter(PointerEventData eventData)
		{
			int num = 1;
			System.Action action = default;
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
				((Selectable)(this)).OnPointerEnter((PointerEventData)(eventData));
				System.Action action2 = this.m_OnPointerEnterEvent;
				if (action2 == null)
				{
					action = action2;
					num = 0;
				}
				else
				{
					action = action2;
					num = 2;
				}
			}
		}

		public override void OnPointerExit(PointerEventData eventData)
		{
			int num = 1;
			System.Action action = default;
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
				((Selectable)(this)).OnPointerExit((PointerEventData)(eventData));
				System.Action action2 = this.m_OnPointerExitEvent;
				if (action2 == null)
				{
					action = action2;
					num = 0;
				}
				else
				{
					action = action2;
					num = 2;
				}
			}
		}

		public override void OnPointerDown(PointerEventData eventData)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((PointerEventData)(eventData)).button != PointerEventData.InputButton.Left)
					{
						return;
					}
					break;
				case 0:
					((Selectable)(this)).OnPointerDown((PointerEventData)(eventData));
					return;
				}
				num = 0;
			}
		}

		public override void OnPointerUp(PointerEventData eventData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((PointerEventData)(eventData)).button != PointerEventData.InputButton.Left)
					{
						return;
					}
					break;
				case 1:
					((Selectable)(this)).OnPointerUp((PointerEventData)(eventData));
					return;
				}
				num = 1;
			}
		}
	}
}
