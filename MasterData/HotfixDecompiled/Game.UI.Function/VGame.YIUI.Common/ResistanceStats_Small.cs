namespace VGame.YIUI.Common
{
	public sealed class ResistanceStats_Small : ResistanceStats_SmallBase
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

		public void SetText(string text)
		{
			if (text == null)
			{
				text = string.Empty;
			}
			switch (0)
			{
			}
			((TMP_Text)(((ResistanceStats_SmallBase)(this)).u_ComTextTextMeshProUGUI)).text = (string)(text);
		}

		public void SetInfo(BattleCharacterData battleCharacterData, int logic, Action<RectTransform, string, string> clickAction)
		{
			Item_ResistCard item_ResistCard;
			int num2;
			switch (0)
			{
			default:
				{
					Dictionary<cfg.numeric.ENumericId, FP> dictionary = new Dictionary<cfg.numeric.ENumericId, FP>();
					TeamPresetComponent teamPresetComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
					int characterID = battleCharacterData.CharacterID;
					TraceRt.ViewEnter((103334310));
					BattleAPI.GetOnlyCharacterAttrData((TeamPresetComponent)(teamPresetComponent), (characterID), (logic), (Dictionary<cfg.numeric.ENumericId, FP>)(dictionary));
					TraceRt.ViewExit();
					List<Item_ResistCard> list = new List<Item_ResistCard>
					{
						((ResistanceStats_SmallBase)(this)).u_UIPnl_AttriHit,
						((ResistanceStats_SmallBase)(this)).u_UIPnl_AttriAvoid,
						((ResistanceStats_SmallBase)(this)).u_UIPnl_AttriDefeat,
						((ResistanceStats_SmallBase)(this)).u_UIPnl_AttriBlock
					};
					int num = 0;
					FP fP = (FP)(-2147483648);
					item_ResistCard = null;
					List<CCharacterAttrShowConf>.Enumerator enumerator = ((TbCharacterAttrShowConf)(((Tables)(CfgManager.tables)).TbCharacterAttrShowConf)).DataList.GetEnumerator();
					try
					{
						FP fP2 = default;
						CCharacterAttrShowConf current = default;
						Item_ResistCard item_ResistCard2 = default;
						while (true)
						{
							IL_0214:
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								case 0:
								{
									fP2 = dictionary[((CCharacterAttrShowConf)(current)).Numeric];
									string text = BattleAPI.GetNumericFinalValueStr((cfg.numeric.ENumericId)((int)((CCharacterAttrShowConf)(current)).Numeric), (fP2));
									item_ResistCard2 = list[num];
									((Item_ResistCard)(item_ResistCard2)).SetData((CCharacterAttrShowConf)(current), (string)(text), (Action<RectTransform, string, string>)(clickAction));
									((Item_ResistCard)(item_ResistCard2)).SetExtra((ExprUtility.Multiply((-1691519837), (0))));
									if ((fP) < (fP2))
									{
										num2 = 2;
										continue;
									}
									goto IL_011f;
								}
								case 2:
									fP = fP2;
									item_ResistCard = item_ResistCard2;
									goto IL_011f;
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_00f7;
									}
									num2 = 5;
									continue;
								default:
									current = enumerator.Current;
									if (((CCharacterAttrShowConf)(current)).ShowType == (cfg.Board.EAttrShowType)2)
									{
										num2 = 3;
										continue;
									}
									break;
								case 3:
									num2 = ((num >= list.Count) ? 4 : 0);
									continue;
								case 6:
									num += 1;
									break;
								case 4:
									{
										Log.LogError((string)("属性显示数量超过UI上限,请检查配置"));
										goto end_IL_00f7;
									}
									IL_011f:
									num2 = 6;
									continue;
								}
								goto IL_0214;
								continue;
								end_IL_00f7:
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
					if (item_ResistCard != null)
					{
						num2 = 0;
						goto IL_028e;
					}
					goto IL_02c1;
				}
				IL_02c1:
				num2 = 1;
				goto IL_028e;
				IL_028e:
				switch (num2)
				{
				case 1:
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((ResistanceStats_SmallBase)(this)).u_ComResistCardRectTransformRectTransform));
					return;
				}
				((Item_ResistCard)(item_ResistCard)).SetExtra((1));
				goto IL_02c1;
			}
		}
	}
}
