namespace cfg.ErrorInfo
{
	[Serializable]
	[Name("", 0)]
	public sealed class CErrorInfo : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("Text")]
		[LubanName("Text")]
		private string __Text;

		[fsSerializeAs("EPromptType")]
		[LubanName("EPromptType")]
		private PromptType __EPromptType;

		public const int __ID__ = 1082952715;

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

		public string Text
		{
			get
			{
				return __Text;
			}
			set
			{
				__Text = value;
			}
		}

		public PromptType EPromptType
		{
			get
			{
				return __EPromptType;
			}
			set
			{
				__EPromptType = value;
			}
		}

		public CErrorInfo(ByteBuf _buf)
		{
			((cfg.ErrorInfo.CErrorInfo)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ErrorInfo.CErrorInfo)(this)).Text = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.ErrorInfo.CErrorInfo)(this)).EPromptType = (cfg.ErrorInfo.PromptType)(((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.ErrorInfo.CErrorInfo)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ErrorInfo.CErrorInfo)(this)).Text = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.ErrorInfo.CErrorInfo)(this)).EPromptType = (cfg.ErrorInfo.PromptType)(((ByteBuf)(_buf)).ReadInt());
		}

		public static CErrorInfo DeserializeCErrorInfo(ByteBuf _buf)
		{
			return new CErrorInfo(_buf);
		}

		public override int GetTypeId()
		{
			return 1082952715;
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
			array[0] = "{ ID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.ErrorInfo.CErrorInfo)(this)).ID.ToString();
			array[2] = ",Text:";
			array[3] = ((cfg.ErrorInfo.CErrorInfo)(this)).Text;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",EPromptType:";
			array[5] = ((cfg.ErrorInfo.CErrorInfo)(this)).EPromptType.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
