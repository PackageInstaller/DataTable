namespace VGame.Battle.Model
{
	public class BattleTurnInfo
	{
		public int AttackerTeamID;

		public Unit PerformAtker;

		public CAttackCombo comboInfo;

		public CPerform PerformInfo;

		public CPerformAction performAtkInfo;

		public CPerformAction performDefInfo;

		public PassiveSkillInstance PSkill;

		public int performRegID;

		public bool bIgnoreDef;

		public bool bStart;

		public bool bAtkStart;

		public bool bEnd;

		public bool bComboCheck;

		public int SpChapterID;

		public bool bContinue;

		public bool bRoundFirstAgainst;

		public bool bAgainst;

		public bool bIgnoreConditions;

		public uint DelayAtkTimeKey;

		public bool bForceAtk;

		public PassiveSkillInstance OverridePSkill;

		public bool bSkipSkillUseCount;

		public ETurnType TurnType;

		public bool bPerformReady;

		public bool bMarkRoundEnd;

		public int PerformHitTargetId;

		public Action<int> AfterPerformTurn;

		public bool bInSpChapter => ((SpChapterID == -1) ? 1 : 0) == 0;

		public bool bPerform
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return TurnType == (ETurnType)2;
					case 0:
						return (byte)(1) != 0;
					}
					num = ((TurnType != (ETurnType)(1)) ? 1 : 0);
				}
			}
		}

		public int pskillID
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (PSkill == null)
						{
							return -1;
						}
						break;
					case 1:
						return ((PassiveSkillInstance)(PSkill)).skillID;
					}
					num = 1;
				}
			}
		}

		public void Clear()
		{
			int num;
			if (TraceRt.On)
			{
				num = 31;
				goto IL_000b;
			}
			goto IL_0571;
			IL_0571:
			num = 43;
			goto IL_000b;
			IL_000b:
			BattleTurnInfo battleTurnInfo5 = default;
			int num6 = default;
			int num8 = default;
			BattleTurnInfo battleTurnInfo9 = default;
			BattleTurnInfo battleTurnInfo25 = default;
			int num21 = default;
			BattleTurnInfo battleTurnInfo17 = default;
			int num15 = default;
			BattleTurnInfo battleTurnInfo22 = default;
			object obj5 = default;
			object obj12 = default;
			BattleTurnInfo battleTurnInfo40 = default;
			BattleTurnInfo battleTurnInfo27 = default;
			object obj6 = default;
			BattleTurnInfo battleTurnInfo36 = default;
			int num26 = default;
			BattleTurnInfo battleTurnInfo19 = default;
			int num17 = default;
			int num22 = default;
			BattleTurnInfo battleTurnInfo26 = default;
			BattleTurnInfo battleTurnInfo14 = default;
			int num12 = default;
			int num24 = default;
			BattleTurnInfo battleTurnInfo31 = default;
			BattleTurnInfo battleTurnInfo3 = default;
			int num4 = default;
			int num14 = default;
			BattleTurnInfo battleTurnInfo16 = default;
			BattleTurnInfo battleTurnInfo7 = default;
			object obj2 = default;
			int num19 = default;
			BattleTurnInfo battleTurnInfo23 = default;
			int num2 = default;
			BattleTurnInfo battleTurnInfo = default;
			BattleTurnInfo battleTurnInfo38 = default;
			int num28 = default;
			BattleTurnInfo battleTurnInfo44 = default;
			int num30 = default;
			BattleTurnInfo battleTurnInfo32 = default;
			object obj9 = default;
			BattleTurnInfo battleTurnInfo29 = default;
			object obj8 = default;
			BattleTurnInfo battleTurnInfo20 = default;
			int num18 = default;
			BattleTurnInfo battleTurnInfo12 = default;
			int num10 = default;
			BattleTurnInfo battleTurnInfo34 = default;
			object obj11 = default;
			object obj3 = default;
			BattleTurnInfo battleTurnInfo10 = default;
			while (true)
			{
				BattleTurnInfo battleTurnInfo8;
				int num7;
				BattleTurnInfo battleTurnInfo24;
				int num20;
				BattleTurnInfo battleTurnInfo37;
				int num27;
				BattleTurnInfo battleTurnInfo43;
				object obj15;
				BattleTurnInfo battleTurnInfo48;
				object obj16;
				BattleTurnInfo battleTurnInfo39;
				int num29;
				BattleTurnInfo battleTurnInfo35;
				int num25;
				BattleTurnInfo battleTurnInfo30;
				int num23;
				BattleTurnInfo battleTurnInfo4;
				int num5;
				BattleTurnInfo battleTurnInfo13;
				int num11;
				BattleTurnInfo battleTurnInfo15;
				int num13;
				BattleTurnInfo battleTurnInfo49;
				int num34;
				BattleTurnInfo battleTurnInfo21;
				object obj4;
				BattleTurnInfo battleTurnInfo50;
				int num35;
				BattleTurnInfo battleTurnInfo45;
				int num31;
				BattleTurnInfo battleTurnInfo46;
				int num32;
				BattleTurnInfo battleTurnInfo41;
				object obj13;
				BattleTurnInfo battleTurnInfo28;
				object obj7;
				BattleTurnInfo battleTurnInfo47;
				int num33;
				BattleTurnInfo battleTurnInfo2;
				int num3;
				BattleTurnInfo battleTurnInfo33;
				object obj10;
				BattleTurnInfo battleTurnInfo18;
				int num16;
				BattleTurnInfo battleTurnInfo42;
				object obj14;
				BattleTurnInfo battleTurnInfo11;
				int num9;
				BattleTurnInfo battleTurnInfo6;
				object obj;
				switch (num)
				{
				case 39:
					battleTurnInfo5.bEnd = (byte)num6 != 0;
					battleTurnInfo8 = this;
					num7 = 0;
					if (TraceRt.On)
					{
						num8 = num7;
						battleTurnInfo9 = battleTurnInfo8;
						num = 45;
						continue;
					}
					goto IL_08be;
				case 44:
					battleTurnInfo24 = battleTurnInfo25;
					num20 = TraceRt.WI((num21), (149026563));
					goto IL_09cc;
				case 47:
					battleTurnInfo37 = battleTurnInfo17;
					num27 = TraceRt.WI((num15), (378269193));
					goto IL_0936;
				case 19:
					battleTurnInfo22.PerformAtker = (Unit)obj5;
					battleTurnInfo43 = this;
					obj15 = null;
					if (TraceRt.On)
					{
						obj12 = obj15;
						battleTurnInfo40 = battleTurnInfo43;
						num = 1;
						continue;
					}
					goto IL_07ec;
				case 46:
					battleTurnInfo48 = battleTurnInfo27;
					obj16 = obj6;
					TraceRt.WO((obj16), (372255499));
					goto IL_0774;
				case 29:
					battleTurnInfo39 = battleTurnInfo36;
					num29 = TraceRt.WI((num26), (0x7C01CD4F ^ 1706976387));
					goto IL_0918;
				case 27:
					battleTurnInfo19.bMarkRoundEnd = (byte)num17 != 0;
					battleTurnInfo35 = this;
					num25 = 0;
					if (TraceRt.On)
					{
						num22 = num25;
						battleTurnInfo26 = battleTurnInfo35;
						num = 33;
						continue;
					}
					goto IL_0972;
				case 8:
					battleTurnInfo14.AttackerTeamID = num12;
					battleTurnInfo30 = this;
					num23 = -1;
					if (TraceRt.On)
					{
						num24 = num23;
						battleTurnInfo31 = battleTurnInfo30;
						num = 13;
						continue;
					}
					goto IL_0757;
				case 20:
					battleTurnInfo3.bAtkStart = (byte)num4 != 0;
					battleTurnInfo4 = this;
					num5 = 0;
					if (TraceRt.On)
					{
						num6 = num5;
						battleTurnInfo5 = battleTurnInfo4;
						num = 37;
						continue;
					}
					goto IL_08a0;
				case 40:
					battleTurnInfo13 = battleTurnInfo14;
					num11 = TraceRt.WI((num12), (472810499));
					goto IL_073c;
				case 26:
					battleTurnInfo25.bRoundFirstAgainst = (byte)num21 != 0;
					battleTurnInfo15 = this;
					num13 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num14 = num13;
						battleTurnInfo16 = battleTurnInfo15;
						num = 32;
						continue;
					}
					goto IL_09ea;
				case 9:
					battleTurnInfo7.AfterPerformTurn = (Action<int>)obj2;
					battleTurnInfo49 = this;
					num34 = 0;
					if (TraceRt.On)
					{
						num19 = num34;
						battleTurnInfo23 = battleTurnInfo49;
						num = 28;
						continue;
					}
					goto IL_09ae;
				case 14:
					battleTurnInfo21 = battleTurnInfo22;
					obj4 = obj5;
					TraceRt.WO((obj4), (7138059));
					goto IL_07ce;
				case 43:
					battleTurnInfo13 = this;
					num11 = 0;
					if (TraceRt.On)
					{
						num12 = num11;
						battleTurnInfo14 = battleTurnInfo13;
						num = 40;
						continue;
					}
					goto IL_073c;
				case 6:
					battleTurnInfo16.bAgainst = (byte)num14 != 0;
					battleTurnInfo50 = this;
					num35 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num35;
						battleTurnInfo = battleTurnInfo50;
						num = 34;
						continue;
					}
					goto IL_0a08;
				case 10:
					battleTurnInfo45 = battleTurnInfo38;
					num31 = TraceRt.WI((num28), (348085275));
					goto IL_08fa;
				case 34:
					battleTurnInfo50 = battleTurnInfo;
					num35 = TraceRt.WI((num2), (0x3836595 ^ 343800855));
					goto IL_0a08;
				case 36:
					battleTurnInfo46 = battleTurnInfo44;
					num32 = TraceRt.WI((num30), (ExprUtility.Xor((-1805190334), (-1628207237))));
					goto IL_08dc;
				case 2:
					battleTurnInfo41 = battleTurnInfo32;
					obj13 = obj9;
					TraceRt.WO((obj13), (308438211));
					goto IL_080a;
				case 30:
					battleTurnInfo28 = battleTurnInfo29;
					obj7 = obj8;
					TraceRt.WO((obj7), (179862610));
					goto IL_0792;
				case 15:
					battleTurnInfo47 = battleTurnInfo20;
					num33 = TraceRt.WI((num18), (201274788));
					goto IL_07b0;
				case 28:
					battleTurnInfo49 = battleTurnInfo23;
					num34 = TraceRt.WI((num19), (ExprUtility.Add((433731279), (-159676035))));
					goto IL_09ae;
				case 22:
					battleTurnInfo31.performRegID = num24;
					battleTurnInfo48 = this;
					obj16 = null;
					if (TraceRt.On)
					{
						obj6 = obj16;
						battleTurnInfo27 = battleTurnInfo48;
						num = 46;
						continue;
					}
					goto IL_0774;
				case 17:
					battleTurnInfo12.bStart = (byte)num10 != 0;
					battleTurnInfo2 = this;
					num3 = 0;
					if (TraceRt.On)
					{
						num4 = num3;
						battleTurnInfo3 = battleTurnInfo2;
						num = 42;
						continue;
					}
					goto IL_0882;
				case 35:
					battleTurnInfo29.OverridePSkill = (PassiveSkillInstance)obj8;
					battleTurnInfo47 = this;
					num33 = 0;
					if (TraceRt.On)
					{
						num18 = num33;
						battleTurnInfo20 = battleTurnInfo47;
						num = 15;
						continue;
					}
					goto IL_07b0;
				case 13:
					battleTurnInfo30 = battleTurnInfo31;
					num23 = TraceRt.WI((num24), (479632841));
					goto IL_0757;
				case 12:
					battleTurnInfo9.bIgnoreDef = (byte)num8 != 0;
					battleTurnInfo46 = this;
					num32 = 0;
					if (TraceRt.On)
					{
						num30 = num32;
						battleTurnInfo44 = battleTurnInfo46;
						num = 36;
						continue;
					}
					goto IL_08dc;
				case 18:
					battleTurnInfo33 = battleTurnInfo34;
					obj10 = obj11;
					TraceRt.WO((obj10), (233429962));
					goto IL_0828;
				case 21:
					battleTurnInfo18 = battleTurnInfo19;
					num16 = TraceRt.WI((num17), (489174112));
					goto IL_0954;
				case 48:
					battleTurnInfo44.bComboCheck = (byte)num30 != 0;
					battleTurnInfo45 = this;
					num31 = -1;
					if (TraceRt.On)
					{
						num28 = num31;
						battleTurnInfo38 = battleTurnInfo45;
						num = 10;
						continue;
					}
					goto IL_08fa;
				case 1:
					battleTurnInfo43 = battleTurnInfo40;
					obj15 = obj12;
					TraceRt.WO((obj15), (93185902));
					goto IL_07ec;
				case 25:
					battleTurnInfo34.performAtkInfo = (CPerformAction)obj11;
					battleTurnInfo42 = this;
					obj14 = null;
					if (TraceRt.On)
					{
						obj3 = obj14;
						battleTurnInfo10 = battleTurnInfo42;
						num = 5;
						continue;
					}
					goto IL_0846;
				case 41:
					battleTurnInfo11 = battleTurnInfo12;
					num9 = TraceRt.WI((num10), (269126463));
					goto IL_0864;
				case 5:
					battleTurnInfo42 = battleTurnInfo10;
					obj14 = obj3;
					TraceRt.WO((obj14), (395989566));
					goto IL_0846;
				case 23:
					battleTurnInfo40.comboInfo = (CAttackCombo)obj12;
					battleTurnInfo41 = this;
					obj13 = null;
					if (TraceRt.On)
					{
						obj9 = obj13;
						battleTurnInfo32 = battleTurnInfo41;
						num = 2;
						continue;
					}
					goto IL_080a;
				case 24:
					battleTurnInfo38.SpChapterID = num28;
					battleTurnInfo39 = this;
					num29 = 0;
					if (TraceRt.On)
					{
						num26 = num29;
						battleTurnInfo36 = battleTurnInfo39;
						num = 29;
						continue;
					}
					goto IL_0918;
				case 11:
					battleTurnInfo36.TurnType = (ETurnType)num26;
					battleTurnInfo37 = this;
					num27 = 0;
					if (TraceRt.On)
					{
						num15 = num27;
						battleTurnInfo17 = battleTurnInfo37;
						num = 47;
						continue;
					}
					goto IL_0936;
				case 33:
					battleTurnInfo35 = battleTurnInfo26;
					num25 = TraceRt.WI((num22), (522840355));
					goto IL_0972;
				case 38:
					battleTurnInfo32.PerformInfo = (CPerform)obj9;
					battleTurnInfo33 = this;
					obj10 = null;
					if (TraceRt.On)
					{
						obj11 = obj10;
						battleTurnInfo34 = battleTurnInfo33;
						num = 18;
						continue;
					}
					goto IL_0828;
				case 3:
					battleTurnInfo27.PSkill = (PassiveSkillInstance)obj6;
					battleTurnInfo28 = this;
					obj7 = null;
					if (TraceRt.On)
					{
						obj8 = obj7;
						battleTurnInfo29 = battleTurnInfo28;
						num = 30;
						continue;
					}
					goto IL_0792;
				case 16:
					battleTurnInfo26.PerformHitTargetId = num22;
					battleTurnInfo6 = this;
					obj = null;
					if (TraceRt.On)
					{
						obj2 = obj;
						battleTurnInfo7 = battleTurnInfo6;
						num = 49;
						continue;
					}
					goto IL_0990;
				case 0:
					battleTurnInfo23.bContinue = (byte)num19 != 0;
					battleTurnInfo24 = this;
					num20 = 0;
					if (TraceRt.On)
					{
						num21 = num20;
						battleTurnInfo25 = battleTurnInfo24;
						num = 44;
						continue;
					}
					goto IL_09cc;
				case 50:
					battleTurnInfo20.bSkipSkillUseCount = (byte)num18 != 0;
					battleTurnInfo21 = this;
					obj4 = null;
					if (TraceRt.On)
					{
						obj5 = obj4;
						battleTurnInfo22 = battleTurnInfo21;
						num = 14;
						continue;
					}
					goto IL_07ce;
				case 7:
					battleTurnInfo17.bPerformReady = (byte)num15 != 0;
					battleTurnInfo18 = this;
					num16 = 0;
					if (TraceRt.On)
					{
						num17 = num16;
						battleTurnInfo19 = battleTurnInfo18;
						num = 21;
						continue;
					}
					goto IL_0954;
				case 32:
					battleTurnInfo15 = battleTurnInfo16;
					num13 = TraceRt.WI((num14), (ExprUtility.Multiply((-177701333), (724205016))));
					goto IL_09ea;
				case 51:
					battleTurnInfo10.performDefInfo = (CPerformAction)obj3;
					battleTurnInfo11 = this;
					num9 = 0;
					if (TraceRt.On)
					{
						num10 = num9;
						battleTurnInfo12 = battleTurnInfo11;
						num = 41;
						continue;
					}
					goto IL_0864;
				case 45:
					battleTurnInfo8 = battleTurnInfo9;
					num7 = TraceRt.WI((num8), (131569853));
					goto IL_08be;
				case 49:
					battleTurnInfo6 = battleTurnInfo7;
					obj = obj2;
					TraceRt.WO((obj), (166255918));
					goto IL_0990;
				case 37:
					battleTurnInfo4 = battleTurnInfo5;
					num5 = TraceRt.WI((num6), (321667732));
					goto IL_08a0;
				case 42:
					battleTurnInfo2 = battleTurnInfo3;
					num3 = TraceRt.WI((num4), (359422642));
					goto IL_0882;
				case 4:
					{
						battleTurnInfo.bIgnoreConditions = (byte)num2 != 0;
						return;
					}
					IL_073c:
					num12 = num11;
					battleTurnInfo14 = battleTurnInfo13;
					num = 8;
					continue;
					IL_08a0:
					num6 = num5;
					battleTurnInfo5 = battleTurnInfo4;
					num = 39;
					continue;
					IL_0990:
					obj2 = obj;
					battleTurnInfo7 = battleTurnInfo6;
					num = 9;
					continue;
					IL_09cc:
					num21 = num20;
					battleTurnInfo25 = battleTurnInfo24;
					num = 26;
					continue;
					IL_0757:
					num24 = num23;
					battleTurnInfo31 = battleTurnInfo30;
					num = 22;
					continue;
					IL_0864:
					num10 = num9;
					battleTurnInfo12 = battleTurnInfo11;
					num = 17;
					continue;
					IL_0972:
					num22 = num25;
					battleTurnInfo26 = battleTurnInfo35;
					num = 16;
					continue;
					IL_0846:
					obj3 = obj14;
					battleTurnInfo10 = battleTurnInfo42;
					num = 51;
					continue;
					IL_0954:
					num17 = num16;
					battleTurnInfo19 = battleTurnInfo18;
					num = 27;
					continue;
					IL_0828:
					obj11 = obj10;
					battleTurnInfo34 = battleTurnInfo33;
					num = 25;
					continue;
					IL_0918:
					num26 = num29;
					battleTurnInfo36 = battleTurnInfo39;
					num = 11;
					continue;
					IL_0774:
					obj6 = obj16;
					battleTurnInfo27 = battleTurnInfo48;
					num = 3;
					continue;
					IL_0882:
					num4 = num3;
					battleTurnInfo3 = battleTurnInfo2;
					num = 20;
					continue;
					IL_07b0:
					num18 = num33;
					battleTurnInfo20 = battleTurnInfo47;
					num = 50;
					continue;
					IL_0792:
					obj8 = obj7;
					battleTurnInfo29 = battleTurnInfo28;
					num = 35;
					continue;
					IL_080a:
					obj9 = obj13;
					battleTurnInfo32 = battleTurnInfo41;
					num = 38;
					continue;
					IL_08dc:
					num30 = num32;
					battleTurnInfo44 = battleTurnInfo46;
					num = 48;
					continue;
					IL_08fa:
					num28 = num31;
					battleTurnInfo38 = battleTurnInfo45;
					num = 24;
					continue;
					IL_08be:
					num8 = num7;
					battleTurnInfo9 = battleTurnInfo8;
					num = 12;
					continue;
					IL_0a08:
					num2 = num35;
					battleTurnInfo = battleTurnInfo50;
					num = 4;
					continue;
					IL_07ec:
					obj12 = obj15;
					battleTurnInfo40 = battleTurnInfo43;
					num = 23;
					continue;
					IL_07ce:
					obj5 = obj4;
					battleTurnInfo22 = battleTurnInfo21;
					num = 19;
					continue;
					IL_09ae:
					num19 = num34;
					battleTurnInfo23 = battleTurnInfo49;
					num = 0;
					continue;
					IL_0936:
					num15 = num27;
					battleTurnInfo17 = battleTurnInfo37;
					num = 7;
					continue;
					IL_09ea:
					num14 = num13;
					battleTurnInfo16 = battleTurnInfo15;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((1378921395), (1610260675))));
			goto IL_0571;
		}
	}
}
