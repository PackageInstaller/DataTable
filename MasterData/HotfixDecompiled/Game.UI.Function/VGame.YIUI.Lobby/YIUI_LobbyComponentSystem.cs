namespace VGame.YIUI.Lobby
{
	[FriendOf(typeof(YIUI_LobbyComponent))]
	public static class YIUI_LobbyComponentSystem
	{
		private const cfg.ip_character.IPCharacterEnum FallbackCharacterIP = cfg.ip_character.IPCharacterEnum.CH_XINGTONG;

		private static readonly LobbyDisplayKind[] UnspecifiedKindOrder;

		public static void StopStory(this YIUI_LobbyComponent self)
		{
			StoryComponent storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
			int num = ((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).StoryID;
			((StoryComponent)(storyComponent)).StopStory((num));
			((StoryComponent)(storyComponent)).DisposeStory((num));
		}

		public static bool IsTimeMatch(this YIUI_LobbyComponent self, TimeSpan currentTime, TimeSpan targetTime)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return currentTime.Minutes == targetTime.Minutes;
				case 0:
					return (byte)(0) != 0;
				}
				num = ((currentTime.Hours != targetTime.Hours) ? 0 : 2);
			}
		}

		public static void OnDayStart(this YIUI_LobbyComponent self)
		{
			YIUI_LobbyComponentSystem.PlayBGM((YIUI_LobbyComponent)(self), (((byte)(1))) != 0);
		}

		public static void OnNightStart(this YIUI_LobbyComponent self)
		{
			YIUI_LobbyComponentSystem.PlayBGM((YIUI_LobbyComponent)(self), (((byte)(0))) != 0);
		}

		private static IReadOnlyList<CPerformance> GetCurrentPeriodPerforms(int characterID)
		{
			int num = 6;
			CPeriodPerformance cPeriodPerformance = default;
			CCharacterIDToPerformance cCharacterIDToPerformance = default;
			cfg.Cultivation.EScheduleMomentType eScheduleMomentType = default;
			object obj5 = default;
			IReadOnlyList<CPerformance> result = default;
			object obj3 = default;
			while (true)
			{
				object obj2;
				object obj4;
				object obj;
				switch (num)
				{
				case 0:
					obj2 = Array.Empty<CPerformance>();
					goto IL_016a;
				case 9:
					cPeriodPerformance = YIUI_LobbyComponentSystem.FindPeriod((List<CPeriodPerformance>)(((CCharacterIDToPerformance)(cCharacterIDToPerformance)).Periods), (cfg.Cultivation.EScheduleMomentType)(2));
					goto IL_00cb;
				case 4:
					eScheduleMomentType = VGameTimeUtil.GetCurrentMomentRealtime();
					cPeriodPerformance = YIUI_LobbyComponentSystem.FindPeriod((List<CPeriodPerformance>)(((CCharacterIDToPerformance)(cCharacterIDToPerformance)).Periods), (cfg.Cultivation.EScheduleMomentType)((int)eScheduleMomentType));
					if (cPeriodPerformance == null)
					{
						num = 7;
						break;
					}
					goto IL_00cb;
				case 3:
				{
					IReadOnlyList<CPerformance> readOnlyList = (IReadOnlyList<CPerformance>)obj5;
					obj2 = readOnlyList;
					if (obj2 == null)
					{
						result = (IReadOnlyList<CPerformance>)obj2;
						num = 0;
						break;
					}
					goto IL_016a;
				}
				case 8:
					obj4 = ((CPeriodPerformance)(cPeriodPerformance)).PerformIds_Ref;
					goto IL_014e;
				case 5:
					obj = ((CCharacterIDToPerformance)(cCharacterIDToPerformance)).Periods;
					goto IL_0140;
				case 2:
					if (obj3 == null)
					{
						return Array.Empty<CPerformance>();
					}
					num = 4;
					break;
				case 7:
					if (eScheduleMomentType != (cfg.Cultivation.EScheduleMomentType)2)
					{
						num = 9;
						break;
					}
					goto IL_00cb;
				default:
					cCharacterIDToPerformance = ((TbCharacterIDToPerformance)(((Tables)(CfgManager.tables)).TbCharacterIDToPerformance)).GetOrDefault((characterID));
					if (cCharacterIDToPerformance != null)
					{
						num = 5;
						break;
					}
					obj = null;
					goto IL_0140;
				case 1:
					{
						return result;
					}
					IL_016a:
					result = (IReadOnlyList<CPerformance>)obj2;
					num = 1;
					break;
					IL_00cb:
					if (cPeriodPerformance != null)
					{
						num = 8;
						break;
					}
					obj4 = null;
					goto IL_014e;
					IL_0140:
					obj3 = obj;
					num = 2;
					break;
					IL_014e:
					obj5 = obj4;
					num = 3;
					break;
				}
			}
		}

		private static CPeriodPerformance FindPeriod(List<CPeriodPerformance> periods, cfg.Cultivation.EScheduleMomentType moment)
		{
			switch (0)
			{
			default:
			{
				List<CPeriodPerformance>.Enumerator enumerator = periods.GetEnumerator();
				try
				{
					CPeriodPerformance current = default;
					while (true)
					{
						IL_007f:
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (((CPeriodPerformance)(current)).Moment == moment)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								return current;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 0;
									continue;
								}
								break;
							case 3:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0029;
								}
								num = 2;
								continue;
							}
							goto IL_007f;
							continue;
							end_IL_0029:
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
				return null;
			}
			}
		}

		private static CharacterPerformanceKey InvalidKey(int characterID = 0)
		{
			return new CharacterPerformanceKey
			{
				characterID = characterID,
				spotID = -1
			};
		}

		private static CharacterPerformanceKey PickShow0Performance(HashSet<int> spotSet, int characterID)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<CPerformance> enumerator = YIUI_LobbyComponentSystem.GetCurrentPeriodPerforms((characterID)).GetEnumerator())
				{
					CPerformance current = default;
					while (true)
					{
						IL_00db:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								((HashSet<int>)(spotSet)).Remove((((CPerformance)(current)).SpotId));
								return new CharacterPerformanceKey
								{
									characterID = characterID,
									spotID = ((CPerformance)(current)).SpotId,
									performance = current
								};
							case 3:
								if (((HashSet<int>)(spotSet)).Contains((((CPerformance)(current)).SpotId)))
								{
									num = 0;
									continue;
								}
								goto end_IL_0036;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0036;
							}
							current = enumerator.Current;
							if (((CPerformance)(current)).HasShow0())
							{
								num = 3;
								continue;
							}
							goto IL_00db;
							continue;
							end_IL_0036:
							break;
						}
						break;
					}
				}
				return 0 switch
				{
					_ => YIUI_LobbyComponentSystem.PickPerformance((HashSet<int>)(spotSet), (characterID)), 
				};
			}
			}
		}

		private static CharacterPerformanceKey PickPerformance(HashSet<int> spotSet, int characterID)
		{
			switch ((spotSet == null) ? 1 : 0)
			{
			default:
				return YIUI_LobbyComponentSystem.InvalidKey((characterID));
			case 0:
			{
				IReadOnlyList<CPerformance> readOnlyList = YIUI_LobbyComponentSystem.GetCurrentPeriodPerforms((characterID));
				List<CPerformance> list = new List<CPerformance>();
				int num;
				using (IEnumerator<CPerformance> enumerator = readOnlyList.GetEnumerator())
				{
					CPerformance current = default;
					while (true)
					{
						IL_00bd:
						num = 3;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (!enumerator.MoveNext())
								{
									goto end_IL_005d;
								}
								num = 0;
								continue;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								if (((HashSet<int>)(spotSet)).Contains((((CPerformance)(current)).SpotId)))
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								list.Add(current);
								break;
							}
							goto IL_00bd;
							continue;
							end_IL_005d:
							break;
						}
						break;
					}
				}
				num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((list.Count == 0) ? 1 : 2);
						break;
					case 1:
						Log.LogInfo((string)(ZString.Format((string)("[Lobby] 角色 {0} 当前时段 {1} 的常规表演点位均已被占用或无配置，跳过该槽位"), (characterID), (cfg.Cultivation.EScheduleMomentType)((int)VGameTimeUtil.GetCurrentMomentRealtime()))));
						return YIUI_LobbyComponentSystem.InvalidKey((characterID));
					case 2:
					{
						int index = new System.Random().Next(list.Count);
						CPerformance cPerformance = list[index];
						((HashSet<int>)(spotSet)).Remove((((CPerformance)(cPerformance)).SpotId));
						return new CharacterPerformanceKey
						{
							characterID = characterID,
							spotID = ((CPerformance)(cPerformance)).SpotId,
							performance = cPerformance
						};
					}
					}
				}
			}
			}
		}

		private static CharacterPerformanceKey PickAvatarPerformance(HashSet<int> spotSet, cfg.ip_character.IPCharacterEnum ip, int characterID, int storyID)
		{
			int num = ((spotSet != null) ? 13 : 7);
			DormitoryComponent dormitoryComponent = default;
			cfg.ip_character.CCharacterPersonalStory cCharacterPersonalStory = default;
			CStoryAvatarPerformance cStoryAvatarPerformance = default;
			object obj4 = default;
			object obj2 = default;
			int num5 = default;
			int num3 = default;
			object obj6 = default;
			object obj7 = default;
			int num9 = default;
			int num8 = default;
			int num7 = default;
			while (true)
			{
				object obj;
				object obj3;
				object obj5;
				int num2;
				int num4;
				int num6;
				switch (num)
				{
				case 12:
					obj = ((DormitoryComponent)(dormitoryComponent)).GetUnwatchedStoryAvatar((cfg.ip_character.IPCharacterEnum)((int)ip), (storyID));
					goto IL_0240;
				case 2:
					obj3 = ((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).AvatarPerformID_Ref;
					goto IL_024e;
				default:
					return YIUI_LobbyComponentSystem.InvalidKey((characterID));
				case 9:
					((HashSet<int>)(spotSet)).Remove((((CStoryAvatarPerformance)(cStoryAvatarPerformance)).SpotId));
					((HashSet<int>)(dormitoryComponent.ShownStoryAvatarIDs)).Add((((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).StoryID));
					return new CharacterPerformanceKey
					{
						characterID = characterID,
						spotID = ((CStoryAvatarPerformance)(cStoryAvatarPerformance)).SpotId,
						avatarPerformance = cStoryAvatarPerformance,
						avatarStoryID = ((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).StoryID,
						avatarTransitionLogicID = ((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).AvatarTransitionLogicID
					};
				case 6:
					cCharacterPersonalStory = (cfg.ip_character.CCharacterPersonalStory)obj4;
					if (cCharacterPersonalStory != null)
					{
						num = 2;
						break;
					}
					obj3 = null;
					goto IL_024e;
				case 3:
					cStoryAvatarPerformance = (CStoryAvatarPerformance)obj2;
					num = ((cStoryAvatarPerformance == null) ? 5 : 0);
					break;
				case 11:
					Log.LogError((string)(ZString.Format((string)("[StoryAvatar] 角色 {0} 替代物点位 {1} 已被占用或不在 TbSpot 中，跳过该替代物"), (cfg.ip_character.IPCharacterEnum)((int)ip), (((CStoryAvatarPerformance)(cStoryAvatarPerformance)).SpotId))));
					goto IL_01ac;
				case 5:
					if (cCharacterPersonalStory == null)
					{
						num5 = storyID;
						num3 = (int)ip;
						obj6 = "[StoryAvatar] 角色 {0} 被选为替代物但取不到表演配置（StoryID={1}, AvatarPerformID={2}），跳过该槽位";
						num = 8;
					}
					else
					{
						num5 = storyID;
						num3 = (int)ip;
						obj6 = "[StoryAvatar] 角色 {0} 被选为替代物但取不到表演配置（StoryID={1}, AvatarPerformID={2}），跳过该槽位";
						num = 4;
					}
					break;
				case 10:
					Log.LogError((string)(ZString.Format((string)(obj7), (cfg.ip_character.IPCharacterEnum)(num9), (num8), (num7))));
					goto IL_01ac;
				case 0:
					num = ((!((HashSet<int>)(spotSet)).Contains((((CStoryAvatarPerformance)(cStoryAvatarPerformance)).SpotId))) ? 11 : 9);
					break;
				case 4:
					obj5 = obj6;
					num2 = num3;
					num4 = num5;
					num6 = ((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).AvatarPerformID;
					goto IL_0280;
				case 8:
					obj5 = obj6;
					num2 = num3;
					num4 = num5;
					num6 = 0;
					goto IL_0280;
				case 13:
					dormitoryComponent = ((Entity)(YIUIComponent.ClientScene)).DormitoryComp();
					if (dormitoryComponent != null)
					{
						num = 12;
						break;
					}
					obj = null;
					goto IL_0240;
				case 1:
					{
						return YIUI_LobbyComponentSystem.InvalidKey((characterID));
					}
					IL_024e:
					obj2 = obj3;
					num = 3;
					break;
					IL_0280:
					num7 = num6;
					num8 = num4;
					num9 = num2;
					obj7 = obj5;
					num = 10;
					break;
					IL_0240:
					obj4 = obj;
					num = 6;
					break;
					IL_01ac:
					num = 1;
					break;
				}
			}
		}

		private static CharacterPerformanceKey PickSpecifiedPerformance(HashSet<int> spotSet, int characterID, int performID)
		{
			int num = ((spotSet != null) ? 4 : 6);
			CPerformance cPerformance = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					Log.LogInfo((string)(ZString.Format((string)("[LobbySpecified] 角色 {0} 指定表演 {1} 的点位 {2} 已被占用或不在 TbSpot 中，跳过该槽位"), (characterID), (performID), (((CPerformance)(cPerformance)).SpotId))));
					goto IL_0143;
				default:
					return YIUI_LobbyComponentSystem.InvalidKey((characterID));
				case 0:
					num = ((!((HashSet<int>)(spotSet)).Contains((((CPerformance)(cPerformance)).SpotId))) ? 5 : 1);
					break;
				case 4:
					cPerformance = ((TbPerformance)(((Tables)(CfgManager.tables)).TbPerformance)).GetOrDefault((performID));
					num = ((cPerformance != null) ? 0 : 3);
					break;
				case 3:
					Log.LogError((string)(ZString.Format((string)("[LobbySpecified] 角色 {0} 指定的表演 {1} 不存在，跳过该槽位"), (characterID), (performID))));
					goto IL_0143;
				case 1:
					((HashSet<int>)(spotSet)).Remove((((CPerformance)(cPerformance)).SpotId));
					return new CharacterPerformanceKey
					{
						characterID = characterID,
						spotID = ((CPerformance)(cPerformance)).SpotId,
						performance = cPerformance
					};
				case 2:
					{
						return YIUI_LobbyComponentSystem.InvalidKey((characterID));
					}
					IL_0143:
					num = 2;
					break;
				}
			}
		}

		private static CharacterPerformanceKey PickLivePerformance(HashSet<int> spotSet, cfg.ip_character.IPCharacterEnum ip, int characterID)
		{
			int num = ((spotSet != null) ? 5 : 4);
			CLobbyLivePerformance cLobbyLivePerformance = default;
			while (true)
			{
				switch (num)
				{
				default:
					return YIUI_LobbyComponentSystem.InvalidKey((characterID));
				case 5:
					cLobbyLivePerformance = ((TbLobbyLivePerformance)(((Tables)(CfgManager.tables)).TbLobbyLivePerformance)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)ip));
					num = ((cLobbyLivePerformance != null) ? 0 : 1);
					break;
				case 0:
					num = ((!((HashSet<int>)(spotSet)).Contains((((CLobbyLivePerformance)(cLobbyLivePerformance)).SpotId))) ? 2 : 6);
					break;
				case 6:
					((HashSet<int>)(spotSet)).Remove((((CLobbyLivePerformance)(cLobbyLivePerformance)).SpotId));
					return new CharacterPerformanceKey
					{
						characterID = characterID,
						spotID = ((CLobbyLivePerformance)(cLobbyLivePerformance)).SpotId,
						livePerformance = cLobbyLivePerformance
					};
				case 2:
					Log.LogInfo((string)(ZString.Format((string)("[LobbyLive] 角色 {0} 直播点位 {1} 已被占用或不在 TbSpot 中，跳过该槽位"), (cfg.ip_character.IPCharacterEnum)((int)ip), (((CLobbyLivePerformance)(cLobbyLivePerformance)).SpotId))));
					goto IL_006d;
				case 1:
					Log.LogError((string)(ZString.Format((string)("[LobbyLive] 角色 {0} 在大厅直播但 TbLobbyLivePerformance 未配置，跳过该槽位"), (cfg.ip_character.IPCharacterEnum)((int)ip))));
					goto IL_006d;
				case 3:
					{
						return YIUI_LobbyComponentSystem.InvalidKey((characterID));
					}
					IL_006d:
					num = 3;
					break;
				}
			}
		}

		private static CharacterPerformanceKey PickActivityPerformance(HashSet<int> spotSet, int characterID, int activityPerformID)
		{
			int num = ((spotSet != null) ? 20 : 0);
			CMainActivityPerformance cMainActivityPerformance = default;
			CPerformance cPerformance = default;
			CStoryAvatarPerformance cStoryAvatarPerformance = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					return YIUI_LobbyComponentSystem.InvalidKey((characterID));
				case 17:
					Log.LogError((string)(ZString.Format((string)("[ActivityPerform] 活动表演 {0} 为替代物但未配置交互剧情与跳转剧情，跳过该槽位"), (((CMainActivityPerformance)(cMainActivityPerformance)).ID))));
					goto IL_0327;
				case 22:
					if (((CMainActivityPerformance)(cMainActivityPerformance)).AvatarPerformLogicID > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						break;
					}
					goto IL_015a;
				default:
					return YIUI_LobbyComponentSystem.InvalidKey((characterID));
				case 8:
					Log.LogInfo((string)(ZString.Format((string)("[ActivityPerform] 活动表演 {0} 的角色表演点位 {1} 已被占用或不在 TbSpot 中，跳过该槽位"), (((CMainActivityPerformance)(cMainActivityPerformance)).ID), (((CPerformance)(cPerformance)).SpotId))));
					goto IL_0333;
				case 5:
					num = ((!((HashSet<int>)(spotSet)).Contains((((CPerformance)(cPerformance)).SpotId))) ? 8 : 6);
					break;
				case 15:
					num = ((((CMainActivityPerformance)(cMainActivityPerformance)).PerformanceID <= 0) ? 12 : 22);
					break;
				case 21:
					return YIUI_LobbyComponentSystem.InvalidKey((characterID));
				case 19:
					if (((CMainActivityPerformance)(cMainActivityPerformance)).StoryLogicId <= 0)
					{
						num = 17;
						break;
					}
					goto IL_01d5;
				case 18:
					cStoryAvatarPerformance = ((TbStoryAvatarPerformance)(((Tables)(CfgManager.tables)).TbStoryAvatarPerformance)).GetOrDefault((((CMainActivityPerformance)(cMainActivityPerformance)).AvatarPerformLogicID));
					num = ((cStoryAvatarPerformance != null) ? 10 : 9);
					break;
				case 12:
					num = ((((CMainActivityPerformance)(cMainActivityPerformance)).AvatarPerformLogicID > 0) ? 18 : 7);
					break;
				case 6:
					((HashSet<int>)(spotSet)).Remove((((CPerformance)(cPerformance)).SpotId));
					return new CharacterPerformanceKey
					{
						characterID = characterID,
						spotID = ((CPerformance)(cPerformance)).SpotId,
						performance = cPerformance,
						activityPerformance = cMainActivityPerformance
					};
				case 14:
					Log.LogError((string)(ZString.Format((string)("[ActivityPerform] 活动表演 {0} 不存在，跳过该槽位"), (activityPerformID))));
					return YIUI_LobbyComponentSystem.InvalidKey((characterID));
				case 4:
					((HashSet<int>)(spotSet)).Remove((((CStoryAvatarPerformance)(cStoryAvatarPerformance)).SpotId));
					return new CharacterPerformanceKey
					{
						characterID = characterID,
						spotID = ((CStoryAvatarPerformance)(cStoryAvatarPerformance)).SpotId,
						avatarPerformance = cStoryAvatarPerformance,
						activityPerformance = cMainActivityPerformance
					};
				case 2:
					Log.LogError((string)(ZString.Format((string)("[ActivityPerform] 活动表演 {0} 的角色表演 {1} 不存在，跳过该槽位"), (((CMainActivityPerformance)(cMainActivityPerformance)).ID), (((CMainActivityPerformance)(cMainActivityPerformance)).PerformanceID))));
					goto IL_0333;
				case 10:
					num = ((!((HashSet<int>)(spotSet)).Contains((((CStoryAvatarPerformance)(cStoryAvatarPerformance)).SpotId))) ? 11 : 13);
					break;
				case 11:
					Log.LogInfo((string)(ZString.Format((string)("[ActivityPerform] 活动表演 {0} 的替代物点位 {1} 已被占用或不在 TbSpot 中，跳过该槽位"), (((CMainActivityPerformance)(cMainActivityPerformance)).ID), (((CStoryAvatarPerformance)(cStoryAvatarPerformance)).SpotId))));
					goto IL_0327;
				case 13:
					if (((CMainActivityPerformance)(cMainActivityPerformance)).AvatarTransitionLogicID <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 19;
						break;
					}
					goto IL_01d5;
				case 9:
					Log.LogError((string)(ZString.Format((string)("[ActivityPerform] 活动表演 {0} 的替代物表演 {1} 不存在，跳过该槽位"), (((CMainActivityPerformance)(cMainActivityPerformance)).ID), (((CMainActivityPerformance)(cMainActivityPerformance)).AvatarPerformLogicID))));
					goto IL_0327;
				case 3:
					Log.LogInfo((string)(ZString.Format((string)("[ActivityPerform] 活动表演 {0} 同时配置了角色表演 {1} 与替代物表演 {2}，按角色表演处理"), (((CMainActivityPerformance)(cMainActivityPerformance)).ID), (((CMainActivityPerformance)(cMainActivityPerformance)).PerformanceID), (((CMainActivityPerformance)(cMainActivityPerformance)).AvatarPerformLogicID))));
					goto IL_015a;
				case 1:
					cPerformance = ((TbPerformance)(((Tables)(CfgManager.tables)).TbPerformance)).GetOrDefault((((CMainActivityPerformance)(cMainActivityPerformance)).PerformanceID));
					num = ((cPerformance != null) ? 5 : 2);
					break;
				case 20:
					cMainActivityPerformance = ((TbMainActivityPerformance)(((Tables)(CfgManager.tables)).TbMainActivityPerformance)).GetOrDefault((activityPerformID));
					num = ((cMainActivityPerformance != null) ? 15 : 14);
					break;
				case 7:
					{
						Log.LogError((string)(ZString.Format((string)("[ActivityPerform] 活动表演 {0} 未配置角色表演ID与替代物表演ID，跳过该槽位"), (((CMainActivityPerformance)(cMainActivityPerformance)).ID))));
						return YIUI_LobbyComponentSystem.InvalidKey((characterID));
					}
					IL_01d5:
					num = 4;
					break;
					IL_015a:
					num = 1;
					break;
					IL_0327:
					num = 16;
					break;
					IL_0333:
					num = 21;
					break;
				}
			}
		}

		private static bool TryGetFixedCharacterPerformanceKeys(out IReadOnlyList<CharacterPerformanceKey> keys)
		{
			IReadOnlyList<CharacterPerformanceKey> readOnlyList = default;
						goto __obf_state_831_default;
			__obf_state_831_default:
				readOnlyList = LobbyKeyOverride.GetFixedKeys();
				if (readOnlyList != null)
				{
					goto __obf_state_831_0;
				}
				goto IL_001e;
			__obf_state_831_1:
				keys = null;
				return (byte)(0) != 0;
			__obf_state_831_0:
				if (readOnlyList.Count != 0)
				{
					goto __obf_state_831_3;
				}
				goto IL_001e;
			__obf_state_831_3:
				{
					keys = readOnlyList;
					Log.LogInfo((string)(ZString.Format((string)("使用固定大厅随机角色和点位结果，数量:{0}"), (readOnlyList.Count))));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_001e:
				goto __obf_state_831_1;


		}

		public static IReadOnlyList<CharacterPerformanceKey> GetCharacterPerformanceKeys(this YIUI_LobbyComponent self)
		{
			return YIUI_LobbyComponentSystem.GetCharacterPerformanceKeysInternal();
		}

		private unsafe static IReadOnlyList<CharacterPerformanceKey> GetCharacterPerformanceKeysInternal()
		{
			int num = 1;
			List<LobbyDisplaySlot> lobbyDisplayList = default;
			IReadOnlyList<CharacterPerformanceKey> result = default;
			HashSet<int> hashSet = default;
			List<LobbyDisplaySlot> list = default;
			LobbyDisplaySlot current2 = default;
			LobbyDisplayKind[] unspecifiedKindOrder = default;
			int num2 = default;
			LobbyDisplaySlot current3 = default;
			CharacterPerformanceKey[] array2 = default;
			int num3 = default;
			LobbyDisplaySlot lobbyDisplaySlot = default;
			int num10 = default;
			bool[] array3 = default;
			int num4 = default;
			int num9 = default;
			int num6 = default;
			int num7 = default;
			CharacterPerformanceKey[] array = default;
			int num8 = default;
			CharacterPerformanceKey[] array6 = default;
			int num12 = default;
			int num13 = default;
			CharacterPerformanceKey[] array4 = default;
			int num5 = default;
			CharacterPerformanceKey characterPerformanceKey = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					lobbyDisplayList = ((Entity)(YIUIComponent.ClientScene)).DormitoryComp().LobbyDisplayList;
					if (lobbyDisplayList.Count == 0)
					{
						return Array.Empty<CharacterPerformanceKey>();
					}
					num = 2;
					break;
				default:
					if (YIUI_LobbyComponentSystem.TryGetFixedCharacterPerformanceKeys(out result))
					{
						return result;
					}
					num = 0;
					break;
				case 2:
				{
					VGame.Core.Pool.PooledObject<HashSet<int>> pooledObject = VGame.Core.Pool.HashSetPool<int>.Get(out hashSet);
					try
					{
						switch (0)
						{
						default:
						{
							List<CSpot>.Enumerator enumerator = ((TbSpot)(((Tables)(CfgManager.tables)).TbSpot)).DataList.GetEnumerator();
							try
							{
								while (true)
								{
									IL_00e2:
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 0:
											if (!enumerator.MoveNext())
											{
												goto end_IL_00c6;
											}
											num = 1;
											continue;
										}
										CSpot current = enumerator.Current;
										((HashSet<int>)(hashSet)).Add((((CSpot)(current)).SpotId));
										goto IL_00e2;
										continue;
										end_IL_00c6:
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
							default:
							{
								VGame.Core.Pool.PooledObject<List<LobbyDisplaySlot>> pooledObject2 = VGame.Core.Pool.ListPool<LobbyDisplaySlot>.Get(out list);
								try
								{
									switch (0)
									{
									default:
									{
										List<LobbyDisplaySlot>.Enumerator enumerator2 = lobbyDisplayList.GetEnumerator();
										try
										{
											while (true)
											{
												IL_01f2:
												num = 0;
												while (true)
												{
													switch (num)
													{
													case 0:
														if (!enumerator2.MoveNext())
														{
															goto end_IL_019f;
														}
														num = 1;
														continue;
													case 2:
														list.Add(current2);
														break;
													default:
														current2 = enumerator2.Current;
														if (current2.Priority == LobbyDisplayPriority.Specified)
														{
															num = 2;
															continue;
														}
														break;
													}
													goto IL_01f2;
													continue;
													end_IL_019f:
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
										num = 0;
										while (true)
										{
											switch (num)
											{
											case 1:
												goto IL_026b;
											}
											unspecifiedKindOrder = UnspecifiedKindOrder;
											num2 = 0;
											goto IL_0625;
											IL_026b:
											LobbyDisplayKind lobbyDisplayKind = unspecifiedKindOrder[num2];
											enumerator2 = lobbyDisplayList.GetEnumerator();
											try
											{
												while (true)
												{
													IL_029c:
													num = 2;
													while (true)
													{
														switch (num)
														{
														case 2:
															if (!enumerator2.MoveNext())
															{
																goto end_IL_0283;
															}
															num = 0;
															continue;
														case 3:
															if (current3.Kind == lobbyDisplayKind)
															{
																num = 1;
																continue;
															}
															break;
														case 1:
															list.Add(current3);
															break;
														default:
															current3 = enumerator2.Current;
															if (current3.Priority != LobbyDisplayPriority.Specified)
															{
																num = 3;
																continue;
															}
															break;
														}
														goto IL_029c;
														continue;
														end_IL_0283:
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
											num = 6;
											goto IL_0330;
											IL_070b:
											num2 += 1;
											goto IL_0625;
											IL_0330:
											while (true)
											{
												CharacterPerformanceKey[] array5;
												int num11;
												CharacterPerformanceKey characterPerformanceKey2;
												switch (num)
												{
												case 24:
													array2[num3] = YIUI_LobbyComponentSystem.PickLivePerformance((HashSet<int>)(hashSet), (cfg.ip_character.IPCharacterEnum)((int)lobbyDisplaySlot.IP), (num10));
													array3[num3] = (byte)(1) != 0;
													goto IL_0824;
												case 8:
													num = ((num4 != array2.Length) ? 7 : 29);
													continue;
												case 15:
													num9 += ExprUtility.Xor((-2097817526), (-2097817525));
													goto IL_06b1;
												case 3:
													if (array2[num6].spotID != -1)
													{
														num = 16;
														continue;
													}
													goto IL_090c;
												case 22:
													array2[num3] = YIUI_LobbyComponentSystem.PickSpecifiedPerformance((HashSet<int>)(hashSet), (num10), (lobbyDisplaySlot.PerformID));
													array3[num3] = (byte)(1) != 0;
													goto IL_0824;
												case 17:
													if (!array3[num7])
													{
														num = 4;
														continue;
													}
													goto IL_06bd;
												case 27:
													array2[num3] = YIUI_LobbyComponentSystem.PickActivityPerformance((HashSet<int>)(hashSet), (num10), (lobbyDisplaySlot.ActivityPerformID));
													array3[num3] = (byte)(1) != 0;
													goto IL_0824;
												case 21:
													num7 = 0;
													goto IL_088b;
												case 9:
													array2 = new CharacterPerformanceKey[list.Count];
													array3 = new bool[list.Count];
													num3 = ExprUtility.Multiply((-1691519837), (0));
													goto IL_0589;
												case 28:
													num = ((num9 < array2.Length) ? 20 : 12);
													continue;
												case 20:
													if (array2[num9].spotID != -1)
													{
														num = 1;
														continue;
													}
													goto IL_05a1;
												case 26:
													array2[num3] = YIUI_LobbyComponentSystem.PickAvatarPerformance((HashSet<int>)(hashSet), (cfg.ip_character.IPCharacterEnum)((int)lobbyDisplaySlot.IP), (num10), (lobbyDisplaySlot.StoryID));
													array3[num3] = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
													goto IL_0824;
												case 13:
													num7 = ExprUtility.Add((num7), (1));
													goto IL_088b;
												case 10:
													lobbyDisplaySlot = list[num3];
													num10 = SystemStoryUtil.ConvertIPToCharacterID((cfg.ip_character.IPCharacterEnum)((int)lobbyDisplaySlot.IP));
													num = ((num10 > 0) ? 5 : 19);
													continue;
												case 11:
													if (num2 >= unspecifiedKindOrder.Length)
													{
														num = 9;
														continue;
													}
													goto end_IL_0330;
												case 7:
													array = new CharacterPerformanceKey[num4];
													num8 = 0;
													num9 = 0;
													goto IL_06b1;
												case 0:
													array5 = array6;
													num11 = num12;
													characterPerformanceKey2 = YIUI_LobbyComponentSystem.PickPerformance((HashSet<int>)(hashSet), (num13));
													goto IL_0966;
												case 4:
												{
													num13 = SystemStoryUtil.ConvertIPToCharacterID((cfg.ip_character.IPCharacterEnum)((int)list[num7].IP));
													CharacterPerformanceKey[] array7 = array2;
													int num14 = num7;
													if (num7 != 0)
													{
														num12 = num14;
														array6 = array7;
														num = 0;
													}
													else
													{
														num12 = num14;
														array6 = array7;
														num = 2;
													}
													continue;
												}
												case 19:
													Log.LogError((string)(ZString.Format((string)("[Lobby] 角色 {0} 取不到文戏 CharacterID，跳过该槽位"), (cfg.ip_character.IPCharacterEnum)((int)lobbyDisplaySlot.IP))));
													array2[num3] = YIUI_LobbyComponentSystem.InvalidKey((0));
													array3[num3] = (byte)(1) != 0;
													goto IL_0824;
												case 14:
													num4 = 0;
													num6 = 0;
													goto IL_06d5;
												case 30:
													num3 = ExprUtility.Add((num3), (1));
													goto IL_0589;
												case 32:
													num6 += ExprUtility.Xor((-2097817526), (-2097817525));
													goto IL_06d5;
												case 2:
													array5 = array6;
													num11 = num12;
													characterPerformanceKey2 = YIUI_LobbyComponentSystem.PickShow0Performance((HashSet<int>)(hashSet), (num13));
													goto IL_0966;
												case 25:
													num = ((num3 >= list.Count) ? 21 : 10);
													continue;
												case 29:
													return array2;
												case 23:
													num = ((num7 >= list.Count) ? 14 : 17);
													continue;
												case 1:
													array[num8] = array2[num9];
													num8 += 1;
													goto IL_05a1;
												case 18:
													num = ((num6 < array2.Length) ? 3 : 8);
													continue;
												case 33:
													array4[num5] = characterPerformanceKey;
													goto IL_06bd;
												case 5:
													switch (lobbyDisplaySlot.Kind)
													{
													case LobbyDisplayKind.StoryAvatar:
														num = 26;
														continue;
													case LobbyDisplayKind.ActivityPerformance:
														num = 27;
														continue;
													case LobbyDisplayKind.Normal:
														num = 31;
														continue;
													case LobbyDisplayKind.LobbyLive:
														num = 24;
														continue;
													}
													goto IL_0824;
												case 16:
													num4 += 1;
													goto IL_090c;
												case 31:
													if (lobbyDisplaySlot.PerformID > 0)
													{
														num = 22;
														continue;
													}
													goto IL_0824;
												case 12:
													{
														return array;
													}
													IL_0589:
													num = 25;
													continue;
													IL_088b:
													num = 23;
													continue;
													IL_06d5:
													num = 18;
													continue;
													IL_06bd:
													num = 13;
													continue;
													IL_0966:
													characterPerformanceKey = characterPerformanceKey2;
													num5 = num11;
													array4 = array5;
													num = 33;
													continue;
													IL_0824:
													num = 30;
													continue;
													IL_090c:
													num = 32;
													continue;
													IL_05a1:
													num = 15;
													continue;
													IL_06b1:
													num = 28;
													continue;
												}
												goto IL_070b;
												continue;
												end_IL_0330:
												break;
											}
											num = 1;
											continue;
											IL_0625:
											num = 11;
											goto IL_0330;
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
			}
		}

		public static bool TryGetFallbackPerformanceKey(out CharacterPerformanceKey key)
		{
			int num = 4;
			int num2 = default;
			CharacterPerformanceKey characterPerformanceKey = default;
			while (true)
			{
				switch (num)
				{
				default:
					key = default;
					num = ((((Entity)(YIUIComponent.ClientScene)).CharacterComp() != null) ? 3 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num2 = SystemStoryUtil.ConvertIPToCharacterID((cfg.ip_character.IPCharacterEnum)(ExprUtility.Xor((-2097817526), (-2097817525))));
					num = ((num2 > ExprUtility.Multiply((-1691519837), (0))) ? 0 : 2);
					break;
				case 0:
				{
					HashSet<int> hashSet = new HashSet<int>();
					List<CSpot>.Enumerator enumerator = ((TbSpot)(((Tables)(CfgManager.tables)).TbSpot)).DataList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0116:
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
									goto end_IL_00fa;
								}
								CSpot current = enumerator.Current;
								((HashSet<int>)(hashSet)).Add((((CSpot)(current)).SpotId));
								goto IL_0116;
								continue;
								end_IL_00fa:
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
					while (true)
					{
						switch (num)
						{
						case 1:
							return (byte)(0) != 0;
						default:
							characterPerformanceKey = YIUI_LobbyComponentSystem.PickShow0Performance((HashSet<int>)(hashSet), (num2));
							num = ((characterPerformanceKey.spotID == -1) ? 1 : 0);
							break;
						case 0:
							key = characterPerformanceKey;
							return (byte)(1) != 0;
						}
					}
				}
				}
			}
		}

		public static bool HasPerformanceForIP(cfg.ip_character.IPCharacterEnum ip)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 0:
					return YIUI_LobbyComponentSystem.HasPerformanceForCharacterID((num2));
				}
				num2 = SystemStoryUtil.ConvertIPToCharacterID((cfg.ip_character.IPCharacterEnum)((int)ip));
				num = ((num2 == -1) ? 1 : 0);
			}
		}

		private static bool HasPerformanceForCharacterID(int characterId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 0:
					return YIUI_LobbyComponentSystem.GetCurrentPeriodPerforms((characterId)).Count > 0;
				}
				num = ((characterId != -1) ? 0 : 2);
			}
		}

		public static HeaderLobbyViewData ConstructHeaderLobbyViewData(this YIUI_LobbyComponent self)
		{
			PlayerComponent playerComponent = ((Entity)(YIUIComponent.ClientScene)).PlayerComp();
			return new HeaderLobbyViewData
			{
				MyId = ((PlayerComponent)(playerComponent)).MyId,
				Name = ((PlayerComponent)(playerComponent)).Name,
				Level = ((PlayerComponent)(playerComponent)).GetAccountLevel(),
				ResourceDataList = new List<ResourceData>()
			};
		}

		private static void PlayBGM(this YIUI_LobbyComponent self, bool isDay)
		{
			int num;
			if (!isDay)
			{
				num = 13;
				goto IL_0039;
			}
			int num2 = 1;
			goto IL_0008;
			IL_0008:
			int num3 = default;
			switch (num2)
			{
			case 0:
			{
				CommonState stageType = (CommonState)num3;
				ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
				Scene clientScene = YIUIComponent.ClientScene;
				Evt_SystemBGM evt_SystemBGM = new Evt_SystemBGM
				{
					systemID = (1),
					stageType = stageType,
					signalState = (SignalStateType)(0)
				};
				TraceRt.ViewEnter((128089451));
				((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_SystemBGM));
				TraceRt.ViewExit();
				return;
			}
			}
			num = 12;
			goto IL_0039;
			IL_0039:
			num3 = num;
			num2 = 0;
			goto IL_0008;
		}

		static YIUI_LobbyComponentSystem()
		{
			LobbyDisplayKind[] array = new LobbyDisplayKind[ExprUtility.Add((2018297415), (-2018297411))];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.8BFC8BC2A89C50CA43FB134038C561E593D0AA39543498C7094BC19B441E8306), 16, 131, 1699086081);
			UnspecifiedKindOrder = array;
		}
	}
}
