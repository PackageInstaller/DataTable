namespace VGame.YIUI.BattleGM
{
	public sealed class BattleGMAttrItem : BattleGMAttrItemBase
	{
		private NumericSetItemConfig m_Config;

		private Action<NumericSetItemConfig, FP, bool> m_OnSetValue;

		private bool m_CurrentShown;

		private bool m_CurrentHas;

		private FP m_CurrentValue;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMAttrItemBase)(this)).u_ComZeroButtonUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickZero)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMAttrItemBase)(this)).u_ComMaxButtonUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickMax)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMAttrItemBase)(this)).u_ComSetButtonUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickSet)));
		}

		protected override void OnDisable()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMAttrItemBase)(this)).u_ComZeroButtonUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickZero)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMAttrItemBase)(this)).u_ComMaxButtonUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickMax)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMAttrItemBase)(this)).u_ComSetButtonUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickSet)));
		}

		protected override void OnDestroy()
		{
		}

		public void SetData(NumericSetItemConfig config, Action<NumericSetItemConfig, FP, bool> onSetValue)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((TMP_InputField)(((BattleGMAttrItemBase)(this)).u_ComValueInputFieldTMP_InputField)).text = (string)("0");
					return;
				}
				m_Config = config;
				m_OnSetValue = onSetValue;
				m_CurrentShown = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				((TMP_Text)(((BattleGMAttrItemBase)(this)).u_ComAttrNameTMPTextMeshProUGUI)).text = (string)(config.name);
				if (string.IsNullOrEmpty(((TMP_InputField)(((BattleGMAttrItemBase)(this)).u_ComValueInputFieldTMP_InputField)).text))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public unsafe void ShowCurrent(bool hasValue, FP value)
		{
			int num = 0;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					m_CurrentShown = (byte)(1) != 0;
					m_CurrentHas = flag;
					m_CurrentValue = value;
					num = ((!flag) ? 2 : 5);
					break;
				default:
					flag = (m_Config != null) & hasValue;
					if (m_CurrentShown)
					{
						num = 3;
						break;
					}
					goto IL_0026;
				case 2:
					((TMP_Text)(((BattleGMAttrItemBase)(this)).u_ComCurrentValueTMPTextMeshProUGUI)).text = (string)("N/A");
					return;
				case 3:
					if (flag == m_CurrentHas)
					{
						if (flag)
						{
							num = 4;
							break;
						}
						return;
					}
					goto IL_0026;
				case 4:
					if ((value) == (m_CurrentValue))
					{
						return;
					}
					goto IL_0026;
				case 5:
					{
						((TMP_Text)(((BattleGMAttrItemBase)(this)).u_ComCurrentValueTMPTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0:0.##}"), (((FP*)((nint)(&value)))->AsFloat())));
						return;
					}
					IL_0026:
					num = 1;
					break;
				}
			}
		}

		private void OnClickZero()
		{
						goto __obf_state_1033_default;
			__obf_state_1033_default:
				if (m_Config == null)
				{
					return;
				}
				goto __obf_state_1033_2;
			__obf_state_1033_2:
				if (m_OnSetValue == null)
				{
					return;
				}
				goto __obf_state_1033_0;
			__obf_state_1033_0:
				m_OnSetValue(m_Config, (FP)(0), ((Toggle)(((BattleGMAttrItemBase)(this)).u_ComClearToggleToggle)).isOn);
				return;


		}

		private void OnClickMax()
		{
						goto __obf_state_1034_default;
			__obf_state_1034_default:
				if (m_Config == null)
				{
					return;
				}
				goto __obf_state_1034_2;
			__obf_state_1034_2:
				if (m_OnSetValue == null)
				{
					return;
				}
				goto __obf_state_1034_0;
			__obf_state_1034_0:
				m_OnSetValue(m_Config, (FP)(99999999), ((Toggle)(((BattleGMAttrItemBase)(this)).u_ComClearToggleToggle)).isOn);
				return;


		}

		private void OnClickSet()
		{
			double result = default;
						goto __obf_state_1035_default;
			__obf_state_1035_3:
				if (m_OnSetValue == null)
				{
					return;
				}
				goto __obf_state_1035_2;
			__obf_state_1035_2:
				if (double.TryParse(((TMP_InputField)(((BattleGMAttrItemBase)(this)).u_ComValueInputFieldTMP_InputField)).text, out result))
				{
					goto __obf_state_1035_0;
				}
				return;
			__obf_state_1035_0:
				m_OnSetValue(m_Config, (FP)(result), ((Toggle)(((BattleGMAttrItemBase)(this)).u_ComClearToggleToggle)).isOn);
				return;
			__obf_state_1035_default:
				if (m_Config != null)
				{
					goto __obf_state_1035_3;
				}
				return;


		}
	}
}
