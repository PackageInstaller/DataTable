namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class CEditorSentiment : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("Sentiment")]
		[LubanName("Sentiment")]
		private string __Sentiment;

		[fsSerializeAs("Detail")]
		[LubanName("Detail")]
		private string __Detail;

		public const int __ID__ = 1222004440;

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

		public string Sentiment
		{
			get
			{
				return __Sentiment;
			}
			set
			{
				__Sentiment = value;
			}
		}

		public string Detail
		{
			get
			{
				return __Detail;
			}
			set
			{
				__Detail = value;
			}
		}

		public CEditorSentiment(ByteBuf _buf)
		{
			((CEditorSentiment)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorSentiment)(this)).Sentiment = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorSentiment)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CEditorSentiment)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorSentiment)(this)).Sentiment = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorSentiment)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CEditorSentiment DeserializeCEditorSentiment(ByteBuf _buf)
		{
			return new CEditorSentiment(_buf);
		}

		public override int GetTypeId()
		{
			return 1222004440;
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
			array[1] = ((CEditorSentiment)(this)).ID.ToString();
			array[2] = ",Sentiment:";
			array[3] = ((CEditorSentiment)(this)).Sentiment;
			array[4] = ",Detail:";
			array[5] = ((CEditorSentiment)(this)).Detail;
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
