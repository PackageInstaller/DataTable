namespace VGame.Battle.Function
{
	public static class DamageSystem
	{
		private struct SettlePart
		{
			public Unit Unit;

			public FP Damage;

			public FP HpDamage;
		}

		public unsafe static DamageResult Deal(in DamageInput input)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000c;
			}
			goto IL_0197;
			IL_0197:
			num = 2;
			goto IL_000c;
			IL_000c:
			Unit attacker = default;
			Unit defender = default;
			TeamEntity teamEntity = default;
			NumericComponent numericComponent = default;
			NumericComponent numericComponent3 = default;
			DamageResult result = default;
			FP fP3 = default;
			FP fP4 = default;
			FP fP19 = default;
			FP fP23 = default;
			Unit unit3 = default;
			NumericComponent numericComponent4 = default;
			object obj9 = default;
			FP fP2 = default;
			List<DamageSharePart> list = default;
			int num7 = default;
			FP fP22 = default;
			FP fP24 = default;
			FP fP6 = default;
			List<DamageSharePart> list7 = default;
			FP fP8 = default;
			BattleScriptComponent battleScriptComponent = default;
			FP fP18 = default;
			bool flag = default;
			DamageShareComponent damageShareComponent = default;
			List<SettlePart> list2 = default;
			FP fP14 = default;
			DamageSharePart damageSharePart = default;
			FP hpDamage = default;
			FP fP20 = default;
			NumericComponent numericComponent2 = default;
			object obj2 = default;
			FP fP13 = default;
			SettlePart settlePart3 = default;
			FP fP17 = default;
			FP fP16 = default;
			object obj7 = default;
			TeamEntity teamEntity4 = default;
			FP fP12 = default;
			int num5 = default;
			Evt_AppendDamage evt_AppendDamage = default;
			Unit unit2 = default;
			ref Evt_AppendDamage reference2 = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			object obj6 = default;
			BattleTestHooks.DamageSnapshot damageSnapshot = default;
			List<SettlePart> list5 = default;
			SettlePart settlePart4 = default;
			object obj3 = default;
			List<SettlePart> list4 = default;
			SettlePart settlePart2 = default;
			FP fP9 = default;
			FP fP11 = default;
			TeamEntity teamEntity3 = default;
			int num2 = default;
			int num3 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			ref Evt_AppendDamage reference = default;
			int deferId = default;
			while (true)
			{
				object obj10;
				FP fP25;
				switch (num)
				{
				case 5:
					obj10 = null;
					goto IL_01f0;
				case 2:
					attacker = input.Attacker;
					defender = input.Defender;
					teamEntity = ((Entity)(defender)).获取队伍();
					numericComponent = ((Entity)(attacker)).GetComponent<NumericComponent>();
					numericComponent3 = ((Entity)(defender)).GetComponent<NumericComponent>();
					if (DamageSystem.TryDealExecute(in *(DamageInput*)((UIntPtr)Unsafe.AsPointer(ref input)), (Unit)(attacker), (Unit)(defender), (TeamEntity)(teamEntity), (NumericComponent)(numericComponent), out *(DamageResult*)((UIntPtr)(&result))))
					{
						return result;
					}
					num = 1;
					continue;
				case 1:
				{
					fP3 = input.GuardDamage;
					fP4 = input.HpDamage;
					fP19 = ((ExprUtility.Xor((-2097817526), (-2097817525)))) + (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(0x23965891 ^ 597055631)));
					fP23 = ((1)) + (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(29)));
					Unit unit4 = ((TeamEntity)(teamEntity)).GetCurMainMember();
					if (unit4 == null)
					{
						unit3 = unit4;
						num = 5;
					}
					else
					{
						unit3 = unit4;
						num = 3;
					}
					continue;
				}
				case 4:
					fP25 = (FP.One) - (TSMath.Clamp01((((NumericComponent)(numericComponent4)).GetFinalValue((ENumericId)(260)))));
					goto IL_01fe;
				case 3:
					obj10 = ((Entity)(unit3)).GetComponent<NumericComponent>();
					goto IL_01f0;
				case 7:
					numericComponent4 = (NumericComponent)obj9;
					if (numericComponent4 == null)
					{
						fP25 = FP.One;
						goto IL_01fe;
					}
					num = 4;
					continue;
				case 0:
					{
						FP fP = fP2;
						PooledObject<List<DamageSharePart>> pooledObject = ListPool<DamageSharePart>.Get(out *(List<DamageSharePart>*)((UIntPtr)(&list)));
						try
						{
							num = 17;
							while (true)
							{
								List<DamageSharePart> list8;
								switch (num)
								{
								case 16:
									num = ((list[num7].Unit == defender) ? 22 : 11);
									break;
								case 0:
									fP3 = (fP3) * ((fP22) * (fP24));
									goto IL_02c8;
								case 14:
									fP6 = (input.HpDamage) * (fP23);
									if ((fP6) > (FP.Zero))
									{
										num = 10;
										break;
									}
									goto IL_033c;
								case 23:
									num7 = 0;
									goto IL_04ba;
								case 15:
									list8 = list7;
									TraceRt.WS((52752138));
									goto IL_0734;
								case 8:
									((NumericComponent)(numericComponent)).SetPart((ENumericId)(32), (ENumericPart)(1), (fP3));
									((NumericComponent)(numericComponent)).SetPart((ENumericId)(31), (ENumericPart)(1), (fP4));
									DamageSystem.FireDamagePoint((Unit)(attacker), (Unit)(defender), (TeamEntity)(teamEntity), (BPDef.PreDamage));
									fP3 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(32));
									fP4 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(31));
									fP8 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(28));
									if ((fP3) > (((NumericComponent)(numericComponent3)).当前抗压值()))
									{
										num = 2;
										break;
									}
									goto IL_031e;
								case 7:
									DamageSystem.FilterAndNormalize((List<DamageSharePart>)(list), (Unit)(defender));
									if (list.Count <= ExprUtility.Xor((-2097817526), (-2097817525)))
									{
										num = 12;
										break;
									}
									goto IL_0602;
								case 3:
									battleScriptComponent = ((Entity)(((Entity)(attacker)).Domain)).GetComponent<BattleScriptComponent>();
									if (battleScriptComponent != null)
									{
										num = 9;
										break;
									}
									goto IL_05f6;
								case 13:
									fP4 = (fP4) * (fP);
									goto IL_0694;
								case 11:
									num7 = ExprUtility.Add((num7), (1));
									goto IL_04ba;
								case 2:
									fP4 = (fP4) + (((fP3) - (((NumericComponent)(numericComponent3)).当前抗压值())) * (fP));
									fP3 = ((NumericComponent)(numericComponent3)).当前抗压值();
									goto IL_031e;
								case 19:
									fP18 = fP3;
									fP22 = FP.One;
									if (flag)
									{
										num = 23;
										break;
									}
									goto IL_02c8;
								case 5:
									if (num7 < list.Count)
									{
										num = 16;
										break;
									}
									goto IL_071a;
								case 10:
									fP6 = (fP6) * (fP);
									goto IL_033c;
								case 12:
									flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									list8 = list;
									if (TraceRt.On)
									{
										list7 = list8;
										num = 15;
										break;
									}
									goto IL_0734;
								default:
									flag = DamageShareComponentSystem.TrySplit((Unit)(attacker), (Unit)(defender), (List<DamageSharePart>)(list), out *(DamageShareComponent*)((UIntPtr)(&damageShareComponent)), out *(FP*)((UIntPtr)(&fP24)));
									if (flag)
									{
										num = 7;
										break;
									}
									goto IL_0602;
								case 1:
									fP3 = (fP3) * (fP19);
									if ((fP3) > (((NumericComponent)(numericComponent3)).当前抗压值()))
									{
										num = 21;
										break;
									}
									goto IL_060e;
								case 4:
									fP3 = TSMath.Min(((((NumericComponent)(numericComponent3)).GetFinalValue((ENumericId)(2))) - ((ExprUtility.Xor((-2097817526), (-2097817525))))), (fP3));
									goto IL_05f6;
								case 20:
									fP4 = (fP4) * (fP23);
									if ((fP4) > (FP.Zero))
									{
										num = 13;
										break;
									}
									goto IL_0694;
								case 6:
									list7.Clear();
									goto IL_0602;
								case 9:
									if (((BattleScriptComponent)(battleScriptComponent)).IsLockGraud((Unit)(defender)))
									{
										num = 4;
										break;
									}
									goto IL_05f6;
								case 21:
									fP4 = (fP4) + ((fP3) - (((NumericComponent)(numericComponent3)).当前抗压值()));
									fP3 = ((NumericComponent)(numericComponent3)).当前抗压值();
									goto IL_060e;
								case 22:
									fP22 = list[num7].Ratio;
									goto IL_071a;
								case 18:
									{
										PooledObject<List<SettlePart>> pooledObject2 = ListPool<DamageSystem.SettlePart>.Get(out *(List<DamageSystem.SettlePart>*)((UIntPtr)(&list2)));
										try
										{
											num = 35;
											while (true)
											{
												object obj;
												object obj8;
												object obj5;
												FP fP5;
												object obj4;
												EventDispatcherComponent eventDispatcherComponent5;
												ref Evt_AppendDamage reference3;
												int num6;
												List<SettlePart> list6;
												SettlePart settlePart5;
												TeamEntity teamEntity2;
												FP fP10;
												int num4;
												List<SettlePart> list3;
												SettlePart settlePart;
												switch (num)
												{
												case 23:
													fP14 = ((fP18) * (damageSharePart.Ratio)) * (fP19);
													hpDamage = FP.Zero;
													fP20 = ((NumericComponent)(numericComponent2)).当前抗压值();
													if ((fP14) > (fP20))
													{
														num = 26;
														break;
													}
													goto IL_0e7a;
												case 4:
													((DamageShareComponent)(damageShareComponent)).BeginSettle();
													goto IL_0fdc;
												case 0:
													obj = ZString.Concat((string)(HurtSystem.LogStr), (string)(ZString.Format((string)("  Team{0}同接伤害 ： {1}\n"), (((TeamEntity)(teamEntity)).TeamId), (fP4))));
													if (TraceRt.On)
													{
														obj2 = obj;
														num = 16;
														break;
													}
													goto IL_10c8;
												case 19:
													fP13 = (fP13) + (DamageSystem.DealCharacterDamage((Unit)(settlePart3.Unit), (settlePart3.Damage), (fP17), (fP16), (null)));
													obj8 = ZString.Concat((string)(HurtSystem.LogStr), (string)(ZString.Format((string)("  {0}耐力伤害 ： {1}\n"), (string)(((Unit)(settlePart3.Unit)).Name()), (settlePart3.Damage))));
													if (TraceRt.On)
													{
														obj7 = obj8;
														num = 32;
														break;
													}
													goto IL_1076;
												case 32:
													obj8 = obj7;
													TraceRt.WO((obj8), (324400537));
													goto IL_1076;
												case 44:
													DamageSystem.DealTeamHpDamage((TeamEntity)(teamEntity4), (fP12), (((byte)num5)) != 0);
													if (damageShareComponent != null)
													{
														num = 2;
														break;
													}
													goto IL_0871;
												case 8:
												{
													HurtSystem.LogStr = (string)obj7;
													EventDispatcherComponent eventDispatcherComponent3 = ((Entity)(((Entity)(attacker)).ClientScene())).GetComponent<EventDispatcherComponent>();
													evt_AppendDamage = new Evt_AppendDamage
													{
														Atker = attacker,
														Defer = settlePart3.Unit,
														AtkerId = ((Unit)(attacker)).LogicId
													};
													Unit unit = settlePart3.Unit;
													if (unit == null)
													{
														unit2 = unit;
														reference2 = ref evt_AppendDamage;
														eventDispatcherComponent4 = eventDispatcherComponent3;
														num = 37;
													}
													else
													{
														unit2 = unit;
														reference2 = ref evt_AppendDamage;
														eventDispatcherComponent4 = eventDispatcherComponent3;
														num = 7;
													}
													break;
												}
												case 34:
													obj5 = obj6;
													TraceRt.WO((obj5), (421165551));
													goto IL_1116;
												case 10:
													BattleTestHooks.DamageApplied(in *(BattleTestHooks.DamageSnapshot*)((UIntPtr)(&damageSnapshot)), (Unit)(attacker));
													if (((fP3) * (fP8)) != (FP.Zero))
													{
														num = 21;
														break;
													}
													goto IL_0a48;
												case 20:
													list5.Add(settlePart4);
													goto IL_0a00;
												case 40:
													fP5 = TSMath.Clamp((fP6), (FP.Zero), (TSMath.Max((settlePart3.HpDamage), (FP.Zero))));
													goto IL_105a;
												case 3:
												{
													FP fP21 = (fP4) * (fP8);
													((Entity)(attacker)).HealHp((fP21), (EValueAddType)(0), (null));
													obj4 = ZString.Concat((string)(HurtSystem.LogStr), (string)(ZString.Format((string)("  Team{0}同接恢复 ： {1}\n"), (((Unit)(attacker)).Group), (fP21))));
													if (TraceRt.On)
													{
														obj3 = obj4;
														num = 27;
														break;
													}
													goto IL_1132;
												}
												case 37:
													eventDispatcherComponent5 = eventDispatcherComponent4;
													reference3 = ref reference2;
													num6 = ExprUtility.Multiply((-1691519837), (0));
													goto IL_10a8;
												case 26:
													hpDamage = ((fP14) - (fP20)) * (fP);
													fP14 = fP20;
													goto IL_0e7a;
												case 1:
													if (damageSharePart.Unit != defender)
													{
														num = 38;
														break;
													}
													goto IL_0a00;
												case 5:
													damageSnapshot = BattleTestHooks.BeforeDamage((Unit)(defender), (TeamEntity)(teamEntity), (NumericComponent)(numericComponent3));
													if (damageShareComponent != null)
													{
														num = 4;
														break;
													}
													goto IL_0fdc;
												case 41:
													DamageSystem.FireShareHud((Entity)(attacker), (TeamEntity)(teamEntity), (((fP13) > (FP.Zero) ? ((byte)1) : ((byte)0))) != 0, (((fP3) > (FP.Zero) ? ((byte)1) : ((byte)0))) != 0);
													goto IL_0b4c;
												case 7:
													eventDispatcherComponent5 = eventDispatcherComponent4;
													reference3 = ref reference2;
													num6 = ((Unit)(unit2)).LogicId;
													goto IL_10a8;
												case 42:
													list4.Add(settlePart2);
													if (flag)
													{
														num = 28;
														break;
													}
													goto IL_0be9;
												case 11:
													if (!((Entity)(damageSharePart.Unit)).IsDisposed)
													{
														num = 1;
														break;
													}
													goto IL_0a00;
												case 33:
													fP16 = fP9;
													fP17 = (settlePart3.HpDamage) - (fP16);
													if ((fP17) < (FP.Zero))
													{
														fP17 = FP.Zero;
													}
													num = 19;
													break;
												case 24:
												{
													HurtSystem.LogStr = (string)obj2;
													TeamEntity teamEntity5 = teamEntity;
													FP fP15 = fP13;
													if (battleScriptComponent != null)
													{
														fP11 = fP15;
														teamEntity3 = teamEntity5;
														num = 9;
													}
													else
													{
														fP11 = fP15;
														teamEntity3 = teamEntity5;
														num = 30;
													}
													break;
												}
												case 15:
													if (num2 >= list.Count)
													{
														goto IL_0be9;
													}
													num = 36;
													break;
												case 13:
													num = ((num3 >= list2.Count) ? 0 : 29);
													break;
												case 22:
													HurtSystem.LogStr = (string)obj3;
													goto IL_0e6e;
												case 28:
													num2 = ExprUtility.Multiply((-1691519837), (0));
													goto IL_0e9d;
												case 25:
													list6 = list2;
													settlePart5 = new SettlePart
													{
														Unit = damageSharePart.Unit,
														Damage = fP14,
														HpDamage = hpDamage
													};
													if (TraceRt.On)
													{
														settlePart4 = settlePart5;
														list5 = list6;
														num = 31;
														break;
													}
													goto IL_104a;
												case 6:
													fP13 = FP.Zero;
													num3 = 0;
													goto IL_0bdd;
												case 14:
												{
													EventDispatcherComponent eventDispatcherComponent = eventDispatcherComponent2;
													reference.DeferId = deferId;
													evt_AppendDamage.Damage = settlePart3.Damage;
													evt_AppendDamage.HpDamage = settlePart3.HpDamage;
													evt_AppendDamage.Result = input.Result;
													evt_AppendDamage.Source = input.Source;
													((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((evt_AppendDamage));
													num3 += ExprUtility.Xor((-2097817526), (-2097817525));
													goto IL_0bdd;
												}
												case 30:
													teamEntity2 = teamEntity3;
													fP10 = fP11;
													num4 = ExprUtility.Multiply((-1691519837), (0));
													goto IL_10f6;
												case 17:
													HurtSystem.LogStr = (string)obj6;
													goto IL_0a48;
												case 31:
													list6 = list5;
													settlePart5 = settlePart4;
													TraceRt.WS((140013446));
													goto IL_104a;
												case 36:
													damageSharePart = list[num2];
													if (damageSharePart.Unit != null)
													{
														num = 11;
														break;
													}
													goto IL_0a00;
												case 38:
													numericComponent2 = ((Entity)(damageSharePart.Unit)).GetComponent<NumericComponent>();
													if (numericComponent2 != null)
													{
														num = 23;
														break;
													}
													goto IL_0a00;
												case 9:
													teamEntity2 = teamEntity3;
													fP10 = fP11;
													num4 = (((BattleScriptComponent)(battleScriptComponent)).IsLockTeamHp((Unit)(defender)) ? 1 : 0);
													goto IL_10f6;
												case 12:
													if (((fP4) * (fP8)) != (FP.Zero))
													{
														num = 3;
														break;
													}
													goto IL_0e6e;
												case 27:
													obj4 = obj3;
													TraceRt.WO((obj4), (434519593));
													goto IL_1132;
												default:
													list3 = list2;
													settlePart = new SettlePart
													{
														Unit = defender,
														Damage = fP3,
														HpDamage = fP4
													};
													if (TraceRt.On)
													{
														settlePart2 = settlePart;
														list4 = list3;
														num = 39;
														break;
													}
													goto IL_102a;
												case 21:
												{
													FP fP7 = (fP3) * (fP8);
													((Unit)(attacker)).HealGuard((Unit)(attacker), (fP7), (EValueAddType)(0), (null));
													obj5 = ZString.Concat((string)(HurtSystem.LogStr), (string)(ZString.Format((string)("  {0}耐力恢复 ： {1}\n"), (string)(((Unit)(attacker)).Name()), (fP7))));
													if (TraceRt.On)
													{
														obj6 = obj5;
														num = 34;
														break;
													}
													goto IL_1116;
												}
												case 29:
													settlePart3 = list2[num3];
													if (settlePart3.Unit == defender)
													{
														num = 40;
														break;
													}
													fP5 = FP.Zero;
													goto IL_105a;
												case 16:
													obj = obj2;
													TraceRt.WO((obj), (ExprUtility.Xor((150455061), (37920535))));
													goto IL_10c8;
												case 39:
													list3 = list4;
													settlePart = settlePart2;
													TraceRt.WS((280568118));
													goto IL_102a;
												case 43:
													num2 += 1;
													goto IL_0e9d;
												case 2:
													((DamageShareComponent)(damageShareComponent)).EndSettle();
													goto IL_0871;
												case 18:
													{
														((NumericComponent)(numericComponent)).SetPart((ENumericId)(32), (ENumericPart)(1), (fP3));
														((NumericComponent)(numericComponent)).SetPart((ENumericId)(31), (ENumericPart)(1), (fP4));
														DamageSystem.FireDamagePoint((Unit)(attacker), (Unit)(defender), (TeamEntity)(teamEntity), (BPDef.PostDamage));
														return new DamageResult
														{
															GuardDamage = fP3,
															HpDamage = fP4
														};
													}
													IL_1132:
													obj3 = obj4;
													num = 22;
													break;
													IL_105a:
													fP9 = fP5;
													num = 33;
													break;
													IL_102a:
													settlePart2 = settlePart;
													list4 = list3;
													num = 42;
													break;
													IL_0a00:
													num = 43;
													break;
													IL_0e7a:
													num = 25;
													break;
													IL_10f6:
													num5 = num4;
													fP12 = fP10;
													teamEntity4 = teamEntity2;
													num = 44;
													break;
													IL_0bdd:
													num = 13;
													break;
													IL_0a48:
													num = 12;
													break;
													IL_104a:
													settlePart4 = settlePart5;
													list5 = list6;
													num = 20;
													break;
													IL_0e9d:
													num = 15;
													break;
													IL_0e6e:
													if (flag)
													{
														num = 41;
														break;
													}
													goto IL_0b4c;
													IL_1116:
													obj6 = obj5;
													num = 17;
													break;
													IL_10c8:
													obj2 = obj;
													num = 24;
													break;
													IL_0871:
													num = 10;
													break;
													IL_0fdc:
													num = 6;
													break;
													IL_0be9:
													num = 5;
													break;
													IL_0b4c:
													num = 18;
													break;
													IL_1076:
													obj7 = obj8;
													num = 8;
													break;
													IL_10a8:
													deferId = num6;
													reference = ref reference3;
													eventDispatcherComponent2 = eventDispatcherComponent5;
													num = 14;
													break;
												}
											}
										}
										finally
										{
											switch (0)
											{
											default:
												((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
									}
									IL_031e:
									num = 3;
									break;
									IL_0734:
									list7 = list8;
									num = 6;
									break;
									IL_060e:
									num = 20;
									break;
									IL_04ba:
									num = 5;
									break;
									IL_071a:
									num = 0;
									break;
									IL_0694:
									num = 14;
									break;
									IL_033c:
									num = 8;
									break;
									IL_05f6:
									num = 18;
									break;
									IL_0602:
									num = 19;
									break;
									IL_02c8:
									num = 1;
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_01f0:
					obj9 = obj10;
					num = 7;
					continue;
					IL_01fe:
					fP2 = fP25;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((354633579));
			goto IL_0197;
		}

		public unsafe static void TakeGuardDamage(Entity target, FP guardDamage, object source = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_0035;
			IL_0035:
			num = 1;
			goto IL_000c;
			IL_000c:
			Unit unit = default;
			NumericComponent numericComponent = default;
			List<DamageSharePart> list = default;
			int num2 = default;
			DamageShareComponent damageShareComponent = default;
			bool flag = default;
			DamageSharePart damageSharePart = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return;
				case 6:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 3;
						continue;
					}
					goto IL_009b;
				case 0:
				{
					NumericComponent numericComponent2 = ((Entity)(target)).GetComponent<NumericComponent>();
					if (numericComponent2 == null)
					{
						numericComponent = numericComponent2;
						num = 4;
					}
					else
					{
						numericComponent = numericComponent2;
						num = 2;
					}
					continue;
				}
				case 1:
					unit = target as Unit;
					if (unit != null)
					{
						num = 6;
						continue;
					}
					goto IL_009b;
				case 2:
					((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(2), (ENumericPart)(1), (-(guardDamage)), (source));
					return;
				case 3:
					{
						PooledObject<List<DamageSharePart>> pooledObject = ListPool<DamageSharePart>.Get(out *(List<DamageSharePart>*)((UIntPtr)(&list)));
						try
						{
							num = 5;
							while (true)
							{
								switch (num)
								{
								case 12:
									if (num2 >= list.Count)
									{
										if (damageShareComponent != null)
										{
											num = 13;
											break;
										}
										goto IL_02b4;
									}
									num = 10;
									break;
								default:
									flag = DamageShareComponentSystem.TrySplit((Unit)(unit), (List<DamageSharePart>)(list));
									if (flag)
									{
										num = 11;
										break;
									}
									goto IL_017a;
								case 9:
									flag = (byte)(0) != 0;
									goto IL_017a;
								case 6:
									if (!((Entity)(damageSharePart.Unit)).IsDisposed)
									{
										num = 1;
										break;
									}
									goto IL_02f5;
								case 8:
									damageShareComponent = ((Entity)(unit)).GetComponent<DamageShareComponent>();
									if (damageShareComponent != null)
									{
										num = 7;
										break;
									}
									goto IL_0277;
								case 13:
									((DamageShareComponent)(damageShareComponent)).EndSettle();
									goto IL_02b4;
								case 11:
									DamageSystem.FilterAndNormalize((List<DamageSharePart>)(list), (Unit)(unit));
									if (list.Count <= (1))
									{
										num = 9;
										break;
									}
									goto IL_017a;
								case 1:
									DamageSystem.DealCharacterDamage((Unit)(damageSharePart.Unit), ((guardDamage) * (damageSharePart.Ratio)), (FP.Zero), (FP.Zero), (source));
									goto IL_02f5;
								case 2:
									DamageSystem.DealCharacterDamage((Unit)(unit), (guardDamage), (FP.Zero), (FP.Zero), (source));
									return;
								case 10:
									damageSharePart = list[num2];
									if (damageSharePart.Unit != null)
									{
										num = 6;
										break;
									}
									goto IL_02f5;
								case 4:
									num2 = 0;
									goto IL_01ba;
								case 3:
									num2 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_01ba;
								case 7:
									((DamageShareComponent)(damageShareComponent)).BeginSettle();
									goto IL_0277;
								case 0:
									{
										DamageSystem.FireShareHud((Entity)(unit), (TeamEntity)(((Entity)(unit)).获取队伍()), (((byte)(0))) != 0, (((guardDamage) > (FP.Zero) ? ((byte)1) : ((byte)0))) != 0);
										return;
									}
									IL_01ba:
									num = 12;
									break;
									IL_02b4:
									num = 0;
									break;
									IL_017a:
									num = (flag ? 8 : 2);
									break;
									IL_0277:
									num = 4;
									break;
									IL_02f5:
									num = 3;
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_009b:
					if (target == null)
					{
						return;
					}
					num = 0;
					continue;
				}
				break;
			}
			int num3 = 309990487;
			long serializedValue = guardDamage._serializedValue;
			TraceRt.E1((num3), ((int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))))));
			goto IL_0035;
		}

		private static FP DealCharacterDamage(Unit unit, FP guardDamage, FP overflowHp, FP crushHp, object source = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_0096;
			IL_0096:
			num = 1;
			goto IL_000b;
			IL_000b:
			NumericComponent numericComponent = default;
			int num2 = default;
			int num4 = default;
			FP fP = default;
			while (true)
			{
				int num3;
				int num5;
				switch (num)
				{
				case 6:
					num3 = 0;
					goto IL_01f7;
				case 3:
					numericComponent = ((Entity)(unit)).GetComponent<NumericComponent>();
					if (numericComponent != null)
					{
						num = 0;
						continue;
					}
					return FP.Zero;
				case 10:
					num3 = ((((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(2))) > (FP.Zero) ? 1 : 0);
					goto IL_01f7;
				case 7:
					if (num2 == 0)
					{
						num = 4;
						continue;
					}
					return crushHp;
				case 5:
					num5 = num4;
					fP = HpLockComponentSystem.ClampGuardDamage((Unit)(unit), (guardDamage));
					if ((fP) > (FP.Zero))
					{
						num2 = num5;
						num = 9;
						continue;
					}
					goto IL_0210;
				case 9:
					num5 = num2;
					((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(2), (ENumericPart)(ExprUtility.Xor((-2097817526), (-2097817525))), (-(fP)), (source));
					goto IL_0210;
				case 4:
					return (overflowHp) + (crushHp);
				case 0:
					num = (HpLockComponentSystem.IsLocked((Entity)(unit)) ? 10 : 6);
					continue;
				case 1:
					if (unit != null)
					{
						num = 2;
						continue;
					}
					goto IL_0131;
				case 2:
					{
						if (((Entity)(unit)).IsDisposed)
						{
							goto IL_0131;
						}
						num = 3;
						continue;
					}
					IL_0131:
					return FP.Zero;
					IL_01f7:
					num4 = num3;
					num = 5;
					continue;
					IL_0210:
					num2 = num5;
					num = 7;
					continue;
				}
				break;
			}
			int num6 = 243583095;
			long serializedValue = guardDamage._serializedValue;
			int num7 = (int)(serializedValue ^ (serializedValue >> 32));
			long serializedValue2 = overflowHp._serializedValue;
			int num8 = (int)ExprUtility.Xor((serializedValue2), (serializedValue2 >> 32));
			long serializedValue3 = crushHp._serializedValue;
			TraceRt.E3((num6), (num7), (num8), ((int)(serializedValue3 ^ ExprUtility.ShiftRight((serializedValue3), (32)))));
			goto IL_0096;
		}

		private unsafe static bool TryDealExecute(in DamageInput input, Unit attacker, Unit enemy, TeamEntity enemyTeam, NumericComponent attackerNumeric, out DamageResult result)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000c;
			}
			goto IL_011b;
			IL_011b:
			num = 3;
			goto IL_000c;
			IL_000c:
			FP fP = default;
			int num2 = default;
			Evt_AppendDamage evt_AppendDamage = default;
			ref Evt_AppendDamage reference2 = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			BattleScriptComponent battleScriptComponent = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			ref Evt_AppendDamage reference = default;
			int deferId = default;
			while (true)
			{
				int num4;
				EventDispatcherComponent eventDispatcherComponent5;
				ref Evt_AppendDamage reference3;
				int num3;
				switch (num)
				{
				case 3:
					result = default;
					num = ((!ExecuteComponentSystem.TryGetExecuteDamage((Unit)(attacker), (TeamEntity)(enemyTeam), out *(FP*)((UIntPtr)(&fP)))) ? 8 : 5);
					continue;
				case 2:
				{
					bool flag = (byte)num2 != 0;
					DamageSystem.DealTeamHpDamage((TeamEntity)(enemyTeam), (fP), ((flag ? ((byte)1) : ((byte)0))) != 0);
					((NumericComponent)(attackerNumeric)).SetPart((ENumericId)(32), (ENumericPart)(ExprUtility.Xor((-2097817526), (-2097817525))), (FP.Zero));
					((NumericComponent)(attackerNumeric)).SetPart((ENumericId)(31), (ENumericPart)(1), (fP));
					EventDispatcherComponent eventDispatcherComponent3 = ((Entity)(((Entity)(attacker)).ClientScene())).GetComponent<EventDispatcherComponent>();
					evt_AppendDamage = new Evt_AppendDamage
					{
						Atker = attacker,
						Defer = enemy,
						AtkerId = ((Unit)(attacker)).LogicId
					};
					if (enemy == null)
					{
						reference2 = ref evt_AppendDamage;
						eventDispatcherComponent4 = eventDispatcherComponent3;
						num = 0;
					}
					else
					{
						reference2 = ref evt_AppendDamage;
						eventDispatcherComponent4 = eventDispatcherComponent3;
						num = 7;
					}
					continue;
				}
				case 4:
					num4 = (((BattleScriptComponent)(battleScriptComponent)).IsLockTeamHp((Unit)(enemy)) ? 1 : 0);
					goto IL_01df;
				case 8:
					return (byte)(0) != 0;
				case 7:
					eventDispatcherComponent5 = eventDispatcherComponent4;
					reference3 = ref reference2;
					num3 = ((Unit)(enemy)).LogicId;
					goto IL_020d;
				case 9:
					num4 = 0;
					goto IL_01df;
				case 0:
					eventDispatcherComponent5 = eventDispatcherComponent4;
					reference3 = ref reference2;
					num3 = 0;
					goto IL_020d;
				case 5:
					battleScriptComponent = ((Entity)(((Entity)(attacker)).Domain)).GetComponent<BattleScriptComponent>();
					num = ((battleScriptComponent != null) ? 4 : 9);
					continue;
				case 6:
					{
						EventDispatcherComponent eventDispatcherComponent = eventDispatcherComponent2;
						reference.DeferId = deferId;
						evt_AppendDamage.Damage = FP.Zero;
						evt_AppendDamage.HpDamage = fP;
						evt_AppendDamage.Result = input.Result;
						evt_AppendDamage.Source = input.Source;
						evt_AppendDamage.IsExecute = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((evt_AppendDamage));
						DamageSystem.FireDamagePoint((Unit)(attacker), (Unit)(enemy), (TeamEntity)(enemyTeam), (BPDef.PostDamage));
						result = new DamageResult
						{
							GuardDamage = FP.Zero,
							HpDamage = fP
						};
						return (byte)(1) != 0;
					}
					IL_020d:
					deferId = num3;
					reference = ref reference3;
					eventDispatcherComponent2 = eventDispatcherComponent5;
					num = 6;
					continue;
					IL_01df:
					num2 = num4;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((529855556));
			goto IL_011b;
		}

		private static void DealTeamHpDamage(TeamEntity team, FP hpDamage, bool lockTeamHp = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0037;
			IL_0037:
			num = 1;
			goto IL_000b;
			IL_000b:
			NumericComponent numericComponent = default;
			FP fP = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if ((hpDamage) <= (FP.Zero))
					{
						return;
					}
					goto IL_003f;
				case 7:
					numericComponent = ((Entity)(team)).GetComponent<NumericComponent>();
					if (numericComponent == null)
					{
						return;
					}
					if (lockTeamHp)
					{
						num = 8;
						continue;
					}
					goto IL_003f;
				case 6:
					if ((hpDamage) > (fP))
					{
						hpDamage = fP;
					}
					num = 3;
					continue;
				case 5:
					if (!(hpDamage) <= (FP.Zero))
					{
						num = 7;
						continue;
					}
					return;
				case 1:
					if (team != null)
					{
						num = 5;
						continue;
					}
					return;
				case 8:
					fP = (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(1))) - ((1));
					if ((fP) < (FP.Zero))
					{
						fP = FP.Zero;
					}
					num = 6;
					continue;
				case 4:
					hpDamage = HpLockComponentSystem.ClampTeamHpDamage((TeamEntity)(team), (hpDamage));
					if ((hpDamage) <= (FP.Zero))
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					{
						((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(1), (ENumericPart)(ExprUtility.Xor((-2097817526), (-2097817525))), (-(hpDamage)), (null));
						return;
					}
					IL_003f:
					num = 4;
					continue;
				}
				break;
			}
			int num2 = 342869004;
			long serializedValue = hpDamage._serializedValue;
			TraceRt.E2((num2), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))), (lockTeamHp ? 1 : 0));
			goto IL_0037;
		}

		private static void FilterAndNormalize(List<DamageSharePart> parts, Unit defender)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000c;
			}
			goto IL_02cc;
			IL_02cc:
			num = 5;
			goto IL_000c;
			IL_000c:
			int num2 = default;
			List<DamageSharePart> list = default;
			int num4 = default;
			int num3 = default;
			int num9 = default;
			List<DamageSharePart> list6 = default;
			List<DamageSharePart> list3 = default;
			List<DamageSharePart> list5 = default;
			int num8 = default;
			DamageSharePart damageSharePart4 = default;
			int num6 = default;
			FP fP = default;
			DamageSharePart damageSharePart = default;
			NumericComponent numericComponent = default;
			while (true)
			{
				List<DamageSharePart> list2;
				int num5;
				List<DamageSharePart> list8;
				int num10;
				List<DamageSharePart> list7;
				List<DamageSharePart> list4;
				int num7;
				DamageSharePart damageSharePart3;
				switch (num)
				{
				case 8:
					num = ((num2 < parts.Count) ? 1 : 18);
					continue;
				case 3:
					list2 = list;
					num5 = num4;
					TraceRt.WS((0x4ACE51A9 ^ 1504741695));
					goto IL_044d;
				case 9:
					list8 = parts;
					num10 = num3;
					if (TraceRt.On)
					{
						num9 = num10;
						list6 = list8;
						num = 19;
						continue;
					}
					goto IL_042d;
				case 13:
					list7 = list3;
					TraceRt.WS((0x30D15337 ^ 671292771));
					goto IL_046b;
				case 21:
					list6.RemoveAt(num9);
					goto IL_016b;
				case 11:
					list5[num8] = damageSharePart4;
					num6 = ExprUtility.Add((num6), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_03c5;
				case 12:
					list7 = parts;
					if (TraceRt.On)
					{
						list3 = list7;
						num = 13;
						continue;
					}
					goto IL_046b;
				case 15:
					fP = FP.Zero;
					num2 = 0;
					goto IL_0116;
				case 5:
					num3 = parts.Count - (1);
					goto IL_025e;
				case 16:
					if (((Entity)(damageSharePart.Unit)).IsDisposed)
					{
						goto IL_02d8;
					}
					num = 4;
					continue;
				case 10:
					list2 = parts;
					num5 = num3;
					if (TraceRt.On)
					{
						num4 = num5;
						list = list2;
						num = 3;
						continue;
					}
					goto IL_044d;
				case 20:
					if (damageSharePart.Unit != null)
					{
						num = 16;
						continue;
					}
					goto IL_02d8;
				case 0:
					list4 = list5;
					num7 = num8;
					damageSharePart3 = damageSharePart4;
					TraceRt.WS((31055993));
					goto IL_048b;
				case 19:
					list8 = list6;
					num10 = num9;
					TraceRt.WS((184598209));
					goto IL_042d;
				case 23:
					num = ((num3 >= 0) ? 14 : 15);
					continue;
				case 18:
					num = ((!(fP) <= (FP.Zero)) ? 6 : 12);
					continue;
				case 17:
					if (!(((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(2))) <= (FP.Zero))
					{
						goto IL_016b;
					}
					goto IL_03ad;
				case 6:
					num6 = 0;
					goto IL_03c5;
				case 25:
					if (num6 < parts.Count)
					{
						num = 26;
						continue;
					}
					return;
				case 4:
					numericComponent = ((Entity)(damageSharePart.Unit)).GetComponent<NumericComponent>();
					if (numericComponent != null)
					{
						num = 17;
						continue;
					}
					goto IL_03ad;
				case 22:
					num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_025e;
				case 26:
				{
					DamageSharePart damageSharePart2 = parts[num6];
					ref FP ratio = ref damageSharePart2.Ratio;
					ratio = (ratio) / (fP);
					list4 = parts;
					num7 = num6;
					damageSharePart3 = damageSharePart2;
					if (TraceRt.On)
					{
						damageSharePart4 = damageSharePart3;
						num8 = num7;
						list5 = list4;
						num = 0;
						continue;
					}
					goto IL_048b;
				}
				case 2:
					list.RemoveAt(num4);
					goto IL_016b;
				case 24:
					list3.Clear();
					return;
				case 14:
					damageSharePart = parts[num3];
					if (damageSharePart.Unit != defender)
					{
						num = 20;
						continue;
					}
					goto IL_016b;
				case 1:
					{
						fP = (fP) + (parts[num2].Ratio);
						num2 += 1;
						goto IL_0116;
					}
					IL_044d:
					num4 = num5;
					list = list2;
					num = 2;
					continue;
					IL_03c5:
					num = 25;
					continue;
					IL_03ad:
					num = 10;
					continue;
					IL_016b:
					num = 22;
					continue;
					IL_046b:
					list3 = list7;
					num = 24;
					continue;
					IL_048b:
					damageSharePart4 = damageSharePart3;
					num8 = num7;
					list5 = list4;
					num = 11;
					continue;
					IL_042d:
					num9 = num10;
					list6 = list8;
					num = 21;
					continue;
					IL_02d8:
					num = 9;
					continue;
					IL_025e:
					num = 23;
					continue;
					IL_0116:
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((188144210));
			goto IL_02cc;
		}

		private static void FireShareHud(Entity from, TeamEntity team, bool hpReduced, bool guardReduced)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_004d;
			IL_004d:
			num = 4;
			goto IL_000b;
			IL_000b:
			Scene scene2 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					Scene scene = ((Entity)(from)).ClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 3;
					}
					else
					{
						scene2 = scene;
						num = 6;
					}
					continue;
				}
				case 3:
					return;
				case 5:
					return;
				case 6:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(scene2)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 5;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 2;
					}
					continue;
				}
				case 4:
					if (from == null || team == null || (!hpReduced && !guardReduced))
					{
						return;
					}
					num = 0;
					continue;
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_DamageShareHud
					{
						Team = team,
						TeamId = ((TeamEntity)(team)).TeamId,
						HpReduced = hpReduced,
						GuardReduced = guardReduced
					}));
					return;
				}
				break;
			}
			TraceRt.E2((0x5AF7B6A7 ^ 1501275843), (hpReduced ? 1 : 0), (guardReduced ? 1 : 0));
			goto IL_004d;
		}

		private static void FireDamagePoint(Unit attacker, Unit enemy, TeamEntity enemyTeam, int eventId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0096;
			IL_0096:
			num = 6;
			goto IL_000b;
			IL_000b:
			Evt_PointEvent evt_PointEvent = default;
			ref Evt_PointEvent reference5 = default;
			ref Evt_PointEvent reference3 = default;
			ref Evt_PointEvent reference2 = default;
			int unitId = default;
			ref Evt_PointEvent reference = default;
			int teamId = default;
			while (true)
			{
				ref Evt_PointEvent reference4;
				int num2;
				ref Evt_PointEvent reference6;
				int num3;
				switch (num)
				{
				case 6:
					evt_PointEvent = new Evt_PointEvent
					{
						Unit = enemy,
						Team = enemyTeam
					};
					if (enemy == null)
					{
						reference5 = ref evt_PointEvent;
						num = 5;
					}
					else
					{
						reference5 = ref evt_PointEvent;
						num = 3;
					}
					continue;
				case 0:
					reference4 = ref reference3;
					num2 = 0;
					goto IL_0121;
				case 3:
					reference6 = ref reference5;
					num3 = ((Unit)(enemy)).LogicId;
					goto IL_00f8;
				case 1:
					reference4 = ref reference3;
					num2 = ((TeamEntity)(enemyTeam)).TeamId;
					goto IL_0121;
				case 5:
					reference6 = ref reference5;
					num3 = 0;
					goto IL_00f8;
				case 4:
					reference2.UnitId = unitId;
					if (enemyTeam == null)
					{
						reference3 = ref evt_PointEvent;
						num = 0;
					}
					else
					{
						reference3 = ref evt_PointEvent;
						num = 1;
					}
					continue;
				case 7:
					{
						reference.TeamId = teamId;
						evt_PointEvent.EventID = eventId;
						evt_PointEvent.IsTeam = (byte)(1) != 0;
						Evt_PointEvent evt_PointEvent2 = evt_PointEvent;
						((Entity)(attacker)).FireBattlePoint((evt_PointEvent2));
						((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(attacker)).DomainScene()), (evt_PointEvent2));
						return;
					}
					IL_0121:
					teamId = num2;
					reference = ref reference4;
					num = 7;
					continue;
					IL_00f8:
					unitId = num3;
					reference2 = ref reference6;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E1((459158258), (eventId));
			goto IL_0096;
		}
	}
}
