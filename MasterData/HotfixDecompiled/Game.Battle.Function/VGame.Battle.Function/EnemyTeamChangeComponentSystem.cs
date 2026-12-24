namespace VGame.Battle.Function
{
	[FriendOf(typeof(EnemyTeamChangeComponent))]
	public static class EnemyTeamChangeComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_EnemyTeamChangeComponent_AwakeSystem : AwakeSystem<EnemyTeamChangeComponent>
		{
			protected override void Awake(EnemyTeamChangeComponent self)
			{
				EnemyTeamChangeComponentSystem.Awake((EnemyTeamChangeComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_EnemyTeamChangeComponent_DestroySystem : DestroySystem<EnemyTeamChangeComponent>
		{
			protected override void Destroy(EnemyTeamChangeComponent self)
			{
				EnemyTeamChangeComponentSystem.Destroy((EnemyTeamChangeComponent)(self));
			}
		}

		private const int FirstDecisionRound = 2;

		private const int LastDecisionRound = 3;

		private const int MaxMemberPosition = 3;

		[EntitySystem]
		private static void Awake(this EnemyTeamChangeComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_00bd;
			IL_00bd:
			num = 1;
			goto IL_000b;
			IL_000b:
			object obj = default;
			EnemyTeamChangeComponent enemyTeamChangeComponent2 = default;
			EnemyTeamChangeComponent enemyTeamChangeComponent = default;
			int num2 = default;
			EnemyTeamChangeComponent enemyTeamChangeComponent4 = default;
			int num4 = default;
			while (true)
			{
				EnemyTeamChangeComponent enemyTeamChangeComponent5;
				object obj2;
				EnemyTeamChangeComponent enemyTeamChangeComponent6;
				int num5;
				EnemyTeamChangeComponent enemyTeamChangeComponent3;
				int num3;
				switch (num)
				{
				case 1:
					enemyTeamChangeComponent5 = self;
					obj2 = "";
					if (TraceRt.On)
					{
						obj = obj2;
						enemyTeamChangeComponent2 = enemyTeamChangeComponent5;
						num = 5;
						continue;
					}
					goto IL_0114;
				case 4:
					enemyTeamChangeComponent6 = enemyTeamChangeComponent;
					num5 = TraceRt.WI((num2), (492583820));
					goto IL_014c;
				case 0:
					enemyTeamChangeComponent3 = enemyTeamChangeComponent4;
					num3 = TraceRt.WI((num4), (516439728));
					goto IL_012f;
				case 6:
					enemyTeamChangeComponent4.ChallengeTeamId = num4;
					enemyTeamChangeComponent6 = self;
					num5 = -1;
					if (TraceRt.On)
					{
						num2 = num5;
						enemyTeamChangeComponent = enemyTeamChangeComponent6;
						num = 4;
						continue;
					}
					goto IL_014c;
				case 5:
					enemyTeamChangeComponent5 = enemyTeamChangeComponent2;
					obj2 = obj;
					TraceRt.WO((obj2), (515799095));
					goto IL_0114;
				case 3:
					enemyTeamChangeComponent2.PresetTeamFileName = (string)obj;
					enemyTeamChangeComponent3 = self;
					num3 = 0;
					if (TraceRt.On)
					{
						num4 = num3;
						enemyTeamChangeComponent4 = enemyTeamChangeComponent3;
						num = 0;
						continue;
					}
					goto IL_012f;
				case 7:
					{
						enemyTeamChangeComponent.AppliedForRound = num2;
						return;
					}
					IL_0114:
					obj = obj2;
					enemyTeamChangeComponent2 = enemyTeamChangeComponent5;
					num = 3;
					continue;
					IL_012f:
					num4 = num3;
					enemyTeamChangeComponent4 = enemyTeamChangeComponent3;
					num = 6;
					continue;
					IL_014c:
					num2 = num5;
					enemyTeamChangeComponent = enemyTeamChangeComponent6;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-547930915), (-946667177))));
			goto IL_00bd;
		}

		[EntitySystem]
		private static void Destroy(this EnemyTeamChangeComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0033;
			IL_0033:
			num = 5;
			goto IL_0008;
			IL_0008:
			EnemyTeamChangeComponent enemyTeamChangeComponent5 = default;
			object obj2 = default;
			int num4 = default;
			EnemyTeamChangeComponent enemyTeamChangeComponent3 = default;
			int num2 = default;
			EnemyTeamChangeComponent enemyTeamChangeComponent = default;
			while (true)
			{
				EnemyTeamChangeComponent enemyTeamChangeComponent2;
				int num3;
				EnemyTeamChangeComponent enemyTeamChangeComponent6;
				int num5;
				EnemyTeamChangeComponent enemyTeamChangeComponent4;
				object obj;
				switch (num)
				{
				case 1:
					enemyTeamChangeComponent5.PresetTeamFileName = (string)obj2;
					enemyTeamChangeComponent2 = self;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num4 = num3;
						enemyTeamChangeComponent3 = enemyTeamChangeComponent2;
						num = 4;
						continue;
					}
					goto IL_0135;
				case 6:
					enemyTeamChangeComponent3.ChallengeTeamId = num4;
					enemyTeamChangeComponent6 = self;
					num5 = -1;
					if (TraceRt.On)
					{
						num2 = num5;
						enemyTeamChangeComponent = enemyTeamChangeComponent6;
						num = 0;
						continue;
					}
					goto IL_0152;
				case 0:
					enemyTeamChangeComponent6 = enemyTeamChangeComponent;
					num5 = TraceRt.WI((num2), (99038730));
					goto IL_0152;
				case 5:
					enemyTeamChangeComponent4 = self;
					obj = "";
					if (TraceRt.On)
					{
						obj2 = obj;
						enemyTeamChangeComponent5 = enemyTeamChangeComponent4;
						num = 7;
						continue;
					}
					goto IL_011a;
				case 7:
					enemyTeamChangeComponent4 = enemyTeamChangeComponent5;
					obj = obj2;
					TraceRt.WO((obj), (ExprUtility.Add((773195994), (-341573353))));
					goto IL_011a;
				case 4:
					enemyTeamChangeComponent2 = enemyTeamChangeComponent3;
					num3 = TraceRt.WI((num4), (184063330));
					goto IL_0135;
				case 3:
					{
						enemyTeamChangeComponent.AppliedForRound = num2;
						return;
					}
					IL_011a:
					obj2 = obj;
					enemyTeamChangeComponent5 = enemyTeamChangeComponent4;
					num = 1;
					continue;
					IL_0135:
					num4 = num3;
					enemyTeamChangeComponent3 = enemyTeamChangeComponent2;
					num = 6;
					continue;
					IL_0152:
					num2 = num5;
					enemyTeamChangeComponent = enemyTeamChangeComponent6;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((240933721));
			goto IL_0033;
		}

		public static void Setup(this EnemyTeamChangeComponent self, string presetFileName, int challengeTeamId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_00a7;
			IL_00a7:
			num = 6;
			goto IL_0008;
			IL_0008:
			EnemyTeamChangeComponent enemyTeamChangeComponent = default;
			int num2 = default;
			object obj2 = default;
			EnemyTeamChangeComponent enemyTeamChangeComponent3 = default;
			EnemyTeamChangeComponent enemyTeamChangeComponent4 = default;
			object obj3 = default;
			while (true)
			{
				EnemyTeamChangeComponent enemyTeamChangeComponent5;
				int num3;
				EnemyTeamChangeComponent enemyTeamChangeComponent6;
				string text;
				EnemyTeamChangeComponent enemyTeamChangeComponent2;
				object obj;
				switch (num)
				{
				case 8:
					enemyTeamChangeComponent5 = enemyTeamChangeComponent;
					num3 = TraceRt.WI((num2), (363021877));
					goto IL_0130;
				case 4:
					enemyTeamChangeComponent6 = self;
					text = presetFileName;
					if (text == null)
					{
						obj2 = text;
						enemyTeamChangeComponent3 = enemyTeamChangeComponent6;
						num = 7;
						continue;
					}
					goto IL_00f8;
				case 2:
					enemyTeamChangeComponent4.PresetTeamFileName = (string)obj3;
					enemyTeamChangeComponent5 = self;
					num3 = challengeTeamId;
					if (TraceRt.On)
					{
						num2 = num3;
						enemyTeamChangeComponent = enemyTeamChangeComponent5;
						num = 8;
						continue;
					}
					goto IL_0130;
				case 1:
					enemyTeamChangeComponent2 = enemyTeamChangeComponent4;
					obj = obj3;
					TraceRt.WO((obj), (226485904));
					goto IL_0113;
				case 7:
					enemyTeamChangeComponent6 = enemyTeamChangeComponent3;
					text = "";
					goto IL_00f8;
				case 6:
					if (self != null)
					{
						num = 4;
						continue;
					}
					return;
				case 3:
					enemyTeamChangeComponent2 = enemyTeamChangeComponent3;
					obj = obj2;
					if (TraceRt.On)
					{
						obj3 = obj;
						enemyTeamChangeComponent4 = enemyTeamChangeComponent2;
						num = 1;
						continue;
					}
					goto IL_0113;
				case 5:
					{
						enemyTeamChangeComponent.ChallengeTeamId = num2;
						return;
					}
					IL_0130:
					num2 = num3;
					enemyTeamChangeComponent = enemyTeamChangeComponent5;
					num = 5;
					continue;
					IL_00f8:
					obj2 = text;
					enemyTeamChangeComponent3 = enemyTeamChangeComponent6;
					num = 3;
					continue;
					IL_0113:
					obj3 = obj;
					enemyTeamChangeComponent4 = enemyTeamChangeComponent2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E1((53132263), (challengeTeamId));
			goto IL_00a7;
		}

		public static void ResetApplied(this EnemyTeamChangeComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0088;
			IL_0088:
			num = 2;
			goto IL_000b;
			IL_000b:
			EnemyTeamChangeComponent enemyTeamChangeComponent2 = default;
			int num3 = default;
			while (true)
			{
				EnemyTeamChangeComponent enemyTeamChangeComponent;
				int num2;
				switch (num)
				{
				case 2:
					if (self != null)
					{
						num = 4;
						continue;
					}
					return;
				case 1:
					enemyTeamChangeComponent2.AppliedForRound = num3;
					return;
				case 4:
					enemyTeamChangeComponent = self;
					num2 = -1;
					if (TraceRt.On)
					{
						num3 = num2;
						enemyTeamChangeComponent2 = enemyTeamChangeComponent;
						num = 0;
						continue;
					}
					goto IL_00a9;
				case 0:
					{
						enemyTeamChangeComponent = enemyTeamChangeComponent2;
						num2 = TraceRt.WI((num3), (458428828));
						goto IL_00a9;
					}
					IL_00a9:
					num3 = num2;
					enemyTeamChangeComponent2 = enemyTeamChangeComponent;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((92325937));
			goto IL_0088;
		}

		public static bool IsApplied(this EnemyTeamChangeComponent self, int round)
		{
			return ((self == null) ? 0 : 1) switch
			{
				0 => (byte)(0) != 0, 
				_ => self.AppliedForRound == round, 
			};
		}

		public static bool IsEnemySide(this EnemyTeamChangeComponent self, BattleStateComponent battleState)
		{
			int num;
			if (self != null)
			{
				num = 0;
				goto IL_0008;
			}
			object obj = null;
			goto IL_014a;
			IL_0008:
			int num2 = default;
			TeamEntity teamEntity = default;
			object obj2 = default;
			List<(int, bool, TeamSaveData, TeamExtraBuildData)> list = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num2 += 1;
					goto IL_00bc;
				case 4:
					teamEntity = (TeamEntity)obj2;
					if (teamEntity != null && battleState != null)
					{
						num = 5;
						continue;
					}
					goto IL_011e;
				case 8:
					num = ((list[num2].Item1 == ((TeamEntity)(teamEntity)).TeamId) ? 6 : 9);
					continue;
				case 5:
					if (!((TeamEntity)(teamEntity)).IsHumanTeam())
					{
						num = 7;
						continue;
					}
					goto IL_011e;
				case 6:
					return list[num2].Item2;
				case 7:
					list = ((BattleStateComponent)(battleState)).TeamDatas;
					num2 = 0;
					goto IL_00bc;
				case 3:
					num = ((num2 < list.Count) ? 8 : 1);
					continue;
				case 2:
					return (byte)(0) != 0;
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_011e:
					num = 2;
					continue;
					IL_00bc:
					num = 3;
					continue;
				}
				break;
			}
			obj = ((Entity)(self)).GetParent<TeamEntity>();
			goto IL_014a;
			IL_014a:
			obj2 = obj;
			num = 4;
			goto IL_0008;
		}

		public static void Apply(this EnemyTeamChangeComponent self, int round)
		{
			int num;
			if (TraceRt.On)
			{
				num = 14;
				goto IL_000b;
			}
			goto IL_0248;
			IL_0248:
			num = 9;
			goto IL_000b;
			IL_000b:
			BattleStateComponent battleStateComponent = default;
			BattleScriptComponent battleScriptComponent = default;
			object obj2 = default;
			TeamEntity teamEntity = default;
			EnemyTeamChangeComponent enemyTeamChangeComponent3 = default;
			int num4 = default;
			Entity entity2 = default;
			EnemyTeamChangeComponent enemyTeamChangeComponent = default;
			int num2 = default;
			while (true)
			{
				EnemyTeamChangeComponent enemyTeamChangeComponent4;
				int num5;
				object obj;
				EnemyTeamChangeComponent enemyTeamChangeComponent2;
				int num3;
				switch (num)
				{
				case 12:
					if (((BattleStateComponent)(battleStateComponent)).IsPvp())
					{
						return;
					}
					num = 19;
					continue;
				case 13:
					battleScriptComponent = (BattleScriptComponent)obj2;
					if (teamEntity == null || battleScriptComponent == null)
					{
						return;
					}
					num = 10;
					continue;
				case 0:
					if (((Tables)(CfgManager.tables)).TBEnemyTeamChangeConf == null)
					{
						return;
					}
					num = 18;
					continue;
				case 20:
					enemyTeamChangeComponent4 = enemyTeamChangeComponent3;
					num5 = TraceRt.WI((num4), (ExprUtility.Xor((1528437484), (1399274815))));
					goto IL_02ba;
				case 19:
					if (!((EnemyTeamChangeComponent)(self)).IsEnemySide((BattleStateComponent)(battleStateComponent)))
					{
						return;
					}
					num = 0;
					continue;
				case 2:
					if (round > 3)
					{
						return;
					}
					num = 16;
					continue;
				case 15:
					if (self.AppliedForRound == round)
					{
						return;
					}
					num = 1;
					continue;
				case 10:
					battleStateComponent = ((BattleScriptComponent)(battleScriptComponent)).GetBattleStateComp();
					if (battleStateComponent != null)
					{
						num = 12;
						continue;
					}
					return;
				case 8:
					enemyTeamChangeComponent3.AppliedForRound = num4;
					goto IL_00be;
				case 7:
					if (round >= 2)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					teamEntity = ((Entity)(self)).GetParent<TeamEntity>();
					if (teamEntity != null)
					{
						num = 6;
						continue;
					}
					obj = null;
					goto IL_02e3;
				case 17:
					enemyTeamChangeComponent4 = self;
					num5 = -1;
					if (TraceRt.On)
					{
						num4 = num5;
						enemyTeamChangeComponent3 = enemyTeamChangeComponent4;
						num = 20;
						continue;
					}
					goto IL_02ba;
				case 3:
					obj = null;
					goto IL_02e3;
				case 4:
					obj = ((Entity)(entity2)).GetComponent<BattleScriptComponent>();
					goto IL_02e3;
				case 16:
					if (round < self.AppliedForRound)
					{
						num = 17;
						continue;
					}
					goto IL_00be;
				case 5:
					enemyTeamChangeComponent2 = enemyTeamChangeComponent;
					num3 = TraceRt.WI((num2), (268406039));
					goto IL_02ff;
				case 6:
				{
					Entity entity = ((Entity)(teamEntity)).Domain;
					if (entity == null)
					{
						entity2 = entity;
						num = 3;
					}
					else
					{
						entity2 = entity;
						num = 4;
					}
					continue;
				}
				case 18:
					EnemyTeamChangeComponentSystem.ApplyTeamChange((EnemyTeamChangeComponent)(self), (BattleScriptComponent)(battleScriptComponent), (TeamEntity)(teamEntity), (round));
					enemyTeamChangeComponent2 = self;
					num3 = round;
					if (TraceRt.On)
					{
						num2 = num3;
						enemyTeamChangeComponent = enemyTeamChangeComponent2;
						num = 5;
						continue;
					}
					goto IL_02ff;
				case 9:
					if (self != null)
					{
						num = 7;
						continue;
					}
					return;
				case 11:
					{
						enemyTeamChangeComponent.AppliedForRound = num2;
						return;
					}
					IL_02ba:
					num4 = num5;
					enemyTeamChangeComponent3 = enemyTeamChangeComponent4;
					num = 8;
					continue;
					IL_02ff:
					num2 = num3;
					enemyTeamChangeComponent = enemyTeamChangeComponent2;
					num = 11;
					continue;
					IL_02e3:
					obj2 = obj;
					num = 13;
					continue;
					IL_00be:
					num = 15;
					continue;
				}
				break;
			}
			TraceRt.E1((117919646), (round));
			goto IL_0248;
		}

		private static void ApplyTeamChange(EnemyTeamChangeComponent self, BattleScriptComponent battle, TeamEntity team, int round)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000c;
			}
			goto IL_0278;
			IL_0278:
			num = 14;
			goto IL_000c;
			IL_000c:
			int num5 = default;
			int num3 = default;
			CEnemyTeamRoundConf cEnemyTeamRoundConf = default;
			CEnemyTeamChangeConf cEnemyTeamChangeConf = default;
			int num4 = default;
			CEnemyTeamTacticConf cEnemyTeamTacticConf = default;
			object obj2 = default;
			Unit unit2 = default;
			int num7 = default;
			int num2 = default;
			while (true)
			{
				int num6;
				object obj;
				switch (num)
				{
				case 0:
					if (((TeamEntity)(team)).TeamMember.Count == 0)
					{
						return;
					}
					num = 7;
					continue;
				case 1:
					num5 = Math.Min(3, ((TeamEntity)(team)).TeamMember.Count);
					num3 = 1;
					goto IL_02e6;
				case 4:
					cEnemyTeamRoundConf = EnemyTeamChangeComponentSystem.GetRoundConf((CEnemyTeamPositionConf)(EnemyTeamChangeComponentSystem.FindPosition((CEnemyTeamChangeConf)(cEnemyTeamChangeConf), (num3))), (round));
					if (cEnemyTeamRoundConf != null)
					{
						num = 17;
						continue;
					}
					goto IL_0060;
				case 2:
					num6 = ((Unit)(((TeamEntity)(team)).TeamMember[num4])).TeamCode;
					goto IL_0384;
				case 6:
					EnemyTeamChangeComponentSystem.ApplyTacticChange((BattleScriptComponent)(battle), (TeamEntity)(team), (round), (CEnemyTeamTacticConf)(cEnemyTeamTacticConf));
					return;
				case 13:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_02e6;
				case 10:
					cEnemyTeamChangeConf = (CEnemyTeamChangeConf)obj2;
					if (cEnemyTeamChangeConf == null)
					{
						return;
					}
					num = 1;
					continue;
				case 16:
					num6 = ((Unit)(unit2)).TeamCode;
					goto IL_0384;
				case 15:
				{
					int num8 = num7;
					((TeamEntity)(team)).ChangeUnitToIdx((num4), (ExprUtility.Subtract((num3), (ExprUtility.Xor((-2097817526), (-2097817525))))), (num8));
					goto IL_0060;
				}
				case 12:
					if (num4 != ExprUtility.Subtract((num3), (ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
						num = 11;
						continue;
					}
					goto IL_0060;
				case 5:
					obj = ((TBEnemyTeamChangeConf)(((Tables)(CfgManager.tables)).TBEnemyTeamChangeConf)).GetOrDefault((num2));
					goto IL_035a;
				case 8:
					cEnemyTeamTacticConf = EnemyTeamChangeComponentSystem.GetTacticConf((CEnemyTeamChangeConf)(cEnemyTeamChangeConf), (round));
					if (cEnemyTeamTacticConf != null)
					{
						num = 6;
						continue;
					}
					return;
				case 11:
				{
					Unit unit = ((TeamEntity)(team)).GetCurMainMember();
					if (unit == null)
					{
						unit2 = unit;
						num = 2;
					}
					else
					{
						unit2 = unit;
						num = 16;
					}
					continue;
				}
				case 3:
					num = ((num3 <= num5) ? 4 : 8);
					continue;
				case 17:
				{
					List<int> list = EnemyTeamChangeComponentSystem.SelectWeightedValues((BattleScriptComponent)(battle), (List<int>)(((CEnemyTeamRoundConf)(cEnemyTeamRoundConf)).Condition), (List<int>)(((CEnemyTeamRoundConf)(cEnemyTeamRoundConf)).Weight), (((CEnemyTeamRoundConf)(cEnemyTeamRoundConf)).ConditionCount));
					num4 = EnemyTeamChangeComponentSystem.FindFirstMatchingMemberIndex((TeamEntity)(team), (List<int>)(list), (num3 - (1)));
					if (num4 >= 0)
					{
						num = 12;
						continue;
					}
					goto IL_0060;
				}
				case 14:
					if (((TeamEntity)(team)).TeamMember != null)
					{
						num = 0;
						continue;
					}
					return;
				case 7:
					{
						num2 = ((EnemyTeamChangeComponent)(self)).ResolveChallengeTeamId();
						if (num2 > 0)
						{
							num = 5;
							continue;
						}
						obj = null;
						goto IL_035a;
					}
					IL_02e6:
					num = 3;
					continue;
					IL_0384:
					num7 = num6;
					num = 15;
					continue;
					IL_0060:
					num = 13;
					continue;
					IL_035a:
					obj2 = obj;
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E1((499078705), (round));
			goto IL_0278;
		}

		public static int ResolveChallengeTeamId(this EnemyTeamChangeComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_0008;
			}
			goto IL_005d;
			IL_005d:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			TBChallengeTeamConf tBChallengeTeamConf2 = default;
			CChallengeTeamConf cChallengeTeamConf = default;
			List<CChallengeTeamConf> list = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 6:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_01ad;
				case 12:
					obj2 = ((TBChallengeTeamConf)(tBChallengeTeamConf2)).DataList;
					goto IL_01dd;
				case 10:
					if (((CPresetTeamConf)(cChallengeTeamConf)).BoardFile == self.PresetTeamFileName)
					{
						num = 3;
						continue;
					}
					goto IL_0151;
				case 0:
					num = ((self == null) ? 9 : 5);
					continue;
				case 4:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01ad;
				case 9:
					return 0;
				case 5:
					if (!string.IsNullOrEmpty(self.PresetTeamFileName))
					{
						num = 1;
						continue;
					}
					goto IL_0107;
				case 14:
					if (num2 < list.Count)
					{
						num = 13;
						continue;
					}
					goto IL_0107;
				case 13:
					cChallengeTeamConf = list[num2];
					if (cChallengeTeamConf != null)
					{
						num = 10;
						continue;
					}
					goto IL_0151;
				case 3:
					return ((CPresetTeamConf)(cChallengeTeamConf)).Id;
				case 7:
					obj2 = null;
					goto IL_01dd;
				case 1:
				{
					TBChallengeTeamConf tBChallengeTeamConf = ((Tables)(CfgManager.tables)).TBChallengeTeamConf;
					if (tBChallengeTeamConf == null)
					{
						tBChallengeTeamConf2 = tBChallengeTeamConf;
						num = 7;
					}
					else
					{
						tBChallengeTeamConf2 = tBChallengeTeamConf;
						num = 12;
					}
					continue;
				}
				case 2:
					list = (List<CChallengeTeamConf>)obj;
					if (list != null)
					{
						num = 4;
						continue;
					}
					goto IL_0107;
				case 11:
					{
						return self.ChallengeTeamId;
					}
					IL_01dd:
					obj = obj2;
					num = 2;
					continue;
					IL_01ad:
					num = 14;
					continue;
					IL_0151:
					num = 6;
					continue;
					IL_0107:
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E0((506591660));
			goto IL_005d;
		}

		private static CEnemyTeamPositionConf FindPosition(CEnemyTeamChangeConf rule, int position)
		{
			int num;
			if (rule != null)
			{
				num = 0;
				goto IL_000b;
			}
			object obj = null;
			goto IL_00ed;
			IL_000b:
			CEnemyTeamPositionConf cEnemyTeamPositionConf = default;
			List<CEnemyTeamPositionConf> list = default;
			int num2 = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					cEnemyTeamPositionConf = list[num2];
					if (cEnemyTeamPositionConf != null)
					{
						num = 5;
						continue;
					}
					goto IL_00cc;
				case 5:
					if (((CEnemyTeamPositionConf)(cEnemyTeamPositionConf)).Position == position)
					{
						return cEnemyTeamPositionConf;
					}
					goto IL_00cc;
				case 1:
					if (num2 < list.Count)
					{
						num = 4;
						continue;
					}
					return null;
				case 2:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_009c;
				case 6:
					num2 = 0;
					goto IL_009c;
				case 3:
					{
						list = (List<CEnemyTeamPositionConf>)obj2;
						if (list != null)
						{
							num = 6;
							continue;
						}
						return null;
					}
					IL_009c:
					num = 1;
					continue;
					IL_00cc:
					num = 2;
					continue;
				}
				break;
			}
			obj = ((CEnemyTeamChangeConf)(rule)).Positions;
			goto IL_00ed;
			IL_00ed:
			obj2 = obj;
			num = 3;
			goto IL_000b;
		}

		private static CEnemyTeamRoundConf GetRoundConf(CEnemyTeamPositionConf positionConf, int round)
		{
			if (positionConf == null)
			{
				return null;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((CEnemyTeamPositionConf)(positionConf)).Round2 != null)
					{
						num = 4;
						continue;
					}
					goto IL_008d;
				case 2:
					if (((CEnemyTeamPositionConf)(positionConf)).Round3 != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					if (((CEnemyTeamRoundConf)(((CEnemyTeamPositionConf)(positionConf)).Round3)).Round == round)
					{
						num = 3;
						continue;
					}
					break;
				case 4:
					if (((CEnemyTeamRoundConf)(((CEnemyTeamPositionConf)(positionConf)).Round2)).Round == round)
					{
						num = 5;
						continue;
					}
					goto IL_008d;
				case 5:
					return ((CEnemyTeamPositionConf)(positionConf)).Round2;
				case 3:
					{
						return ((CEnemyTeamPositionConf)(positionConf)).Round3;
					}
					IL_008d:
					num = 2;
					continue;
				}
				break;
			}
			return null;
		}

		private static CEnemyTeamTacticConf GetTacticConf(CEnemyTeamChangeConf rule, int round)
		{
			if (rule == null)
			{
				return null;
			}
			int num = 6;
			CEnemyTeamTacticConf cEnemyTeamTacticConf = default;
			CEnemyTeamTacticConf cEnemyTeamTacticConf3 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				CEnemyTeamTacticConf cEnemyTeamTacticConf2;
				switch (num)
				{
				case 1:
					if (((CEnemyTeamTacticConf)(cEnemyTeamTacticConf)).TacticCondition.Count == 0)
					{
						goto IL_00ae;
					}
					return cEnemyTeamTacticConf;
				case 3:
					cEnemyTeamTacticConf = cEnemyTeamTacticConf3;
					if (cEnemyTeamTacticConf == null)
					{
						obj2 = null;
						goto IL_00cc;
					}
					num = 4;
					break;
				case 4:
					obj2 = ((CEnemyTeamTacticConf)(cEnemyTeamTacticConf)).TacticCondition;
					goto IL_00cc;
				case 5:
					cEnemyTeamTacticConf2 = ((CEnemyTeamChangeConf)(rule)).Tactic3;
					goto IL_00c0;
				case 2:
					cEnemyTeamTacticConf2 = ((CEnemyTeamChangeConf)(rule)).Tactic2;
					goto IL_00c0;
				default:
					num = ((round == 3) ? 5 : 2);
					break;
				case 0:
					{
						if (obj != null)
						{
							num = 1;
							break;
						}
						goto IL_00ae;
					}
					IL_00cc:
					obj = obj2;
					num = 0;
					break;
					IL_00ae:
					return null;
					IL_00c0:
					cEnemyTeamTacticConf3 = cEnemyTeamTacticConf2;
					num = 3;
					break;
				}
			}
		}

		private static int FindFirstMatchingMemberIndex(TeamEntity team, List<int> conditionIds, int startIndex)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0110;
			IL_0110:
			num = 7;
			goto IL_000b;
			IL_000b:
			int num3 = default;
			Unit unit = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0136;
				case 8:
					unit = ((TeamEntity)(team)).TeamMember[num3];
					if (unit != null)
					{
						num = 2;
						continue;
					}
					goto IL_0063;
				case 1:
					if (EnemyTeamChangeComponentSystem.CheckCondition((Unit)(unit), (conditionIds[num2])))
					{
						return num3;
					}
					num = 5;
					continue;
				case 6:
					if (num2 >= conditionIds.Count)
					{
						goto IL_0063;
					}
					num = 1;
					continue;
				case 10:
					if (num3 < ((TeamEntity)(team)).TeamMember.Count)
					{
						num = 8;
						continue;
					}
					return -1;
				case 4:
					num3 = startIndex;
					goto IL_0136;
				case 9:
					if (conditionIds.Count != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0141;
				case 2:
					num2 = 0;
					goto IL_0159;
				case 7:
					if (conditionIds != null)
					{
						num = 9;
						continue;
					}
					goto IL_0141;
				case 5:
					{
						num2 = ExprUtility.Add((num2), (1));
						goto IL_0159;
					}
					IL_0159:
					num = 6;
					continue;
					IL_0141:
					return -1;
					IL_0063:
					num = 3;
					continue;
					IL_0136:
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E1((81689623), (startIndex));
			goto IL_0110;
		}

		private static void ApplyTacticChange(BattleScriptComponent battle, TeamEntity team, int round, CEnemyTeamTacticConf rule)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_01c2;
			IL_01c2:
			num = 25;
			goto IL_000c;
			IL_000c:
			int num2 = default;
			List<TacticInfo> list8 = default;
			int num9 = default;
			TacticInfo tacticInfo5 = default;
			int num6 = default;
			List<int> list6 = default;
			List<TacticInfo> list3 = default;
			int num3 = default;
			TacticInfo tacticInfo = default;
			List<TacticInfo> list12 = default;
			int num13 = default;
			TacticInfo tacticInfo10 = default;
			List<TacticInfo> list = default;
			int num8 = default;
			TacticInfo tacticInfo3 = default;
			TacticInfo tacticInfo8 = default;
			List<TacticInfo> list2 = default;
			TacticInfo tacticInfo7 = default;
			int num11 = default;
			List<TacticInfo> list10 = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			Evt_FreashTactic evt_FreashTactic = default;
			ref Evt_FreashTactic reference2 = default;
			EventDispatcherComponent eventDispatcherComponent5 = default;
			int count = default;
			List<int> list5 = default;
			int num5 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			ref Evt_FreashTactic reference = default;
			int teamId = default;
			while (true)
			{
				List<TacticInfo> list7;
				int num7;
				TacticInfo tacticInfo4;
				List<TacticInfo> list4;
				int num4;
				TacticInfo tacticInfo2;
				List<TacticInfo> list11;
				int num12;
				TacticInfo tacticInfo9;
				List<TacticInfo> list9;
				int num10;
				TacticInfo tacticInfo6;
				EventDispatcherComponent eventDispatcherComponent7;
				ref Evt_FreashTactic reference3;
				int num14;
				switch (num)
				{
				case 15:
					if (num2 >= 0)
					{
						num = 19;
						continue;
					}
					return;
				case 0:
					list7 = list8;
					num7 = num9;
					tacticInfo4 = tacticInfo5;
					TraceRt.WS((179169796));
					goto IL_0469;
				case 3:
					num6 = EnemyTeamChangeComponentSystem.SelectWeightedIndex((BattleScriptComponent)(battle), (List<int>)(list6));
					if (num6 < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 28;
					continue;
				case 20:
					return;
				case 16:
					list4 = list3;
					num4 = num3;
					tacticInfo2 = tacticInfo;
					TraceRt.WS((141379654));
					goto IL_048d;
				case 6:
					list11 = list12;
					num12 = num13;
					tacticInfo9 = tacticInfo10;
					TraceRt.WS((423443688));
					goto IL_04d5;
				case 1:
					list8[num9] = tacticInfo5;
					list4 = list;
					num4 = num8;
					tacticInfo2 = tacticInfo3;
					if (TraceRt.On)
					{
						tacticInfo = tacticInfo2;
						num3 = num4;
						list3 = list4;
						num = 16;
						continue;
					}
					goto IL_048d;
				case 23:
					tacticInfo8 = list[num2];
					list9 = list;
					num10 = num2;
					tacticInfo6 = list2[ExprUtility.Multiply((-1691519837), (0))];
					if (TraceRt.On)
					{
						tacticInfo7 = tacticInfo6;
						num11 = num10;
						list10 = list9;
						num = 8;
						continue;
					}
					goto IL_04b1;
				case 8:
					list9 = list10;
					num10 = num11;
					tacticInfo6 = tacticInfo7;
					TraceRt.WS((363876853));
					goto IL_04b1;
				case 17:
				{
					EventDispatcherComponent eventDispatcherComponent3 = eventDispatcherComponent4;
					evt_FreashTactic = new Evt_FreashTactic
					{
						team = team
					};
					if (team == null)
					{
						reference2 = ref evt_FreashTactic;
						eventDispatcherComponent5 = eventDispatcherComponent3;
						num = 12;
					}
					else
					{
						reference2 = ref evt_FreashTactic;
						eventDispatcherComponent5 = eventDispatcherComponent3;
						num = 11;
					}
					continue;
				}
				case 19:
					if (num2 < list.Count)
					{
						num = 22;
						continue;
					}
					return;
				case 11:
					eventDispatcherComponent7 = eventDispatcherComponent5;
					reference3 = ref reference2;
					num14 = ((TeamEntity)(team)).TeamId;
					goto IL_0523;
				case 21:
					EnemyTeamChangeComponentSystem.AddTacticCandidate((TeamEntity)(team), (CEnemyTeamTacticConf)(rule), (count), (List<int>)(list5), (List<int>)(list6));
					goto IL_01e6;
				case 12:
					eventDispatcherComponent7 = eventDispatcherComponent5;
					reference3 = ref reference2;
					num14 = 0;
					goto IL_0523;
				case 27:
					list12[num13] = tacticInfo10;
					goto IL_01ce;
				case 13:
					list5 = new List<int>();
					list6 = new List<int>();
					count = list.Count;
					num5 = num2;
					goto IL_0365;
				case 2:
					list10[num11] = tacticInfo7;
					list11 = list2;
					num12 = 0;
					tacticInfo9 = tacticInfo8;
					if (TraceRt.On)
					{
						tacticInfo10 = tacticInfo9;
						num13 = num12;
						list12 = list11;
						num = 6;
						continue;
					}
					goto IL_04d5;
				case 10:
					num = ((num8 < count) ? 18 : 23);
					continue;
				case 26:
				{
					EventDispatcherComponent eventDispatcherComponent6 = ((BattleScriptComponent)(battle)).GetBattleDispatcher();
					if (eventDispatcherComponent6 == null)
					{
						eventDispatcherComponent4 = eventDispatcherComponent6;
						num = 20;
					}
					else
					{
						eventDispatcherComponent4 = eventDispatcherComponent6;
						num = 17;
					}
					continue;
				}
				case 22:
					if (((CEnemyTeamTacticConf)(rule)).TacticCondition == null)
					{
						return;
					}
					num = 13;
					continue;
				case 14:
					list3[num3] = tacticInfo;
					goto IL_01ce;
				case 5:
					if (list2.Count > 0)
					{
						num = 21;
						continue;
					}
					goto IL_01e6;
				case 28:
					num8 = list5[num6];
					if (num8 == num2)
					{
						return;
					}
					num = 10;
					continue;
				case 18:
					tacticInfo3 = list[num2];
					list7 = list;
					num7 = num2;
					tacticInfo4 = list[num8];
					if (TraceRt.On)
					{
						tacticInfo5 = tacticInfo4;
						num9 = num7;
						list8 = list7;
						num = 0;
						continue;
					}
					goto IL_0469;
				case 9:
					num = ((num5 >= count) ? 5 : 7);
					continue;
				case 7:
					EnemyTeamChangeComponentSystem.AddTacticCandidate((TeamEntity)(team), (CEnemyTeamTacticConf)(rule), (num5), (List<int>)(list5), (List<int>)(list6));
					num5 = ExprUtility.Add((num5), (1));
					goto IL_0365;
				case 25:
					num2 = round - ExprUtility.Xor((-2097817526), (-2097817525));
					list = ((TeamEntity)(team)).GetTacticList();
					list2 = ((TeamEntity)(team)).GetBackUpTacticList();
					if (list != null && list2 != null)
					{
						num = 15;
						continue;
					}
					return;
				case 24:
					{
						EventDispatcherComponent eventDispatcherComponent = eventDispatcherComponent2;
						reference.TeamId = teamId;
						((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((evt_FreashTactic));
						return;
					}
					IL_048d:
					tacticInfo = tacticInfo2;
					num3 = num4;
					list3 = list4;
					num = 14;
					continue;
					IL_04b1:
					tacticInfo7 = tacticInfo6;
					num11 = num10;
					list10 = list9;
					num = 2;
					continue;
					IL_0469:
					tacticInfo5 = tacticInfo4;
					num9 = num7;
					list8 = list7;
					num = 1;
					continue;
					IL_04d5:
					tacticInfo10 = tacticInfo9;
					num13 = num12;
					list12 = list11;
					num = 27;
					continue;
					IL_0365:
					num = 9;
					continue;
					IL_01ce:
					num = 26;
					continue;
					IL_01e6:
					num = 3;
					continue;
					IL_0523:
					teamId = num14;
					reference = ref reference3;
					eventDispatcherComponent2 = eventDispatcherComponent7;
					num = 24;
					continue;
				}
				break;
			}
			TraceRt.E1((246641568), (round));
			goto IL_01c2;
		}

		private static void AddTacticCandidate(TeamEntity team, CEnemyTeamTacticConf rule, int slot, List<int> candidateSlots, List<int> candidateWeights)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_01e1;
			IL_01e1:
			num = 5;
			goto IL_000b;
			IL_000b:
			List<int> list2 = default;
			int num4 = default;
			List<int> list = default;
			int num2 = default;
			int num6 = default;
			int num7 = default;
			while (true)
			{
				List<int> list4;
				int num8;
				int num3;
				List<int> list3;
				int num5;
				switch (num)
				{
				case 3:
					list4 = list2;
					num8 = num4;
					TraceRt.WS((ExprUtility.Add((-754698172), (769751591))));
					goto IL_0224;
				case 4:
					list4 = candidateSlots;
					num8 = slot;
					if (TraceRt.On)
					{
						num4 = num8;
						list2 = list4;
						num = 3;
						continue;
					}
					goto IL_0224;
				case 11:
					if (!EnemyTeamChangeComponentSystem.CheckCondition((Unit)(((TeamEntity)(team)).GetCurMainMember()), (((CEnemyTeamTacticConf)(rule)).TacticCondition[slot])))
					{
						return;
					}
					num = 0;
					continue;
				case 8:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_020a;
				case 1:
					if (slot < ((CEnemyTeamTacticConf)(rule)).TacticWeight.Count)
					{
						num = 6;
						continue;
					}
					goto IL_01b0;
				case 2:
					if (slot < ((CEnemyTeamTacticConf)(rule)).TacticCondition.Count)
					{
						num = 11;
						continue;
					}
					return;
				case 9:
					list3 = list;
					num5 = num2;
					TraceRt.WS((403634948));
					goto IL_0241;
				case 6:
					num3 = ((CEnemyTeamTacticConf)(rule)).TacticWeight[slot];
					goto IL_020a;
				case 5:
					if (slot < 0)
					{
						return;
					}
					num = 2;
					continue;
				case 12:
					num6 = num7;
					if (num6 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						continue;
					}
					return;
				case 13:
					list2.Add(num4);
					list3 = candidateWeights;
					num5 = num6;
					if (TraceRt.On)
					{
						num2 = num5;
						list = list3;
						num = 9;
						continue;
					}
					goto IL_0241;
				case 0:
					if (((CEnemyTeamTacticConf)(rule)).TacticWeight != null)
					{
						num = 1;
						continue;
					}
					goto IL_01b0;
				case 10:
					{
						list.Add(num2);
						return;
					}
					IL_020a:
					num7 = num3;
					num = 12;
					continue;
					IL_0241:
					num2 = num5;
					list = list3;
					num = 10;
					continue;
					IL_01b0:
					num = 8;
					continue;
					IL_0224:
					num4 = num8;
					list2 = list4;
					num = 13;
					continue;
				}
				break;
			}
			TraceRt.E1((308729523), (slot));
			goto IL_01e1;
		}

		private static List<int> SelectWeightedValues(BattleScriptComponent battle, List<int> values, List<int> weights, int requestedCount)
		{
			int num;
			if (TraceRt.On)
			{
				num = 16;
				goto IL_000c;
			}
			goto IL_03bb;
			IL_03bb:
			num = 14;
			goto IL_000c;
			IL_000c:
			int num3 = default;
			List<int> list13 = default;
			int num16 = default;
			int num13 = default;
			List<int> list2 = default;
			int num4 = default;
			int num11 = default;
			List<int> list9 = default;
			int num2 = default;
			List<int> list = default;
			List<int> list7 = default;
			int num10 = default;
			int num6 = default;
			List<int> list4 = default;
			int num14 = default;
			int num17 = default;
			List<int> list6 = default;
			int num8 = default;
			List<int> list10 = default;
			while (true)
			{
				List<int> list12;
				int num15;
				List<int> list11;
				int num12;
				List<int> list8;
				int num9;
				List<int> list3;
				int num5;
				int num18;
				List<int> list5;
				int num7;
				switch (num)
				{
				case 12:
					if (values.Count == 0)
					{
						goto IL_0233;
					}
					num = 19;
					continue;
				case 15:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02f5;
				case 11:
					list12 = list13;
					num15 = num16;
					TraceRt.WS((341445038));
					goto IL_047a;
				case 4:
					if (num3 < num13)
					{
						num = 9;
						continue;
					}
					goto IL_04aa;
				case 24:
					list11 = list2;
					num12 = num4;
					TraceRt.WS((233620774));
					goto IL_043a;
				case 1:
					num11 = EnemyTeamChangeComponentSystem.SelectWeightedIndex((BattleScriptComponent)(battle), (List<int>)(list9));
					if (num11 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 13;
						continue;
					}
					goto IL_04aa;
				case 5:
					list13.RemoveAt(num16);
					list8 = list9;
					num9 = num11;
					if (TraceRt.On)
					{
						num2 = num9;
						list = list8;
						num = 8;
						continue;
					}
					goto IL_049a;
				case 17:
					list3 = list7;
					num5 = num10;
					if (TraceRt.On)
					{
						num6 = num5;
						list4 = list3;
						num = 22;
						continue;
					}
					goto IL_041a;
				case 25:
					num18 = weights[num10];
					goto IL_03fc;
				case 23:
					num18 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_03fc;
				case 7:
					num14 = num17;
					if (num14 > 0)
					{
						num = 17;
						continue;
					}
					goto IL_0198;
				case 19:
					num13 = Math.Min(Math.Max(requestedCount, 1), values.Count);
					list7 = new List<int>(values.Count);
					list9 = new List<int>(values.Count);
					num10 = 0;
					goto IL_0394;
				case 2:
					list6.Add(num8);
					list12 = list7;
					num15 = num11;
					if (TraceRt.On)
					{
						num16 = num15;
						list13 = list12;
						num = 11;
						continue;
					}
					goto IL_047a;
				case 20:
					list4.Add(num6);
					list11 = list9;
					num12 = num14;
					if (TraceRt.On)
					{
						num4 = num12;
						list2 = list11;
						num = 24;
						continue;
					}
					goto IL_043a;
				case 3:
					if (num10 < values.Count)
					{
						if (weights != null)
						{
							num = 21;
							continue;
						}
						goto IL_00d8;
					}
					num = 15;
					continue;
				case 14:
					list10 = new List<int>();
					if (values != null)
					{
						num = 12;
						continue;
					}
					goto IL_0233;
				case 13:
					list5 = list10;
					num7 = values[list7[num11]];
					if (TraceRt.On)
					{
						num8 = num7;
						list6 = list5;
						num = 6;
						continue;
					}
					goto IL_045a;
				case 8:
					list8 = list;
					num9 = num2;
					TraceRt.WS((5959441));
					goto IL_049a;
				case 21:
					if (num10 < weights.Count)
					{
						num = 25;
						continue;
					}
					goto IL_00d8;
				case 10:
					num10 += 1;
					goto IL_0394;
				case 9:
					if (list7.Count > 0)
					{
						num = 1;
						continue;
					}
					goto IL_04aa;
				case 6:
					list5 = list6;
					num7 = num8;
					TraceRt.WS((54807615));
					goto IL_045a;
				case 22:
					list3 = list4;
					num5 = num6;
					TraceRt.WS((33336081));
					goto IL_041a;
				case 18:
					list2.Add(num4);
					goto IL_0198;
				case 0:
					{
						list.RemoveAt(num2);
						num3 = ExprUtility.Add((num3), (1));
						goto IL_02f5;
					}
					IL_049a:
					num2 = num9;
					list = list8;
					num = 0;
					continue;
					IL_045a:
					num8 = num7;
					list6 = list5;
					num = 2;
					continue;
					IL_043a:
					num4 = num12;
					list2 = list11;
					num = 18;
					continue;
					IL_0233:
					return list10;
					IL_00d8:
					num = 23;
					continue;
					IL_04aa:
					return list10;
					IL_0394:
					num = 3;
					continue;
					IL_047a:
					num16 = num15;
					list13 = list12;
					num = 5;
					continue;
					IL_0198:
					num = 10;
					continue;
					IL_03fc:
					num17 = num18;
					num = 7;
					continue;
					IL_041a:
					num6 = num5;
					list4 = list3;
					num = 20;
					continue;
					IL_02f5:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E1((157586487), (requestedCount));
			goto IL_03bb;
		}

		private static int SelectWeightedIndex(BattleScriptComponent battle, List<int> weights)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000c;
			}
			goto IL_0111;
			IL_0111:
			num = 1;
			goto IL_000c;
			IL_000c:
			List<int> list3 = default;
			long num5 = default;
			int num7 = default;
			List<int> list5 = default;
			int num12 = default;
			int num9 = default;
			int num2 = default;
			long num10 = default;
			List<int> list2 = default;
			List<int> list6 = default;
			int num13 = default;
			int num6 = default;
			while (true)
			{
				List<int> list4;
				int num11;
				List<int> list;
				int num8;
				switch (num)
				{
				case 4:
					return EnemyTeamChangeComponentSystem.SelectWeightedIndex((BattleScriptComponent)(battle), (List<int>)(list3));
				case 6:
					num5 = ExprUtility.Add((num5), (weights[num7]));
					goto IL_028d;
				case 1:
					if (weights != null)
					{
						num = 20;
						continue;
					}
					goto IL_0287;
				case 0:
					list5.Add(num12);
					num9 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00b4;
				case 15:
					if (num2 < weights.Count)
					{
						num = 18;
						continue;
					}
					return -1;
				case 10:
					num = ((num5 > 2147483647) ? 14 : 17);
					continue;
				case 14:
					num10 = ExprUtility.Divide((num5), (ExprUtility.Subtract((ExprUtility.Multiply((1818923289), (1456587991))), (weights.Count)))) + (1);
					list3 = new List<int>(weights.Count);
					num9 = 0;
					goto IL_00b4;
				case 18:
					if (weights[num2] > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						continue;
					}
					goto IL_0105;
				case 13:
					num = ((num7 >= weights.Count) ? 9 : 21);
					continue;
				case 23:
				{
					List<int> list7 = list3;
					if (weights[num9] <= 0)
					{
						list2 = list7;
						num = 11;
					}
					else
					{
						list2 = list7;
						num = 16;
					}
					continue;
				}
				case 22:
					list4 = list6;
					num11 = num13;
					if (TraceRt.On)
					{
						num12 = num11;
						list5 = list4;
						num = 5;
						continue;
					}
					goto IL_0467;
				case 11:
					list = list2;
					num8 = 0;
					goto IL_0447;
				case 5:
					list4 = list5;
					num11 = num12;
					TraceRt.WS((140581785));
					goto IL_0467;
				case 19:
					num = ((num9 < weights.Count) ? 23 : 4);
					continue;
				case 20:
					if (weights.Count != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0287;
				case 21:
					if (weights[num7] > 0)
					{
						num = 6;
						continue;
					}
					goto IL_028d;
				case 8:
					num7 += 1;
					goto IL_02c5;
				case 16:
					list = list2;
					num8 = Math.Max(1, (int)(weights[num9] / num10));
					goto IL_0447;
				case 3:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					num7 = 0;
					goto IL_02c5;
				case 2:
					num6 -= weights[num2];
					if (num6 < ExprUtility.Multiply((-1691519837), (0)))
					{
						return num2;
					}
					goto IL_0105;
				case 9:
					if (num5 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return -1;
					}
					num = 10;
					continue;
				case 17:
				{
					TSRandom tSRandom = ((EngineRuntime)(((BattleScriptComponent)(battle)).Engine)).random;
					int num3 = 0;
					int num4 = (int)num5;
					TraceRt.Rand((1590762054 ^ 0x4B5DC9DB));
					num6 = ((TSRandom)(tSRandom)).Range((num3), (num4));
					num2 = 0;
					goto IL_022a;
				}
				case 7:
					{
						num2 += 1;
						goto IL_022a;
					}
					IL_022a:
					num = 15;
					continue;
					IL_0105:
					num = 7;
					continue;
					IL_02c5:
					num = 13;
					continue;
					IL_0287:
					return -1;
					IL_0447:
					num13 = num8;
					list6 = list;
					num = 22;
					continue;
					IL_0467:
					num12 = num11;
					list5 = list4;
					num = 0;
					continue;
					IL_028d:
					num = 8;
					continue;
					IL_00b4:
					num = 19;
					continue;
				}
				break;
			}
			TraceRt.E0((455362821));
			goto IL_0111;
		}

		private unsafe static bool CheckCondition(Unit owner, int conditionId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_0065;
			IL_0065:
			num = 9;
			goto IL_000b;
			IL_000b:
			CEnemyTeamChangeConditionConf cEnemyTeamChangeConditionConf = default;
			bool result = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 8:
					return (byte)(1) != 0;
				case 1:
					cEnemyTeamChangeConditionConf = ((TBEnemyTeamChangeCondition)(((Tables)(CfgManager.tables)).TBEnemyTeamChangeCondition)).GetOrDefault((conditionId));
					if (cEnemyTeamChangeConditionConf == null)
					{
						obj2 = null;
						goto IL_014a;
					}
					num = 2;
					continue;
				case 2:
					obj2 = ((CEnemyTeamChangeConditionConf)(cEnemyTeamChangeConditionConf)).ConditionList;
					goto IL_014a;
				case 9:
					num = ((conditionId <= 0) ? 8 : 1);
					continue;
				case 6:
					if (!EnemyTeamChangeComponentSystem.TryMatchCandidateConfig((Unit)(owner), (List<CConditionTask>)(((CEnemyTeamChangeConditionConf)(cEnemyTeamChangeConditionConf)).ConditionList), out *(bool*)((UIntPtr)(&result))))
					{
						num = 4;
						continue;
					}
					return result;
				case 3:
					if (((CEnemyTeamChangeConditionConf)(cEnemyTeamChangeConditionConf)).ConditionList.Count != 0)
					{
						num = 6;
						continue;
					}
					goto IL_003b;
				case 5:
					return cEnemyTeamChangeConditionConf != null;
				case 0:
					if (obj != null)
					{
						num = 3;
						continue;
					}
					goto IL_003b;
				case 4:
					{
						return BattleConditionEvaluator.EvaulteConditionTaskList((IUniAgent)(owner), (List<CConditionTask>)(((CEnemyTeamChangeConditionConf)(cEnemyTeamChangeConditionConf)).ConditionList));
					}
					IL_003b:
					num = 5;
					continue;
					IL_014a:
					obj = obj2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E1((20815197), (conditionId));
			goto IL_0065;
		}

		private static bool TryMatchCandidateConfig(Unit owner, List<CConditionTask> conditions, out bool matched)
		{
			int num = 10;
			CT_CheckCurMemberConfigID cT_CheckCurMemberConfigID = default;
			int num2 = default;
			bool flag = default;
			int num4 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 9:
					cT_CheckCurMemberConfigID = conditions[num2] as CT_CheckCurMemberConfigID;
					if (cT_CheckCurMemberConfigID == null)
					{
						num = 1;
					}
					else
					{
						num = ((owner != null) ? 5 : 2);
					}
					break;
				case 7:
					matched = (byte)(0) != 0;
					goto IL_0045;
				case 4:
					flag = (byte)num4 != 0;
					if (cT_CheckCurMemberConfigID.Invert)
					{
						num = 8;
						break;
					}
					goto IL_008f;
				case 2:
					num3 = 0;
					goto IL_0177;
				case 5:
					num3 = ((((Unit)(owner)).ConfigId == cT_CheckCurMemberConfigID.ConfigID) ? 1 : 0);
					goto IL_0177;
				case 8:
					flag = (flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					goto IL_008f;
				case 6:
					num2 += 1;
					goto IL_0067;
				case 0:
					num = ((num2 < conditions.Count) ? 9 : 3);
					break;
				case 1:
					matched = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return (byte)(0) != 0;
				default:
					matched = (byte)(1) != 0;
					num2 = 0;
					goto IL_0067;
				case 3:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0067:
					num = 0;
					break;
					IL_0177:
					num4 = num3;
					num = 4;
					break;
					IL_0045:
					num = 6;
					break;
					IL_008f:
					if (!flag)
					{
						num = 7;
						break;
					}
					goto IL_0045;
				}
			}
		}
	}
}
