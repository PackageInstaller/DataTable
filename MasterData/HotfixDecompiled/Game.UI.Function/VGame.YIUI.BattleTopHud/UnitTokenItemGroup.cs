namespace VGame.YIUI.BattleTopHud
{
	public class UnitTokenItemGroup
	{
		public ItemGroup<Item_SkillBuff_BigData, Item_SkillBuff_Big> ItemGroup = new ItemGroup<Item_SkillBuff_BigData, Item_SkillBuff_Big>();

		public Dictionary<ETokenType, Item_SkillBuff_BigData> tokenCountDic = new Dictionary<ETokenType, Item_SkillBuff_BigData>();

		public List<Item_SkillBuff_BigData> item_SkillBuff_BigDatas = new List<Item_SkillBuff_BigData>();

		private List<ETokenType> eTokenTypes = new List<ETokenType>
		{
			(ETokenType)(0),
			(ETokenType)(1),
			(ETokenType)2,
			(ETokenType)3
		};

		private HashSet<ETokenType> tokenHash = new HashSet<ETokenType>();

		private List<(ETokenType tokenType, bool isMyTeam)> collectedTokens = new List<(ETokenType, bool)>();

		private RectTransform _parent;

		public void Init(RectTransform parent)
		{
			_parent = parent;
		}

		public unsafe void UpdateUnit(BattleWorldSnapshot snapshot, int teamId, int logicId, int enemyTeamId, bool isMyTeam)
		{
			int num = 18;
			int num8 = default;
			BattleWorldTeam battleWorldTeam = default;
			int num11 = default;
			int num4 = default;
			int num14 = default;
			BattleWorldTeam battleWorldTeam2 = default;
			int num13 = default;
			int num12 = default;
			int num9 = default;
			int num5 = default;
			ETokenType eTokenType = default;
			int num3 = default;
			int numericStart = default;
			int numericStart2 = default;
			Item_SkillBuff_BigData item_SkillBuff_BigData = default;
			int num10 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((ItemGroup<Item_SkillBuff_BigData, Item_SkillBuff_Big>)(ItemGroup)).Refresh((List<Item_SkillBuff_BigData>)(item_SkillBuff_BigDatas), (RectTransform)(_parent));
					return;
				case 24:
					if (num8 < battleWorldTeam.MemberCount)
					{
						num = 7;
						break;
					}
					goto IL_03d8;
				case 12:
					num11 = 0;
					goto IL_00f7;
				case 14:
					if (num4 < 0)
					{
						goto IL_068f;
					}
					num = 1;
					break;
				case 13:
					num = ((num14 >= battleWorldTeam2.MemberCount) ? 20 : 25);
					break;
				case 17:
				{
					BattleWorldUnit battleWorldUnit2 = ((BattleWorldSnapshot)(snapshot)).UnitAt((num13));
					((UnitTokenItemGroup)(this)).CollectUnitTokens((battleWorldUnit2.ConfigId), (battleWorldUnit2.Style), (ETokenFlag)(0), (((byte)(0))) != 0);
					goto IL_0500;
				}
				default:
					item_SkillBuff_BigDatas.Clear();
					((HashSet<ETokenType>)(tokenHash)).Clear();
					collectedTokens.Clear();
					num = ((snapshot == null || logicId == 0) ? 3 : 0);
					break;
				case 11:
					if (num12 != logicId)
					{
						num = 5;
						break;
					}
					goto IL_01b9;
				case 26:
					num13 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((num9));
					if (num13 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 17;
						break;
					}
					goto IL_0500;
				case 21:
					num5 = 0;
					goto IL_021c;
				case 25:
					num12 = ((BattleWorldSnapshot)(snapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)(&battleWorldTeam2)), (num14));
					if (num12 != 0)
					{
						num = 11;
						break;
					}
					goto IL_01b9;
				case 8:
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_021c;
				case 23:
					num = ((num11 >= eTokenTypes.Count) ? 21 : 15);
					break;
				case 22:
					((HashSet<ETokenType>)(tokenHash)).Add((ETokenType)((int)eTokenType));
					collectedTokens.Add((eTokenType, isMyTeam));
					goto IL_01cc;
				case 16:
					num14 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_031d;
				case 1:
				{
					BattleWorldUnit battleWorldUnit3 = ((BattleWorldSnapshot)(snapshot)).UnitAt((num3));
					battleWorldTeam2 = ((BattleWorldSnapshot)(snapshot)).TeamAt((num4));
					numericStart = battleWorldUnit3.NumericStart;
					numericStart2 = battleWorldTeam2.NumericStart;
					((UnitTokenItemGroup)(this)).CollectUnitTokens((battleWorldUnit3.ConfigId), (battleWorldUnit3.Style), (ETokenFlag)(1), ((isMyTeam ? ((byte)1) : ((byte)0))) != 0);
					num14 = 0;
					goto IL_031d;
				}
				case 9:
					item_SkillBuff_BigDatas.Add(item_SkillBuff_BigData);
					goto IL_0228;
				case 2:
					num11 = ExprUtility.Add((num11), (1));
					goto IL_00f7;
				case 15:
					eTokenType = eTokenTypes[num11];
					if (!((HashSet<ETokenType>)(tokenHash)).Contains((ETokenType)((int)eTokenType)))
					{
						num = 22;
						break;
					}
					goto IL_01cc;
				case 29:
					num = ((num5 >= collectedTokens.Count) ? 6 : 10);
					break;
				case 19:
					battleWorldTeam = ((BattleWorldSnapshot)(snapshot)).TeamAt((num10));
					num8 = 0;
					goto IL_02a4;
				case 5:
					num2 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((num12));
					if (num2 >= 0)
					{
						num = 28;
						break;
					}
					goto IL_01b9;
				case 20:
					num10 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((enemyTeamId));
					if (num10 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 19;
						break;
					}
					goto IL_03d8;
				case 7:
					num9 = ((BattleWorldSnapshot)(snapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)(&battleWorldTeam)), (num8));
					if (num9 != 0)
					{
						num = 26;
						break;
					}
					goto IL_0500;
				case 27:
					num8 = ExprUtility.Add((num8), (1));
					goto IL_02a4;
				case 10:
				{
					ETokenType item = collectedTokens[num5].tokenType;
					bool item2 = collectedTokens[num5].isMyTeam;
					CToken cToken = ((ETokenType)((int)item)).GetTokenCfg((ExprUtility.Multiply((-1691519837), (0))));
					FP fP = ((BattleWorldSnapshot)(snapshot)).Numeric((numericStart), (cfg.numeric.ENumericId)((int)((CToken)(cToken)).HoldNum));
					int num6 = ((FP*)((nint)(&fP)))->AsInt();
					fP = ((BattleWorldSnapshot)(snapshot)).Numeric((numericStart2), (cfg.numeric.ENumericId)((int)((CToken)(cToken)).HoldNum));
					int num7 = ((FP*)((nint)(&fP)))->AsInt();
					item_SkillBuff_BigData = ((UnitTokenItemGroup)(this)).UpdateTokenCount((ETokenType)((int)item), (num6 + num7), ((item2 ? ((byte)1) : ((byte)0))) != 0);
					if (((BindableProperty<int>)(item_SkillBuff_BigData.num)).Value != 0)
					{
						num = 9;
						break;
					}
					goto IL_0228;
				}
				case 0:
					num3 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((logicId));
					num4 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((teamId));
					if (num3 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 14;
						break;
					}
					goto IL_068f;
				case 28:
				{
					BattleWorldUnit battleWorldUnit = ((BattleWorldSnapshot)(snapshot)).UnitAt((num2));
					((UnitTokenItemGroup)(this)).CollectUnitTokens((battleWorldUnit.ConfigId), (battleWorldUnit.Style), (ETokenFlag)(0), (((byte)(1))) != 0);
					goto IL_01b9;
				}
				case 3:
					((ItemGroup<Item_SkillBuff_BigData, Item_SkillBuff_Big>)(ItemGroup)).Refresh((List<Item_SkillBuff_BigData>)(item_SkillBuff_BigDatas), (RectTransform)(_parent));
					return;
				case 6:
					{
						((ItemGroup<Item_SkillBuff_BigData, Item_SkillBuff_Big>)(ItemGroup)).Refresh((List<Item_SkillBuff_BigData>)(item_SkillBuff_BigDatas), (RectTransform)(_parent));
						((UnitTokenItemGroup)(this)).ReorderTokensToFront();
						return;
					}
					IL_068f:
					num = 4;
					break;
					IL_01b9:
					num = 16;
					break;
					IL_00f7:
					num = 23;
					break;
					IL_02a4:
					num = 24;
					break;
					IL_0500:
					num = 27;
					break;
					IL_0228:
					num = 8;
					break;
					IL_031d:
					num = 13;
					break;
					IL_01cc:
					num = 2;
					break;
					IL_03d8:
					num = 12;
					break;
					IL_021c:
					num = 29;
					break;
				}
			}
		}

		private void ReorderTokensToFront()
		{
			int num2 = default;
			Item_SkillBuff_Big item_SkillBuff_Big = default;
						goto __obf_state_945_default;
			__obf_state_945_1:
				if (num2 >= ItemGroup.items.Count)
				{
					return;
				}
				goto __obf_state_945_2;
			__obf_state_945_4:
				((Transform)(item_SkillBuff_Big.OwnerRectTransform)).SetSiblingIndex((num2));
				goto IL_00a7;
			__obf_state_945_3:
				num2 += 1;
				goto IL_00b2;
			__obf_state_945_2:
				item_SkillBuff_Big = ItemGroup.items[num2];
				if ((UnityEngine.Object)(item_SkillBuff_Big.OwnerGameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_945_5;
				}
				goto IL_00a7;
			__obf_state_945_5:
				if (((GameObject)(item_SkillBuff_Big.OwnerGameObject)).activeSelf)
				{
					goto __obf_state_945_4;
				}
				goto IL_00a7;
			__obf_state_945_default:
				{
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b2;
				}
			IL_00a7:
				goto __obf_state_945_3;
			IL_00b2:
				goto __obf_state_945_1;


		}

		private void CollectUnitTokens(int configId, int styleId, ETokenFlag filter = ETokenFlag.None, bool isMyTeam = false)
		{
			int num2 = default;
			CToken cToken = default;
			CCharacterStyle cCharacterStyle = default;
			ETokenType eTokenType = default;
						goto __obf_state_946_default;
			__obf_state_946_2:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_007b;
			__obf_state_946_0:
				if ((filter & ((CToken)(cToken)).TokenFlag) == filter)
				{
					goto IL_010a;
				}
				goto IL_013b;
			__obf_state_946_6:
				if (num2 < ((CCharacterStyle)(cCharacterStyle)).StyleToken.Count)
				{
					goto __obf_state_946_3;
				}
				return;
			__obf_state_946_7:
				((HashSet<ETokenType>)(tokenHash)).Add((ETokenType)((int)eTokenType));
				collectedTokens.Add((eTokenType, isMyTeam));
				goto IL_013b;
			__obf_state_946_3:
				eTokenType = ((CCharacterStyle)(cCharacterStyle)).StyleToken[num2];
				if (!((HashSet<ETokenType>)(tokenHash)).Contains((ETokenType)((int)eTokenType)))
				{
					goto __obf_state_946_1;
				}
				goto IL_013b;
			__obf_state_946_default:
				if (styleId != -1)
				{
					goto __obf_state_946_5;
				}
				return;
			__obf_state_946_8:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_007b;
			__obf_state_946_1:
				cToken = ((ETokenType)((int)eTokenType)).GetTokenCfg((0));
				if (cToken != null)
				{
					if (filter != ETokenFlag.None)
					{
						goto __obf_state_946_0;
					}
					goto IL_010a;
				}
				goto IL_013b;
			__obf_state_946_5:
				{
					cCharacterStyle = ((TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((configId), (styleId));
					if (cCharacterStyle == null)
					{
						return;
					}
					goto __obf_state_946_8;
				}
			IL_007b:
				goto __obf_state_946_6;
			IL_010a:
				goto __obf_state_946_7;
			IL_013b:
				goto __obf_state_946_2;


		}

		public Item_SkillBuff_BigData UpdateTokenCount(ETokenType tokenType, int count, bool isMyTeam = false)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					if (!tokenCountDic.ContainsKey(tokenType))
					{
						num = 0;
						break;
					}
					goto IL_0032;
				case 0:
					tokenCountDic[tokenType] = new Item_SkillBuff_BigData
					{
						token = tokenType
					};
					goto IL_0032;
				case 1:
					{
						tokenCountDic[tokenType].IsMyTeam = isMyTeam;
						((BindableProperty<int>)(tokenCountDic[tokenType].num)).Value = (count);
						return tokenCountDic[tokenType];
					}
					IL_0032:
					num = 1;
					break;
				}
			}
		}

		public void Clear()
		{
			tokenCountDic.Clear();
			item_SkillBuff_BigDatas.Clear();
			collectedTokens.Clear();
			ItemGroup.Datas.Clear();
			ItemGroup.items.Clear();
		}
	}
}
