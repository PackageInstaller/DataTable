namespace VGame.UniScript.Impl
{
	public static class GS_EnemyCanBeCounterSystem
	{
		public static void OnBattleEvent(this GS_EnemyCanBeCounter self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000c;
			}
			goto IL_0280;
			IL_0280:
			num = 17;
			goto IL_000c;
			IL_000c:
			Entity entity6 = default;
			Entity entity5 = default;
			GS_EnemyCanBeCounter gS_EnemyCanBeCounter4 = default;
			int num5 = default;
			int num3 = default;
			GS_EnemyCanBeCounter gS_EnemyCanBeCounter2 = default;
			GS_EnemyCanBeCounter gS_EnemyCanBeCounter7 = default;
			int num8 = default;
			TeamEntity teamEntity2 = default;
			object obj3 = default;
			CBattlePoint cBattlePoint = default;
			int num10 = default;
			GS_EnemyCanBeCounter gS_EnemyCanBeCounter9 = default;
			Entity entity3 = default;
			GS_EnemyCanBeCounter gS_EnemyCanBeCounter6 = default;
			int num7 = default;
			TeamEntity teamEntity = default;
			Entity entity2 = default;
			object obj = default;
			while (true)
			{
				Entity entity7;
				object obj4;
				GS_EnemyCanBeCounter gS_EnemyCanBeCounter3;
				int num4;
				GS_EnemyCanBeCounter gS_EnemyCanBeCounter;
				int num2;
				GS_EnemyCanBeCounter gS_EnemyCanBeCounter8;
				int num9;
				GS_EnemyCanBeCounter gS_EnemyCanBeCounter10;
				int num11;
				object obj2;
				GS_EnemyCanBeCounter gS_EnemyCanBeCounter5;
				int num6;
				switch (num)
				{
				case 19:
					entity7 = entity6;
					obj4 = ((Entity)(entity5)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0);
					goto IL_040a;
				case 14:
					gS_EnemyCanBeCounter3 = gS_EnemyCanBeCounter4;
					num4 = TraceRt.WI((num5), (444073173));
					goto IL_0474;
				case 10:
					gS_EnemyCanBeCounter4.isSupport = (byte)num5 != 0;
					gS_EnemyCanBeCounter = self;
					num2 = 1;
					if (TraceRt.On)
					{
						num3 = num2;
						gS_EnemyCanBeCounter2 = gS_EnemyCanBeCounter;
						num = 21;
						continue;
					}
					goto IL_0494;
				case 25:
					gS_EnemyCanBeCounter7.isSupport = (byte)num8 != 0;
					return;
				case 16:
					if (!self.atkEndActive)
					{
						return;
					}
					num = 9;
					continue;
				case 8:
				{
					teamEntity2 = obj3 as TeamEntity;
					bool flag = ((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)ExprUtility.Add((-825284718), (825285719)));
					bool flag2 = ((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)32);
					bool flag3 = ((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)1010);
					if (flag)
					{
						num = 13;
						continue;
					}
					if (flag2)
					{
						num = 5;
						continue;
					}
					if (flag3)
					{
						num = 20;
						continue;
					}
					return;
				}
				case 23:
					gS_EnemyCanBeCounter3 = self;
					num4 = 1;
					if (TraceRt.On)
					{
						num5 = num4;
						gS_EnemyCanBeCounter4 = gS_EnemyCanBeCounter3;
						num = 14;
						continue;
					}
					goto IL_0474;
				case 21:
					gS_EnemyCanBeCounter = gS_EnemyCanBeCounter2;
					num2 = TraceRt.WI((num3), (392076503));
					goto IL_0494;
				case 9:
					gS_EnemyCanBeCounter8 = self;
					num9 = 0;
					if (TraceRt.On)
					{
						num10 = num9;
						gS_EnemyCanBeCounter9 = gS_EnemyCanBeCounter8;
						num = 22;
						continue;
					}
					goto IL_04b4;
				case 24:
					gS_EnemyCanBeCounter10 = gS_EnemyCanBeCounter7;
					num11 = TraceRt.WI((num8), (351166469));
					goto IL_04d4;
				case 17:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((argv.EventID));
					if (cBattlePoint == null)
					{
						return;
					}
					num = 18;
					continue;
				case 0:
					obj2 = ((Entity)(entity3)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(1))) != 0);
					goto IL_0436;
				case 2:
					gS_EnemyCanBeCounter9.atkEndActive = (byte)num10 != 0;
					gS_EnemyCanBeCounter10 = self;
					num11 = 0;
					if (TraceRt.On)
					{
						num8 = num11;
						gS_EnemyCanBeCounter7 = gS_EnemyCanBeCounter10;
						num = 24;
						continue;
					}
					goto IL_04d4;
				case 12:
					entity7 = entity6;
					obj4 = null;
					goto IL_040a;
				case 5:
					if (argv.Team != teamEntity2)
					{
						return;
					}
					num = 23;
					continue;
				case 22:
					gS_EnemyCanBeCounter8 = gS_EnemyCanBeCounter9;
					num9 = TraceRt.WI((num10), (ExprUtility.Xor((-348297381), (-58143613))));
					goto IL_04b4;
				case 1:
					gS_EnemyCanBeCounter5 = gS_EnemyCanBeCounter6;
					num6 = TraceRt.WI((num7), (202379213));
					goto IL_0454;
				case 18:
				{
					Entity entity4 = ((Node)(self)).GraphAgent<Entity>();
					if (entity4 == null)
					{
						entity5 = entity4;
						entity6 = entity4;
						num = 12;
					}
					else
					{
						entity5 = entity4;
						entity6 = entity4;
						num = 19;
					}
					continue;
				}
				case 15:
					gS_EnemyCanBeCounter6.isSupport = (byte)num7 != 0;
					return;
				case 20:
					if (argv.Team != teamEntity2)
					{
						return;
					}
					num = 16;
					continue;
				case 13:
					if (argv.Team != teamEntity)
					{
						return;
					}
					num = 7;
					continue;
				case 4:
					obj2 = null;
					goto IL_0436;
				case 3:
					gS_EnemyCanBeCounter2.atkEndActive = (byte)num3 != 0;
					return;
				case 7:
					gS_EnemyCanBeCounter5 = self;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num7 = num6;
						gS_EnemyCanBeCounter6 = gS_EnemyCanBeCounter5;
						num = 1;
						continue;
					}
					goto IL_0454;
				case 11:
					{
						Entity entity = entity2;
						teamEntity = obj as TeamEntity;
						if (entity == null)
						{
							entity3 = entity;
							num = 4;
						}
						else
						{
							entity3 = entity;
							num = 0;
						}
						continue;
					}
					IL_040a:
					obj = obj4;
					entity2 = entity7;
					num = 11;
					continue;
					IL_0494:
					num3 = num2;
					gS_EnemyCanBeCounter2 = gS_EnemyCanBeCounter;
					num = 3;
					continue;
					IL_0454:
					num7 = num6;
					gS_EnemyCanBeCounter6 = gS_EnemyCanBeCounter5;
					num = 15;
					continue;
					IL_0474:
					num5 = num4;
					gS_EnemyCanBeCounter4 = gS_EnemyCanBeCounter3;
					num = 10;
					continue;
					IL_0436:
					obj3 = obj2;
					num = 8;
					continue;
					IL_04d4:
					num8 = num11;
					gS_EnemyCanBeCounter7 = gS_EnemyCanBeCounter10;
					num = 25;
					continue;
					IL_04b4:
					num10 = num9;
					gS_EnemyCanBeCounter9 = gS_EnemyCanBeCounter8;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((401756021));
			goto IL_0280;
		}
	}
}
