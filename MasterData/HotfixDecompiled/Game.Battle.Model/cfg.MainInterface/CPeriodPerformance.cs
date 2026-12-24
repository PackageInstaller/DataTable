namespace cfg.MainInterface
{
	[Serializable]
	[Name("", 0)]
	public sealed class CPeriodPerformance : BeanBase
	{
		[fsSerializeAs("moment")]
		[LubanName("moment")]
		private cfg.Cultivation.EScheduleMomentType __moment;

		[fsSerializeAs("perform_ids")]
		[LubanName("perform_ids")]
		private List<int> __perform_ids;

		public const int __ID__ = -260916486;

		public cfg.Cultivation.EScheduleMomentType Moment
		{
			get
			{
				return __moment;
			}
			set
			{
				__moment = value;
			}
		}

		public List<int> PerformIds
		{
			get
			{
				return __perform_ids;
			}
			set
			{
				__perform_ids = value;
			}
		}

		public List<CPerformance> PerformIds_Ref { get; private set; }

		public CPeriodPerformance(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 >= num3)
					{
						return;
					}
					num = 1;
					continue;
				default:
					base..ctor();
					((CPeriodPerformance)(this)).Moment = (cfg.Cultivation.EScheduleMomentType)(((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPeriodPerformance)(this)).PerformIds = (List<int>)(new List<int>(num3));
					num2 = 0;
					break;
				case 1:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((CPeriodPerformance)(this)).PerformIds.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					break;
				}
				}
				num = 2;
			}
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
					((CPeriodPerformance)(this)).Moment = (cfg.Cultivation.EScheduleMomentType)(((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPeriodPerformance)(this)).PerformIds = (List<int>)(new List<int>(num3));
					num2 = 0;
					break;
				case 2:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((CPeriodPerformance)(this)).PerformIds.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				}
				num = 1;
			}
		}

		public static CPeriodPerformance DeserializeCPeriodPerformance(ByteBuf _buf)
		{
			return new CPeriodPerformance(_buf);
		}

		public override int GetTypeId()
		{
			return -260916486;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				TbPerformance tbPerformance = (TbPerformance)_tables["MainInterface.TbPerformance"];
				((CPeriodPerformance)(this)).PerformIds_Ref = (List<CPerformance>)(new List<CPerformance>());
				List<int>.Enumerator enumerator = ((CPeriodPerformance)(this)).PerformIds.GetEnumerator();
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
						((CPeriodPerformance)(this)).PerformIds_Ref.Add(((TbPerformance)(tbPerformance)).GetOrDefault((current)));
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
			string[] array = new string[5];
			array[0] = "{ Moment:";
			array[1] = ((CPeriodPerformance)(this)).Moment.ToString();
			array[2] = ",PerformIds:";
			array[3] = StringUtil.CollectionToString((IEnumerable<int>)(((CPeriodPerformance)(this)).PerformIds));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
