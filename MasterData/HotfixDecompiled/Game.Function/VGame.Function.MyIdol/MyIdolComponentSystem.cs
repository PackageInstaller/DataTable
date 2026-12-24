namespace VGame.Function.MyIdol
{
	[FriendOf(typeof(MyIdolComponent))]
	public static class MyIdolComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_MyIdol_MyIdolComponent_ResetSystem : ResetSystem<MyIdolComponent>
		{
			protected override void Reset(MyIdolComponent self)
			{
				MyIdolComponentSystem.Reset((MyIdolComponent)(self));
			}
		}

		[EntitySystem]
		private static void Reset(this MyIdolComponent self)
		{
		}

		public static void SyncFromLogin(this MyIdolComponent self, RoleLoginMyidolInfoMsg info)
		{
			int num = 0;
			PlayerMyidolInfo playerMyidolInfo = default;
			MyIdolComponent myIdolComponent2 = default;
			MyIdolComponent myIdolComponent3 = default;
			object obj2 = default;
			while (true)
			{
				MyIdolComponent myIdolComponent;
				object obj;
				switch (num)
				{
				case 2:
				{
					PlayerMyidolInfo playerMyidolInfo2 = ((RoleLoginMyidolInfoMsg)(info)).MyidolInfo;
					if (playerMyidolInfo2 == null)
					{
						playerMyidolInfo = playerMyidolInfo2;
						myIdolComponent2 = self;
						num = 1;
					}
					else
					{
						playerMyidolInfo = playerMyidolInfo2;
						myIdolComponent2 = self;
						num = 3;
					}
					continue;
				}
				default:
					if (!((PlayerComponent)(((Entity)(self)).PlayerComp())).IsStreamerAccount())
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					myIdolComponent3.FollowedIdols = ServerDataConverter.ToList((IEnumerable<PlayerMyidolFollowInfo>)(obj2), (Func<PlayerMyidolFollowInfo, FollowIdolData>)(new Func<PlayerMyidolFollowInfo, FollowIdolData>(GetFollowIdolDataFromServer)));
					((MyIdolComponent)(self)).SetMyidolTicketRed();
					return;
				case 1:
					myIdolComponent = myIdolComponent2;
					obj = null;
					break;
				case 3:
					myIdolComponent = myIdolComponent2;
					obj = ((PlayerMyidolInfo)(playerMyidolInfo)).FollowList;
					break;
				}
				obj2 = obj;
				myIdolComponent3 = myIdolComponent;
				num = 4;
			}
		}

		public static void SyncFromLoginDayAndWeekClearCfg(this MyIdolComponent self, DayAndWeekClearCfg info)
		{
			self.WeekClearDay = ((DayAndWeekClearCfg)(info)).WeekClearDay;
			self.WeekClearHour = ((DayAndWeekClearCfg)(info)).WeekClearHour;
			self.WeekClearMin = ((DayAndWeekClearCfg)(info)).WeekClearMin;
			((MyIdolComponent)(self)).SetWeekClearRed();
		}

		public static void SyncFromMyIdolMainInfo(this MyIdolComponent self, ZoneMyidolMainInfo info)
		{
			int num = 0;
			ZoneMyidolPlayerInfo zoneMyidolPlayerInfo = default;
			MyIdolComponent myIdolComponent3 = default;
			MyIdolComponent myIdolComponent = default;
			object obj = default;
			while (true)
			{
				MyIdolComponent myIdolComponent2;
				object obj2;
				switch (num)
				{
				case 3:
				{
					ZoneMyidolPlayerInfo zoneMyidolPlayerInfo2 = ((ZoneMyidolMainInfo)(info)).PlayerInfo;
					if (zoneMyidolPlayerInfo2 == null)
					{
						zoneMyidolPlayerInfo = zoneMyidolPlayerInfo2;
						myIdolComponent3 = self;
						num = 4;
					}
					else
					{
						zoneMyidolPlayerInfo = zoneMyidolPlayerInfo2;
						myIdolComponent3 = self;
						num = 2;
					}
					continue;
				}
				default:
					if (!((PlayerComponent)(((Entity)(self)).PlayerComp())).IsStreamerAccount())
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					myIdolComponent2 = myIdolComponent3;
					obj2 = ((ZoneMyidolPlayerInfo)(zoneMyidolPlayerInfo)).FollowList;
					break;
				case 4:
					myIdolComponent2 = myIdolComponent3;
					obj2 = null;
					break;
				case 1:
					myIdolComponent.FollowedIdols = ServerDataConverter.ToList((IEnumerable<PlayerMyidolFollowInfo>)(obj), (Func<PlayerMyidolFollowInfo, FollowIdolData>)(new Func<PlayerMyidolFollowInfo, FollowIdolData>(GetFollowIdolDataFromServer)));
					return;
				}
				obj = obj2;
				myIdolComponent = myIdolComponent2;
				num = 1;
			}
		}

		public static void SyncFromMyIdolFollow(this MyIdolComponent self, ZoneMyidolFollowResp info)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					self.FollowedIdols = ServerDataConverter.ToList((IEnumerable<PlayerMyidolFollowInfo>)(((ZoneMyidolFollowResp)(info)).FollowList), (Func<PlayerMyidolFollowInfo, FollowIdolData>)(new Func<PlayerMyidolFollowInfo, FollowIdolData>(GetFollowIdolDataFromServer)));
					return;
				}
				if (!((PlayerComponent)(((Entity)(self)).PlayerComp())).IsStreamerAccount())
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public static void SyncFromMyIdolWear(this MyIdolComponent self, cfg.ip_character.IPCharacterEnum characterIP, bool wearMedal)
		{
			int num = 1;
			FollowIdolData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.FollowedIdols == null)
					{
						return;
					}
					num = 2;
					break;
				case 2:
					if (self.FollowedIdols.Count == 0)
					{
						return;
					}
					if (!wearMedal)
					{
						num = 0;
						break;
					}
					switch (0)
					{
					default:
					{
						List<FollowIdolData>.Enumerator enumerator = self.FollowedIdols.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									}
									break;
								}
								FollowIdolData current2 = enumerator.Current;
								current2.IsWearingMedal = current2.CharacterIP == characterIP;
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
				case 0:
				{
					List<FollowIdolData>.Enumerator enumerator = self.FollowedIdols.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								case 2:
									current.IsWearingMedal = (byte)(0) != 0;
									return;
								}
								current = enumerator.Current;
								if (current.CharacterIP != characterIP)
								{
									break;
								}
								num = 2;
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
			}
		}

		private static FollowIdolData GetFollowIdolDataFromServer(PlayerMyidolFollowInfo info)
		{
			return new FollowIdolData
			{
				CharacterIP = (cfg.ip_character.IPCharacterEnum)((PlayerMyidolFollowInfo)(info)).IpId,
				IsWearingMedal = ((uint)((PlayerMyidolFollowInfo)(info)).IsWearingMedal > (uint)(0)),
				FollowTimestamp = ((PlayerMyidolFollowInfo)(info)).FollowTimestamp
			};
		}

		public static List<FollowIdolData> GetFollowIdols(this MyIdolComponent self)
		{
			return self.FollowedIdols;
		}

		public static void SetMyidolTicketRed(this MyIdolComponent self)
		{
			int num = 2;
			EventSystem eventSystem4 = default;
			Scene scene4 = default;
			ref Evt_SetRedDotCount reference3 = default;
			Evt_SetRedDotCount evt_SetRedDotCount2 = default;
			EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_SetRedDotCount reference = default;
			int count = default;
			while (true)
			{
				EventSystem eventSystem3;
				Scene scene3;
				ref Evt_SetRedDotCount reference2;
				int num2;
				switch (num)
				{
				case 3:
					eventSystem3 = eventSystem4;
					scene3 = scene4;
					reference2 = ref reference3;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0142;
				case 1:
				{
					long num3 = ((BackpackComponent)(((Entity)(((Entity)(self)).ClientScene())).BackpackComp())).GetBagItemCountByItemID((1002000002));
					int num4 = ((TbMyIdolConst)(((Tables)(CfgManager.tables)).TbMyIdolConst)).RedPointThreshold;
					bool flag = ((num3 < num4) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					EventSystem eventSystem5 = Singleton<EventSystem>.Instance;
					Scene scene5 = ((Entity)(self)).ClientScene();
					evt_SetRedDotCount2 = new Evt_SetRedDotCount
					{
						Key = 32
					};
					if (!flag)
					{
						reference3 = ref evt_SetRedDotCount2;
						scene4 = scene5;
						eventSystem4 = eventSystem5;
						num = 4;
					}
					else
					{
						reference3 = ref evt_SetRedDotCount2;
						scene4 = scene5;
						eventSystem4 = eventSystem5;
						num = 3;
					}
					break;
				}
				case 4:
					eventSystem3 = eventSystem4;
					scene3 = scene4;
					reference2 = ref reference3;
					num2 = 0;
					goto IL_0142;
				default:
					if (((FunctionUnlockComponent)(((Entity)(self)).FunctionUnlockComp())).IsSystemUnlocked((ESystemType)(25)))
					{
						num = 1;
						break;
					}
					return;
				case 0:
					{
						EventSystem eventSystem = eventSystem2;
						Scene scene = scene2;
						reference.Count = count;
						Evt_SetRedDotCount evt_SetRedDotCount = evt_SetRedDotCount2;
						TraceRt.ViewEnter((111611832));
						((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_SetRedDotCount));
						TraceRt.ViewExit();
						return;
					}
					IL_0142:
					count = num2;
					reference = ref reference2;
					scene2 = scene3;
					eventSystem2 = eventSystem3;
					num = 0;
					break;
				}
			}
		}

		public static void SetWeekClearRed(this MyIdolComponent self)
		{
			int num = 11;
			EventSystem eventSystem4 = default;
			Scene scene4 = default;
			ref Evt_SetRedDotCount reference3 = default;
			Evt_SetRedDotCount evt_SetRedDotCount2 = default;
			DateTime localDateTime = default;
			DateTime dateTime = default;
			int weekClearHour = default;
			int weekClearMin = default;
			int num3 = default;
			EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_SetRedDotCount reference = default;
			int count = default;
			while (true)
			{
				EventSystem eventSystem3;
				Scene scene3;
				ref Evt_SetRedDotCount reference2;
				int num2;
				switch (num)
				{
				case 9:
					eventSystem3 = eventSystem4;
					scene3 = scene4;
					reference2 = ref reference3;
					num2 = 0;
					goto IL_03a3;
				case 7:
					eventSystem3 = eventSystem4;
					scene3 = scene4;
					reference2 = ref reference3;
					num2 = 1;
					goto IL_03a3;
				case 8:
				{
					EventSystem eventSystem6 = Singleton<EventSystem>.Instance;
					Scene scene6 = ((Entity)(self)).ClientScene();
					evt_SetRedDotCount2 = new Evt_SetRedDotCount
					{
						Key = 33,
						Count = 0
					};
					Evt_SetRedDotCount evt_SetRedDotCount3 = evt_SetRedDotCount2;
					TraceRt.ViewEnter((369533425));
					((EventSystem)(eventSystem6)).Publish((Scene)(scene6), (evt_SetRedDotCount3));
					TraceRt.ViewExit();
					return;
				}
				case 10:
					if (localDateTime.TimeOfDay < dateTime.TimeOfDay)
					{
						num = 2;
						break;
					}
					goto IL_0055;
				case 1:
					if (localDateTime.Hour <= weekClearHour)
					{
						num = 6;
						break;
					}
					goto IL_034a;
				case 5:
				{
					bool flag = ((ExprUtility.Divide((dateTime.Ticks - localDateTime.Ticks), (-1872211139 ^ 0x3D66EBE3F1AC3B3DL)) > ((TbMyIdolConst)(((Tables)(CfgManager.tables)).TbMyIdolConst)).RedPointHourThreshold) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					EventSystem eventSystem5 = Singleton<EventSystem>.Instance;
					Scene scene5 = ((Entity)(self)).ClientScene();
					evt_SetRedDotCount2 = new Evt_SetRedDotCount
					{
						Key = 33
					};
					if (!flag)
					{
						reference3 = ref evt_SetRedDotCount2;
						scene4 = scene5;
						eventSystem4 = eventSystem5;
						num = 9;
					}
					else
					{
						reference3 = ref evt_SetRedDotCount2;
						scene4 = scene5;
						eventSystem4 = eventSystem5;
						num = 7;
					}
					break;
				}
				case 12:
				{
					localDateTime = DateTimeOffset.FromUnixTimeSeconds((long)((ServerTimeClock)(((ZoneSession)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<ZoneSession>())).ServerTimeClock)).GetServerTime()).LocalDateTime;
					int weekClearDay = self.WeekClearDay;
					weekClearHour = self.WeekClearHour;
					weekClearMin = self.WeekClearMin;
					num3 = ExprUtility.Add(((int)(weekClearDay - localDateTime.DayOfWeek)), (7)) % 7;
					if (num3 == 0)
					{
						num = 1;
						break;
					}
					goto IL_00b4;
				}
				case 4:
					num = ((((BackpackComponent)(((Entity)(((Entity)(self)).ClientScene())).BackpackComp())).GetBagItemCountByItemID((1002000002)) > 0) ? 12 : 8);
					break;
				case 6:
					if (localDateTime.Hour == weekClearHour)
					{
						num = 3;
						break;
					}
					goto IL_00b4;
				case 3:
					if (localDateTime.Minute < weekClearMin)
					{
						goto IL_00b4;
					}
					goto IL_034a;
				case 2:
					dateTime = localDateTime.Date.AddHours(weekClearHour).AddMinutes(weekClearMin);
					goto IL_0055;
				case 0:
					dateTime = localDateTime.Date.AddDays(num3).AddHours(weekClearHour).AddMinutes(weekClearMin);
					if (num3 == 0)
					{
						num = 10;
						break;
					}
					goto IL_0055;
				default:
					if (!((FunctionUnlockComponent)(((Entity)(self)).FunctionUnlockComp())).IsSystemUnlocked((ESystemType)(25)))
					{
						return;
					}
					num = 4;
					break;
				case 13:
					{
						EventSystem eventSystem = eventSystem2;
						Scene scene = scene2;
						reference.Count = count;
						Evt_SetRedDotCount evt_SetRedDotCount = evt_SetRedDotCount2;
						TraceRt.ViewEnter((318759433));
						((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_SetRedDotCount));
						TraceRt.ViewExit();
						return;
					}
					IL_034a:
					num3 = 7;
					goto IL_00b4;
					IL_00b4:
					num = 0;
					break;
					IL_03a3:
					count = num2;
					reference = ref reference2;
					scene2 = scene3;
					eventSystem2 = eventSystem3;
					num = 13;
					break;
					IL_0055:
					num = 5;
					break;
				}
			}
		}

		public static MyIdolComponent MyIdolComp(this Entity self)
		{
			return ((Entity)(((Entity)(self)).SystemDomainComp())).GetComponent<MyIdolComponent>();
		}

		public static void AssembleDomainComponents(this MyIdolComponent self)
		{
			((Entity)(self)).GetOrAddComponent<MyIdolRunningComponent>();
		}

		public static void DisassembleDomainComponents(this MyIdolComponent self)
		{
			((Entity)(self)).RemoveComponent<MyIdolRunningComponent>();
		}

		public static void RollbackDomainComponents(this MyIdolComponent self)
		{
			((Entity)(self)).RemoveComponent<MyIdolRunningComponent>();
		}

		public static MyIdolNetworkComponent NetworkComp(this MyIdolComponent self)
		{
			return ((Entity)(self)).GetComponent<MyIdolNetworkComponent>();
		}

		public static MyIdolRunningComponent RunningComp(this MyIdolComponent self)
		{
			return ((Entity)(self)).GetComponent<MyIdolRunningComponent>();
		}

		public static MyIdolComponent MyIdolComp(this MyIdolNetworkComponent self)
		{
			return ((Entity)(self)).GetParent<MyIdolComponent>();
		}

		public static MyIdolRunningComponent RunningComp(this MyIdolNetworkComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<MyIdolComponent>())).GetComponent<MyIdolRunningComponent>();
		}

		public static MyIdolComponent MyIdolComp(this MyIdolRunningComponent self)
		{
			return ((Entity)(self)).GetParent<MyIdolComponent>();
		}

		public static MyIdolNetworkComponent NetworkComp(this MyIdolRunningComponent self)
		{
			return ((Entity)(((Entity)(self)).GetParent<MyIdolComponent>())).GetComponent<MyIdolNetworkComponent>();
		}
	}
}
