namespace VGame.YIUI.ActivityCenter
{
	public sealed class Item_Manual_DailyBonus : Item_Manual_DailyBonusBase
	{
		private const string AnimClaimableLoop = "ClaimableLoop";

		private const string AnimClaimableStop = "ClaimableStop";

		private NewSevenGuideActivityTaskData m_Data;

		private Action<int> m_OnClaim;

		private bool m_ClaimableLooping;

		protected override void Initialize()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Item_Manual_DailyBonusBase)(this)).u_ComSliderSlider) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((Selectable)(((Item_Manual_DailyBonusBase)(this)).u_ComSliderSlider)).interactable = (((byte)(0))) != 0;
					return;
				}
				num = 1;
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			m_ClaimableLooping = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		protected override void OnDestroy()
		{
		}

		public void SetData(NewSevenGuideActivityTaskData data, Action<int> onClaim)
		{
			int num = 1;
			int num4 = default;
			int num3 = default;
			bool flag2 = default;
			int num2 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				default:
					m_Data = data;
					m_OnClaim = onClaim;
					num4 = Math.Max(data.Target, ExprUtility.Xor((-2097817526), (-2097817525)));
					num3 = Mathf.Clamp((data.Progress), (ExprUtility.Multiply((-1691519837), (0))), (num4));
					((TMP_Text)(((Item_Manual_DailyBonusBase)(this)).u_ComTxt_2TextMeshProUGUI)).text = (string)($"{num3}/{num4}");
					if ((UnityEngine.Object)(((Item_Manual_DailyBonusBase)(this)).u_ComSliderSlider) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0028;
				case 5:
					flag2 = data.State == (EnumComRewardStatus)ExprUtility.Xor((-2097817526), (-2097817525));
					num = ((data.State != (EnumComRewardStatus)2) ? 2 : 0);
					break;
				case 2:
					num5 = ((data.State == (EnumComRewardStatus)3) ? 1 : 0);
					goto IL_01a1;
				case 0:
					num5 = 1;
					goto IL_01a1;
				case 3:
					((UnityEngine.UI.Slider)(((Item_Manual_DailyBonusBase)(this)).u_ComSliderSlider)).minValue = (1913848805);
					((UnityEngine.UI.Slider)(((Item_Manual_DailyBonusBase)(this)).u_ComSliderSlider)).maxValue = (1908845755);
					((UnityEngine.UI.Slider)(((Item_Manual_DailyBonusBase)(this)).u_ComSliderSlider)).value = (ExprUtility.Divide((num3), (num4)));
					goto IL_0028;
				case 4:
					{
						bool flag = (byte)num2 != 0;
						((Item_Manual_DailyBonus)(this)).ApplyDailyBonusState(((flag2 ? ((byte)1) : ((byte)0))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0);
						((Item_Manual_DailyBonus)(this)).BindReward(((flag2 ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_01a1:
					num2 = num5;
					num = 4;
					break;
					IL_0028:
					num = 5;
					break;
				}
			}
		}

		private void ApplyDailyBonusState(bool canClaim, bool claimed)
		{
			switch (claimed ? 1 : (canClaim ? 2 : 0))
			{
			case 2:
				((Item_Manual_DailyBonusBase)(this)).ApplyStateReward((Item_Manual_DailyBonusBase.EReward)(1));
				((Item_Manual_DailyBonus)(this)).SetClaimableLoop((((byte)(1))) != 0);
				break;
			default:
				((Item_Manual_DailyBonusBase)(this)).ApplyStateReward((Item_Manual_DailyBonusBase.EReward)(2));
				((Item_Manual_DailyBonus)(this)).SetClaimableLoop((((byte)(0))) != 0);
				break;
			case 0:
				((Item_Manual_DailyBonusBase)(this)).ApplyStateReward((Item_Manual_DailyBonusBase.EReward)(0));
				((Item_Manual_DailyBonus)(this)).SetClaimableLoop((((byte)(0))) != 0);
				break;
			}
		}

		private void SetClaimableLoop(bool on)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					m_ClaimableLooping = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((ETTask)(((UIBase)(this)).PlayByCustomAnimEvent((string)("ClaimableStop")))).Coroutine();
					return;
				case 0:
					((Item_Manual_DailyBonus)(this)).PlayClaimableLoop();
					return;
				}
				if (m_ClaimableLooping == on)
				{
					return;
				}
				num = (on ? 0 : 2);
			}
		}

		private void PlayClaimableLoop()
		{
			int num = 2;
			UnityEngine.Animation animation = default;
			UnityEngine.AnimationState animationState = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					m_ClaimableLooping = (byte)(1) != 0;
					animation = ((GameObject)(OwnerGameObject)).GetComponent<UnityEngine.Animation>();
					if ((UnityEngine.Object)(animation) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					obj = null;
					goto IL_0121;
				case 0:
					((UnityEngine.AnimationState)(animationState)).wrapMode = (WrapMode)(2);
					goto IL_00ad;
				case 4:
					animationState = (UnityEngine.AnimationState)obj2;
					if ((TrackedReference)(animationState) != (TrackedReference)(null))
					{
						num = 0;
						break;
					}
					goto IL_00ad;
				default:
					if (!(UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_00a2;
				case 5:
					obj = ((UnityEngine.Animation)(animation))[(string)("ClaimableLoop")];
					goto IL_0121;
				case 7:
					m_ClaimableLooping = (byte)(0) != 0;
					return;
				case 6:
					if (!((GameObject)(OwnerGameObject)).activeInHierarchy)
					{
						goto IL_00a2;
					}
					num = 3;
					break;
				case 1:
					{
						((ETTask)(((UIBase)(this)).PlayByCustomAnimEvent((string)("ClaimableLoop")))).Coroutine();
						return;
					}
					IL_00ad:
					num = 1;
					break;
					IL_00a2:
					num = 7;
					break;
					IL_0121:
					obj2 = obj;
					num = 4;
					break;
				}
			}
		}

		public ETTask StopClaimableLoop()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = (m_ClaimableLooping ? 2 : 0);
					break;
				case 0:
					return ETTask.CompletedTask;
				case 2:
					m_ClaimableLooping = (byte)(0) != 0;
					return ((UIBase)(this)).PlayByCustomAnimEvent((string)("ClaimableStop"));
				}
			}
		}

		public void ResumeClaimableLoop()
		{
						goto __obf_state_1115_default;
			__obf_state_1115_default:
				if (m_Data != null)
				{
					goto __obf_state_1115_2;
				}
				return;
			__obf_state_1115_2:
				if (m_Data.State == (EnumComRewardStatus)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_1115_3;
				}
				return;
			__obf_state_1115_3:
				if (m_ClaimableLooping)
				{
					return;
				}
				goto __obf_state_1115_1;
			__obf_state_1115_1:
				((Item_Manual_DailyBonus)(this)).PlayClaimableLoop();
				return;


		}

		private void BindReward(bool canClaim)
		{
			int num = 3;
			Item_CommonItem_1_Big item_CommonItem_1_Big3 = default;
			int num2 = default;
			Item_CommonItem_1_Big item_CommonItem_1_Big = default;
			object obj = default;
			while (true)
			{
				Item_CommonItem_1_Big item_CommonItem_1_Big4;
				object obj2;
				switch (num)
				{
				case 1:
					item_CommonItem_1_Big4 = item_CommonItem_1_Big3;
					obj2 = new System.Action(OnIconClick);
					goto IL_015b;
				case 0:
					item_CommonItem_1_Big4 = item_CommonItem_1_Big3;
					obj2 = null;
					goto IL_015b;
				default:
					num2 = m_Data.RewardItemIds[0];
					num = ((num2 > 0) ? 5 : 2);
					break;
				case 2:
					((GameObject)(((UnityEngine.Component)(((Item_Manual_DailyBonusBase)(this)).u_UIItem_CommonItem_1_Big.OwnerRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Item_CommonItem_1_Big)(((Item_Manual_DailyBonusBase)(this)).u_UIItem_CommonItem_1_Big)).SetItemClick((System.Action)(null));
					return;
				case 5:
				{
					((GameObject)(((UnityEngine.Component)(((Item_Manual_DailyBonusBase)(this)).u_UIItem_CommonItem_1_Big.OwnerRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((Item_CommonItem_1_Big)(((Item_Manual_DailyBonusBase)(this)).u_UIItem_CommonItem_1_Big)).UpdateRewardData((num2), (m_Data.RewardCounts[ExprUtility.Multiply((-1691519837), (0))]));
					Item_CommonItem_1_Big item_CommonItem_1_Big2 = ((Item_Manual_DailyBonusBase)(this)).u_UIItem_CommonItem_1_Big;
					if (!canClaim)
					{
						item_CommonItem_1_Big3 = item_CommonItem_1_Big2;
						num = 0;
					}
					else
					{
						item_CommonItem_1_Big3 = item_CommonItem_1_Big2;
						num = 1;
					}
					break;
				}
				case 4:
					{
						((Item_CommonItem_1_Big)(item_CommonItem_1_Big)).SetItemClick((System.Action)(obj));
						return;
					}
					IL_015b:
					obj = obj2;
					item_CommonItem_1_Big = item_CommonItem_1_Big4;
					num = 4;
					break;
				}
			}
		}

		private void OnIconClick()
		{
			int num = 1;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					Action<int> onClaim = m_OnClaim;
					if (onClaim == null)
					{
						action = onClaim;
						num = 3;
					}
					else
					{
						action = onClaim;
						num = 2;
					}
					break;
				}
				case 0:
					if (m_Data.State != (EnumComRewardStatus)(1))
					{
						return;
					}
					num = 4;
					break;
				case 3:
					return;
				default:
					if (m_Data == null)
					{
						return;
					}
					num = 0;
					break;
				case 2:
					action(m_Data.TaskId);
					return;
				}
			}
		}
	}
}
