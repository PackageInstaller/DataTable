namespace cfg.Board
{
	[Serializable]
	public sealed class CChessLevel : BeanBase
	{
		[fsSerializeAs("ChessLevel")]
		[LubanName("ChessLevel")]
		private int __ChessLevel;

		[fsSerializeAs("BaseInfo")]
		[LubanName("BaseInfo")]
		private CChessInfo __BaseInfo;

		[fsSerializeAs("Star")]
		[LubanName("Star")]
		private int __Star;

		[fsSerializeAs("CultivateShopExchangeItemId")]
		[LubanName("CultivateShopExchangeItemId")]
		private int __CultivateShopExchangeItemId;

		[fsSerializeAs("CultivateShopExchangeItemCount")]
		[LubanName("CultivateShopExchangeItemCount")]
		private int __CultivateShopExchangeItemCount;

		[fsSerializeAs("ArenaShopExchangeItemId")]
		[LubanName("ArenaShopExchangeItemId")]
		private int __ArenaShopExchangeItemId;

		[fsSerializeAs("ArenaShopExchangeItemCount")]
		[LubanName("ArenaShopExchangeItemCount")]
		private int __ArenaShopExchangeItemCount;

		[fsSerializeAs("EnergyCost")]
		[LubanName("EnergyCost")]
		private int __EnergyCost;

		public const int __ID__ = 1925940703;

		public int ChessLevel
		{
			get
			{
				return __ChessLevel;
			}
			set
			{
				__ChessLevel = value;
			}
		}

		public CChessInfo BaseInfo
		{
			get
			{
				return __BaseInfo;
			}
			set
			{
				__BaseInfo = value;
			}
		}

		public int Star
		{
			get
			{
				return __Star;
			}
			set
			{
				__Star = value;
			}
		}

		public int CultivateShopExchangeItemId
		{
			get
			{
				return __CultivateShopExchangeItemId;
			}
			set
			{
				__CultivateShopExchangeItemId = value;
			}
		}

		public int CultivateShopExchangeItemCount
		{
			get
			{
				return __CultivateShopExchangeItemCount;
			}
			set
			{
				__CultivateShopExchangeItemCount = value;
			}
		}

		public int ArenaShopExchangeItemId
		{
			get
			{
				return __ArenaShopExchangeItemId;
			}
			set
			{
				__ArenaShopExchangeItemId = value;
			}
		}

		public int ArenaShopExchangeItemCount
		{
			get
			{
				return __ArenaShopExchangeItemCount;
			}
			set
			{
				__ArenaShopExchangeItemCount = value;
			}
		}

		public int EnergyCost
		{
			get
			{
				return __EnergyCost;
			}
			set
			{
				__EnergyCost = value;
			}
		}

		public CChessLevel()
		{
			((cfg.Board.CChessLevel)(this)).ChessLevel = (0);
			((cfg.Board.CChessLevel)(this)).BaseInfo = (cfg.Board.CChessInfo)(new CChessInfo());
		}

		public CChessLevel(ByteBuf _buf)
		{
			((cfg.Board.CChessLevel)(this)).ChessLevel = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessLevel)(this)).BaseInfo = (cfg.Board.CChessInfo)(cfg.Board.CChessInfo.DeserializeCChessInfo((ByteBuf)(_buf)));
			((cfg.Board.CChessLevel)(this)).Star = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessLevel)(this)).CultivateShopExchangeItemId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessLevel)(this)).CultivateShopExchangeItemCount = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessLevel)(this)).ArenaShopExchangeItemId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessLevel)(this)).ArenaShopExchangeItemCount = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessLevel)(this)).EnergyCost = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Board.CChessLevel)(this)).ChessLevel = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessLevel)(this)).BaseInfo = (cfg.Board.CChessInfo)(cfg.Board.CChessInfo.DeserializeCChessInfo((ByteBuf)(_buf)));
			((cfg.Board.CChessLevel)(this)).Star = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessLevel)(this)).CultivateShopExchangeItemId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessLevel)(this)).CultivateShopExchangeItemCount = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessLevel)(this)).ArenaShopExchangeItemId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessLevel)(this)).ArenaShopExchangeItemCount = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessLevel)(this)).EnergyCost = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CChessLevel DeserializeCChessLevel(ByteBuf _buf)
		{
			return new CChessLevel(_buf);
		}

		public override int GetTypeId()
		{
			return 1925940703;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			int num = 2;
			CChessInfo cChessInfo = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((cfg.Board.CChessInfo)(cChessInfo)).Resolve((Dictionary<string, object>)(_tables));
					return;
				}
				CChessInfo cChessInfo2 = ((cfg.Board.CChessLevel)(this)).BaseInfo;
				if (cChessInfo2 == null)
				{
					cChessInfo = cChessInfo2;
					num = 0;
				}
				else
				{
					cChessInfo = cChessInfo2;
					num = 1;
				}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			int num = 2;
			CChessInfo cChessInfo = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((cfg.Board.CChessInfo)(cChessInfo)).TranslateText((Func<string, string, string>)(translator));
					return;
				}
				CChessInfo cChessInfo2 = ((cfg.Board.CChessLevel)(this)).BaseInfo;
				if (cChessInfo2 == null)
				{
					cChessInfo = cChessInfo2;
					num = 0;
				}
				else
				{
					cChessInfo = cChessInfo2;
					num = 1;
				}
			}
		}

		public override string ToString()
		{
			int num = 3;
			string[] array5 = default;
			string[] array7 = default;
			int num4 = default;
			CChessInfo cChessInfo = default;
			string[] array2 = default;
			string[] array3 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string[] array4;
				string[] array6;
				int num3;
				object obj2;
				switch (num)
				{
				case 0:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = cChessInfo.ToString();
					goto IL_00c9;
				case 1:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_00c9;
				case 2:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[4] = ",Star:";
						array[5] = ((cfg.Board.CChessLevel)(this)).Star.ToString();
						array[6] = ",CultivateShopExchangeItemId:";
						array[7] = ((cfg.Board.CChessLevel)(this)).CultivateShopExchangeItemId.ToString();
						array[8] = ",CultivateShopExchangeItemCount:";
						array[9] = ((cfg.Board.CChessLevel)(this)).CultivateShopExchangeItemCount.ToString();
						array[ExprUtility.Add((-201418147), (201418157))] = ",ArenaShopExchangeItemId:";
						array[11] = ((cfg.Board.CChessLevel)(this)).ArenaShopExchangeItemId.ToString();
						array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",ArenaShopExchangeItemCount:";
						array[13] = ((cfg.Board.CChessLevel)(this)).ArenaShopExchangeItemCount.ToString();
						array[14] = ",EnergyCost:";
						array[0x7FE0CA88 ^ 2145438343] = ((cfg.Board.CChessLevel)(this)).EnergyCost.ToString();
						array[16] = ",}";
						return string.Concat(array);
					}
					IL_00c9:
					obj = obj2;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 2;
					continue;
				}
				string[] array8 = new string[17];
				array8[0] = "{ ChessLevel:";
				array8[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.Board.CChessLevel)(this)).ChessLevel.ToString();
				array8[2] = ",BaseInfo:";
				int num5 = 3;
				CChessInfo cChessInfo2 = ((cfg.Board.CChessLevel)(this)).BaseInfo;
				if (cChessInfo2 == null)
				{
					cChessInfo = cChessInfo2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 1;
				}
				else
				{
					cChessInfo = cChessInfo2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 0;
				}
			}
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
