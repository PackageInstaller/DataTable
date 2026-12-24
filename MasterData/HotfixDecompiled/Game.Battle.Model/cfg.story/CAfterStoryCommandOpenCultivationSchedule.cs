namespace cfg.story
{
	[Serializable]
	[Name("打开指定角色日程界面", 0)]
	public sealed class CAfterStoryCommandOpenCultivationSchedule : AfterStoryCommandBase
	{
		[fsSerializeAs("PositionID")]
		[LubanName("PositionID")]
		private int __PositionID;

		[fsSerializeAs("Param2")]
		[LubanName("Param2")]
		private int __Param2;

		[fsSerializeAs("Param3")]
		[LubanName("Param3")]
		private int __Param3;

		public const int __ID__ = -1643889677;

		public int PositionID
		{
			get
			{
				return __PositionID;
			}
			set
			{
				__PositionID = value;
			}
		}

		public int Param2
		{
			get
			{
				return __Param2;
			}
			set
			{
				__Param2 = value;
			}
		}

		public int Param3
		{
			get
			{
				return __Param3;
			}
			set
			{
				__Param3 = value;
			}
		}

		public CAfterStoryCommandOpenCultivationSchedule(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.story.CAfterStoryCommandOpenCultivationSchedule)(this)).PositionID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.story.CAfterStoryCommandOpenCultivationSchedule)(this)).Param2 = (((ByteBuf)(_buf)).ReadInt());
			((cfg.story.CAfterStoryCommandOpenCultivationSchedule)(this)).Param3 = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.story.CAfterStoryCommandOpenCultivationSchedule)(this)).PositionID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.story.CAfterStoryCommandOpenCultivationSchedule)(this)).Param2 = (((ByteBuf)(_buf)).ReadInt());
			((cfg.story.CAfterStoryCommandOpenCultivationSchedule)(this)).Param3 = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CAfterStoryCommandOpenCultivationSchedule DeserializeCAfterStoryCommandOpenCultivationSchedule(ByteBuf _buf)
		{
			return new CAfterStoryCommandOpenCultivationSchedule(_buf);
		}

		public override int GetTypeId()
		{
			return -1643889677;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.story.AfterStoryCommandBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.story.AfterStoryCommandBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ PositionID:";
			array[1] = ((cfg.story.CAfterStoryCommandOpenCultivationSchedule)(this)).PositionID.ToString();
			array[2] = ",Param2:";
			array[3] = ((cfg.story.CAfterStoryCommandOpenCultivationSchedule)(this)).Param2.ToString();
			array[4] = ",Param3:";
			array[5] = ((cfg.story.CAfterStoryCommandOpenCultivationSchedule)(this)).Param3.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
