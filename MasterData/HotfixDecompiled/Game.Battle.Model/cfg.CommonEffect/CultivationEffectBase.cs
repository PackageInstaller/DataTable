namespace cfg.CommonEffect
{
	[Serializable]
	public abstract class CultivationEffectBase : BeanBase
	{
		public CultivationEffectBase(ByteBuf _buf)
		{
		}

		public void ReDeserialize(ByteBuf _buf)
		{
		}

		public static CultivationEffectBase DeserializeCultivationEffectBase(ByteBuf _buf)
		{
			int num = 182;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 96:
					return new ShopCardRarity(_buf);
				case 58:
					if (num2 != 1737835030)
					{
						break;
					}
					num = 3;
					continue;
				case 117:
					return new MemoryCardInit(_buf);
				case 43:
					return new IAmFreeByStory(_buf);
				case 35:
					num = ((num2 > (-2026962979)) ? 63 : 150);
					continue;
				case 23:
					num = ((num2 <= -677967482) ? 42 : 88);
					continue;
				case 165:
					if (num2 != ExprUtility.Multiply((-1906401359), (2139826590)))
					{
						break;
					}
					num = 38;
					continue;
				case 134:
					if (num2 != -1402143906)
					{
						break;
					}
					num = 107;
					continue;
				case 45:
					return new OverPressure(_buf);
				case 84:
					num = ((num2 > ExprUtility.Xor((-146368886), (1062188491))) ? 1 : 87);
					continue;
				case 68:
					num = ((num2 != 279118758) ? 140 : 72);
					continue;
				case 157:
					return new CopyStatus(_buf);
				case 83:
					num = ((num2 <= 870867369) ? 181 : 51);
					continue;
				case 90:
					num = ((num2 > ExprUtility.Multiply((92407317), (-1505706001))) ? 118 : 103);
					continue;
				case 59:
					return new BattleSkill(_buf);
				case 89:
					return new EnemyP1ExtraSkill(_buf);
				case 98:
					return new BattleFailCompensation(_buf);
				case 144:
					return new GainChessBeforeStart(_buf);
				case 128:
					return new AddStageStory(_buf);
				case 153:
					num = ((num2 == 1114615669) ? 24 : 75);
					continue;
				case 22:
					if (num2 != -1281494766)
					{
						break;
					}
					num = 143;
					continue;
				case 6:
					if (num2 != -1474992141)
					{
						break;
					}
					num = 151;
					continue;
				case 9:
					return new MustBattle(_buf);
				case 38:
					return new LiveDisposable(_buf);
				case 8:
					return new LiveGuestAssistEffect(_buf);
				case 41:
					num = ((num2 == -1324539833) ? 138 : 22);
					continue;
				case 94:
					if (num2 != -677967482)
					{
						break;
					}
					num = 60;
					continue;
				case 33:
					return new GainObjBeforeStart(_buf);
				case 139:
					return new ShopInitLevel(_buf);
				case 24:
					return new AuraCopyStatusWhenGetNewToOther(_buf);
				case 91:
					if (num2 != 2069966789)
					{
						break;
					}
					num = 111;
					continue;
				case 48:
					num = ((num2 <= (0x10AB26CC ^ -772444545)) ? 67 : 121);
					continue;
				case 16:
					num = ((num2 != -1474622125) ? 134 : 82);
					continue;
				case 39:
					return new ChessCardWeeklyFreeUpgrade(_buf);
				case 150:
					num = ((num2 == -2064697600) ? 136 : 178);
					continue;
				case 13:
					num = ((num2 != -1575801447) ? 6 : 157);
					continue;
				case 36:
					if (num2 == -757046261)
					{
						num = 172;
						continue;
					}
					break;
				case 86:
					return new MustScheduleOnly(_buf);
				case 19:
					if (num2 != ExprUtility.Xor((906229835), (-881663965)))
					{
						break;
					}
					num = 114;
					continue;
				case 133:
					num = ((num2 <= ExprUtility.Xor((906229835), (-881663965))) ? 25 : 156);
					continue;
				case 65:
					return new FishingEffect(_buf);
				case 138:
					return new ChessCardUpgradeCostModification(_buf);
				case 20:
					num = ((num2 <= ExprUtility.Multiply((-1906401359), (2139826590))) ? 35 : 81);
					continue;
				case 30:
					return new GainRandomChessBeforeStart(_buf);
				case 166:
					num = ((num2 > -942976472) ? 84 : 46);
					continue;
				case 132:
					if (num2 != -1178419850)
					{
						break;
					}
					num = 110;
					continue;
				case 74:
					return new SpecialityModification(_buf);
				case 72:
					return new AuraCopyStatusWhenGetNewFromOther(_buf);
				case 160:
					if (num2 == -323680117)
					{
						num = 179;
						continue;
					}
					break;
				case 147:
					num = ((num2 == -946171156) ? 139 : 49);
					continue;
				case 180:
					if (num2 != 154077415)
					{
						break;
					}
					num = 59;
					continue;
				case 107:
					return new NightBattle(_buf);
				case 152:
					return new ShopCardExtra(_buf);
				case 155:
					return new NightChatDisposable(_buf);
				case 99:
					num = ((num2 == 1081039634) ? 101 : 153);
					continue;
				case 102:
					num = ((num2 <= ExprUtility.Xor((1725108597), (874390039))) ? 122 : 54);
					continue;
				case 26:
					if (num2 == ExprUtility.Add((169791978), (-101284937)))
					{
						num = 69;
						continue;
					}
					break;
				case 57:
					return new OversleepEffect(_buf);
				case 60:
					return new MemoryCardAura(_buf);
				case 135:
					num = ((num2 != -648478109) ? 85 : 74);
					continue;
				case 109:
					num = ((num2 == -929475919) ? 97 : 36);
					continue;
				case 87:
					num = ((num2 == -939444872) ? 152 : 11);
					continue;
				case 14:
					return new ModifyStatusTime(_buf);
				case 113:
					num = ((num2 <= -323680117) ? 78 : 28);
					continue;
				case 17:
					return new ScheduleAddCard(_buf);
				case 42:
					num = ((num2 == ExprUtility.Add((-1132830104), (424258439))) ? 52 : 94);
					continue;
				case 116:
					return new ScriptCompleteFavorabilityModification(_buf);
				case 69:
					return new SetStoryVariable(_buf);
				case 142:
					return new DisableSchedule(_buf);
				case 50:
					num = ((num2 != -1702099118) ? 13 : 55);
					continue;
				case 54:
					num = ((num2 == 1435244120) ? 89 : 177);
					continue;
				case 28:
					num = ((num2 != -310299348) ? 106 : 170);
					continue;
				case 2:
					num = ((num2 <= -512780531) ? 159 : 119);
					continue;
				case 67:
					num = ((num2 <= -1474992141) ? 20 : 162);
					continue;
				case 29:
					return new BattleResultExtraChessCard(_buf);
				case 79:
					return new HealingMeeting(_buf);
				case 174:
					num = ((num2 == ExprUtility.Multiply((-1341260161), (-273733237))) ? 169 : 58);
					continue;
				case 115:
					num = ((num2 != 362078685) ? 145 : 129);
					continue;
				case 158:
					return new MustNoBattle(_buf);
				case 171:
					return new ModifyScheduleCharacterAttr(_buf);
				case 32:
					return new LiveMemmerCount(_buf);
				case 15:
					num = ((num2 == -261604798) ? 98 : 34);
					continue;
				case 181:
					num = ((num2 == 792067570) ? 0 : 37);
					continue;
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 <= (0x14BC1937 ^ -247100061)) ? 48 : 141);
					continue;
				case 81:
					num = ((num2 <= (-1744067714)) ? 71 : 50);
					continue;
				case 5:
					return new AddOrRemoveStatus(_buf);
				case 88:
					num = ((num2 != -677736141) ? 135 : 117);
					continue;
				case 123:
					num = ((num2 != 950485000) ? 175 : 5);
					continue;
				case 97:
					return new ShopCardPrice(_buf);
				case 34:
					if (num2 != -217560437)
					{
						break;
					}
					num = 14;
					continue;
				case 112:
					return new TraningExralPercentModification(_buf);
				case 101:
					return new BattleResultRewardModification(_buf);
				case 85:
					if (num2 == (0x32EE6E31 ^ -769371249))
					{
						num = 130;
						continue;
					}
					break;
				case 47:
					num = ((num2 == ExprUtility.Xor((-484768592), (663824999))) ? 61 : 77);
					continue;
				case 25:
					num = ((num2 > -276062970) ? 108 : 113);
					continue;
				case 131:
					num = ((num2 > (0x32EE6E31 ^ -769371249)) ? 2 : 23);
					continue;
				case 168:
					num = ((num2 <= ExprUtility.Add((169791978), (-101284937))) ? 40 : 95);
					continue;
				case 37:
					if (num2 != 870867369)
					{
						break;
					}
					num = 65;
					continue;
				case 141:
					num = ((num2 > 398826238) ? 90 : 133);
					continue;
				case 146:
					num = ((num2 != ExprUtility.Add((-33600433), (-426674563))) ? 93 : 64);
					continue;
				case 18:
					num = ((num2 > 1737835030) ? 124 : 174);
					continue;
				case 169:
					return new LiveExralPercentModification(_buf);
				case 167:
					num = ((num2 != -1327471477) ? 41 : 45);
					continue;
				case 105:
					return new IntelExtraCountInfo(_buf);
				case 64:
					return new AddRandomStatusFromList(_buf);
				case 126:
					return new ChessCardUpgradeExtraTimes(_buf);
				case 11:
					if (num2 == (-938925247))
					{
						num = 125;
						continue;
					}
					break;
				case 46:
					num = ((num2 <= ExprUtility.Multiply((1593321065), (-1353911657))) ? 47 : 147);
					continue;
				case 31:
					num = ((num2 > ExprUtility.Multiply((1750777809), (-1573090562))) ? 167 : 16);
					continue;
				case 92:
					if (num2 != (1725108597 ^ 0x341E2217))
					{
						break;
					}
					num = 57;
					continue;
				case 66:
					num = ((num2 == 328513335) ? 171 : 115);
					continue;
				case 143:
					return new MustSchedule(_buf);
				case 121:
					num = ((num2 > -757046261) ? 131 : 166);
					continue;
				case 148:
					return new ScheduleStressModification(_buf);
				case 170:
					return new ExtraArrangement(_buf);
				case 151:
					return new AddNumericSkill(_buf);
				case 51:
					num = ((num2 != (895789329)) ? 56 : 105);
					continue;
				case 40:
					num = ((num2 == 1338079) ? 100 : 26);
					continue;
				case 177:
					num = ((num2 == 1451024465) ? 39 : 73);
					continue;
				case 103:
					num = ((num2 > 923405825) ? 173 : 83);
					continue;
				case 73:
					if (num2 != 1574610188)
					{
						break;
					}
					num = 32;
					continue;
				case 161:
					num = ((num2 != 2004625876) ? 91 : 126);
					continue;
				case 120:
					return new TeamLiveTrainProbModifyReward(_buf);
				case 108:
					num = ((num2 <= -217560437) ? 15 : 137);
					continue;
				case 156:
					num = ((num2 <= 154077415) ? 168 : 76);
					continue;
				case 159:
					num = ((num2 == (-294901920 ^ 0xF523347)) ? 29 : 164);
					continue;
				case 119:
					num = ((num2 == -496981026) ? 86 : 146);
					continue;
				case 63:
					num = ((num2 == -2003370136) ? 163 : 165);
					continue;
				case 154:
					num = ((num2 == -1054497034) ? 44 : 70);
					continue;
				case 80:
					num = ((num2 > -1178419850) ? 12 : 27);
					continue;
				case 137:
					num = ((num2 == -116051625) ? 53 : 21);
					continue;
				case 163:
					return new RemainTimesIncreasement(_buf);
				case 162:
					num = ((num2 > -1281494766) ? 80 : 31);
					continue;
				case 122:
					num = ((num2 == 1292850499) ? 96 : 92);
					continue;
				case 1:
					num = ((num2 != (-937781273)) ? 109 : 127);
					continue;
				case 93:
					if (num2 == (0x14BC1937 ^ -247100061))
					{
						num = 158;
						continue;
					}
					break;
				case 52:
					return new IAmFree(_buf);
				case 129:
					return new NightChatPressureDecreaseModification(_buf);
				case 49:
					if (num2 != -942976472)
					{
						break;
					}
					num = 17;
					continue;
				case 127:
					return new ShopCardGroup(_buf);
				case 176:
					return new PreviewOpponentInfo(_buf);
				case 75:
					if (num2 != ExprUtility.Multiply((92407317), (-1505706001)))
					{
						break;
					}
					num = 104;
					continue;
				case 175:
					if (num2 != 997644311)
					{
						break;
					}
					num = 30;
					continue;
				case 10:
					if (num2 != (-1744067714))
					{
						break;
					}
					num = 155;
					continue;
				case 136:
					return new MustNotFollowSchedule(_buf);
				case 44:
					return new TrainDisposable(_buf);
				case 77:
					if (num2 == ExprUtility.Multiply((1593321065), (-1353911657)))
					{
						num = 43;
						continue;
					}
					break;
				case 149:
					return new IncreasePressure(_buf);
				case 111:
					return new ExtraLiveId(_buf);
				case 71:
					num = ((num2 != -1757032972) ? 10 : 144);
					continue;
				case 3:
					return new ModifyTeamStats(_buf);
				case 78:
					num = ((num2 == ExprUtility.Multiply((-593938109), (-1720432429))) ? 148 : 160);
					continue;
				case 21:
					num = ((num2 == -59784964) ? 112 : 19);
					continue;
				case 4:
					num = ((num2 != 78405369) ? 180 : 149);
					continue;
				case 82:
					return new ShopRefreshPTDecreasement(_buf);
				case 118:
					num = ((num2 > 1574610188) ? 18 : 102);
					continue;
				case 179:
					return new ChessCardBatchBuyDiscount(_buf);
				case 114:
					return new StockInvestmentEffect(_buf);
				case 70:
					if (num2 != ExprUtility.Xor((279652044), (-772444545)))
					{
						break;
					}
					num = 79;
					continue;
				case 95:
					num = ((num2 != ExprUtility.Xor((1043271327), (981403363))) ? 4 : 62);
					continue;
				case 172:
					return new GainCellBoxBeforeStart(_buf);
				case 7:
					return new ExtraRewardCondition(_buf);
				case 100:
					return new PleasantVirtueModification(_buf);
				case 145:
					if (num2 != 398826238)
					{
						break;
					}
					num = 116;
					continue;
				case 62:
					return new DateDay(_buf);
				case 130:
					return new GainMercenaryBeforeStart(_buf);
				case 0:
					return new TeamMateProbModifyReward(_buf);
				case 104:
					return new GossipTogether(_buf);
				case 106:
					if (num2 == -276062970)
					{
						num = 128;
						continue;
					}
					break;
				case 173:
					num = ((num2 > ExprUtility.Add((1208502768), (-210858457))) ? 99 : 123);
					continue;
				case 140:
					if (num2 == 280989227)
					{
						num = 120;
						continue;
					}
					break;
				case 27:
					num = ((num2 != ExprUtility.Multiply((531041037), (-1352707841))) ? 132 : 9);
					continue;
				case 110:
					return new ReducePressurePill(_buf);
				case 61:
					return new PressureBlastTrigger(_buf);
				case 76:
					num = ((num2 <= 280989227) ? 68 : 66);
					continue;
				case 55:
					return new ModifyScheduleReward(_buf);
				case 56:
					if (num2 == 923405825)
					{
						num = 176;
						continue;
					}
					break;
				case 12:
					num = ((num2 != -1171409970) ? 154 : 7);
					continue;
				case 164:
					if (num2 == -512780531)
					{
						num = 142;
						continue;
					}
					break;
				case 178:
					if (num2 != (-2026962979))
					{
						break;
					}
					num = 33;
					continue;
				case 124:
					num = ((num2 != (1866470068)) ? 161 : 8);
					continue;
				case 125:
					return new AddStatusEffetInfo(_buf);
				case 53:
					return new NightChatClearNegtiveStatus(_buf);
				}
				break;
			}
			throw new Bright.Serialization.SerializationException();
		}

		public virtual void Resolve(Dictionary<string, object> _tables)
		{
		}

		public virtual void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			return "{ }";
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
