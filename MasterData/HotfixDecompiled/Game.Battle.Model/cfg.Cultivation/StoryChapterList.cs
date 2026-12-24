namespace cfg.Cultivation
{
	[Serializable]
	public sealed class StoryChapterList : BeanBase
	{
		[fsSerializeAs("LittleStoryID")]
		[LubanName("LittleStoryID")]
		private int __LittleStoryID;

		[fsSerializeAs("ChapterStoryID")]
		[LubanName("ChapterStoryID")]
		private int __ChapterStoryID;

		[fsSerializeAs("TimeLimit")]
		[LubanName("TimeLimit")]
		private int __TimeLimit;

		[fsSerializeAs("StartScheduleID")]
		[LubanName("StartScheduleID")]
		private int __StartScheduleID;

		[fsSerializeAs("EndScheduleID")]
		[LubanName("EndScheduleID")]
		private int __EndScheduleID;

		public const int __ID__ = 1789920598;

		public int LittleStoryID
		{
			get
			{
				return __LittleStoryID;
			}
			set
			{
				__LittleStoryID = value;
			}
		}

		public int ChapterStoryID
		{
			get
			{
				return __ChapterStoryID;
			}
			set
			{
				__ChapterStoryID = value;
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

		public StoryChapterList(ByteBuf _buf)
		{
			((cfg.Cultivation.StoryChapterList)(this)).LittleStoryID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.StoryChapterList)(this)).ChapterStoryID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.StoryChapterList)(this)).TimeLimit = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.StoryChapterList)(this)).StartScheduleID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.StoryChapterList)(this)).EndScheduleID = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Cultivation.StoryChapterList)(this)).LittleStoryID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.StoryChapterList)(this)).ChapterStoryID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.StoryChapterList)(this)).TimeLimit = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.StoryChapterList)(this)).StartScheduleID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.StoryChapterList)(this)).EndScheduleID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static StoryChapterList DeserializeStoryChapterList(ByteBuf _buf)
		{
			return new StoryChapterList(_buf);
		}

		public override int GetTypeId()
		{
			return 0x43CB69 ^ 1794362943;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Cultivation.StoryChapterList)(this)).StartScheduleID_Ref = (cfg.Cultivation.CCultivationSchedule)(((cfg.Cultivation.TbCultivationSchedule)(_tables["Cultivation.TbCultivationSchedule"] as TbCultivationSchedule)).GetOrDefault((((cfg.Cultivation.StoryChapterList)(this)).StartScheduleID)));
			((cfg.Cultivation.StoryChapterList)(this)).EndScheduleID_Ref = (cfg.Cultivation.CCultivationSchedule)(((cfg.Cultivation.TbCultivationSchedule)(_tables["Cultivation.TbCultivationSchedule"] as TbCultivationSchedule)).GetOrDefault((((cfg.Cultivation.StoryChapterList)(this)).EndScheduleID)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[11];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ LittleStoryID:";
			array[1] = ((cfg.Cultivation.StoryChapterList)(this)).LittleStoryID.ToString();
			array[2] = ",ChapterStoryID:";
			array[3] = ((cfg.Cultivation.StoryChapterList)(this)).ChapterStoryID.ToString();
			array[4] = ",TimeLimit:";
			array[5] = ((cfg.Cultivation.StoryChapterList)(this)).TimeLimit.ToString();
			array[6] = ",StartScheduleID:";
			array[7] = ((cfg.Cultivation.StoryChapterList)(this)).StartScheduleID.ToString();
			array[8] = ",EndScheduleID:";
			array[9] = ((cfg.Cultivation.StoryChapterList)(this)).EndScheduleID.ToString();
			array[10] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
