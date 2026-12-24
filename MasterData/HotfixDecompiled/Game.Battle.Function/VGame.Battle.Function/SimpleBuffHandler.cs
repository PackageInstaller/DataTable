namespace VGame.Battle.Function
{
	public class SimpleBuffHandler : AHandler<SimpleBuff>
	{
		public void Init(SimpleBuff buff, Entity owner, int id, int level, PassiveSkillInstance addedby, IBlackboard bb, bool bAutoStart)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0135;
			IL_0135:
			num = 2;
			goto IL_000b;
			IL_000b:
			SimpleBuff simpleBuff8 = default;
			int num5 = default;
			SimpleBuff simpleBuff4 = default;
			Entity entity2 = default;
			PassiveSkillInstance passiveSkillInstance = default;
			SimpleBuff simpleBuff = default;
			SimpleBuff simpleBuff6 = default;
			int num3 = default;
			while (true)
			{
				SimpleBuff simpleBuff7;
				int num4;
				SimpleBuff simpleBuff3;
				Entity entity;
				SimpleBuff simpleBuff2;
				PassiveSkillInstance passiveSkillInstance2;
				SimpleBuff simpleBuff5;
				int num2;
				switch (num)
				{
				case 7:
					simpleBuff7 = simpleBuff8;
					num4 = TraceRt.WI((num5), (ExprUtility.Xor((-2012775291), (-1846859625))));
					goto IL_0185;
				case 0:
					simpleBuff3 = simpleBuff4;
					entity = entity2;
					TraceRt.WO((entity), (458405081));
					goto IL_014d;
				case 9:
					simpleBuff8.level = num5;
					simpleBuff2 = buff;
					passiveSkillInstance2 = addedby;
					if (TraceRt.On)
					{
						passiveSkillInstance = passiveSkillInstance2;
						simpleBuff = simpleBuff2;
						num = 4;
						continue;
					}
					goto IL_01a3;
				case 6:
					simpleBuff5 = simpleBuff6;
					num2 = TraceRt.WI((num3), (50161829));
					goto IL_0168;
				case 3:
					simpleBuff6.buffConfigId = num3;
					simpleBuff7 = buff;
					num4 = level;
					if (TraceRt.On)
					{
						num5 = num4;
						simpleBuff8 = simpleBuff7;
						num = 7;
						continue;
					}
					goto IL_0185;
				case 8:
					simpleBuff4.owner = entity2;
					simpleBuff5 = buff;
					num2 = id;
					if (TraceRt.On)
					{
						num3 = num2;
						simpleBuff6 = simpleBuff5;
						num = 6;
						continue;
					}
					goto IL_0168;
				case 2:
					simpleBuff3 = buff;
					entity = owner;
					if (TraceRt.On)
					{
						entity2 = entity;
						simpleBuff4 = simpleBuff3;
						num = 0;
						continue;
					}
					goto IL_014d;
				case 4:
					simpleBuff2 = simpleBuff;
					passiveSkillInstance2 = passiveSkillInstance;
					TraceRt.WO((passiveSkillInstance2), (515327661));
					goto IL_01a3;
				case 5:
					{
						simpleBuff.ownerSkill = passiveSkillInstance;
						((SimpleBuffHandler)(this)).LoadAndStartGraph((SimpleBuff)(buff), (IBlackboard)(bb), ((bAutoStart ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_014d:
					entity2 = entity;
					simpleBuff4 = simpleBuff3;
					num = 8;
					continue;
					IL_0168:
					num3 = num2;
					simpleBuff6 = simpleBuff5;
					num = 3;
					continue;
					IL_0185:
					num5 = num4;
					simpleBuff8 = simpleBuff7;
					num = 9;
					continue;
					IL_01a3:
					passiveSkillInstance = passiveSkillInstance2;
					simpleBuff = simpleBuff2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E3((0x46C99E2D ^ 1214495831), (id), (level), (bAutoStart ? 1 : 0));
			goto IL_0135;
		}

		public void Finalize(SimpleBuff buff)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_008a;
			IL_008a:
			num = 6;
			goto IL_000b;
			IL_000b:
			SimpleBuff simpleBuff = default;
			object obj = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				SimpleBuff simpleBuff2;
				object obj2;
				switch (num)
				{
				case 5:
					simpleBuff2 = simpleBuff;
					obj2 = obj;
					TraceRt.WO((obj2), (59444951));
					goto IL_00d3;
				case 0:
					num = 4;
					continue;
				case 3:
					((Graph)(buffGraph)).Stop((((byte)(1))) != 0);
					goto case 0;
				case 4:
					simpleBuff2 = buff;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						simpleBuff = simpleBuff2;
						num = 5;
						continue;
					}
					goto IL_00d3;
				case 6:
				{
					VGame.Battle.Model.BuffGraph graph = buff.graph;
					if (graph == null)
					{
						buffGraph = graph;
						num = 0;
					}
					else
					{
						buffGraph = graph;
						num = 3;
					}
					continue;
				}
				case 1:
					{
						simpleBuff.owner = (Entity)obj;
						return;
					}
					IL_00d3:
					obj = obj2;
					simpleBuff = simpleBuff2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((482214302));
			goto IL_008a;
		}

		public void Update(SimpleBuff buff)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					VGame.Battle.Model.BuffGraph graph = buff.graph;
					if (graph == null)
					{
						buffGraph = graph;
						num = 3;
					}
					else
					{
						buffGraph = graph;
						num = 2;
					}
					continue;
				}
				case 3:
					return;
				case 2:
					((Graph)(buffGraph)).UpdateGraph((EngineTime.fixedDeltaTime_Orignal));
					return;
				}
				break;
			}
			TraceRt.E0((188464875));
			goto IL_0020;
		}

		private void LoadAndStartGraph(SimpleBuff buff, IBlackboard bb = null, bool bAutoStart = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_013b;
			IL_013b:
			num = 8;
			goto IL_000c;
			IL_000c:
			string text = default;
			SimpleBuff simpleBuff2 = default;
			VGame.Battle.Model.BuffGraph buffGraph3 = default;
			cfg.buff.BuffGraph buffGraph10 = default;
			PassiveSkill passiveSkill = default;
			int num4 = default;
			Scene scene = default;
			VGame.Battle.Model.BuffGraph buffGraph5 = default;
			BattleComponent battleComponent = default;
			object obj6 = default;
			object obj4 = default;
			VGame.Battle.Model.BuffGraph buffGraph6 = default;
			object obj3 = default;
			Variable<Entity> variable = default;
			VGame.Battle.Model.BuffGraph buffGraph2 = default;
			Variable<Entity> variable3 = default;
			int num3 = default;
			PassiveSkillMgrComponent passiveSkillMgrComponent2 = default;
			SimpleBuff simpleBuff4 = default;
			VGame.Battle.Model.BuffGraph buffGraph8 = default;
			while (true)
			{
				object obj5;
				object obj;
				SimpleBuff simpleBuff;
				VGame.Battle.Model.BuffGraph buffGraph;
				VGame.Battle.Model.BuffGraph buffGraph4;
				object obj2;
				Variable<Entity> variable2;
				int num2;
				VGame.Battle.Model.BuffGraph buffGraph7;
				SimpleBuff simpleBuff3;
				switch (num)
				{
				case 13:
					obj5 = SerializeHelper.Deserialize<VGame.Battle.Model.BuffGraph>((string)(text), (((byte)(1))) != 0);
					goto IL_0465;
				case 10:
					simpleBuff2.graph = buffGraph3;
					return;
				case 22:
					obj = null;
					goto IL_0449;
				case 6:
					buffGraph10 = ((PassiveSkill)(passiveSkill)).GraphId;
					if (((cfg.buff.BuffGraph)(buffGraph10)).GraphId > 0)
					{
						num = 18;
						continue;
					}
					return;
				case 18:
				{
					num4 = ((cfg.buff.BuffGraph)(buffGraph10)).GraphId;
					text = PathUtil.GetBuffGraphPath((num4));
					Scene scene2 = ((Entity)(buff.owner)).DomainScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 22;
					}
					else
					{
						scene = scene2;
						num = 12;
					}
					continue;
				}
				case 24:
					simpleBuff = simpleBuff2;
					buffGraph = buffGraph3;
					TraceRt.WO((buffGraph), (254464680));
					goto IL_04f3;
				case 19:
					buffGraph4 = buffGraph5;
					obj2 = ((BattleComponent)(battleComponent)).Engine;
					goto IL_04b3;
				case 21:
					obj = null;
					goto IL_0449;
				case 5:
					obj5 = obj6;
					if (obj5 == null)
					{
						obj4 = obj5;
						num = 13;
						continue;
					}
					goto IL_0465;
				case 23:
					((Graph)(buffGraph6)).engine = (EngineRuntime)(obj3);
					variable = ((IBlackboard)(((Graph)(buffGraph2)).localBlackboard)).GetVariable<Entity>((string)("self"));
					if (variable == null)
					{
						num = 3;
						continue;
					}
					goto IL_03a4;
				case 3:
					variable = ((IBlackboard)(((Graph)(buffGraph2)).localBlackboard)).AddVariable<Entity>((string)("self"));
					goto IL_03a4;
				case 17:
					variable3.isReadonly = (byte)num3 != 0;
					BParamUtility.SetToBlackboard((List<BParam>)(((cfg.buff.BuffGraph)(buffGraph10)).Args), (IBlackboard)(((Graph)(buffGraph2)).localBlackboard));
					((IBlackboard)(((Graph)(buffGraph2)).blackboard)).OverwriteFrom((IBlackboard)(bb), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (bAutoStart)
					{
						num = 15;
						continue;
					}
					goto IL_0405;
				case 0:
					variable2 = variable3;
					num2 = TraceRt.WI((num3), (426757304));
					goto IL_04d3;
				case 16:
					obj = ((PassiveSkillMgrComponent)(passiveSkillMgrComponent2)).TakePrefetchedPSkillGraph((num4));
					goto IL_0449;
				case 8:
					passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((buff.buffConfigId), (buff.level));
					if (passiveSkill == null)
					{
						return;
					}
					num = 6;
					continue;
				case 7:
					buffGraph7 = buffGraph2;
					simpleBuff3 = buff;
					if (TraceRt.On)
					{
						simpleBuff4 = simpleBuff3;
						buffGraph8 = buffGraph7;
						num = 4;
						continue;
					}
					goto IL_0483;
				case 14:
					buffGraph2 = (VGame.Battle.Model.BuffGraph)obj4;
					if (buffGraph2 != null)
					{
						num = 7;
						continue;
					}
					return;
				case 1:
					((Variable<Entity>)(variable)).value = (Entity)(buff.owner);
					variable2 = variable;
					num2 = 1;
					if (TraceRt.On)
					{
						num3 = num2;
						variable3 = variable2;
						num = 0;
						continue;
					}
					goto IL_04d3;
				case 20:
				{
					buffGraph8.buff = simpleBuff4;
					VGame.Battle.Model.BuffGraph buffGraph9 = buffGraph2;
					BattleComponent battleComponent2 = ((Entity)(((Entity)(buff.owner)).CurrentScene())).GetComponent<BattleComponent>();
					if (battleComponent2 == null)
					{
						battleComponent = battleComponent2;
						buffGraph5 = buffGraph9;
						num = 9;
					}
					else
					{
						battleComponent = battleComponent2;
						buffGraph5 = buffGraph9;
						num = 19;
					}
					continue;
				}
				case 4:
					buffGraph7 = buffGraph8;
					simpleBuff3 = simpleBuff4;
					TraceRt.WO((simpleBuff3), (93910332));
					goto IL_0483;
				case 9:
					buffGraph4 = buffGraph5;
					obj2 = null;
					goto IL_04b3;
				case 12:
				{
					PassiveSkillMgrComponent passiveSkillMgrComponent = ((Entity)(scene)).GetComponent<PassiveSkillMgrComponent>();
					if (passiveSkillMgrComponent == null)
					{
						passiveSkillMgrComponent2 = passiveSkillMgrComponent;
						num = 21;
					}
					else
					{
						passiveSkillMgrComponent2 = passiveSkillMgrComponent;
						num = 16;
					}
					continue;
				}
				case 15:
					((Graph)(buffGraph2)).StartGraph((IUniAgent)(buff.owner as IUniAgent), (IBlackboard)(((Graph)(buffGraph2)).localBlackboard), (Graph.UpdateMode)(3), (Action<bool>)(null), (ETCancellationToken)(null), (((byte)(0))) != 0);
					goto IL_0405;
				case 11:
					{
						simpleBuff = buff;
						buffGraph = buffGraph2;
						if (TraceRt.On)
						{
							buffGraph3 = buffGraph;
							simpleBuff2 = simpleBuff;
							num = 24;
							continue;
						}
						goto IL_04f3;
					}
					IL_04b3:
					obj3 = obj2;
					buffGraph6 = buffGraph4;
					num = 23;
					continue;
					IL_04f3:
					buffGraph3 = buffGraph;
					simpleBuff2 = simpleBuff;
					num = 10;
					continue;
					IL_0483:
					simpleBuff4 = simpleBuff3;
					buffGraph8 = buffGraph7;
					num = 20;
					continue;
					IL_04d3:
					num3 = num2;
					variable3 = variable2;
					num = 17;
					continue;
					IL_0465:
					obj4 = obj5;
					num = 14;
					continue;
					IL_0405:
					num = 11;
					continue;
					IL_03a4:
					num = 1;
					continue;
					IL_0449:
					obj6 = obj;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E1((144092245), (bAutoStart ? 1 : 0));
			goto IL_013b;
		}
	}
}
