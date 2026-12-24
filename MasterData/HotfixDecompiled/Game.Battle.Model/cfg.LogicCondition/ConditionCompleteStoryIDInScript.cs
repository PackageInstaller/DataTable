namespace cfg.LogicCondition
{
	[Serializable]
	[Name("判断本次剧本是否完成过指定story", 0)]
	public sealed class ConditionCompleteStoryIDInScript : ConditionBase
	{
		[fsSerializeAs("StoryID")]
		[LubanName("StoryID")]
		private int __StoryID;

		[fsSerializeAs("MustComplete")]
		[LubanName("MustComplete")]
		private bool __MustComplete;

		public const int __ID__ = 716672413;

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

		public ConditionCompleteStoryIDInScript(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionCompleteStoryIDInScript)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCompleteStoryIDInScript)(this)).MustComplete = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionCompleteStoryIDInScript)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCompleteStoryIDInScript)(this)).MustComplete = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public static ConditionCompleteStoryIDInScript DeserializeConditionCompleteStoryIDInScript(ByteBuf _buf)
		{
			return new ConditionCompleteStoryIDInScript(_buf);
		}

		public override int GetTypeId()
		{
			return 716672413;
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
			array[0] = "{ StoryID:";
			array[1] = ((cfg.LogicCondition.ConditionCompleteStoryIDInScript)(this)).StoryID.ToString();
			array[2] = ",MustComplete:";
			array[3] = ((cfg.LogicCondition.ConditionCompleteStoryIDInScript)(this)).MustComplete.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
