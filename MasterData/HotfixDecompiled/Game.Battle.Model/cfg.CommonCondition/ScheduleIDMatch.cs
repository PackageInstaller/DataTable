namespace cfg.CommonCondition
{
	[Serializable]
	[Name("限定日程ID", 0)]
	public sealed class ScheduleIDMatch : CultivationStatusConditionBase
	{
		[fsSerializeAs("ScheduleIDList")]
		[LubanName("ScheduleIDList")]
		private List<int> __ScheduleIDList;

		[fsSerializeAs("IsBlackList")]
		[LubanName("IsBlackList")]
		private int __IsBlackList;

		public const int __ID__ = 177080373;

		public List<int> ScheduleIDList
		{
			get
			{
				return __ScheduleIDList;
			}
			set
			{
				__ScheduleIDList = value;
			}
		}

		public List<cfg.Cultivation.CCultivationSchedule> ScheduleIDList_Ref { get; private set; }

		public int IsBlackList
		{
			get
			{
				return __IsBlackList;
			}
			set
			{
				__IsBlackList = value;
			}
		}

		public ScheduleIDMatch(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor(_buf);
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonCondition.ScheduleIDMatch)(this)).ScheduleIDList = (List<int>)(new List<int>(num3));
					num2 = 0;
					goto IL_001e;
				case 2:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonCondition.ScheduleIDMatch)(this)).ScheduleIDList.Add(item);
					num2 += 1;
					goto IL_001e;
				}
				case 3:
					num = ((num2 >= num3) ? 1 : 2);
					break;
				case 1:
					{
						((cfg.CommonCondition.ScheduleIDMatch)(this)).IsBlackList = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_001e:
					num = 3;
					break;
				}
			}
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonCondition.ScheduleIDMatch)(this)).ScheduleIDList.Add(item);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0036;
				}
				case 3:
					num = ((num3 < num2) ? 2 : 1);
					break;
				default:
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonCondition.ScheduleIDMatch)(this)).ScheduleIDList = (List<int>)(new List<int>(num2));
					num3 = 0;
					goto IL_0036;
				case 1:
					{
						((cfg.CommonCondition.ScheduleIDMatch)(this)).IsBlackList = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0036:
					num = 3;
					break;
				}
			}
		}

		public static ScheduleIDMatch DeserializeScheduleIDMatch(ByteBuf _buf)
		{
			return new ScheduleIDMatch(_buf);
		}

		public override int GetTypeId()
		{
			return 177080373;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				((cfg.CommonCondition.CultivationStatusConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
				cfg.Cultivation.TbCultivationSchedule tbCultivationSchedule = (cfg.Cultivation.TbCultivationSchedule)_tables["Cultivation.TbCultivationSchedule"];
				((cfg.CommonCondition.ScheduleIDMatch)(this)).ScheduleIDList_Ref = (List<cfg.Cultivation.CCultivationSchedule>)(new List<cfg.Cultivation.CCultivationSchedule>());
				List<int>.Enumerator enumerator = ((cfg.CommonCondition.ScheduleIDMatch)(this)).ScheduleIDList.GetEnumerator();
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
						int current = enumerator.Current;
						((cfg.CommonCondition.ScheduleIDMatch)(this)).ScheduleIDList_Ref.Add(((cfg.Cultivation.TbCultivationSchedule)(tbCultivationSchedule)).GetOrDefault((current)));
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

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ ScheduleIDList:";
			array[1] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.CommonCondition.ScheduleIDMatch)(this)).ScheduleIDList));
			array[2] = ",IsBlackList:";
			array[3] = ((cfg.CommonCondition.ScheduleIDMatch)(this)).IsBlackList.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
