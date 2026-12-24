namespace VGame.YIUI.Common
{
	public sealed class Item_CommonSwitch : Item_CommonSwitchBase
	{
		private System.Action _clickAction;

		private static readonly int StateOpenHash = Animator.StringToHash((string)("UI_Item_CommonSwich_Open"));

		private static readonly int StateCloseHash = Animator.StringToHash((string)("UI_Item_CommonSwich_Close"));

		private bool _isOn;

		private bool _hasState;

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_CommonSwitchBase)(this)).u_ComClickNodeUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClick)));
			((Animator)(((Item_CommonSwitchBase)(this)).u_ComClickNodeAnimator)).keepAnimatorStateOnDisable = (((byte)(1))) != 0;
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((Item_CommonSwitch)(this)).SnapToState();
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			_clickAction = null;
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_CommonSwitchBase)(this)).u_ComClickNodeUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClick)));
		}

		private void OnClick()
		{
			int num = 0;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					action();
					return;
				}
				System.Action clickAction = _clickAction;
				if (clickAction == null)
				{
					action = clickAction;
					num = 2;
				}
				else
				{
					action = clickAction;
					num = 1;
				}
			}
		}

		public void SetClickAction(System.Action action)
		{
			_clickAction = action;
		}

		public void SetSwitchState(bool on, bool playAnim = false)
		{
			int num = 4;
			Animator animator2 = default;
			Animator animator4 = default;
			int num5 = default;
			int num3 = default;
			while (true)
			{
				Animator animator3;
				int num4;
				int num2;
				switch (num)
				{
				case 7:
					animator3 = animator2;
					num4 = StateOpenHash;
					goto IL_0144;
				case 3:
					((Animator)(animator4)).Play((num5), (0), (1913848805));
					return;
				case 8:
					animator3 = animator2;
					num4 = StateCloseHash;
					goto IL_0144;
				case 1:
					num2 = 1;
					goto IL_0120;
				default:
					num = (_hasState ? 6 : 1);
					break;
				case 6:
					num2 = ((((_isOn == on) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0120;
				case 5:
					if (((Behaviour)(((Item_CommonSwitchBase)(this)).u_ComClickNodeAnimator)).isActiveAndEnabled)
					{
						num = 2;
						break;
					}
					goto IL_0070;
				case 0:
				{
					bool flag = (byte)num3 != 0;
					_isOn = on;
					_hasState = (byte)(1) != 0;
					if (playAnim & flag)
					{
						num = 5;
						break;
					}
					goto IL_0070;
				}
				case 2:
				{
					Animator animator = ((Item_CommonSwitchBase)(this)).u_ComClickNodeAnimator;
					if (!on)
					{
						animator2 = animator;
						num = 8;
					}
					else
					{
						animator2 = animator;
						num = 7;
					}
					break;
				}
				case 9:
					{
						((Item_CommonSwitch)(this)).SnapToState();
						return;
					}
					IL_0120:
					num3 = num2;
					num = 0;
					break;
					IL_0070:
					num = 9;
					break;
					IL_0144:
					num5 = num4;
					animator4 = animator3;
					num = 3;
					break;
				}
			}
		}

		private void SnapToState()
		{
			int num = 2;
			Animator animator4 = default;
			Animator animator2 = default;
			Animator animator = default;
			int num2 = default;
			while (true)
			{
				Animator animator5;
				int num3;
				switch (num)
				{
				case 1:
					animator5 = animator4;
					num3 = StateOpenHash;
					goto IL_00b7;
				case 3:
				{
					Animator animator3 = animator2;
					if (!_isOn)
					{
						animator4 = animator3;
						num = 4;
					}
					else
					{
						animator4 = animator3;
						num = 1;
					}
					break;
				}
				default:
					if (_hasState)
					{
						num = 5;
						break;
					}
					return;
				case 4:
					animator5 = animator4;
					num3 = StateCloseHash;
					goto IL_00b7;
				case 0:
					if (((Behaviour)(animator2)).isActiveAndEnabled)
					{
						num = 3;
						break;
					}
					return;
				case 5:
					animator2 = ((Item_CommonSwitchBase)(this)).u_ComClickNodeAnimator;
					if ((UnityEngine.Object)(animator2) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				case 6:
					{
						((Animator)(animator)).Play((num2), (0), (1908845755));
						((Animator)(animator2)).Update((1913848805));
						return;
					}
					IL_00b7:
					num2 = num3;
					animator = animator5;
					num = 6;
					break;
				}
			}
		}
	}
}
