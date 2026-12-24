namespace VGame.YIUI.ClaimReward
{
	internal sealed class ClaimRewardTabBar
	{
		private const int MaxTabCount = 7;

		private readonly VGameToggleGroup m_Group;

		private readonly Action<int> m_OnSelected;

		private readonly List<Item_Claim> m_Items = new List<Item_Claim>();

		private IReadOnlyList<ClaimRewardTabData> m_Tabs;

		private int m_Selected = -1;

		private bool m_Suppress;

		public int SelectedIndex => m_Selected;

		public ClaimRewardTabBar(VGameToggleGroup group, Action<int> onSelected)
		{
			m_Group = group;
			m_OnSelected = onSelected;
			((VGameToggleGroup)(m_Group)).OnSelectionChanged((Action<int>)(new Action<int>(OnGroupChanged)));
		}

		public void Build(IReadOnlyList<ClaimRewardTabData> tabs, int defaultIndex)
		{
			int num = 8;
			int num2 = default;
			Item_Claim item_Claim = default;
			int num4 = default;
			RectTransform rectTransform = default;
			int num5 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 5:
					num3 = tabs.Count;
					goto IL_01f7;
				case 3:
					num3 = 0;
					goto IL_01f7;
				case 2:
					Log.LogError((string)("[ClaimReward] 页签超限 {0} > {1}，已截断"), (num2), (7));
					num2 = 7;
					goto IL_006b;
				case 11:
					((VGameToggleGroup)(m_Group)).RefreshButtons();
					num = ((num2 == 0) ? 1 : 12);
					break;
				case 1:
					m_Selected = -1;
					return;
				case 9:
					((Item_Claim)(item_Claim)).SetData((string)(tabs[num4].Title), (ClaimRewardTabBar.CountClaimable((ClaimRewardTabData)(tabs[num4]))));
					m_Items.Add(item_Claim);
					num4 = ExprUtility.Add((num4), (1));
					goto IL_00fa;
				case 7:
					rectTransform = ((UnityEngine.Component)(m_Group)).transform as RectTransform;
					num4 = 0;
					goto IL_00fa;
				case 4:
					num2 = num5;
					if (num2 > 7)
					{
						num = 2;
						break;
					}
					goto IL_006b;
				default:
					((ClaimRewardTabBar)(this)).Clear();
					m_Tabs = tabs;
					num = ((tabs != null) ? 5 : 3);
					break;
				case 6:
					if (num4 < num2)
					{
						num = 10;
						break;
					}
					goto IL_018a;
				case 0:
					Log.LogError((string)("[ClaimReward] 页签实例化失败 index={0}"), (num4));
					goto IL_018a;
				case 10:
					item_Claim = YIUIFactory.Instantiate<Item_Claim>((RectTransform)(rectTransform));
					num = ((item_Claim == null) ? 0 : 9);
					break;
				case 12:
					{
						m_Selected = Mathf.Clamp((defaultIndex), (0), (num2 - (1)));
						m_Suppress = (byte)(1) != 0;
						((VGameToggleGroup)(m_Group)).SetSelectedIndex((m_Selected));
						m_Suppress = (byte)(0) != 0;
						return;
					}
					IL_018a:
					num = 11;
					break;
					IL_01f7:
					num5 = num3;
					num = 4;
					break;
					IL_006b:
					num = 7;
					break;
					IL_00fa:
					num = 6;
					break;
				}
			}
		}

		public void Clear()
		{
			int num = 2;
			int num2 = default;
			Item_Claim item_Claim = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00a8;
				case 0:
					((Transform)(((GameObject)(item_Claim.OwnerGameObject)).transform)).SetParent((Transform)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					UnityEngine.Object.Destroy((UnityEngine.Object)(item_Claim.OwnerGameObject));
					goto IL_0035;
				default:
					num2 = 0;
					goto IL_00a8;
				case 6:
					num = ((num2 < m_Items.Count) ? 4 : 3);
					break;
				case 5:
					if (!(UnityEngine.Object)(item_Claim.OwnerGameObject) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0035;
				case 4:
					item_Claim = m_Items[num2];
					if (item_Claim != null)
					{
						num = 5;
						break;
					}
					goto IL_0035;
				case 3:
					{
						m_Items.Clear();
						m_Selected = -1;
						m_Suppress = (byte)(0) != 0;
						m_Tabs = null;
						return;
					}
					IL_0035:
					num = 1;
					break;
					IL_00a8:
					num = 6;
					break;
				}
			}
		}

		public void RefreshRedDots()
		{
			int num2 = default;
			int num3 = default;
			Item_Claim item_Claim = default;
			IReadOnlyList<ClaimRewardTabData> tabs = default;
						goto __obf_state_836_default;
			__obf_state_836_6:
				if (num2 >= num3)
				{
					return;
				}
				goto __obf_state_836_0;
			__obf_state_836_0:
				item_Claim = m_Items[num2];
				if (item_Claim != null)
				{
					goto __obf_state_836_4;
				}
				goto IL_0035;
			__obf_state_836_5:
				num2 += 1;
				goto IL_007c;
			__obf_state_836_default:
				tabs = m_Tabs;
				if (tabs == null)
				{
					return;
				}
				goto __obf_state_836_1;
			__obf_state_836_4:
				if (!(UnityEngine.Object)(item_Claim.OwnerGameObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_836_2;
				}
				goto IL_0035;
			__obf_state_836_1:
				num3 = Mathf.Min((m_Items.Count), (tabs.Count));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_007c;
			__obf_state_836_2:
				{
					((Item_Claim)(item_Claim)).SetRedDot((ClaimRewardTabBar.CountClaimable((ClaimRewardTabData)(tabs[num2]))));
					goto IL_0035;
				}
			IL_0035:
				goto __obf_state_836_5;
			IL_007c:
				goto __obf_state_836_6;


		}

		private static int CountClaimable(ClaimRewardTabData tab)
		{
			object obj = tab?.Rewards;
			int num = 3;
			List<ClaimRewardItemData> list = default;
			ClaimRewardItemData claimRewardItemData = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					list = (List<ClaimRewardItemData>)obj;
					num = ((list == null) ? 0 : 1);
					break;
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				case 8:
					if (claimRewardItemData.State == (EClaimRewardState)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 7;
						break;
					}
					goto IL_0075;
				case 5:
					claimRewardItemData = list[num2];
					if (claimRewardItemData != null)
					{
						num = 8;
						break;
					}
					goto IL_0075;
				case 1:
					num2 = 0;
					goto IL_0042;
				case 7:
					return 1;
				case 4:
					num = ((num2 >= list.Count) ? 6 : 5);
					break;
				case 2:
					num2 += 1;
					goto IL_0042;
				case 6:
					{
						return 0;
					}
					IL_0075:
					num = 2;
					break;
					IL_0042:
					num = 4;
					break;
				}
			}
		}

		private void OnGroupChanged(int index)
		{
			int num = 1;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (m_Suppress)
					{
						return;
					}
					num = 3;
					break;
				case 0:
					return;
				case 2:
				{
					m_Selected = index;
					Action<int> onSelected = m_OnSelected;
					if (onSelected == null)
					{
						action = onSelected;
						num = 0;
					}
					else
					{
						action = onSelected;
						num = 4;
					}
					break;
				}
				case 3:
					if (index == m_Selected)
					{
						return;
					}
					num = 2;
					break;
				case 4:
					action(index);
					return;
				}
			}
		}
	}
}
