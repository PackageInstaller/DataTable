namespace cfg.CommonCondition
{
	[Serializable]
	public abstract class CultivationStatusConditionBase : BeanBase
	{
		public CultivationStatusConditionBase(ByteBuf _buf)
		{
		}

		public void ReDeserialize(ByteBuf _buf)
		{
		}

		public static CultivationStatusConditionBase DeserializeCultivationStatusConditionBase(ByteBuf _buf)
		{
			int num = 38;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 63:
					num = ((num2 != (0x1BAE98C1 ^ -361527505)) ? 22 : 89);
					continue;
				case 86:
					num = ((num2 != -1861167953) ? 4 : 42);
					continue;
				case 70:
					num = ((num2 != (1411092053)) ? 69 : 48);
					continue;
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 > -215565295) ? 60 : 12);
					continue;
				case 72:
					num = ((num2 != ExprUtility.Xor((790209389), (881191127))) ? 58 : 71);
					continue;
				case 24:
					return new UIClose(_buf);
				case 103:
					return new LeaderRelationChanged(_buf);
				case 41:
					num = ((num2 != -381713541) ? 29 : 88);
					continue;
				case 75:
					return new CharacterUnlockRP(_buf);
				case 101:
					return new BattleCharacterAppear(_buf);
				case 94:
					num = ((num2 != -156166138) ? 36 : 6);
					continue;
				case 99:
					num = ((num2 != (417978826)) ? 72 : 44);
					continue;
				case 30:
					num = ((num2 == -695659579) ? 1 : 39);
					continue;
				case 20:
					num = ((num2 != 567792465) ? 25 : 50);
					continue;
				case 62:
					num = ((num2 == 862578604) ? 85 : 7);
					continue;
				case 34:
					return new AssistEffectExist(_buf);
				case 56:
					if (num2 != -640909833)
					{
						break;
					}
					num = 14;
					continue;
				case 5:
					return new DayInitPoint(_buf);
				case 16:
					if (num2 != -811007182)
					{
						break;
					}
					num = 61;
					continue;
				case 53:
					num = ((num2 != 1097678272) ? 105 : 10);
					continue;
				case 69:
					if (num2 != 1560617480)
					{
						break;
					}
					num = 101;
					continue;
				case 85:
					return new ScheduleParticipation(_buf);
				case 71:
					return new TargetScript(_buf);
				case 31:
					num = ((num2 != ExprUtility.Xor((1212268282), (597386731))) ? 84 : 80);
					continue;
				case 13:
					return new CharacterHasStatus(_buf);
				case 6:
					return new GlobalStoryField(_buf);
				case 14:
					return new SameScheduleAsSrc(_buf);
				case 48:
					return new PressureInRange(_buf);
				case 76:
					num = ((num2 == -1206033622) ? 52 : 32);
					continue;
				case 33:
					return new ScheduleFestivalBonus(_buf);
				case 25:
					num = ((num2 == 776115204) ? 81 : 78);
					continue;
				case 60:
					num = ((num2 > 838276590) ? 37 : 77);
					continue;
				case 100:
					num = ((num2 != ExprUtility.Add((-984820378), (-475280809))) ? 3 : 28);
					continue;
				case 44:
					return new DayShopSpend(_buf);
				case 84:
					num = ((num2 != 1959227700) ? 15 : 19);
					continue;
				case 93:
					return new CompleteStoryIDInScript(_buf);
				case 50:
					return new TargetIpId(_buf);
				case 9:
					return new ScheduleIDMatch(_buf);
				case 95:
					return new CharacterRelationInRange(_buf);
				case 43:
					return new HasStatusByTag(_buf);
				case 11:
					num = ((num2 <= 889010456) ? 98 : 97);
					continue;
				case 73:
					return new ScheduleDayCnt(_buf);
				case 105:
					if (num2 != 1323888555)
					{
						break;
					}
					num = 59;
					continue;
				case 55:
					num = ((num2 == -300247315) ? 0 : 63);
					continue;
				case 92:
					num = ((num2 != 1356921906) ? 70 : 102);
					continue;
				case 32:
					num = ((num2 != -1118082975) ? 16 : 35);
					continue;
				case 17:
					num = ((num2 != -539741402) ? 18 : 24);
					continue;
				case 104:
					num = ((num2 <= 486768544) ? 99 : 20);
					continue;
				case 58:
					if (num2 == 486768544)
					{
						num = 2;
						continue;
					}
					break;
				case 90:
					num = ((num2 > -534133131) ? 47 : 26);
					continue;
				case 39:
					num = ((num2 != -675304063) ? 56 : 13);
					continue;
				case 81:
					return new NotInStage(_buf);
				case 80:
					return new DungeonBattleResult(_buf);
				case 36:
					if (num2 != 5800788)
					{
						break;
					}
					num = 91;
					continue;
				case 46:
					return new TeammateRelationChanged(_buf);
				case 83:
					num = ((num2 <= 1560617480) ? 92 : 31);
					continue;
				case 4:
					if (num2 == -1688781679)
					{
						num = 103;
						continue;
					}
					break;
				case 42:
					return new CharacterRelationInRangeByShowPos(_buf);
				case 10:
					return new ConditionBattleLastBattleResult(_buf);
				case 29:
					if (num2 == ExprUtility.Xor((-1299289381), (1478000259)))
					{
						num = 27;
						continue;
					}
					break;
				case 64:
					return new TeammateRelationInRange(_buf);
				case 51:
					return new CharacterDayArrange(_buf);
				case 97:
					num = ((num2 == ExprUtility.Xor((-802018678), (-431176245))) ? 66 : 53);
					continue;
				case 52:
					return new TargetDifficulty(_buf);
				case 15:
					if (num2 == 2076606844)
					{
						num = 64;
						continue;
					}
					break;
				case 89:
					return new PressureValue(_buf);
				case 74:
					num = ((num2 > -1688781679) ? 65 : 8);
					continue;
				case 88:
					return new CompleteBubbleLogic(_buf);
				case 102:
					return new HasStatusByBuffType(_buf);
				case 37:
					num = ((num2 > 1323888555) ? 83 : 11);
					continue;
				case 68:
					if (num2 != 177080373)
					{
						break;
					}
					num = 9;
					continue;
				case 66:
					return new CharacterArrange(_buf);
				case 61:
					return new CompleteLogicIDInScript(_buf);
				case 98:
					num = ((num2 != 855391241) ? 62 : 93);
					continue;
				case 2:
					return new IsSameWithFree(_buf);
				case 78:
					if (num2 == ExprUtility.Add((-517835071), (1356111661)))
					{
						num = 57;
						continue;
					}
					break;
				case 96:
					num = ((num2 != 61096123) ? 67 : 51);
					continue;
				case 59:
					return new BattleParticipation(_buf);
				case 1:
					return new TeamChangeType(_buf);
				case 91:
					return new RelationTogether(_buf);
				case 87:
					if (num2 != -2033720286)
					{
						break;
					}
					num = 5;
					continue;
				case 77:
					num = ((num2 <= 177080373) ? 49 : 104);
					continue;
				case 7:
					if (num2 != 889010456)
					{
						break;
					}
					num = 46;
					continue;
				case 12:
					num = ((num2 <= -811007182) ? 74 : 90);
					continue;
				case 49:
					num = ((num2 <= ExprUtility.Multiply((1261196855), (1217588556))) ? 94 : 96);
					continue;
				case 57:
					return new HasStatus(_buf);
				case 79:
					return new LeaderRelationInRange(_buf);
				case 45:
					num = ((num2 == (-1874735451)) ? 23 : 86);
					continue;
				case 18:
					if (num2 != -534133131)
					{
						break;
					}
					num = 43;
					continue;
				case 22:
					if (num2 == ExprUtility.Multiply((-1102237189), (-534726557)))
					{
						num = 95;
						continue;
					}
					break;
				case 8:
					num = ((num2 <= -2033720286) ? 21 : 45);
					continue;
				case 26:
					num = ((num2 <= -640909833) ? 30 : 82);
					continue;
				case 35:
					return new IsHealTarget(_buf);
				case 106:
					num = ((num2 == -1678705678) ? 33 : 100);
					continue;
				case 67:
					num = ((num2 == 167725090) ? 73 : 68);
					continue;
				case 23:
					return new CompleteTxtBubble(_buf);
				case 0:
					return new CharacterInTeam(_buf);
				case 82:
					num = ((num2 == -639578227) ? 75 : 17);
					continue;
				case 3:
					if (num2 == (-1282409280))
					{
						num = 54;
						continue;
					}
					break;
				case 40:
					num = ((num2 == -501185291) ? 79 : 41);
					continue;
				case 27:
					return new TargetPosition(_buf);
				case 19:
					return new CharacterPressureHighest(_buf);
				case 65:
					num = ((num2 <= (-1282409280)) ? 106 : 76);
					continue;
				case 54:
					return new ScheduleWeatherBonus(_buf);
				case 47:
					num = ((num2 <= (-359263144)) ? 40 : 55);
					continue;
				case 28:
					return new CycleScheduleDay(_buf);
				case 21:
					num = ((num2 == -2128900481) ? 34 : 87);
					continue;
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
