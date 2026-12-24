namespace VGame.UniScript.Impl
{
	public class CLIP_MoveSkillTimeRangeHandler : AActionClipHandler<CLIP_MoveSkillTimeRange>
	{
		public override void OnEnter(CLIP_MoveSkillTimeRange clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_00a8;
			IL_00a8:
			num = 9;
			goto IL_000c;
			IL_000c:
			SkillComponent skillComponent = default;
			CLIP_MoveSkillTimeRange cLIP_MoveSkillTimeRange = default;
			object obj = default;
			CLIP_MoveSkillTimeRange cLIP_MoveSkillTimeRange5 = default;
			int num3 = default;
			Unit unit = default;
			ActionTrack actionTrack = default;
			CLIP_MoveSkillTimeRange cLIP_MoveSkillTimeRange2 = default;
			CLIP_RootMotion cLIP_RootMotion = default;
			IActionClip current = default;
			CLIP_RootMotion cLIP_RootMotion2 = default;
			while (true)
			{
				CLIP_MoveSkillTimeRange cLIP_MoveSkillTimeRange6;
				object obj3;
				CLIP_MoveSkillTimeRange cLIP_MoveSkillTimeRange4;
				int num2;
				switch (num)
				{
				case 2:
					((SkillComponent)(skillComponent)).CurMoveSkillType = (EMoveSkillType)((int)clip.MoveType);
					goto IL_018b;
				case 1:
					cLIP_MoveSkillTimeRange6 = cLIP_MoveSkillTimeRange;
					obj3 = obj;
					TraceRt.WO((obj3), (183050750));
					goto IL_01e1;
				case 0:
					cLIP_MoveSkillTimeRange5.bEnter = (byte)num3 != 0;
					if (((Timeline)((ActionClip)(clip)).root).Fail)
					{
						return;
					}
					num = 10;
					continue;
				case 8:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 6;
					continue;
				case 9:
					cLIP_MoveSkillTimeRange4 = clip;
					num2 = 1;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_MoveSkillTimeRange5 = cLIP_MoveSkillTimeRange4;
						num = 7;
						continue;
					}
					goto IL_01c1;
				case 4:
					cLIP_MoveSkillTimeRange6 = clip;
					obj3 = null;
					if (TraceRt.On)
					{
						obj = obj3;
						cLIP_MoveSkillTimeRange = cLIP_MoveSkillTimeRange6;
						num = 1;
						continue;
					}
					goto IL_01e1;
				case 6:
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 2;
						continue;
					}
					goto IL_018b;
				case 10:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 8;
					continue;
				case 7:
					cLIP_MoveSkillTimeRange4 = cLIP_MoveSkillTimeRange5;
					num2 = TraceRt.WI((num3), (ExprUtility.Add((-367589924), (724622919))));
					goto IL_01c1;
				case 5:
					{
						cLIP_MoveSkillTimeRange.rootMotionClip = (CLIP_RootMotion)obj;
						using (IEnumerator<IDirectable> enumerator = ((IDirector)(((ActionClip)(clip)).root)).children.GetEnumerator())
						{
							while (true)
							{
								IL_0416:
								num = 1;
								while (true)
								{
									switch (num)
									{
									default:
										if (clip.rootMotionClip == null)
										{
											break;
										}
										goto end_IL_03f0;
									case 1:
									{
										if (!enumerator.MoveNext())
										{
											goto end_IL_03f0;
										}
										switch (0)
										{
										}
										using (IEnumerator<IDirectable> enumerator2 = ((IDirectable)(enumerator.Current)).children.GetEnumerator())
										{
											while (true)
											{
												IL_03d0:
												num = 1;
												while (true)
												{
													switch (num)
													{
													case 1:
														if (!enumerator2.MoveNext())
														{
															goto end_IL_039d;
														}
														num = 0;
														while (true)
														{
															switch (num)
															{
															case 1:
															{
																List<IActionClip>.Enumerator enumerator3 = ((TimelineTrack)(actionTrack)).clips.GetEnumerator();
																try
																{
																	while (true)
																	{
																		IL_0332:
																		num = 1;
																		while (true)
																		{
																			CLIP_MoveSkillTimeRange cLIP_MoveSkillTimeRange3;
																			object obj2;
																			switch (num)
																			{
																			case 1:
																				if (!enumerator3.MoveNext())
																				{
																					goto end_IL_02b2;
																				}
																				num = 4;
																				continue;
																			case 2:
																				cLIP_MoveSkillTimeRange3 = cLIP_MoveSkillTimeRange2;
																				obj2 = cLIP_RootMotion;
																				TraceRt.WO((obj2), (488006765));
																				break;
																			case 3:
																				cLIP_MoveSkillTimeRange3 = clip;
																				obj2 = current as CLIP_RootMotion;
																				if (TraceRt.On)
																				{
																					cLIP_RootMotion = (CLIP_RootMotion)obj2;
																					cLIP_MoveSkillTimeRange2 = cLIP_MoveSkillTimeRange3;
																					num = 2;
																					continue;
																				}
																				break;
																			default:
																				goto IL_0313;
																			case 0:
																				cLIP_MoveSkillTimeRange2.rootMotionClip = cLIP_RootMotion;
																				goto end_IL_02b2;
																			}
																			cLIP_RootMotion = (CLIP_RootMotion)obj2;
																			cLIP_MoveSkillTimeRange2 = cLIP_MoveSkillTimeRange3;
																			num = 0;
																			continue;
																			IL_0313:
																			current = enumerator3.Current;
																			if (current is CLIP_RootMotion)
																			{
																				num = 3;
																				continue;
																			}
																			goto IL_0332;
																			continue;
																			end_IL_02b2:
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
																		((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
																		break;
																	}
																}
																goto end_IL_0258;
															}
															}
															actionTrack = enumerator2.Current as ActionTrack;
															if (actionTrack == null)
															{
																goto end_IL_039f;
															}
															num = 1;
															continue;
															end_IL_0258:
															break;
														}
														goto IL_03b0;
													default:
														{
															if (clip.rootMotionClip == null)
															{
																break;
															}
															goto end_IL_039d;
														}
														end_IL_039f:
														break;
													}
													goto IL_03d0;
													IL_03b0:
													num = 0;
													continue;
													end_IL_039d:
													break;
												}
												break;
											}
										}
										num = 0;
										continue;
									}
									}
									goto IL_0416;
									continue;
									end_IL_03f0:
									break;
								}
								break;
							}
						}
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								return;
							case 0:
								((MotionWarpingData)(cLIP_RootMotion2.motionWarppingData)).InitWrap((Entity)(unit));
								return;
							}
							CLIP_RootMotion rootMotionClip = clip.rootMotionClip;
							if (rootMotionClip == null)
							{
								cLIP_RootMotion2 = rootMotionClip;
								num = 1;
							}
							else
							{
								cLIP_RootMotion2 = rootMotionClip;
								num = 0;
							}
						}
					}
					IL_018b:
					num = 4;
					continue;
					IL_01e1:
					obj = obj3;
					cLIP_MoveSkillTimeRange = cLIP_MoveSkillTimeRange6;
					num = 5;
					continue;
					IL_01c1:
					num3 = num2;
					cLIP_MoveSkillTimeRange5 = cLIP_MoveSkillTimeRange4;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((396396006));
			goto IL_00a8;
		}

		public override void OnExit(CLIP_MoveSkillTimeRange clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_00cc;
			IL_00cc:
			num = 4;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			CLIP_MoveSkillTimeRange cLIP_MoveSkillTimeRange = default;
			SkillComponent skillComponent = default;
			Unit unit = default;
			while (true)
			{
				CLIP_MoveSkillTimeRange cLIP_MoveSkillTimeRange2;
				int num3;
				switch (num)
				{
				case 0:
					cLIP_MoveSkillTimeRange2 = clip;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_MoveSkillTimeRange = cLIP_MoveSkillTimeRange2;
						num = 5;
						continue;
					}
					goto IL_0146;
				case 3:
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 2;
						continue;
					}
					return;
				case 7:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					((SkillComponent)(skillComponent)).CurMoveSkillType = (EMoveSkillType)(0);
					return;
				case 5:
					cLIP_MoveSkillTimeRange2 = cLIP_MoveSkillTimeRange;
					num3 = TraceRt.WI((num2), (164199042));
					goto IL_0146;
				case 4:
					if (clip.bEnter)
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					{
						cLIP_MoveSkillTimeRange.bEnter = (byte)num2 != 0;
						unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
						if (unit != null)
						{
							num = 7;
							continue;
						}
						return;
					}
					IL_0146:
					num2 = num3;
					cLIP_MoveSkillTimeRange = cLIP_MoveSkillTimeRange2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((451566278));
			goto IL_00cc;
		}

		public unsafe override void OnUpdate(CLIP_MoveSkillTimeRange clip, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_03f2;
			IL_03f2:
			num = 10;
			goto IL_000c;
			IL_000c:
			TSVector zero = default;
			TSVector zero2 = default;
			TSQuaternion identity = default;
			int num3 = default;
			SerializableUnit serializableUnit = default;
			ref TSVector reference11 = default;
			FP x = default;
			TSVector tSVector = default;
			TSVector tSVector2 = default;
			ref TSVector reference2 = default;
			ref TSVector reference5 = default;
			TSVector tSVector3 = default;
			int num2 = default;
			Unit unit = default;
			bool flag = default;
			ref TSVector reference3 = default;
			FP y = default;
			ref TSVector reference10 = default;
			TSVector tSVector4 = default;
			SkillComponent skillComponent = default;
			ref TSVector reference8 = default;
			FP z = default;
			while (true)
			{
				ref TSVector reference;
				ref TSVector reference7;
				FP fP2;
				ref TSVector reference4;
				ref TSVector reference12;
				FP fP5;
				ref TSVector reference9;
				ref TSVector reference6;
				FP fP;
				switch (num)
				{
				case 22:
				{
					zero = TSVector.zero;
					TSQuaternion identity3 = TSQuaternion.identity;
					zero2 = TSVector.zero;
					identity = TSQuaternion.identity;
					num3 = ExprUtility.Add((-201418147), (201418157));
					((RootMotionData)(clip.rootMotionClip.rootMotionData)).GetSampleData((clip.rootMotionClip.lastTime), ref *(TSVector*)((UIntPtr)(&zero2)), ref *(TSQuaternion*)((UIntPtr)(&identity)));
					((RootMotionData)(clip.rootMotionClip.rootMotionData)).GetSampleData(((clip.rootMotionClip.lastTime) + (((num3)) * (EngineTime.fixedDeltaTime_Orignal))), ref *(TSVector*)((UIntPtr)(&zero)), ref *(TSQuaternion*)((UIntPtr)(&identity3)));
					serializableUnit = ((ActionClip)(clip)).actor as SerializableUnit;
					if (serializableUnit != null)
					{
						num = 5;
						continue;
					}
					return;
				}
				case 28:
					reference11.x = x;
					reference = ref tSVector;
					if (!(tSVector2.y) <= ((FP)(755033775)))
					{
						reference2 = ref reference;
						num = 17;
						continue;
					}
					goto IL_094a;
				case 10:
					if (clip.rootMotionClip == null)
					{
						return;
					}
					num = 26;
					continue;
				case 21:
					reference7 = ref reference5;
					fP2 = (tSVector3.z) / ((num2));
					goto IL_0992;
				case 18:
				{
					TSVector tSVector5 = ((Unit)(unit)).Position;
					TSVector tSVector6 = ((Unit)(BattleUtil.GetEnemyTarget((Unit)(unit)))).Position;
					tSVector3 = (tSVector5) + (((tSVector6) - (tSVector5)) * (clip.rootMotionClip.motionWarppingData.percentToEnemy));
					((MotionWarpingData)(clip.rootMotionClip.motionWarppingData)).GetOrCacheTarget(ref *(TSVector*)((UIntPtr)(&tSVector3)));
					tSVector3 = ((Unit)(unit)).InverseTransformPoint((tSVector3));
					tSVector3 = (tSVector3) + (clip.rootMotionClip.motionWarppingData.offset);
					TSVector zero3 = TSVector.zero;
					TSQuaternion identity2 = TSQuaternion.identity;
					FP fP3 = (clip.rootMotionClip.motionWarppingData.endTime) + (((clip.rootMotionClip.startCutFrame)) * (EngineTime.fixedDeltaTime_Orignal));
					FP fP4 = ((clip.rootMotionClip.motionWarppingData.endTime) - (time)) / (EngineTime.fixedDeltaTime_Orignal);
					num2 = TSMath.Max((((FP*)((nint)(&fP4)))->AsInt()), (1));
					((RootMotionData)(clip.rootMotionClip.rootMotionData)).GetSampleData((fP3), ref *(TSVector*)((UIntPtr)(&zero3)), ref *(TSQuaternion*)((UIntPtr)(&identity2)));
					tSVector2 = (zero3) - (zero2);
					flag = (TSVector.Dot((tSVector), (tSVector3))) > ((0));
					bool forceAlign = clip.rootMotionClip.motionWarppingData.forceAlign;
					if (flag | forceAlign)
					{
						num = 9;
						continue;
					}
					tSVector = TSVector.zero;
					goto IL_057d;
				}
				case 23:
					((Unit)(((SerializableUnit)(serializableUnit)).Unit)).Position = (((Unit)(unit)).TransformPoint((tSVector3)));
					tSVector = TSVector.zero;
					goto IL_057d;
				case 3:
					reference4 = ref reference5;
					if (flag)
					{
						reference5 = ref reference4;
						num = 7;
						continue;
					}
					goto IL_0984;
				case 11:
					if ((clip.rootMotionClip.motionWarppingData.startTime) < ((time) + ((num3))))
					{
						num = 2;
						continue;
					}
					goto IL_057d;
				case 19:
					reference3.y = y;
					reference4 = ref tSVector;
					if (!(tSVector2.z) <= ((FP)(755033775)))
					{
						reference5 = ref reference4;
						num = 3;
						continue;
					}
					goto IL_0984;
				case 25:
					reference12 = ref reference10;
					fP5 = (tSVector3.x) / ((num2));
					goto IL_091e;
				case 9:
					reference9 = ref tSVector;
					if (!(tSVector2.x) <= ((FP)(755033775)))
					{
						reference10 = ref reference9;
						num = 24;
						continue;
					}
					goto IL_0910;
				case 16:
				{
					TSVector tSVector8 = new TSVector(tSVector.x, tSVector.y, tSVector.z);
					TSVector tSVector9 = (((SerializableUnit)(serializableUnit)).Rotation) * (tSVector8);
					tSVector4 = (tSVector4) + (tSVector9);
					goto IL_08b3;
				}
				case 0:
					skillComponent = ((Entity)(((SerializableUnit)(serializableUnit)).Unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 29;
						continue;
					}
					return;
				case 14:
					if (((CCommonSkill)(((SkillComponent)(((Entity)(((Entity)(((SerializableUnit)(serializableUnit)).Unit)).GetRelativeEntity((((byte)(0))) != 0, (((byte)(1))) != 0))).GetComponent<SkillComponent>())).CurrentSkill.SkillConfig)).Id == ExprUtility.Add((-1438604433), (1528608637)))
					{
						num = 6;
						continue;
					}
					goto IL_072d;
				case 27:
					reference6 = ref reference2;
					fP = ((tSVector.y) * (tSVector3.y)) / (tSVector2.y);
					goto IL_0958;
				case 29:
					((SkillComponent)(skillComponent)).CurPredictPos = (tSVector4);
					return;
				case 20:
					reference12 = ref reference10;
					fP5 = ((tSVector.x) * (tSVector3.x)) / (tSVector2.x);
					goto IL_091e;
				case 1:
				{
					TSVector tSVector7 = (((Unit)(unit)).Rotation) * (tSVector);
					tSVector4 = (tSVector4) + (tSVector7);
					goto IL_08b3;
				}
				case 24:
					reference9 = ref reference10;
					if (flag)
					{
						reference10 = ref reference9;
						num = 20;
						continue;
					}
					goto IL_0910;
				case 13:
					reference8.z = z;
					if ((((time) + ((num3))) + (((Entity)(unit)).BattleFixedDeltaTime())) > (clip.rootMotionClip.motionWarppingData.endTime))
					{
						num = 23;
						continue;
					}
					goto IL_057d;
				case 6:
					if (((CSubSkill)(((SkillComponent)(((Entity)(((SerializableUnit)(serializableUnit)).Unit)).GetComponent<SkillComponent>())).SubSkillConfigClone)).SkillTag == ESkillBindType.PerformSKillTag0)
					{
						goto IL_057d;
					}
					goto IL_072d;
				case 5:
					tSVector4 = ((Unit)(((SerializableUnit)(serializableUnit)).Unit)).Position;
					tSVector = (TSQuaternion.Inverse((identity))) * ((zero) - (zero2));
					if (((SerializableUnit)(serializableUnit)).Unit == null)
					{
						if (UnityUtil.IsEditor)
						{
							num = 16;
							continue;
						}
						goto IL_08b3;
					}
					num = 8;
					continue;
				case 8:
					unit = ((SerializableUnit)(serializableUnit)).Unit;
					if (clip.rootMotionClip.motionWarping)
					{
						num = 11;
						continue;
					}
					goto IL_057d;
				case 2:
					if ((clip.rootMotionClip.motionWarppingData.endTime) >= ((time) + ((num3))))
					{
						num = 15;
						continue;
					}
					goto IL_057d;
				case 15:
					if (((MotionWarpingData)(clip.rootMotionClip.motionWarppingData)).CheckWrapResult((Entity)(((SerializableUnit)(serializableUnit)).Unit)))
					{
						num = 14;
						continue;
					}
					goto IL_057d;
				case 26:
					if (clip.rootMotionClip.rootMotionData == null)
					{
						return;
					}
					num = 22;
					continue;
				case 7:
					reference7 = ref reference5;
					fP2 = ((tSVector.z) * (tSVector3.z)) / (tSVector2.z);
					goto IL_0992;
				case 12:
					reference6 = ref reference2;
					fP = (tSVector3.y) / ((num2));
					goto IL_0958;
				case 17:
					{
						reference = ref reference2;
						if (flag)
						{
							reference2 = ref reference;
							num = 27;
							continue;
						}
						goto IL_094a;
					}
					IL_0992:
					z = fP2;
					reference8 = ref reference7;
					num = 13;
					continue;
					IL_094a:
					reference2 = ref reference;
					num = 12;
					continue;
					IL_0984:
					reference5 = ref reference4;
					num = 21;
					continue;
					IL_0958:
					y = fP;
					reference3 = ref reference6;
					num = 19;
					continue;
					IL_072d:
					num = 18;
					continue;
					IL_057d:
					num = 1;
					continue;
					IL_08b3:
					num = 0;
					continue;
					IL_0910:
					reference10 = ref reference9;
					num = 25;
					continue;
					IL_091e:
					x = fP5;
					reference11 = ref reference12;
					num = 28;
					continue;
				}
				break;
			}
			int num4 = 171841476;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num4), ((int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))))));
			goto IL_03f2;
		}

		public override void OnRootDestroyed(CLIP_MoveSkillTimeRange clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00f8;
			IL_00f8:
			num = 3;
			goto IL_000b;
			IL_000b:
			SkillComponent skillComponent = default;
			CLIP_MoveSkillTimeRange cLIP_MoveSkillTimeRange2 = default;
			int num3 = default;
			Unit unit = default;
			while (true)
			{
				CLIP_MoveSkillTimeRange cLIP_MoveSkillTimeRange;
				int num2;
				switch (num)
				{
				case 0:
					((SkillComponent)(skillComponent)).CurMoveSkillType = (EMoveSkillType)(0);
					return;
				case 6:
					cLIP_MoveSkillTimeRange = cLIP_MoveSkillTimeRange2;
					num2 = TraceRt.WI((num3), (351673581));
					goto IL_0143;
				case 3:
					if (clip.bEnter)
					{
						num = 5;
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
					return;
				case 7:
					cLIP_MoveSkillTimeRange2.bEnter = (byte)num3 != 0;
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 4;
						continue;
					}
					return;
				case 5:
					cLIP_MoveSkillTimeRange = clip;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_MoveSkillTimeRange2 = cLIP_MoveSkillTimeRange;
						num = 6;
						continue;
					}
					goto IL_0143;
				case 4:
					{
						if (!((Entity)(unit)).IsDisposed)
						{
							num = 2;
							continue;
						}
						return;
					}
					IL_0143:
					num3 = num2;
					cLIP_MoveSkillTimeRange2 = cLIP_MoveSkillTimeRange;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((385528643));
			goto IL_00f8;
		}
	}
}
