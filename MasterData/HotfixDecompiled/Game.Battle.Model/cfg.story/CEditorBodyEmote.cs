namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class CEditorBodyEmote : BeanBase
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

		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private string __Type;

		[fsSerializeAs("Sentiment")]
		[LubanName("Sentiment")]
		private string __Sentiment;

		public const int __ID__ = 1956999967;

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

		public string Type
		{
			get
			{
				return __Type;
			}
			set
			{
				__Type = value;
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

		public CEditorBodyEmote(ByteBuf _buf)
		{
			((CEditorBodyEmote)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorBodyEmote)(this)).Emote = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBodyEmote)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBodyEmote)(this)).Type = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBodyEmote)(this)).Sentiment = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CEditorBodyEmote)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorBodyEmote)(this)).Emote = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBodyEmote)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBodyEmote)(this)).Type = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorBodyEmote)(this)).Sentiment = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CEditorBodyEmote DeserializeCEditorBodyEmote(ByteBuf _buf)
		{
			return new CEditorBodyEmote(_buf);
		}

		public override int GetTypeId()
		{
			return 1956999967;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Multiply((-1698596379), (-1555418321))];
			array[0] = "{ ID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CEditorBodyEmote)(this)).ID.ToString();
			array[2] = ",Emote:";
			array[3] = ((CEditorBodyEmote)(this)).Emote;
			array[4] = ",Detail:";
			array[5] = ((CEditorBodyEmote)(this)).Detail;
			array[6] = ",Type:";
			array[7] = ((CEditorBodyEmote)(this)).Type;
			array[8] = ",Sentiment:";
			array[9] = ((CEditorBodyEmote)(this)).Sentiment;
			array[ExprUtility.Add((-201418147), (201418157))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
