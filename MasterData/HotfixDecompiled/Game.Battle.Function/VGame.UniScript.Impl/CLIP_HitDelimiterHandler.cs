namespace VGame.UniScript.Impl
{
	public class CLIP_HitDelimiterHandler : EventClipHandler<CLIP_HitDelimiter>
	{
		public override bool OnInitialize(CLIP_HitDelimiter clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000c;
			}
			goto IL_0241;
			IL_0241:
			num = 2;
			goto IL_000c;
			IL_000c:
			List<EInputKey> list4 = default;
			FP fP2 = default;
			CLIP_HitDelimiter cLIP_HitDelimiter4 = default;
			List<EInputKey> list2 = default;
			int num5 = default;
			CVKeyTemplate cVKeyTemplate = default;
			int num6 = default;
			int num3 = default;
			int num2 = default;
			CLIP_HitDelimiter cLIP_HitDelimiter = default;
			while (true)
			{
				List<EInputKey> list3;
				CLIP_HitDelimiter cLIP_HitDelimiter3;
				FP fP;
				List<EInputKey> list;
				int num4;
				CLIP_HitDelimiter cLIP_HitDelimiter2;
				int num7;
				switch (num)
				{
				case 17:
					list3 = list4;
					TraceRt.WS((437558441));
					goto IL_02a4;
				case 1:
					cLIP_HitDelimiter3 = clip;
					fP = (0);
					if (TraceRt.On)
					{
						fP2 = fP;
						cLIP_HitDelimiter4 = cLIP_HitDelimiter3;
						num = 16;
						continue;
					}
					goto IL_02e2;
				case 14:
					return (byte)(0) != 0;
				case 16:
					cLIP_HitDelimiter3 = cLIP_HitDelimiter4;
					fP = __TraceHelpers.W_FP((fP2), (ExprUtility.Add((-1964440987), (-1888811635))));
					goto IL_02e2;
				case 4:
					list = list2;
					num4 = num5;
					TraceRt.WS((ExprUtility.Xor((-678984980), (-631407297))));
					goto IL_02c2;
				case 13:
					cVKeyTemplate = ((TbVKeyTemplate)(((Tables)(CfgManager.tables)).TbVKeyTemplate)).GetOrDefault((num6));
					num = ((cVKeyTemplate == null) ? 14 : 12);
					continue;
				case 8:
					num = ((num6 < 2) ? 13 : 1);
					continue;
				case 9:
					list2.Add((EInputKey)num5);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01a3;
				case 11:
					cLIP_HitDelimiter4.targetTime = fP2;
					cLIP_HitDelimiter2 = clip;
					num7 = 0;
					if (TraceRt.On)
					{
						num2 = num7;
						cLIP_HitDelimiter = cLIP_HitDelimiter2;
						num = 6;
						continue;
					}
					goto IL_0302;
				case 10:
					num = ((num3 < ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements.Length) ? 5 : 15);
					continue;
				case 6:
					cLIP_HitDelimiter2 = cLIP_HitDelimiter;
					num7 = TraceRt.WI((num2), (0xC2448CE ^ 261499179));
					goto IL_0302;
				case 2:
					num6 = 1;
					goto IL_021d;
				case 3:
					list4.Clear();
					num3 = 0;
					goto IL_01a3;
				case 12:
					list3 = clip.inputKeyInfos;
					if (TraceRt.On)
					{
						list4 = list3;
						num = 17;
						continue;
					}
					goto IL_02a4;
				case 15:
					num6 += 1;
					goto IL_021d;
				case 5:
				{
					EInputKey eInputKey = ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements[num3];
					list = clip.inputKeyInfos;
					num4 = (int)eInputKey;
					if (TraceRt.On)
					{
						num5 = num4;
						list2 = list;
						num = 4;
						continue;
					}
					goto IL_02c2;
				}
				case 0:
					{
						cLIP_HitDelimiter.targetKey = (EInputKey)num2;
						return ((AActionClipHandler<CLIP_HitDelimiter>)(this)).OnInitialize((CLIP_HitDelimiter)(clip));
					}
					IL_021d:
					num = 8;
					continue;
					IL_02c2:
					num5 = num4;
					list2 = list;
					num = 9;
					continue;
					IL_0302:
					num2 = num7;
					cLIP_HitDelimiter = cLIP_HitDelimiter2;
					num = 0;
					continue;
					IL_01a3:
					num = 10;
					continue;
					IL_02a4:
					list4 = list3;
					num = 3;
					continue;
					IL_02e2:
					fP2 = fP;
					cLIP_HitDelimiter4 = cLIP_HitDelimiter3;
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E0((413669798));
			goto IL_0241;
		}

		public override void OnEnter(CLIP_HitDelimiter clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_009c;
			IL_009c:
			num = 20;
			goto IL_000c;
			IL_000c:
			CLIP_HitDelimiter cLIP_HitDelimiter16 = default;
			int num17 = default;
			int num8 = default;
			CLIP_HitDelimiter cLIP_HitDelimiter7 = default;
			CLIP_HitDelimiter cLIP_HitDelimiter10 = default;
			int num11 = default;
			CLIP_HitDelimiter cLIP_HitDelimiter = default;
			int num2 = default;
			int num5 = default;
			CLIP_HitDelimiter cLIP_HitDelimiter4 = default;
			CLIP_HitDelimiter cLIP_HitDelimiter18 = default;
			FP fP2 = default;
			int num13 = default;
			CLIP_HitDelimiter cLIP_HitDelimiter12 = default;
			CLIP_HitDelimiter cLIP_HitDelimiter14 = default;
			int num15 = default;
			Unit unit = default;
			SkillComponent skillComponent = default;
			CLIP_HitDelimiter cLIP_HitDelimiter5 = default;
			int num6 = default;
			while (true)
			{
				CLIP_HitDelimiter cLIP_HitDelimiter15;
				int num16;
				CLIP_HitDelimiter cLIP_HitDelimiter8;
				int num9;
				CLIP_HitDelimiter cLIP_HitDelimiter9;
				int num10;
				CLIP_HitDelimiter cLIP_HitDelimiter3;
				int num4;
				CLIP_HitDelimiter cLIP_HitDelimiter2;
				int num3;
				CLIP_HitDelimiter cLIP_HitDelimiter11;
				int num12;
				CLIP_HitDelimiter cLIP_HitDelimiter17;
				FP fP;
				CLIP_HitDelimiter cLIP_HitDelimiter13;
				int num14;
				switch (num)
				{
				case 5:
					cLIP_HitDelimiter15 = cLIP_HitDelimiter16;
					num16 = TraceRt.WI((num17), (329934118));
					goto IL_04e8;
				case 22:
					cLIP_HitDelimiter8 = clip;
					num9 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num8 = num9;
						cLIP_HitDelimiter7 = cLIP_HitDelimiter8;
						num = 9;
						continue;
					}
					goto IL_0528;
				case 12:
					cLIP_HitDelimiter9 = cLIP_HitDelimiter10;
					num10 = TraceRt.WI((num11), (ExprUtility.Add((-1711362535), (2100140365))));
					goto IL_04c8;
				case 4:
					cLIP_HitDelimiter7.bNeedCancel_t = (byte)num8 != 0;
					goto IL_00cc;
				case 6:
					if (!clip.bDebug)
					{
						goto IL_010b;
					}
					num = 25;
					continue;
				case 23:
					cLIP_HitDelimiter.targetKey = (EInputKey)num2;
					cLIP_HitDelimiter3 = clip;
					num4 = 1;
					if (TraceRt.On)
					{
						num5 = num4;
						cLIP_HitDelimiter4 = cLIP_HitDelimiter3;
						num = 3;
						continue;
					}
					goto IL_04a8;
				case 24:
					cLIP_HitDelimiter18.targetTime = fP2;
					cLIP_HitDelimiter2 = clip;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_HitDelimiter = cLIP_HitDelimiter2;
						num = 7;
						continue;
					}
					goto IL_0488;
				case 9:
					cLIP_HitDelimiter8 = cLIP_HitDelimiter7;
					num9 = TraceRt.WI((num8), (391326513));
					goto IL_0528;
				case 11:
					cLIP_HitDelimiter16.bNeedCancel_t = (byte)num17 != 0;
					cLIP_HitDelimiter11 = clip;
					num12 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num13 = num12;
						cLIP_HitDelimiter12 = cLIP_HitDelimiter11;
						num = 10;
						continue;
					}
					goto IL_0508;
				case 20:
					((AActionClipHandler<CLIP_HitDelimiter>)(this)).OnEnter((CLIP_HitDelimiter)(clip));
					cLIP_HitDelimiter17 = clip;
					fP = (0);
					if (TraceRt.On)
					{
						fP2 = fP;
						cLIP_HitDelimiter18 = cLIP_HitDelimiter17;
						num = 8;
						continue;
					}
					goto IL_0468;
				case 18:
					cLIP_HitDelimiter14.bNeedCancel_t = (byte)num15 != 0;
					if (clip.bDebugResult)
					{
						num = 13;
						continue;
					}
					goto IL_00cc;
				case 15:
					cLIP_HitDelimiter10.Triggered = (byte)num11 != 0;
					cLIP_HitDelimiter15 = clip;
					num16 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num17 = num16;
						cLIP_HitDelimiter16 = cLIP_HitDelimiter15;
						num = 5;
						continue;
					}
					goto IL_04e8;
				case 8:
					cLIP_HitDelimiter17 = cLIP_HitDelimiter18;
					fP = __TraceHelpers.W_FP((fP2), (170887525));
					goto IL_0468;
				case 14:
					cLIP_HitDelimiter12.bSetEvent = (byte)num13 != 0;
					if (!((Timeline)((ActionClip)(clip)).root).Fail)
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 21;
					continue;
				case 25:
					cLIP_HitDelimiter13 = clip;
					num14 = (clip.bDebugResult ? 1 : 0);
					if (TraceRt.On)
					{
						num15 = num14;
						cLIP_HitDelimiter14 = cLIP_HitDelimiter13;
						num = 16;
						continue;
					}
					goto IL_0548;
				case 16:
					cLIP_HitDelimiter13 = cLIP_HitDelimiter14;
					num14 = TraceRt.WI((num15), (0x7B073676 ^ 1799087963));
					goto IL_0548;
				case 10:
					cLIP_HitDelimiter11 = cLIP_HitDelimiter12;
					num12 = TraceRt.WI((num13), (371639054));
					goto IL_0508;
				case 1:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 0;
					continue;
				case 19:
					cLIP_HitDelimiter4.bEnter = (byte)num5 != 0;
					cLIP_HitDelimiter9 = clip;
					num10 = 0;
					if (TraceRt.On)
					{
						num11 = num10;
						cLIP_HitDelimiter10 = cLIP_HitDelimiter9;
						num = 12;
						continue;
					}
					goto IL_04c8;
				case 7:
					cLIP_HitDelimiter2 = cLIP_HitDelimiter;
					num3 = TraceRt.WI((num2), (388209192));
					goto IL_0488;
				case 26:
					((Unit)(unit)).SetAttackRecovery((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 17;
						continue;
					}
					goto IL_065b;
				case 3:
					cLIP_HitDelimiter3 = cLIP_HitDelimiter4;
					num4 = TraceRt.WI((num5), (437118091));
					goto IL_04a8;
				case 21:
					if (!((BattleScriptComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>())).IsInBattle())
					{
						num = 6;
						continue;
					}
					goto IL_010b;
				case 13:
					((CLIP_HitDelimiterHandler)(this)).GetRandomExitPort((CLIP_HitDelimiter)(clip), (FP.Zero));
					goto IL_00cc;
				case 17:
					{
						List<EInputKey>.Enumerator enumerator = clip.inputKeyInfos.GetEnumerator();
						try
						{
							while (true)
							{
								IL_05a8:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_056d;
										}
										num = 1;
										continue;
									}
									EInputKey current = enumerator.Current;
									((SkillComponent)(skillComponent)).AddAbortInput((EInputKey)((int)current));
									goto IL_05a8;
									continue;
									end_IL_056d:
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
						goto IL_065b;
					}
					IL_0488:
					num2 = num3;
					cLIP_HitDelimiter = cLIP_HitDelimiter2;
					num = 23;
					continue;
					IL_065b:
					num = 0;
					while (true)
					{
						CLIP_HitDelimiter cLIP_HitDelimiter6;
						int num7;
						switch (num)
						{
						case 2:
							cLIP_HitDelimiter6 = cLIP_HitDelimiter5;
							num7 = TraceRt.WI((num6), (260387052));
							goto IL_0674;
						default:
							((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_OnCheckInput>)(new Action<Evt_OnCheckInput>(clip.OnCheckInput)), (((byte)(0))) != 0);
							cLIP_HitDelimiter6 = clip;
							num7 = 1;
							if (TraceRt.On)
							{
								num6 = num7;
								cLIP_HitDelimiter5 = cLIP_HitDelimiter6;
								num = 2;
								break;
							}
							goto IL_0674;
						case 1:
							{
								cLIP_HitDelimiter5.bSetEvent = (byte)num6 != 0;
								return;
							}
							IL_0674:
							num6 = num7;
							cLIP_HitDelimiter5 = cLIP_HitDelimiter6;
							num = 1;
							break;
						}
					}
					IL_0528:
					num8 = num9;
					cLIP_HitDelimiter7 = cLIP_HitDelimiter8;
					num = 4;
					continue;
					IL_04a8:
					num5 = num4;
					cLIP_HitDelimiter4 = cLIP_HitDelimiter3;
					num = 19;
					continue;
					IL_010b:
					num = 22;
					continue;
					IL_0548:
					num15 = num14;
					cLIP_HitDelimiter14 = cLIP_HitDelimiter13;
					num = 18;
					continue;
					IL_00cc:
					num = 26;
					continue;
					IL_04c8:
					num11 = num10;
					cLIP_HitDelimiter10 = cLIP_HitDelimiter9;
					num = 15;
					continue;
					IL_0468:
					fP2 = fP;
					cLIP_HitDelimiter18 = cLIP_HitDelimiter17;
					num = 24;
					continue;
					IL_0508:
					num13 = num12;
					cLIP_HitDelimiter12 = cLIP_HitDelimiter11;
					num = 14;
					continue;
					IL_04e8:
					num17 = num16;
					cLIP_HitDelimiter16 = cLIP_HitDelimiter15;
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E0((522620166));
			goto IL_009c;
		}

		public unsafe void GetRandomExitPort(CLIP_HitDelimiter clip, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000c;
			}
			goto IL_01c6;
			IL_01c6:
			num = 4;
			goto IL_000c;
			IL_000c:
			CLIP_HitDelimiter cLIP_HitDelimiter3 = default;
			int num5 = default;
			CancelInputGroup cancelInputGroup2 = default;
			FP fP = default;
			CLIP_HitDelimiter cLIP_HitDelimiter = default;
			CancelInput cancelInput = default;
			FP fP4 = default;
			int num2 = default;
			int num7 = default;
			CancelInputGroup cancelInputGroup = default;
			int num4 = default;
			int num3 = default;
			FP fP5 = default;
			while (true)
			{
				CLIP_HitDelimiter cLIP_HitDelimiter4;
				int num6;
				CLIP_HitDelimiter cLIP_HitDelimiter2;
				FP fP2;
				switch (num)
				{
				case 7:
					cLIP_HitDelimiter4 = cLIP_HitDelimiter3;
					num6 = TraceRt.WI((num5), (ExprUtility.Xor((1512354539), (1168624611))));
					goto IL_0533;
				case 1:
					cLIP_HitDelimiter2 = clip;
					fP2 = cancelInputGroup2.time;
					if (TraceRt.On)
					{
						fP = fP2;
						cLIP_HitDelimiter = cLIP_HitDelimiter2;
						num = 21;
						continue;
					}
					goto IL_0513;
				case 13:
					cLIP_HitDelimiter.targetTime = fP;
					cLIP_HitDelimiter4 = clip;
					num6 = (int)cancelInput.key;
					if (TraceRt.On)
					{
						num5 = num6;
						cLIP_HitDelimiter3 = cLIP_HitDelimiter4;
						num = 7;
						continue;
					}
					goto IL_0533;
				case 21:
					cLIP_HitDelimiter2 = cLIP_HitDelimiter;
					fP2 = __TraceHelpers.W_FP((fP), (ExprUtility.Multiply((-2006032485), (-322630749))));
					goto IL_0513;
				case 4:
				{
					fP4 = (ExprUtility.Multiply((-1691519837), (0)));
					FP fP6 = (time) / (EngineTime.fixedDeltaTime_Orignal);
					time = ((TSMath.FloorToInt(((((FP*)((nint)(&fP6)))->AsInt()))))) * (EngineTime.fixedDeltaTime_Orignal);
					num2 = 0;
					goto IL_045e;
				}
				case 15:
					if (num7 >= cancelInputGroup.keyList.Count)
					{
						goto IL_02f6;
					}
					num = 0;
					continue;
				case 10:
					num7 = 0;
					goto IL_0097;
				case 16:
					num4 = 0;
					goto IL_049a;
				case 0:
					fP4 = (fP4) + (cancelInputGroup.keyList[num7].randWeight);
					num7 += 1;
					goto IL_0097;
				case 2:
					if (num3 >= clip.cancelInputGroups.Count)
					{
						return;
					}
					num = 18;
					continue;
				case 5:
					num = ((num2 < clip.cancelInputGroups.Count) ? 3 : 14);
					continue;
				case 11:
					if (!(fP5) < ((ExprUtility.Multiply((-1691519837), (0)))))
					{
						num = 12;
						continue;
					}
					return;
				case 19:
					cancelInput = cancelInputGroup2.keyList[num4];
					fP5 = (fP5) - (cancelInput.randWeight);
					num = ((fP5) < ((0)) ? 1 : 6);
					continue;
				case 18:
					cancelInputGroup2 = clip.cancelInputGroups[num3];
					if ((cancelInputGroup2.time) >= (time))
					{
						num = 16;
						continue;
					}
					goto IL_02a1;
				case 14:
				{
					TSRandom tSRandom = ((EngineRuntime)(((BattleScriptComponent)(((Entity)(((Entity)(((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit)).Domain)).GetComponent<BattleScriptComponent>())).Engine)).random;
					FP zero = FP.Zero;
					FP fP3 = fP4;
					TraceRt.Rand((ExprUtility.Xor((-1520503891), (-1107084457))));
					fP5 = (((TSRandom)(tSRandom)).Range((zero), (fP3)));
					num3 = 0;
					goto IL_010d;
				}
				case 17:
					cLIP_HitDelimiter3.targetKey = (EInputKey)num5;
					goto IL_02a1;
				case 20:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_045e;
				case 9:
					if (num4 < cancelInputGroup2.keyList.Count)
					{
						num = 19;
						continue;
					}
					goto IL_02a1;
				case 6:
					num4 += 1;
					goto IL_049a;
				case 12:
					num3 += 1;
					goto IL_010d;
				case 3:
					{
						cancelInputGroup = clip.cancelInputGroups[num2];
						if ((cancelInputGroup.time) >= (time))
						{
							num = 10;
							continue;
						}
						goto IL_02f6;
					}
					IL_02f6:
					num = 20;
					continue;
					IL_0513:
					fP = fP2;
					cLIP_HitDelimiter = cLIP_HitDelimiter2;
					num = 13;
					continue;
					IL_010d:
					num = 2;
					continue;
					IL_02a1:
					num = 11;
					continue;
					IL_045e:
					num = 5;
					continue;
					IL_0533:
					num5 = num6;
					cLIP_HitDelimiter3 = cLIP_HitDelimiter4;
					num = 17;
					continue;
					IL_049a:
					num = 9;
					continue;
					IL_0097:
					num = 15;
					continue;
				}
				break;
			}
			int num8 = ExprUtility.Add((-1303822669), (1630728637));
			long serializedValue = time._serializedValue;
			TraceRt.E1((num8), ((int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))))));
			goto IL_01c6;
		}

		public unsafe override void OnUpdate(CLIP_HitDelimiter clip, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 31;
				goto IL_000c;
			}
			goto IL_0281;
			IL_0281:
			num = 34;
			goto IL_000c;
			IL_000c:
			CLIP_HitDelimiter cLIP_HitDelimiter11 = default;
			int num14 = default;
			CLIP_HitDelimiter cLIP_HitDelimiter2 = default;
			int num4 = default;
			CLIP_HitDelimiter cLIP_HitDelimiter4 = default;
			int num6 = default;
			CLIP_HitDelimiter cLIP_HitDelimiter16 = default;
			int num19 = default;
			CLIP_HitDelimiter cLIP_HitDelimiter15 = default;
			int num18 = default;
			int num10 = default;
			CLIP_HitDelimiter cLIP_HitDelimiter8 = default;
			CLIP_HitDelimiter cLIP_HitDelimiter18 = default;
			int num21 = default;
			CLIP_HitDelimiter cLIP_HitDelimiter13 = default;
			TeamEntity teamEntity3 = default;
			TeamEntity teamEntity2 = default;
			CLIP_HitDelimiter cLIP_HitDelimiter6 = default;
			int num8 = default;
			BattleTurnInfo battleTurnInfo = default;
			CLIP_HitDelimiter cLIP_HitDelimiter19 = default;
			int num23 = default;
			int num22 = default;
			Unit unit = default;
			CLIP_HitDelimiter cLIP_HitDelimiter9 = default;
			int num12 = default;
			BattleTurnInfo battleTurnInfo2 = default;
			TeamEntity teamEntity = default;
			BattleScriptComponent battleScriptComponent = default;
			Action<EventClip> action = default;
			while (true)
			{
				CLIP_HitDelimiter cLIP_HitDelimiter10;
				int num13;
				CLIP_HitDelimiter cLIP_HitDelimiter;
				int num3;
				CLIP_HitDelimiter cLIP_HitDelimiter20;
				int num24;
				CLIP_HitDelimiter cLIP_HitDelimiter7;
				int num9;
				CLIP_HitDelimiter cLIP_HitDelimiter17;
				int num20;
				CLIP_HitDelimiter cLIP_HitDelimiter12;
				int num15;
				CLIP_HitDelimiter cLIP_HitDelimiter3;
				int num5;
				CLIP_HitDelimiter cLIP_HitDelimiter5;
				int num7;
				CLIP_HitDelimiter cLIP_HitDelimiter14;
				int num16;
				int num17;
				switch (num)
				{
				case 28:
					cLIP_HitDelimiter11.bNeedCancel_t = (byte)num14 != 0;
					goto IL_0491;
				case 32:
					return;
				case 21:
					cLIP_HitDelimiter10 = clip;
					num13 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num14 = num13;
						cLIP_HitDelimiter11 = cLIP_HitDelimiter10;
						num = 40;
						continue;
					}
					goto IL_07cc;
				case 3:
					cLIP_HitDelimiter = cLIP_HitDelimiter2;
					num3 = TraceRt.WI((num4), (186080048));
					goto IL_08ea;
				case 11:
					cLIP_HitDelimiter4.bNeedCancel_t = (byte)num6 != 0;
					goto IL_035d;
				case 9:
					if ((time) >= (clip.targetTime))
					{
						num = 15;
						continue;
					}
					return;
				case 7:
					cLIP_HitDelimiter20 = cLIP_HitDelimiter16;
					num24 = TraceRt.WI((num19), (256440220));
					goto IL_087e;
				case 1:
					cLIP_HitDelimiter7 = cLIP_HitDelimiter15;
					num9 = num18;
					if (TraceRt.On)
					{
						num10 = num9;
						cLIP_HitDelimiter8 = cLIP_HitDelimiter7;
						num = 30;
						continue;
					}
					goto IL_08ca;
				case 35:
					if (!clip.bNeedCancel_t)
					{
						num = 26;
						continue;
					}
					goto IL_04d1;
				case 4:
					cLIP_HitDelimiter17 = cLIP_HitDelimiter18;
					num20 = TraceRt.WI((num21), (7224142));
					goto IL_085e;
				case 12:
					cLIP_HitDelimiter12 = cLIP_HitDelimiter13;
					num15 = (((TeamEntity)(teamEntity3)).CanGetAttackChance() ? 1 : 0);
					goto IL_08aa;
				case 17:
					num = ((((TeamEntity)(teamEntity2)).GetAp() > 0) ? 46 : 18);
					continue;
				case 25:
					cLIP_HitDelimiter3 = cLIP_HitDelimiter4;
					num5 = TraceRt.WI((num6), (99573154));
					goto IL_083e;
				case 34:
					((AActionClipHandler<CLIP_HitDelimiter>)(this)).OnUpdate((CLIP_HitDelimiter)(clip), (time));
					if (!clip.Triggered)
					{
						num = 36;
						continue;
					}
					return;
				case 43:
					cLIP_HitDelimiter6.bNeedCancel_t = (byte)num8 != 0;
					goto IL_0369;
				case 42:
					cLIP_HitDelimiter12 = cLIP_HitDelimiter13;
					num15 = 0;
					goto IL_08aa;
				case 8:
					cLIP_HitDelimiter5 = clip;
					num7 = 1;
					if (TraceRt.On)
					{
						num8 = num7;
						cLIP_HitDelimiter6 = cLIP_HitDelimiter5;
						num = 29;
						continue;
					}
					goto IL_07ec;
				case 41:
					((CLIP_HitDelimiterHandler)(this)).GetRandomExitPort((CLIP_HitDelimiter)(clip), (time));
					goto IL_02e9;
				case 23:
					num = ((battleTurnInfo.TurnType != ETurnType.Normal) ? 44 : 37);
					continue;
				case 10:
					cLIP_HitDelimiter18.bNeedCancel_t = (byte)num21 != 0;
					goto IL_035d;
				case 6:
					cLIP_HitDelimiter3 = cLIP_HitDelimiter19;
					num5 = num23 | num22;
					if (TraceRt.On)
					{
						num6 = num5;
						cLIP_HitDelimiter4 = cLIP_HitDelimiter3;
						num = 25;
						continue;
					}
					goto IL_083e;
				case 20:
					((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).TryManualCondition((EInputKey)((int)clip.targetKey));
					return;
				case 18:
					cLIP_HitDelimiter20 = clip;
					num24 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num19 = num24;
						cLIP_HitDelimiter16 = cLIP_HitDelimiter20;
						num = 7;
						continue;
					}
					goto IL_087e;
				case 44:
					cLIP_HitDelimiter17 = clip;
					num20 = (clip.bNeedCancel_t ? 1 : 0) | (1);
					if (TraceRt.On)
					{
						num21 = num20;
						cLIP_HitDelimiter18 = cLIP_HitDelimiter17;
						num = 4;
						continue;
					}
					goto IL_085e;
				case 13:
					cLIP_HitDelimiter14 = cLIP_HitDelimiter9;
					num16 = num12;
					num17 = (((BattleTurnInfo)(battleTurnInfo2)).bPerform ? 1 : 0);
					goto IL_081c;
				case 33:
					((TeamEntity)(teamEntity)).SetHoldBreakDefense((((byte)(0))) != 0, (((byte)(1))) != 0, (Unit)(unit));
					goto IL_0176;
				case 19:
					if (clip.bNeedCancel_t)
					{
						num = 9;
						continue;
					}
					return;
				case 40:
					cLIP_HitDelimiter10 = cLIP_HitDelimiter11;
					num13 = TraceRt.WI((num14), (524302027));
					goto IL_07cc;
				case 46:
				{
					NumericComponent numericComponent = ((Entity)(unit)).GetComponent<NumericComponent>();
					FP fP = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(177));
					if (((FP*)((nint)(&fP)))->AsInt() <= 0)
					{
						cLIP_HitDelimiter13 = clip;
						num = 12;
					}
					else
					{
						cLIP_HitDelimiter13 = clip;
						num = 42;
					}
					continue;
				}
				case 45:
					cLIP_HitDelimiter = clip;
					num3 = 1;
					if (TraceRt.On)
					{
						num4 = num3;
						cLIP_HitDelimiter2 = cLIP_HitDelimiter;
						num = 3;
						continue;
					}
					goto IL_08ea;
				case 2:
					cLIP_HitDelimiter2.Triggered = (byte)num4 != 0;
					num = ((clip.targetKey != EInputKey.None) ? 20 : 14);
					continue;
				case 16:
					if (clip.bNeedCancel_t)
					{
						num = 41;
						continue;
					}
					goto IL_02e9;
				case 27:
					if (((BattleScriptComponent)(battleScriptComponent)).IsBattleEnd())
					{
						num = 8;
						continue;
					}
					goto IL_0369;
				case 38:
					cLIP_HitDelimiter8.bNeedCancel_t = (byte)num10 != 0;
					goto IL_04d1;
				case 24:
					cLIP_HitDelimiter16.bNeedCancel_t = (byte)num19 != 0;
					goto IL_04d1;
				case 5:
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					if (((BattleScriptComponent)(battleScriptComponent)).InBattle())
					{
						num = 39;
						continue;
					}
					goto IL_04d1;
				case 22:
					cLIP_HitDelimiter14 = cLIP_HitDelimiter9;
					num16 = num12;
					num17 = 0;
					goto IL_081c;
				case 37:
				{
					bool num11 = clip.bNeedCancel_t | (((battleTurnInfo.AttackerTeamID == ((TeamEntity)(teamEntity2)).TeamId) ? 1 : 0) == 0);
					if (battleTurnInfo2 != null)
					{
						num12 = (num11 ? 1 : 0);
						cLIP_HitDelimiter9 = clip;
						num = 13;
					}
					else
					{
						num12 = (num11 ? 1 : 0);
						cLIP_HitDelimiter9 = clip;
						num = 22;
					}
					continue;
				}
				case 26:
					if (((TeamEntity)(teamEntity2)).GetPp() <= 0)
					{
						num = 17;
						continue;
					}
					goto IL_04d1;
				case 36:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (!clip.bNeedCancel_t)
					{
						num = 5;
						continue;
					}
					goto IL_02e9;
				case 30:
					cLIP_HitDelimiter7 = cLIP_HitDelimiter8;
					num9 = TraceRt.WI((num10), (ExprUtility.Xor((-857004242), (-574439573))));
					goto IL_08ca;
				case 0:
					action(clip);
					return;
				case 29:
					cLIP_HitDelimiter5 = cLIP_HitDelimiter6;
					num7 = TraceRt.WI((num8), (69563945));
					goto IL_07ec;
				case 47:
					if (((TeamEntity)(teamEntity)).bHoldBreakDefense > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 33;
						continue;
					}
					goto IL_0176;
				case 14:
				{
					Action<EventClip> onTriggerEvent = clip.OnTriggerEvent;
					if (onTriggerEvent == null)
					{
						action = onTriggerEvent;
						num = 32;
					}
					else
					{
						action = onTriggerEvent;
						num = 0;
					}
					continue;
				}
				case 39:
				{
					teamEntity2 = ((Entity)(unit)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0) as TeamEntity;
					teamEntity3 = ((Entity)(unit)).GetRelativeEntity((((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0) as TeamEntity;
					int num2 = ((BattleScriptComponent)(battleScriptComponent)).GetCurTurn();
					battleTurnInfo = ((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo();
					battleTurnInfo2 = ((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo((num2 + ExprUtility.Xor((-2097817526), (-2097817525))));
					if (((TeamEntity)(teamEntity2)).CheckCanSupport((((byte)(0))) != 0))
					{
						num = 21;
						continue;
					}
					goto IL_0491;
				}
				case 15:
					{
						teamEntity = ((Entity)(unit)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(1))) != 0) as TeamEntity;
						if (teamEntity != null)
						{
							num = 47;
							continue;
						}
						goto IL_0176;
					}
					IL_0369:
					num = 23;
					continue;
					IL_083e:
					num6 = num5;
					cLIP_HitDelimiter4 = cLIP_HitDelimiter3;
					num = 11;
					continue;
					IL_08ea:
					num4 = num3;
					cLIP_HitDelimiter2 = cLIP_HitDelimiter;
					num = 2;
					continue;
					IL_08aa:
					num18 = num15;
					cLIP_HitDelimiter15 = cLIP_HitDelimiter12;
					num = 1;
					continue;
					IL_085e:
					num21 = num20;
					cLIP_HitDelimiter18 = cLIP_HitDelimiter17;
					num = 10;
					continue;
					IL_0491:
					num = 27;
					continue;
					IL_04d1:
					num = 16;
					continue;
					IL_07cc:
					num14 = num13;
					cLIP_HitDelimiter11 = cLIP_HitDelimiter10;
					num = 28;
					continue;
					IL_08ca:
					num10 = num9;
					cLIP_HitDelimiter8 = cLIP_HitDelimiter7;
					num = 38;
					continue;
					IL_0176:
					num = 45;
					continue;
					IL_081c:
					num22 = num17;
					num23 = num16;
					cLIP_HitDelimiter19 = cLIP_HitDelimiter14;
					num = 6;
					continue;
					IL_087e:
					num19 = num24;
					cLIP_HitDelimiter16 = cLIP_HitDelimiter20;
					num = 24;
					continue;
					IL_02e9:
					num = 19;
					continue;
					IL_035d:
					num = 35;
					continue;
					IL_07ec:
					num8 = num7;
					cLIP_HitDelimiter6 = cLIP_HitDelimiter5;
					num = 43;
					continue;
				}
				break;
			}
			int num25 = 141085232;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num25), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
			goto IL_0281;
		}

		private void Clear(CLIP_HitDelimiter clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_0093;
			IL_0093:
			num = 4;
			goto IL_000c;
			IL_000c:
			Unit unit = default;
			SkillComponent skillComponent = default;
			CLIP_HitDelimiter cLIP_HitDelimiter2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (clip.bSetEvent)
					{
						num = 1;
						continue;
					}
					return;
				case 2:
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 0;
						continue;
					}
					goto IL_01c7;
				case 1:
					((Unit)(unit)).SetAttackRecovery((((byte)(0))) != 0);
					if (unit != null)
					{
						num = 3;
						continue;
					}
					goto IL_01c7;
				case 3:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 2;
						continue;
					}
					goto IL_01c7;
				case 0:
					{
						List<EInputKey>.Enumerator enumerator = clip.inputKeyInfos.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0139:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_011d;
									}
									EInputKey current = enumerator.Current;
									((SkillComponent)(skillComponent)).RemoveAbortInput((EInputKey)((int)current));
									goto IL_0139;
									continue;
									end_IL_011d:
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
						goto IL_01c7;
					}
					IL_01c7:
					num = 2;
					while (true)
					{
						CLIP_HitDelimiter cLIP_HitDelimiter;
						int num2;
						switch (num)
						{
						case 0:
							cLIP_HitDelimiter = cLIP_HitDelimiter2;
							num2 = TraceRt.WI((num3), (192995668));
							break;
						case 1:
							cLIP_HitDelimiter2.bSetEvent = (byte)num3 != 0;
							return;
						default:
							((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_OnCheckInput>)(new Action<Evt_OnCheckInput>(clip.OnCheckInput)));
							cLIP_HitDelimiter = clip;
							num2 = 0;
							if (TraceRt.On)
							{
								num3 = num2;
								cLIP_HitDelimiter2 = cLIP_HitDelimiter;
								num = 0;
								continue;
							}
							break;
						}
						num3 = num2;
						cLIP_HitDelimiter2 = cLIP_HitDelimiter;
						num = 1;
					}
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-655565763), (995908269))));
			goto IL_0093;
		}

		public override void OnExit(CLIP_HitDelimiter clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0098;
			IL_0098:
			num = 5;
			goto IL_000b;
			IL_000b:
			CLIP_HitDelimiter cLIP_HitDelimiter2 = default;
			int num3 = default;
			while (true)
			{
				CLIP_HitDelimiter cLIP_HitDelimiter;
				int num2;
				switch (num)
				{
				case 4:
					cLIP_HitDelimiter = cLIP_HitDelimiter2;
					num2 = TraceRt.WI((num3), (0x376C5C3F ^ 761305635));
					goto IL_00db;
				case 0:
					((CLIP_HitDelimiterHandler)(this)).Clear((CLIP_HitDelimiter)(clip));
					cLIP_HitDelimiter = clip;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_HitDelimiter2 = cLIP_HitDelimiter;
						num = 4;
						continue;
					}
					goto IL_00db;
				case 2:
					cLIP_HitDelimiter2.bEnter = (byte)num3 != 0;
					goto IL_00ac;
				case 5:
					if (clip.bEnter)
					{
						num = 0;
						continue;
					}
					goto IL_00ac;
				case 1:
					{
						((AActionClipHandler<CLIP_HitDelimiter>)(this)).OnExit((CLIP_HitDelimiter)(clip));
						return;
					}
					IL_00ac:
					num = 1;
					continue;
					IL_00db:
					num3 = num2;
					cLIP_HitDelimiter2 = cLIP_HitDelimiter;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((140557162));
			goto IL_0098;
		}

		public override void OnRootDestroyed(CLIP_HitDelimiter clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0028;
			IL_0028:
			num = 0;
			goto IL_0008;
			IL_0008:
			CLIP_HitDelimiter cLIP_HitDelimiter2 = default;
			int num3 = default;
			while (true)
			{
				CLIP_HitDelimiter cLIP_HitDelimiter;
				int num2;
				switch (num)
				{
				case 0:
					if (clip.bEnter)
					{
						num = 2;
						continue;
					}
					goto IL_00a5;
				case 1:
					cLIP_HitDelimiter2.bEnter = (byte)num3 != 0;
					goto IL_00a5;
				case 3:
					cLIP_HitDelimiter = cLIP_HitDelimiter2;
					num2 = TraceRt.WI((num3), (473453072));
					goto IL_00bd;
				case 2:
					((CLIP_HitDelimiterHandler)(this)).Clear((CLIP_HitDelimiter)(clip));
					cLIP_HitDelimiter = clip;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_HitDelimiter2 = cLIP_HitDelimiter;
						num = 3;
						continue;
					}
					goto IL_00bd;
				case 4:
					{
						((AActionClipHandler<CLIP_HitDelimiter>)(this)).OnRootDestroyed((CLIP_HitDelimiter)(clip));
						return;
					}
					IL_00a5:
					num = 4;
					continue;
					IL_00bd:
					num3 = num2;
					cLIP_HitDelimiter2 = cLIP_HitDelimiter;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((51295875));
			goto IL_0028;
		}
	}
}
