namespace cfg.action
{
	[Serializable]
	[Name("", 0)]
	public sealed class CChapter : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("Round")]
		[LubanName("Round")]
		private int __Round;

		[fsSerializeAs("MinAP")]
		[LubanName("MinAP")]
		private int __MinAP;

		[fsSerializeAs("MaxAP")]
		[LubanName("MaxAP")]
		private int __MaxAP;

		[fsSerializeAs("MinPveAP")]
		[LubanName("MinPveAP")]
		private int __MinPveAP;

		[fsSerializeAs("MaxPveAP")]
		[LubanName("MaxPveAP")]
		private int __MaxPveAP;

		public const int __ID__ = -1973689534;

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

		public int Round
		{
			get
			{
				return __Round;
			}
			set
			{
				__Round = value;
			}
		}

		public int MinAP
		{
			get
			{
				return __MinAP;
			}
			set
			{
				__MinAP = value;
			}
		}

		public int MaxAP
		{
			get
			{
				return __MaxAP;
			}
			set
			{
				__MaxAP = value;
			}
		}

		public int MinPveAP
		{
			get
			{
				return __MinPveAP;
			}
			set
			{
				__MinPveAP = value;
			}
		}

		public int MaxPveAP
		{
			get
			{
				return __MaxPveAP;
			}
			set
			{
				__MaxPveAP = value;
			}
		}

		public CChapter(ByteBuf _buf)
		{
			((CChapter)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CChapter)(this)).Round = (((ByteBuf)(_buf)).ReadInt());
			((CChapter)(this)).MinAP = (((ByteBuf)(_buf)).ReadInt());
			((CChapter)(this)).MaxAP = (((ByteBuf)(_buf)).ReadInt());
			((CChapter)(this)).MinPveAP = (((ByteBuf)(_buf)).ReadInt());
			((CChapter)(this)).MaxPveAP = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CChapter)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CChapter)(this)).Round = (((ByteBuf)(_buf)).ReadInt());
			((CChapter)(this)).MinAP = (((ByteBuf)(_buf)).ReadInt());
			((CChapter)(this)).MaxAP = (((ByteBuf)(_buf)).ReadInt());
			((CChapter)(this)).MinPveAP = (((ByteBuf)(_buf)).ReadInt());
			((CChapter)(this)).MaxPveAP = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CChapter DeserializeCChapter(ByteBuf _buf)
		{
			return new CChapter(_buf);
		}

		public override int GetTypeId()
		{
			return -1973689534;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[13];
			array[0] = "{ ID:";
			array[1] = ((CChapter)(this)).ID.ToString();
			array[2] = ",Round:";
			array[3] = ((CChapter)(this)).Round.ToString();
			array[4] = ",MinAP:";
			array[5] = ((CChapter)(this)).MinAP.ToString();
			array[6] = ",MaxAP:";
			array[7] = ((CChapter)(this)).MaxAP.ToString();
			array[8] = ",MinPveAP:";
			array[9] = ((CChapter)(this)).MinPveAP.ToString();
			array[10] = ",MaxPveAP:";
			array[11] = ((CChapter)(this)).MaxPveAP.ToString();
			array[12] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
