namespace VGame.YIUI.Common
{
	public sealed class Group_StyleSkillList_Cell : Group_StyleSkillList_CellBase
	{
		private struct ItemData
		{
			public CNumericSkill conf;

			public int curWillPower;

			public int addWillPower;

			public bool isRoundedCorner;

			public Action<int> onClickSkill;
		}

		private const int MaxSlotCount = 5;

		private PooledUIElementCollection<Item_SkillList_Type_2> _type2Items;

		protected override void Initialize()
		{
			_type2Items = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_SkillList_Type_2>((UIBase)(this), (5));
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
			int num = 1;
			PooledUIElementCollection<Item_SkillList_Type_2> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 3:
					((PooledUIElementCollection<Item_SkillList_Type_2>)(pooledUIElementCollection)).Dispose();
					goto case 0;
				case 2:
					_type2Items = null;
					return;
				}
				PooledUIElementCollection<Item_SkillList_Type_2> type2Items = _type2Items;
				if (type2Items == null)
				{
					pooledUIElementCollection = type2Items;
					num = 0;
				}
				else
				{
					pooledUIElementCollection = type2Items;
					num = 3;
				}
			}
		}

		public void SetData(List<CNumericSkill> numericSkills, int curWillPower, Action<int> onClickSkill = null, bool showLine = true, int addWillPower = 0, bool isRoundedCorner = false)
		{
			int num = 4;
			int num2 = default;
			int num3 = default;
			List<ItemData> list = default;
			while (true)
			{
				switch (num)
				{
				default:
					((GameObject)(((UnityEngine.Component)(((Group_StyleSkillList_CellBase)(this)).u_ComImg_LineRectTransform)).gameObject)).SetActive(((showLine ? ((byte)1) : ((byte)0))) != 0);
					num = ((numericSkills != null) ? 0 : 2);
					break;
				case 5:
					num = ((num2 < num3) ? 1 : 3);
					break;
				case 2:
					((Group_StyleSkillList_Cell)(this)).SetAllItemInactive();
					return;
				case 0:
					list = new List<ItemData>();
					num3 = Math.Min(5, numericSkills.Count);
					num2 = 0;
					goto IL_007b;
				case 1:
					list.Add(new ItemData
					{
						conf = numericSkills[num2],
						curWillPower = curWillPower,
						addWillPower = addWillPower,
						isRoundedCorner = isRoundedCorner,
						onClickSkill = onClickSkill
					});
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_007b;
				case 3:
					{
						((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<Group_StyleSkillList_Cell.ItemData>)(list), (PooledUIElementCollection<Item_SkillList_Type_2>)(_type2Items), (Action<Group_StyleSkillList_Cell.ItemData, Item_SkillList_Type_2, int>)(new Action<ItemData, Item_SkillList_Type_2, int>(SetItemData)), (RectTransform)(OwnerRectTransform), (default)))).Coroutine();
						return;
					}
					IL_007b:
					num = 5;
					break;
				}
			}
		}

		private void SetItemData(ItemData data, Item_SkillList_Type_2 item, int index)
		{
			int num = 3;
			CNumericSkill conf = default;
			int num4 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				default:
					conf = data.conf;
					num4 = data.curWillPower - data.addWillPower;
					num = ((data.curWillPower < ((CNumericSkill)(conf)).UnlockValue) ? 2 : 0);
					break;
				case 0:
					num3 = ((num4 < ((CNumericSkill)(conf)).UnlockValue) ? 1 : 0);
					goto IL_007d;
				case 2:
					num3 = 0;
					goto IL_007d;
				case 1:
					{
						bool flag = (byte)num2 != 0;
						((Item_SkillList_Type_2)(item)).SetData((CNumericSkill)(conf), (data.curWillPower), (Action<int>)(data.onClickSkill), ((flag ? ((byte)1) : ((byte)0))) != 0, ((data.isRoundedCorner ? ((byte)1) : ((byte)0))) != 0, (30061));
						return;
					}
					IL_007d:
					num2 = num3;
					num = 1;
					break;
				}
			}
		}

		public void SetSelectedSkill(int skillId)
		{
			switch (0)
			{
			default:
			{
				using IEnumerator<Item_SkillList_Type_2> enumerator = _type2Items.GetEnumerator();
				while (true)
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 1;
							continue;
						}
						break;
					}
					((Item_SkillList_Type_2)(enumerator.Current)).SetSelectedSkill((skillId));
				}
			}
			}
		}

		private void SetAllItemInactive()
		{
			switch (0)
			{
			default:
			{
				using IEnumerator<Item_SkillList_Type_2> enumerator = _type2Items.GetEnumerator();
				while (true)
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 1;
							continue;
						}
						break;
					}
					((GameObject)(enumerator.Current.OwnerGameObject)).SetActive((((byte)(0))) != 0);
				}
			}
			}
		}
	}
}
