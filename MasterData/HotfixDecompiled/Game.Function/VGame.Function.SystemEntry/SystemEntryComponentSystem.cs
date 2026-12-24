namespace VGame.Function.SystemEntry
{
	[FriendOf(typeof(SystemEntryComponent))]
	public static class SystemEntryComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_SystemEntry_SystemEntryComponent_ResetSystem : ResetSystem<SystemEntryComponent>
		{
			protected override void Reset(SystemEntryComponent self)
			{
				SystemEntryComponentSystem.Reset((SystemEntryComponent)(self));
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<SystemEntryData, int> <>9__1_0;

			internal int <SyncFromLogin>b__1_0(SystemEntryData x)
			{
				return (int)x.ID;
			}
		}

		[EntitySystem]
		private static void Reset(this SystemEntryComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					self.SystemEntries.Clear();
					self.SystemEntries = null;
					return;
				}
				if (self.SystemEntries != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public static void SyncFromLogin(this SystemEntryComponent self, RoleLoginSystemInfoMsg info)
		{
			int num = 4;
			SystemEntryComponent systemEntryComponent4 = default;
			SystemEntryComponent systemEntryComponent5 = default;
			object obj4 = default;
			Func<SystemEntryData, int> func2 = default;
			Func<PlayerSystemStatusInfoMsg, SystemEntryData> func = default;
			object obj = default;
			SystemEntryComponent systemEntryComponent = default;
			while (true)
			{
				SystemEntryComponent systemEntryComponent3;
				object obj3;
				SystemEntryComponent systemEntryComponent2;
				object obj2;
				Func<PlayerSystemStatusInfoMsg, SystemEntryData> func3;
				Func<SystemEntryData, int> func4;
				switch (num)
				{
				default:
					if (info == null)
					{
						systemEntryComponent4 = self;
						num = 2;
					}
					else
					{
						systemEntryComponent4 = self;
						num = 5;
					}
					break;
				case 2:
					systemEntryComponent3 = systemEntryComponent4;
					obj3 = null;
					goto IL_0097;
				case 1:
					systemEntryComponent2 = systemEntryComponent5;
					obj2 = obj4;
					func3 = GetSystemEntryFromServer;
					func4 = <>c.<>9__1_0;
					if (func4 == null)
					{
						func2 = func4;
						func = func3;
						obj = obj2;
						systemEntryComponent = systemEntryComponent2;
						num = 3;
						break;
					}
					goto IL_00b7;
				case 5:
					systemEntryComponent3 = systemEntryComponent4;
					obj3 = ((RoleLoginSystemInfoMsg)(info)).SystemInfoList;
					goto IL_0097;
				case 3:
					systemEntryComponent2 = systemEntryComponent;
					obj2 = obj;
					func3 = func;
					func4 = (<>c.<>9__1_0 = (SystemEntryData x) => (int)x.ID);
					goto IL_00b7;
				case 0:
					{
						systemEntryComponent.SystemEntries = ServerDataConverter.ToMap((IEnumerable<PlayerSystemStatusInfoMsg>)(obj), (Func<PlayerSystemStatusInfoMsg, SystemEntryData>)(func), (Func<SystemEntryData, int>)(func2));
						return;
					}
					IL_00b7:
					func2 = func4;
					func = func3;
					obj = obj2;
					systemEntryComponent = systemEntryComponent2;
					num = 0;
					break;
					IL_0097:
					obj4 = obj3;
					systemEntryComponent5 = systemEntryComponent3;
					num = 1;
					break;
				}
			}
		}

		private static SystemEntryData GetSystemEntryFromServer(PlayerSystemStatusInfoMsg info)
		{
			return new SystemEntryData
			{
				ID = (ESystemType)((PlayerSystemStatusInfoMsg)(info)).SysId,
				Status = (ESystemEntryStatus)((PlayerSystemStatusInfoMsg)(info)).Status
			};
		}

		public static SystemEntryData GetSystemEntry(this SystemEntryComponent self, ESystemType systemType)
		{
			int num = 2;
			Dictionary<int, SystemEntryData> dictionary = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return null;
				case 1:
					return dictionary.GetValueOrDefault((int)systemType);
				}
				Dictionary<int, SystemEntryData> systemEntries = self.SystemEntries;
				if (systemEntries == null)
				{
					dictionary = systemEntries;
					num = 0;
				}
				else
				{
					dictionary = systemEntries;
					num = 1;
				}
			}
		}

		public static SystemEntryData GetSystemEntry(this SystemEntryComponent self, Func<SystemEntryData, bool> predicate = null)
		{
			int num = 0;
			SystemEntryData systemEntryData2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.SystemEntries == null)
					{
						return null;
					}
					break;
				case 1:
				{
					Dictionary<int, SystemEntryData>.Enumerator enumerator = self.SystemEntries.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0091:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 3:
									return systemEntryData2;
								case 2:
									if (!predicate(systemEntryData2))
									{
										goto IL_0091;
									}
									goto IL_007b;
								default:
									(_, systemEntryData2) = enumerator.Current;
									if (predicate != null)
									{
										num = 2;
										continue;
									}
									goto IL_007b;
								case 0:
									{
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										break;
									}
									IL_007b:
									num = 3;
									continue;
								}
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
				num = 1;
			}
		}

		public static ESystemEntryStatus GetSystemEntryStatus(this SystemEntryComponent self, ESystemType systemType)
		{
			int num = 2;
			SystemEntryData systemEntryData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (ESystemEntryStatus)ExprUtility.Multiply((-1691519837), (0));
				case 1:
					return systemEntryData.Status;
				}
				systemEntryData = ((SystemEntryComponent)(self)).GetSystemEntry((ESystemType)((int)systemType));
				num = ((systemEntryData == null) ? 0 : 1);
			}
		}

		public static SystemEntryComponent SystemEntryComp(this Entity self)
		{
			return ((Entity)(((Entity)(self)).ResidentDomainComp())).GetComponent<SystemEntryComponent>();
		}
	}
}
