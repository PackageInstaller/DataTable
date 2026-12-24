namespace cfg.story
{
	[Serializable]
	public sealed class CDialogueChoice : BeanBase
	{
		[fsSerializeAs("ChoiceContent")]
		[LubanName("ChoiceContent")]
		private string __ChoiceContent;

		[fsSerializeAs("ChoiceParam")]
		[LubanName("ChoiceParam")]
		private string __ChoiceParam;

		[fsSerializeAs("ChoiceType")]
		[LubanName("ChoiceType")]
		private int __ChoiceType;

		public const int __ID__ = 1923303875;

		public string ChoiceContent
		{
			get
			{
				return __ChoiceContent;
			}
			set
			{
				__ChoiceContent = value;
			}
		}

		public string ChoiceParam
		{
			get
			{
				return __ChoiceParam;
			}
			set
			{
				__ChoiceParam = value;
			}
		}

		public int ChoiceType
		{
			get
			{
				return __ChoiceType;
			}
			set
			{
				__ChoiceType = value;
			}
		}

		public CDialogueChoice(ByteBuf _buf)
		{
			((CDialogueChoice)(this)).ChoiceContent = (string)(((ByteBuf)(_buf)).ReadString());
			((CDialogueChoice)(this)).ChoiceParam = (string)(((ByteBuf)(_buf)).ReadString());
			((CDialogueChoice)(this)).ChoiceType = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CDialogueChoice)(this)).ChoiceContent = (string)(((ByteBuf)(_buf)).ReadString());
			((CDialogueChoice)(this)).ChoiceParam = (string)(((ByteBuf)(_buf)).ReadString());
			((CDialogueChoice)(this)).ChoiceType = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CDialogueChoice DeserializeCDialogueChoice(ByteBuf _buf)
		{
			return new CDialogueChoice(_buf);
		}

		public override int GetTypeId()
		{
			return 1923303875;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ ChoiceContent:";
			array[1] = ((CDialogueChoice)(this)).ChoiceContent;
			array[2] = ",ChoiceParam:";
			array[3] = ((CDialogueChoice)(this)).ChoiceParam;
			array[4] = ",ChoiceType:";
			array[5] = ((CDialogueChoice)(this)).ChoiceType.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
