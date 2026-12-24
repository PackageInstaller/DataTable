namespace VGame.Battle.Function
{
	[FriendOf(typeof(PassiveSkillInstance))]
	[FriendOf(typeof(PassiveSlot))]
	[FriendOf(typeof(PassiveSlotComponent))]
	public static class PSkillChargeDispatcher
	{
		private static bool s_registered;

		private static readonly List<PassiveSkillInstance> s_tmpSkills = new List<PassiveSkillInstance>(16);

		public static void EnsureRegistered()
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0039;
			IL_0039:
			num = 2;
			goto IL_000b;
			IL_000b:
			Action<Entity, int, FP, FP, FP, FP> action = default;
			int num2 = default;
			while (true)
			{
				Action<Entity, int, FP, FP, FP, FP> action2;
				int num3;
				switch (num)
				{
				case 2:
					if (s_registered)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					action2 = (Action<Entity, int, FP, FP, FP, FP>)Delegate.Combine(NumericComponent.OnNumericFinalChanged, new Action<Entity, int, FP, FP, FP, FP>(Dispatch));
					if (TraceRt.On)
					{
						action = action2;
						num = 3;
						continue;
					}
					goto IL_00ed;
				case 4:
					num3 = TraceRt.WI((num2), (435033435));
					goto IL_0105;
				case 3:
					action2 = action;
					TraceRt.WO((action2), (275229273));
					goto IL_00ed;
				case 5:
					NumericComponent.OnNumericFinalChanged = action;
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						num = 4;
						continue;
					}
					goto IL_0105;
				case 0:
					{
						s_registered = (byte)num2 != 0;
						return;
					}
					IL_00ed:
					action = action2;
					num = 5;
					continue;
					IL_0105:
					num2 = num3;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((54601241));
			goto IL_0039;
		}

		private static void Dispatch(Entity entity, int nid, FP oldFinal, FP newFinal, FP oldPct, FP newPct)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_0075;
			IL_0075:
			num = 2;
			goto IL_000c;
			IL_000c:
			bool flag = default;
			int num4 = default;
			TeamEntity teamEntity = default;
			Unit unit = default;
			int num3 = default;
			List<Unit> list = default;
			NumericComponent numericComponent = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 2:
					if (entity != null)
					{
						num = 5;
						continue;
					}
					return;
				case 9:
					flag = (byte)num4 != 0;
					PSkillChargeDispatcher.ProcessPSkillsOn((Entity)(entity), (EPSkillChargeSource)(0), (nid), (oldFinal), (newFinal), (oldPct), (newPct), ((flag ? ((byte)1) : ((byte)0))) != 0);
					teamEntity = entity as TeamEntity;
					if (teamEntity != null)
					{
						num = 10;
						continue;
					}
					return;
				case 11:
					PSkillChargeDispatcher.ProcessPSkillsOn((Entity)(unit), (EPSkillChargeSource)(1), (nid), (oldFinal), (newFinal), (oldPct), (newPct), ((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0051;
				case 7:
					num2 = 0;
					goto IL_021a;
				case 6:
					if (num3 < list.Count)
					{
						num = 1;
						continue;
					}
					return;
				case 10:
					list = ((TeamEntity)(teamEntity)).TeamMember;
					if (list != null)
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					unit = list[num3];
					if (unit != null)
					{
						num = 11;
						continue;
					}
					goto IL_0051;
				case 8:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_017a;
				case 5:
				{
					NumericComponent numericComponent2 = ((Entity)(entity)).GetComponent<NumericComponent>();
					if (numericComponent2 == null)
					{
						numericComponent = numericComponent2;
						num = 7;
					}
					else
					{
						numericComponent = numericComponent2;
						num = 4;
					}
					continue;
				}
				case 0:
					num3 = 0;
					goto IL_017a;
				case 4:
					{
						num2 = (((NumericComponent)(numericComponent)).IsForceClearingTokenHold((nid)) ? 1 : 0);
						goto IL_021a;
					}
					IL_021a:
					num4 = num2;
					num = 9;
					continue;
					IL_017a:
					num = 6;
					continue;
					IL_0051:
					num = 8;
					continue;
				}
				break;
			}
			int num5 = 518502394;
			long serializedValue = oldFinal._serializedValue;
			int num6 = (int)(serializedValue ^ (serializedValue >> 32));
			long serializedValue2 = newFinal._serializedValue;
			int num7 = (int)(serializedValue2 ^ ExprUtility.ShiftRight((serializedValue2), (32)));
			long serializedValue3 = oldPct._serializedValue;
			int num8 = (int)(serializedValue3 ^ (serializedValue3 >> 32));
			long serializedValue4 = newPct._serializedValue;
			TraceRt.E5((num5), (nid), (num6), (num7), (num8), ((int)(serializedValue4 ^ (serializedValue4 >> 32))));
			goto IL_0075;
		}

		private static void ProcessPSkillsOn(Entity pOwner, EPSkillChargeSource expectedSource, int nid, FP oldFinal, FP newFinal, FP oldPct, FP newPct, bool forceClear)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000c;
			}
			goto IL_0051;
			IL_0051:
			num = 0;
			goto IL_000c;
			IL_000c:
			List<PassiveSkillInstance> list = default;
			PassiveSlotComponent passiveSlotComponent = default;
			PassiveSlot passiveSlot = default;
			FP fP2 = default;
			PassiveSkill passiveSkill = default;
			PassiveSkillInstance passiveSkillInstance = default;
			FP fP6 = default;
			int num2 = default;
			List<PassiveSkillInstance> list2 = default;
			FP fP7 = default;
			FP fP3 = default;
			FP fP4 = default;
			while (true)
			{
				List<PassiveSkillInstance> list4;
				switch (num)
				{
				case 6:
					list4 = list;
					TraceRt.WS((430011632));
					goto IL_0158;
				case 2:
					list4 = s_tmpSkills;
					if (TraceRt.On)
					{
						list = list4;
						num = 6;
						continue;
					}
					goto IL_0158;
				case 1:
					if (passiveSlotComponent.PassiveSlots.Count != 0)
					{
						num = 2;
						continue;
					}
					return;
				case 5:
					if (passiveSlotComponent.PassiveSlots != null)
					{
						num = 1;
						continue;
					}
					return;
				case 4:
					passiveSlotComponent = ((Entity)(pOwner)).GetComponent<PassiveSlotComponent>();
					if (passiveSlotComponent != null)
					{
						num = 5;
						continue;
					}
					return;
				case 0:
					if (pOwner == null)
					{
						return;
					}
					num = 4;
					continue;
				case 3:
					{
						list.Clear();
						Dictionary<EPSkillSlotType, PassiveSlot>.Enumerator enumerator = passiveSlotComponent.PassiveSlots.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01dd:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 2:
										((PassiveSlot)(passiveSlot)).GetAllSkill((List<PassiveSkillInstance>)(s_tmpSkills));
										break;
									default:
									{
										PassiveSlot value = enumerator.Current.Value;
										if (value == null)
										{
											passiveSlot = value;
											num = 0;
										}
										else
										{
											passiveSlot = value;
											num = 2;
										}
										continue;
									}
									case 1:
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										goto end_IL_0182;
									case 0:
										break;
									}
									goto IL_01dd;
									continue;
									end_IL_0182:
									break;
								}
								break;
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
						num = 1;
						while (true)
						{
							FP fP5;
							List<PassiveSkillInstance> list3;
							FP fP;
							switch (num)
							{
							case 5:
								if ((fP2) < ((0)) && !forceClear)
								{
									num = 18;
									break;
								}
								goto IL_05b5;
							case 20:
								if (((PassiveSkill)(passiveSkill)).ChargeNumeric == (ENumericId)nid)
								{
									num = 3;
									break;
								}
								goto IL_05b5;
							case 11:
								((PassiveSkillInstance)(passiveSkillInstance)).SetCharge((fP6));
								goto IL_05b5;
							case 6:
								if ((fP2) > ((0)))
								{
									num = 7;
									break;
								}
								goto IL_05b5;
							case 15:
								if (((PassiveSkill)(passiveSkill)).ChargeType != EPSkillChargeType.None)
								{
									num = 0;
									break;
								}
								goto IL_05b5;
							case 13:
								num = ((num2 < s_tmpSkills.Count) ? 12 : 10);
								break;
							case 18:
								((PassiveSkillInstance)(passiveSkillInstance)).AddCharge((-(fP2)));
								goto IL_05b5;
							case 8:
								fP5 = (newPct) * ((100));
								goto IL_05cf;
							case 7:
								((PassiveSkillInstance)(passiveSkillInstance)).AddCharge((fP2));
								goto IL_05b5;
							case 10:
								list3 = s_tmpSkills;
								if (TraceRt.On)
								{
									list2 = list3;
									num = 2;
									break;
								}
								goto IL_05eb;
							case 4:
								fP = (oldPct) * ((100));
								goto IL_05c1;
							case 16:
							{
								fP6 = fP7;
								fP2 = (fP6) - (fP3);
								EPSkillChargeType ePSkillChargeType = ((PassiveSkill)(passiveSkill)).ChargeType;
								switch (ePSkillChargeType - (1))
								{
								case EPSkillChargeType.None:
									num = 11;
									goto end_IL_0235;
								case EPSkillChargeType.Current:
									num = 6;
									goto end_IL_0235;
								case EPSkillChargeType.AccumulateAdd:
									num = 5;
									goto end_IL_0235;
								}
								goto IL_05b5;
							}
							case 14:
								num2 += 1;
								goto IL_0494;
							case 2:
								list3 = list2;
								TraceRt.WS((ExprUtility.Add((1116387214), (-605679337))));
								goto IL_05eb;
							case 12:
								passiveSkillInstance = s_tmpSkills[num2];
								passiveSkill = ((PassiveSkillInstance)(passiveSkillInstance)).GetConf();
								if (passiveSkill != null)
								{
									num = 15;
									break;
								}
								goto IL_05b5;
							case 17:
								num2 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_0494;
							case 0:
								if (((PassiveSkill)(passiveSkill)).ChargeSource == expectedSource)
								{
									num = 20;
									break;
								}
								goto IL_05b5;
							default:
								if (s_tmpSkills.Count == 0)
								{
									return;
								}
								num = 17;
								break;
							case 19:
								fP3 = fP4;
								if (((PassiveSkill)(passiveSkill)).ChargePercent)
								{
									num = 8;
									break;
								}
								fP5 = newFinal;
								goto IL_05cf;
							case 3:
								if (((PassiveSkill)(passiveSkill)).ChargePercent)
								{
									num = 4;
									break;
								}
								fP = oldFinal;
								goto IL_05c1;
							case 9:
								{
									list2.Clear();
									return;
								}
								IL_05b5:
								num = 14;
								break;
								IL_0494:
								num = 13;
								break;
								IL_05c1:
								fP4 = fP;
								num = 19;
								break;
								IL_05eb:
								list2 = list3;
								num = 9;
								break;
								IL_05cf:
								fP7 = fP5;
								num = 16;
								break;
								end_IL_0235:
								break;
							}
						}
					}
					IL_0158:
					list = list4;
					num = 3;
					continue;
				}
				break;
			}
			int num3 = 288652007;
			long serializedValue = oldFinal._serializedValue;
			int num4 = (int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)));
			long serializedValue2 = newFinal._serializedValue;
			int num5 = (int)(serializedValue2 ^ (serializedValue2 >> 32));
			long serializedValue3 = oldPct._serializedValue;
			int num6 = (int)ExprUtility.Xor((serializedValue3), (serializedValue3 >> 32));
			long serializedValue4 = newPct._serializedValue;
			TraceRt.E6((num3), (nid), (num4), (num5), (num6), ((int)(serializedValue4 ^ (serializedValue4 >> 32))), (forceClear ? 1 : 0));
			goto IL_0051;
		}
	}
}
