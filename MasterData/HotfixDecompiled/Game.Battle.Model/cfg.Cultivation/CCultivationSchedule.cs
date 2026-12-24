namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCultivationSchedule : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("ScriptID")]
		[LubanName("ScriptID")]
		private int __ScriptID;

		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private EScheduleType __Type;

		[fsSerializeAs("Name")]
		[LubanName("Name")]
		private int __Name;

		[fsSerializeAs("BattleAreaName")]
		[LubanName("BattleAreaName")]
		private int __BattleAreaName;

		[fsSerializeAs("VictoryTextID")]
		[LubanName("VictoryTextID")]
		private int __VictoryTextID;

		[fsSerializeAs("FailureTextID")]
		[LubanName("FailureTextID")]
		private int __FailureTextID;

		[fsSerializeAs("StandbyList")]
		[LubanName("StandbyList")]
		private List<ScheduleStandby> __StandbyList;

		[fsSerializeAs("CalendarDate")]
		[LubanName("CalendarDate")]
		private int __CalendarDate;

		[fsSerializeAs("CalendarBattleName")]
		[LubanName("CalendarBattleName")]
		private int __CalendarBattleName;

		[fsSerializeAs("NightHealingFinishType")]
		[LubanName("NightHealingFinishType")]
		private ENightHealingFinishType __NightHealingFinishType;

		public const int __ID__ = 2139739522;

		public int ID
		{
			get
			{
				return __ID;
			}
			set
			{
				__ID = value;
			}
		}

		public int ScriptID
		{
			get
			{
				return __ScriptID;
			}
			set
			{
				__ScriptID = value;
			}
		}

		public EScheduleType Type
		{
			get
			{
				return __Type;
			}
			set
			{
				__Type = value;
			}
		}

		public int Name
		{
			get
			{
				return __Name;
			}
			set
			{
				__Name = value;
			}
		}

		public int BattleAreaName
		{
			get
			{
				return __BattleAreaName;
			}
			set
			{
				__BattleAreaName = value;
			}
		}

		public int VictoryTextID
		{
			get
			{
				return __VictoryTextID;
			}
			set
			{
				__VictoryTextID = value;
			}
		}

		public Text VictoryTextID_Ref { get; private set; }

		public int FailureTextID
		{
			get
			{
				return __FailureTextID;
			}
			set
			{
				__FailureTextID = value;
			}
		}

		public Text FailureTextID_Ref { get; private set; }

		public List<ScheduleStandby> StandbyList
		{
			get
			{
				return __StandbyList;
			}
			set
			{
				__StandbyList = value;
			}
		}

		public int CalendarDate
		{
			get
			{
				return __CalendarDate;
			}
			set
			{
				__CalendarDate = value;
			}
		}

		public int CalendarBattleName
		{
			get
			{
				return __CalendarBattleName;
			}
			set
			{
				__CalendarBattleName = value;
			}
		}

		public ENightHealingFinishType NightHealingFinishType
		{
			get
			{
				return __NightHealingFinishType;
			}
			set
			{
				__NightHealingFinishType = value;
			}
		}

		public CCultivationSchedule(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					ScheduleStandby item = cfg.Cultivation.ScheduleStandby.DeserializeScheduleStandby((ByteBuf)(_buf));
					((cfg.Cultivation.CCultivationSchedule)(this)).StandbyList.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0157;
				}
				default:
					base..ctor();
					((cfg.Cultivation.CCultivationSchedule)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationSchedule)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationSchedule)(this)).Type = (cfg.Cultivation.EScheduleType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationSchedule)(this)).Name = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationSchedule)(this)).BattleAreaName = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationSchedule)(this)).VictoryTextID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationSchedule)(this)).FailureTextID = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationSchedule)(this)).StandbyList = (List<cfg.Cultivation.ScheduleStandby>)(new List<ScheduleStandby>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0157;
				case 2:
					num = ((num2 >= num3) ? 3 : 0);
					break;
				case 3:
					{
						((cfg.Cultivation.CCultivationSchedule)(this)).CalendarDate = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Cultivation.CCultivationSchedule)(this)).CalendarBattleName = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Cultivation.CCultivationSchedule)(this)).NightHealingFinishType = (cfg.Cultivation.ENightHealingFinishType)(((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0157:
					num = 2;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((cfg.Cultivation.CCultivationSchedule)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationSchedule)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationSchedule)(this)).Type = (cfg.Cultivation.EScheduleType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationSchedule)(this)).Name = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationSchedule)(this)).BattleAreaName = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationSchedule)(this)).VictoryTextID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationSchedule)(this)).FailureTextID = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationSchedule)(this)).StandbyList = (List<cfg.Cultivation.ScheduleStandby>)(new List<ScheduleStandby>(num3));
					num2 = 0;
					goto IL_013c;
				case 0:
				{
					ScheduleStandby item = cfg.Cultivation.ScheduleStandby.DeserializeScheduleStandby((ByteBuf)(_buf));
					((cfg.Cultivation.CCultivationSchedule)(this)).StandbyList.Add(item);
					num2 += 1;
					goto IL_013c;
				}
				case 1:
					num = ((num2 >= num3) ? 3 : 0);
					break;
				case 3:
					{
						((cfg.Cultivation.CCultivationSchedule)(this)).CalendarDate = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Cultivation.CCultivationSchedule)(this)).CalendarBattleName = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Cultivation.CCultivationSchedule)(this)).NightHealingFinishType = (cfg.Cultivation.ENightHealingFinishType)(((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_013c:
					num = 1;
					break;
				}
			}
		}

		public static CCultivationSchedule DeserializeCCultivationSchedule(ByteBuf _buf)
		{
			return new CCultivationSchedule(_buf);
		}

		public override int GetTypeId()
		{
			return 2139739522;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				((cfg.Cultivation.CCultivationSchedule)(this)).VictoryTextID_Ref = (Text)(((TbText)(_tables["common.TbText"] as TbText)).GetOrDefault((((cfg.Cultivation.CCultivationSchedule)(this)).VictoryTextID)));
				((cfg.Cultivation.CCultivationSchedule)(this)).FailureTextID_Ref = (Text)(((TbText)(_tables["common.TbText"] as TbText)).GetOrDefault((((cfg.Cultivation.CCultivationSchedule)(this)).FailureTextID)));
				List<ScheduleStandby>.Enumerator enumerator = ((cfg.Cultivation.CCultivationSchedule)(this)).StandbyList.GetEnumerator();
				try
				{
					ScheduleStandby scheduleStandby = default;
					while (true)
					{
						int num = 1;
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
							default:
							{
								ScheduleStandby current = enumerator.Current;
								if (current == null)
								{
									scheduleStandby = current;
									num = 2;
								}
								else
								{
									scheduleStandby = current;
									num = 3;
								}
								continue;
							}
							case 2:
								break;
							case 3:
								((cfg.Cultivation.ScheduleStandby)(scheduleStandby)).Resolve((Dictionary<string, object>)(_tables));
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
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<ScheduleStandby>.Enumerator enumerator = ((cfg.Cultivation.CCultivationSchedule)(this)).StandbyList.GetEnumerator();
				try
				{
					ScheduleStandby scheduleStandby = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 3:
								((cfg.Cultivation.ScheduleStandby)(scheduleStandby)).TranslateText((Func<string, string, string>)(translator));
								break;
							default:
							{
								ScheduleStandby current = enumerator.Current;
								if (current == null)
								{
									scheduleStandby = current;
									num = 1;
								}
								else
								{
									scheduleStandby = current;
									num = 3;
								}
								continue;
							}
							case 1:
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

		public override string ToString()
		{
			string[] array = new string[23];
			array[0] = "{ ID:";
			array[1] = ((cfg.Cultivation.CCultivationSchedule)(this)).ID.ToString();
			array[2] = ",ScriptID:";
			array[3] = ((cfg.Cultivation.CCultivationSchedule)(this)).ScriptID.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Type:";
			array[5] = ((cfg.Cultivation.CCultivationSchedule)(this)).Type.ToString();
			array[6] = ",Name:";
			array[7] = ((cfg.Cultivation.CCultivationSchedule)(this)).Name.ToString();
			array[8] = ",BattleAreaName:";
			array[9] = ((cfg.Cultivation.CCultivationSchedule)(this)).BattleAreaName.ToString();
			array[10] = ",VictoryTextID:";
			array[11] = ((cfg.Cultivation.CCultivationSchedule)(this)).VictoryTextID.ToString();
			array[12] = ",FailureTextID:";
			array[13] = ((cfg.Cultivation.CCultivationSchedule)(this)).FailureTextID.ToString();
			array[14] = ",StandbyList:";
			array[0x7FE0CA88 ^ 2145438343] = StringUtil.CollectionToString((IEnumerable<cfg.Cultivation.ScheduleStandby>)(((cfg.Cultivation.CCultivationSchedule)(this)).StandbyList));
			array[16] = ",CalendarDate:";
			array[17] = ((cfg.Cultivation.CCultivationSchedule)(this)).CalendarDate.ToString();
			array[18] = ",CalendarBattleName:";
			array[ExprUtility.Add((-603827156), (603827175))] = ((cfg.Cultivation.CCultivationSchedule)(this)).CalendarBattleName.ToString();
			array[20] = ",NightHealingFinishType:";
			array[ExprUtility.Add((-225272162), (225272183))] = ((cfg.Cultivation.CCultivationSchedule)(this)).NightHealingFinishType.ToString();
			array[22] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.Cultivation.CCultivationSchedule)(this)).Name.ToString();
		}
	}
}
