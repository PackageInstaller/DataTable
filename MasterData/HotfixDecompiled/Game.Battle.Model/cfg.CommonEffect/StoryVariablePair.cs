namespace cfg.CommonEffect
{
	[Serializable]
	[Name("剧情变量二元组", 0)]
	public sealed class StoryVariablePair : BeanBase
	{
		[fsSerializeAs("StoryVarName")]
		[LubanName("StoryVarName")]
		private cfg.dialogue.GlobalStoryFieldType __StoryVarName;

		[fsSerializeAs("Value")]
		[LubanName("Value")]
		private int __Value;

		public const int __ID__ = 1572262649;

		public cfg.dialogue.GlobalStoryFieldType StoryVarName
		{
			get
			{
				return __StoryVarName;
			}
			set
			{
				__StoryVarName = value;
			}
		}

		public int Value
		{
			get
			{
				return __Value;
			}
			set
			{
				__Value = value;
			}
		}

		public StoryVariablePair(ByteBuf _buf)
		{
			((cfg.CommonEffect.StoryVariablePair)(this)).StoryVarName = (cfg.dialogue.GlobalStoryFieldType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.StoryVariablePair)(this)).Value = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.StoryVariablePair)(this)).StoryVarName = (cfg.dialogue.GlobalStoryFieldType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.StoryVariablePair)(this)).Value = (((ByteBuf)(_buf)).ReadInt());
		}

		public static StoryVariablePair DeserializeStoryVariablePair(ByteBuf _buf)
		{
			return new StoryVariablePair(_buf);
		}

		public override int GetTypeId()
		{
			return 1572262649;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ StoryVarName:";
			array[1] = ((cfg.CommonEffect.StoryVariablePair)(this)).StoryVarName.ToString();
			array[2] = ",Value:";
			array[3] = ((cfg.CommonEffect.StoryVariablePair)(this)).Value.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.CommonEffect.StoryVariablePair)(this)).StoryVarName.ToString();
		}
	}
}
