namespace VGame.Battle.Function.Skill
{
	[FriendOf(typeof(SkillMgrComponent))]
	public static class SkillMgrComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_SkillMgrComponent_DestroySystem : DestroySystem<SkillMgrComponent>
		{
			protected override void Destroy(SkillMgrComponent self)
			{
				SkillMgrComponentSystem.Destroy((SkillMgrComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_SkillMgrComponent_ResetSystem : ResetSystem<SkillMgrComponent>
		{
			protected override void Reset(SkillMgrComponent self)
			{
				SkillMgrComponentSystem.Reset((SkillMgrComponent)(self));
			}
		}

		[EntitySystem]
		private static void Destroy(this SkillMgrComponent self)
		{
		}

		[EntitySystem]
		private static void Reset(this SkillMgrComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0058;
			IL_0058:
			num = 2;
			goto IL_0008;
			IL_0008:
			Dictionary<int, List<int>> dictionary = default;
			while (true)
			{
				Dictionary<int, List<int>> dictionary2;
				switch (num)
				{
				case 2:
					dictionary2 = self.SkillList;
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						num = 0;
						continue;
					}
					goto IL_0081;
				case 0:
					dictionary2 = dictionary;
					TraceRt.WS((47979351));
					goto IL_0081;
				case 1:
					{
						dictionary.Clear();
						return;
					}
					IL_0081:
					dictionary = dictionary2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((455083581));
			goto IL_0058;
		}

		public static void ReInit(this SkillMgrComponent self)
		{
		}

		public static void StartLoad(this SkillMgrComponent self, int confID, List<int> skillIDs)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0035;
			IL_0035:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				List<SkillLoadingInfo>.Enumerator enumerator = self.LoadingSkillList.GetEnumerator();
				try
				{
					int current2 = default;
					SkillLoadingInfo current = default;
					int num2 = default;
					List<int> list = default;
					while (true)
					{
						switch (0)
						{
						default:
							if (!enumerator.MoveNext())
							{
								break;
							}
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
								{
									List<int>.Enumerator enumerator2 = skillIDs.GetEnumerator();
									try
									{
										while (true)
										{
											num = 2;
											while (true)
											{
												List<int> list2;
												int num3;
												switch (num)
												{
												case 3:
													if (self.SkillList[confID].Contains(current2))
													{
														break;
													}
													goto IL_011a;
												case 2:
													if (!enumerator2.MoveNext())
													{
														return;
													}
													num = 4;
													continue;
												default:
													current2 = enumerator2.Current;
													if (!current.skillIDs.Contains(current2))
													{
														num = 0;
														continue;
													}
													break;
												case 5:
													list2 = current.skillIDs;
													num3 = current2;
													if (TraceRt.On)
													{
														num2 = num3;
														list = list2;
														num = 6;
														continue;
													}
													goto IL_01aa;
												case 0:
													if (self.SkillList.ContainsKey(confID))
													{
														num = 3;
														continue;
													}
													goto IL_011a;
												case 6:
													list2 = list;
													num3 = num2;
													TraceRt.WS((ExprUtility.Xor((-1604062217), (-1261306909))));
													goto IL_01aa;
												case 1:
													{
														list.Add(num2);
														break;
													}
													IL_011a:
													num = 5;
													continue;
													IL_01aa:
													num2 = num3;
													list = list2;
													num = 1;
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
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
								}
								}
								current = enumerator.Current;
								if (current.confID != confID)
								{
									break;
								}
								num = 1;
							}
							continue;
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
				num = 2;
				SkillLoadingInfo skillLoadingInfo5 = default;
				int num6 = default;
				SkillLoadingInfo skillLoadingInfo2 = default;
				List<int> list3 = default;
				SkillLoadingInfo skillLoadingInfo = default;
				int current3 = default;
				int num5 = default;
				List<int> list5 = default;
				List<SkillLoadingInfo> list7 = default;
				SkillLoadingInfo skillLoadingInfo4 = default;
				while (true)
				{
					SkillLoadingInfo skillLoadingInfo6;
					int num7;
					SkillLoadingInfo skillLoadingInfo7;
					List<int> list8;
					switch (num)
					{
					case 4:
						skillLoadingInfo6 = skillLoadingInfo5;
						num7 = TraceRt.WI((num6), (398210582));
						goto IL_02dc;
					case 3:
						skillLoadingInfo5.confID = num6;
						skillLoadingInfo7 = skillLoadingInfo2;
						list8 = new List<int>();
						if (TraceRt.On)
						{
							list3 = list8;
							skillLoadingInfo = skillLoadingInfo7;
							num = 1;
							break;
						}
						goto IL_02fc;
					case 1:
						skillLoadingInfo7 = skillLoadingInfo;
						list8 = list3;
						TraceRt.WO((list8), (482807857));
						goto IL_02fc;
					default:
						skillLoadingInfo2 = new SkillLoadingInfo();
						skillLoadingInfo6 = skillLoadingInfo2;
						num7 = confID;
						if (TraceRt.On)
						{
							num6 = num7;
							skillLoadingInfo5 = skillLoadingInfo6;
							num = 4;
							break;
						}
						goto IL_02dc;
					case 0:
						{
							skillLoadingInfo.skillIDs = list3;
							List<int>.Enumerator enumerator2 = skillIDs.GetEnumerator();
							try
							{
								while (true)
								{
									IL_036c:
									num = 4;
									while (true)
									{
										List<int> list4;
										int num4;
										switch (num)
										{
										case 2:
											list4 = skillLoadingInfo2.skillIDs;
											num4 = current3;
											if (TraceRt.On)
											{
												num5 = num4;
												list5 = list4;
												num = 3;
												continue;
											}
											goto IL_0409;
										case 3:
											list4 = list5;
											num4 = num5;
											TraceRt.WS((ExprUtility.Add((1967386114), (-1633850121))));
											goto IL_0409;
										case 0:
											if (self.SkillList[confID].Contains(current3))
											{
												break;
											}
											goto IL_034c;
										case 1:
											list5.Add(num5);
											break;
										case 4:
											if (enumerator2.MoveNext())
											{
												num = 5;
												continue;
											}
											goto end_IL_0328;
										default:
											{
												current3 = enumerator2.Current;
												if (self.SkillList.ContainsKey(confID))
												{
													num = 0;
													continue;
												}
												goto IL_034c;
											}
											IL_0409:
											num5 = num4;
											list5 = list4;
											num = 1;
											continue;
											IL_034c:
											num = 2;
											continue;
										}
										goto IL_036c;
										continue;
										end_IL_0328:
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
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							num = 2;
							while (true)
							{
								List<SkillLoadingInfo> list6;
								SkillLoadingInfo skillLoadingInfo3;
								switch (num)
								{
								case 1:
									list6 = list7;
									skillLoadingInfo3 = skillLoadingInfo4;
									TraceRt.WS((324241005));
									break;
								case 0:
									list7.Add(skillLoadingInfo4);
									return;
								default:
									list6 = self.LoadingSkillList;
									skillLoadingInfo3 = skillLoadingInfo2;
									if (TraceRt.On)
									{
										skillLoadingInfo4 = skillLoadingInfo3;
										list7 = list6;
										num = 1;
										continue;
									}
									break;
								}
								skillLoadingInfo4 = skillLoadingInfo3;
								list7 = list6;
								num = 0;
							}
						}
						IL_02dc:
						num6 = num7;
						skillLoadingInfo5 = skillLoadingInfo6;
						num = 3;
						break;
						IL_02fc:
						list3 = list8;
						skillLoadingInfo = skillLoadingInfo7;
						num = 0;
						break;
					}
				}
			}
			}
			TraceRt.E1((46575198), (confID));
			goto IL_0035;
		}

		public static void SyncLoadingSkill(this SkillMgrComponent self)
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
				List<SkillLoadingInfo>.Enumerator enumerator = self.LoadingSkillList.GetEnumerator();
				try
				{
					SkillLoadingInfo current = default;
					List<int> list6 = default;
					List<int> list4 = default;
					Dictionary<int, List<int>> dictionary = default;
					int num2 = default;
					List<int> list = default;
					while (true)
					{
						IL_017f:
						num = 2;
						while (true)
						{
							List<int> list3;
							List<int> list5;
							Dictionary<int, List<int>> dictionary2;
							int num3;
							List<int> list2;
							switch (num)
							{
							case 5:
								list3 = self.SkillList[current.confID];
								list5 = current.skillIDs;
								if (TraceRt.On)
								{
									list6 = list5;
									list4 = list3;
									num = 7;
									continue;
								}
								break;
							case 3:
								dictionary[num2] = list;
								goto IL_008b;
							case 0:
								dictionary2 = self.SkillList;
								num3 = current.confID;
								list2 = new List<int>();
								if (TraceRt.On)
								{
									list = list2;
									num2 = num3;
									dictionary = dictionary2;
									num = 1;
									continue;
								}
								goto IL_01be;
							case 7:
								list3 = list4;
								list5 = list6;
								TraceRt.WS((ExprUtility.Xor((991989232), (1049868775))));
								break;
							default:
								current = enumerator.Current;
								((EventDispatcherComponent)(((Entity)(((Entity)(self)).CurrentScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_SyncLoadedSkill
								{
									info = current
								}));
								if (!self.SkillList.ContainsKey(current.confID))
								{
									num = 0;
									continue;
								}
								goto IL_008b;
							case 4:
								goto IL_015d;
							case 1:
								dictionary2 = dictionary;
								num3 = num2;
								list2 = list;
								TraceRt.WS((94346484));
								goto IL_01be;
							case 2:
								{
									if (enumerator.MoveNext())
									{
										num = 6;
										continue;
									}
									goto end_IL_0060;
								}
								IL_008b:
								num = 5;
								continue;
								IL_01be:
								list = list2;
								num2 = num3;
								dictionary = dictionary2;
								num = 3;
								continue;
							}
							list6 = list5;
							list4 = list3;
							num = 4;
							continue;
							IL_015d:
							list4.AddRange(list6);
							goto IL_017f;
							continue;
							end_IL_0060:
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
				List<SkillLoadingInfo> list7 = default;
				while (true)
				{
					List<SkillLoadingInfo> list8;
					switch (num)
					{
					case 2:
						list8 = list7;
						TraceRt.WS((ExprUtility.Add((-2018600697), (-1923546691))));
						goto IL_0274;
					default:
						list8 = self.LoadingSkillList;
						if (TraceRt.On)
						{
							list7 = list8;
							num = 2;
							break;
						}
						goto IL_0274;
					case 0:
						{
							list7.Clear();
							return;
						}
						IL_0274:
						list7 = list8;
						num = 0;
						break;
					}
				}
			}
			}
			TraceRt.E0((451278152));
			goto IL_0020;
		}

		public static void CommitLoadingSkill(this SkillMgrComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				List<SkillLoadingInfo>.Enumerator enumerator = self.LoadingSkillList.GetEnumerator();
				try
				{
					SkillLoadingInfo current = default;
					List<int> list = default;
					int num2 = default;
					Dictionary<int, List<int>> dictionary = default;
					List<int> list5 = default;
					List<int> list3 = default;
					while (true)
					{
						IL_00a5:
						num = 0;
						while (true)
						{
							Dictionary<int, List<int>> dictionary2;
							int num3;
							List<int> list6;
							List<int> list2;
							List<int> list4;
							switch (num)
							{
							case 3:
								dictionary2 = self.SkillList;
								num3 = current.confID;
								list6 = new List<int>();
								if (TraceRt.On)
								{
									list = list6;
									num2 = num3;
									dictionary = dictionary2;
									num = 2;
									continue;
								}
								goto IL_017f;
							case 5:
								list2 = self.SkillList[current.confID];
								list4 = current.skillIDs;
								if (TraceRt.On)
								{
									list5 = list4;
									list3 = list2;
									num = 1;
									continue;
								}
								break;
							case 2:
								dictionary2 = dictionary;
								num3 = num2;
								list6 = list;
								TraceRt.WS((405339327));
								goto IL_017f;
							default:
								current = enumerator.Current;
								if (!self.SkillList.ContainsKey(current.confID))
								{
									num = 3;
									continue;
								}
								goto IL_013f;
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_005d;
								}
								num = 4;
								continue;
							case 1:
								list2 = list3;
								list4 = list5;
								TraceRt.WS((293382956));
								break;
							case 6:
								goto IL_014a;
							case 7:
								{
									dictionary[num2] = list;
									goto IL_013f;
								}
								IL_017f:
								list = list6;
								num2 = num3;
								dictionary = dictionary2;
								num = 7;
								continue;
								IL_013f:
								num = 5;
								continue;
							}
							list5 = list4;
							list3 = list2;
							num = 6;
							continue;
							IL_014a:
							list3.AddRange(list5);
							goto IL_00a5;
							continue;
							end_IL_005d:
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
				num = 2;
				List<SkillLoadingInfo> list7 = default;
				while (true)
				{
					List<SkillLoadingInfo> list8;
					switch (num)
					{
					case 0:
						list8 = list7;
						TraceRt.WS((345363669));
						goto IL_022b;
					default:
						list8 = self.LoadingSkillList;
						if (TraceRt.On)
						{
							list7 = list8;
							num = 0;
							break;
						}
						goto IL_022b;
					case 1:
						{
							list7.Clear();
							return;
						}
						IL_022b:
						list7 = list8;
						num = 1;
						break;
					}
				}
			}
			}
			TraceRt.E0((190731698));
			goto IL_002f;
		}

		public static void GetSkillIDs(this SkillMgrComponent self, int confID, List<int> ret)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_0045;
			IL_0045:
			num = 5;
			goto IL_0008;
			IL_0008:
			List<int> list2 = default;
			List<int> list4 = default;
			List<int> list3 = default;
			while (true)
			{
				List<int> list;
				List<int> list5;
				List<int> list6;
				switch (num)
				{
				case 2:
					list2.Clear();
					if (self.SkillList.ContainsKey(confID))
					{
						num = 4;
						continue;
					}
					return;
				case 3:
					list = list2;
					TraceRt.WS((53815648));
					goto IL_00e4;
				case 4:
					list5 = ret;
					list6 = self.SkillList[confID];
					if (TraceRt.On)
					{
						list4 = list6;
						list3 = list5;
						num = 0;
						continue;
					}
					goto IL_00fd;
				case 0:
					list5 = list3;
					list6 = list4;
					TraceRt.WS((7751604));
					goto IL_00fd;
				case 1:
					list3.AddRange(list4);
					return;
				case 5:
					{
						((SkillMgrComponent)(self)).SyncLoadingSkill();
						list = ret;
						if (TraceRt.On)
						{
							list2 = list;
							num = 3;
							continue;
						}
						goto IL_00e4;
					}
					IL_00e4:
					list2 = list;
					num = 2;
					continue;
					IL_00fd:
					list4 = list6;
					list3 = list5;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((469308249), (confID));
			goto IL_0045;
		}
	}
}
