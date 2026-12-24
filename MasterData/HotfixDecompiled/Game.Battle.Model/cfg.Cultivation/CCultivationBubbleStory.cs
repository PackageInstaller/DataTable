namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCultivationBubbleStory : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("ScheduleID")]
		[LubanName("ScheduleID")]
		private int __ScheduleID;

		[fsSerializeAs("ScheduleIDList")]
		[LubanName("ScheduleIDList")]
		private List<int> __ScheduleIDList;

		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private EScheduleStageType __Type;

		[fsSerializeAs("BubbleStoryList")]
		[LubanName("BubbleStoryList")]
		private List<BubbleStory> __BubbleStoryList;

		public const int __ID__ = -332555010;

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

		public int ScheduleID
		{
			get
			{
				return __ScheduleID;
			}
			set
			{
				__ScheduleID = value;
			}
		}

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

		public EScheduleStageType Type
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

		public List<BubbleStory> BubbleStoryList
		{
			get
			{
				return __BubbleStoryList;
			}
			set
			{
				__BubbleStoryList = value;
			}
		}

		public CCultivationBubbleStory(ByteBuf _buf)
		{
			int num = 5;
			int num3 = default;
			int num2 = default;
			int num5 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (num3 >= num2)
					{
						return;
					}
					num = 0;
					break;
				case 0:
				{
					BubbleStory item2 = cfg.Cultivation.BubbleStory.DeserializeBubbleStory((ByteBuf)(_buf));
					((cfg.Cultivation.CCultivationBubbleStory)(this)).BubbleStoryList.Add(item2);
					num3 += 1;
					goto IL_00e8;
				}
				default:
					base..ctor();
					((cfg.Cultivation.CCultivationBubbleStory)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationBubbleStory)(this)).ScheduleID = (((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationBubbleStory)(this)).ScheduleIDList = (List<int>)(new List<int>(num5));
					num4 = 0;
					goto IL_0035;
				case 3:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Cultivation.CCultivationBubbleStory)(this)).ScheduleIDList.Add(item);
					num4 += 1;
					goto IL_0035;
				}
				case 2:
					num = ((num4 >= num5) ? 1 : 3);
					break;
				case 1:
					{
						((cfg.Cultivation.CCultivationBubbleStory)(this)).Type = (cfg.Cultivation.EScheduleStageType)(((ByteBuf)(_buf)).ReadInt());
						num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
						((cfg.Cultivation.CCultivationBubbleStory)(this)).BubbleStoryList = (List<cfg.Cultivation.BubbleStory>)(new List<BubbleStory>(num2));
						num3 = 0;
						goto IL_00e8;
					}
					IL_00e8:
					num = 4;
					break;
					IL_0035:
					num = 2;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
			int num5 = default;
			int num2 = default;
			int num4 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((cfg.Cultivation.CCultivationBubbleStory)(this)).Type = (cfg.Cultivation.EScheduleStageType)(((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationBubbleStory)(this)).BubbleStoryList = (List<cfg.Cultivation.BubbleStory>)(new List<BubbleStory>(num5));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0191;
				case 0:
					if (num2 >= num5)
					{
						return;
					}
					num = 5;
					break;
				default:
					((cfg.Cultivation.CCultivationBubbleStory)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationBubbleStory)(this)).ScheduleID = (((ByteBuf)(_buf)).ReadInt());
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationBubbleStory)(this)).ScheduleIDList = (List<int>)(new List<int>(num4));
					num3 = 0;
					goto IL_0093;
				case 4:
					num = ((num3 < num4) ? 3 : 1);
					break;
				case 3:
				{
					int item2 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Cultivation.CCultivationBubbleStory)(this)).ScheduleIDList.Add(item2);
					num3 += 1;
					goto IL_0093;
				}
				case 5:
					{
						BubbleStory item = cfg.Cultivation.BubbleStory.DeserializeBubbleStory((ByteBuf)(_buf));
						((cfg.Cultivation.CCultivationBubbleStory)(this)).BubbleStoryList.Add(item);
						num2 = ExprUtility.Add((num2), (1));
						goto IL_0191;
					}
					IL_0191:
					num = 0;
					break;
					IL_0093:
					num = 4;
					break;
				}
			}
		}

		public static CCultivationBubbleStory DeserializeCCultivationBubbleStory(ByteBuf _buf)
		{
			return new CCultivationBubbleStory(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((1662339441), (-1994894451));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<BubbleStory>.Enumerator enumerator = ((cfg.Cultivation.CCultivationBubbleStory)(this)).BubbleStoryList.GetEnumerator();
				try
				{
					BubbleStory bubbleStory = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							default:
							{
								BubbleStory current = enumerator.Current;
								if (current == null)
								{
									bubbleStory = current;
									num = 1;
								}
								else
								{
									bubbleStory = current;
									num = 3;
								}
								continue;
							}
							case 3:
								((cfg.Cultivation.BubbleStory)(bubbleStory)).Resolve((Dictionary<string, object>)(_tables));
								break;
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

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<BubbleStory>.Enumerator enumerator = ((cfg.Cultivation.CCultivationBubbleStory)(this)).BubbleStoryList.GetEnumerator();
				try
				{
					BubbleStory bubbleStory = default;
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
							default:
							{
								BubbleStory current = enumerator.Current;
								if (current == null)
								{
									bubbleStory = current;
									num = 2;
								}
								else
								{
									bubbleStory = current;
									num = 3;
								}
								continue;
							}
							case 2:
								break;
							case 3:
								((cfg.Cultivation.BubbleStory)(bubbleStory)).TranslateText((Func<string, string, string>)(translator));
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

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Multiply((-1698596379), (-1555418321))];
			array[0] = "{ ID:";
			array[1] = ((cfg.Cultivation.CCultivationBubbleStory)(this)).ID.ToString();
			array[2] = ",ScheduleID:";
			array[3] = ((cfg.Cultivation.CCultivationBubbleStory)(this)).ScheduleID.ToString();
			array[4] = ",ScheduleIDList:";
			array[5] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.Cultivation.CCultivationBubbleStory)(this)).ScheduleIDList));
			array[6] = ",Type:";
			array[7] = ((cfg.Cultivation.CCultivationBubbleStory)(this)).Type.ToString();
			array[8] = ",BubbleStoryList:";
			array[9] = StringUtil.CollectionToString((IEnumerable<cfg.Cultivation.BubbleStory>)(((cfg.Cultivation.CCultivationBubbleStory)(this)).BubbleStoryList));
			array[10] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
