namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CInquiryStory : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("ScriptID")]
		[LubanName("ScriptID")]
		private int __ScriptID;

		[fsSerializeAs("StoryTextID")]
		[LubanName("StoryTextID")]
		private int __StoryTextID;

		[fsSerializeAs("UnlockTaskID")]
		[LubanName("UnlockTaskID")]
		private int __UnlockTaskID;

		[fsSerializeAs("InquiryTaskTextID")]
		[LubanName("InquiryTaskTextID")]
		private int __InquiryTaskTextID;

		[fsSerializeAs("PreStoryID")]
		[LubanName("PreStoryID")]
		private int __PreStoryID;

		[fsSerializeAs("InquiryRewardList")]
		[LubanName("InquiryRewardList")]
		private List<InquiryRewardBase> __InquiryRewardList;

		[fsSerializeAs("TimeLimit")]
		[LubanName("TimeLimit")]
		private int __TimeLimit;

		[fsSerializeAs("StartScheduleID")]
		[LubanName("StartScheduleID")]
		private int __StartScheduleID;

		[fsSerializeAs("EndScheduleID")]
		[LubanName("EndScheduleID")]
		private int __EndScheduleID;

		public const int __ID__ = 955866225;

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

		public int StoryTextID
		{
			get
			{
				return __StoryTextID;
			}
			set
			{
				__StoryTextID = value;
			}
		}

		public Text StoryTextID_Ref { get; private set; }

		public int UnlockTaskID
		{
			get
			{
				return __UnlockTaskID;
			}
			set
			{
				__UnlockTaskID = value;
			}
		}

		public int InquiryTaskTextID
		{
			get
			{
				return __InquiryTaskTextID;
			}
			set
			{
				__InquiryTaskTextID = value;
			}
		}

		public Text InquiryTaskTextID_Ref { get; private set; }

		public int PreStoryID
		{
			get
			{
				return __PreStoryID;
			}
			set
			{
				__PreStoryID = value;
			}
		}

		public List<InquiryRewardBase> InquiryRewardList
		{
			get
			{
				return __InquiryRewardList;
			}
			set
			{
				__InquiryRewardList = value;
			}
		}

		public int TimeLimit
		{
			get
			{
				return __TimeLimit;
			}
			set
			{
				__TimeLimit = value;
			}
		}

		public int StartScheduleID
		{
			get
			{
				return __StartScheduleID;
			}
			set
			{
				__StartScheduleID = value;
			}
		}

		public CCultivationSchedule StartScheduleID_Ref { get; private set; }

		public int EndScheduleID
		{
			get
			{
				return __EndScheduleID;
			}
			set
			{
				__EndScheduleID = value;
			}
		}

		public CCultivationSchedule EndScheduleID_Ref { get; private set; }

		public CInquiryStory(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					((cfg.Cultivation.CInquiryStory)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CInquiryStory)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CInquiryStory)(this)).StoryTextID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CInquiryStory)(this)).UnlockTaskID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CInquiryStory)(this)).InquiryTaskTextID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CInquiryStory)(this)).PreStoryID = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CInquiryStory)(this)).InquiryRewardList = (List<cfg.Cultivation.InquiryRewardBase>)(new List<InquiryRewardBase>(num3));
					num2 = 0;
					goto IL_00ee;
				case 3:
					num = ((num2 >= num3) ? 1 : 2);
					break;
				case 2:
				{
					InquiryRewardBase item = cfg.Cultivation.InquiryRewardBase.DeserializeInquiryRewardBase((ByteBuf)(_buf));
					((cfg.Cultivation.CInquiryStory)(this)).InquiryRewardList.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00ee;
				}
				case 1:
					{
						((cfg.Cultivation.CInquiryStory)(this)).TimeLimit = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Cultivation.CInquiryStory)(this)).StartScheduleID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Cultivation.CInquiryStory)(this)).EndScheduleID = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_00ee:
					num = 3;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((cfg.Cultivation.CInquiryStory)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CInquiryStory)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CInquiryStory)(this)).StoryTextID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CInquiryStory)(this)).UnlockTaskID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CInquiryStory)(this)).InquiryTaskTextID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CInquiryStory)(this)).PreStoryID = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CInquiryStory)(this)).InquiryRewardList = (List<cfg.Cultivation.InquiryRewardBase>)(new List<InquiryRewardBase>(num3));
					num2 = 0;
					goto IL_00ed;
				case 2:
				{
					InquiryRewardBase item = cfg.Cultivation.InquiryRewardBase.DeserializeInquiryRewardBase((ByteBuf)(_buf));
					((cfg.Cultivation.CInquiryStory)(this)).InquiryRewardList.Add(item);
					num2 += 1;
					goto IL_00ed;
				}
				case 3:
					num = ((num2 >= num3) ? 1 : 2);
					break;
				case 1:
					{
						((cfg.Cultivation.CInquiryStory)(this)).TimeLimit = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Cultivation.CInquiryStory)(this)).StartScheduleID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Cultivation.CInquiryStory)(this)).EndScheduleID = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_00ed:
					num = 3;
					break;
				}
			}
		}

		public static CInquiryStory DeserializeCInquiryStory(ByteBuf _buf)
		{
			return new CInquiryStory(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((1017353818), (73058859));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			}
			((cfg.Cultivation.CInquiryStory)(this)).StoryTextID_Ref = (Text)(((TbText)(_tables["common.TbText"] as TbText)).GetOrDefault((((cfg.Cultivation.CInquiryStory)(this)).StoryTextID)));
			((cfg.Cultivation.CInquiryStory)(this)).InquiryTaskTextID_Ref = (Text)(((TbText)(_tables["common.TbText"] as TbText)).GetOrDefault((((cfg.Cultivation.CInquiryStory)(this)).InquiryTaskTextID)));
			List<InquiryRewardBase>.Enumerator enumerator = ((cfg.Cultivation.CInquiryStory)(this)).InquiryRewardList.GetEnumerator();
			try
			{
				InquiryRewardBase inquiryRewardBase = default;
				while (true)
				{
					IL_00de:
					int num = 2;
					while (true)
					{
						switch (num)
						{
						case 2:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0093;
							}
							num = 1;
							continue;
						default:
						{
							InquiryRewardBase current = enumerator.Current;
							if (current == null)
							{
								inquiryRewardBase = current;
								num = 3;
							}
							else
							{
								inquiryRewardBase = current;
								num = 0;
							}
							continue;
						}
						case 0:
							((cfg.Cultivation.InquiryRewardBase)(inquiryRewardBase)).Resolve((Dictionary<string, object>)(_tables));
							break;
						case 3:
							break;
						}
						goto IL_00de;
						continue;
						end_IL_0093:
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
			((cfg.Cultivation.CInquiryStory)(this)).StartScheduleID_Ref = (cfg.Cultivation.CCultivationSchedule)(((cfg.Cultivation.TbCultivationSchedule)(_tables["Cultivation.TbCultivationSchedule"] as TbCultivationSchedule)).GetOrDefault((((cfg.Cultivation.CInquiryStory)(this)).StartScheduleID)));
			((cfg.Cultivation.CInquiryStory)(this)).EndScheduleID_Ref = (cfg.Cultivation.CCultivationSchedule)(((cfg.Cultivation.TbCultivationSchedule)(_tables["Cultivation.TbCultivationSchedule"] as TbCultivationSchedule)).GetOrDefault((((cfg.Cultivation.CInquiryStory)(this)).EndScheduleID)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<InquiryRewardBase>.Enumerator enumerator = ((cfg.Cultivation.CInquiryStory)(this)).InquiryRewardList.GetEnumerator();
				try
				{
					InquiryRewardBase inquiryRewardBase = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return;
							default:
							{
								InquiryRewardBase current = enumerator.Current;
								if (current == null)
								{
									inquiryRewardBase = current;
									num = 3;
								}
								else
								{
									inquiryRewardBase = current;
									num = 1;
								}
								continue;
							}
							case 3:
								break;
							case 1:
								((cfg.Cultivation.InquiryRewardBase)(inquiryRewardBase)).TranslateText((Func<string, string, string>)(translator));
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
			string[] array = new string[ExprUtility.Add((-225272162), (225272183))];
			array[0] = "{ ID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.Cultivation.CInquiryStory)(this)).ID.ToString();
			array[2] = ",ScriptID:";
			array[3] = ((cfg.Cultivation.CInquiryStory)(this)).ScriptID.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",StoryTextID:";
			array[5] = ((cfg.Cultivation.CInquiryStory)(this)).StoryTextID.ToString();
			array[6] = ",UnlockTaskID:";
			array[7] = ((cfg.Cultivation.CInquiryStory)(this)).UnlockTaskID.ToString();
			array[8] = ",InquiryTaskTextID:";
			array[9] = ((cfg.Cultivation.CInquiryStory)(this)).InquiryTaskTextID.ToString();
			array[10] = ",PreStoryID:";
			array[11] = ((cfg.Cultivation.CInquiryStory)(this)).PreStoryID.ToString();
			array[12] = ",InquiryRewardList:";
			array[13] = StringUtil.CollectionToString((IEnumerable<cfg.Cultivation.InquiryRewardBase>)(((cfg.Cultivation.CInquiryStory)(this)).InquiryRewardList));
			array[14] = ",TimeLimit:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = ((cfg.Cultivation.CInquiryStory)(this)).TimeLimit.ToString();
			array[16] = ",StartScheduleID:";
			array[17] = ((cfg.Cultivation.CInquiryStory)(this)).StartScheduleID.ToString();
			array[18] = ",EndScheduleID:";
			array[19] = ((cfg.Cultivation.CInquiryStory)(this)).EndScheduleID.ToString();
			array[ExprUtility.Multiply((-875938825), (1760768908))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
