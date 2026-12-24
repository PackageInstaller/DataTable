namespace VGame.Model
{
	public class CultivationCharacterData
	{
		private CultivationCharacterArrangeData _serverArrangeData;

		public cfg.ip_character.IPCharacterEnum IP;

		public int StoryCharacterID;

		public bool PendantUnlocked;

		public string Name;

		public bool IsLeader;

		public int Position;

		public cfg.Cultivation.EFormInTeam FormInTeam;

		public int LogicLevel;

		public int StarLevel;

		public int FavorLevel;

		public int Pressure;

		public int PressureMax;

		public int OverPressureTimes;

		public bool HasLocalEvent;

		public Dictionary<int, int> Attributes;

		public Dictionary<int, int> Specialities;

		public List<BattleCharacterData> BattleCharacters;

		public List<CultivationCharacterStatusData> Statuses;

		public Dictionary<(cfg.Cultivation.ECharacterScheduleType, int), CultivationCharacterScheduleLockData> ScheduleLocks;

		public CultivationCharacterArrangeData ArrangeData;

		public Dictionary<int, int> ServerScheduleIDs;

		public bool IsScheduleConfirmed;

		public int RelationToPlayer;

		public Dictionary<int, CultivationCharacterRelationData> RelationToCharacters;

		public int DormNumericSkillID;

		public void CacheServerRecord()
		{
			int num = 0;
			Dictionary<int, int> schedules = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					_serverArrangeData = new CultivationCharacterArrangeData
					{
						Schedules = new Dictionary<int, int>(),
						IsLiveHost = ArrangeData.IsLiveHost
					};
					schedules = ArrangeData.Schedules;
					if (schedules == null)
					{
						return;
					}
					num = 2;
					break;
				default:
					_serverArrangeData = null;
					if (ArrangeData == null)
					{
						return;
					}
					num = 1;
					break;
				case 2:
				{
					Dictionary<int, int>.Enumerator enumerator = schedules.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 0;
									continue;
								}
								break;
							}
							var (key, value) = enumerator.Current;
							_serverArrangeData.Schedules.Add(key, value);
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

		public bool IsSameAsServer()
		{
			int num = 8;
			int num4 = default;
			int value = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (_serverArrangeData.Schedules != null)
					{
						num = 0;
						break;
					}
					goto IL_0191;
				case 7:
					return (byte)(1) != 0;
				case 4:
					if (ArrangeData == null)
					{
						num = 7;
						break;
					}
					goto IL_014b;
				case 3:
					if (ArrangeData.Schedules == null)
					{
						num = 10;
						break;
					}
					goto IL_0185;
				case 14:
					if (ArrangeData != null)
					{
						num = 15;
						break;
					}
					goto IL_0090;
				case 0:
					if (ArrangeData.Schedules != null)
					{
						num = 5;
						break;
					}
					goto IL_0191;
				case 2:
					return (byte)(0) != 0;
				case 15:
					num = ((_serverArrangeData.IsLiveHost != ArrangeData.IsLiveHost) ? 12 : 13);
					break;
				case 10:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 12:
					return (byte)(0) != 0;
				default:
					if (_serverArrangeData == null)
					{
						num = 4;
						break;
					}
					goto IL_014b;
				case 13:
					if (_serverArrangeData.Schedules == null)
					{
						num = 3;
						break;
					}
					goto IL_0185;
				case 5:
					num = ((_serverArrangeData.Schedules.Count != ArrangeData.Schedules.Count) ? 2 : 16);
					break;
				case 1:
					return (byte)(0) != 0;
				case 9:
					if (_serverArrangeData != null)
					{
						num = 14;
						break;
					}
					goto IL_0090;
				case 11:
					return (byte)(0) != 0;
				case 16:
					{
						Dictionary<int, int>.Enumerator enumerator = ArrangeData.Schedules.GetEnumerator();
						try
						{
							while (true)
							{
								IL_02b2:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 4:
										break;
									case 2:
										return (byte)(0) != 0;
									case 0:
										return (byte)(0) != 0;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										goto end_IL_0242;
									default:
									{
										int key;
										(key, num4) = enumerator.Current;
										num = (_serverArrangeData.Schedules.TryGetValue(key, out value) ? 4 : 2);
										continue;
									}
									}
									if (value != num4)
									{
										num = 0;
										continue;
									}
									goto IL_02b2;
									continue;
									end_IL_0242:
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
							_ => (byte)(1) != 0, 
						};
					}
					IL_0090:
					num = 11;
					break;
					IL_0185:
					num = 6;
					break;
					IL_0191:
					num = 1;
					break;
					IL_014b:
					num = 9;
					break;
				}
			}
		}
	}
}
