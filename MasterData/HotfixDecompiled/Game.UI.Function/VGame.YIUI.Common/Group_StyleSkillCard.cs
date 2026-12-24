namespace VGame.YIUI.Common
{
	public sealed class Group_StyleSkillCard : Group_StyleSkillCardBase
	{
		private readonly List<Item_StyleCardSmall_2> styleRootList = new List<Item_StyleCardSmall_2>(3);

		protected override void Initialize()
		{
			((Group_StyleSkillCard)(this)).InitStyleRootList();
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
			styleRootList.Clear();
		}

		public IReadOnlyList<Item_StyleCardSmall_2> GetStyleRootList()
		{
			return styleRootList;
		}

		public void SetStyleList(int vType, List<int> styleList, int curStyle, List<bool> isUnlockList, bool bShowDetail = false, Action<bool, int, int, bool> onToggleChanged = null, bool isRoundedCorner = false, int? previewStyle = null, bool useBoardBaseplate = false, bool showStyleLink = false)
		{
			int num = 0;
			int num2 = default;
			int num4 = default;
			Item_StyleCardSmall_2 item_StyleCardSmall_ = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0086;
				case 3:
					if (num2 < isUnlockList.Count)
					{
						num = 9;
						continue;
					}
					goto IL_0120;
				case 9:
					num3 = (isUnlockList[num2] ? 1 : 0);
					break;
				case 2:
				{
					bool flag = (byte)num4 != 0;
					((Item_StyleCardSmall_2)(item_StyleCardSmall_)).RefreshData((vType), (styleList[num2]), (curStyle), ((flag ? ((byte)1) : ((byte)0))) != 0, ((bShowDetail ? ((byte)1) : ((byte)0))) != 0, (ToggleGroup)(((Group_StyleSkillCardBase)(this)).u_ComCardsToggleGroup), (Action<bool, int, int, bool>)(onToggleChanged), ((isRoundedCorner ? ((byte)1) : ((byte)0))) != 0, (previewStyle), ((useBoardBaseplate ? ((byte)1) : ((byte)0))) != 0, ((showStyleLink ? ((byte)1) : ((byte)0))) != 0);
					((Item_StyleCardSmall_2)(item_StyleCardSmall_)).SetIndex((num2));
					goto IL_0138;
				}
				default:
					num2 = 0;
					goto IL_0086;
				case 5:
					if (num2 < styleRootList.Count)
					{
						num = 8;
						continue;
					}
					return;
				case 7:
					((UIBase)(item_StyleCardSmall_)).SetActive((((byte)(0))) != 0);
					goto IL_0138;
				case 6:
					num3 = 1;
					break;
				case 1:
					((UIBase)(item_StyleCardSmall_)).SetActive((((byte)(1))) != 0);
					if (isUnlockList != null)
					{
						num = 3;
						continue;
					}
					goto IL_0120;
				case 8:
					{
						item_StyleCardSmall_ = styleRootList[num2];
						num = ((num2 < styleList.Count) ? 1 : 7);
						continue;
					}
					IL_0086:
					num = 5;
					continue;
					IL_0120:
					num = 6;
					continue;
					IL_0138:
					num = 4;
					continue;
				}
				num4 = num3;
				num = 2;
			}
		}

		private void InitStyleRootList()
		{
			styleRootList.Clear();
			styleRootList.Add(((Group_StyleSkillCardBase)(this)).u_UIItem_StyleCardSmall_2_1);
			styleRootList.Add(((Group_StyleSkillCardBase)(this)).u_UIItem_StyleCardSmall_2_2);
			styleRootList.Add(((Group_StyleSkillCardBase)(this)).u_UIItem_StyleCardSmall_2_3);
		}
	}
}
