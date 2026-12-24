namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class GlobalStoryField : BeanBase
	{
		[fsSerializeAs("GlobalStoryVarName")]
		[LubanName("GlobalStoryVarName")]
		private cfg.dialogue.GlobalStoryFieldType __GlobalStoryVarName;

		[fsSerializeAs("DefaultValue")]
		[LubanName("DefaultValue")]
		private int __DefaultValue;

		[fsSerializeAs("Memo")]
		[LubanName("Memo")]
		private string __Memo;

		[fsSerializeAs("VariableType")]
		[LubanName("VariableType")]
		private cfg.dialogue.EVariableType __VariableType;

		public const int __ID__ = -829714175;

		public cfg.dialogue.GlobalStoryFieldType GlobalStoryVarName
		{
			get
			{
				return __GlobalStoryVarName;
			}
			set
			{
				__GlobalStoryVarName = value;
			}
		}

		public int DefaultValue
		{
			get
			{
				return __DefaultValue;
			}
			set
			{
				__DefaultValue = value;
			}
		}

		public string Memo
		{
			get
			{
				return __Memo;
			}
			set
			{
				__Memo = value;
			}
		}

		public cfg.dialogue.EVariableType VariableType
		{
			get
			{
				return __VariableType;
			}
			set
			{
				__VariableType = value;
			}
		}

		public GlobalStoryField(ByteBuf _buf)
		{
			((cfg.story.GlobalStoryField)(this)).GlobalStoryVarName = (cfg.dialogue.GlobalStoryFieldType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.story.GlobalStoryField)(this)).DefaultValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.story.GlobalStoryField)(this)).Memo = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.story.GlobalStoryField)(this)).VariableType = (cfg.dialogue.EVariableType)(((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.story.GlobalStoryField)(this)).GlobalStoryVarName = (cfg.dialogue.GlobalStoryFieldType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.story.GlobalStoryField)(this)).DefaultValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.story.GlobalStoryField)(this)).Memo = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.story.GlobalStoryField)(this)).VariableType = (cfg.dialogue.EVariableType)(((ByteBuf)(_buf)).ReadInt());
		}

		public static GlobalStoryField DeserializeGlobalStoryField(ByteBuf _buf)
		{
			return new GlobalStoryField(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((1153065802), (-1976438197));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ GlobalStoryVarName:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.story.GlobalStoryField)(this)).GlobalStoryVarName.ToString();
			array[2] = ",DefaultValue:";
			array[3] = ((cfg.story.GlobalStoryField)(this)).DefaultValue.ToString();
			array[4] = ",Memo:";
			array[5] = ((cfg.story.GlobalStoryField)(this)).Memo;
			array[6] = ",VariableType:";
			array[7] = ((cfg.story.GlobalStoryField)(this)).VariableType.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.story.GlobalStoryField)(this)).GlobalStoryVarName.ToString();
		}
	}
}
