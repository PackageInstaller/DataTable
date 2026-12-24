namespace VGame.YIUI.ClaimReward
{
	internal sealed class ClaimRewardRewardList
	{
		private static readonly List<ClaimRewardItemData> EmptyList = new List<ClaimRewardItemData>();

		private static readonly Comparison<ClaimRewardItemData> k_CompareReward = CompareReward;

		private readonly RectTransform m_ScrollRoot;

		private readonly YIUILoopScroll<ClaimRewardItemData, Item_ClaimReward> m_Scroll;

		private readonly Func<ClaimRewardItemData, ETTask> m_OnClaim;

		private readonly Action<ClaimRewardItemData> m_OnGoTo;

		private ClaimRewardTabData m_Tab;

		public ClaimRewardRewardList(UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect scrollRect, Func<ClaimRewardItemData, ETTask> onClaim, Action<ClaimRewardItemData> onGoTo)
		{
			m_ScrollRoot = ((UnityEngine.Component)(scrollRect)).transform as RectTransform;
			m_OnClaim = onClaim;
			m_OnGoTo = onGoTo;
			m_Scroll = new YIUILoopScroll<ClaimRewardItemData, Item_ClaimReward>(scrollRect, OnRender);
		}

		public void SetTab(ClaimRewardTabData tab)
		{
			m_Tab = tab;
			((ClaimRewardRewardList)(this)).Refresh();
		}

		public void Refresh()
		{
			int num = 1;
			YIUILoopScroll<ClaimRewardItemData, Item_ClaimReward> yIUILoopScroll3 = default;
			YIUILoopScroll<ClaimRewardItemData, Item_ClaimReward> yIUILoopScroll = default;
			List<ClaimRewardItemData> list = default;
			while (true)
			{
				YIUILoopScroll<ClaimRewardItemData, Item_ClaimReward> yIUILoopScroll2;
				List<ClaimRewardItemData> list2;
				switch (num)
				{
				case 4:
				{
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(m_ScrollRoot));
					YIUILoopScroll<ClaimRewardItemData, Item_ClaimReward> scroll = m_Scroll;
					if (m_Tab == null)
					{
						yIUILoopScroll3 = scroll;
						num = 5;
					}
					else
					{
						yIUILoopScroll3 = scroll;
						num = 2;
					}
					break;
				}
				default:
					if (m_Tab != null)
					{
						num = 3;
						break;
					}
					goto IL_006f;
				case 3:
					m_Tab.Rewards.Sort(k_CompareReward);
					goto IL_006f;
				case 2:
					yIUILoopScroll2 = yIUILoopScroll3;
					list2 = m_Tab.Rewards;
					goto IL_00ad;
				case 5:
					yIUILoopScroll2 = yIUILoopScroll3;
					list2 = EmptyList;
					goto IL_00ad;
				case 0:
					{
						((YIUILoopScroll<ClaimRewardItemData, Item_ClaimReward>)(yIUILoopScroll)).SetDataRefresh((IList<ClaimRewardItemData>)(list));
						return;
					}
					IL_00ad:
					list = list2;
					yIUILoopScroll = yIUILoopScroll2;
					num = 0;
					break;
					IL_006f:
					num = 4;
					break;
				}
			}
		}

		private static int CompareReward(ClaimRewardItemData a, ClaimRewardItemData b)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 1;
				case 1:
					return a.TaskId.CompareTo(b.TaskId);
				}
				bool flag = a.State == (EClaimRewardState)2;
				bool flag2 = b.State == (EClaimRewardState)2;
				if (flag != flag2)
				{
					if (!flag)
					{
						return -1;
					}
					num = 2;
				}
				else
				{
					num = 1;
				}
			}
		}

		private void OnRender(int index, ClaimRewardItemData data, Item_ClaimReward item, bool select)
		{
			((Item_ClaimReward)(item)).SetData((ClaimRewardItemData)(data), (Func<ClaimRewardItemData, ETTask>)(m_OnClaim), (Action<ClaimRewardItemData>)(m_OnGoTo));
		}
	}
}
