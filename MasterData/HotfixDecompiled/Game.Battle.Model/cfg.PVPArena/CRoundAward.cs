namespace cfg.PVPArena
{
	[Serializable]
	[Name("", 0)]
	public sealed class CRoundAward : BeanBase
	{
		[fsSerializeAs("win_round")]
		[LubanName("win_round")]
		private int __win_round;

		public const int __ID__ = 2084547521;

		public int WinRound
		{
			get
			{
				return __win_round;
			}
			set
			{
				__win_round = value;
			}
		}

		public CRoundAward(ByteBuf _buf)
		{
			((cfg.PVPArena.CRoundAward)(this)).WinRound = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.PVPArena.CRoundAward)(this)).WinRound = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CRoundAward DeserializeCRoundAward(ByteBuf _buf)
		{
			return new CRoundAward(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-1003177461), (1415617763));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			return "{ WinRound:" + ((cfg.PVPArena.CRoundAward)(this)).WinRound + ",}";
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
