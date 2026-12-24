namespace cfg.numeric
{
	[Serializable]
	[Name("", 0)]
	public sealed class CNumericCodeMap : BeanBase
	{
		[fsSerializeAs("sword_play_prob")]
		[LubanName("sword_play_prob")]
		private ENumericId __sword_play_prob;

		public const int __ID__ = -923116892;

		public ENumericId SwordPlayProb
		{
			get
			{
				return __sword_play_prob;
			}
			set
			{
				__sword_play_prob = value;
			}
		}

		public CNumericCodeMap(ByteBuf _buf)
		{
			((cfg.numeric.CNumericCodeMap)(this)).SwordPlayProb = (cfg.numeric.ENumericId)(((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.numeric.CNumericCodeMap)(this)).SwordPlayProb = (cfg.numeric.ENumericId)(((ByteBuf)(_buf)).ReadInt());
		}

		public static CNumericCodeMap DeserializeCNumericCodeMap(ByteBuf _buf)
		{
			return new CNumericCodeMap(_buf);
		}

		public override int GetTypeId()
		{
			return -1586122009 ^ 0x698FE843;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			return "{ SwordPlayProb:" + ((cfg.numeric.CNumericCodeMap)(this)).SwordPlayProb.ToString() + ",}";
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
