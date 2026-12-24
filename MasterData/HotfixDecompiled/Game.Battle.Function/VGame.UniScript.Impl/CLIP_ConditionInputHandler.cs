namespace VGame.UniScript.Impl
{
	public class CLIP_ConditionInputHandler : EventClipHandler<CLIP_ConditionInput>
	{
		public override void OnEnter(CLIP_ConditionInput clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_000b;
			}
			goto IL_03de;
			IL_03de:
			num = 4;
			goto IL_000b;
			IL_000b:
			Unit unit6 = default;
			ref Evt_PointEvent reference3 = default;
			int unitId = default;
			Evt_PointEvent evt_PointEvent = default;
			Unit unit = default;
			int num3 = default;
			CLIP_ConditionInput cLIP_ConditionInput2 = default;
			CLIP_ConditionInput cLIP_ConditionInput9 = default;
			int num10 = default;
			CLIP_ConditionInput cLIP_ConditionInput4 = default;
			int num5 = default;
			CLIP_ConditionInput cLIP_ConditionInput11 = default;
			int num13 = default;
			int num6 = default;
			CLIP_ConditionInput cLIP_ConditionInput5 = default;
			CLIP_ConditionInput cLIP_ConditionInput12 = default;
			int num14 = default;
			CLIP_ConditionInput cLIP_ConditionInput7 = default;
			int num8 = default;
			Unit unit3 = default;
			ref Evt_PointEvent reference2 = default;
			Unit unit4 = default;
			while (true)
			{
				CLIP_ConditionInput cLIP_ConditionInput;
				int num2;
				CLIP_ConditionInput cLIP_ConditionInput8;
				int num9;
				CLIP_ConditionInput cLIP_ConditionInput3;
				int num4;
				CLIP_ConditionInput cLIP_ConditionInput6;
				int num7;
				CLIP_ConditionInput cLIP_ConditionInput13;
				int num15;
				CLIP_ConditionInput cLIP_ConditionInput14;
				int num16;
				Unit unit2;
				ref Evt_PointEvent reference;
				int num11;
				CLIP_ConditionInput cLIP_ConditionInput10;
				int num12;
				switch (num)
				{
				case 2:
				{
					Unit unit5 = unit6;
					reference3.UnitId = unitId;
					evt_PointEvent.TeamId = ((Entity)(unit)).BelongTeamId();
					evt_PointEvent.EventID = BPDef.OneHitEvtID;
					((Entity)(unit5)).FireBattlePoint((evt_PointEvent));
					if (!((BattleScriptComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>())).IsInBattle())
					{
						num = 10;
						continue;
					}
					goto IL_01f4;
				}
				case 4:
					((AActionClipHandler<CLIP_ConditionInput>)(this)).OnEnter((CLIP_ConditionInput)(clip));
					cLIP_ConditionInput = clip;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_ConditionInput2 = cLIP_ConditionInput;
						num = 19;
						continue;
					}
					goto IL_04c9;
				case 8:
					cLIP_ConditionInput8 = cLIP_ConditionInput9;
					num9 = TraceRt.WI((num10), (346477481));
					goto IL_0573;
				case 7:
					cLIP_ConditionInput3 = cLIP_ConditionInput4;
					num4 = TraceRt.WI((num5), (66498653));
					goto IL_04e6;
				case 10:
					if (!clip.bDebug)
					{
						goto IL_01f4;
					}
					num = 12;
					continue;
				case 5:
					((CLIP_ConditionInputHandler)(this)).GetRandomExitPort((CLIP_ConditionInput)(clip), (FP.Zero));
					return;
				case 25:
					cLIP_ConditionInput9.bNeedCancel_t = (byte)num10 != 0;
					return;
				case 18:
					cLIP_ConditionInput11.bNeedCancel_s = (byte)num13 != 0;
					cLIP_ConditionInput6 = clip;
					num7 = (clip.bDebugResult ? 1 : 0);
					if (TraceRt.On)
					{
						num6 = num7;
						cLIP_ConditionInput5 = cLIP_ConditionInput6;
						num = 24;
						continue;
					}
					goto IL_05af;
				case 21:
					cLIP_ConditionInput13 = cLIP_ConditionInput12;
					num15 = TraceRt.WI((num14), (154038283));
					goto IL_0504;
				case 3:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 20;
						continue;
					}
					return;
				case 24:
					cLIP_ConditionInput6 = cLIP_ConditionInput5;
					num7 = TraceRt.WI((num6), (328009063));
					goto IL_05af;
				case 15:
					cLIP_ConditionInput14 = cLIP_ConditionInput7;
					num16 = TraceRt.WI((num8), (257556751));
					goto IL_0555;
				case 1:
					((CLIP_ConditionInputHandler)(this)).InitConditions((List<ConditionTask>)(clip.startConditions), (IUniAgent)(unit), (Graph)(((IDirector)(((ActionClip)(clip)).root)).graph));
					((CLIP_ConditionInputHandler)(this)).InitConditions((List<ConditionTask>)(clip.updateConditions), (IUniAgent)(unit), (Graph)(((IDirector)(((ActionClip)(clip)).root)).graph));
					cLIP_ConditionInput14 = clip;
					num16 = (BattleConditionEvaluator.EvaulteConditionTaskList((Unit)(unit), (List<ConditionTask>)(clip.startConditions), (IBlackboard)(((Graph)(((IDirector)(((ActionClip)(clip)).root)).graph)).blackboard), (ConditionList.ConditionsCheckMode)((int)clip.checkMode_s)) ? 1 : 0);
					if (TraceRt.On)
					{
						num8 = num16;
						cLIP_ConditionInput7 = cLIP_ConditionInput14;
						num = 15;
						continue;
					}
					goto IL_0555;
				case 14:
					unit2 = unit3;
					reference = ref reference2;
					num11 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0535;
				case 23:
					cLIP_ConditionInput4.bNeedCancel_s = (byte)num5 != 0;
					cLIP_ConditionInput13 = clip;
					num15 = 0;
					if (TraceRt.On)
					{
						num14 = num15;
						cLIP_ConditionInput12 = cLIP_ConditionInput13;
						num = 21;
						continue;
					}
					goto IL_0504;
				case 20:
				{
					Log.LogBattleInfo((BattleLogTag)(23), (string)("Condition Input 已废弃 请使用新版【未命中派生】 或 【单击分隔】"));
					Unit unit7 = unit;
					evt_PointEvent = new Evt_PointEvent
					{
						Unit = ((Unit)(unit)).RootUnit,
						Team = (((Entity)(unit)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0) as TeamEntity)
					};
					Unit unit8 = ((Unit)(unit)).RootUnit;
					if (unit8 == null)
					{
						unit4 = unit8;
						reference2 = ref evt_PointEvent;
						unit3 = unit7;
						num = 14;
					}
					else
					{
						unit4 = unit8;
						reference2 = ref evt_PointEvent;
						unit3 = unit7;
						num = 22;
					}
					continue;
				}
				case 6:
					cLIP_ConditionInput12.bNeedCancel_t = (byte)num14 != 0;
					if (((Timeline)((ActionClip)(clip)).root).Fail)
					{
						return;
					}
					num = 0;
					continue;
				case 12:
					cLIP_ConditionInput10 = clip;
					num12 = (clip.bDebugResult ? 1 : 0);
					if (TraceRt.On)
					{
						num13 = num12;
						cLIP_ConditionInput11 = cLIP_ConditionInput10;
						num = 16;
						continue;
					}
					goto IL_0591;
				case 16:
					cLIP_ConditionInput10 = cLIP_ConditionInput11;
					num12 = TraceRt.WI((num13), (11685715));
					goto IL_0591;
				case 17:
					cLIP_ConditionInput5.bNeedCancel_t = (byte)num6 != 0;
					if (clip.bDebugResult)
					{
						num = 5;
						continue;
					}
					return;
				case 22:
					unit2 = unit3;
					reference = ref reference2;
					num11 = ((Unit)(unit4)).LogicId;
					goto IL_0535;
				case 0:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 3;
					continue;
				case 9:
					cLIP_ConditionInput7.bNeedCancel_s = (byte)num8 != 0;
					cLIP_ConditionInput8 = clip;
					num9 = 0;
					if (TraceRt.On)
					{
						num10 = num9;
						cLIP_ConditionInput9 = cLIP_ConditionInput8;
						num = 8;
						continue;
					}
					goto IL_0573;
				case 13:
					cLIP_ConditionInput2.Triggered = (byte)num3 != 0;
					cLIP_ConditionInput3 = clip;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num5 = num4;
						cLIP_ConditionInput4 = cLIP_ConditionInput3;
						num = 7;
						continue;
					}
					goto IL_04e6;
				case 19:
					{
						cLIP_ConditionInput = cLIP_ConditionInput2;
						num2 = TraceRt.WI((num3), (294618413));
						goto IL_04c9;
					}
					IL_05af:
					num6 = num7;
					cLIP_ConditionInput5 = cLIP_ConditionInput6;
					num = 17;
					continue;
					IL_0591:
					num13 = num12;
					cLIP_ConditionInput11 = cLIP_ConditionInput10;
					num = 18;
					continue;
					IL_04e6:
					num5 = num4;
					cLIP_ConditionInput4 = cLIP_ConditionInput3;
					num = 23;
					continue;
					IL_0573:
					num10 = num9;
					cLIP_ConditionInput9 = cLIP_ConditionInput8;
					num = 25;
					continue;
					IL_0535:
					unitId = num11;
					reference3 = ref reference;
					unit6 = unit2;
					num = 2;
					continue;
					IL_0555:
					num8 = num16;
					cLIP_ConditionInput7 = cLIP_ConditionInput14;
					num = 9;
					continue;
					IL_01f4:
					num = 1;
					continue;
					IL_0504:
					num14 = num15;
					cLIP_ConditionInput12 = cLIP_ConditionInput13;
					num = 6;
					continue;
					IL_04c9:
					num3 = num2;
					cLIP_ConditionInput2 = cLIP_ConditionInput;
					num = 13;
					continue;
				}
				break;
			}
			TraceRt.E0((7284160));
			goto IL_03de;
		}

		public void InitConditions(List<ConditionTask> list, IUniAgent agent, Graph root)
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
			switch (num)
			{
			case 0:
			{
				List<ConditionTask>.Enumerator enumerator = list.GetEnumerator();
				try
				{
					ConditionTask conditionTask5 = default;
					ConditionTask conditionTask4 = default;
					ConditionTask conditionTask10 = default;
					ConditionTask conditionTask9 = default;
					ConditionTask conditionTask = default;
					ConditionTask conditionTask8 = default;
					ConditionTask conditionTask7 = default;
					while (true)
					{
						num = 5;
						while (true)
						{
							ConditionTask conditionTask3;
							ConditionTask conditionTask2;
							switch (num)
							{
							case 2:
								break;
							default:
							{
								ConditionTask current = enumerator.Current;
								if (current == null)
								{
									conditionTask5 = current;
									conditionTask4 = current;
									num = 9;
								}
								else
								{
									conditionTask5 = current;
									conditionTask4 = current;
									num = 1;
								}
								continue;
							}
							case 9:
								conditionTask3 = conditionTask4;
								goto IL_0138;
							case 3:
								((ConditionTask)(conditionTask10)).Enable((IUniAgent)(agent), (IBlackboard)(((Graph)(root)).blackboard));
								break;
							case 6:
								conditionTask2 = conditionTask9;
								goto IL_0163;
							case 7:
							{
								ConditionTask conditionTask11 = conditionTask;
								if (conditionTask11 == null)
								{
									conditionTask10 = conditionTask11;
									num = 2;
								}
								else
								{
									conditionTask10 = conditionTask11;
									num = 3;
								}
								continue;
							}
							case 0:
								conditionTask2 = conditionTask9;
								((Task)(conditionTask8)).SetOwnerSystem((ITaskSystem)(root));
								goto IL_0163;
							case 4:
							{
								ConditionTask conditionTask6 = conditionTask7;
								if (conditionTask6 == null)
								{
									conditionTask8 = conditionTask6;
									conditionTask9 = conditionTask6;
									num = 6;
								}
								else
								{
									conditionTask8 = conditionTask6;
									conditionTask9 = conditionTask6;
									num = 0;
								}
								continue;
							}
							case 1:
								conditionTask3 = conditionTask4;
								((Task)(conditionTask5)).SetParent((this));
								goto IL_0138;
							case 5:
								{
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 8;
									continue;
								}
								IL_0163:
								conditionTask = conditionTask2;
								num = 7;
								continue;
								IL_0138:
								conditionTask7 = conditionTask3;
								num = 4;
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
			TraceRt.E0((0x4A29AFE3 ^ 1333045411));
			goto IL_0020;
		}

		public unsafe void GetRandomExitPort(CLIP_ConditionInput clip, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 14;
				goto IL_0009;
			}
			goto IL_0304;
			IL_0304:
			num = 3;
			goto IL_0009;
			IL_0009:
			int num5 = default;
			CancelInputGroup cancelInputGroup2 = default;
			CLIP_ConditionInput cLIP_ConditionInput4 = default;
			int num7 = default;
			FP fP5 = default;
			int num4 = default;
			CancelInputGroup cancelInputGroup = default;
			FP fP3 = default;
			CLIP_ConditionInput cLIP_ConditionInput2 = default;
			int num2 = default;
			int num3 = default;
			FP fP = default;
			CancelInput cancelInput = default;
			while (true)
			{
				CLIP_ConditionInput cLIP_ConditionInput;
				FP fP2;
				CLIP_ConditionInput cLIP_ConditionInput3;
				int num6;
				switch (num)
				{
				case 8:
					if (num5 >= cancelInputGroup2.keyList.Count)
					{
						goto IL_0205;
					}
					num = 20;
					continue;
				case 19:
					cLIP_ConditionInput4.targetKey = (EInputKey)num7;
					goto IL_00db;
				case 18:
					num5 = 0;
					goto IL_027d;
				case 3:
				{
					fP5 = (ExprUtility.Multiply((-1691519837), (0)));
					FP fP6 = (time) / (EngineTime.fixedDeltaTime_Orignal);
					time = ((TSMath.FloorToInt(((((FP*)((nint)(&fP6)))->AsInt()))))) * (EngineTime.fixedDeltaTime_Orignal);
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_021d;
				}
				case 7:
					cLIP_ConditionInput = clip;
					fP2 = cancelInputGroup.time;
					if (TraceRt.On)
					{
						fP3 = fP2;
						cLIP_ConditionInput2 = cLIP_ConditionInput;
						num = 17;
						continue;
					}
					goto IL_04fb;
				case 6:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0211;
				case 4:
					if (num2 >= cancelInputGroup.keyList.Count)
					{
						goto IL_00db;
					}
					num = 0;
					continue;
				case 10:
					cLIP_ConditionInput3 = cLIP_ConditionInput4;
					num6 = TraceRt.WI((num7), (166586035));
					goto IL_051b;
				case 21:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_03d8;
				case 16:
					if (!(fP) < ((0)))
					{
						num = 21;
						continue;
					}
					return;
				case 9:
					if (num3 < clip.cancelInputGroups.Count)
					{
						num = 13;
						continue;
					}
					return;
				case 15:
					num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_021d;
				case 1:
					num = ((num4 >= clip.cancelInputGroups.Count) ? 2 : 5);
					continue;
				case 13:
					cancelInputGroup = clip.cancelInputGroups[num3];
					if ((cancelInputGroup.time) >= (time))
					{
						num = 12;
						continue;
					}
					goto IL_00db;
				case 11:
					cLIP_ConditionInput2.targetTime = fP3;
					cLIP_ConditionInput3 = clip;
					num6 = (int)cancelInput.key;
					if (TraceRt.On)
					{
						num7 = num6;
						cLIP_ConditionInput4 = cLIP_ConditionInput3;
						num = 10;
						continue;
					}
					goto IL_051b;
				case 20:
					fP5 = (fP5) + (cancelInputGroup2.keyList[num5].randWeight);
					num5 += 1;
					goto IL_027d;
				case 12:
					num2 = 0;
					goto IL_0211;
				case 5:
					cancelInputGroup2 = clip.cancelInputGroups[num4];
					if ((cancelInputGroup2.time) >= (time))
					{
						num = 18;
						continue;
					}
					goto IL_0205;
				case 2:
				{
					TSRandom tSRandom = ((EngineRuntime)(((BattleScriptComponent)(((Entity)(((Entity)(((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit)).Domain)).GetComponent<BattleScriptComponent>())).Engine)).random;
					FP zero = FP.Zero;
					FP fP4 = fP5;
					TraceRt.Rand((0x5E6CF86B ^ 1411511267));
					fP = (((TSRandom)(tSRandom)).Range((zero), (fP4)));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03d8;
				}
				case 17:
					cLIP_ConditionInput = cLIP_ConditionInput2;
					fP2 = __TraceHelpers.W_FP((fP3), (ExprUtility.Multiply((-612579907), (749345970))));
					goto IL_04fb;
				case 0:
					{
						cancelInput = cancelInputGroup.keyList[num2];
						fP = (fP) - (cancelInput.randWeight);
						num = ((!(fP) < ((ExprUtility.Multiply((-1691519837), (0))))) ? 6 : 7);
						continue;
					}
					IL_0205:
					num = 15;
					continue;
					IL_04fb:
					fP3 = fP2;
					cLIP_ConditionInput2 = cLIP_ConditionInput;
					num = 11;
					continue;
					IL_021d:
					num = 1;
					continue;
					IL_027d:
					num = 8;
					continue;
					IL_00db:
					num = 16;
					continue;
					IL_03d8:
					num = 9;
					continue;
					IL_051b:
					num7 = num6;
					cLIP_ConditionInput4 = cLIP_ConditionInput3;
					num = 19;
					continue;
					IL_0211:
					num = 4;
					continue;
				}
				break;
			}
			int num8 = 437107050;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num8), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0304;
		}

		public override void OnUpdate(CLIP_ConditionInput clip, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_025a;
			IL_025a:
			num = 2;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			CLIP_ConditionInput cLIP_ConditionInput3 = default;
			int num4 = default;
			CLIP_ConditionInput cLIP_ConditionInput2 = default;
			int num3 = default;
			Action<EventClip> action = default;
			while (true)
			{
				CLIP_ConditionInput cLIP_ConditionInput4;
				int num5;
				CLIP_ConditionInput cLIP_ConditionInput;
				int num2;
				switch (num)
				{
				case 1:
					if ((time) >= (clip.targetTime))
					{
						num = 16;
						continue;
					}
					return;
				case 10:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (!clip.bNeedCancel_t)
					{
						num = 12;
						continue;
					}
					goto IL_00ac;
				case 17:
					if (clip.bNeedCancel_t)
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).TryManualCondition((EInputKey)((int)clip.targetKey));
					goto IL_00fb;
				case 8:
					if (clip.bNeedCancel_s)
					{
						num = 10;
						continue;
					}
					return;
				case 15:
					cLIP_ConditionInput4 = cLIP_ConditionInput3;
					num5 = TraceRt.WI((num4), (501276484));
					goto IL_02f8;
				case 16:
					cLIP_ConditionInput4 = clip;
					num5 = 1;
					if (TraceRt.On)
					{
						num4 = num5;
						cLIP_ConditionInput3 = cLIP_ConditionInput4;
						num = 15;
						continue;
					}
					goto IL_02f8;
				case 3:
					return;
				case 11:
					((CLIP_ConditionInputHandler)(this)).GetRandomExitPort((CLIP_ConditionInput)(clip), (time));
					goto IL_00ac;
				case 2:
					((AActionClipHandler<CLIP_ConditionInput>)(this)).OnUpdate((CLIP_ConditionInput)(clip), (time));
					if (!clip.Triggered)
					{
						num = 8;
						continue;
					}
					return;
				case 4:
					cLIP_ConditionInput3.Triggered = (byte)num4 != 0;
					num = ((clip.targetKey != EInputKey.None) ? 0 : 13);
					continue;
				case 6:
					cLIP_ConditionInput2.bNeedCancel_t = (byte)num3 != 0;
					if (clip.bNeedCancel_t)
					{
						num = 11;
						continue;
					}
					goto IL_00ac;
				case 14:
					cLIP_ConditionInput = cLIP_ConditionInput2;
					num2 = TraceRt.WI((num3), (411413220));
					goto IL_02dc;
				case 5:
					action(clip);
					return;
				case 9:
				{
					Action<EventClip> onTriggerEvent = clip.OnTriggerEvent;
					if (onTriggerEvent == null)
					{
						action = onTriggerEvent;
						num = 3;
					}
					else
					{
						action = onTriggerEvent;
						num = 5;
					}
					continue;
				}
				case 13:
					Log.Error((string)("Condition Input Target Key == None"));
					goto IL_00fb;
				case 12:
					{
						cLIP_ConditionInput = clip;
						num2 = (BattleConditionEvaluator.EvaulteConditionTaskList((Unit)(unit), (List<ConditionTask>)(clip.updateConditions), (IBlackboard)(((Graph)(((IDirector)(((ActionClip)(clip)).root)).graph)).blackboard), (ConditionList.ConditionsCheckMode)((int)clip.checkMode_u)) ? 1 : 0);
						if (TraceRt.On)
						{
							num3 = num2;
							cLIP_ConditionInput2 = cLIP_ConditionInput;
							num = 14;
							continue;
						}
						goto IL_02dc;
					}
					IL_02f8:
					num4 = num5;
					cLIP_ConditionInput3 = cLIP_ConditionInput4;
					num = 4;
					continue;
					IL_02dc:
					num3 = num2;
					cLIP_ConditionInput2 = cLIP_ConditionInput;
					num = 6;
					continue;
					IL_00fb:
					num = 9;
					continue;
					IL_00ac:
					num = 17;
					continue;
				}
				break;
			}
			int num6 = 467466495 ^ 0x5241B23;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num6), ((int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))))));
			goto IL_025a;
		}

		public override void OnExit(CLIP_ConditionInput clip)
		{
			((AActionClipHandler<CLIP_ConditionInput>)(this)).OnExit((CLIP_ConditionInput)(clip));
		}

		public override void OnRootDestroyed(CLIP_ConditionInput clip)
		{
			((AActionClipHandler<CLIP_ConditionInput>)(this)).OnRootDestroyed((CLIP_ConditionInput)(clip));
		}
	}
}
