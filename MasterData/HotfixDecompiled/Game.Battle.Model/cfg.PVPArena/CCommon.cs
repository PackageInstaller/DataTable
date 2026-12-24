namespace cfg.PVPArena
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCommon : BeanBase
	{
		[fsSerializeAs("MaxWinCnt")]
		[LubanName("MaxWinCnt")]
		private int __MaxWinCnt;

		[fsSerializeAs("TicketItemID")]
		[LubanName("TicketItemID")]
		private int __TicketItemID;

		[fsSerializeAs("TicketITemCnt")]
		[LubanName("TicketITemCnt")]
		private int __TicketITemCnt;

		[fsSerializeAs("TotalScheduleCount")]
		[LubanName("TotalScheduleCount")]
		private int __TotalScheduleCount;

		[fsSerializeAs("StrategyCountdown")]
		[LubanName("StrategyCountdown")]
		private int __StrategyCountdown;

		public const int __ID__ = 504180029;

		public int MaxWinCnt
		{
			get
			{
				return __MaxWinCnt;
			}
			set
			{
				__MaxWinCnt = value;
			}
		}

		public int TicketItemID
		{
			get
			{
				return __TicketItemID;
			}
			set
			{
				__TicketItemID = value;
			}
		}

		public int TicketITemCnt
		{
			get
			{
				return __TicketITemCnt;
			}
			set
			{
				__TicketITemCnt = value;
			}
		}

		public int TotalScheduleCount
		{
			get
			{
				return __TotalScheduleCount;
			}
			set
			{
				__TotalScheduleCount = value;
			}
		}

		public int StrategyCountdown
		{
			get
			{
				return __StrategyCountdown;
			}
			set
			{
				__StrategyCountdown = value;
			}
		}

		public CCommon(ByteBuf _buf)
		{
			((cfg.PVPArena.CCommon)(this)).MaxWinCnt = (((ByteBuf)(_buf)).ReadInt());
			((cfg.PVPArena.CCommon)(this)).TicketItemID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.PVPArena.CCommon)(this)).TicketITemCnt = (((ByteBuf)(_buf)).ReadInt());
			((cfg.PVPArena.CCommon)(this)).TotalScheduleCount = (((ByteBuf)(_buf)).ReadInt());
			((cfg.PVPArena.CCommon)(this)).StrategyCountdown = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.PVPArena.CCommon)(this)).MaxWinCnt = (((ByteBuf)(_buf)).ReadInt());
			((cfg.PVPArena.CCommon)(this)).TicketItemID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.PVPArena.CCommon)(this)).TicketITemCnt = (((ByteBuf)(_buf)).ReadInt());
			((cfg.PVPArena.CCommon)(this)).TotalScheduleCount = (((ByteBuf)(_buf)).ReadInt());
			((cfg.PVPArena.CCommon)(this)).StrategyCountdown = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CCommon DeserializeCCommon(ByteBuf _buf)
		{
			return new CCommon(_buf);
		}

		public override int GetTypeId()
		{
			return 504180029;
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
			array[0] = "{ MaxWinCnt:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.PVPArena.CCommon)(this)).MaxWinCnt.ToString();
			array[2] = ",TicketItemID:";
			array[3] = ((cfg.PVPArena.CCommon)(this)).TicketItemID.ToString();
			array[4] = ",TicketITemCnt:";
			array[5] = ((cfg.PVPArena.CCommon)(this)).TicketITemCnt.ToString();
			array[6] = ",TotalScheduleCount:";
			array[7] = ((cfg.PVPArena.CCommon)(this)).TotalScheduleCount.ToString();
			array[8] = ",StrategyCountdown:";
			array[9] = ((cfg.PVPArena.CCommon)(this)).StrategyCountdown.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
