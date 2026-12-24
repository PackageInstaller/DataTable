namespace VGame.YIUI.Common
{
	public sealed class ResistanceStats : ResistanceStatsBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			public cfg.numeric.ENumericId againstEnumericId;

			internal bool <SetInfo>b__0(CCharacterAttrShowConf x)
			{
				return ((CCharacterAttrShowConf)(x)).Numeric == againstEnumericId;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass7_0
		{
			public CCharacterAttrShowConf data;

			internal bool <SetInfo>b__0(CCharacterAttrShowConf x)
			{
				return ((CCharacterAttrShowConf)(x)).Numeric == ((CCharacterAttrShowConf)(data)).Numeric;
			}
		}

		private List<Item_ResistCard> ResistCardList = new List<Item_ResistCard>();

		protected override void Initialize()
		{
			ResistCardList = new List<Item_ResistCard>
			{
				((ResistanceStatsBase)(this)).u_UIPnl_AttriHit,
				((ResistanceStatsBase)(this)).u_UIPnl_AttriAvoid,
				((ResistanceStatsBase)(this)).u_UIPnl_AttriDefeat,
				((ResistanceStatsBase)(this)).u_UIPnl_AttriBlock
			};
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

		public void SetInfo(PVPBattleCharacterData battleCharacterData, Action<RectTransform, string, string> clickAction)
		{
			int num3 = default;
			cfg.numeric.ENumericId[] array = default;
			Dictionary<cfg.numeric.ENumericId, FP> dictionary = default;
			int num2 = default;
			FP fP2 = default;
			Item_ResistCard item_ResistCard2 = default;
			<>c__DisplayClass6_0 obj = default;
			CCharacterAttrShowConf cCharacterAttrShowConf = default;
			FP fP = default;
			Item_ResistCard item_ResistCard = default;
						goto __obf_state_1318_default;
			__obf_state_1318_5:
				if (num3 >= array.Length)
				{
					goto IL_02ca;
				}
				goto __obf_state_1318_2;
			__obf_state_1318_3:
				Log.LogError((string)("属性显示数量超过UI上限,请检查配置"));
				goto IL_02ca;
			__obf_state_1318_default:
				{
					dictionary = new Dictionary<cfg.numeric.ENumericId, FP>();
					TeamPresetComponent teamPresetComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
					int num4 = ((PVPBattleCharacterData)(battleCharacterData)).CharacterID;
					int num5 = ((PVPBattleCharacterData)(battleCharacterData)).Logic;
					Dictionary<cfg.numeric.ENumericId, FP> dictionary2 = dictionary;
					TraceRt.ViewEnter((77099981));
					BattleAPI.GetOnlyCharacterAttrData((TeamPresetComponent)(teamPresetComponent), (num4), (num5), (Dictionary<cfg.numeric.ENumericId, FP>)(dictionary2));
					TraceRt.ViewExit();
					cfg.numeric.ENumericId[] array2 = new cfg.numeric.ENumericId[4];
					EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array2, __ldtoken(<PrivateImplementationDetails>.E9113554BBD06849B15F54F75668A83F75CABA36B6D99250335646CDCA50D938), 16, 54, 709785273);
					num2 = 0;
					fP2 = (FP)(-2147483648);
					item_ResistCard2 = null;
					_ = array2[ExprUtility.Multiply((-1691519837), (0))];
					array = array2;
					num3 = 0;
					goto IL_01e0;
				}
			__obf_state_1318_2:
				obj = new <>c__DisplayClass6_0();
				obj.againstEnumericId = array[num3];
				cCharacterAttrShowConf = ((TbCharacterAttrShowConf)(((Tables)(CfgManager.tables)).TbCharacterAttrShowConf)).DataList.Find(obj.<SetInfo>b__0);
				if (num2 >= ResistCardList.Count)
				{
					goto __obf_state_1318_3;
				}
				if (cCharacterAttrShowConf != null)
				{
					goto __obf_state_1318_9;
				}
				goto IL_0266;
			__obf_state_1318_0:
				((Item_ResistCard)(item_ResistCard2)).SetExtra((ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_005a;
			__obf_state_1318_4:
				fP2 = fP;
				item_ResistCard2 = item_ResistCard;
				_ = obj.againstEnumericId;
				goto IL_01ec;
			__obf_state_1318_9:
				{
					item_ResistCard = ResistCardList[num2];
					fP = dictionary[obj.againstEnumericId];
					string text = BattleAPI.GetNumericFinalValueStr((cfg.numeric.ENumericId)((int)obj.againstEnumericId), (fP));
					((Item_ResistCard)(item_ResistCard)).SetData((CCharacterAttrShowConf)(cCharacterAttrShowConf), (string)(text), (Action<RectTransform, string, string>)(clickAction));
					((Item_ResistCard)(item_ResistCard)).SetExtra((0));
					if ((fP2) < (fP))
					{
						goto __obf_state_1318_4;
					}
					goto IL_01ec;
				}
			__obf_state_1318_1:
				num3 = ExprUtility.Add((num3), (1));
				goto IL_01e0;
			__obf_state_1318_8:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0266;
			__obf_state_1318_6:
				{
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((ResistanceStatsBase)(this)).u_ComResistCardRectTransformRectTransform));
					return;
				}
			IL_01ec:
				goto __obf_state_1318_8;
			IL_02ca:
				if (item_ResistCard2 != null)
				{
					goto __obf_state_1318_0;
				}
				goto IL_005a;
			IL_005a:
				goto __obf_state_1318_6;
			IL_0266:
				goto __obf_state_1318_1;
			IL_01e0:
				goto __obf_state_1318_5;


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
					TraceRt.ViewEnter((ExprUtility.Multiply((-1822518351), (579599774))));
					BattleAPI.GetOnlyCharacterAttrData((TeamPresetComponent)(teamPresetComponent), (characterID), (logic), (Dictionary<cfg.numeric.ENumericId, FP>)(dictionary));
					TraceRt.ViewExit();
					int num = 0;
					FP fP = (FP)(-2147483648);
					item_ResistCard = null;
					List<CCharacterAttrShowConf>.Enumerator enumerator = ((TbCharacterAttrShowConf)(((Tables)(CfgManager.tables)).TbCharacterAttrShowConf)).DataList.GetEnumerator();
					try
					{
						FP fP2 = default;
						<>c__DisplayClass7_0 obj = default;
						Item_ResistCard item_ResistCard2 = default;
						CCharacterAttrShowConf cCharacterAttrShowConf = default;
						while (true)
						{
							IL_00e3:
							num2 = 6;
							while (true)
							{
								switch (num2)
								{
								case 6:
									if (!enumerator.MoveNext())
									{
										goto end_IL_00bb;
									}
									num2 = 1;
									continue;
								case 2:
								{
									fP2 = dictionary[((CCharacterAttrShowConf)(obj.data)).Numeric];
									string text = BattleAPI.GetNumericFinalValueStr((cfg.numeric.ENumericId)((int)((CCharacterAttrShowConf)(obj.data)).Numeric), (fP2));
									item_ResistCard2 = ResistCardList[num];
									((Item_ResistCard)(item_ResistCard2)).SetData((CCharacterAttrShowConf)(cCharacterAttrShowConf), (string)(text), (Action<RectTransform, string, string>)(clickAction));
									((Item_ResistCard)(item_ResistCard2)).SetExtra((0));
									if ((fP) < (fP2))
									{
										num2 = 5;
										continue;
									}
									goto IL_025e;
								}
								case 3:
									cCharacterAttrShowConf = ((TbCharacterAttrShowConf)(((Tables)(CfgManager.tables)).TbCharacterAttrShowConf)).DataList.Find(obj.<SetInfo>b__0);
									num2 = ((num >= ResistCardList.Count) ? 4 : 2);
									continue;
								default:
									obj = new <>c__DisplayClass7_0();
									obj.data = enumerator.Current;
									if (((CCharacterAttrShowConf)(obj.data)).ShowType == (cfg.Board.EAttrShowType)2)
									{
										num2 = 3;
										continue;
									}
									break;
								case 4:
									Log.LogError((string)("属性显示数量超过UI上限,请检查配置"));
									goto end_IL_00bb;
								case 0:
									num += 1;
									break;
								case 5:
									{
										fP = fP2;
										item_ResistCard = item_ResistCard2;
										goto IL_025e;
									}
									IL_025e:
									num2 = 0;
									continue;
								}
								goto IL_00e3;
								continue;
								end_IL_00bb:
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
						goto IL_02a8;
					}
					goto IL_02da;
				}
				IL_02da:
				num2 = 1;
				goto IL_02a8;
				IL_02a8:
				switch (num2)
				{
				case 1:
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((ResistanceStatsBase)(this)).u_ComResistCardRectTransformRectTransform));
					return;
				}
				((Item_ResistCard)(item_ResistCard)).SetExtra((1));
				goto IL_02da;
			}
		}
	}
}
