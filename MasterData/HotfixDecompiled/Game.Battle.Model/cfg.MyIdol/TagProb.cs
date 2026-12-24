namespace cfg.MyIdol
{
	[Serializable]
	[Name("标签权重", 0)]
	public sealed class TagProb : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("Prob")]
		[LubanName("Prob")]
		private int __Prob;

		public const int __ID__ = 816952869;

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

		public CStreamerLetterTagID ID_Ref { get; private set; }

		public int Prob
		{
			get
			{
				return __Prob;
			}
			set
			{
				__Prob = value;
			}
		}

		public TagProb(ByteBuf _buf)
		{
			((cfg.MyIdol.TagProb)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.MyIdol.TagProb)(this)).Prob = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.MyIdol.TagProb)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.MyIdol.TagProb)(this)).Prob = (((ByteBuf)(_buf)).ReadInt());
		}

		public static TagProb DeserializeTagProb(ByteBuf _buf)
		{
			return new TagProb(_buf);
		}

		public override int GetTypeId()
		{
			return 816952869;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.MyIdol.TagProb)(this)).ID_Ref = (cfg.MyIdol.CStreamerLetterTagID)(((cfg.MyIdol.TbStreamerLetterTagID)(_tables["MyIdol.TbStreamerLetterTagID"] as TbStreamerLetterTagID)).GetOrDefault((((cfg.MyIdol.TagProb)(this)).ID)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ID:";
			array[1] = ((cfg.MyIdol.TagProb)(this)).ID.ToString();
			array[2] = ",Prob:";
			array[3] = ((cfg.MyIdol.TagProb)(this)).Prob.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
