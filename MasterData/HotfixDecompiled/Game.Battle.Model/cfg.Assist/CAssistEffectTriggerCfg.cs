namespace cfg.Assist
{
	[Serializable]
	public sealed class CAssistEffectTriggerCfg : BeanBase
	{
		[fsSerializeAs("MaxTriggerCount")]
		[LubanName("MaxTriggerCount")]
		private int __MaxTriggerCount;

		[fsSerializeAs("WeekTriggerCount")]
		[LubanName("WeekTriggerCount")]
		private int __WeekTriggerCount;

		[fsSerializeAs("Ratio")]
		[LubanName("Ratio")]
		private int __Ratio;

		[fsSerializeAs("SkipScheduleList")]
		[LubanName("SkipScheduleList")]
		private List<int> __SkipScheduleList;

		public const int __ID__ = -677332924;

		public int MaxTriggerCount
		{
			get
			{
				return __MaxTriggerCount;
			}
			set
			{
				__MaxTriggerCount = value;
			}
		}

		public int WeekTriggerCount
		{
			get
			{
				return __WeekTriggerCount;
			}
			set
			{
				__WeekTriggerCount = value;
			}
		}

		public int Ratio
		{
			get
			{
				return __Ratio;
			}
			set
			{
				__Ratio = value;
			}
		}

		public List<int> SkipScheduleList
		{
			get
			{
				return __SkipScheduleList;
			}
			set
			{
				__SkipScheduleList = value;
			}
		}

		public List<cfg.Cultivation.CCultivationSchedule> SkipScheduleList_Ref { get; private set; }

		public CAssistEffectTriggerCfg(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1737_default;
			__obf_state_1737_2:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Assist.CAssistEffectTriggerCfg)(this)).SkipScheduleList.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00f0;
				}
			__obf_state_1737_default:
				base..ctor();
				((cfg.Assist.CAssistEffectTriggerCfg)(this)).MaxTriggerCount = (((ByteBuf)(_buf)).ReadInt());
				((cfg.Assist.CAssistEffectTriggerCfg)(this)).WeekTriggerCount = (((ByteBuf)(_buf)).ReadInt());
				((cfg.Assist.CAssistEffectTriggerCfg)(this)).Ratio = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.Assist.CAssistEffectTriggerCfg)(this)).SkipScheduleList = (List<int>)(new List<int>(num3));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00f0;
			__obf_state_1737_1:
				{
					if (num2 >= num3)
					{
						return;
					}
					goto __obf_state_1737_2;
				}
			IL_00f0:
				goto __obf_state_1737_1;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 >= num3)
					{
						return;
					}
					num = 2;
					continue;
				default:
					((cfg.Assist.CAssistEffectTriggerCfg)(this)).MaxTriggerCount = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Assist.CAssistEffectTriggerCfg)(this)).WeekTriggerCount = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Assist.CAssistEffectTriggerCfg)(this)).Ratio = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Assist.CAssistEffectTriggerCfg)(this)).SkipScheduleList = (List<int>)(new List<int>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 2:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Assist.CAssistEffectTriggerCfg)(this)).SkipScheduleList.Add(item);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				}
				}
				num = 1;
			}
		}

		public static CAssistEffectTriggerCfg DeserializeCAssistEffectTriggerCfg(ByteBuf _buf)
		{
			return new CAssistEffectTriggerCfg(_buf);
		}

		public override int GetTypeId()
		{
			return -677332924;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				cfg.Cultivation.TbCultivationSchedule tbCultivationSchedule = (cfg.Cultivation.TbCultivationSchedule)_tables["Cultivation.TbCultivationSchedule"];
				((cfg.Assist.CAssistEffectTriggerCfg)(this)).SkipScheduleList_Ref = (List<cfg.Cultivation.CCultivationSchedule>)(new List<cfg.Cultivation.CCultivationSchedule>());
				List<int>.Enumerator enumerator = ((cfg.Assist.CAssistEffectTriggerCfg)(this)).SkipScheduleList.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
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
						int current = enumerator.Current;
						((cfg.Assist.CAssistEffectTriggerCfg)(this)).SkipScheduleList_Ref.Add(((cfg.Cultivation.TbCultivationSchedule)(tbCultivationSchedule)).GetOrDefault((current)));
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
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = "{ MaxTriggerCount:";
			array[1] = ((cfg.Assist.CAssistEffectTriggerCfg)(this)).MaxTriggerCount.ToString();
			array[2] = ",WeekTriggerCount:";
			array[3] = ((cfg.Assist.CAssistEffectTriggerCfg)(this)).WeekTriggerCount.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Ratio:";
			array[5] = ((cfg.Assist.CAssistEffectTriggerCfg)(this)).Ratio.ToString();
			array[6] = ",SkipScheduleList:";
			array[7] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.Assist.CAssistEffectTriggerCfg)(this)).SkipScheduleList));
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
