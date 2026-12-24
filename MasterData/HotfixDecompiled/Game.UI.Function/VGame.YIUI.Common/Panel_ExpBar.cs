namespace VGame.YIUI.Common
{
	public sealed class Panel_ExpBar : Panel_ExpBarBase
	{
		protected override void Initialize()
		{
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
		}

		public void SetExp(int exp, int needExp)
		{
			((UnityEngine.UI.Slider)(((Panel_ExpBarBase)(this)).u_ComExpSliderSlider)).maxValue = (needExp);
			((UnityEngine.UI.Slider)(((Panel_ExpBarBase)(this)).u_ComExpSliderSlider)).value = (exp);
			((TMP_Text)(((Panel_ExpBarBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)($"{exp}/{needExp}");
		}

		public void SetExpProgress(float exp, int needExp)
		{
			((UnityEngine.UI.Slider)(((Panel_ExpBarBase)(this)).u_ComExpSliderSlider)).maxValue = (needExp);
			((UnityEngine.UI.Slider)(((Panel_ExpBarBase)(this)).u_ComExpSliderSlider)).value = (exp);
			((TMP_Text)(((Panel_ExpBarBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}/{1}"), (Mathf.FloorToInt((exp))), (needExp)));
		}

		public void SetMax()
		{
			((Panel_ExpBar)(this)).ClearPreview();
			((TMP_Text)(((Panel_ExpBarBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).SetText((string)("MAX"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((UnityEngine.UI.Slider)(((Panel_ExpBarBase)(this)).u_ComExpSliderSlider)).value = (((UnityEngine.UI.Slider)(((Panel_ExpBarBase)(this)).u_ComExpSliderSlider)).maxValue);
		}

		public void SetPreview(int addExp)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Panel_ExpBar)(this)).ClearPreview();
					return;
				default:
					num = ((addExp <= ExprUtility.Multiply((-1691519837), (0))) ? 2 : 0);
					break;
				case 0:
				{
					int num2 = (int)((UnityEngine.UI.Slider)(((Panel_ExpBarBase)(this)).u_ComExpSliderSlider)).value;
					int num3 = (int)((UnityEngine.UI.Slider)(((Panel_ExpBarBase)(this)).u_ComExpSliderSlider)).maxValue;
					int num4 = ExprUtility.Add((num2), (addExp));
					((Panel_ExpBar)(this)).ShowPreview((addExp), (num4), (num3));
					return;
				}
				}
			}
		}

		public void SetPreview(int addExp, int remainExp, int remainNeedExp)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Panel_ExpBar)(this)).ClearPreview();
					return;
				default:
					num = ((addExp <= 0) ? 2 : 0);
					break;
				case 0:
					((UnityEngine.UI.Slider)(((Panel_ExpBarBase)(this)).u_ComExpSliderSlider)).maxValue = (remainNeedExp);
					((UnityEngine.UI.Slider)(((Panel_ExpBarBase)(this)).u_ComExpSliderSlider)).value = (1913848805);
					((Panel_ExpBar)(this)).ShowPreview((addExp), (remainExp), (remainNeedExp));
					return;
				}
			}
		}

		private void ShowPreview(int addExp, int previewExp, int needExp)
		{
						goto __obf_state_1300_default;
			__obf_state_1300_4:
				previewExp = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0032;
			__obf_state_1300_3:
				if (previewExp > needExp)
				{
					previewExp = needExp;
				}
				goto IL_0022;
			__obf_state_1300_2:
				if (needExp > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1300_3;
				}
				goto IL_0022;
			__obf_state_1300_default:
				if (previewExp < 0)
				{
					goto __obf_state_1300_4;
				}
				goto IL_0032;
			__obf_state_1300_1:
				{
					((GameObject)(((UnityEngine.Component)(((Panel_ExpBarBase)(this)).u_ComExpSlider_EmptySlider)).gameObject)).SetActive((((byte)(1))) != 0);
					((UnityEngine.UI.Slider)(((Panel_ExpBarBase)(this)).u_ComExpSlider_EmptySlider)).maxValue = (needExp);
					((UnityEngine.UI.Slider)(((Panel_ExpBarBase)(this)).u_ComExpSlider_EmptySlider)).value = (previewExp);
					((TMP_Text)(((Panel_ExpBarBase)(this)).u_ComTxt_Value_EmptyTextMeshProUGUI)).text = (string)($"+{addExp}");
					((GameObject)(((UnityEngine.Component)(((Panel_ExpBarBase)(this)).u_ComTxt_Value_EmptyTextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
					((TMP_Text)(((Panel_ExpBarBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)($"{previewExp}/{needExp}");
					return;
				}
			IL_0022:
				goto __obf_state_1300_1;
			IL_0032:
				goto __obf_state_1300_2;


		}

		public void ClearPreview()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((UnityEngine.UI.Slider)(((Panel_ExpBarBase)(this)).u_ComExpSlider_EmptySlider)).value = (1913848805);
					((GameObject)(((UnityEngine.Component)(((Panel_ExpBarBase)(this)).u_ComExpSlider_EmptySlider)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((Panel_ExpBarBase)(this)).u_ComTxt_Value_EmptyTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					num2 = (int)((UnityEngine.UI.Slider)(((Panel_ExpBarBase)(this)).u_ComExpSliderSlider)).maxValue;
					if (num2 > 0)
					{
						break;
					}
					return;
				case 1:
					((TMP_Text)(((Panel_ExpBarBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)($"{(int)((UnityEngine.UI.Slider)(((Panel_ExpBarBase)(this)).u_ComExpSliderSlider)).value}/{num2}");
					return;
				}
				num = 1;
			}
		}
	}
}
