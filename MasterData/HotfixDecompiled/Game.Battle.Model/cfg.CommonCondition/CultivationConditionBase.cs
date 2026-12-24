namespace cfg.CommonCondition
{
	[Serializable]
	public abstract class CultivationConditionBase : BeanBase
	{
		public CultivationConditionBase(ByteBuf _buf)
		{
		}

		public void ReDeserialize(ByteBuf _buf)
		{
		}

		public static CultivationConditionBase DeserializeCultivationConditionBase(ByteBuf _buf)
		{
			int num = 20;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 80:
					if (num2 != (-1116799283 ^ 0x5F15D7D7))
					{
						break;
					}
					num = 54;
					continue;
				case 3:
					num = ((num2 == ExprUtility.Xor((-382671348), (-1135245057))) ? 57 : 48);
					continue;
				case 35:
					if (num2 != (0x164FECC3 ^ 173266915))
					{
						break;
					}
					num = 61;
					continue;
				case 1:
					return new UsedCardCommonBattle(_buf);
				case 36:
					if (num2 != -233124918)
					{
						break;
					}
					num = 53;
					continue;
				case 71:
					if (num2 == 640716737)
					{
						num = 59;
						continue;
					}
					break;
				case 69:
					return new LeaderAttributeValue(_buf);
				case 29:
					num = ((num2 > -233124918) ? 17 : 67);
					continue;
				case 8:
					if (num2 != 2034542961)
					{
						break;
					}
					num = 83;
					continue;
				case 54:
					return new BoardStar(_buf);
				case 53:
					return new CultivateRating(_buf);
				case 58:
					num = ((num2 <= ExprUtility.Add((100183349), (-550525971))) ? 23 : 29);
					continue;
				case 38:
					if (num2 != -764394194)
					{
						break;
					}
					num = 75;
					continue;
				case 61:
					return new VtuberOutSiderBattleCondition(_buf);
				case 33:
					return new CardSpendPoint(_buf);
				case 40:
					if (num2 != ExprUtility.Add((-1484913958), (-1923088105)))
					{
						break;
					}
					num = 14;
					continue;
				case 51:
					if (num2 != 1077257679)
					{
						break;
					}
					num = 9;
					continue;
				case 59:
					return new CellBoxActivation(_buf);
				case 31:
					return new AttributeGrade(_buf);
				case 67:
					num = ((num2 == -424177286) ? 22 : 36);
					continue;
				case 82:
					return new VtuberOutSiderFavorability(_buf);
				case 78:
					return new CompleteDifficultyScript(_buf);
				case 70:
					num = ((num2 == ExprUtility.Xor((-1801163312), (-1549087449))) ? 0 : 44);
					continue;
				case 56:
					return new CharacterSkillNum(_buf);
				case 0:
					return new TeamScore(_buf);
				case 2:
					num = ((num2 != -1498600167) ? 84 : 31);
					continue;
				case 11:
					num = ((num2 != 552618520) ? 71 : 19);
					continue;
				case 41:
					num = ((num2 != 1013500857) ? 51 : 21);
					continue;
				case 9:
					return new CompleteBattle(_buf);
				case 60:
					num = ((num2 <= 640716737) ? 12 : 81);
					continue;
				case 72:
					return new BombPressure(_buf);
				case 25:
					return new InquiryTaskProgress(_buf);
				case 48:
					if (num2 != 1468551080)
					{
						break;
					}
					num = 6;
					continue;
				case 21:
					return new InquiryStoryProgress(_buf);
				case 57:
					return new ChessCardPercent(_buf);
				case 13:
					return new TeamNum(_buf);
				case 4:
					num = ((num2 == 764631188) ? 43 : 40);
					continue;
				case 65:
					num = ((num2 == -477554560) ? 33 : 26);
					continue;
				case 23:
					num = ((num2 <= (-1116799283 ^ 0x5F15D7D7)) ? 39 : 65);
					continue;
				case 32:
					if (num2 != ExprUtility.Add((595201803), (-497055715)))
					{
						break;
					}
					num = 49;
					continue;
				case 17:
					num = ((num2 == 42420110) ? 1 : 37);
					continue;
				case 27:
					return new LiveSuccess(_buf);
				case 81:
					num = ((num2 <= 886965233) ? 4 : 70);
					continue;
				case 84:
					if (num2 == (0x3E23602C ^ -2030996417))
					{
						num = 7;
						continue;
					}
					break;
				case 7:
					return new GainPoint(_buf);
				case 66:
					if (num2 != ExprUtility.Add((1579436292), (2117605927)))
					{
						break;
					}
					num = 13;
					continue;
				case 45:
					num = ((num2 == -957859217) ? 82 : 38);
					continue;
				case 43:
					return new CompleteCultivate(_buf);
				case 75:
					return new CardFeatureActive(_buf);
				case 26:
					if (num2 == -450342622)
					{
						num = 46;
						continue;
					}
					break;
				case 68:
					num = ((num2 == ExprUtility.Multiply((939324187), (-632369592))) ? 24 : 73);
					continue;
				case 42:
					return new CumulativeCoreBoxActivation(_buf);
				case 46:
					return new ShopBuyCard(_buf);
				case 44:
					num = ((num2 == 971916657) ? 42 : 63);
					continue;
				case 74:
					num = ((num2 > 1077257679) ? 76 : 41);
					continue;
				case 73:
					num = ((num2 == ExprUtility.Xor((2034905635), (527208611))) ? 56 : 8);
					continue;
				case 12:
					num = ((num2 > (0x164FECC3 ^ 173266915)) ? 11 : 18);
					continue;
				case 55:
					return new Attribute(_buf);
				case 30:
					num = ((num2 <= 1132667278) ? 74 : 52);
					continue;
				case 52:
					num = ((num2 > 1468551080) ? 68 : 3);
					continue;
				case 6:
					return new ChessCardActivation(_buf);
				case 47:
					return new CompleteCumulativeCultivate(_buf);
				case 5:
					return new StatusCharacterPressure(_buf);
				case 16:
					num = ((num2 <= ExprUtility.Xor((1042505772), (-2030996417))) ? 50 : 62);
					continue;
				case 39:
					num = ((num2 == -528121927) ? 27 : 80);
					continue;
				case 37:
					num = ((num2 != 71203233) ? 32 : 47);
					continue;
				case 77:
					return new UsedIPIDFinshScript(_buf);
				case 10:
					num = ((num2 <= -597925077) ? 16 : 58);
					continue;
				case 22:
					return new VtuberOutSiderBattleStory(_buf);
				case 62:
					num = ((num2 > -764394194) ? 64 : 45);
					continue;
				case 34:
					if (num2 == 1132667278)
					{
						num = 77;
						continue;
					}
					break;
				case 28:
					if (num2 != -1826572802)
					{
						break;
					}
					num = 5;
					continue;
				case 83:
					return new CellBoxUnlockCell(_buf);
				case 18:
					num = ((num2 != 356955548) ? 35 : 69);
					continue;
				case 50:
					num = ((num2 > -1826572802) ? 2 : 15);
					continue;
				case 24:
					return new BoardEquipCard(_buf);
				case 14:
					return new FansCount(_buf);
				case 19:
					return new ExperienceCard(_buf);
				case 79:
					num = ((num2 > 992952581) ? 30 : 60);
					continue;
				case 49:
					return new BoardEquipVtype(_buf);
				case 15:
					num = ((num2 != ExprUtility.Xor((-1237051916), (1057103759))) ? 28 : 25);
					continue;
				case 64:
					num = ((num2 == -763240259) ? 78 : 66);
					continue;
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 > 98146088) ? 79 : 10);
					continue;
				case 76:
					num = ((num2 == ExprUtility.Add((547117521), (576975757))) ? 55 : 34);
					continue;
				case 63:
					if (num2 == ExprUtility.Add((-594887442), (1587840023)))
					{
						num = 72;
						continue;
					}
					break;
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
