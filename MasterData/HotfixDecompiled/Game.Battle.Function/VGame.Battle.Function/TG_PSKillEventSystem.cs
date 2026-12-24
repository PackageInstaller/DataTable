namespace VGame.Battle.Function
{
	public static class TG_PSKillEventSystem
	{
		public static void OnFireEvent(this TG_PSkillEvent self, Evt_PSkillEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 16;
				goto IL_000c;
			}
			goto IL_03a0;
			IL_03a0:
			num = 4;
			goto IL_000c;
			IL_000c:
			TG_PSkillEvent tG_PSkillEvent3 = default;
			int num4 = default;
			bool flag2 = default;
			Entity entity = default;
			CPSkillEvent cPSkillEvent = default;
			TG_PSkillEvent tG_PSkillEvent5 = default;
			int num6 = default;
			TG_PSkillEvent tG_PSkillEvent2 = default;
			int num3 = default;
			TG_PSkillEvent tG_PSkillEvent8 = default;
			IUniAgent uniAgent = default;
			TeamEntity teamEntity = default;
			TeamComponent teamComponent = default;
			Unit unit = default;
			bool flag = default;
			while (true)
			{
				TG_PSkillEvent tG_PSkillEvent6;
				int num7;
				TG_PSkillEvent tG_PSkillEvent4;
				int num5;
				TG_PSkillEvent tG_PSkillEvent;
				int num2;
				TG_PSkillEvent tG_PSkillEvent7;
				object obj;
				switch (num)
				{
				case 12:
					tG_PSkillEvent6 = tG_PSkillEvent3;
					num7 = TraceRt.WI((num4), (467930332));
					goto IL_0442;
				case 2:
					flag2 = entity == ((Entity)(argv.owner)).GetRelativeEntity((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_03fa;
				case 0:
					((FlowOutput)(self.exec)).Call((default));
					return;
				case 4:
				{
					flag2 = (byte)(1) != 0;
					EPSkillEvent pSkillEvent = argv.pSkillEvent;
					cPSkillEvent = ((TBPSkillEvent)(((Tables)(CfgManager.tables)).TBPSkillEvent)).GetOrDefault((EPSkillEvent)((int)pSkillEvent));
					if (cPSkillEvent != null)
					{
						num = 13;
						continue;
					}
					return;
				}
				case 6:
					tG_PSkillEvent4 = tG_PSkillEvent5;
					num5 = TraceRt.WI((num6), (ExprUtility.Xor((1909952228), (1924667887))));
					goto IL_0462;
				case 5:
					tG_PSkillEvent2.SkillLevel = num3;
					if (flag2)
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					tG_PSkillEvent = tG_PSkillEvent2;
					num2 = TraceRt.WI((num3), (47676111));
					goto IL_0482;
				case 13:
					if (!((TG_PSkillEvent)(self)).HasTag((CPSkillEvent)(cPSkillEvent)))
					{
						return;
					}
					num = 10;
					continue;
				case 8:
					flag2 = (byte)(1) != 0;
					goto IL_03fa;
				case 14:
					if (entity is TeamEntity)
					{
						num = 2;
						continue;
					}
					goto IL_03fa;
				case 7:
					tG_PSkillEvent8.EventOwner = uniAgent;
					tG_PSkillEvent6 = self;
					num7 = (int)argv.slotType;
					if (TraceRt.On)
					{
						num4 = num7;
						tG_PSkillEvent3 = tG_PSkillEvent6;
						num = 12;
						continue;
					}
					goto IL_0442;
				case 9:
					if (teamEntity != ((Entity)(argv.owner)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))
					{
						goto IL_009a;
					}
					goto IL_013c;
				case 15:
					flag2 = (byte)(0) != 0;
					goto IL_03fa;
				case 11:
					tG_PSkillEvent7 = self;
					obj = argv.owner as IUniAgent;
					if (TraceRt.On)
					{
						uniAgent = (IUniAgent)obj;
						tG_PSkillEvent8 = tG_PSkillEvent7;
						num = 20;
						continue;
					}
					goto IL_0422;
				case 17:
					teamEntity = ((TeamComponent)(teamComponent)).GetTeamByUnit((Unit)(unit));
					if (flag)
					{
						num = 9;
						continue;
					}
					goto IL_009a;
				case 1:
					unit = entity as Unit;
					if (((Unit)(unit)).Type != (EEntityType)(4))
					{
						num = 17;
						continue;
					}
					goto IL_03fa;
				case 19:
					tG_PSkillEvent5.SkillId = num6;
					tG_PSkillEvent = self;
					num2 = argv.level;
					if (TraceRt.On)
					{
						num3 = num2;
						tG_PSkillEvent2 = tG_PSkillEvent;
						num = 3;
						continue;
					}
					goto IL_0482;
				case 20:
					tG_PSkillEvent7 = tG_PSkillEvent8;
					obj = uniAgent;
					TraceRt.WO((obj), (364080702));
					goto IL_0422;
				case 10:
					entity = ((Node)(self)).graphAgent as Entity;
					teamEntity = null;
					unit = null;
					flag = ((ValueInput<bool>)(self.bTriggerInBackUp)).value;
					teamComponent = ((Entity)(((Entity)(entity)).CurrentScene())).GetComponent<TeamComponent>();
					num = ((entity is Unit) ? 1 : 14);
					continue;
				case 21:
					tG_PSkillEvent3.SlotType = (EPSkillSlotType)num4;
					tG_PSkillEvent4 = self;
					num5 = argv.skillID;
					if (TraceRt.On)
					{
						num6 = num5;
						tG_PSkillEvent5 = tG_PSkillEvent4;
						num = 6;
						continue;
					}
					goto IL_0462;
				case 18:
					{
						if (((TeamEntity)(teamEntity)).GetCurMainMember() != entity)
						{
							num = 15;
							continue;
						}
						goto IL_013c;
					}
					IL_0482:
					num3 = num2;
					tG_PSkillEvent2 = tG_PSkillEvent;
					num = 5;
					continue;
					IL_0462:
					num6 = num5;
					tG_PSkillEvent5 = tG_PSkillEvent4;
					num = 19;
					continue;
					IL_0442:
					num4 = num7;
					tG_PSkillEvent3 = tG_PSkillEvent6;
					num = 21;
					continue;
					IL_0422:
					uniAgent = (IUniAgent)obj;
					tG_PSkillEvent8 = tG_PSkillEvent7;
					num = 7;
					continue;
					IL_009a:
					num = 18;
					continue;
					IL_013c:
					num = 8;
					continue;
					IL_03fa:
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E0((425911153));
			goto IL_03a0;
		}

		public static bool HasTag(this TG_PSkillEvent self, CPSkillEvent pointConf)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((ValueInput<List<EPSkillEventTag>>)(self.tags)).value != null)
					{
						goto IL_0055;
					}
					return 0 switch
					{
						_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
					};
				case 1:
				{
					bool flag = (byte)(1) != 0;
					List<EPSkillEventTag>.Enumerator enumerator = ((ValueInput<List<EPSkillEventTag>>)(self.tags)).value.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return flag;
								}
								break;
							}
							EPSkillEventTag current = enumerator.Current;
							flag &= ((CPSkillEvent)(pointConf)).Tags.Contains(current);
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				break;
				IL_0055:
				num = 1;
			}
			TraceRt.E0((218346823));
			goto IL_001c;
		}
	}
}
