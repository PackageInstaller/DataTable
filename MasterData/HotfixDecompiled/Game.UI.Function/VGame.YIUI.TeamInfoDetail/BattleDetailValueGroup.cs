namespace VGame.YIUI.TeamInfoDetail
{
	public sealed class BattleDetailValueGroup : BattleDetailValueGroupBase
	{
		private struct ValueData
		{
			public string Name;

			public string ValueStr;
		}

		private readonly List<ValueData> _normalDatas = new List<ValueData>();

		private readonly List<ValueData> _bonusDatas = new List<ValueData>();

		private readonly List<Item_Value> _normalItems = new List<Item_Value>();

		private readonly List<Item_Value> _bonusItems = new List<Item_Value>();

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

		public void SetInfo(Dictionary<cfg.numeric.ENumericId, FP> attrDic)
		{
			switch (0)
			{
			}
			_normalDatas.Clear();
			_bonusDatas.Clear();
			List<CCharacterAttrShowConf>.Enumerator enumerator = ((TbCharacterAttrShowConf)(((Tables)(CfgManager.tables)).TbCharacterAttrShowConf)).DataList.GetEnumerator();
			try
			{
				List<ValueData> list = default;
				CCharacterAttrShowConf current = default;
				FP value = default;
				while (true)
				{
					IL_0186:
					int num = 5;
					while (true)
					{
						switch (num)
						{
						case 1:
							list.Add(new ValueData
							{
								Name = ((CCharacterAttrShowConf)(current)).Name,
								ValueStr = BattleAPI.GetNumericFinalValueStr((cfg.numeric.ENumericId)((int)((CCharacterAttrShowConf)(current)).Numeric), (value))
							});
							break;
						case 5:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0063;
							}
							num = 2;
							continue;
						case 0:
							list = _normalDatas;
							goto IL_00a5;
						case 6:
							value = (FP)(0);
							if (attrDic != null)
							{
								num = 7;
								continue;
							}
							goto IL_01cd;
						case 3:
							if (((CCharacterAttrShowConf)(current)).ShowType == (cfg.Board.EAttrShowType)(1))
							{
								num = 8;
								continue;
							}
							break;
						default:
							current = enumerator.Current;
							if (((CCharacterAttrShowConf)(current)).Numeric != cfg.numeric.ENumericId.None)
							{
								num = 4;
								continue;
							}
							break;
						case 7:
							attrDic.TryGetValue(((CCharacterAttrShowConf)(current)).Numeric, out value);
							goto IL_01cd;
						case 4:
							num = ((((CCharacterAttrShowConf)(current)).ShowType != cfg.Board.EAttrShowType.Noraml) ? 3 : 0);
							continue;
						case 8:
							{
								list = _bonusDatas;
								goto IL_00a5;
							}
							IL_01cd:
							num = 1;
							continue;
							IL_00a5:
							num = 6;
							continue;
						}
						goto IL_0186;
						continue;
						end_IL_0063:
						break;
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			YIUIMatchUIElementHelper.MatchUIElement((List<BattleDetailValueGroup.ValueData>)(_normalDatas), (List<Item_Value>)(_normalItems), (Func<int, Item_Value>)(new Func<int, Item_Value>(CreateNormalItem)), (Action<BattleDetailValueGroup.ValueData, Item_Value, int>)(new Action<ValueData, Item_Value, int>(SetItemValue)), (RectTransform)(((BattleDetailValueGroupBase)(this)).u_ComSlot_Attri_ListYIUIMatchUIElementSlot.rectTransform));
			YIUIMatchUIElementHelper.MatchUIElement((List<BattleDetailValueGroup.ValueData>)(_bonusDatas), (List<Item_Value>)(_bonusItems), (Func<int, Item_Value>)(new Func<int, Item_Value>(CreateBonusItem)), (Action<BattleDetailValueGroup.ValueData, Item_Value, int>)(new Action<ValueData, Item_Value, int>(SetItemValue)), (RectTransform)(((BattleDetailValueGroupBase)(this)).u_ComSlot_Bonus_ListYIUIMatchUIElementSlot.rectTransform));
		}

		private Item_Value CreateNormalItem(int idx)
		{
			return YIUIFactory.Instantiate<Item_Value>((RectTransform)(((BattleDetailValueGroupBase)(this)).u_ComSlot_Attri_ListYIUIMatchUIElementSlot.rectTransform));
		}

		private Item_Value CreateBonusItem(int idx)
		{
			return YIUIFactory.Instantiate<Item_Value>((RectTransform)(((BattleDetailValueGroupBase)(this)).u_ComSlot_Bonus_ListYIUIMatchUIElementSlot.rectTransform));
		}

		private void SetItemValue(ValueData data, Item_Value item, int idx)
		{
			((Item_Value)(item)).SetName((string)(data.Name));
			((Item_Value)(item)).SetValue((string)(data.ValueStr));
		}
	}
}
