namespace VGame.YIUI.ActivityCenter
{
	public sealed class Item_DailyActivity_Task : Item_DailyActivity_TaskBase
	{
		private DailyActivityTaskData m_Data;

		private Action<int> m_OnClaim;

		private Action<int> m_OnJump;

		private bool m_ButtonBound;

		protected override void Initialize()
		{
						goto __obf_state_1111_default;
			__obf_state_1111_3:
				((Selectable)(((Item_DailyActivity_TaskBase)(this)).u_ComSliderSlider)).interactable = (((byte)(0))) != 0;
				return;
			__obf_state_1111_default:
				if (!m_ButtonBound)
				{
					goto __obf_state_1111_2;
				}
				goto IL_00ac;
			__obf_state_1111_2:
				((Btn_Common_Small)(((Item_DailyActivity_TaskBase)(this)).u_UIBtn_Common_Small)).SetBtnAction((UnityAction)(new UnityAction(OnBtnClick)));
				m_ButtonBound = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				goto IL_00ac;
			__obf_state_1111_1:
				{
					if ((UnityEngine.Object)(((Item_DailyActivity_TaskBase)(this)).u_ComSliderSlider) != (UnityEngine.Object)(null))
					{
						goto __obf_state_1111_3;
					}
					return;
				}
			IL_00ac:
				goto __obf_state_1111_1;


		}

