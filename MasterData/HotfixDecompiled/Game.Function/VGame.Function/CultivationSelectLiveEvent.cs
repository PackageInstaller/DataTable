namespace VGame.Function
{
	[Event(SceneType.Client)]
	public class CultivationSelectLiveEvent : AEvent<Evt_CultivationSelectLive>
	{
		protected unsafe override void Run(Scene scene, Evt_CultivationSelectLive evt)
		{
			int num = 1;
			CultivationComponent cultivationComponent = default;
			CultivationScriptComponent cultivationScriptComponent = default;
			CultivationCharacterData cultivationCharacterData = default;
			HashSet<CultivationCharacterData> hashSet = default;
			int num5 = default;
			CultivationCharacterScheduleChangeInfo item3 = default;
			CultivationCharacterScheduleChangeInfo item4 = default;
			CultivationCharacterData cultivationCharacterData4 = default;
			CultivationCharacterData cultivationCharacterData3 = default;
			CultivationCharacterScheduleChangeInfo item5 = default;
			CultivationCharacterScheduleChangeInfo item = default;
			int num4 = default;
			CultivationCharacterData cultivationCharacterData2 = default;
			CultivationCharacterScheduleChangeInfo item2 = default;
			CultivationCharacterData cultivationCharacterData5 = default;
			CultivationCharacterScheduleChangeInfo item6 = default;
			HashSet<CultivationCharacterData> hashSet2 = default;
			CultivationCharacterData cultivationCharacterData6 = default;
			while (true)
			{
				switch (num)
				{
				default:
					cultivationComponent = ((Entity)(scene)).CultivationComp();
					cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
					cultivationCharacterData = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)evt.CharacterIP));
					if (cultivationCharacterData == null)
					{
						return;
					}
					break;
				case 0:
				{
					CultivationScheduleComponent cultivationScheduleComponent = ((CultivationComponent)(cultivationComponent)).ScheduleComp();
					List<CultivationCharacterScheduleChangeInfo> list = new List<CultivationCharacterScheduleChangeInfo>();
					PooledObject<HashSet<CultivationCharacterData>> pooledObject = HashSetPool<CultivationCharacterData>.Get(out *(HashSet<CultivationCharacterData>*)((UIntPtr)(&hashSet)));
					try
					{
						num = 6;
						HashSet<CultivationCharacterData>.Enumerator enumerator;
						while (true)
						{
							int num6;
							switch (num)
							{
							case 3:
								num = ((!((CultivationCharacterData)(cultivationCharacterData)).GetLiveHostFlag()) ? 12 : 7);
								continue;
							case 5:
							{
								bool flag2 = (byte)num5 != 0;
								if (((CultivationScheduleComponent)(cultivationScheduleComponent)).ScheduleLive((CultivationCharacterData)(cultivationCharacterData), (evt.LiveID), ((flag2 ? ((byte)1) : ((byte)0))) != 0, out *(CultivationCharacterScheduleChangeInfo*)((UIntPtr)(&item3))))
								{
									num = 4;
									continue;
								}
								break;
							}
							case 11:
								if (((CultivationScheduleComponent)(cultivationScheduleComponent)).ScheduleLive((CultivationCharacterData)(cultivationCharacterData), (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, out *(CultivationCharacterScheduleChangeInfo*)((UIntPtr)(&item4))))
								{
									num = 2;
									continue;
								}
								break;
							case 4:
								list.Add(item3);
								break;
							case 7:
								num6 = ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_02c4;
							default:
								VGame.LinqExtensions.AddRange((HashSet<CultivationCharacterData>)(hashSet), (IEnumerable<CultivationCharacterData>)(((CultivationScriptComponent)(cultivationScriptComponent)).GetScheduledCharacters((cfg.Cultivation.ECharacterScheduleType)(2))));
								cultivationCharacterData4 = ((CultivationScriptComponent)(cultivationScriptComponent)).GetLiveHostCharacter();
								num = ((!evt.MultiChange) ? 1 : 10);
								continue;
							case 8:
								if (cultivationCharacterData == cultivationCharacterData4)
								{
									num = 13;
									continue;
								}
								goto IL_0145;
							case 0:
							{
								int num7 = ((CultivationCharacterData)(cultivationCharacterData3)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(2));
								if (((CultivationScheduleComponent)(cultivationScheduleComponent)).ScheduleLive((CultivationCharacterData)(cultivationCharacterData3), (num7), (((byte)(1))) != 0, out *(CultivationCharacterScheduleChangeInfo*)((UIntPtr)(&item5))))
								{
									num = 9;
									continue;
								}
								goto IL_0145;
							}
							case 9:
								list.Add(item5);
								goto IL_0145;
							case 12:
								num6 = ((cultivationCharacterData4 == null) ? 1 : 0);
								goto IL_02c4;
							case 2:
								list.Add(item4);
								break;
							case 1:
								num = ((evt.LiveID != 0) ? 3 : 8);
								continue;
							case 13:
								cultivationCharacterData3 = ((CultivationScriptComponent)(cultivationScriptComponent)).GetNextLiveCharacter((cfg.ip_character.IPCharacterEnum)((int)cultivationCharacterData.IP));
								if (cultivationCharacterData3 != null)
								{
									num = 0;
									continue;
								}
								goto IL_0145;
							case 10:
								{
									((HashSet<CultivationCharacterData>)(hashSet)).Add((CultivationCharacterData)(cultivationCharacterData));
									enumerator = hashSet.GetEnumerator();
									try
									{
										while (true)
										{
											IL_03a0:
											num = 4;
											while (true)
											{
												int num2;
												switch (num)
												{
												case 7:
													list.Add(item);
													break;
												case 3:
												{
													int num3 = num4;
													bool flag = cultivationCharacterData2 == cultivationCharacterData;
													if (((CultivationScheduleComponent)(cultivationScheduleComponent)).ScheduleLive((CultivationCharacterData)(cultivationCharacterData2), (num3), ((flag ? ((byte)1) : ((byte)0))) != 0, out *(CultivationCharacterScheduleChangeInfo*)((UIntPtr)(&item2))))
													{
														num = 6;
														continue;
													}
													break;
												}
												case 1:
													if (cultivationCharacterData2 == cultivationCharacterData)
													{
														num2 = evt.LiveID;
														goto IL_041e;
													}
													num = 2;
													continue;
												default:
													cultivationCharacterData2 = ((HashSet<CultivationCharacterData>.Enumerator*)((nint)(&enumerator)))->Current;
													num = (evt.TransferAll ? 0 : 1);
													continue;
												case 6:
													list.Add(item2);
													break;
												case 4:
													if (((HashSet<CultivationCharacterData>.Enumerator*)((nint)(&enumerator)))->MoveNext())
													{
														num = 5;
														continue;
													}
													goto end_IL_02f2;
												case 0:
													if (((CultivationScheduleComponent)(cultivationScheduleComponent)).ScheduleLive((CultivationCharacterData)(cultivationCharacterData2), (evt.LiveID), ((((CultivationCharacterData)(cultivationCharacterData2)).GetLiveHostFlag() ? ((byte)1) : ((byte)0))) != 0, out *(CultivationCharacterScheduleChangeInfo*)((UIntPtr)(&item))))
													{
														num = 7;
														continue;
													}
													break;
												case 2:
													{
														num2 = 0;
														goto IL_041e;
													}
													IL_041e:
													num4 = num2;
													num = 3;
													continue;
												}
												goto IL_03a0;
												continue;
												end_IL_02f2:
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
									break;
								}
								IL_02c4:
								num5 = num6;
								num = 5;
								continue;
								IL_0145:
								num = 11;
								continue;
							}
							break;
						}
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (evt.LiveID != 0)
								{
									num = 0;
									continue;
								}
								break;
							default:
								if (evt.CancelRest)
								{
									num = 2;
									continue;
								}
								break;
							case 0:
								((HashSet<CultivationCharacterData>)(hashSet)).Add((CultivationCharacterData)(cultivationCharacterData));
								enumerator = hashSet.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0539:
										num = 3;
										while (true)
										{
											switch (num)
											{
											case 2:
												if (((CultivationScheduleComponent)(cultivationScheduleComponent)).ScheduleTarget((CultivationCharacterData)(cultivationCharacterData5), (cfg.Cultivation.ECharacterScheduleType)(8), (0), out *(CultivationCharacterScheduleChangeInfo*)((UIntPtr)(&item6))))
												{
													num = 1;
													continue;
												}
												break;
											default:
												cultivationCharacterData5 = ((HashSet<CultivationCharacterData>.Enumerator*)((nint)(&enumerator)))->Current;
												if (cultivationCharacterData5 != cultivationCharacterData)
												{
													num = 0;
													continue;
												}
												goto IL_0525;
											case 1:
												list.Add(item6);
												break;
											case 3:
												if (!((HashSet<CultivationCharacterData>.Enumerator*)((nint)(&enumerator)))->MoveNext())
												{
													goto end_IL_04ca;
												}
												num = 5;
												continue;
											case 4:
												if (!evt.TransferAll)
												{
													break;
												}
												goto IL_0525;
											case 0:
												{
													if (evt.MultiChange)
													{
														num = 4;
														continue;
													}
													break;
												}
												IL_0525:
												num = 2;
												continue;
											}
											goto IL_0539;
											continue;
											end_IL_04ca:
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
								break;
							}
							break;
						}
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								if (list.Count == 0)
								{
									return;
								}
								break;
							case 1:
							{
								EventDispatcherComponent eventDispatcherComponent = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
								Evt_CultivationCharacterScheduleChanged evt_CultivationCharacterScheduleChanged = default;
								((Evt_CultivationCharacterScheduleChanged*)((nint)(&evt_CultivationCharacterScheduleChanged)))->ChangeInfos = (List<CultivationCharacterScheduleChangeInfo>)(list);
								((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((evt_CultivationCharacterScheduleChanged));
								PooledObject<HashSet<CultivationCharacterData>> pooledObject2 = HashSetPool<CultivationCharacterData>.Get(out *(HashSet<CultivationCharacterData>*)((UIntPtr)(&hashSet2)));
								try
								{
									switch (0)
									{
									default:
									{
										List<CultivationCharacterScheduleChangeInfo>.Enumerator enumerator2 = list.GetEnumerator();
										try
										{
											while (true)
											{
												num = 2;
												while (true)
												{
													switch (num)
													{
													case 2:
														if (!enumerator2.MoveNext())
														{
															return;
														}
														num = 1;
														continue;
													default:
													{
														CultivationCharacterScheduleChangeInfo current = enumerator2.Current;
														cultivationCharacterData6 = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)((CultivationCharacterScheduleChangeInfo*)((nint)(&current)))->CharacterIP));
														if (cultivationCharacterData6 != null)
														{
															num = 3;
															continue;
														}
														break;
													}
													case 0:
														((EventDispatcherComponent)(((Entity)(scene)).GetComponent<EventDispatcherComponent>())).FireEvent((Evt_CultivationSchedule)(new Evt_CultivationSchedule
														{
															StoryCharacterID = cultivationCharacterData6.StoryCharacterID,
															CharacterPosition = cultivationCharacterData6.Position
														}));
														break;
													case 3:
														if (((HashSet<CultivationCharacterData>)(hashSet2)).Add((CultivationCharacterData)(cultivationCharacterData6)))
														{
															num = 0;
															continue;
														}
														break;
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
												((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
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
							}
							num = 1;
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
				num = 0;
			}
		}
	}
}
