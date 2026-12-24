namespace cfg.LogicCondition
{
	[Serializable]
	[Name("", 0)]
	public abstract class ConditionBase : BeanBase
	{
		public ConditionBase(ByteBuf _buf)
		{
		}

		public void ReDeserialize(ByteBuf _buf)
		{
		}

		public static ConditionBase DeserializeConditionBase(ByteBuf _buf)
		{
			int num = 62;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 48:
					return new ConditionCharacterHealth(_buf);
				case 5:
					return new ConditionWeather(_buf);
				case 84:
					return new ConditionNone(_buf);
				case 27:
					if (num2 != 785790320)
					{
						break;
					}
					num = 0;
					continue;
				case 44:
					if (num2 != -945054518)
					{
						break;
					}
					num = 5;
					continue;
				case 69:
					num = ((num2 == 1927662559) ? 75 : 4);
					continue;
				case 6:
					if (num2 != 1802267170)
					{
						break;
					}
					num = 84;
					continue;
				case 82:
					num = ((num2 == -1336292259) ? 64 : 32);
					continue;
				case 51:
					if (num2 != -1353525058)
					{
						break;
					}
					num = 50;
					continue;
				case 0:
					return new ConditionCharacterScheduleNum(_buf);
				case 40:
					num = ((num2 > 1802267170) ? 69 : 10);
					continue;
				case 15:
					num = ((num2 == 501259121) ? 28 : 13);
					continue;
				case 80:
					num = ((num2 == -168232528) ? 58 : 74);
					continue;
				case 78:
					num = ((num2 == -561180642) ? 68 : 72);
					continue;
				case 9:
					num = ((num2 > -945054518) ? 53 : 30);
					continue;
				case 38:
					num = ((num2 == ExprUtility.Multiply((117227319), (-797742597))) ? 49 : 3);
					continue;
				case 4:
					num = ((num2 == 2074469201) ? 19 : 56);
					continue;
				case 65:
					return new ConditionCompleteStoryIDInScript(_buf);
				case 22:
					return new ConditionCharacterRelationByIpId(_buf);
				case 20:
					return new ConditionAheadPass(_buf);
				case 79:
					return new ConditionGlobalValue(_buf);
				case 77:
					num = ((num2 == (716672413)) ? 65 : 27);
					continue;
				case 57:
					num = ((num2 != -1998740716) ? 45 : 22);
					continue;
				case 74:
					if (num2 != ExprUtility.Add((-966680545), (884461277)))
					{
						break;
					}
					num = 12;
					continue;
				case 47:
					return new ConditionScriptResult(_buf);
				case 1:
					num = ((num2 > -1862684238) ? 24 : 57);
					continue;
				case 76:
					num = ((num2 > (1636136292)) ? 40 : 14);
					continue;
				case 83:
					return new ConditionAccountGender(_buf);
				case 55:
					num = ((num2 != -446530920) ? 54 : 81);
					continue;
				case 10:
					num = ((num2 == ExprUtility.Xor((-438835148), (-1915028081))) ? 48 : 6);
					continue;
				case 33:
					if (num2 != 379591478)
					{
						break;
					}
					num = 29;
					continue;
				case 67:
					return new ConditionVtuberUnlockRP(_buf);
				case 2:
					num = ((num2 > -466066713) ? 55 : 78);
					continue;
				case 16:
					num = ((num2 == -31937113) ? 18 : 25);
					continue;
				case 43:
					return new ConditionCharacterPressureByIpId(_buf);
				case 53:
					num = ((num2 > ExprUtility.Multiply((1847765917), (426089855))) ? 42 : 2);
					continue;
				case 70:
					num = ((num2 == 864828583) ? 31 : 21);
					continue;
				case 30:
					num = ((num2 > -1353525058) ? 23 : 1);
					continue;
				case 26:
					return new ConditionMustInScheduleList(_buf);
				case 32:
					if (num2 == ExprUtility.Xor((-1608260437), (398960739)))
					{
						num = 20;
						continue;
					}
					break;
				case 64:
					return new ConditionTeamIpidNum(_buf);
				case 50:
					return new ConditionPlayMovieStoryID(_buf);
				case 61:
					if (num2 == 1451020631)
					{
						num = 71;
						continue;
					}
					break;
				case 25:
					num = ((num2 == ExprUtility.Multiply((-1734393369), (556078780))) ? 83 : 33);
					continue;
				case 11:
					return new ConditionCharacterForm(_buf);
				case 60:
					if (num2 != ExprUtility.Add((558795729), (653214605)))
					{
						break;
					}
					num = 7;
					continue;
				case 42:
					num = ((num2 > -82219268) ? 16 : 80);
					continue;
				case 17:
					return new ConditionScheduleId(_buf);
				case 12:
					return new ConditionCultivateDifficulty(_buf);
				case 46:
					num = ((num2 <= 439688900) ? 38 : 15);
					continue;
				case 39:
					num = ((num2 <= ExprUtility.Add((558795729), (653214605))) ? 41 : 76);
					continue;
				case 54:
					if (num2 != -261919773)
					{
						break;
					}
					num = 11;
					continue;
				case 14:
					num = ((num2 > 1451020631) ? 73 : 8);
					continue;
				case 21:
					num = ((num2 != 1046707245) ? 60 : 59);
					continue;
				case 56:
					if (num2 != 2121901213)
					{
						break;
					}
					num = 43;
					continue;
				case 37:
					return new ConditionInMessageGroup(_buf);
				case 23:
					num = ((num2 <= ExprUtility.Xor((-1608260437), (398960739))) ? 82 : 35);
					continue;
				case 3:
					if (num2 != 439688900)
					{
						break;
					}
					num = 67;
					continue;
				case 28:
					return new ConditionDateCharacter(_buf);
				case 81:
					return new ConditionCharacterShowPos(_buf);
				case 34:
					return new ConditionRelationBestCharacter(_buf);
				case 73:
					num = ((num2 == 1515563871) ? 34 : 66);
					continue;
				case 8:
					num = ((num2 != 1276874527) ? 61 : 36);
					continue;
				case 75:
					return new ConditionBattleResult(_buf);
				case 36:
					return new ConditionCharacterRelationByShowOrder(_buf);
				case 19:
					return new ConditionCharacterStatus(_buf);
				case 72:
					if (num2 != -466066713)
					{
						break;
					}
					num = 37;
					continue;
				case 31:
					return new ConditionFailed(_buf);
				case 35:
					num = ((num2 == ExprUtility.Xor((-2037103690), (1087462107))) ? 26 : 44);
					continue;
				case 7:
					return new ConditionRegion(_buf);
				case 71:
					return new ConditionBattleAppear(_buf);
				case 29:
					return new ConditionCharacterPressureByShowOrder(_buf);
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 <= 379591478) ? 9 : 39);
					continue;
				case 18:
					return new ConditionBattleMvpIpId(_buf);
				case 49:
					return new ConditionBattleLastBattleResult(_buf);
				case 52:
					num = ((num2 <= 785790320) ? 77 : 70);
					continue;
				case 24:
					num = ((num2 != -1715227268) ? 51 : 17);
					continue;
				case 41:
					num = ((num2 <= 643839030) ? 46 : 52);
					continue;
				case 45:
					if (num2 != -1862684238)
					{
						break;
					}
					num = 47;
					continue;
				case 13:
					if (num2 != 643839030)
					{
						break;
					}
					num = 63;
					continue;
				case 63:
					return new ConditionCharacterSpecialHealth(_buf);
				case 68:
					return new ConditionLogicFirstIpId(_buf);
				case 59:
					return new ConditionCharacterArrange(_buf);
				case 66:
					if (num2 == (1636136292))
					{
						num = 79;
						continue;
					}
					break;
				case 58:
					return new ConditionFishingSC(_buf);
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
