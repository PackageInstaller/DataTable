namespace VGame.YIUI.Common
{
	public sealed class Tog_CommonSwitch : Tog_CommonSwitchBase
	{
		private bool m_IsOn;

		private CoachPrivilegeData _coachPrivilege;

		public const string GuideCompleteKey_ActiviteBtn = "CoachPrivilege100001";

		private const string NoActClipName = "UI_Tog_CommonSwitch_NOAct";

		private const string ActClipName = "UI_Tog_CommonSwitch_Act";

		private const string CanCelClipName = "UI_Tog_CommonSwitch_CanCel";

		protected override void Initialize()
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_CoachUpdatePrivilegeActiveState>)(new Action<Evt_CoachUpdatePrivilegeActiveState>(PrivilegeActiveStateChanged)), (((byte)(0))) != 0);
					return;
				}
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 1;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 0;
				}
			}
		}

		private void PrivilegeActiveStateChanged(Evt_CoachUpdatePrivilegeActiveState evt)
		{
						goto __obf_state_1340_default;
			__obf_state_1340_3:
				Tog_CommonSwitch.FireGuideComplete((string)("CoachPrivilege100001"));
				return;
			__obf_state_1340_2:
				if (evt.PrivilegeID == _coachPrivilege.ID)
				{
					goto __obf_state_1340_0;
				}
				return;
			__obf_state_1340_0:
				if (evt.IsEnabled)
				{
					goto __obf_state_1340_3;
				}
				return;
			__obf_state_1340_default:
				if (_coachPrivilege == null)
				{
					return;
				}
				goto __obf_state_1340_2;


		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_CoachUpdatePrivilegeActiveState>)(new Action<Evt_CoachUpdatePrivilegeActiveState>(PrivilegeActiveStateChanged)));
					return;
				}
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 0;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 1;
				}
			}
		}

		public void BindData(CoachPrivilegeData coachPrivilege)
		{
			if (coachPrivilege != null)
			{
				switch (0)
				{
				}
				_coachPrivilege = coachPrivilege;
				m_IsOn = coachPrivilege.IsEnabled;
			}
		}

		public void ApplySwitchVisualState()
		{
			int num = 9;
			Tog_CommonSwitch tog_CommonSwitch2 = default;
			int num5 = default;
			CanvasGroup canvasGroup4 = default;
			object obj3 = default;
			CanvasGroup canvasGroup8 = default;
			float num4 = default;
			CanvasGroup canvasGroup3 = default;
			CanvasGroup canvasGroup6 = default;
			Tog_CommonSwitch tog_CommonSwitch = default;
			CanvasGroup canvasGroup2 = default;
			CanvasGroup canvasGroup10 = default;
			float num6 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				object obj4;
				CanvasGroup canvasGroup5;
				float num3;
				Tog_CommonSwitch tog_CommonSwitch3;
				int num7;
				CanvasGroup canvasGroup;
				float num2;
				switch (num)
				{
				case 4:
					((Tog_CommonSwitchBase)(tog_CommonSwitch2)).ApplyStateTogswitch((Tog_CommonSwitchBase.ETogswitch)(num5));
					if (!(UnityEngine.Object)(((Tog_CommonSwitchBase)(this)).u_ComImg_ActiveRectTransform) != (UnityEngine.Object)(null))
					{
						obj2 = null;
						goto IL_0208;
					}
					num = 12;
					break;
				case 12:
					obj2 = ((UnityEngine.Component)(((Tog_CommonSwitchBase)(this)).u_ComImg_ActiveRectTransform)).GetComponent<CanvasGroup>();
					goto IL_0208;
				case 11:
					canvasGroup4 = (CanvasGroup)obj3;
					if ((UnityEngine.Object)(((Tog_CommonSwitchBase)(this)).u_ComImg_LockRectTransform) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					obj4 = null;
					goto IL_0215;
				case 10:
					((CanvasGroup)(canvasGroup8)).alpha = (num4);
					goto IL_00f9;
				case 15:
					if ((UnityEngine.Object)(canvasGroup3) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				case 1:
					canvasGroup5 = canvasGroup6;
					num3 = 1908845755;
					goto IL_0265;
				case 3:
					obj4 = ((UnityEngine.Component)(((Tog_CommonSwitchBase)(this)).u_ComImg_LockRectTransform)).GetComponent<CanvasGroup>();
					goto IL_0215;
				case 7:
					tog_CommonSwitch3 = tog_CommonSwitch;
					num7 = 1;
					goto IL_01f9;
				case 13:
					canvasGroup = canvasGroup2;
					num2 = 1913848805;
					goto IL_023c;
				case 6:
					tog_CommonSwitch3 = tog_CommonSwitch;
					num7 = 0;
					goto IL_01f9;
				case 14:
					((CanvasGroup)(canvasGroup10)).alpha = (num6);
					return;
				case 2:
				{
					CanvasGroup canvasGroup9 = canvasGroup3;
					if (!m_IsOn)
					{
						canvasGroup6 = canvasGroup9;
						num = 1;
					}
					else
					{
						canvasGroup6 = canvasGroup9;
						num = 16;
					}
					break;
				}
				default:
					if (!m_IsOn)
					{
						tog_CommonSwitch = this;
						num = 7;
					}
					else
					{
						tog_CommonSwitch = this;
						num = 6;
					}
					break;
				case 0:
				{
					CanvasGroup canvasGroup7 = canvasGroup4;
					if (!m_IsOn)
					{
						canvasGroup2 = canvasGroup7;
						num = 13;
					}
					else
					{
						canvasGroup2 = canvasGroup7;
						num = 5;
					}
					break;
				}
				case 16:
					canvasGroup5 = canvasGroup6;
					num3 = 1913848805;
					goto IL_0265;
				case 8:
					canvasGroup3 = (CanvasGroup)obj;
					if ((UnityEngine.Object)(canvasGroup4) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_00f9;
				case 5:
					{
						canvasGroup = canvasGroup2;
						num2 = 1908845755;
						goto IL_023c;
					}
					IL_00f9:
					num = 15;
					break;
					IL_0215:
					obj = obj4;
					num = 8;
					break;
					IL_0208:
					obj3 = obj2;
					num = 11;
					break;
					IL_023c:
					num4 = num2;
					canvasGroup8 = canvasGroup;
					num = 10;
					break;
					IL_01f9:
					num5 = num7;
					tog_CommonSwitch2 = tog_CommonSwitch3;
					num = 4;
					break;
					IL_0265:
					num6 = num3;
					canvasGroup10 = canvasGroup5;
					num = 14;
					break;
				}
			}
		}

		public void SetSwitchState(CoachPrivilegeData coachPrivilege)
		{
			if (coachPrivilege != null)
			{
				switch (0)
				{
				}
				((Tog_CommonSwitch)(this)).BindData((CoachPrivilegeData)(coachPrivilege));
				((Tog_CommonSwitch)(this)).ApplySwitchVisualState();
			}
		}

		private static void FireGuideComplete(string key)
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
			{
				Key = key
			}));
		}

		public void PlayTransition(bool toOn)
		{
			int num = 1;
			UIAnimationAdapter uIAnimationAdapter3 = default;
			UIAnimationAdapter uIAnimationAdapter = default;
			object obj = default;
			while (true)
			{
				UIAnimationAdapter uIAnimationAdapter2;
				string text;
				switch (num)
				{
				case 3:
					((GameObject)(((UnityEngine.Component)(((Tog_CommonSwitchBase)(this)).u_ComImg_ActiveRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_010a;
				case 7:
					uIAnimationAdapter2 = uIAnimationAdapter3;
					text = "UI_Tog_CommonSwitch_Act";
					goto IL_0138;
				case 4:
				{
					UIAnimationAdapter uIAnimationAdapter4 = ((Tog_CommonSwitchBase)(this)).u_ComUIAnimationAdapter;
					if (!toOn)
					{
						uIAnimationAdapter3 = uIAnimationAdapter4;
						num = 5;
					}
					else
					{
						uIAnimationAdapter3 = uIAnimationAdapter4;
						num = 7;
					}
					break;
				}
				default:
					if ((UnityEngine.Object)(((Tog_CommonSwitchBase)(this)).u_ComImg_ActiveRectTransform) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_010a;
				case 6:
					if ((UnityEngine.Object)(((Tog_CommonSwitchBase)(this)).u_ComImg_LockRectTransform) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_00cb;
				case 0:
					((GameObject)(((UnityEngine.Component)(((Tog_CommonSwitchBase)(this)).u_ComImg_LockRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					goto IL_00cb;
				case 5:
					uIAnimationAdapter2 = uIAnimationAdapter3;
					text = "UI_Tog_CommonSwitch_CanCel";
					goto IL_0138;
				case 2:
					{
						((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter)).Play((string)(obj), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
						return;
					}
					IL_00cb:
					num = 4;
					break;
					IL_0138:
					obj = text;
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 2;
					break;
					IL_010a:
					num = 6;
					break;
				}
			}
		}

		public void PlayNoAct()
		{
			((ETTask)(((UIAnimationAdapter)(((Tog_CommonSwitchBase)(this)).u_ComUIAnimationAdapter)).Play((string)("UI_Tog_CommonSwitch_NOAct"), (((byte)(0))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
		}
	}
}
