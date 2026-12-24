namespace VGame.YIUI.ActivityCenter
{
	public sealed class Item_VtuberChallenge_Reward : Item_VtuberChallenge_RewardBase
	{
		private ActivityData m_Data;

		private VGameRedDotBindSingle m_RedDot;

		protected override void Initialize()
		{
			m_RedDot = ((Item_VtuberChallenge_Reward)(this)).FindRedDot();
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((Item_VtuberChallenge_Reward)(this)).RefreshRedDot();
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		protected override void OnEventClickRewardAction()
		{
			int num = 6;
			object obj3 = default;
			object obj = default;
			ActivityCenterComponent activityCenterComponent2 = default;
			Scene scene = default;
			ClaimRewardOpenArgs claimRewardOpenArgs = default;
			while (true)
			{
				object obj4;
				object obj2;
				switch (num)
				{
				case 0:
					obj4 = m_Data;
					goto IL_01a7;
				case 9:
					obj4 = obj3;
					if (obj4 == null)
					{
						obj = obj4;
						num = 0;
						break;
					}
					goto IL_01a7;
				case 4:
					obj2 = null;
					goto IL_018d;
				case 7:
					obj2 = null;
					goto IL_018d;
				case 5:
					obj2 = ((ActivityCenterComponent)(activityCenterComponent2)).GetActivity((m_Data.ActId));
					goto IL_018d;
				case 2:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 4;
					}
					else
					{
						scene = clientScene;
						num = 1;
					}
					break;
				}
				case 1:
				{
					ActivityCenterComponent activityCenterComponent = ((Entity)(scene)).ActivityCenterComp();
					if (activityCenterComponent == null)
					{
						activityCenterComponent2 = activityCenterComponent;
						num = 7;
					}
					else
					{
						activityCenterComponent2 = activityCenterComponent;
						num = 5;
					}
					break;
				}
				default:
					Log.LogInfo((string)("[ActivityCenter][VtuberChallenge] 奖励之路点击"));
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30015), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					if (m_Data != null)
					{
						num = 2;
						break;
					}
					return;
				case 3:
					claimRewardOpenArgs = ActivityClaimRewardHelper.BuildOpenArgs((ActivityData)(obj), (string)(Lang.GetText((1500065), (((byte)(0))) != 0)), (Action<ClaimRewardTabData, ClaimRewardItemData>)(null));
					if (claimRewardOpenArgs != null)
					{
						num = 8;
						break;
					}
					return;
				case 8:
					{
						((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<ClaimRewardPanel, ClaimRewardOpenArgs>((ClaimRewardOpenArgs)(claimRewardOpenArgs), (EWindowOpenOption)(0)))).Coroutine();
						return;
					}
					IL_018d:
					obj3 = obj2;
					num = 9;
					break;
					IL_01a7:
					obj = obj4;
					num = 3;
					break;
				}
			}
		}

		public void SetData(ActivityData data)
		{
			m_Data = data;
			((Item_VtuberChallenge_Reward)(this)).RefreshRedDot();
		}

		private void RefreshRedDot()
		{
			int num = 12;
			Item_VtuberChallenge_Reward item_VtuberChallenge_Reward4 = default;
			VGameRedDotBindSingle vGameRedDotBindSingle3 = default;
			Scene scene = default;
			ActivityCenterComponent activityCenterComponent2 = default;
			Item_VtuberChallenge_Reward item_VtuberChallenge_Reward2 = default;
			Item_VtuberChallenge_Reward item_VtuberChallenge_Reward7 = default;
			object obj3 = default;
			object data = default;
			Item_VtuberChallenge_Reward item_VtuberChallenge_Reward5 = default;
			VGameRedDotBindSingle vGameRedDotBindSingle = default;
			int num2 = default;
			while (true)
			{
				Item_VtuberChallenge_Reward item_VtuberChallenge_Reward;
				object obj;
				VGameRedDotBindSingle vGameRedDotBindSingle2;
				int num3;
				Item_VtuberChallenge_Reward item_VtuberChallenge_Reward6;
				object obj2;
				switch (num)
				{
				case 5:
					item_VtuberChallenge_Reward = item_VtuberChallenge_Reward4;
					obj = null;
					goto IL_01d3;
				case 15:
					if ((object)m_RedDot == null)
					{
						num = 0;
						break;
					}
					goto IL_013a;
				case 11:
					vGameRedDotBindSingle2 = vGameRedDotBindSingle3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_021a;
				case 6:
				{
					Item_VtuberChallenge_Reward item_VtuberChallenge_Reward3 = item_VtuberChallenge_Reward4;
					ActivityCenterComponent activityCenterComponent = ((Entity)(scene)).ActivityCenterComp();
					if (activityCenterComponent == null)
					{
						activityCenterComponent2 = activityCenterComponent;
						item_VtuberChallenge_Reward2 = item_VtuberChallenge_Reward3;
						num = 14;
					}
					else
					{
						activityCenterComponent2 = activityCenterComponent;
						item_VtuberChallenge_Reward2 = item_VtuberChallenge_Reward3;
						num = 2;
					}
					break;
				}
				case 2:
					item_VtuberChallenge_Reward = item_VtuberChallenge_Reward2;
					obj = ((ActivityCenterComponent)(activityCenterComponent2)).GetActivity((m_Data.ActId));
					goto IL_01d3;
				case 7:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						item_VtuberChallenge_Reward4 = this;
						num = 5;
					}
					else
					{
						scene = clientScene;
						item_VtuberChallenge_Reward4 = this;
						num = 6;
					}
					break;
				}
				case 1:
					item_VtuberChallenge_Reward6 = item_VtuberChallenge_Reward7;
					obj2 = obj3;
					if (obj2 == null)
					{
						data = obj2;
						item_VtuberChallenge_Reward5 = item_VtuberChallenge_Reward6;
						num = 9;
						break;
					}
					goto IL_01f1;
				default:
					if (m_Data != null)
					{
						num = 7;
						break;
					}
					goto IL_005a;
				case 9:
					item_VtuberChallenge_Reward6 = item_VtuberChallenge_Reward5;
					obj2 = m_Data;
					goto IL_01f1;
				case 4:
				{
					VGameRedDotBindSingle redDot = m_RedDot;
					if (!((Item_VtuberChallenge_Reward)(this)).HasClaimableReward())
					{
						vGameRedDotBindSingle3 = redDot;
						num = 11;
					}
					else
					{
						vGameRedDotBindSingle3 = redDot;
						num = 10;
					}
					break;
				}
				case 13:
					item_VtuberChallenge_Reward5.m_Data = (ActivityData)data;
					goto IL_005a;
				case 0:
					m_RedDot = ((Item_VtuberChallenge_Reward)(this)).FindRedDot();
					goto IL_013a;
				case 3:
					if ((UnityEngine.Object)(m_RedDot) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					break;
				case 10:
					vGameRedDotBindSingle2 = vGameRedDotBindSingle3;
					num3 = 1;
					goto IL_021a;
				case 14:
					item_VtuberChallenge_Reward = item_VtuberChallenge_Reward2;
					obj = null;
					goto IL_01d3;
				case 8:
					{
						((VGameRedDotBindSingle)(vGameRedDotBindSingle)).ApplyCount((num2));
						return;
					}
					IL_013a:
					num = 3;
					break;
					IL_005a:
					num = 15;
					break;
					IL_021a:
					num2 = num3;
					vGameRedDotBindSingle = vGameRedDotBindSingle2;
					num = 8;
					break;
					IL_01f1:
					data = obj2;
					item_VtuberChallenge_Reward5 = item_VtuberChallenge_Reward6;
					num = 13;
					break;
					IL_01d3:
					obj3 = obj;
					item_VtuberChallenge_Reward7 = item_VtuberChallenge_Reward;
					num = 1;
					break;
				}
			}
		}

		private VGameRedDotBindSingle FindRedDot()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(OwnerGameObject) != (UnityEngine.Object)(null))
					{
						return null;
					}
					break;
				case 0:
					return ((GameObject)(OwnerGameObject)).GetComponentInChildren<VGameRedDotBindSingle>((((byte)(1))) != 0);
				}
				num = 0;
			}
		}

		private bool HasClaimableReward()
		{
			int num = 0;
			int num2 = default;
			RepeatedField<ZoneActTaskDataItemMsg> repeatedField = default;
			ZoneActTaskDataItemMsg zoneActTaskDataItemMsg = default;
			ActivityData activityData = default;
			ZoneActClientDetailInfo zoneActClientDetailInfo = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 7:
					obj = null;
					goto IL_01af;
				case 11:
					num = ((num2 < ((RepeatedField<ZoneActTaskDataItemMsg>)(repeatedField)).Count) ? 8 : 6);
					break;
				case 3:
					if (((ZoneActTaskDataItemMsg)(zoneActTaskDataItemMsg)).Status == (1))
					{
						num = 1;
						break;
					}
					goto IL_0124;
				case 8:
					zoneActTaskDataItemMsg = ((RepeatedField<ZoneActTaskDataItemMsg>)(repeatedField))[(num2)];
					if (zoneActTaskDataItemMsg != null)
					{
						num = 3;
						break;
					}
					goto IL_0124;
				default:
				{
					ActivityData data = m_Data;
					if (data == null)
					{
						activityData = data;
						num = 7;
					}
					else
					{
						activityData = data;
						num = 9;
					}
					break;
				}
				case 9:
				{
					ZoneActClientDetailInfo detail = activityData.Detail;
					if (detail == null)
					{
						zoneActClientDetailInfo = detail;
						num = 5;
					}
					else
					{
						zoneActClientDetailInfo = detail;
						num = 12;
					}
					break;
				}
				case 1:
					return (byte)(1) != 0;
				case 4:
					num2 += 1;
					goto IL_0095;
				case 10:
					return (byte)(0) != 0;
				case 12:
					obj = ((ZoneActClientDetailInfo)(zoneActClientDetailInfo)).TaskList;
					goto IL_01af;
				case 2:
					repeatedField = (RepeatedField<ZoneActTaskDataItemMsg>)obj2;
					num = ((repeatedField == null) ? 10 : 13);
					break;
				case 13:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0095;
				case 5:
					obj = null;
					goto IL_01af;
				case 6:
					{
						return (byte)(0) != 0;
					}
					IL_0095:
					num = 11;
					break;
					IL_01af:
					obj2 = obj;
					num = 2;
					break;
					IL_0124:
					num = 4;
					break;
				}
			}
		}
	}
}
