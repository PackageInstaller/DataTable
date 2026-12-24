namespace VGame.Battle.Function
{
	public static class BattleExternalLogicSystem
	{
		[LogTrackIgnore]
		public unsafe static void Post(Entity battleEntity, in BattleExternalLogic request)
		{
			object obj;
			if (battleEntity == null)
			{
				obj = null;
				goto IL_00ed;
			}
			int num = 3;
			goto IL_0008;
			IL_0008:
			IBattleWorldOutput battleWorldOutput2 = default;
			Scene scene = default;
			BattleExecutionContext battleExecutionContext = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((IBattleWorldOutput)(battleWorldOutput2)).CommitOutsideLogic();
					return;
				case 2:
					return;
				case 7:
					if (!BattleExternalLogicSystem.TryApplyInScope((Scene)(scene), (BattleExecutionContext)(battleExecutionContext), in *(BattleExternalLogic*)((UIntPtr)Unsafe.AsPointer(ref request))))
					{
						num = 4;
						continue;
					}
					return;
				case 6:
				{
					IBattleWorldOutput battleWorldOutput = ((BattleExecutionContext)(battleExecutionContext)).World;
					if (battleWorldOutput == null)
					{
						battleWorldOutput2 = battleWorldOutput;
						num = 2;
					}
					else
					{
						battleWorldOutput2 = battleWorldOutput;
						num = 0;
					}
					continue;
				}
				case 4:
					BattleExternalLogicSystem.Apply((Scene)(scene), in *(BattleExternalLogic*)((UIntPtr)Unsafe.AsPointer(ref request)));
					if (battleExecutionContext != null)
					{
						num = 6;
						continue;
					}
					return;
				case 1:
					scene = (Scene)obj2;
					if (scene != null)
					{
						num = 5;
						continue;
					}
					return;
				case 5:
					battleExecutionContext = ((Entity)(scene)).BattleContext();
					if (((IBattleWorkerBridge)(BattleThreadHostGate.Bridge)).PostExternalLogic((BattleExecutionContext)(battleExecutionContext), in *(BattleExternalLogic*)((UIntPtr)Unsafe.AsPointer(ref request))))
					{
						return;
					}
					num = 7;
					continue;
				}
				break;
			}
			obj = ((Entity)(battleEntity)).DomainScene();
			goto IL_00ed;
			IL_00ed:
			obj2 = obj;
			num = 1;
			goto IL_0008;
		}

		[LogTrackIgnore]
		private unsafe static bool TryApplyInScope(Scene scene, BattleExecutionContext context, in BattleExternalLogic request)
		{
			int num;
			if (context != null)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0078;
			IL_0078:
			num = 1;
			goto IL_000b;
			IL_000b:
			BattleThreadGuard battleThreadGuard = default;
			BattleExecutionContext.ExecutionScope executionScope = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					battleThreadGuard = ((BattleExecutionContext)(context)).ThreadGuard;
					if (!((BattleExecutionContext)(context)).WorkerThreadActive)
					{
						num = 8;
						continue;
					}
					goto IL_0125;
				case 1:
					return (byte)(0) != 0;
				default:
					if (((BattleExecutionContext)(context)).State == (BattleExecutionContextState)2)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					if (((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsInLogicScope)
					{
						break;
					}
					num = 2;
					continue;
				case 4:
					if (((BattleThreadGuard)(battleThreadGuard)).IsLogicThread)
					{
						num = 5;
						continue;
					}
					goto IL_0068;
				case 7:
					((BattleThreadGuard)(battleThreadGuard)).BindLogicThread();
					goto IL_0125;
				case 5:
				{
					if (!((BattleExecutionContext)(context)).TryEnterLogicScope((string)("BattleExternalLogic.Apply"), out *(BattleExecutionContext.ExecutionScope*)((UIntPtr)(&executionScope)), (((byte)(1))) != 0))
					{
						goto IL_0068;
					}
					BattleExecutionContext.ExecutionScope executionScope2 = executionScope;
					try
					{
						switch (0)
						{
						default:
							BattleExternalLogicSystem.Apply((Scene)(scene), in *(BattleExternalLogic*)((UIntPtr)Unsafe.AsPointer(ref request)));
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)executionScope2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					return 0 switch
					{
						_ => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, 
					};
				}
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					{
						if (((BattleThreadGuard)(battleThreadGuard)).IsMainThread)
						{
							num = 7;
							continue;
						}
						goto IL_0125;
					}
					IL_0125:
					num = 4;
					continue;
					IL_0068:
					num = 3;
					continue;
				}
				break;
			}
			goto IL_0078;
		}

		private unsafe static string JoinRoleIds(HashSet<int> ids)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_005d;
			IL_005d:
			num = 2;
			goto IL_0009;
			IL_0009:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((HashSet<int>)(ids)).Count == 0)
					{
						goto IL_006c;
					}
					num = 3;
					continue;
				case 2:
					if (ids != null)
					{
						num = 0;
						continue;
					}
					goto IL_006c;
				case 3:
					{
						Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
						try
						{
							switch (0)
							{
							default:
							{
								bool flag = (byte)(1) != 0;
								HashSet<int>.Enumerator enumerator = ids.GetEnumerator();
								try
								{
									while (true)
									{
										IL_014b:
										num = 2;
										while (true)
										{
											switch (num)
											{
											case 0:
												((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)(44))));
												goto IL_00fc;
											case 1:
												break;
											case 2:
												if (((HashSet<int>.Enumerator*)((nint)(&enumerator)))->MoveNext())
												{
													num = 3;
													continue;
												}
												goto end_IL_00bf;
											default:
												{
													num2 = ((HashSet<int>.Enumerator*)((nint)(&enumerator)))->Current;
													if (!flag)
													{
														num = 0;
														continue;
													}
													goto IL_00fc;
												}
												IL_00fc:
												num = 1;
												continue;
											}
											flag = (byte)(0) != 0;
											((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((num2));
											goto IL_014b;
											continue;
											end_IL_00bf:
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
								return 0 switch
								{
									_ => utf16ValueStringBuilder.ToString(), 
								};
							}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)utf16ValueStringBuilder/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_006c:
					return "";
				}
				break;
			}
			TraceRt.E0((192310825));
			goto IL_005d;
		}

		public unsafe static void Apply(Scene scene, in BattleExternalLogic request)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_00bf;
			IL_00bf:
			num = 0;
			goto IL_000c;
			IL_000c:
			TeamEntity teamEntity3 = default;
			BattleScriptComponent battleScriptComponent = default;
			EBattleExternalLogicKind kind = default;
			BattleStatisticComponent battleStatisticComponent = default;
			TeamEntity teamEntity6 = default;
			NumericComponent numericComponent = default;
			object obj2 = default;
			Entity entity3 = default;
			object obj4 = default;
			Entity entity = default;
			Entity entity5 = default;
			PassiveSkillMgrComponent passiveSkillMgrComponent = default;
			TeamEntity teamEntity = default;
			TeamEntity teamEntity2 = default;
			Unit unit2 = default;
			FSMComponent fSMComponent = default;
			TeamEntity teamEntity4 = default;
			BattleExecutionContext battleExecutionContext = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((TeamEntity)(teamEntity3)).RebuildTeam(((request.Flag ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 0:
					battleScriptComponent = ((Entity)(scene)).GetComponent<BattleScriptComponent>();
					kind = request.Kind;
					if ((uint)kind <= (uint)(53))
					{
						switch (kind)
						{
						case EBattleExternalLogicKind.RebuildTeamTemporary:
							goto IL_0140;
						case EBattleExternalLogicKind.ExitPreBattle:
							goto IL_0158;
						case EBattleExternalLogicKind.RebuildTeam:
							goto IL_0182;
						case EBattleExternalLogicKind.SetViewForce:
							goto IL_02b4;
						case EBattleExternalLogicKind.ApplyTeamData:
							goto IL_02eb;
						case EBattleExternalLogicKind.ForceExitBattle:
							goto IL_041b;
						case EBattleExternalLogicKind.RecordOperate:
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									battleStatisticComponent = ((Entity)(scene)).GetComponent<BattleStatisticComponent>();
									teamEntity6 = BattleExternalLogicSystem.TeamOf((Scene)(scene), (request.TeamId));
									if (battleStatisticComponent != null && teamEntity6 != null)
									{
										break;
									}
									return;
								case 0:
								{
									BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
									try
									{
										switch (0)
										{
										}
										((BattleStatisticComponent)(battleStatisticComponent)).RecordOperate((TeamEntity)(teamEntity6));
										return;
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
								}
								}
								num = 0;
							}
						case EBattleExternalLogicKind.SetInBattleSettle:
							if (battleScriptComponent != null)
							{
								num = 1;
								goto IL_06c6;
							}
							return;
						case EBattleExternalLogicKind.SetExtraUnlockShown:
							if (battleScriptComponent != null)
							{
								num = 0;
								goto IL_06c6;
							}
							return;
						case EBattleExternalLogicKind.AddBuff:
							num = 1;
							goto IL_0787;
						case EBattleExternalLogicKind.SetTactic:
							num = 2;
							goto IL_0787;
						case EBattleExternalLogicKind.RemoveBuff:
							num = 2;
							goto IL_088c;
						case EBattleExternalLogicKind.SetNumericBase:
							num = 1;
							goto IL_088c;
						case (EBattleExternalLogicKind)8:
							goto IL_0bf7;
						case EBattleExternalLogicKind.ShowcaseAlign:
							goto IL_0c03;
						case EBattleExternalLogicKind.ClearAP:
							goto IL_0c0f;
						case EBattleExternalLogicKind.ManualCondition:
							goto IL_0c17;
						case EBattleExternalLogicKind.ShowcaseFormation:
							goto IL_0c99;
						case EBattleExternalLogicKind.EnterPreBattleView:
							goto IL_0ca5;
							IL_088c:
							while (true)
							{
								object obj3;
								object obj;
								switch (num)
								{
								case 5:
									numericComponent = (NumericComponent)obj2;
									if (numericComponent != null)
									{
										num = 0;
										break;
									}
									return;
								case 3:
									obj3 = ((Entity)(entity3)).GetComponent<BuffComponent>();
									goto IL_0963;
								default:
								{
									Entity entity4 = BattleExternalLogicSystem.OwnerOf((Scene)(scene), in *(BattleExternalLogic*)((UIntPtr)Unsafe.AsPointer(ref request)));
									if (entity4 == null)
									{
										entity3 = entity4;
										num = 4;
									}
									else
									{
										entity3 = entity4;
										num = 3;
									}
									break;
								}
								case 6:
									obj = null;
									goto IL_098d;
								case 8:
									BattleExternalLogicSystem.RemoveBuff((BuffComponent)(obj4), (request.Id));
									return;
								case 4:
									obj3 = null;
									goto IL_0963;
								case 1:
								{
									Entity entity2 = BattleExternalLogicSystem.OwnerOf((Scene)(scene), in *(BattleExternalLogic*)((UIntPtr)Unsafe.AsPointer(ref request)));
									if (entity2 == null)
									{
										entity = entity2;
										num = 6;
									}
									else
									{
										entity = entity2;
										num = 7;
									}
									break;
								}
								case 7:
									obj = ((Entity)(entity)).GetComponent<NumericComponent>();
									goto IL_098d;
								case 0:
									{
										ENumericId id = (ENumericId)request.Id;
										BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)(1))));
										try
										{
											num = 0;
											while (true)
											{
												switch (num)
												{
												case 2:
													((NumericComponent)(numericComponent)).SetPart((ENumericId)((int)id), (ENumericPart)(2), ((0)));
													((NumericComponent)(numericComponent)).SetPart((ENumericId)((int)id), (ENumericPart)(3), ((0)));
													((NumericComponent)(numericComponent)).SetPart((ENumericId)((int)id), (ENumericPart)(4), ((0)));
													((NumericComponent)(numericComponent)).SetPart((ENumericId)((int)id), (ENumericPart)(5), ((ExprUtility.Multiply((-1691519837), (0)))));
													goto IL_0a93;
												default:
													if (request.Flag)
													{
														num = 2;
														break;
													}
													goto IL_0a93;
												case 1:
													{
														((NumericComponent)(numericComponent)).SetPart((ENumericId)((int)id), (ENumericPart)(1), (request.Value));
														return;
													}
													IL_0a93:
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
												((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
									}
									IL_098d:
									obj2 = obj;
									num = 5;
									break;
									IL_0963:
									obj4 = obj3;
									num = 8;
									break;
								}
							}
							IL_0787:
							while (true)
							{
								switch (num)
								{
								case 1:
									entity5 = BattleExternalLogicSystem.OwnerOf((Scene)(scene), in *(BattleExternalLogic*)((UIntPtr)Unsafe.AsPointer(ref request)));
									passiveSkillMgrComponent = ((Entity)(scene)).GetComponent<PassiveSkillMgrComponent>();
									if (entity5 != null && passiveSkillMgrComponent != null)
									{
										break;
									}
									return;
								default:
									BattleExternalLogicSystem.SetTactic((Scene)(scene), in *(BattleExternalLogic*)((UIntPtr)Unsafe.AsPointer(ref request)));
									return;
								case 0:
								{
									BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
									try
									{
										switch (0)
										{
										}
										((PassiveSkillMgrComponent)(passiveSkillMgrComponent)).AddPassiveByID((Entity)(entity5), (request.Id), (request.Arg), (((byte)(1))) != 0, (PassiveSkillInstance)(null));
										return;
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
								}
								}
								num = 0;
							}
							IL_06c6:
							switch (num)
							{
							default:
								((BattleScriptComponent)(battleScriptComponent)).bInBattleSettle = ((request.Flag ? ((byte)1) : ((byte)0))) != 0;
								break;
							case 0:
							{
								BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)(1))));
								try
								{
									switch (0)
									{
									default:
										((BattleScriptComponent)(battleScriptComponent)).SetExtraUnlockShown((request.Arg));
										break;
									}
									break;
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
							}
							}
							return;
						}
						num = 13;
					}
					else
					{
						num = 8;
					}
					continue;
				case 14:
					if (BattleExternalLogicSystem.CheckEnabled((BattleScriptComponent)(battleScriptComponent)))
					{
						num = 16;
						continue;
					}
					return;
				case 3:
					if (BattleExternalLogicSystem.CheckEnabled((BattleScriptComponent)(battleScriptComponent)))
					{
						num = 1;
						continue;
					}
					return;
				case 16:
					((TeamEntity)(teamEntity)).RebuildTeamTemporary(((request.Flag ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 15:
					((TeamEntity)(teamEntity2)).SetViewForce((request.Arg));
					return;
				case 5:
					if ((int)kind != ExprUtility.Add((-253563510), (253563575)))
					{
						goto IL_0bf7;
					}
					num = 0;
					goto IL_0b13;
				case 9:
					BattleExternalLogicSystem.ApplyTeamData((Scene)(scene), (BattleScriptComponent)(battleScriptComponent), in *(BattleExternalLogic*)((UIntPtr)Unsafe.AsPointer(ref request)));
					return;
				case 8:
					if ((int)kind != 60)
					{
						num = 7;
						continue;
					}
					num = 7;
					goto IL_0b13;
				case 10:
					if (BattleExternalLogicSystem.CheckEnabled((BattleScriptComponent)(battleScriptComponent)))
					{
						num = 15;
						continue;
					}
					return;
				case 13:
					if ((int)kind != (53))
					{
						goto IL_0bf7;
					}
					num = 13;
					goto IL_0b13;
				case 7:
					if ((int)kind != (61))
					{
						num = 5;
						continue;
					}
					num = 0;
					goto IL_0395;
				case 11:
					teamEntity3 = BattleExternalLogicSystem.TeamOf((Scene)(scene), (request.TeamId));
					if (teamEntity3 != null)
					{
						num = 3;
						continue;
					}
					return;
				case 6:
					teamEntity2 = BattleExternalLogicSystem.TeamOf((Scene)(scene), (request.TeamId));
					if (teamEntity2 != null)
					{
						num = 10;
						continue;
					}
					return;
				case 12:
					teamEntity = BattleExternalLogicSystem.TeamOf((Scene)(scene), (request.TeamId));
					if (teamEntity != null)
					{
						num = 14;
						continue;
					}
					return;
				case 4:
					{
						BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
						try
						{
							switch (0)
							{
							}
							((BattleScriptComponent)(battleScriptComponent)).ExitPreBattle();
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_0c17:
					num = 3;
					goto IL_0b13;
					IL_0c0f:
					if (battleScriptComponent != null)
					{
						num = 1;
						goto IL_0b13;
					}
					return;
					IL_0140:
					num = 12;
					continue;
					IL_0c03:
					num = 12;
					goto IL_0b13;
					IL_0bf7:
					num = 9;
					goto IL_0b13;
					IL_0b13:
					while (true)
					{
						switch (num)
						{
						case 11:
						{
							FSMComponent fSMComponent2 = ((Entity)(unit2)).GetComponent<FSMComponent>();
							if (fSMComponent2 == null)
							{
								fSMComponent = fSMComponent2;
								num = 14;
							}
							else
							{
								fSMComponent = fSMComponent2;
								num = 5;
							}
							break;
						}
						case 0:
							((PassiveSkillMgrComponent)(((Entity)(scene)).GetComponent<PassiveSkillMgrComponent>())).CompleteLoad((request.Id));
							return;
						case 9:
							BattleExternalLogicSystem.ApplyDebug((Scene)(scene), (BattleScriptComponent)(battleScriptComponent), in *(BattleExternalLogic*)((UIntPtr)Unsafe.AsPointer(ref request)));
							return;
						case 3:
						{
							TeamEntity teamEntity5 = BattleExternalLogicSystem.TeamOf((Scene)(scene), (request.TeamId));
							if (teamEntity5 == null)
							{
								teamEntity4 = teamEntity5;
								num = 10;
							}
							else
							{
								teamEntity4 = teamEntity5;
								num = 4;
							}
							break;
						}
						case 14:
							return;
						case 8:
							return;
						case 10:
							return;
						case 13:
							BattleExternalLogicSystem.ApplyInstallCharacter((Scene)(scene), in *(BattleExternalLogic*)((UIntPtr)Unsafe.AsPointer(ref request)));
							return;
						default:
							((BattleScriptComponent)(battleScriptComponent)).ClearAP(((request.Flag ? ((byte)1) : ((byte)0))) != 0, ((request.Flag2 ? ((byte)1) : ((byte)0))) != 0);
							return;
						case 12:
							BattleExternalLogicSystem.ShowcaseAlign((Scene)(scene), in *(BattleExternalLogic*)((UIntPtr)Unsafe.AsPointer(ref request)));
							return;
						case 4:
						{
							Unit unit = ((TeamEntity)(teamEntity4)).GetCurMainMember();
							if (unit == null)
							{
								unit2 = unit;
								num = 8;
							}
							else
							{
								unit2 = unit;
								num = 11;
							}
							break;
						}
						case 6:
							BattleExternalLogicSystem.EnterPreBattleView((Scene)(scene), (BattleScriptComponent)(battleScriptComponent));
							return;
						case 7:
							BattleExternalLogicSystem.SetShowcasePositions((Scene)(scene), (BattleScriptComponent)(battleScriptComponent), in *(BattleExternalLogic*)((UIntPtr)Unsafe.AsPointer(ref request)));
							return;
						case 5:
							((FSMComponent)(fSMComponent)).TryManualCondition((EInputKey)(request.Id));
							return;
						case 2:
							BattleExternalLogicSystem.ShowcaseFormation((Scene)(scene), (BattleScriptComponent)(battleScriptComponent));
							return;
						}
					}
					IL_041b:
					if (battleScriptComponent != null)
					{
						num = 4;
						goto IL_0395;
					}
					return;
					IL_0395:
					while (true)
					{
						switch (num)
						{
						case 6:
							if (((BattleScriptComponent)(battleScriptComponent)).preBattleType == (EPreBattleType)3)
							{
								num = 3;
								break;
							}
							return;
						case 9:
							if (((BattleScriptComponent)(battleScriptComponent)).OpeningEnded)
							{
								num = 2;
								break;
							}
							return;
						case 5:
							if (!((BattleScriptComponent)(battleScriptComponent)).bInPreBattle)
							{
								num = 8;
								break;
							}
							return;
						case 7:
							((BattleScriptComponent)(battleScriptComponent)).OpEnd((EOpStage)(1));
							return;
						case 1:
							if (((BattleScriptComponent)(battleScriptComponent)).BInBattle)
							{
								num = 5;
								break;
							}
							return;
						case 2:
							if (((BattleScriptComponent)(battleScriptComponent)).OpeningRunStarted)
							{
								num = 11;
								break;
							}
							return;
						case 3:
							if (((BattleScriptComponent)(battleScriptComponent)).SkipOpening)
							{
								num = 1;
								break;
							}
							return;
						case 8:
							if (!((BattleScriptComponent)(battleScriptComponent)).RealStartBattleStarted)
							{
								num = 9;
								break;
							}
							return;
						default:
							battleExecutionContext = request.Payload as BattleExecutionContext;
							if (battleExecutionContext != null)
							{
								num = 10;
								break;
							}
							return;
						case 10:
							if (battleExecutionContext == ((Entity)(scene)).BattleContext() && battleScriptComponent != null)
							{
								num = 6;
								break;
							}
							return;
						case 11:
							if (!((BattleScriptComponent)(battleScriptComponent)).OpeningRunEnded)
							{
								num = 7;
								break;
							}
							return;
						case 4:
						{
							BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)(1))));
							try
							{
								switch (0)
								{
								}
								((BattleScriptComponent)(battleScriptComponent)).ForceExitBattle((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EBattleResultType)(2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								return;
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
						}
						}
					}
					IL_02eb:
					num = 9;
					continue;
					IL_02b4:
					num = 6;
					continue;
					IL_0182:
					num = 11;
					continue;
					IL_0158:
					if (battleScriptComponent != null)
					{
						num = 4;
						continue;
					}
					return;
					IL_0ca5:
					num = 6;
					goto IL_0b13;
					IL_0c99:
					num = 2;
					goto IL_0b13;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-2139403593), (-1620994019))));
			goto IL_00bf;
		}

		private static void ApplyInstallCharacter(Scene scene, in BattleExternalLogic request)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_00a9;
			IL_00a9:
			num = 6;
			goto IL_000c;
			IL_000c:
			SkillMgrComponent skillMgrComponent = default;
			BattleCharacterInstall battleCharacterInstall = default;
			int num5 = default;
			UnitComponent unitComponent = default;
			object obj4 = default;
			int num4 = default;
			object obj = default;
			int num2 = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				int num3;
				string text;
				switch (num)
				{
				case 0:
					((SkillMgrComponent)(skillMgrComponent)).StartLoad((battleCharacterInstall.SkillOwners[num5]), (List<int>)(battleCharacterInstall.SkillGroups[num5]));
					num5 += 1;
					goto IL_0189;
				case 6:
					battleCharacterInstall = (BattleCharacterInstall)request.Payload;
					unitComponent = ((Entity)(scene)).GetComponent<UnitComponent>();
					skillMgrComponent = ((Entity)(scene)).GetComponent<SkillMgrComponent>();
					BattleExternalLogicSystem.PushSkillCache((Dictionary<string, Stack<SkillGraph>>)(((UnitComponent)(unitComponent)).SkillCache), (Dictionary<string, List<SkillGraph>>)(battleCharacterInstall.Skills));
					BattleExternalLogicSystem.PushFsmCache((Dictionary<int, Stack<UniFSM>>)(((UnitComponent)(unitComponent)).FSMCache), (Dictionary<int, List<UniFSM>>)(battleCharacterInstall.Fsms));
					num5 = 0;
					goto IL_0189;
				case 2:
					obj3 = obj4;
					num3 = num4;
					text = "（局内包）";
					goto IL_01dd;
				case 7:
					num = ((num5 < battleCharacterInstall.SkillOwners.Count) ? 0 : 9);
					continue;
				case 3:
				{
					int characterId = battleCharacterInstall.CharacterId;
					if (!battleCharacterInstall.CombatStage)
					{
						num4 = characterId;
						obj4 = "[CharRes] 收到角色 {0} 的逻辑数据{1}";
						num = 1;
					}
					else
					{
						num4 = characterId;
						obj4 = "[CharRes] 收到角色 {0} 的逻辑数据{1}";
						num = 2;
					}
					continue;
				}
				case 9:
					((SkillMgrComponent)(skillMgrComponent)).CommitLoadingSkill();
					if (battleCharacterInstall.CombatStage)
					{
						num = 8;
						continue;
					}
					goto IL_0040;
				case 1:
					obj3 = obj4;
					num3 = num4;
					text = "";
					goto IL_01dd;
				case 8:
					BattleExternalLogicSystem.AddSkillsToLiveUnits((UnitComponent)(unitComponent), (BattleCharacterInstall)(battleCharacterInstall));
					goto IL_0040;
				case 4:
					{
						Log.Info((string)(ZString.Format((string)(obj), (num2), (string)(obj2))));
						return;
					}
					IL_0040:
					num = 3;
					continue;
					IL_01dd:
					obj2 = text;
					num2 = num3;
					obj = obj3;
					num = 4;
					continue;
					IL_0189:
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((533683670));
			goto IL_00a9;
		}

		private unsafe static void AddSkillsToLiveUnits(UnitComponent unitComp, BattleCharacterInstall payload)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_002c;
			IL_002c:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				List<Unit> list = default;
				PooledObject<List<Unit>> pooledObject = ListPool<Unit>.Get(out *(List<Unit>*)((UIntPtr)(&list)));
				try
				{
					num = 4;
					SkillComponent skillComponent = default;
					List<int> list2 = default;
					int num4 = default;
					int num2 = default;
					int num3 = default;
					Unit unit = default;
					while (true)
					{
						switch (num)
						{
						case 10:
							((SkillComponent)(skillComponent)).AddSkillInfo((list2[num4]));
							num4 = ExprUtility.Add((num4), (1));
							goto IL_00bd;
						case 2:
							if (num2 < list.Count)
							{
								num = 5;
								break;
							}
							return;
						case 7:
							if (payload.SkillOwners[num3] == ((Unit)(unit)).ConfigId)
							{
								num = 6;
								break;
							}
							goto IL_00a2;
						case 6:
							list2 = payload.SkillGroups[num3];
							num4 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_00bd;
						default:
							((UnitComponent)(unitComp)).GetAllUnits((List<Unit>)(list));
							num2 = 0;
							goto IL_01dd;
						case 9:
							if (num3 >= payload.SkillOwners.Count)
							{
								goto IL_01e9;
							}
							num = 7;
							break;
						case 3:
							if (num4 < list2.Count)
							{
								num = 10;
								break;
							}
							goto IL_00a2;
						case 8:
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_01f5;
						case 1:
							num3 += 1;
							goto IL_01f5;
						case 5:
							unit = list[num2];
							skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
							if (skillComponent != null)
							{
								num = 8;
								break;
							}
							goto IL_01e9;
						case 0:
							{
								num2 += 1;
								goto IL_01dd;
							}
							IL_00a2:
							num = 1;
							break;
							IL_01f5:
							num = 9;
							break;
							IL_01e9:
							num = 0;
							break;
							IL_00bd:
							num = 3;
							break;
							IL_01dd:
							num = 2;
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
			}
			TraceRt.E0((ExprUtility.Multiply((-1549237163), (-435651473))));
			goto IL_002c;
		}

		private static void PushSkillCache(Dictionary<string, Stack<SkillGraph>> cache, Dictionary<string, List<SkillGraph>> source)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_0040;
			IL_0040:
			num = 0;
			goto IL_0009;
			IL_0009:
			List<SkillGraph> value2 = default;
			Stack<SkillGraph> value = default;
			int num2 = default;
			SkillGraph skillGraph = default;
			Stack<SkillGraph> stack2 = default;
			KeyValuePair<string, List<SkillGraph>> current = default;
			Stack<SkillGraph> stack = default;
			object obj = default;
			Dictionary<string, Stack<SkillGraph>> dictionary = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (source != null)
					{
						goto IL_002d;
					}
					return;
				case 1:
				{
					Dictionary<string, List<SkillGraph>>.Enumerator enumerator = source.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								Stack<SkillGraph> stack3;
								SkillGraph skillGraph2;
								Dictionary<string, Stack<SkillGraph>> dictionary2;
								object obj2;
								Stack<SkillGraph> stack4;
								switch (num)
								{
								case 1:
									if (value2.Count != 0)
									{
										num = 2;
										continue;
									}
									break;
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 12;
									continue;
								case 4:
									stack3 = value;
									skillGraph2 = value2[num2];
									if (TraceRt.On)
									{
										skillGraph = skillGraph2;
										stack2 = stack3;
										num = 8;
										continue;
									}
									goto IL_02bc;
								case 13:
									stack2.Push(skillGraph);
									goto IL_01be;
								default:
									current = enumerator.Current;
									value2 = current.Value;
									if (value2 != null)
									{
										num = 1;
										continue;
									}
									break;
								case 8:
									stack3 = stack2;
									skillGraph2 = skillGraph;
									TraceRt.WS((ExprUtility.Multiply((1488196085), (1232585754))));
									goto IL_02bc;
								case 9:
									value = new Stack<SkillGraph>(value2.Count);
									dictionary2 = cache;
									obj2 = current.Key;
									stack4 = value;
									if (TraceRt.On)
									{
										stack = stack4;
										obj = obj2;
										dictionary = dictionary2;
										num = 6;
										continue;
									}
									goto IL_029a;
								case 3:
									if (value2[num2] != null)
									{
										num = 4;
										continue;
									}
									goto IL_01be;
								case 6:
									dictionary2 = dictionary;
									obj2 = obj;
									stack4 = stack;
									TraceRt.WS((64711049));
									goto IL_029a;
								case 2:
									if (!string.IsNullOrEmpty(current.Key))
									{
										num = 14;
										continue;
									}
									break;
								case 11:
									num2 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_0233;
								case 10:
									num2 = ExprUtility.Add((num2), (1));
									goto IL_0233;
								case 5:
									if (num2 < value2.Count)
									{
										num = 3;
										continue;
									}
									break;
								case 14:
									if (!cache.TryGetValue(current.Key, out value) || value == null)
									{
										num = 9;
										continue;
									}
									goto IL_01b2;
								case 7:
									{
										dictionary[(string)obj] = stack;
										goto IL_01b2;
									}
									IL_01b2:
									num = 11;
									continue;
									IL_01be:
									num = 10;
									continue;
									IL_0233:
									num = 5;
									continue;
									IL_02bc:
									skillGraph = skillGraph2;
									stack2 = stack3;
									num = 13;
									continue;
									IL_029a:
									stack = stack4;
									obj = obj2;
									dictionary = dictionary2;
									num = 7;
									continue;
								}
								break;
							}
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
				IL_002d:
				num = 1;
			}
			TraceRt.E0((161515966));
			goto IL_0040;
		}

		private static void PushFsmCache(Dictionary<int, Stack<UniFSM>> cache, Dictionary<int, List<UniFSM>> source)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_001e;
			IL_001e:
			num = 2;
			goto IL_0009;
			IL_0009:
			Stack<UniFSM> value = default;
			List<UniFSM> value2 = default;
			KeyValuePair<int, List<UniFSM>> current = default;
			Stack<UniFSM> stack4 = default;
			int num4 = default;
			Dictionary<int, Stack<UniFSM>> dictionary2 = default;
			int num2 = default;
			UniFSM uniFSM2 = default;
			Stack<UniFSM> stack2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (source != null)
					{
						goto IL_0047;
					}
					return;
				case 0:
				{
					Dictionary<int, List<UniFSM>>.Enumerator enumerator = source.GetEnumerator();
					try
					{
						while (true)
						{
							num = 3;
							while (true)
							{
								Dictionary<int, Stack<UniFSM>> dictionary;
								int num3;
								Stack<UniFSM> stack3;
								Stack<UniFSM> stack;
								UniFSM uniFSM;
								switch (num)
								{
								case 9:
									value = new Stack<UniFSM>(value2.Count);
									dictionary = cache;
									num3 = current.Key;
									stack3 = value;
									if (TraceRt.On)
									{
										stack4 = stack3;
										num4 = num3;
										dictionary2 = dictionary;
										num = 5;
										continue;
									}
									goto IL_027d;
								case 12:
									num2 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_00db;
								case 0:
									stack = value;
									uniFSM = value2[num2];
									if (TraceRt.On)
									{
										uniFSM2 = uniFSM;
										stack2 = stack;
										num = 8;
										continue;
									}
									goto IL_029f;
								case 6:
									dictionary2[num4] = stack4;
									goto IL_0211;
								case 4:
									if (value2.Count != 0)
									{
										num = 2;
										continue;
									}
									break;
								case 11:
									if (num2 >= value2.Count)
									{
										break;
									}
									num = 7;
									continue;
								default:
									current = enumerator.Current;
									value2 = current.Value;
									if (value2 != null)
									{
										num = 4;
										continue;
									}
									break;
								case 7:
									if (value2[num2] != null)
									{
										num = 0;
										continue;
									}
									goto IL_021d;
								case 2:
									if (!cache.TryGetValue(current.Key, out value) || value == null)
									{
										num = 9;
										continue;
									}
									goto IL_0211;
								case 5:
									dictionary = dictionary2;
									num3 = num4;
									stack3 = stack4;
									TraceRt.WS((108184973));
									goto IL_027d;
								case 1:
									stack2.Push(uniFSM2);
									goto IL_021d;
								case 3:
									if (enumerator.MoveNext())
									{
										num = 13;
										continue;
									}
									return;
								case 8:
									stack = stack2;
									uniFSM = uniFSM2;
									TraceRt.WS((336961242));
									goto IL_029f;
								case 10:
									{
										num2 += ExprUtility.Xor((-2097817526), (-2097817525));
										goto IL_00db;
									}
									IL_0211:
									num = 12;
									continue;
									IL_027d:
									stack4 = stack3;
									num4 = num3;
									dictionary2 = dictionary;
									num = 6;
									continue;
									IL_029f:
									uniFSM2 = uniFSM;
									stack2 = stack;
									num = 1;
									continue;
									IL_021d:
									num = 10;
									continue;
									IL_00db:
									num = 11;
									continue;
								}
								break;
							}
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
				IL_0047:
				num = 0;
			}
			TraceRt.E0((419363371));
			goto IL_001e;
		}

		private unsafe static void ApplyDebug(Scene scene, BattleScriptComponent script, in BattleExternalLogic request)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000c;
			}
			goto IL_0140;
			IL_0140:
			num = 19;
			goto IL_000c;
			IL_000c:
			NumericComponent numericComponent = default;
			object obj17 = default;
			TeamEntity teamEntity5 = default;
			Entity entity2 = default;
			TeamEntity teamEntity7 = default;
			BattleStateComponent battleStateComponent = default;
			object obj16 = default;
			TeamEntity teamEntity3 = default;
			TeamEntity teamEntity = default;
			BuffViewComponent buffViewComponent = default;
			object obj12 = default;
			object obj11 = default;
			object obj10 = default;
			BattlePlayerComponent battlePlayerComponent2 = default;
			BattlePlayerComponent battlePlayerComponent4 = default;
			DateTime now = default;
			int num8 = default;
			object obj7 = default;
			BattlePlayerComponent battlePlayerComponent3 = default;
			BattlePlayerComponent battlePlayerComponent6 = default;
			HashSet<int> hashSet7 = default;
			BattleStateComponent battleStateComponent4 = default;
			object obj3 = default;
			BattlePlayerComponent battlePlayerComponent = default;
			BattleStateComponent battleStateComponent2 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			BattleRecord battleRecord = default;
			TeamComponent teamComponent = default;
			HashSet<int> hashSet4 = default;
			Unit unit = default;
			BattleStateComponent battleStateComponent3 = default;
			object obj4 = default;
			HashSet<int> hashSet2 = default;
			int num3 = default;
			HashSet<int> hashSet5 = default;
			bool flag2 = default;
			HashSet<int> hashSet3 = default;
			int num4 = default;
			bool flag = default;
			TeamComponent teamComponent3 = default;
			object obj5 = default;
			int num5 = default;
			int num6 = default;
			while (true)
			{
				object obj14;
				object obj15;
				switch (num)
				{
				case 32:
					BattleExternalLogicSystem.ApplyRoundTable((BattleComponent)(((Entity)(scene)).GetComponent<BattleComponent>()), in *(BattleExternalLogic*)((UIntPtr)Unsafe.AsPointer(ref request)));
					return;
				case 18:
					((BattleScriptComponent)(script)).EnterPreBattleState();
					return;
				case 10:
					return;
				case 31:
					numericComponent = (NumericComponent)obj17;
					if (numericComponent != null)
					{
						num = 28;
						continue;
					}
					return;
				case 17:
					((BattleScriptComponent)(script)).ReplayStopFrame = (request.Arg);
					return;
				case 2:
					((TeamEntity)(teamEntity5)).ResetTeamPositionAndFSM();
					return;
				case 11:
					obj14 = ((BattleScriptComponent)(script)).GetBattleStateComp();
					goto IL_05a8;
				case 29:
				{
					Entity entity = BattleExternalLogicSystem.OwnerOf((Scene)(scene), in *(BattleExternalLogic*)((UIntPtr)Unsafe.AsPointer(ref request)));
					if (entity == null)
					{
						entity2 = entity;
						num = 23;
					}
					else
					{
						entity2 = entity;
						num = 8;
					}
					continue;
				}
				case 16:
					((BattleScriptComponent)(script)).SetCurRoundScore((request.Id), (request.Arg));
					return;
				case 3:
					((BattleScriptComponent)(script)).BeginEnterPreBattle();
					return;
				case 6:
					BattleExternalLogicSystem.SetNumericModifier((Scene)(scene), in *(BattleExternalLogic*)((UIntPtr)Unsafe.AsPointer(ref request)));
					return;
				case 5:
					((TeamEntity)(teamEntity7)).ClearPassiveSkill();
					return;
				case 25:
					((BattleScriptComponent)(script)).SetBattleEnd(((request.Flag ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 14:
					((BattleScriptComponent)(script)).ResetRandSeed = ((request.Flag ? ((byte)1) : ((byte)0))) != 0;
					return;
				case 8:
					obj15 = ((Entity)(entity2)).GetComponent<NumericComponent>();
					goto IL_05d2;
				case 15:
					return;
				case 13:
					battleStateComponent = (BattleStateComponent)obj16;
					if (battleStateComponent != null)
					{
						num = 4;
						continue;
					}
					return;
				case 7:
					((BattleScriptComponent)(script)).preBattleType = (EPreBattleType)(request.Arg);
					return;
				case 9:
					return;
				case 26:
				{
					TeamEntity teamEntity8 = BattleExternalLogicSystem.TeamOf((Scene)(scene), (request.TeamId));
					if (teamEntity8 == null)
					{
						teamEntity3 = teamEntity8;
						num = 15;
					}
					else
					{
						teamEntity3 = teamEntity8;
						num = 21;
					}
					continue;
				}
				case 33:
				{
					TeamEntity teamEntity6 = BattleExternalLogicSystem.TeamOf((Scene)(scene), (request.TeamId));
					if (teamEntity6 == null)
					{
						teamEntity7 = teamEntity6;
						num = 10;
					}
					else
					{
						teamEntity7 = teamEntity6;
						num = 5;
					}
					continue;
				}
				case 30:
				{
					TeamEntity teamEntity4 = BattleExternalLogicSystem.TeamOf((Scene)(scene), (request.TeamId));
					if (teamEntity4 == null)
					{
						teamEntity5 = teamEntity4;
						num = 9;
					}
					else
					{
						teamEntity5 = teamEntity4;
						num = 2;
					}
					continue;
				}
				case 23:
					obj15 = null;
					goto IL_05d2;
				case 27:
					((BattleScriptComponent)(script)).DebugPerformLog = ((request.Flag ? ((byte)1) : ((byte)0))) != 0;
					return;
				case 20:
					((BattleScriptComponent)(script)).ScriptType = (VGame.Battle.Model.EScriptType)(request.Arg);
					return;
				case 12:
					((BattleScriptComponent)(script)).DebugStartDistance = (request.Value);
					return;
				case 21:
					((TeamEntity)(teamEntity3)).SwitchTeamState((ETeamState)(request.Arg));
					return;
				case 22:
					((BattleScriptComponent)(script)).AutoReplayOperations = ((request.Flag ? ((byte)1) : ((byte)0))) != 0;
					return;
				case 0:
					((BattleScriptComponent)(script)).ResetTeamAndPosition(((request.Flag ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 19:
				{
					EBattleExternalLogicKind kind = request.Kind;
					switch ((int)kind - (19))
					{
					case 9:
						if (script != null)
						{
							num = 14;
							continue;
						}
						return;
					case 16:
						if (script != null)
						{
							num = 24;
							continue;
						}
						return;
					case 3:
						num = 30;
						continue;
					case 18:
					case 19:
					case 20:
					case 21:
					case 22:
						num = 32;
						continue;
					case 14:
						if (script != null)
						{
							num = 16;
							continue;
						}
						return;
					case 8:
						break;
					case 10:
						if (script != null)
						{
							num = 17;
							continue;
						}
						return;
					case 15:
						if (script != null)
						{
							num = 0;
							continue;
						}
						return;
					case 23:
						num = 6;
						continue;
					case 5:
						if (script != null)
						{
							num = 18;
							continue;
						}
						return;
					case 1:
						num = 26;
						continue;
					case 4:
						if (script != null)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						num = 33;
						continue;
					case 7:
						if (script != null)
						{
							num = 22;
							continue;
						}
						return;
					case 17:
						if (script != null)
						{
							num = 25;
							continue;
						}
						return;
					default:
						return;
					case 12:
						if (script != null)
						{
							num = 27;
							continue;
						}
						return;
					case 24:
						num = 29;
						continue;
					case 0:
						if (script != null)
						{
							num = 7;
							continue;
						}
						return;
					case 6:
						if (script != null)
						{
							num = 20;
							continue;
						}
						return;
					case 13:
						if (script != null)
						{
							num = 12;
							continue;
						}
						return;
					case 25:
						num = 8;
						while (true)
						{
							object obj8;
							object obj13;
							switch (num)
							{
							case 5:
							{
								TeamEntity teamEntity2 = BattleExternalLogicSystem.TeamOf((Scene)(scene), (request.TeamId));
								if (teamEntity2 == null)
								{
									teamEntity = teamEntity2;
									num = 2;
								}
								else
								{
									teamEntity = teamEntity2;
									num = 4;
								}
								break;
							}
							case 0:
								buffViewComponent = (BuffViewComponent)obj12;
								if (buffViewComponent != null)
								{
									num = 6;
									break;
								}
								return;
							case 4:
								obj8 = ((TeamEntity)(teamEntity)).GetCurMainMember();
								goto IL_0756;
							case 1:
								obj13 = null;
								goto IL_0780;
							case 3:
								obj13 = ((Entity)(obj11)).GetComponent<BuffViewComponent>();
								goto IL_0780;
							case 2:
								obj8 = null;
								goto IL_0756;
							default:
								num = ((request.UnitId != 0) ? 9 : 5);
								break;
							case 7:
							{
								object obj9 = obj10;
								if (obj9 == null)
								{
									obj11 = obj9;
									num = 1;
								}
								else
								{
									obj11 = obj9;
									num = 3;
								}
								break;
							}
							case 9:
								obj8 = BattleExternalLogicSystem.OwnerOf((Scene)(scene), in *(BattleExternalLogic*)((UIntPtr)Unsafe.AsPointer(ref request)));
								goto IL_0756;
							case 6:
								{
									BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
									try
									{
										switch (0)
										{
										}
										((BuffViewComponent)(buffViewComponent)).ModifyToken((ETokenType)(request.Id), (request.Arg), (PassiveSkillInstance)(null));
										return;
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
								}
								IL_0756:
								obj10 = obj8;
								num = 7;
								break;
								IL_0780:
								obj12 = obj13;
								num = 0;
								break;
							}
						}
					case 33:
						num = 9;
						goto IL_0821;
					case 27:
						num = 28;
						goto IL_0821;
					case 37:
						num = 13;
						goto IL_0821;
					case 26:
						if (script != null)
						{
							num = 6;
							goto IL_0821;
						}
						return;
					case 44:
						num = 8;
						goto IL_0821;
					case 39:
						num = 27;
						goto IL_0821;
					case 35:
						num = 18;
						goto IL_0821;
					case 29:
						if (script != null)
						{
							num = 30;
							goto IL_0821;
						}
						return;
					case 36:
						num = 19;
						goto IL_0821;
					case 43:
						if (script != null)
						{
							num = 41;
							goto IL_0821;
						}
						return;
					case 30:
						if (script != null)
						{
							num = 44;
							goto IL_0821;
						}
						return;
					case 32:
						num = 38;
						goto IL_0821;
					case 28:
						num = 10;
						goto IL_0821;
					case 31:
						if (script != null)
						{
							num = 15;
							goto IL_0821;
						}
						return;
					case 38:
						num = 50;
						goto IL_0821;
					case 11:
					case 34:
					case 40:
					case 41:
					case 42:
						return;
						IL_0821:
						while (true)
						{
							object obj2;
							HashSet<int> hashSet6;
							object obj;
							HashSet<int> hashSet8;
							int num10;
							object obj6;
							int num7;
							int num9;
							HashSet<int> hashSet;
							int num2;
							switch (num)
							{
							case 49:
								obj2 = ((BattlePlayerComponent)(battlePlayerComponent2)).BattleStateComp;
								goto IL_11b8;
							case 50:
							{
								battlePlayerComponent4 = ((Entity)(scene)).GetComponent<BattlePlayerComponent>();
								now = DateTime.Now;
								int arg = request.Arg;
								if (battlePlayerComponent4 != null)
								{
									num8 = arg;
									obj7 = "[PVP][Round] 收到服务器回合开始 role={0} 已开始={1} {2:00}:{3:00}:{4:00}.{5:000}";
									num = 55;
								}
								else
								{
									num8 = arg;
									obj7 = "[PVP][Round] 收到服务器回合开始 role={0} 已开始={1} {2:00}:{3:00}:{4:00}.{5:000}";
									num = 48;
								}
								break;
							}
							case 33:
								((BattlePlayerComponent)(battlePlayerComponent3)).RoundBegin = (((byte)(0))) != 0;
								return;
							case 2:
								((BattlePlayerComponent)(battlePlayerComponent6)).OpStart((request.Id), (request.Payload as int[]), (request.Arg));
								return;
							case 39:
								Log.Warning((string)(ZString.Format((string)("[PVP][Load] 收到加载进度但没有玩家或对局状态 role={0}"), (request.Arg))));
								return;
							case 43:
								hashSet6 = hashSet7;
								TraceRt.WS((122420415));
								goto IL_1222;
							case 32:
								battleStateComponent4 = (BattleStateComponent)obj3;
								if (battlePlayerComponent != null && battleStateComponent4 != null)
								{
									num = 21;
									break;
								}
								return;
							case 25:
								((BattleStateComponent)(battleStateComponent2)).InitFakeSptName = (string)(request.Text);
								return;
							case 35:
								((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_PvpEndCommandRequested
								{
									vkey = request.Id,
									args = (request.Payload as int[])
								}));
								return;
							case 44:
								battleRecord = request.Payload as BattleRecord;
								if (battleRecord != null)
								{
									num = 3;
									break;
								}
								return;
							case 34:
							{
								((HashSet<int>)(hashSet7)).Clear();
								((BattlePlayerComponent)(battlePlayerComponent)).OpEnd = (((byte)(1))) != 0;
								EventSystem eventSystem = Singleton<EventSystem>.Instance;
								Evt_BattleOpRunStart evt_BattleOpRunStart = default;
								((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_BattleOpRunStart*)((UIntPtr)(&evt_BattleOpRunStart)));
								return;
							}
							case 20:
							{
								EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(scene)).RootDispatcher();
								if (eventDispatcherComponent2 == null)
								{
									eventDispatcherComponent = eventDispatcherComponent2;
									num = 46;
								}
								else
								{
									eventDispatcherComponent = eventDispatcherComponent2;
									num = 35;
								}
								break;
							}
							case 5:
								((TeamComponent)(teamComponent)).SetManualChange((request.Id), (request.Arg), ((request.Flag ? ((byte)1) : ((byte)0))) != 0);
								return;
							case 15:
								((BattleScriptComponent)(script)).ReloadConfigCache();
								return;
							case 22:
								hashSet6 = hashSet4;
								if (TraceRt.On)
								{
									hashSet7 = hashSet6;
									num = 43;
									break;
								}
								goto IL_1222;
							default:
								unit = BattleExternalLogicSystem.OwnerOf((Scene)(scene), in *(BattleExternalLogic*)((UIntPtr)Unsafe.AsPointer(ref request))) as Unit;
								if (unit != null)
								{
									num = 7;
									break;
								}
								return;
							case 52:
								if (((BattleStateComponent)(battleStateComponent4)).IsFrameSyncClientRole((request.Arg)))
								{
									num = 36;
									break;
								}
								return;
							case 4:
								battleStateComponent3 = (BattleStateComponent)obj4;
								num = ((battlePlayerComponent2 == null || battleStateComponent3 == null) ? 39 : 16);
								break;
							case 19:
								battlePlayerComponent = ((Entity)(scene)).GetComponent<BattlePlayerComponent>();
								if (battlePlayerComponent == null)
								{
									obj = null;
									goto IL_11e6;
								}
								num = 37;
								break;
							case 7:
								((BattleScriptComponent)(script)).SetStateTag((Unit)(unit), (EStateTag)(request.Id), ((request.Flag ? ((byte)1) : ((byte)0))) != 0);
								return;
							case 42:
								if (!((IBattleWorkerBridge)(BattleThreadHostGate.Bridge)).InCatchUpWindow((BattleExecutionContext)(((Entity)(scene)).BattleContext())))
								{
									num = 20;
									break;
								}
								return;
							case 40:
								((HashSet<int>)(hashSet2)).Add((num3));
								if (((BattleStateComponent)(battleStateComponent4)).IsFrameSyncBarrierComplete((HashSet<int>)(hashSet4)))
								{
									num = 22;
									break;
								}
								return;
							case 30:
								if (((BattleScriptComponent)(script)).BInBattle)
								{
									num = 51;
									break;
								}
								return;
							case 53:
							{
								BattleStateComponent battleStateComponent5 = battleStateComponent3;
								HashSet<int> hashSet9 = hashSet5;
								SID sID = ((BattleStateComponent)(battleStateComponent3)).MyTeamSid;
								flag2 = ((BattleStateComponent)(battleStateComponent5)).IsFrameSyncRemoteBarrierComplete((HashSet<int>)(hashSet9), (((SID*)((nint)(&sID)))->RoleIndex));
								if (flag2)
								{
									num = 26;
									break;
								}
								goto IL_0f83;
							}
							case 41:
								((BattleScriptComponent)(script)).StartInitFakeSpt();
								return;
							case 1:
								hashSet8 = hashSet3;
								num10 = num4;
								TraceRt.WS((ExprUtility.Multiply((295584239), (-1393375660))));
								goto IL_11d6;
							case 21:
								if (!((BattlePlayerComponent)(battlePlayerComponent)).OpEnd)
								{
									num = 52;
									break;
								}
								return;
							case 55:
								obj6 = obj7;
								num7 = num8;
								num9 = (((BattlePlayerComponent)(battlePlayerComponent4)).RoundBegin ? 1 : 0);
								goto IL_126c;
							case 38:
								if (!((Entity)(scene)).IsRecordReplay())
								{
									num = 42;
									break;
								}
								return;
							case 0:
								return;
							case 29:
								return;
							case 47:
								if (!((BattlePlayerComponent)(battlePlayerComponent4)).RoundBegin)
								{
									num = 23;
									break;
								}
								return;
							case 26:
								((BattlePlayerComponent)(battlePlayerComponent2)).LoadingFinish = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
								goto IL_0f83;
							case 37:
								obj = ((BattlePlayerComponent)(battlePlayerComponent)).BattleStateComp;
								goto IL_11e6;
							case 10:
								BattleExternalLogicSystem.SetFakeTurnEarly((BattleScriptComponent)(script), (request.Arg));
								return;
							case 12:
								((BattleScriptComponent)(script)).OnBattleEnd((BPDef.BattleEnd));
								return;
							case 13:
							{
								BattlePlayerComponent battlePlayerComponent5 = ((Entity)(scene)).GetComponent<BattlePlayerComponent>();
								if (battlePlayerComponent5 == null)
								{
									battlePlayerComponent6 = battlePlayerComponent5;
									num = 0;
								}
								else
								{
									battlePlayerComponent6 = battlePlayerComponent5;
									num = 2;
								}
								break;
							}
							case 31:
								hashSet8 = hashSet5;
								num10 = request.Arg;
								if (TraceRt.On)
								{
									num4 = num10;
									hashSet3 = hashSet8;
									num = 1;
									break;
								}
								goto IL_11d6;
							case 45:
							{
								DateTime now2 = DateTime.Now;
								Log.Info((string)(ZString.Format((string)("[PVP][Load] 收到加载进度 role={0} 计入={1} 已到={2} 齐={3} {4:00}:{5:00}:{6:00}.{7:000}"), (request.Arg), ((flag ? ((byte)1) : ((byte)0))) != 0, (string)(BattleExternalLogicSystem.JoinRoleIds((HashSet<int>)(hashSet5))), ((flag2 ? ((byte)1) : ((byte)0))) != 0, (now2.Hour), (now2.Minute), (now2.Second), (now2.Millisecond))));
								return;
							}
							case 46:
								return;
							case 54:
								((TeamComponent)(teamComponent3)).SetManualInput(((request.Flag ? ((byte)1) : ((byte)0))) != 0);
								return;
							case 48:
								obj6 = obj7;
								num7 = num8;
								num9 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_126c;
							case 23:
							{
								((BattlePlayerComponent)(battlePlayerComponent4)).RoundBegin = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
								int[] array = request.Payload as int[];
								BattlePlayerComponentSystem.RoundBegin((BattlePlayerComponent)(battlePlayerComponent4), (request.Id), (array), (request.Arg));
								((IBattleSessionHost)(BattleThreadHostGate.Session)).RequestControlStart((Scene)(scene));
								return;
							}
							case 28:
							{
								TeamComponent teamComponent2 = ((Entity)(scene)).GetComponent<TeamComponent>();
								if (teamComponent2 == null)
								{
									teamComponent3 = teamComponent2;
									num = 29;
								}
								else
								{
									teamComponent3 = teamComponent2;
									num = 54;
								}
								break;
							}
							case 27:
								battlePlayerComponent3 = ((Entity)(scene)).GetComponent<BattlePlayerComponent>();
								if (battlePlayerComponent3 != null)
								{
									num = 17;
									break;
								}
								return;
							case 14:
								Log.Info((string)(ZString.Format((string)(obj5), (num5), (((byte)num6)) != 0, (now.Hour), (now.Minute), (now.Second), (now.Millisecond))));
								if (battlePlayerComponent4 != null)
								{
									num = 47;
									break;
								}
								return;
							case 16:
								hashSet5 = ((BattlePlayerComponent)(battlePlayerComponent2)).LoadingPlayerSet;
								flag = ((HashSet<int>)(((BattleStateComponent)(battleStateComponent3)).FrameSyncClientRoleIds)).Contains((request.Arg));
								if (flag)
								{
									num = 31;
									break;
								}
								goto IL_10b3;
							case 17:
								if (((BattlePlayerComponent)(battlePlayerComponent3)).RoundBegin)
								{
									num = 33;
									break;
								}
								return;
							case 51:
								if (!((BattleScriptComponent)(script)).BattleEnded)
								{
									num = 12;
									break;
								}
								return;
							case 36:
								hashSet4 = ((BattlePlayerComponent)(battlePlayerComponent)).PlayerSet;
								hashSet = hashSet4;
								num2 = request.Arg;
								if (TraceRt.On)
								{
									num3 = num2;
									hashSet2 = hashSet;
									num = 24;
									break;
								}
								goto IL_1204;
							case 9:
								teamComponent = ((Entity)(scene)).GetComponent<TeamComponent>();
								if (teamComponent != null)
								{
									num = 5;
									break;
								}
								return;
							case 18:
								battlePlayerComponent2 = ((Entity)(scene)).GetComponent<BattlePlayerComponent>();
								if (battlePlayerComponent2 != null)
								{
									num = 49;
									break;
								}
								obj2 = null;
								goto IL_11b8;
							case 11:
								((HashSet<int>)(hashSet3)).Add((num4));
								goto IL_10b3;
							case 3:
								((BattleScriptComponent)(script)).StartReBattle((string)(request.Text), (BattleRecord)(battleRecord));
								return;
							case 24:
								hashSet = hashSet2;
								num2 = num3;
								TraceRt.WS((462136880));
								goto IL_1204;
							case 8:
								{
									battleStateComponent2 = ((Entity)(scene)).GetComponent<BattleStateComponent>();
									if (battleStateComponent2 != null)
									{
										num = 25;
										break;
									}
									return;
								}
								IL_11e6:
								obj3 = obj;
								num = 32;
								break;
								IL_1204:
								num3 = num2;
								hashSet2 = hashSet;
								num = 40;
								break;
								IL_11b8:
								obj4 = obj2;
								num = 4;
								break;
								IL_10b3:
								num = 53;
								break;
								IL_1222:
								hashSet7 = hashSet6;
								num = 34;
								break;
								IL_126c:
								num6 = num9;
								num5 = num7;
								obj5 = obj6;
								num = 14;
								break;
								IL_11d6:
								num4 = num10;
								hashSet3 = hashSet8;
								num = 11;
								break;
								IL_0f83:
								num = 45;
								break;
							}
						}
					}
					if (script != null)
					{
						num = 11;
						continue;
					}
					obj14 = null;
					goto IL_05a8;
				}
				case 4:
					((BattleStateComponent)(battleStateComponent)).Seed = (request.Arg);
					return;
				case 24:
					((BattleScriptComponent)(script)).StartDirectorSkill((request.TeamId), (request.Id));
					return;
				case 28:
					{
						BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
						try
						{
							switch (0)
							{
							}
							((NumericComponent)(numericComponent)).Modify((ENumericId)(request.Id), (request.Value));
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_05a8:
					obj16 = obj14;
					num = 13;
					continue;
					IL_05d2:
					obj17 = obj15;
					num = 31;
					continue;
				}
				break;
			}
			TraceRt.E0((451215764));
			goto IL_0140;
		}

		private static void ApplyRoundTable(BattleComponent battle, in BattleExternalLogic request)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_00ac;
			IL_00ac:
			num = 1;
			goto IL_0008;
			IL_0008:
			EBattleRoundTableDebugCamp arg = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((BattleRoundTableDebugState)(((BattleComponent)(battle)).RoundTable)).Clear((EBattleRoundTableDebugCamp)((int)arg));
					return;
				case 1:
					if (battle == null)
					{
						return;
					}
					num = 2;
					continue;
				case 0:
					((BattleRoundTableDebugState)(((BattleComponent)(battle)).RoundTable)).TrySetResult((EBattleRoundTableDebugCamp)((int)arg), (EAttackResult)(request.Id));
					return;
				case 5:
					((BattleRoundTableDebugState)(((BattleComponent)(battle)).RoundTable)).ClearSuppressed((EBattleRoundTableDebugCamp)((int)arg));
					return;
				case 2:
				{
					arg = (EBattleRoundTableDebugCamp)request.Arg;
					EBattleExternalLogicKind kind = request.Kind;
					switch ((int)kind - 37)
					{
					case 0:
						num = 0;
						break;
					case 2:
						num = 4;
						break;
					case 3:
						num = 5;
						break;
					default:
						return;
					case 4:
						num = 7;
						break;
					case 1:
						num = 6;
						break;
					}
					continue;
				}
				case 6:
					((BattleRoundTableDebugState)(((BattleComponent)(battle)).RoundTable)).SetSuppressed((EBattleRoundTableDebugCamp)((int)arg), (EAttackResult)(request.Id), ((request.Flag ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 7:
					((BattleRoundTableDebugState)(((BattleComponent)(battle)).RoundTable)).ClearAll();
					return;
				}
				break;
			}
			TraceRt.E0((100202381));
			goto IL_00ac;
		}

		private unsafe static void SetNumericModifier(Scene scene, in BattleExternalLogic request)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_0116;
			IL_0116:
			num = 11;
			goto IL_000c;
			IL_000c:
			Entity entity2 = default;
			int num2 = default;
			List<Unit> list = default;
			Unit unit2 = default;
			object obj4 = default;
			ENumericId id = default;
			ENumericPart arg = default;
			TeamEntity teamEntity = default;
			object obj3 = default;
			while (true)
			{
				object obj;
				object obj2;
				switch (num)
				{
				case 5:
					obj = ((Entity)(entity2)).GetComponent<NumericComponent>();
					goto IL_01d9;
				case 10:
					if (num2 >= list.Count)
					{
						return;
					}
					num = 3;
					continue;
				case 1:
				{
					Entity entity = BattleExternalLogicSystem.OwnerOf((Scene)(scene), in *(BattleExternalLogic*)((UIntPtr)Unsafe.AsPointer(ref request)));
					if (entity == null)
					{
						entity2 = entity;
						num = 7;
					}
					else
					{
						entity2 = entity;
						num = 5;
					}
					continue;
				}
				case 0:
					obj2 = ((Entity)(unit2)).GetComponent<NumericComponent>();
					goto IL_0203;
				case 8:
					BattleExternalLogicSystem.SetDebugModifier((NumericComponent)(obj4), (ENumericId)((int)id), (ENumericPart)((int)arg), (request.Value));
					return;
				case 11:
					id = (ENumericId)request.Id;
					arg = (ENumericPart)request.Arg;
					num = ((request.UnitId == 0) ? 12 : 1);
					continue;
				case 3:
				{
					Unit unit = list[num2];
					if (unit == null)
					{
						unit2 = unit;
						num = 6;
					}
					else
					{
						unit2 = unit;
						num = 0;
					}
					continue;
				}
				case 12:
					teamEntity = BattleExternalLogicSystem.TeamOf((Scene)(scene), (request.TeamId));
					if (teamEntity != null)
					{
						num = 9;
						continue;
					}
					return;
				case 9:
					list = ((TeamEntity)(teamEntity)).TeamMember;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0095;
				case 2:
					BattleExternalLogicSystem.SetDebugModifier((NumericComponent)(obj3), (ENumericId)((int)id), (ENumericPart)((int)arg), (request.Value));
					num2 += 1;
					goto IL_0095;
				case 6:
					obj2 = null;
					goto IL_0203;
				case 7:
					{
						obj = null;
						goto IL_01d9;
					}
					IL_0095:
					num = 10;
					continue;
					IL_0203:
					obj3 = obj2;
					num = 2;
					continue;
					IL_01d9:
					obj4 = obj;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((201149466));
			goto IL_0116;
		}

		private unsafe static void SetDebugModifier(NumericComponent numeric, ENumericId nid, ENumericPart part, FP value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0009;
			}
			goto IL_0041;
			IL_0041:
			num = 5;
			goto IL_0009;
			IL_0009:
			ModifierHandle modifierHandle = default;
			int num3 = default;
			Dictionary<int, ModifierHandle> dictionary2 = default;
			ModifierHandle value2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((NumericComponent)(numeric)).ClearDebugModifiers();
					goto IL_004a;
				case 3:
					if (((NumericComponent)(numeric)).Cleared)
					{
						num = 0;
						continue;
					}
					goto IL_004a;
				case 1:
					if (((Entity)(numeric)).IsDisposed)
					{
						return;
					}
					num = 3;
					continue;
				case 5:
					if (numeric == null)
					{
						return;
					}
					num = 1;
					continue;
				case 2:
					{
						Dictionary<int, ModifierHandle> dictionary = ((NumericComponent)(numeric)).GetOrCreateDebugModifiers();
						int num2 = ExprUtility.Add(((int)nid * 8), ((int)part));
						BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)(1))));
						try
						{
							num = 1;
							while (true)
							{
								Dictionary<int, ModifierHandle> dictionary3;
								int num4;
								ModifierHandle modifierHandle2;
								switch (num)
								{
								case 3:
									dictionary3 = dictionary;
									num4 = num2;
									modifierHandle2 = ((NumericComponent)(numeric)).ForceModifyPart((ENumericId)((int)nid), (ENumericPart)((int)part), (value));
									if (TraceRt.On)
									{
										modifierHandle = modifierHandle2;
										num3 = num4;
										dictionary2 = dictionary3;
										num = 2;
										break;
									}
									goto IL_01c9;
								case 4:
								{
									NumericInfoArray numericInfoArray = ((NumericComponent)(numeric)).NumericInfos;
									((NumericInfo)((*(NumericInfoArray*)((nint)(&numericInfoArray)))[(value2.NumericId)])).ModifyModifier((value2), (value));
									return;
								}
								default:
									num = (dictionary.TryGetValue(num2, out value2) ? 4 : 3);
									break;
								case 2:
									dictionary3 = dictionary2;
									num4 = num3;
									modifierHandle2 = modifierHandle;
									TraceRt.WS((59120718));
									goto IL_01c9;
								case 0:
									{
										dictionary2[num3] = modifierHandle;
										return;
									}
									IL_01c9:
									modifierHandle = modifierHandle2;
									num3 = num4;
									dictionary2 = dictionary3;
									num = 0;
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_004a:
					num = 2;
					continue;
				}
				break;
			}
			int num5 = 36614717;
			long serializedValue = value._serializedValue;
			TraceRt.E1((num5), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
			goto IL_0041;
		}

		private static void SetFakeTurnEarly(BattleScriptComponent script, int turnIndex)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_00b6;
			IL_00b6:
			num = 2;
			goto IL_0008;
			IL_0008:
			List<FakeBattleTurnInfo> turnList = default;
			FakeBattleTurnInfo fakeBattleTurnInfo = default;
			int num2 = default;
			List<FakeBattleTurnInfo> list = default;
			while (true)
			{
				List<FakeBattleTurnInfo> list2;
				int num3;
				FakeBattleTurnInfo fakeBattleTurnInfo2;
				switch (num)
				{
				case 0:
					turnList = ((BattleScriptComponent)(script)).FakeScript.turnList;
					if ((uint)turnIndex >= (uint)turnList.Count)
					{
						return;
					}
					num = 4;
					continue;
				case 4:
				{
					FakeBattleTurnInfo fakeBattleTurnInfo3 = turnList[turnIndex];
					fakeBattleTurnInfo3.bStartEarly = (byte)(1) != 0;
					fakeBattleTurnInfo3.StartFrame = ExprUtility.Subtract((((BattleScriptComponent)(script)).curFrame), (((BattleScriptComponent)(script)).fakeTurnStartFrame));
					list2 = turnList;
					num3 = turnIndex;
					fakeBattleTurnInfo2 = fakeBattleTurnInfo3;
					if (TraceRt.On)
					{
						fakeBattleTurnInfo = fakeBattleTurnInfo2;
						num2 = num3;
						list = list2;
						num = 6;
						continue;
					}
					goto IL_0145;
				}
				case 1:
					if (!((BattleScriptComponent)(script)).bFake)
					{
						return;
					}
					num = 0;
					continue;
				case 2:
					if (script == null)
					{
						return;
					}
					num = 1;
					continue;
				case 6:
					list2 = list;
					num3 = num2;
					fakeBattleTurnInfo2 = fakeBattleTurnInfo;
					TraceRt.WS((90756682));
					goto IL_0145;
				case 3:
					{
						list[num2] = fakeBattleTurnInfo;
						return;
					}
					IL_0145:
					fakeBattleTurnInfo = fakeBattleTurnInfo2;
					num2 = num3;
					list = list2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E1((0x17B73817 ^ 451109411), (turnIndex));
			goto IL_00b6;
		}

		private static void ApplyTeamData(Scene scene, BattleScriptComponent script, in BattleExternalLogic request)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_000c;
			}
			goto IL_0254;
			IL_0254:
			num = 11;
			goto IL_000c;
			IL_000c:
			BattleExecutionContext battleExecutionContext = default;
			bool flag = default;
			EBattleTeamApply eBattleTeamApply = default;
			TeamSaveData teamSaveData = default;
			TeamEntity teamEntity = default;
			IBattleWorldOutput battleWorldOutput2 = default;
			while (true)
			{
				switch (num)
				{
				case 13:
				{
					BattleExecutionContext battleExecutionContext2 = ((Entity)(scene)).BattleContext();
					if (battleExecutionContext2 == null)
					{
						battleExecutionContext = battleExecutionContext2;
						num = 6;
					}
					else
					{
						battleExecutionContext = battleExecutionContext2;
						num = 4;
					}
					continue;
				}
				case 3:
				case 6:
					num = 0;
					continue;
				case 0:
					flag = ((uint)eBattleTeamApply & (uint)8) > (uint)(0);
					num = ((ExprUtility.And(((int)eBattleTeamApply), (2)) == 0) ? 15 : 16);
					continue;
				case 7:
					teamSaveData = ((TeamEntity)(teamEntity)).SaveData;
					if (request.SaveData != null && teamSaveData != null)
					{
						num = 9;
						continue;
					}
					goto IL_0116;
				case 16:
					if (BattleExternalLogicSystem.CheckEnabled((BattleScriptComponent)(script)))
					{
						num = 5;
						continue;
					}
					return;
				case 9:
					((TeamSaveData)(teamSaveData)).CopyFrom((TeamSaveData)(request.SaveData));
					goto IL_0116;
				case 8:
					((TeamEntity)(teamEntity)).RebuildTeamTemporary(((flag ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 15:
					if (((uint)eBattleTeamApply & (uint)(4)) != 0)
					{
						num = 1;
						continue;
					}
					return;
				case 2:
					((IBattleWorldOutput)(battleWorldOutput2)).MarkTeamDataChanged((((TeamEntity)(teamEntity)).TeamId));
					goto case 3;
				case 4:
				{
					IBattleWorldOutput battleWorldOutput = ((BattleExecutionContext)(battleExecutionContext)).World;
					if (battleWorldOutput == null)
					{
						battleWorldOutput2 = battleWorldOutput;
						num = 3;
					}
					else
					{
						battleWorldOutput2 = battleWorldOutput;
						num = 2;
					}
					continue;
				}
				case 14:
					eBattleTeamApply = (EBattleTeamApply)request.Arg;
					if (((uint)eBattleTeamApply & (uint)(1)) != 0)
					{
						num = 12;
						continue;
					}
					goto IL_026c;
				case 11:
					teamEntity = BattleExternalLogicSystem.TeamOf((Scene)(scene), (request.TeamId));
					if (teamEntity != null)
					{
						num = 7;
						continue;
					}
					return;
				case 5:
					((TeamEntity)(teamEntity)).RebuildTeam(((flag ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 1:
					if (BattleExternalLogicSystem.CheckEnabled((BattleScriptComponent)(script)))
					{
						num = 8;
						continue;
					}
					return;
				case 12:
					{
						((TeamEntity)(teamEntity)).FreshBackUpData();
						goto IL_026c;
					}
					IL_026c:
					num = 13;
					continue;
					IL_0116:
					num = 14;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-188160483), (364644269))));
			goto IL_0254;
		}

		private static void SetTactic(Scene scene, in BattleExternalLogic request)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0076;
			IL_0076:
			num = 2;
			goto IL_000b;
			IL_000b:
			TeamEntity teamEntity = default;
			List<TacticInfo> list3 = default;
			TacticInfo tacticInfo2 = default;
			int num3 = default;
			List<TacticInfo> list2 = default;
			List<TacticInfo> list4 = default;
			while (true)
			{
				List<TacticInfo> list5;
				List<TacticInfo> list;
				int num2;
				TacticInfo tacticInfo;
				switch (num)
				{
				case 7:
					list5 = ((TeamEntity)(teamEntity)).TacticList;
					goto IL_01b3;
				case 5:
					list = list3;
					num2 = request.Arg;
					tacticInfo = request.Tactic;
					if (TraceRt.On)
					{
						tacticInfo2 = tacticInfo;
						num3 = num2;
						list2 = list;
						num = 0;
						continue;
					}
					goto IL_01d1;
				case 10:
					list2[num3] = tacticInfo2;
					goto IL_018b;
				case 8:
					((EventDispatcherComponent)(((Entity)(((Entity)(teamEntity)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_FreashTactic
					{
						team = teamEntity,
						TeamId = ((TeamEntity)(teamEntity)).TeamId
					}));
					return;
				case 9:
					list5 = ((TeamEntity)(teamEntity)).BackUpTacticList;
					goto IL_01b3;
				case 6:
					list3 = list4;
					if ((uint)request.Arg < (uint)list3.Count)
					{
						num = 5;
						continue;
					}
					goto IL_018b;
				case 2:
					teamEntity = BattleExternalLogicSystem.TeamOf((Scene)(scene), (request.TeamId));
					if (teamEntity != null)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					num = (request.Flag ? 9 : 7);
					continue;
				case 4:
					if (request.Flag2)
					{
						num = 8;
						continue;
					}
					return;
				case 0:
					{
						list = list2;
						num2 = num3;
						tacticInfo = tacticInfo2;
						TraceRt.WS((497677495));
						goto IL_01d1;
					}
					IL_018b:
					num = 4;
					continue;
					IL_01b3:
					list4 = list5;
					num = 6;
					continue;
					IL_01d1:
					tacticInfo2 = tacticInfo;
					num3 = num2;
					list2 = list;
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((519819728));
			goto IL_0076;
		}

		private static void RemoveBuff(BuffComponent buffComp, int buffConfigId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_00c0;
			IL_00c0:
			num = 7;
			goto IL_000c;
			IL_000c:
			SimpleBuff simpleBuff = default;
			List<SimpleBuff> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (simpleBuff.buffConfigId == buffConfigId)
					{
						num = 0;
						continue;
					}
					goto IL_01a6;
				case 1:
					if (simpleBuff.graph != null)
					{
						num = 6;
						continue;
					}
					goto IL_01a6;
				case 7:
					if (buffComp != null)
					{
						num = 4;
						continue;
					}
					return;
				case 5:
					simpleBuff = list[num2];
					if (simpleBuff != null)
					{
						num = 1;
						continue;
					}
					goto IL_01a6;
				case 3:
					list = ((BuffComponent)(buffComp)).Buffs;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01bf;
				case 4:
					if (!((Entity)(buffComp)).IsDisposed)
					{
						num = 3;
						continue;
					}
					return;
				case 0:
					{
						BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)(1))));
						try
						{
							switch (0)
							{
							}
							((BuffComponent)(buffComp)).RemoveBuff((SimpleBuff)(simpleBuff));
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_01bf:
					num = 1;
					goto IL_0195;
					IL_01a6:
					num = 0;
					goto IL_0195;
					IL_0195:
					switch (num)
					{
					case 1:
						goto IL_01c8;
					}
					num2 += 1;
					goto IL_01bf;
					IL_01c8:
					if (num2 < list.Count)
					{
						num = 5;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Xor((-487380345), (-410065981))), (buffConfigId));
			goto IL_00c0;
		}

		private static bool CheckEnabled(BattleScriptComponent script)
		{
			int num;
			if (script != null)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((BattleScriptComponent)(script)).BattleEnded)
					{
						break;
					}
					num = 1;
					continue;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					if (((BattleScriptComponent)(script)).IsInBattle())
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					Log.Error((string)("非法调用战斗接口"));
					return (byte)(0) != 0;
				}
				break;
			}
			goto IL_0020;
		}

		private static TeamEntity TeamOf(Scene scene, int teamId)
		{
			int num = 0;
			TeamEntity teamEntity = default;
			TeamComponent teamComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					if (!((Entity)(teamEntity)).IsDisposed)
					{
						return teamEntity;
					}
					break;
				default:
				{
					TeamComponent teamComponent2 = ((Entity)(scene)).GetComponent<TeamComponent>();
					if (teamComponent2 == null)
					{
						teamComponent = teamComponent2;
						num = 4;
					}
					else
					{
						teamComponent = teamComponent2;
						num = 3;
					}
					continue;
				}
				case 3:
					obj2 = ((TeamComponent)(teamComponent)).GetTeamByTeamID((teamId));
					goto IL_007f;
				case 4:
					obj2 = null;
					goto IL_007f;
				case 1:
					{
						teamEntity = (TeamEntity)obj;
						if (teamEntity != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_007f:
					obj = obj2;
					num = 1;
					continue;
				}
				break;
			}
			return null;
		}

		private static Entity OwnerOf(Scene scene, in BattleExternalLogic request)
		{
			int num = 2;
			Unit unit = default;
			UnitComponent unitComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = null;
					goto IL_00b7;
				case 4:
					if (!((Entity)(unit)).IsDisposed)
					{
						return unit;
					}
					goto IL_0075;
				case 6:
					obj = ((UnitComponent)(unitComponent)).Get((request.UnitId));
					goto IL_00b7;
				case 1:
					unit = (Unit)obj2;
					if (unit != null)
					{
						num = 4;
						break;
					}
					goto IL_0075;
				case 5:
				{
					UnitComponent unitComponent2 = ((Entity)(scene)).GetComponent<UnitComponent>();
					if (unitComponent2 == null)
					{
						unitComponent = unitComponent2;
						num = 0;
					}
					else
					{
						unitComponent = unitComponent2;
						num = 6;
					}
					break;
				}
				default:
					num = ((request.UnitId == 0) ? 3 : 5);
					break;
				case 3:
					{
						return BattleExternalLogicSystem.TeamOf((Scene)(scene), (request.TeamId));
					}
					IL_00b7:
					obj2 = obj;
					num = 1;
					break;
					IL_0075:
					return null;
				}
			}
		}

		private unsafe static void EnterPreBattleView(Scene scene, BattleScriptComponent script)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_00da;
			IL_00da:
			num = 10;
			goto IL_000c;
			IL_000c:
			TeamComponent teamComponent2 = default;
			int num3 = default;
			List<TeamEntity> list = default;
			int num2 = default;
			TeamEntity teamEntity = default;
			EInputKey eInputKey = default;
			bool flag = default;
			EPreBattleType ePreBattleType = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 8:
					obj = ((TeamComponent)(teamComponent2)).GetLocalMyTeam();
					goto IL_030d;
				case 1:
					num = ((num3 < list.Count) ? 3 : 14);
					continue;
				case 13:
					num2 = ((BattleScriptComponent)(script)).TryFindPreBattleBonusScene((TeamEntity)(teamEntity));
					num = ((num2 == -1) ? 16 : 6);
					continue;
				case 6:
					((TeamEntity)(teamEntity)).BonusSceneId = (num2);
					eInputKey = (EInputKey)(35);
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0179;
				case 16:
					((BattleScriptComponent)(script)).preBattleType = (EPreBattleType)(ExprUtility.Xor((-2097817526), (-2097817525)));
					eInputKey = (EInputKey)329;
					goto IL_0179;
				case 5:
					((BattleScriptComponent)(script)).KeyInput((EInputKey)((int)eInputKey), (((byte)(1))) != 0, (TeamEntity)(teamEntity), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0125;
				case 10:
					if (script == null)
					{
						return;
					}
					num = 12;
					continue;
				case 2:
					eInputKey = (EInputKey)329;
					goto IL_0179;
				case 9:
					eInputKey = (EInputKey)(0);
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					ePreBattleType = ((BattleScriptComponent)(script)).preBattleType;
					num = ((ePreBattleType != (EPreBattleType)(1)) ? 7 : 2);
					continue;
				case 12:
					list = ((BattleScriptComponent)(script)).BattleTeamList;
					num3 = 0;
					goto IL_0294;
				case 3:
				{
					TeamEntity teamEntity2 = list[num3];
					((TeamEntity)(teamEntity2)).SwitchTeamState((ETeamState)(ExprUtility.Multiply((-1691519837), (0))));
					((TeamEntity)(teamEntity2)).ResetTeamPositionAndFSM();
					((TeamEntity)(teamEntity2)).SetViewForce((-1));
					num3 += 1;
					goto IL_0294;
				}
				case 7:
					if (ePreBattleType != (EPreBattleType)2)
					{
						goto IL_0179;
					}
					num = 13;
					continue;
				case 14:
				{
					TeamComponent teamComponent = ((Entity)(scene)).GetComponent<TeamComponent>();
					if (teamComponent == null)
					{
						teamComponent2 = teamComponent;
						num = 15;
					}
					else
					{
						teamComponent2 = teamComponent;
						num = 8;
					}
					continue;
				}
				case 11:
					teamEntity = (TeamEntity)obj2;
					if (teamEntity != null)
					{
						num = 9;
						continue;
					}
					goto IL_0125;
				case 15:
					obj = null;
					goto IL_030d;
				case 0:
					{
						EventSystem eventSystem = Singleton<EventSystem>.Instance;
						Scene scene2 = ((Entity)(script)).CurrentScene();
						Evt_SetPreBattleUIHasStory evt_SetPreBattleUIHasStory = new Evt_SetPreBattleUIHasStory
						{
							bHasStory = (((BattleScriptComponent)(script)).preBattleType == (EPreBattleType)2)
						};
						((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene2), in *(Evt_SetPreBattleUIHasStory*)((UIntPtr)(&evt_SetPreBattleUIHasStory)));
						return;
					}
					IL_0179:
					if (eInputKey != EInputKey.None)
					{
						num = 5;
						continue;
					}
					goto IL_0125;
					IL_0125:
					num = 0;
					continue;
					IL_0294:
					num = 1;
					continue;
					IL_030d:
					obj2 = obj;
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E0((0x4070AFB0 ^ 1100165223));
			goto IL_00da;
		}

		private static void ShowcaseFormation(Scene scene, BattleScriptComponent script)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_0009;
			}
			goto IL_00d6;
			IL_00d6:
			num = 3;
			goto IL_0009;
			IL_0009:
			List<TeamEntity> list = default;
			object obj2 = default;
			TeamEntity teamEntity = default;
			int num2 = default;
			TeamComponent teamComponent = default;
			TeamInputComponent teamInputComponent = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					if (!BattleExternalLogicSystem.CheckEnabled((BattleScriptComponent)(script)))
					{
						return;
					}
					num = 4;
					continue;
				case 5:
					list = (List<TeamEntity>)obj2;
					if (list == null)
					{
						return;
					}
					num = 0;
					continue;
				case 8:
					if (((TeamEntity)(teamEntity)).TeamMember.Count != 0)
					{
						num = 1;
						continue;
					}
					goto case 2;
				case 13:
					num2 += 1;
					goto IL_0147;
				case 7:
					if (num2 >= list.Count)
					{
						return;
					}
					num = 9;
					continue;
				case 4:
				{
					TeamComponent teamComponent2 = ((Entity)(scene)).GetComponent<TeamComponent>();
					if (teamComponent2 == null)
					{
						teamComponent = teamComponent2;
						num = 10;
					}
					else
					{
						teamComponent = teamComponent2;
						num = 6;
					}
					continue;
				}
				case 2:
					num = 13;
					continue;
				case 1:
				{
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(scene), (new Evt_ChangeTeamState
					{
						Team = teamEntity
					}));
					TeamInputComponent teamInputComponent2 = ((Entity)(teamEntity)).GetComponent<TeamInputComponent>();
					if (teamInputComponent2 == null)
					{
						teamInputComponent = teamInputComponent2;
						num = 2;
					}
					else
					{
						teamInputComponent = teamInputComponent2;
						num = 11;
					}
					continue;
				}
				case 0:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0147;
				case 9:
					teamEntity = list[num2];
					if (teamEntity != null)
					{
						num = 8;
						continue;
					}
					goto case 2;
				case 6:
					obj = ((TeamComponent)(teamComponent)).TeamList;
					goto IL_0231;
				case 10:
					obj = null;
					goto IL_0231;
				case 11:
					{
						((TeamInputComponent)(teamInputComponent)).SetInputValue((EInputKey)(0x766C37C8 ^ 1986803335), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						goto case 2;
					}
					IL_0231:
					obj2 = obj;
					num = 5;
					continue;
					IL_0147:
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((115215339));
			goto IL_00d6;
		}

		private unsafe static void SetShowcasePositions(Scene scene, BattleScriptComponent script, in BattleExternalLogic request)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000c;
			}
			goto IL_009d;
			IL_009d:
			num = 11;
			goto IL_000c;
			IL_000c:
			bool flag = default;
			int num2 = default;
			UnitComponent unitComponent = default;
			Unit unit = default;
			MotionAccumulateComponent motionAccumulateComponent = default;
			ShowcaseUnitPosition[] array = default;
			int num4 = default;
			int arg = default;
			int num3 = default;
			Unit unit2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				int num5;
				switch (num)
				{
				case 20:
					flag = (byte)num2 != 0;
					unitComponent = ((Entity)(scene)).GetComponent<UnitComponent>();
					if (flag)
					{
						num = 15;
						continue;
					}
					goto IL_00d8;
				case 2:
					if (((Entity)(unit)).GetComponent<PhysicsComponent>() != null)
					{
						num = 22;
						continue;
					}
					goto IL_0359;
				case 12:
					((MotionAccumulateComponent)(motionAccumulateComponent)).StartPositionTransition((array[num4].Position), (arg));
					goto IL_029e;
				case 1:
					if (((Entity)(unit)).GetComponent<MotionAccumulateComponent>() == null)
					{
						goto IL_0359;
					}
					goto IL_0388;
				case 8:
					if (((BattleScriptComponent)(script)).preBattleType == (EPreBattleType)3)
					{
						num = 7;
						continue;
					}
					goto IL_00cc;
				case 21:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 2;
						continue;
					}
					goto IL_0359;
				case 18:
					obj2 = ((UnitComponent)(unitComponent)).Get((array[num3].LogicId));
					goto IL_043b;
				case 11:
					array = request.Payload as ShowcaseUnitPosition[];
					arg = request.Arg;
					if (script != null)
					{
						num = 8;
						continue;
					}
					goto IL_00cc;
				case 3:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_00d8;
				case 13:
					num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_007c;
				case 23:
					if (num4 < array.Length)
					{
						num = 4;
						continue;
					}
					goto IL_02b6;
				case 6:
					num5 = ((((arg < 0) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_042d;
				case 15:
					num3 = 0;
					goto IL_0329;
				case 22:
					if (arg > 0)
					{
						num = 1;
						continue;
					}
					goto IL_0388;
				case 5:
					if (num3 >= array.Length)
					{
						goto IL_00d8;
					}
					if (unitComponent == null)
					{
						obj2 = null;
						goto IL_043b;
					}
					num = 18;
					continue;
				case 19:
					((PhysicsComponent)(((Entity)(unit2)).GetComponent<PhysicsComponent>())).SetPosition((array[num4].Position), (((byte)(1))) != 0);
					goto IL_029e;
				case 0:
					num5 = 0;
					goto IL_042d;
				case 17:
					((MotionAccumulateComponent)(motionAccumulateComponent)).CancelPositionTransition();
					goto IL_00e0;
				case 14:
					num4 = 0;
					goto IL_007c;
				case 4:
					unit2 = ((UnitComponent)(unitComponent)).Get((array[num4].LogicId));
					motionAccumulateComponent = ((Entity)(unit2)).GetComponent<MotionAccumulateComponent>();
					if (arg > 0)
					{
						num = 12;
						continue;
					}
					if (motionAccumulateComponent != null)
					{
						num = 17;
						continue;
					}
					goto IL_00e0;
				case 24:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0329;
				case 16:
					unit = (Unit)obj;
					if (unit != null)
					{
						num = 21;
						continue;
					}
					goto IL_0359;
				case 7:
					if (!((BattleScriptComponent)(script)).RealStartBattleStarted && array != null)
					{
						num = 6;
						continue;
					}
					goto IL_00cc;
				case 10:
					{
						EventSystem eventSystem = Singleton<EventSystem>.Instance;
						Evt_ShowcasePositionsApplied evt_ShowcasePositionsApplied = new Evt_ShowcasePositionsApplied
						{
							RequestId = request.Id,
							Done = flag
						};
						((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_ShowcasePositionsApplied*)((UIntPtr)(&evt_ShowcasePositionsApplied)));
						return;
					}
					IL_02b6:
					num = 10;
					continue;
					IL_00cc:
					num = 0;
					continue;
					IL_00e0:
					num = 19;
					continue;
					IL_0388:
					num = 24;
					continue;
					IL_029e:
					num = 13;
					continue;
					IL_0329:
					num = 5;
					continue;
					IL_042d:
					num2 = num5;
					num = 20;
					continue;
					IL_00d8:
					if (flag)
					{
						num = 14;
						continue;
					}
					goto IL_02b6;
					IL_007c:
					num = 23;
					continue;
					IL_0359:
					num = 3;
					continue;
					IL_043b:
					obj = obj2;
					num = 16;
					continue;
				}
				break;
			}
			TraceRt.E0((269421268));
			goto IL_009d;
		}

		private unsafe static void ShowcaseAlign(Scene scene, in BattleExternalLogic request)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				bool done = BattleExternalLogicSystem.AlignShowcase((TeamEntity)(BattleExternalLogicSystem.TeamOf((Scene)(scene), (request.TeamId))), (TeamEntity)(BattleExternalLogicSystem.TeamOf((Scene)(scene), (request.Arg))));
				EventSystem eventSystem = Singleton<EventSystem>.Instance;
				Evt_ShowcaseAligned evt_ShowcaseAligned = new Evt_ShowcaseAligned
				{
					RequestId = request.Id,
					Done = done
				};
				((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_ShowcaseAligned*)((UIntPtr)(&evt_ShowcaseAligned)));
				return;
			}
			}
			TraceRt.E0((222097206));
			goto IL_0021;
		}

		private unsafe static bool AlignShowcase(TeamEntity myTeam, TeamEntity enemyTeam)
		{
			int num;
			if (TraceRt.On)
			{
				num = 13;
				goto IL_000c;
			}
			goto IL_0326;
			IL_0326:
			num = 10;
			goto IL_000c;
			IL_000c:
			int count = default;
			List<Unit> list = default;
			PhysicsComponent physicsComponent = default;
			Unit unit2 = default;
			TSVector tSVector2 = default;
			Unit unit3 = default;
			int num2 = default;
			List<Unit> list2 = default;
			Unit unit = default;
			TSVector tSVector = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					count = list.Count;
					goto IL_02cf;
				case 8:
					return (byte)(1) != 0;
				case 1:
					((PhysicsComponent)(physicsComponent)).SetPositionAndRotation(((((Unit)(unit2)).Position) + (tSVector2)), (((Unit)(unit3)).Rotation), (((byte)(1))) != 0);
					goto case 3;
				case 3:
					num = 15;
					continue;
				case 4:
					if (BattleExternalLogicSystem.IsShowcaseFormationReady((TeamEntity)(myTeam)))
					{
						num = 12;
						continue;
					}
					goto IL_02f3;
				case 15:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0229;
				case 2:
				{
					TSVector tSVector3 = (((Unit)(list2[num2])).Position) - (((Unit)(unit)).Position);
					tSVector2 = (tSVector3) - ((tSVector) * (((2)) * (TSVector.Dot((tSVector3), (tSVector)))));
					unit3 = list[num2];
					PhysicsComponent physicsComponent2 = ((Entity)(unit3)).GetComponent<PhysicsComponent>();
					if (physicsComponent2 == null)
					{
						physicsComponent = physicsComponent2;
						num = 3;
					}
					else
					{
						physicsComponent = physicsComponent2;
						num = 1;
					}
					continue;
				}
				case 6:
					unit = ((TeamEntity)(myTeam)).GetCurMainMember();
					unit2 = ((TeamEntity)(enemyTeam)).GetCurMainMember();
					tSVector = (((Unit)(unit2)).Position) - (((Unit)(unit)).Position);
					tSVector.y = (0);
					num = ((!(((TSVector*)((nint)(&tSVector)))->sqrMagnitude) <= (FP.EN4)) ? 7 : 14);
					continue;
				case 14:
					return (byte)(1) != 0;
				case 0:
					num2 = 1;
					goto IL_0229;
				case 16:
					return (byte)(0) != 0;
				case 7:
					tSVector = ((TSVector*)((nint)(&tSVector)))->normalized;
					list2 = ((TeamEntity)(myTeam)).TeamMember;
					list = ((TeamEntity)(enemyTeam)).TeamMember;
					count = list2.Count;
					if (list.Count < count)
					{
						num = 9;
						continue;
					}
					goto IL_02cf;
				case 10:
					num = ((myTeam != null && enemyTeam != null) ? 4 : 8);
					continue;
				case 12:
					if (!BattleExternalLogicSystem.IsShowcaseFormationReady((TeamEntity)(enemyTeam)))
					{
						goto IL_02f3;
					}
					num = 6;
					continue;
				case 5:
					num = ((num2 < count) ? 2 : 11);
					continue;
				case 11:
					{
						return (byte)(1) != 0;
					}
					IL_02cf:
					num = 0;
					continue;
					IL_0229:
					num = 5;
					continue;
					IL_02f3:
					num = 16;
					continue;
				}
				break;
			}
			TraceRt.E0((443100589));
			goto IL_0326;
		}

		private unsafe static bool IsShowcaseFormationReady(TeamEntity team)
		{
			int num = 14;
			Unit unit = default;
			Unit unit2 = default;
			VirtualInputComponent virtualInputComponent = default;
			List<Unit> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					return (byte)(0) != 0;
				case 15:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 9;
						break;
					}
					goto IL_021f;
				case 9:
					if (((Entity)(unit)).GetComponent<PhysicsComponent>() == null)
					{
						goto IL_021f;
					}
					num = 12;
					break;
				case 19:
					if (((TeamEntity)(team)).state == ETeamState.View)
					{
						num = 17;
						break;
					}
					goto IL_00d5;
				case 1:
				{
					TSVector tSVector = (((Unit)(unit)).Position) - (((Unit)(unit2)).Position);
					if ((((TSVector*)((nint)(&tSVector)))->sqrMagnitude) <= (FP.EN4))
					{
						num = 8;
						break;
					}
					goto IL_0213;
				}
				default:
					if (!((Entity)(team)).IsDisposed)
					{
						num = 19;
						break;
					}
					goto IL_00d5;
				case 6:
					if (((VirtualInputComponent)(virtualInputComponent)).CheckInput((EInputKey)(0x766C37C8 ^ 1986803335)))
					{
						goto IL_00ae;
					}
					num = 5;
					break;
				case 0:
					return (byte)(0) != 0;
				case 17:
					if (((TeamEntity)(team)).GetViewForceIdx() == -1)
					{
						num = 7;
						break;
					}
					goto IL_00d5;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					list = ((TeamEntity)(team)).TeamMember;
					num2 = 0;
					goto IL_02be;
				case 18:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02be;
				case 12:
					virtualInputComponent = ((Entity)(unit)).GetComponent<VirtualInputComponent>();
					if (virtualInputComponent != null)
					{
						num = 6;
						break;
					}
					goto IL_00ae;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					unit = list[num2];
					if (unit != null)
					{
						num = 15;
						break;
					}
					goto IL_021f;
				case 8:
					return (byte)(0) != 0;
				case 7:
					unit2 = ((TeamEntity)(team)).GetCurMainMember();
					num = ((unit2 == null) ? 13 : 10);
					break;
				case 11:
					num = ((num2 < list.Count) ? 4 : 2);
					break;
				case 5:
					if (unit != unit2)
					{
						num = 1;
						break;
					}
					goto IL_0213;
				case 2:
					{
						return (byte)(1) != 0;
					}
					IL_021f:
					num = 3;
					break;
					IL_0213:
					num = 18;
					break;
					IL_02be:
					num = 11;
					break;
					IL_00d5:
					num = 0;
					break;
					IL_00ae:
					num = 16;
					break;
				}
			}
		}
	}
}
