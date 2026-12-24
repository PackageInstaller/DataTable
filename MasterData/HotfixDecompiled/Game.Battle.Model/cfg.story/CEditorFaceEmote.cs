namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class CEditorFaceEmote : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("Emote")]
		[LubanName("Emote")]
		private string __Emote;

		[fsSerializeAs("Detail")]
		[LubanName("Detail")]
		private string __Detail;

		[fsSerializeAs("Sentiment")]
		[LubanName("Sentiment")]
		private string __Sentiment;

		public const int __ID__ = -1067478204;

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

		public string Emote
		{
			get
			{
				return __Emote;
			}
			set
			{
				__Emote = value;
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

		public CEditorFaceEmote(ByteBuf _buf)
		{
			((CEditorFaceEmote)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorFaceEmote)(this)).Emote = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorFaceEmote)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorFaceEmote)(this)).Sentiment = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CEditorFaceEmote)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorFaceEmote)(this)).Emote = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorFaceEmote)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorFaceEmote)(this)).Sentiment = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CEditorFaceEmote DeserializeCEditorFaceEmote(ByteBuf _buf)
		{
			return new CEditorFaceEmote(_buf);
		}

		public override int GetTypeId()
		{
			return -1067478204;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ID:";
			array[1] = ((CEditorFaceEmote)(this)).ID.ToString();
			array[2] = ",Emote:";
			array[3] = ((CEditorFaceEmote)(this)).Emote;
			array[4] = ",Detail:";
			array[5] = ((CEditorFaceEmote)(this)).Detail;
			array[6] = ",Sentiment:";
			array[7] = ((CEditorFaceEmote)(this)).Sentiment;
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