		public void SetData(DailyActivityTaskData data, Action<int> onClaim, Action<int> onJump)
		{
			int num = 5;
			TextMeshProUGUI textMeshProUGUI2 = default;
			object obj = default;
			int num5 = default;
			int num4 = default;
			bool flag2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				TextMeshProUGUI textMeshProUGUI;
				string text;
				switch (num)
				{
				case 1:
					num3 = ((data.State == (EnumComRewardStatus)3) ? 1 : 0);
					goto IL_0219;
				default:
					m_Data = data;
					m_OnClaim = onClaim;
					m_OnJump = onJump;
					if (data != null)
					{
						num = 7;
						break;
					}
					return;
				case 6:
					((TMP_Text)(textMeshProUGUI2)).text = (string)(obj);
					num5 = Math.Max(data.Target, ExprUtility.Xor((-2097817526), (-2097817525)));
					num4 = Mathf.Clamp((data.Progress), (ExprUtility.Multiply((-1691519837), (0))), (num5));
					((TMP_Text)(((Item_DailyActivity_TaskBase)(this)).u_ComTxt_ProgressTextMeshProUGUI)).text = (string)($"{num4}/{num5}");
					if ((UnityEngine.Object)(((Item_DailyActivity_TaskBase)(this)).u_ComSliderSlider) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0150;
				case 8:
					textMeshProUGUI = textMeshProUGUI2;
					text = string.Empty;
					goto IL_0209;
				case 4:
					flag2 = data.State == (EnumComRewardStatus)(1);
					num = ((data.State != (EnumComRewardStatus)2) ? 1 : 3);
					break;
				case 2:
					((UnityEngine.UI.Slider)(((Item_DailyActivity_TaskBase)(this)).u_ComSliderSlider)).minValue = (1913848805);
					((UnityEngine.UI.Slider)(((Item_DailyActivity_TaskBase)(this)).u_ComSliderSlider)).maxValue = (1908845755);
					((UnityEngine.UI.Slider)(((Item_DailyActivity_TaskBase)(this)).u_ComSliderSlider)).value = (ExprUtility.Divide((num4), (num5)));
					goto IL_0150;
				case 7:
					textMeshProUGUI = ((Item_DailyActivity_TaskBase)(this)).u_ComTxtTextMeshProUGUI;
					text = data.Title;
					if (text == null)
					{
						obj = text;
						textMeshProUGUI2 = textMeshProUGUI;
						num = 8;
						break;
					}
					goto IL_0209;
				case 3:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0219;
				case 0:
					{
						bool flag = (byte)num2 != 0;
						((Item_DailyActivity_Task)(this)).BindReward((Item_CommonItem_1)(((Item_DailyActivity_TaskBase)(this)).u_UIItem_CommonItem_1), (data.RewardItemIds[0]), (data.RewardCounts[ExprUtility.Multiply((-1691519837), (0))]), ((flag2 ? ((byte)1) : ((byte)0))) != 0);
						((Item_DailyActivity_Task)(this)).BindReward((Item_CommonItem_1)(((Item_DailyActivity_TaskBase)(this)).u_UIItem_CommonItem_2), (data.RewardItemIds[1]), (data.RewardCounts[1]), ((flag2 ? ((byte)1) : ((byte)0))) != 0);
						((Item_DailyActivity_Task)(this)).ApplyButton((DailyActivityTaskData)(data), ((flag2 ? ((byte)1) : ((byte)0))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0150:
					num = 4;
					break;
					IL_0219:
					num2 = num3;
					num = 0;
					break;
					IL_0209:
					obj = text;
					textMeshProUGUI2 = textMeshProUGUI;
					num = 6;
					break;
				}
			}
		}

		public void HoldShowPose()
		{
			int num = 0;
			UIAnimationAdapter uIAnimationAdapter = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((UIAnimationAdapter)(uIAnimationAdapter)).SampleAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (1908845755));
					return;
				}
				UIAnimationAdapter uIAnimationAdapter2 = base.uIAnimationAdapter;
				if ((object)uIAnimationAdapter2 == null)
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 2;
				}
				else
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 1;
				}
			}
		}

		private void BindReward(Item_CommonItem_1 item, int itemId, int count, bool canClaim)
		{
			if (item == null)
			{
				return;
			}
			int num = 6;
			Item_CommonItem_1 item_CommonItem_3 = default;
			Item_CommonItem_1 item_CommonItem_ = default;
			object obj = default;
			while (true)
			{
				Item_CommonItem_1 item_CommonItem_2;
				object obj2;
				switch (num)
				{
				default:
					if (((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemId)) != null)
					{
						num = 1;
						break;
					}
					goto IL_004f;
				case 3:
					item_CommonItem_2 = item_CommonItem_3;
					obj2 = new System.Action(OnRewardClick);
					goto IL_0144;
				case 0:
					((GameObject)(((UnityEngine.Component)(item.OwnerRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((Item_CommonItem_1)(item)).SetClickOverride((System.Action)(null));
					return;
				case 1:
					if (itemId <= 0)
					{
						goto IL_004f;
					}
					num = 5;
					break;
				case 5:
					((GameObject)(((UnityEngine.Component)(item.OwnerRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((Item_CommonItem_1)(item)).UpdateDormFavorData((itemId), (count), ((((canClaim ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0);
					if (!canClaim)
					{
						item_CommonItem_3 = item;
						num = 4;
					}
					else
					{
						item_CommonItem_3 = item;
						num = 3;
					}
					break;
				case 4:
					item_CommonItem_2 = item_CommonItem_3;
					obj2 = null;
					goto IL_0144;
				case 2:
					{
						((Item_CommonItem_1)(item_CommonItem_)).SetClickOverride((System.Action)(obj));
						return;
					}
					IL_0144:
					obj = obj2;
					item_CommonItem_ = item_CommonItem_2;
					num = 2;
					break;
					IL_004f:
					num = 0;
					break;
				}
			}
		}

		private void ApplyButton(DailyActivityTaskData data, bool canClaim, bool claimed)
		{
			int num = (claimed ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					((Item_DailyActivity_TaskBase)(this)).ApplyStateComplete((Item_DailyActivity_TaskBase.EComplete)(ExprUtility.Xor((-2097817526), (-2097817525))));
					num = ((!canClaim) ? 5 : 4);
					break;
				default:
					((Item_DailyActivity_TaskBase)(this)).ApplyStateComplete((Item_DailyActivity_TaskBase.EComplete)(ExprUtility.Multiply((-1691519837), (0))));
					((Btn_Common_Small)(((Item_DailyActivity_TaskBase)(this)).u_UIBtn_Common_Small)).SetBtnName((string)("已领取"));
					((Btn_Common_Small)(((Item_DailyActivity_TaskBase)(this)).u_UIBtn_Common_Small)).SetBtnState((Btn_Common_Small.EBtn_Cultivation_BigState)(2));
					return;
				case 3:
					((Btn_Common_Small)(((Item_DailyActivity_TaskBase)(this)).u_UIBtn_Common_Small)).SetBtnName((string)("前往"));
					((Btn_Common_Small)(((Item_DailyActivity_TaskBase)(this)).u_UIBtn_Common_Small)).SetBtnState((Btn_Common_Small.EBtn_Cultivation_BigState)(1));
					return;
				case 5:
					num = ((data.JumpId <= 0) ? 2 : 3);
					break;
				case 4:
					((Btn_Common_Small)(((Item_DailyActivity_TaskBase)(this)).u_UIBtn_Common_Small)).SetBtnName((string)("可领取"));
					((Btn_Common_Small)(((Item_DailyActivity_TaskBase)(this)).u_UIBtn_Common_Small)).SetBtnState((Btn_Common_Small.EBtn_Cultivation_BigState)(0));
					return;
				case 2:
					((Btn_Common_Small)(((Item_DailyActivity_TaskBase)(this)).u_UIBtn_Common_Small)).SetBtnName((string)("前往"));
					((Btn_Common_Small)(((Item_DailyActivity_TaskBase)(this)).u_UIBtn_Common_Small)).SetBtnState((Btn_Common_Small.EBtn_Cultivation_BigState)(2));
					return;
				}
			}
		}

		private void OnBtnClick()
		{
			int num = 9;
			Action<int> action2 = default;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					Action<int> onClaim = m_OnClaim;
					if (onClaim == null)
					{
						action2 = onClaim;
						num = 8;
					}
					else
					{
						action2 = onClaim;
						num = 4;
					}
					break;
				}
				case 6:
					if (m_Data.JumpId > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 7;
						break;
					}
					return;
				case 4:
					action2(m_Data.TaskId);
					return;
				default:
					if (m_Data != null)
					{
						num = 3;
						break;
					}
					return;
				case 7:
				{
					Action<int> onJump = m_OnJump;
					if (onJump == null)
					{
						action = onJump;
						num = 1;
					}
					else
					{
						action = onJump;
						num = 5;
					}
					break;
				}
				case 3:
					num = ((m_Data.State == (EnumComRewardStatus)ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 0);
					break;
				case 0:
					if (m_Data.State == EnumComRewardStatus.ERewardStatusLocked)
					{
						num = 6;
						break;
					}
					return;
				case 5:
					action(m_Data.JumpId);
					return;
				case 1:
					return;
				case 8:
					return;
				}
			}
		}

		private void OnRewardClick()
		{
			int num = 0;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
				{
					Action<int> onClaim = m_OnClaim;
					if (onClaim == null)
					{
						action = onClaim;
						num = 2;
					}
					else
					{
						action = onClaim;
						num = 3;
					}
					break;
				}
				default:
					if (m_Data == null)
					{
						return;
					}
					num = 1;
					break;
				case 3:
					action(m_Data.TaskId);
					return;
				}
			}
		}
	}
}
