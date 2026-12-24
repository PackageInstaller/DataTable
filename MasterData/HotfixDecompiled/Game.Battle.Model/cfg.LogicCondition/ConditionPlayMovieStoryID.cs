namespace cfg.LogicCondition
{
	[Serializable]
	[Name("判断跨本历史记录是否完成过指定story", 0)]
	public sealed class ConditionPlayMovieStoryID : ConditionBase
	{
		[fsSerializeAs("StoryID")]
		[LubanName("StoryID")]
		private int __StoryID;

		[fsSerializeAs("MustComplete")]
		[LubanName("MustComplete")]
		private bool __MustComplete;

		public const int __ID__ = -1353525058;

		public int StoryID
		{
			get
			{
				return __StoryID;
			}
			set
			{
				__StoryID = value;
			}
		}

		public bool MustComplete
		{
			get
			{
				return __MustComplete;
			}
			set
			{
				__MustComplete = value;
			}
		}

		public ConditionPlayMovieStoryID(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionPlayMovieStoryID)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionPlayMovieStoryID)(this)).MustComplete = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionPlayMovieStoryID)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionPlayMovieStoryID)(this)).MustComplete = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public static ConditionPlayMovieStoryID DeserializeConditionPlayMovieStoryID(ByteBuf _buf)
		{
			return new ConditionPlayMovieStoryID(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((-1710695631), (357170573));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.LogicCondition.ConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.LogicCondition.ConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ StoryID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.LogicCondition.ConditionPlayMovieStoryID)(this)).StoryID.ToString();
			array[2] = ",MustComplete:";
			array[3] = ((cfg.LogicCondition.ConditionPlayMovieStoryID)(this)).MustComplete.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
