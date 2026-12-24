namespace VGame.Function
{
	[FriendOf(typeof(RedPointComponent))]
	public static class RedPointComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_RedPointComponent_ResetSystem : ResetSystem<RedPointComponent>
		{
			protected override void Reset(RedPointComponent self)
			{
				RedPointComponentSystem.Reset((RedPointComponent)(self));
			}
		}

		private static readonly HashSet<int> FullSyncRedPointIds;

		[EntitySystem]
		private static void Reset(this RedPointComponent self)
		{
		}

		public static void SyncFromRedPointList(this RedPointComponent self, IEnumerable<ZoneRedPoint> list)
		{
			if (list == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				using IEnumerator<ZoneRedPoint> enumerator = list.GetEnumerator();
				int num4 = default;
				RedPointData value = default;
				ZoneRedPoint current = default;
				int num3 = default;
				while (true)
				{
					int num = 1;
					while (true)
					{
						int num2;
						switch (num)
						{
						case 7:
						{
							int num5 = num4;
							((HashSet<int>)(value.SysList)).UnionWith((IEnumerable<int>)(((ZoneRedPoint)(current)).RedSysList));
							if (num5 == 0)
							{
								num = 0;
								continue;
							}
							goto IL_0062;
						}
						case 2:
							num2 = num4;
							((HashSet<int>)(value.SysList)).Clear();
							goto IL_0243;
						case 0:
							if (((HashSet<int>)(value.SysList)).Count == num3)
							{
								break;
							}
							goto IL_0062;
						default:
							current = enumerator.Current;
							if (current != null)
							{
								num = 6;
								continue;
							}
							break;
						case 6:
							if (!self.RedPointDict.TryGetValue(((ZoneRedPoint)(current)).RedPointId, out value))
							{
								num = 4;
								continue;
							}
							goto IL_006d;
						case 1:
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 3;
							continue;
						case 8:
							RedPointComponentSystem.FireRedPointChanged((RedPointComponent)(self), (((ZoneRedPoint)(current)).RedPointId));
							RedPointComponentSystem.SyncRedDotTreeCount((RedPointComponent)(self), (((ZoneRedPoint)(current)).RedPointId), (RedPointData)(value));
							break;
						case 4:
							value = new RedPointData
							{
								RedPointId = ((ZoneRedPoint)(current)).RedPointId
							};
							self.RedPointDict[((ZoneRedPoint)(current)).RedPointId] = value;
							goto IL_006d;
						case 5:
							{
								num2 = ((((value.RedFlag == ((ZoneRedPoint)(current)).RedFlag) ? 1 : 0) == 0) ? 1 : 0);
								num3 = ((HashSet<int>)(value.SysList)).Count;
								value.RedFlag = ((ZoneRedPoint)(current)).RedFlag;
								value.Priority = ((ZoneRedPoint)(current)).Priority;
								value.Ts = ((ZoneRedPoint)(current)).Ts;
								value.RedTips = ((ZoneRedPoint)(current)).RedTips;
								if (((HashSet<int>)(FullSyncRedPointIds)).Contains((((ZoneRedPoint)(current)).RedPointId)))
								{
									num4 = num2;
									num = 2;
									continue;
								}
								goto IL_0243;
							}
							IL_0243:
							num4 = num2;
							num = 7;
							continue;
							IL_006d:
							num = 5;
							continue;
							IL_0062:
							num = 8;
							continue;
						}
						break;
					}
				}
			}
			}
		}

		public static void SyncFromGloryMemoryLoginInfo(this RedPointComponent self, RoleLoginGloryMemoryInfoMsg info)
		{
			if (info != null)
			{
				switch (0)
				{
				}
				RedPointComponentSystem.SyncOneFromLoginInfo((RedPointComponent)(self), (ExprUtility.Xor((-1461353317), (-1461353341))), (IList<int>)(((RoleLoginGloryMemoryInfoMsg)(info)).TmpTeamRedIds));
				RedPointComponentSystem.SyncOneFromLoginInfo((RedPointComponent)(self), (25), (IList<int>)(((RoleLoginGloryMemoryInfoMsg)(info)).BadgeRedIds));
				RedPointComponentSystem.SyncOneFromLoginInfo((RedPointComponent)(self), (26), (IList<int>)(((RoleLoginGloryMemoryInfoMsg)(info)).ChapterRedIds));
			}
		}

		public static void SyncFromAssistCardLoginInfo(this RedPointComponent self, RoleLoginAssistCardInfoMsg info)
		{
			if (info != null)
			{
				switch (0)
				{
				}
				RedPointComponentSystem.SyncOneFromLoginInfo((RedPointComponent)(self), (54), (IList<int>)(((RoleLoginAssistCardInfoMsg)(info)).StarUpRedIds));
				RedPointComponentSystem.SyncOneFromLoginInfo((RedPointComponent)(self), (55), (IList<int>)(((RoleLoginAssistCardInfoMsg)(info)).NewCardIds));
			}
		}

		public static void SyncFromVtuberLoginInfo(this RedPointComponent self, RoleLoginVtuberInfoMsg info)
		{
			int num = 1;
			RedPointComponent redPointComponent3 = default;
			int num4 = default;
			RedPointComponent redPointComponent = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				RedPointComponent redPointComponent2;
				int num3;
				object obj2;
				switch (num)
				{
				case 3:
					redPointComponent2 = redPointComponent3;
					num3 = num4;
					obj2 = null;
					goto IL_0059;
				case 0:
					redPointComponent2 = redPointComponent3;
					num3 = num4;
					obj2 = ((RoleLoginVtuberInfoMsg)(info)).DormVtuberUpgradeRedIpList;
					goto IL_0059;
				case 2:
					{
						RedPointComponentSystem.SyncOneFromLoginInfo((RedPointComponent)(redPointComponent), (num2), (IList<int>)(obj));
						return;
					}
					IL_0059:
					obj = obj2;
					num2 = num3;
					redPointComponent = redPointComponent2;
					num = 2;
					continue;
				}
				int num5 = 60;
				if (info == null)
				{
					num4 = num5;
					redPointComponent3 = self;
					num = 3;
				}
				else
				{
					num4 = num5;
					redPointComponent3 = self;
					num = 0;
				}
			}
		}

		private static void SyncOneFromLoginInfo(this RedPointComponent self, int redPointId, IList<int> sysIdList)
		{
			int num = ((sysIdList == null) ? 9 : 10);
			bool flag2 = default;
			int num8 = default;
			RedPointData value = default;
			int num7 = default;
			int num4 = default;
			IList<int> list = default;
			int num3 = default;
			while (true)
			{
				int num5;
				int num9;
				int num6;
				switch (num)
				{
				case 8:
					flag2 = (byte)num8 != 0;
					if (!self.RedPointDict.TryGetValue(redPointId, out value))
					{
						if (!flag2)
						{
							return;
						}
						num = 7;
						continue;
					}
					goto IL_00b6;
				case 6:
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01c6;
				case 9:
					num9 = 0;
					goto IL_01b8;
				default:
					num9 = ((sysIdList.Count > 0) ? 1 : 0);
					goto IL_01b8;
				case 3:
					num7 = num4;
					num6 = ((((value.RedFlag == num7) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					list = sysIdList;
					if (list == null)
					{
						num3 = num6;
						num = 2;
						continue;
					}
					goto IL_01e2;
				case 1:
					value.RedFlag = num7;
					((HashSet<int>)(value.SysList)).Clear();
					if (flag2)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num6 = num3;
					list = Array.Empty<int>();
					goto IL_01e2;
				case 5:
					num5 = 0;
					goto IL_01c6;
				case 7:
					value = new RedPointData
					{
						RedPointId = redPointId
					};
					self.RedPointDict[redPointId] = value;
					goto IL_00b6;
				case 4:
				{
					int num2 = num3;
					bool flag = (((HashSet<int>)(value.SysList)).SetEquals((IEnumerable<int>)(list)) ? 1 : 0) == 0;
					if (num2 == 0 && !flag)
					{
						return;
					}
					num = 1;
					continue;
				}
				case 0:
					{
						using (IEnumerator<int> enumerator = sysIdList.GetEnumerator())
						{
							while (true)
							{
								IL_021b:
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
										goto end_IL_0201;
									}
									int current = enumerator.Current;
									((HashSet<int>)(value.SysList)).Add((current));
									goto IL_021b;
									continue;
									end_IL_0201:
									break;
								}
								break;
							}
						}
						break;
					}
					IL_01c6:
					num4 = num5;
					num = 3;
					continue;
					IL_00b6:
					num = ((!flag2) ? 5 : 6);
					continue;
					IL_01e2:
					num3 = num6;
					num = 4;
					continue;
					IL_01b8:
					num8 = num9;
					num = 8;
					continue;
				}
				break;
			}
			switch (0)
			{
			}
			int redFlag = value.RedFlag;
			int num10 = ((HashSet<int>)(value.SysList)).Count;
			HashSet<int>[] array = new HashSet<int>[1];
			array[0] = value.SysList;
			Log.LogInfo((string)("[RedPoint][Sync] 登录同步红点: redPointId={0}, flag={1}, sysCount={2}, sysList=[{3}]"), (redPointId), (redFlag), (num10), (string)(ZString.Join((string)(","), (array))));
			RedPointComponentSystem.FireRedPointChanged((RedPointComponent)(self), (redPointId));
			RedPointComponentSystem.SyncRedDotTreeCount((RedPointComponent)(self), (redPointId), (RedPointData)(value));
		}

		public static void SubscribeRedPointChange(this RedPointComponent self, System.Action callback, params int[] redPointIds)
		{
			if (callback == null || redPointIds == null)
			{
				return;
			}
			int num2 = default;
			int[] array = default;
			List<System.Action> value = default;
			int key = default;
						goto __obf_state_139_default;
			__obf_state_139_6:
				if (num2 >= array.Length)
				{
					return;
				}
				goto __obf_state_139_3;
			__obf_state_139_2:
				value.Add(callback);
				goto IL_00e0;
			__obf_state_139_5:
				array = redPointIds;
				num2 = 0;
				goto IL_0058;
			__obf_state_139_7:
				if (!value.Contains(callback))
				{
					goto __obf_state_139_2;
				}
				goto IL_00e0;
			__obf_state_139_1:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0058;
			__obf_state_139_default:
				if (redPointIds.Length == 0)
				{
					return;
				}
				goto __obf_state_139_5;
			__obf_state_139_3:
				key = array[num2];
				if (!self.ChangeCallbackDict.TryGetValue(key, out value))
				{
					goto __obf_state_139_0;
				}
				goto IL_00a3;
			__obf_state_139_0:
				{
					value = new List<System.Action>();
					self.ChangeCallbackDict[key] = value;
					goto IL_00a3;
				}
			IL_00a3:
				goto __obf_state_139_7;
			IL_00e0:
				goto __obf_state_139_1;
			IL_0058:
				goto __obf_state_139_6;


		}

		public static void UnSubscribeRedPointChange(this RedPointComponent self, System.Action callback)
		{
			if (callback == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				Dictionary<int, List<System.Action>>.ValueCollection.Enumerator enumerator = self.ChangeCallbackDict.Values.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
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
								return;
							}
							break;
						}
						enumerator.Current.Remove(callback);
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
		}

		private static void FireRedPointChanged(this RedPointComponent self, int redPointId)
		{
			int num = 2;
			List<System.Action> value = default;
			System.Action action2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (value.Count == 0)
					{
						return;
					}
					num = 0;
					break;
				case 0:
				{
					int num2 = value.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					while (true)
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (num2 < 0)
								{
									return;
								}
								try
								{
									num = 2;
									while (true)
									{
										switch (num)
										{
										case 0:
											action2();
											break;
										case 1:
											break;
										default:
										{
											System.Action action = value[num2];
											if (action == null)
											{
												action2 = action;
												num = 1;
											}
											else
											{
												action2 = action;
												num = 0;
											}
											continue;
										}
										}
										break;
									}
								}
								catch (Exception ex)
								{
									switch (0)
									{
									default:
									{
										Exception ex2 = ex;
										Log.LogError((string)("[RedPoint] 红点变化回调异常: redPointId={0} ex={1}"), (redPointId), (Exception)(ex2));
										break;
									}
									}
								}
								num = 0;
								continue;
							}
							break;
						}
						num2 -= 1;
					}
				}
				default:
					if (self.ChangeCallbackDict.TryGetValue(redPointId, out value))
					{
						num = 1;
						break;
					}
					return;
				}
			}
		}

		private static void SyncRedDotTreeCount(this RedPointComponent self, int redPointId, RedPointData data)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((((TbRedDot)(((Tables)(CfgManager.tables)).TbRedDot)).GetOrDefault((ERedDot)(redPointId)) == null) ? 2 : 1);
					break;
				case 2:
					Log.LogInfo((string)("[RedDotDebug][Publish] 跳过(无红点树配置): key={0} flag={1}"), (redPointId), (data.RedFlag));
					return;
				case 1:
				{
					Log.LogInfo((string)("[RedDotDebug][Publish] 发布 Evt_SetRedDotCount: key={0} flag={1} sysCount={2}"), (redPointId), (data.RedFlag), (((HashSet<int>)(data.SysList)).Count));
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = ((Entity)(self)).ClientScene();
					Evt_SetRedDotCount evt_SetRedDotCount = new Evt_SetRedDotCount
					{
						Key = redPointId,
						Count = data.RedFlag
					};
					TraceRt.ViewEnter((12225405));
					((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_SetRedDotCount));
					TraceRt.ViewExit();
					return;
				}
				}
			}
		}

		public static void SyncFromRedPointClearResp(this RedPointComponent self, ZoneCultivateRedPointClearResp resp)
		{
			if (resp == null)
			{
				return;
			}
			int num = 2;
			ZoneCultivateRedPointClearItem current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((ZoneCultivateRedPointClearResp)(resp)).ClearedRedPointList == null)
					{
						return;
					}
					num = 1;
					break;
				case 1:
					if (((RepeatedField<ZoneCultivateRedPointClearItem>)(((ZoneCultivateRedPointClearResp)(resp)).ClearedRedPointList)).Count == 0)
					{
						return;
					}
					num = 0;
					break;
				case 0:
				{
					using IEnumerator<ZoneCultivateRedPointClearItem> enumerator = ((ZoneCultivateRedPointClearResp)(resp)).ClearedRedPointList.GetEnumerator();
					while (true)
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								((RedPointComponent)(self)).RemoveSysList((((ZoneCultivateRedPointClearItem)(current)).RedPointId), (IList<int>)(((ZoneCultivateRedPointClearItem)(current)).RedSysList));
								break;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 1;
									continue;
								}
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
					}
				}
				}
			}
		}

		public static void RemoveSysList(this RedPointComponent self, int redPointId, IList<int> sysIdList)
		{
			int num2 = default;
			RedPointData value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (sysIdList.Count == 0)
					{
						goto IL_0024;
					}
					num = 0;
					continue;
				case 2:
					num2 = ((HashSet<int>)(value.SysList)).Count;
					if (sysIdList != null)
					{
						num = 1;
						continue;
					}
					goto IL_0024;
				default:
					if (self.RedPointDict.TryGetValue(redPointId, out value))
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					((HashSet<int>)(value.SysList)).Clear();
					break;
				case 0:
					{
						using (IEnumerator<int> enumerator = sysIdList.GetEnumerator())
						{
							while (true)
							{
								IL_00d7:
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
										goto end_IL_00a9;
									}
									int current = enumerator.Current;
									((HashSet<int>)(value.SysList)).Remove((current));
									goto IL_00d7;
									continue;
									end_IL_00a9:
									break;
								}
								break;
							}
						}
						break;
					}
					IL_0024:
					num = 3;
					continue;
				}
				break;
			}
			num = 0;
						goto __obf_state_140_4;
			__obf_state_140_default:
				if (((HashSet<int>)(value.SysList)).Count == 0)
				{
					goto __obf_state_140_1;
				}
				goto IL_0196;
			__obf_state_140_4:
				if (((HashSet<int>)(value.SysList)).Count != num2)
				{
					goto __obf_state_140_3;
				}
				return;
			__obf_state_140_2:
				value.RedFlag = 0;
				RedPointComponentSystem.SyncRedDotTreeCount((RedPointComponent)(self), (redPointId), (RedPointData)(value));
				goto IL_0196;
			__obf_state_140_3:
				RedPointComponentSystem.FireRedPointChanged((RedPointComponent)(self), (redPointId));
				return;
			__obf_state_140_1:
				{
					if (value.RedFlag != 0)
					{
						goto __obf_state_140_2;
					}
					goto IL_0196;
				}
			IL_0196:
				goto __obf_state_140_4;


		}

		public unsafe static void ReconcileGloryMemoryTempTeamRedPoint(this RedPointComponent self, IList<int> actualTempTeamIds, bool fromBriefData = false)
		{
			if (actualTempTeamIds == null)
			{
				return;
			}
			int num = 3;
			RedPointData redPointData = default;
			Scene scene = default;
			object obj = default;
			GloryMemoryTeamBriefData gloryMemoryTeamBriefData = default;
			object obj3 = default;
			List<int> list3 = default;
			int num2 = default;
			while (true)
			{
				object obj4;
				switch (num)
				{
				default:
					redPointData = ((RedPointComponent)(self)).GetRedPoint((24));
					if (redPointData == null)
					{
						return;
					}
					num = 7;
					break;
				case 1:
					((RedPointComponent)(self)).RemoveSysList((ExprUtility.Xor((-1461353317), (-1461353341))), (IList<int>)(null));
					return;
				case 8:
				{
					Scene scene2 = ((Entity)(self)).ClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 5;
					}
					else
					{
						scene = scene2;
						num = 0;
					}
					break;
				}
				case 5:
					obj4 = null;
					goto IL_0131;
				case 0:
					obj4 = ((Entity)(scene)).GloryMemoryComp();
					goto IL_0131;
				case 7:
					if (((HashSet<int>)(redPointData.SysList)).Count == 0)
					{
						if (!fromBriefData)
						{
							return;
						}
						num = 2;
					}
					else
					{
						num = 8;
					}
					break;
				case 6:
					if (redPointData.RedFlag == 0)
					{
						return;
					}
					num = 1;
					break;
				case 2:
					if (actualTempTeamIds.Count == 0)
					{
						num = 6;
						break;
					}
					return;
				case 4:
					{
						GloryMemoryComponent gloryMemoryComponent = (GloryMemoryComponent)obj;
						List<int> list = null;
						HashSet<int>.Enumerator enumerator = redPointData.SysList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01e3:
								num = 7;
								while (true)
								{
									List<int> list2;
									object obj2;
									switch (num)
									{
									case 5:
										gloryMemoryTeamBriefData = (GloryMemoryTeamBriefData)obj3;
										if (gloryMemoryTeamBriefData != null)
										{
											num = 0;
											continue;
										}
										break;
									case 4:
										list2 = list;
										if (list2 == null)
										{
											list3 = list2;
											num = 6;
											continue;
										}
										goto IL_025d;
									case 2:
										list3.Add(num2);
										break;
									case 7:
										if (!((HashSet<int>.Enumerator*)((nint)(&enumerator)))->MoveNext())
										{
											goto end_IL_0159;
										}
										num = 1;
										continue;
									case 0:
										if (gloryMemoryTeamBriefData.HasTempSlot)
										{
											break;
										}
										goto IL_01a8;
									default:
										num2 = ((HashSet<int>.Enumerator*)((nint)(&enumerator)))->Current;
										if (actualTempTeamIds.Contains(num2))
										{
											break;
										}
										if (fromBriefData)
										{
											goto IL_01a8;
										}
										if (gloryMemoryComponent == null)
										{
											obj2 = null;
											goto IL_0241;
										}
										num = 3;
										continue;
									case 6:
										list2 = (list = new List<int>());
										goto IL_025d;
									case 3:
										{
											obj2 = ((GloryMemoryComponent)(gloryMemoryComponent)).GetTeamBriefDataById((num2));
											goto IL_0241;
										}
										IL_025d:
										list3 = list2;
										num = 2;
										continue;
										IL_0241:
										obj3 = obj2;
										num = 5;
										continue;
										IL_01a8:
										num = 4;
										continue;
									}
									goto IL_01e3;
									continue;
									end_IL_0159:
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
						if (list != null)
						{
							switch (0)
							{
							}
							((RedPointComponent)(self)).RemoveSysList((24), (IList<int>)(list));
						}
						return;
					}
					IL_0131:
					obj = obj4;
					num = 4;
					break;
				}
			}
		}

		public unsafe static void ReconcileGloryMemoryBadgeRedPoint(this RedPointComponent self, IList<GloryMemoryTeamBriefData> teamBriefList)
		{
			if (teamBriefList == null)
			{
				return;
			}
			int num = 4;
			List<int> list2 = default;
			RedPointData redPointData = default;
			CGloryMemoryBadge cGloryMemoryBadge = default;
			List<int> list3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					list2 = null;
					num = ((((HashSet<int>)(redPointData.SysList)).Count == 0) ? 2 : 1);
					continue;
				case 2:
					if (redPointData.RedFlag == 0)
					{
						return;
					}
					break;
				default:
					if (teamBriefList.Count != 0)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					redPointData = ((RedPointComponent)(self)).GetRedPoint((25));
					if (redPointData != null)
					{
						num = 3;
						continue;
					}
					return;
				case 1:
				{
					HashSet<int> hashSet = new HashSet<int>();
					using (IEnumerator<GloryMemoryTeamBriefData> enumerator = teamBriefList.GetEnumerator())
					{
						while (true)
						{
							IL_0103:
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
									goto end_IL_00be;
								}
								GloryMemoryTeamBriefData current = enumerator.Current;
								((HashSet<int>)(hashSet)).Add((current.TeamId));
								goto IL_0103;
								continue;
								end_IL_00be:
								break;
							}
							break;
						}
					}
					switch (0)
					{
					}
					HashSet<int>.Enumerator enumerator2 = redPointData.SysList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0197:
							num = 5;
							while (true)
							{
								List<int> list;
								switch (num)
								{
								case 4:
									if (((HashSet<int>)(hashSet)).Contains(((int)((CGloryMemoryBadge)(cGloryMemoryBadge)).TeamID)))
									{
										break;
									}
									goto IL_0211;
								case 3:
									if (((CGloryMemoryBadge)(cGloryMemoryBadge)).TeamID != (cfg.TeamName.TeamID)(1275490744 ^ 0x4C07F727))
									{
										num = 4;
										continue;
									}
									break;
								case 5:
									if (!((HashSet<int>.Enumerator*)((nint)(&enumerator2)))->MoveNext())
									{
										goto end_IL_0154;
									}
									num = 0;
									continue;
								case 6:
									list3.Add(num2);
									break;
								case 2:
									list = list2;
									if (list == null)
									{
										list3 = list;
										num = 1;
										continue;
									}
									goto IL_0261;
								case 1:
									list = (list2 = new List<int>());
									goto IL_0261;
								default:
									{
										num2 = ((HashSet<int>.Enumerator*)((nint)(&enumerator2)))->Current;
										cGloryMemoryBadge = ((TbGloryMemoryBadge)(((Tables)(CfgManager.tables)).TbGloryMemoryBadge)).GetOrDefault((num2));
										if (cGloryMemoryBadge != null)
										{
											num = 3;
											continue;
										}
										goto IL_0211;
									}
									IL_0211:
									num = 2;
									continue;
									IL_0261:
									list3 = list;
									num = 6;
									continue;
								}
								goto IL_0197;
								continue;
								end_IL_0154:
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
					if (list2 == null)
					{
						return;
					}
					break;
				}
				}
				break;
			}
			num = 3;
			object obj4 = default;
			ZoneCultivateRedPointClearItem zoneCultivateRedPointClearItem = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				string text;
				switch (num)
				{
				case 5:
					obj3 = obj4;
					text = ZString.Join((string)(","), (List<int>)(list2));
					goto IL_03e5;
				case 4:
					((ETTask<ZoneCultivateRedPointClearResp>)(RedPointNetworkUtil.RequestCultivateRedPointClear((Scene)(((Entity)(self)).ClientScene()), (IList<ZoneCultivateRedPointClearItem>)(new List<ZoneCultivateRedPointClearItem> { zoneCultivateRedPointClearItem })))).Coroutine();
					if (list2 != null)
					{
						obj4 = "[RedPoint][Reconcile] 荣耀回忆勋章红点剔除不可展示项: sysList=[{0}], remain={1}";
						num = 5;
					}
					else
					{
						obj4 = "[RedPoint][Reconcile] 荣耀回忆勋章红点剔除不可展示项: sysList=[{0}], remain={1}";
						num = 2;
					}
					break;
				case 2:
					obj3 = obj4;
					text = "ALL";
					goto IL_03e5;
				default:
				{
					((RedPointComponent)(self)).RemoveSysList((25), (IList<int>)(list2));
					ZoneCultivateRedPointClearItem zoneCultivateRedPointClearItem2 = new ZoneCultivateRedPointClearItem();
					((ZoneCultivateRedPointClearItem)(zoneCultivateRedPointClearItem2)).RedPointId = (25);
					zoneCultivateRedPointClearItem = zoneCultivateRedPointClearItem2;
					if (((HashSet<int>)(redPointData.SysList)).Count > 0 && list2 != null)
					{
						num = 1;
						break;
					}
					goto IL_02cc;
				}
				case 1:
					((RepeatedField<int>)(((ZoneCultivateRedPointClearItem)(zoneCultivateRedPointClearItem)).RedSysList)).AddRange((IEnumerable<int>)(list2));
					goto IL_02cc;
				case 0:
					{
						Log.LogInfo((string)(obj), (string)(obj2), (((HashSet<int>)(redPointData.SysList)).Count));
						return;
					}
					IL_03e5:
					obj2 = text;
					obj = obj3;
					num = 0;
					break;
					IL_02cc:
					num = 4;
					break;
				}
			}
		}

		public static void ResetAllRedPoint(this RedPointComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (self.RedPointDict.Count == 0)
					{
						return;
					}
					num = 1;
					break;
				default:
					if (self.RedPointDict == null)
					{
						return;
					}
					num = 2;
					break;
				case 1:
				{
					Dictionary<int, RedPointData>.KeyCollection.Enumerator enumerator = self.RedPointDict.Keys.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0094:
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
									goto end_IL_0065;
								}
								int current = enumerator.Current;
								((RedPointComponent)(self)).RemoveSysList((current), (IList<int>)(null));
								goto IL_0094;
								continue;
								end_IL_0065:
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
					switch (0)
					{
					}
					self.RedPointDict.Clear();
					return;
				}
				}
			}
		}

		public static RedPointData GetRedPoint(this RedPointComponent self, int redPointId)
		{
			switch (0)
			{
			default:
			{
				if (!self.RedPointDict.TryGetValue(redPointId, out var value))
				{
					return null;
				}
				return value;
			}
			}
		}

		public static int GetFlag(this RedPointComponent self, int redPointId)
		{
			int num = 2;
			RedPointData value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return 0;
				case 1:
					return value.RedFlag;
				}
				num = (self.RedPointDict.TryGetValue(redPointId, out value) ? 1 : 0);
			}
		}

		public static bool HasRedPoint(this RedPointComponent self, int redPointId)
		{
			return ((RedPointComponent)(self)).GetFlag((redPointId)) > 0;
		}

		public static HashSet<int> GetSysList(this RedPointComponent self, int redPointId)
		{
			int num = 0;
			RedPointData value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!self.RedPointDict.TryGetValue(redPointId, out value))
					{
						return null;
					}
					break;
				case 1:
					return value.SysList;
				}
				num = 1;
			}
		}

		public static bool HasSys(this RedPointComponent self, int redPointId, int sysId)
		{
			int num = 1;
			RedPointData value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((HashSet<int>)(value.SysList)).Contains((sysId));
				case 2:
					return (byte)(0) != 0;
				}
				num = ((!self.RedPointDict.TryGetValue(redPointId, out value)) ? 2 : 0);
			}
		}

		public static RedPointComponent RedPointComp(this Entity self)
		{
			return ((Entity)(((Entity)(self)).ResidentDomainComp())).GetComponent<RedPointComponent>();
		}

		static RedPointComponentSystem()
		{
			HashSet<int> hashSet = new HashSet<int>();
			((HashSet<int>)(hashSet)).Add((54));
			((HashSet<int>)(hashSet)).Add((55));
			((HashSet<int>)(hashSet)).Add((60));
			FullSyncRedPointIds = hashSet;
		}
	}
}
