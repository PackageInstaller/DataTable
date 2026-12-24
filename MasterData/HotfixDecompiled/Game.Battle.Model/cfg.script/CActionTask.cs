namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.NoGenerate)]
	public abstract class CActionTask : BeanBaseAT
	{
		[MemoryPackConstructor]
		public CActionTask()
		{
		}

		public CActionTask(ByteBuf _buf)
		{
		}

		public static CActionTask DeserializeCActionTask(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 30:
					num = ((num2 != 1612589408) ? 16 : 28);
					continue;
				case 35:
					if (num2 != ExprUtility.Add((1094347449), (1837016909)))
					{
						break;
					}
					num = 5;
					continue;
				case 0:
					num = ((num2 <= ExprUtility.Multiply((15958451), (-1909615533))) ? 38 : 19);
					continue;
				case 27:
					return new AT_FeatureAddStarInterval(_buf);
				case 25:
					num = ((num2 <= -1363602938) ? 1 : 22);
					continue;
				case 5:
					return new AT_FeatureAddStar(_buf);
				case 18:
					return new AT_NumericFormulaCalc(_buf);
				case 20:
					if (num2 != -429905863)
					{
						break;
					}
					num = 24;
					continue;
				case 23:
					if (num2 != 744851721)
					{
						break;
					}
					num = 37;
					continue;
				case 31:
					num = ((num2 == 118198196) ? 14 : 12);
					continue;
				case 33:
					return new AT_RemoveBuff(_buf);
				case 34:
					num = ((num2 == 1090732736) ? 33 : 11);
					continue;
				case 37:
					return new AT_FirePointEvent(_buf);
				case 13:
					if (num2 != 489870165)
					{
						break;
					}
					num = 3;
					continue;
				case 11:
					if (num2 == 1425798379)
					{
						num = 27;
						continue;
					}
					break;
				case 26:
					return new AT_AddBuff(_buf);
				case 32:
					return new AT_ChangeOldMemberSlot(_buf);
				case 4:
					return new AT_ForceAddAp(_buf);
				case 17:
					num = ((num2 == 311614461) ? 7 : 13);
					continue;
				case 19:
					num = ((num2 > 1425798379) ? 30 : 34);
					continue;
				case 15:
					return new AT_ChangeChessNumMultiple(_buf);
				case 38:
					num = ((num2 <= 489870165) ? 17 : 21);
					continue;
				case 16:
					if (num2 != 1708965463)
					{
						break;
					}
					num = 18;
					continue;
				case 28:
					return new AT_AttackDamage(_buf);
				case 10:
					if (num2 == (99279950))
					{
						num = 4;
						continue;
					}
					break;
				case 29:
					num = ((num2 != -383556042) ? 10 : 6);
					continue;
				case 22:
					num = ((num2 != (0x67876728 ^ -2091889273)) ? 20 : 15);
					continue;
				case 21:
					num = ((num2 == 724514246) ? 32 : 23);
					continue;
				case 3:
					return new AT_AddStarByCharacterRange(_buf);
				case 6:
					return new AT_AddStarBySpecialSlot(_buf);
				case 9:
					num = ((num2 <= ExprUtility.Xor((1342289185), (1441485167))) ? 29 : 31);
					continue;
				case 14:
					return new AT_ForceUseAp(_buf);
				case 8:
					return new AT_AddTeamHpByBoardStar(_buf);
				case 36:
					num = ((num2 <= -429905863) ? 25 : 9);
					continue;
				case 7:
					return new AT_AddBoardStarByCharacterCount(_buf);
				case 1:
					num = ((num2 != ExprUtility.Xor((1895723367), (-599134909))) ? 35 : 8);
					continue;
				case 24:
					return new AT_BattlePointVfx(_buf);
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 > ExprUtility.Xor((-1315866300), (-1088184273))) ? 0 : 36);
					continue;
				case 12:
					if (num2 != (246602091))
					{
						break;
					}
					num = 26;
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
