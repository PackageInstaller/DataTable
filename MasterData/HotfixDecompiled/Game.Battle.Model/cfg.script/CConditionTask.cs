namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.NoGenerate)]
	public abstract class CConditionTask : BeanBaseCT
	{
		[MemoryPackConstructor]
		public CConditionTask()
		{
		}

		public CConditionTask(ByteBuf _buf)
		{
			Invert = ((ByteBuf)(_buf)).ReadBool();
		}

		public static CConditionTask DeserializeCConditionTask(ByteBuf _buf)
		{
			int num = 61;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 74:
					num = ((num2 == ExprUtility.Add((1728737559), (1442699293))) ? 58 : 8);
					continue;
				case 73:
					num = ((num2 <= -1238669032) ? 111 : 49);
					continue;
				case 3:
					if (num2 != ExprUtility.Add((1143379764), (-1152447609)))
					{
						break;
					}
					num = 36;
					continue;
				case 4:
					num = ((num2 > 1632073155) ? 19 : 107);
					continue;
				case 21:
					num = ((num2 == (1762432018)) ? 18 : 86);
					continue;
				case 88:
					return new CT_CheckChessCnt(_buf);
				case 20:
					if (num2 != (1725391961))
					{
						break;
					}
					num = 50;
					continue;
				case 53:
					return new CT_CheckCharacterAttr(_buf);
				case 79:
					num = ((num2 != 798192889) ? 55 : 11);
					continue;
				case 87:
					if (num2 != 438754294)
					{
						break;
					}
					num = 54;
					continue;
				case 107:
					num = ((num2 != ExprUtility.Xor((-823820745), (-1852267165))) ? 90 : 56);
					continue;
				case 111:
					num = ((num2 != -1323904609) ? 38 : 29);
					continue;
				case 22:
					return new CT_CompareTeamMemberNum(_buf);
				case 95:
					num = ((num2 != 764946299) ? 79 : 63);
					continue;
				case 69:
					num = ((num2 == -1524385021) ? 112 : 104);
					continue;
				case 2:
					return new CT_CheckRound(_buf);
				case 36:
					return new CT_CompareTwoNumeric(_buf);
				case 44:
					num = ((num2 > -457650364) ? 39 : 113);
					continue;
				case 18:
					return new CT_CheckRecovery(_buf);
				case 113:
					num = ((num2 <= -907693165) ? 74 : 97);
					continue;
				case 37:
					return new CT_LastTurnPerform(_buf);
				case 100:
					if (num2 != -1584902757)
					{
						break;
					}
					num = 34;
					continue;
				case 30:
					return new CT_CheckCharacterRangeChessCnt(_buf);
				case 81:
					return new CT_CompareTeamMemberNumericByIdx(_buf);
				case 9:
					if (num2 != -1124583887)
					{
						break;
					}
					num = 2;
					continue;
				case 0:
					return new CT_CheckTurnCnt(_buf);
				case 5:
					return new CT_LastBeHitSkillTag(_buf);
				case 48:
					num = ((num2 == ExprUtility.Add((-1778199204), (1480756039))) ? 46 : 80);
					continue;
				case 84:
					if (num2 != -1238669032)
					{
						break;
					}
					num = 75;
					continue;
				case 40:
					return new CT_CheckExecutant(_buf);
				case 59:
					return new CT_CheckFeatureActivated(_buf);
				case 46:
					return new CT_CheckPuppetShowState(_buf);
				case 105:
					num = ((num2 != -181529353) ? 47 : 1);
					continue;
				case 42:
					return new CT_CheckCharacterMaxOrMin(_buf);
				case 1:
					return new CT_CheckChessTag(_buf);
				case 101:
					if (num2 == ExprUtility.Multiply((934682943), (855792907)))
					{
						num = 102;
						continue;
					}
					break;
				case 75:
					return new CT_CheckChessBuffCell(_buf);
				case 110:
					return new CT_CheckTeamMemberCnt(_buf);
				case 52:
					return new CT_CheckCurMemberConfigID(_buf);
				case 93:
					num = ((num2 == 471782577) ? 27 : 28);
					continue;
				case 54:
					return new CT_CheckSpChapterTurnNum(_buf);
				case 104:
					num = ((num2 == ExprUtility.Xor((2008930972), (-793981313))) ? 108 : 13);
					continue;
				case 6:
					return new CT_CheckBoardLogic(_buf);
				case 13:
					if (num2 == -1380177977)
					{
						num = 15;
						continue;
					}
					break;
				case 31:
					return new CT_CheckPerform(_buf);
				case 11:
					return new CT_CheckCharacterArea(_buf);
				case 65:
					return new CT_CheckBuffCellAllUnlock(_buf);
				case 60:
					num = ((num2 <= -9067845) ? 105 : 51);
					continue;
				case 39:
					num = ((num2 > -298116880) ? 48 : 92);
					continue;
				case 86:
					if (num2 != 2071898872)
					{
						break;
					}
					num = 59;
					continue;
				case 91:
					return new CT_CheckEnemyCurMemberConfigID(_buf);
				case 63:
					return new CT_CheckFirstAttack(_buf);
				case 56:
					return new CT_CheckEventState(_buf);
				case 82:
					return new CT_CheckVkeyInput(_buf);
				case 8:
					num = ((num2 == -1068520640) ? 109 : 76);
					continue;
				case 34:
					return new CT_CheckRoundSceneFeature(_buf);
				case 29:
					return new CT_CheckTeamPerception(_buf);
				case 15:
					return new CT_CheckBuffChessValueCheck(_buf);
				case 50:
					return new CT_CheckCharacterChessNumeric(_buf);
				case 33:
					if (num2 != 424886300)
					{
						break;
					}
					num = 106;
					continue;
				case 85:
					if (num2 != -457650364)
					{
						break;
					}
					num = 31;
					continue;
				case 27:
					return new CT_CheckRoundStart(_buf);
				case 97:
					num = ((num2 != -744340593) ? 16 : 0);
					continue;
				case 58:
					return new CT_CheckState(_buf);
				case 72:
					if (num2 != 1632073155)
					{
						break;
					}
					num = 37;
					continue;
				case 109:
					return new CT_OnAir(_buf);
				case 64:
					return new CT_IsCharacterActive(_buf);
				case 35:
					num = ((num2 != 891649818) ? 14 : 52);
					continue;
				case 76:
					if (num2 == -907693165)
					{
						num = 65;
						continue;
					}
					break;
				case 106:
					return new CT_CheckRoundFirstTurn(_buf);
				case 10:
					num = ((num2 != -1125007904) ? 9 : 25);
					continue;
				case 19:
					num = ((num2 > ExprUtility.Xor((1517567586), (1017338427))) ? 21 : 83);
					continue;
				case 26:
					num = ((num2 > 590136682) ? 17 : 66);
					continue;
				case 67:
					num = ((num2 <= -1124583887) ? 71 : 44);
					continue;
				case 66:
					num = ((num2 <= 424886300) ? 60 : 57);
					continue;
				case 32:
					return new CT_CheckBuffCharacterCnt(_buf);
				case 62:
					num = ((num2 > -1584902757) ? 69 : 12);
					continue;
				case 43:
					return new CT_CheckBattleEnd(_buf);
				case 12:
					num = ((num2 != ExprUtility.Add((1438970230), (890026167))) ? 77 : 103);
					continue;
				case 57:
					num = ((num2 > 438754294) ? 93 : 70);
					continue;
				case 23:
					num = ((num2 > (798195293)) ? 35 : 95);
					continue;
				case 68:
					if (num2 != -181545274)
					{
						break;
					}
					num = 88;
					continue;
				case 7:
					return new CT_CompareNumeric(_buf);
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 > ExprUtility.Add((-1116781447), (935236173))) ? 26 : 67);
					continue;
				case 103:
					return new CT_CheckBoardTotalStar(_buf);
				case 28:
					num = ((num2 != 574792405) ? 45 : 22);
					continue;
				case 98:
					return new CT_CompareExpression(_buf);
				case 41:
					num = ((num2 != 197201981) ? 33 : 94);
					continue;
				case 83:
					num = ((num2 == ExprUtility.Xor((-246916630), (-1866050485))) ? 78 : 20);
					continue;
				case 51:
					num = ((num2 == ExprUtility.Multiply((1570970021), (269958858))) ? 98 : 41);
					continue;
				case 45:
					if (num2 != ExprUtility.Multiply((-1870804547), (-742883150)))
					{
						break;
					}
					num = 81;
					continue;
				case 80:
					num = ((num2 == ExprUtility.Xor((1976792455), (-2070485053))) ? 82 : 68);
					continue;
				case 38:
					num = ((num2 != -1316853830) ? 84 : 30);
					continue;
				case 96:
					if (num2 != -298116880)
					{
						break;
					}
					num = 32;
					continue;
				case 70:
					num = ((num2 != 425060567) ? 24 : 42);
					continue;
				case 108:
					return new CT_CheckAnyTeamApZero(_buf);
				case 112:
					return new CT_CheckLinkCharacterAttr(_buf);
				case 78:
					return new CT_CheckChessLevel(_buf);
				case 14:
					num = ((num2 != 1007511578) ? 101 : 40);
					continue;
				case 16:
					num = ((num2 != ExprUtility.Xor((-1371581093), (1985256579))) ? 85 : 5);
					continue;
				case 94:
					return new CT_CompareTeamMemberNumericByVType(_buf);
				case 99:
					num = ((num2 != -333404107) ? 96 : 110);
					continue;
				case 77:
					num = ((num2 == -1926997675) ? 6 : 100);
					continue;
				case 47:
					num = ((num2 != -23577076) ? 3 : 91);
					continue;
				case 102:
					return new CT_CheckCharacterChessCnt(_buf);
				case 49:
					num = ((num2 != ExprUtility.Xor((-709357108), (1852317823))) ? 10 : 7);
					continue;
				case 92:
					num = ((num2 != -452299302) ? 99 : 64);
					continue;
				case 17:
					num = ((num2 > 1583698101) ? 4 : 23);
					continue;
				case 89:
					return new CT_CheckSpChapter(_buf);
				case 25:
					return new CT_CheckRange(_buf);
				case 24:
					num = ((num2 == 429592147) ? 89 : 87);
					continue;
				case 90:
					num = ((num2 != 1610539046) ? 72 : 43);
					continue;
				case 71:
					num = ((num2 > -1380177977) ? 73 : 62);
					continue;
				case 55:
					if (num2 == ExprUtility.Xor((1812815110), (1134437211)))
					{
						num = 53;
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
			return "{ Invert:" + Invert + ",}";
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
