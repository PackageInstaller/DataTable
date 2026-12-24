namespace VGame.UniScript.Impl
{
	public class AT_CreateBattleItemHandler : ASimpleTaskHandler<AT_CreateBattleItem>
	{
		protected override void OnExecute(AT_CreateBattleItem task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003d;
			IL_003d:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					((AT_CreateBattleItemHandler)(this)).CreateBattleItem((AT_CreateBattleItem)(task));
					return;
				case 2:
					num = ((task.opType != AT_CreateBattleItem.ECreateBattleItemOpType.Create) ? 3 : 1);
					continue;
				case 3:
					((AT_CreateBattleItemHandler)(this)).ModifyBattleItem((AT_CreateBattleItem)(task));
					return;
				}
				break;
			}
			TraceRt.E0((176193135));
			goto IL_003d;
		}

		public void CreateBattleItem(AT_CreateBattleItem task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_000b;
			}
			goto IL_0218;
			IL_0218:
			num = 13;
			goto IL_000b;
			IL_000b:
			Entity entity9 = default;
			UnitInfo unitInfo8 = default;
			int num4 = default;
			UnitInfo unitInfo = default;
			Unit unit = default;
			TSVector tSVector2 = default;
			UnitInfo unitInfo3 = default;
			Entity entity3 = default;
			Entity entity6 = default;
			UnitInfo unitInfo5 = default;
			AttackComponent attackComponent2 = default;
			Entity entity21 = default;
			UnitInfo unitInfo20 = default;
			int num7 = default;
			TSVector tSVector7 = default;
			UnitInfo unitInfo17 = default;
			Entity entity18 = default;
			Entity entity8 = default;
			UnitInfo unitInfo7 = default;
			int num3 = default;
			Entity entity15 = default;
			UnitInfo unitInfo13 = default;
			TSVector tSVector3 = default;
			Entity entity12 = default;
			UnitInfo unitInfo11 = default;
			Unit unit3 = default;
			int num9 = default;
			UnitInfo unitInfo23 = default;
			Entity entity25 = default;
			Entity entity16 = default;
			UnitInfo unitInfo15 = default;
			TSVector tSVector5 = default;
			Entity entity5 = default;
			Entity entity11 = default;
			UnitInfo unitInfo9 = default;
			object obj = default;
			Entity entity = default;
			while (true)
			{
				Entity entity2;
				UnitInfo unitInfo2;
				TSVector tSVector;
				Entity entity13;
				UnitInfo unitInfo12;
				int num5;
				Entity entity23;
				Entity entity17;
				UnitInfo unitInfo16;
				TSVector tSVector6;
				Entity entity7;
				UnitInfo unitInfo6;
				int num2;
				Entity entity22;
				UnitInfo unitInfo21;
				TSVector tSVector8;
				Entity entity20;
				UnitInfo unitInfo19;
				int num6;
				Entity entity10;
				UnitInfo unitInfo10;
				Unit unit2;
				Entity entity24;
				UnitInfo unitInfo22;
				int num8;
				Entity entity14;
				UnitInfo unitInfo14;
				TSVector tSVector4;
				Entity entity19;
				UnitInfo unitInfo18;
				object obj2;
				switch (num)
				{
				case 10:
					entity2 = entity9;
					unitInfo8.CreateTurn = num4;
					unitInfo2 = unitInfo;
					tSVector = ((((Unit)(unit)).Rotation) * (TSQuaternion.Euler((task.angleOffset)))) * (TSVector.forward);
					if (TraceRt.On)
					{
						tSVector2 = tSVector;
						unitInfo3 = unitInfo2;
						entity3 = entity2;
						num = 23;
						continue;
					}
					goto IL_04b4;
				case 25:
					entity13 = entity6;
					unitInfo12 = unitInfo5;
					num5 = ((AttackComponent)(attackComponent2)).Turn;
					goto IL_0470;
				case 20:
					entity23 = entity21;
					unitInfo20.Group = num7;
					goto IL_057c;
				case 12:
					entity17 = entity3;
					unitInfo3.Forward = tSVector2;
					unitInfo16 = unitInfo;
					tSVector6 = (((Unit)(unit)).Position) + ((((Unit)(unit)).Rotation) * (task.posOffset));
					if (TraceRt.On)
					{
						tSVector7 = tSVector6;
						unitInfo17 = unitInfo16;
						entity18 = entity17;
						num = 5;
						continue;
					}
					goto IL_04d6;
				case 4:
					entity7 = entity8;
					unitInfo6 = unitInfo7;
					num2 = num3;
					if (TraceRt.On)
					{
						num4 = num2;
						unitInfo8 = unitInfo6;
						entity9 = entity7;
						num = 18;
						continue;
					}
					goto IL_0492;
				case 17:
					entity22 = entity15;
					unitInfo21 = unitInfo13;
					tSVector8 = __TraceHelpers.W_TSVector((tSVector3), (455059028));
					goto IL_0527;
				case 5:
					entity17 = entity18;
					unitInfo16 = unitInfo17;
					tSVector6 = __TraceHelpers.W_TSVector((tSVector7), (361587603));
					goto IL_04d6;
				case 7:
					entity20 = entity21;
					unitInfo19 = unitInfo20;
					num6 = TraceRt.WI((num7), (82057592));
					goto IL_056b;
				case 14:
					entity10 = entity12;
					unitInfo10 = unitInfo11;
					unit2 = unit3;
					TraceRt.WO((unit2), (44399348));
					goto IL_0430;
				case 21:
					entity24 = entity18;
					unitInfo17.Pos = tSVector7;
					unitInfo22 = unitInfo;
					num8 = ((Unit)(unit)).Group;
					if (TraceRt.On)
					{
						num9 = num8;
						unitInfo23 = unitInfo22;
						entity25 = entity24;
						num = 19;
						continue;
					}
					goto IL_04f8;
				case 15:
					entity14 = entity16;
					unitInfo14 = unitInfo15;
					tSVector4 = __TraceHelpers.W_TSVector((tSVector5), (172357370));
					goto IL_0549;
				case 24:
					entity23 = entity25;
					unitInfo23.Group = num9;
					goto IL_057c;
				case 6:
				{
					Entity entity26 = entity12;
					unitInfo11.RootUnit = unit3;
					unit = entity26 as Unit;
					if (unit != null)
					{
						entity5 = entity26;
						num = 1;
					}
					else
					{
						entity5 = entity26;
						num = 2;
					}
					continue;
				}
				case 19:
					entity24 = entity25;
					unitInfo22 = unitInfo23;
					num8 = TraceRt.WI((num9), (0x314945A5 ^ 781951895));
					goto IL_04f8;
				case 2:
					entity22 = entity5;
					unitInfo21 = unitInfo;
					tSVector8 = (TSQuaternion.Euler((task.angleOffset))) * (TSVector.forward);
					if (TraceRt.On)
					{
						tSVector3 = tSVector8;
						unitInfo13 = unitInfo21;
						entity15 = entity22;
						num = 17;
						continue;
					}
					goto IL_0527;
				case 22:
					entity19 = entity11;
					unitInfo18 = unitInfo9;
					obj2 = obj;
					TraceRt.WO((obj2), (339307300));
					goto IL_040f;
				case 8:
					entity20 = entity16;
					unitInfo15.Pos = tSVector5;
					unitInfo19 = unitInfo;
					num6 = task.group;
					if (TraceRt.On)
					{
						num7 = num6;
						unitInfo20 = unitInfo19;
						entity21 = entity20;
						num = 7;
						continue;
					}
					goto IL_056b;
				case 13:
					entity19 = ((Task)(task)).Agent<Entity>();
					unitInfo = new UnitInfo();
					((UnitInfo)(unitInfo)).Type = (2);
					((UnitInfo)(unitInfo)).ConfigId = (task.id);
					unitInfo18 = unitInfo;
					obj2 = task.alias;
					if (TraceRt.On)
					{
						obj = obj2;
						unitInfo9 = unitInfo18;
						entity11 = entity19;
						num = 22;
						continue;
					}
					goto IL_040f;
				case 0:
					entity14 = entity15;
					unitInfo13.Forward = tSVector3;
					unitInfo14 = unitInfo;
					tSVector4 = task.posOffset;
					if (TraceRt.On)
					{
						tSVector5 = tSVector4;
						unitInfo15 = unitInfo14;
						entity16 = entity14;
						num = 15;
						continue;
					}
					goto IL_0549;
				case 16:
					entity13 = entity6;
					unitInfo12 = unitInfo5;
					num5 = 0;
					goto IL_0470;
				case 3:
					entity10 = entity11;
					unitInfo9.Identifier = (string)obj;
					unitInfo10 = unitInfo;
					unit2 = ((Unit)(((Task)(task)).Agent<Unit>())).RootUnit;
					if (TraceRt.On)
					{
						unit3 = unit2;
						unitInfo11 = unitInfo10;
						entity12 = entity10;
						num = 14;
						continue;
					}
					goto IL_0430;
				case 18:
					entity7 = entity9;
					unitInfo6 = unitInfo8;
					num2 = TraceRt.WI((num4), (198549052));
					goto IL_0492;
				case 1:
				{
					Entity entity4 = entity5;
					UnitInfo unitInfo4 = unitInfo;
					AttackComponent attackComponent = ((Entity)(unit)).GetComponent<AttackComponent>();
					if (attackComponent == null)
					{
						attackComponent2 = attackComponent;
						unitInfo5 = unitInfo4;
						entity6 = entity4;
						num = 16;
					}
					else
					{
						attackComponent2 = attackComponent;
						unitInfo5 = unitInfo4;
						entity6 = entity4;
						num = 25;
					}
					continue;
				}
				case 23:
					entity2 = entity3;
					unitInfo2 = unitInfo3;
					tSVector = __TraceHelpers.W_TSVector((tSVector2), (242223617));
					goto IL_04b4;
				case 9:
					{
						UnitFactory.Create((Scene)(((Entity)(entity)).DomainScene()), (UnitInfo)(unitInfo), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					IL_0492:
					num4 = num2;
					unitInfo8 = unitInfo6;
					entity9 = entity7;
					num = 10;
					continue;
					IL_04b4:
					tSVector2 = tSVector;
					unitInfo3 = unitInfo2;
					entity3 = entity2;
					num = 12;
					continue;
					IL_04d6:
					tSVector7 = tSVector6;
					unitInfo17 = unitInfo16;
					entity18 = entity17;
					num = 21;
					continue;
					IL_040f:
					obj = obj2;
					unitInfo9 = unitInfo18;
					entity11 = entity19;
					num = 3;
					continue;
					IL_057c:
					entity = entity23;
					num = 9;
					continue;
					IL_0549:
					tSVector5 = tSVector4;
					unitInfo15 = unitInfo14;
					entity16 = entity14;
					num = 8;
					continue;
					IL_0470:
					num3 = num5;
					unitInfo7 = unitInfo12;
					entity8 = entity13;
					num = 4;
					continue;
					IL_04f8:
					num9 = num8;
					unitInfo23 = unitInfo22;
					entity25 = entity24;
					num = 24;
					continue;
					IL_0430:
					unit3 = unit2;
					unitInfo11 = unitInfo10;
					entity12 = entity10;
					num = 6;
					continue;
					IL_056b:
					num7 = num6;
					unitInfo20 = unitInfo19;
					entity21 = entity20;
					num = 20;
					continue;
					IL_0527:
					tSVector3 = tSVector8;
					unitInfo13 = unitInfo21;
					entity15 = entity22;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((517202274));
			goto IL_0218;
		}

		public void ModifyBattleItem(AT_CreateBattleItem task)
		{
		}
	}
}
