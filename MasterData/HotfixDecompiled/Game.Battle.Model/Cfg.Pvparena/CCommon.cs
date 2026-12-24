namespace Cfg.Pvparena
{
	public sealed class CCommon : IMessage<CCommon>, IMessage, IEquatable<CCommon>, IDeepCloneable<CCommon>, IBufferMessage
	{
		private static readonly MessageParser<CCommon> _parser = new MessageParser<CCommon>(() => new CCommon());

		private UnknownFieldSet _unknownFields;

		public const int MaxWinCntFieldNumber = 1;

		private int maxWinCnt_;

		public const int InitAttributePointFieldNumber = 2;

		private int initAttributePoint_;

		public const int BattleAddLogicFieldNumber = 3;

		private int battleAddLogic_;

		public const int BattleAddWillPowerFieldNumber = 4;

		private int battleAddWillPower_;

		public const int BattleAddPerceptionFieldNumber = 5;

		private int battleAddPerception_;

		public const int DefaultCellBoxIDFieldNumber = 6;

		private int defaultCellBoxID_;

		public const int ExtraAttributePointFieldNumber = 7;

		private int extraAttributePoint_;

		public const int ShopLevel2WinCntFieldNumber = 8;

		private int shopLevel2WinCnt_;

		public const int ShopLevel3WinCntFieldNumber = 9;

		private int shopLevel3WinCnt_;

		public const int ShopLevel4WinCntFieldNumber = 10;

		private int shopLevel4WinCnt_;

		public const int BattleFieldFieldNumber = 11;

		private string battleField_ = "";

		public const int BattleTeamNameFieldNumber = 12;

		private string battleTeamName_ = "";

		public const int InitialLosePointFieldNumber = 13;

		private int initialLosePoint_;

		public const int AttributePointValueFieldNumber = 14;

		private int attributePointValue_;

		public const int RandomStyleFieldNumber = 15;

		private int randomStyle_;

		public const int CellBoxTeamNameFieldNumber = 16;

		private string cellBoxTeamName_ = "";

		public const int WinRewardFieldNumber = 17;

		private int winReward_;

		public const int DefaultCellBoxIDListFieldNumber = 18;

		private string defaultCellBoxIDList_ = "";

		public const int LoseRewardFieldNumber = 19;

		private int loseReward_;

		public const int TicketItemIDFieldNumber = 20;

		private int ticketItemID_;

		public const int TicketITemCntFieldNumber = 21;

		private int ticketITemCnt_;

		public const int BuyTicketItemIDFieldNumber = 22;

		private int buyTicketItemID_;

		public const int BuyTicketItemCntFieldNumber = 23;

		private int buyTicketItemCnt_;

		public const int MaxStyleRefreshCntFieldNumber = 24;

		private int maxStyleRefreshCnt_;

		public const int FreeTicketFieldNumber = 25;

		private int freeTicket_;

		public const int TotalScheduleCountFieldNumber = 26;

		private int totalScheduleCount_;

		public const int StrategyCountdownFieldNumber = 27;

		private int strategyCountdown_;

		[DebuggerNonUserCode]
		public static MessageParser<CCommon> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPvparenaReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Pvparena.CCommon.Descriptor;

		[DebuggerNonUserCode]
		public int MaxWinCnt
		{
			get
			{
				return maxWinCnt_;
			}
			set
			{
				maxWinCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InitAttributePoint
		{
			get
			{
				return initAttributePoint_;
			}
			set
			{
				initAttributePoint_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BattleAddLogic
		{
			get
			{
				return battleAddLogic_;
			}
			set
			{
				battleAddLogic_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BattleAddWillPower
		{
			get
			{
				return battleAddWillPower_;
			}
			set
			{
				battleAddWillPower_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BattleAddPerception
		{
			get
			{
				return battleAddPerception_;
			}
			set
			{
				battleAddPerception_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DefaultCellBoxID
		{
			get
			{
				return defaultCellBoxID_;
			}
			set
			{
				defaultCellBoxID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ExtraAttributePoint
		{
			get
			{
				return extraAttributePoint_;
			}
			set
			{
				extraAttributePoint_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ShopLevel2WinCnt
		{
			get
			{
				return shopLevel2WinCnt_;
			}
			set
			{
				shopLevel2WinCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ShopLevel3WinCnt
		{
			get
			{
				return shopLevel3WinCnt_;
			}
			set
			{
				shopLevel3WinCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ShopLevel4WinCnt
		{
			get
			{
				return shopLevel4WinCnt_;
			}
			set
			{
				shopLevel4WinCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string BattleField
		{
			get
			{
				return battleField_;
			}
			set
			{
				battleField_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string BattleTeamName
		{
			get
			{
				return battleTeamName_;
			}
			set
			{
				battleTeamName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int InitialLosePoint
		{
			get
			{
				return initialLosePoint_;
			}
			set
			{
				initialLosePoint_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AttributePointValue
		{
			get
			{
				return attributePointValue_;
			}
			set
			{
				attributePointValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RandomStyle
		{
			get
			{
				return randomStyle_;
			}
			set
			{
				randomStyle_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string CellBoxTeamName
		{
			get
			{
				return cellBoxTeamName_;
			}
			set
			{
				cellBoxTeamName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int WinReward
		{
			get
			{
				return winReward_;
			}
			set
			{
				winReward_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string DefaultCellBoxIDList
		{
			get
			{
				return defaultCellBoxIDList_;
			}
			set
			{
				defaultCellBoxIDList_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int LoseReward
		{
			get
			{
				return loseReward_;
			}
			set
			{
				loseReward_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TicketItemID
		{
			get
			{
				return ticketItemID_;
			}
			set
			{
				ticketItemID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TicketITemCnt
		{
			get
			{
				return ticketITemCnt_;
			}
			set
			{
				ticketITemCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BuyTicketItemID
		{
			get
			{
				return buyTicketItemID_;
			}
			set
			{
				buyTicketItemID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BuyTicketItemCnt
		{
			get
			{
				return buyTicketItemCnt_;
			}
			set
			{
				buyTicketItemCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxStyleRefreshCnt
		{
			get
			{
				return maxStyleRefreshCnt_;
			}
			set
			{
				maxStyleRefreshCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FreeTicket
		{
			get
			{
				return freeTicket_;
			}
			set
			{
				freeTicket_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TotalScheduleCount
		{
			get
			{
				return totalScheduleCount_;
			}
			set
			{
				totalScheduleCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StrategyCountdown
		{
			get
			{
				return strategyCountdown_;
			}
			set
			{
				strategyCountdown_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CCommon()
		{
		}

		[DebuggerNonUserCode]
		public CCommon(CCommon other)
			: this()
		{
			maxWinCnt_ = other.maxWinCnt_;
			initAttributePoint_ = other.initAttributePoint_;
			battleAddLogic_ = other.battleAddLogic_;
			battleAddWillPower_ = other.battleAddWillPower_;
			battleAddPerception_ = other.battleAddPerception_;
			defaultCellBoxID_ = other.defaultCellBoxID_;
			extraAttributePoint_ = other.extraAttributePoint_;
			shopLevel2WinCnt_ = other.shopLevel2WinCnt_;
			shopLevel3WinCnt_ = other.shopLevel3WinCnt_;
			shopLevel4WinCnt_ = other.shopLevel4WinCnt_;
			battleField_ = other.battleField_;
			battleTeamName_ = other.battleTeamName_;
			initialLosePoint_ = other.initialLosePoint_;
			attributePointValue_ = other.attributePointValue_;
			randomStyle_ = other.randomStyle_;
			cellBoxTeamName_ = other.cellBoxTeamName_;
			winReward_ = other.winReward_;
			defaultCellBoxIDList_ = other.defaultCellBoxIDList_;
			loseReward_ = other.loseReward_;
			ticketItemID_ = other.ticketItemID_;
			ticketITemCnt_ = other.ticketITemCnt_;
			buyTicketItemID_ = other.buyTicketItemID_;
			buyTicketItemCnt_ = other.buyTicketItemCnt_;
			maxStyleRefreshCnt_ = other.maxStyleRefreshCnt_;
			freeTicket_ = other.freeTicket_;
			totalScheduleCount_ = other.totalScheduleCount_;
			strategyCountdown_ = other.strategyCountdown_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCommon Clone()
		{
			return new CCommon(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Pvparena.CCommon)(this)).Equals((Cfg.Pvparena.CCommon)(other as CCommon));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCommon other)
		{
			int num = ((other == null) ? 23 : 45);
			while (true)
			{
				switch (num)
				{
				case 20:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Pvparena.CCommon)(this)).WinReward == ((Cfg.Pvparena.CCommon)(other)).WinReward) ? 7 : 12);
					break;
				case 37:
					num = ((((Cfg.Pvparena.CCommon)(this)).LoseReward != ((Cfg.Pvparena.CCommon)(other)).LoseReward) ? 42 : 25);
					break;
				case 45:
					num = ((other != this) ? 36 : 22);
					break;
				case 51:
					num = ((((Cfg.Pvparena.CCommon)(this)).AttributePointValue != ((Cfg.Pvparena.CCommon)(other)).AttributePointValue) ? 39 : 27);
					break;
				case 52:
					return (byte)(0) != 0;
				case 32:
					num = ((((Cfg.Pvparena.CCommon)(this)).BuyTicketItemCnt == ((Cfg.Pvparena.CCommon)(other)).BuyTicketItemCnt) ? 19 : 41);
					break;
				case 42:
					return (byte)(0) != 0;
				case 34:
					return (byte)(0) != 0;
				case 48:
					num = ((((Cfg.Pvparena.CCommon)(this)).FreeTicket != ((Cfg.Pvparena.CCommon)(other)).FreeTicket) ? 15 : 54);
					break;
				case 26:
					num = ((((Cfg.Pvparena.CCommon)(this)).BattleAddLogic != ((Cfg.Pvparena.CCommon)(other)).BattleAddLogic) ? 20 : 31);
					break;
				case 9:
					num = ((((Cfg.Pvparena.CCommon)(this)).InitialLosePoint != ((Cfg.Pvparena.CCommon)(other)).InitialLosePoint) ? 28 : 51);
					break;
				case 31:
					num = ((((Cfg.Pvparena.CCommon)(this)).BattleAddWillPower == ((Cfg.Pvparena.CCommon)(other)).BattleAddWillPower) ? 16 : 46);
					break;
				case 25:
					num = ((((Cfg.Pvparena.CCommon)(this)).TicketItemID != ((Cfg.Pvparena.CCommon)(other)).TicketItemID) ? 53 : 17);
					break;
				case 14:
					num = ((!(((Cfg.Pvparena.CCommon)(this)).CellBoxTeamName != ((Cfg.Pvparena.CCommon)(other)).CellBoxTeamName)) ? 0 : 6);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 57:
					return (byte)(0) != 0;
				case 54:
					num = ((((Cfg.Pvparena.CCommon)(this)).TotalScheduleCount == ((Cfg.Pvparena.CCommon)(other)).TotalScheduleCount) ? 13 : 40);
					break;
				case 38:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					return (byte)(0) != 0;
				case 19:
					num = ((((Cfg.Pvparena.CCommon)(this)).MaxStyleRefreshCnt == ((Cfg.Pvparena.CCommon)(other)).MaxStyleRefreshCnt) ? 48 : 29);
					break;
				case 49:
					return (byte)(0) != 0;
				case 33:
					num = ((((Cfg.Pvparena.CCommon)(this)).ShopLevel4WinCnt == ((Cfg.Pvparena.CCommon)(other)).ShopLevel4WinCnt) ? 21 : 5);
					break;
				case 46:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 47:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 40:
					return (byte)(0) != 0;
				case 24:
					num = ((((Cfg.Pvparena.CCommon)(this)).BuyTicketItemID == ((Cfg.Pvparena.CCommon)(other)).BuyTicketItemID) ? 32 : 47);
					break;
				case 10:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 22:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Pvparena.CCommon)(this)).DefaultCellBoxIDList != ((Cfg.Pvparena.CCommon)(other)).DefaultCellBoxIDList) ? 38 : 37);
					break;
				case 13:
					num = ((((Cfg.Pvparena.CCommon)(this)).StrategyCountdown == ((Cfg.Pvparena.CCommon)(other)).StrategyCountdown) ? 1 : 34);
					break;
				case 28:
					return (byte)(0) != 0;
				case 35:
					num = ((((Cfg.Pvparena.CCommon)(this)).InitAttributePoint != ((Cfg.Pvparena.CCommon)(other)).InitAttributePoint) ? 52 : 26);
					break;
				case 56:
					return (byte)(0) != 0;
				case 39:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 53:
					return (byte)(0) != 0;
				case 16:
					num = ((((Cfg.Pvparena.CCommon)(this)).BattleAddPerception != ((Cfg.Pvparena.CCommon)(other)).BattleAddPerception) ? 10 : 18);
					break;
				case 17:
					num = ((((Cfg.Pvparena.CCommon)(this)).TicketITemCnt != ((Cfg.Pvparena.CCommon)(other)).TicketITemCnt) ? 57 : 24);
					break;
				case 44:
					num = ((((Cfg.Pvparena.CCommon)(this)).ShopLevel2WinCnt != ((Cfg.Pvparena.CCommon)(other)).ShopLevel2WinCnt) ? 8 : 4);
					break;
				case 43:
					num = ((((Cfg.Pvparena.CCommon)(this)).ExtraAttributePoint != ((Cfg.Pvparena.CCommon)(other)).ExtraAttributePoint) ? 56 : 44);
					break;
				case 50:
					return (byte)(0) != 0;
				case 29:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 27:
					num = ((((Cfg.Pvparena.CCommon)(this)).RandomStyle != ((Cfg.Pvparena.CCommon)(other)).RandomStyle) ? 2 : 14);
					break;
				case 12:
					return (byte)(0) != 0;
				case 30:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Pvparena.CCommon)(this)).ShopLevel3WinCnt == ((Cfg.Pvparena.CCommon)(other)).ShopLevel3WinCnt) ? 33 : 3);
					break;
				case 55:
					num = ((((Cfg.Pvparena.CCommon)(this)).BattleTeamName != ((Cfg.Pvparena.CCommon)(other)).BattleTeamName) ? 50 : 9);
					break;
				case 18:
					num = ((((Cfg.Pvparena.CCommon)(this)).DefaultCellBoxID != ((Cfg.Pvparena.CCommon)(other)).DefaultCellBoxID) ? 49 : 43);
					break;
				case 41:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 36:
					num = ((((Cfg.Pvparena.CCommon)(this)).MaxWinCnt != ((Cfg.Pvparena.CCommon)(other)).MaxWinCnt) ? 30 : 35);
					break;
				case 21:
					num = ((((Cfg.Pvparena.CCommon)(this)).BattleField != ((Cfg.Pvparena.CCommon)(other)).BattleField) ? 11 : 55);
					break;
				case 11:
					return (byte)(0) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 19;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 40:
					num2 ^= ((Cfg.Pvparena.CCommon)(this)).BuyTicketItemCnt.GetHashCode();
					goto IL_0756;
				case 29:
					if (((Cfg.Pvparena.CCommon)(this)).BattleAddPerception != 0)
					{
						num = 10;
						continue;
					}
					goto IL_02c6;
				case 31:
					num2 ^= ((Cfg.Pvparena.CCommon)(this)).StrategyCountdown.GetHashCode();
					goto IL_07e9;
				case 27:
					if (((Cfg.Pvparena.CCommon)(this)).RandomStyle != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0680;
				case 28:
					if (((Cfg.Pvparena.CCommon)(this)).ShopLevel4WinCnt != 0)
					{
						num = 53;
						continue;
					}
					goto IL_01a6;
				case 33:
					num2 ^= ((Cfg.Pvparena.CCommon)(this)).BattleAddWillPower.GetHashCode();
					goto IL_0254;
				case 18:
					if (((Cfg.Pvparena.CCommon)(this)).ShopLevel3WinCnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0170;
				case 32:
					num2 ^= ((Cfg.Pvparena.CCommon)(this)).WinReward.GetHashCode();
					goto IL_0502;
				case 25:
					if (((Cfg.Pvparena.CCommon)(this)).MaxStyleRefreshCnt != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0423;
				case 10:
					num2 ^= ((Cfg.Pvparena.CCommon)(this)).BattleAddPerception.GetHashCode();
					goto IL_02c6;
				case 2:
					if (((Cfg.Pvparena.CCommon)(this)).BattleField.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0485;
				case 48:
					if (((Cfg.Pvparena.CCommon)(this)).DefaultCellBoxIDList.Length != 0)
					{
						num = 30;
						continue;
					}
					goto IL_0809;
				case 23:
					num2 ^= ((Cfg.Pvparena.CCommon)(this)).ShopLevel2WinCnt.GetHashCode();
					goto IL_081f;
				case 1:
					if (((Cfg.Pvparena.CCommon)(this)).TotalScheduleCount != 0)
					{
						num = 44;
						continue;
					}
					goto IL_0654;
				case 36:
					if (((Cfg.Pvparena.CCommon)(this)).TicketItemID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_04ad;
				case 42:
					num2 = ExprUtility.Xor((num2), (((Cfg.Pvparena.CCommon)(this)).BuyTicketItemID.GetHashCode()));
					goto IL_065f;
				case 46:
					if (((Cfg.Pvparena.CCommon)(this)).CellBoxTeamName.Length != 0)
					{
						num = 34;
						continue;
					}
					goto IL_0107;
				case 7:
					if (((Cfg.Pvparena.CCommon)(this)).InitAttributePoint != 0)
					{
						num = 54;
						continue;
					}
					goto IL_077c;
				case 21:
					num2 ^= ((Cfg.Pvparena.CCommon)(this)).TicketITemCnt.GetHashCode();
					goto IL_012d;
				default:
					num2 = 1;
					if (((Cfg.Pvparena.CCommon)(this)).MaxWinCnt != 0)
					{
						num = 14;
						continue;
					}
					goto IL_01e4;
				case 51:
					num2 = ExprUtility.Xor((num2), (((Cfg.Pvparena.CCommon)(this)).BattleAddLogic.GetHashCode()));
					goto IL_01b1;
				case 12:
					if (((Cfg.Pvparena.CCommon)(this)).ShopLevel2WinCnt != 0)
					{
						num = 23;
						continue;
					}
					goto IL_081f;
				case 30:
					num2 = ExprUtility.Xor((num2), (((Cfg.Pvparena.CCommon)(this)).DefaultCellBoxIDList.GetHashCode()));
					goto IL_0809;
				case 8:
					num2 = ExprUtility.Xor((num2), (((Cfg.Pvparena.CCommon)(this)).RandomStyle.GetHashCode()));
					goto IL_0680;
				case 22:
					if (((Cfg.Pvparena.CCommon)(this)).BattleAddWillPower != 0)
					{
						num = 33;
						continue;
					}
					goto IL_0254;
				case 49:
					if (((Cfg.Pvparena.CCommon)(this)).BuyTicketItemID != 0)
					{
						num = 42;
						continue;
					}
					goto IL_065f;
				case 41:
					num2 ^= ((Cfg.Pvparena.CCommon)(this)).AttributePointValue.GetHashCode();
					goto IL_05b3;
				case 53:
					num2 = ExprUtility.Xor((num2), (((Cfg.Pvparena.CCommon)(this)).ShopLevel4WinCnt.GetHashCode()));
					goto IL_01a6;
				case 43:
					num2 ^= ((Cfg.Pvparena.CCommon)(this)).DefaultCellBoxID.GetHashCode();
					goto IL_047a;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 ^= ((Cfg.Pvparena.CCommon)(this)).TicketItemID.GetHashCode();
					goto IL_04ad;
				case 50:
					if (((Cfg.Pvparena.CCommon)(this)).LoseReward != 0)
					{
						num = 35;
						continue;
					}
					goto IL_04f7;
				case 35:
					num2 ^= ((Cfg.Pvparena.CCommon)(this)).LoseReward.GetHashCode();
					goto IL_04f7;
				case 11:
					if (((Cfg.Pvparena.CCommon)(this)).BattleTeamName.Length != 0)
					{
						num = 52;
						continue;
					}
					goto IL_03e2;
				case 20:
					if (((Cfg.Pvparena.CCommon)(this)).TicketITemCnt != 0)
					{
						num = 21;
						continue;
					}
					goto IL_012d;
				case 13:
					num2 = ExprUtility.Xor((num2), (((Cfg.Pvparena.CCommon)(this)).MaxStyleRefreshCnt.GetHashCode()));
					goto IL_0423;
				case 54:
					num2 = ExprUtility.Xor((num2), (((Cfg.Pvparena.CCommon)(this)).InitAttributePoint.GetHashCode()));
					goto IL_077c;
				case 52:
					num2 ^= ((Cfg.Pvparena.CCommon)(this)).BattleTeamName.GetHashCode();
					goto IL_03e2;
				case 24:
					num2 ^= ((Cfg.Pvparena.CCommon)(this)).FreeTicket.GetHashCode();
					goto IL_0814;
				case 34:
					num2 ^= ((Cfg.Pvparena.CCommon)(this)).CellBoxTeamName.GetHashCode();
					goto IL_0107;
				case 14:
					num2 ^= ((Cfg.Pvparena.CCommon)(this)).MaxWinCnt.GetHashCode();
					goto IL_01e4;
				case 6:
					if (((Cfg.Pvparena.CCommon)(this)).StrategyCountdown != 0)
					{
						num = 31;
						continue;
					}
					goto IL_07e9;
				case 45:
					if (((Cfg.Pvparena.CCommon)(this)).BattleAddLogic != 0)
					{
						num = 51;
						continue;
					}
					goto IL_01b1;
				case 26:
					if (((Cfg.Pvparena.CCommon)(this)).BuyTicketItemCnt != 0)
					{
						num = 40;
						continue;
					}
					goto IL_0756;
				case 9:
					if (((Cfg.Pvparena.CCommon)(this)).WinReward != 0)
					{
						num = 32;
						continue;
					}
					goto IL_0502;
				case 38:
					num2 ^= ((Cfg.Pvparena.CCommon)(this)).InitialLosePoint.GetHashCode();
					goto IL_0893;
				case 37:
					if (((Cfg.Pvparena.CCommon)(this)).ExtraAttributePoint != 0)
					{
						num = 47;
						continue;
					}
					goto IL_0186;
				case 15:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 39:
					if (((Cfg.Pvparena.CCommon)(this)).DefaultCellBoxID != 0)
					{
						num = 43;
						continue;
					}
					goto IL_047a;
				case 17:
					if (((Cfg.Pvparena.CCommon)(this)).InitialLosePoint != 0)
					{
						num = 38;
						continue;
					}
					goto IL_0893;
				case 55:
					if (((Cfg.Pvparena.CCommon)(this)).AttributePointValue != 0)
					{
						num = 41;
						continue;
					}
					goto IL_05b3;
				case 47:
					num2 = ExprUtility.Xor((num2), (((Cfg.Pvparena.CCommon)(this)).ExtraAttributePoint.GetHashCode()));
					goto IL_0186;
				case 4:
					num2 ^= ((Cfg.Pvparena.CCommon)(this)).BattleField.GetHashCode();
					goto IL_0485;
				case 0:
					num2 ^= ((Cfg.Pvparena.CCommon)(this)).ShopLevel3WinCnt.GetHashCode();
					goto IL_0170;
				case 16:
					if (((Cfg.Pvparena.CCommon)(this)).FreeTicket != 0)
					{
						num = 24;
						continue;
					}
					goto IL_0814;
				case 44:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Pvparena.CCommon)(this)).TotalScheduleCount.GetHashCode()));
						goto IL_0654;
					}
					IL_0809:
					num = 50;
					continue;
					IL_07e9:
					num = 15;
					continue;
					IL_0485:
					num = 11;
					continue;
					IL_0186:
					num = 12;
					continue;
					IL_0893:
					num = 55;
					continue;
					IL_0423:
					num = 16;
					continue;
					IL_0502:
					num = 48;
					continue;
					IL_0814:
					num = 1;
					continue;
					IL_0756:
					num = 25;
					continue;
					IL_03e2:
					num = 17;
					continue;
					IL_0170:
					num = 28;
					continue;
					IL_04f7:
					num = 36;
					continue;
					IL_047a:
					num = 37;
					continue;
					IL_05b3:
					num = 27;
					continue;
					IL_0254:
					num = 29;
					continue;
					IL_01b1:
					num = 22;
					continue;
					IL_02c6:
					num = 39;
					continue;
					IL_01e4:
					num = 7;
					continue;
					IL_012d:
					num = 49;
					continue;
					IL_01a6:
					num = 2;
					continue;
					IL_077c:
					num = 45;
					continue;
					IL_0107:
					num = 9;
					continue;
					IL_065f:
					num = 26;
					continue;
					IL_04ad:
					num = 20;
					continue;
					IL_0680:
					num = 46;
					continue;
					IL_0654:
					num = 6;
					continue;
					IL_081f:
					num = 18;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public override string ToString()
		{
			return JsonFormatter.ToDiagnosticString((IMessage)(this));
		}

		[DebuggerNonUserCode]
		public void WriteTo(CodedOutputStream output)
		{
			((CodedOutputStream)(output)).WriteRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
						goto __obf_state_594_default;
			__obf_state_594_7:
				if (((Cfg.Pvparena.CCommon)(this)).BattleAddPerception != 0)
				{
					goto __obf_state_594_18;
				}
				goto IL_0598;
			__obf_state_594_28:
				if (((Cfg.Pvparena.CCommon)(this)).CellBoxTeamName.Length != 0)
				{
					goto __obf_state_594_43;
				}
				goto IL_06cd;
			__obf_state_594_33:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CCommon)(this)).MaxWinCnt));
				goto IL_03c4;
			__obf_state_594_39:
				if (((Cfg.Pvparena.CCommon)(this)).ShopLevel4WinCnt != 0)
				{
					goto __obf_state_594_12;
				}
				goto IL_040a;
			__obf_state_594_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CCommon)(this)).BattleAddPerception));
				goto IL_0598;
			__obf_state_594_23:
				if (((Cfg.Pvparena.CCommon)(this)).DefaultCellBoxIDList.Length != 0)
				{
					goto __obf_state_594_46;
				}
				goto IL_08b0;
			__obf_state_594_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(120))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CCommon)(this)).RandomStyle));
				goto IL_0aa1;
			__obf_state_594_14:
				if (((Cfg.Pvparena.CCommon)(this)).TicketItemID != 0)
				{
					goto __obf_state_594_52;
				}
				goto IL_0455;
			__obf_state_594_15:
				if (((Cfg.Pvparena.CCommon)(this)).BattleField.Length != 0)
				{
					goto __obf_state_594_6;
				}
				goto IL_057b;
			__obf_state_594_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1479648651), (-1479648483)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CCommon)(this)).TicketITemCnt));
				goto IL_0681;
			__obf_state_594_5:
				if (((Cfg.Pvparena.CCommon)(this)).FreeTicket != 0)
				{
					goto __obf_state_594_29;
				}
				goto IL_0632;
			__obf_state_594_43:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(130))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Pvparena.CCommon)(this)).CellBoxTeamName));
				goto IL_06cd;
			__obf_state_594_38:
				if (((Cfg.Pvparena.CCommon)(this)).WinReward != 0)
				{
					goto __obf_state_594_51;
				}
				goto IL_07cf;
			__obf_state_594_30:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CCommon)(this)).InitialLosePoint));
				goto IL_0176;
			__obf_state_594_48:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CCommon)(this)).DefaultCellBoxID));
				goto IL_0b3c;
			__obf_state_594_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CCommon)(this)).ShopLevel2WinCnt));
				goto IL_0b26;
			__obf_state_594_default:
				if (((Cfg.Pvparena.CCommon)(this)).MaxWinCnt != 0)
				{
					goto __obf_state_594_33;
				}
				goto IL_03c4;
			__obf_state_594_9:
				if (((Cfg.Pvparena.CCommon)(this)).ShopLevel3WinCnt != 0)
				{
					goto __obf_state_594_50;
				}
				goto IL_01d7;
			__obf_state_594_17:
				if (((Cfg.Pvparena.CCommon)(this)).StrategyCountdown != 0)
				{
					goto __obf_state_594_2;
				}
				goto IL_0676;
			__obf_state_594_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Pvparena.CCommon)(this)).BattleField));
				goto IL_057b;
			__obf_state_594_26:
				if (((Cfg.Pvparena.CCommon)(this)).RandomStyle != 0)
				{
					goto __obf_state_594_22;
				}
				goto IL_0aa1;
			__obf_state_594_47:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)184)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CCommon)(this)).BuyTicketItemCnt));
				goto IL_01cc;
			__obf_state_594_50:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CCommon)(this)).ShopLevel3WinCnt));
				goto IL_01d7;
			__obf_state_594_46:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(146))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Pvparena.CCommon)(this)).DefaultCellBoxIDList));
				goto IL_08b0;
			__obf_state_594_1:
				if (((Cfg.Pvparena.CCommon)(this)).BuyTicketItemID != 0)
				{
					goto __obf_state_594_24;
				}
				goto IL_05c4;
			__obf_state_594_40:
				if (((Cfg.Pvparena.CCommon)(this)).BuyTicketItemCnt != 0)
				{
					goto __obf_state_594_47;
				}
				goto IL_01cc;
			__obf_state_594_3:
				if (((Cfg.Pvparena.CCommon)(this)).ExtraAttributePoint != 0)
				{
					goto __obf_state_594_42;
				}
				goto IL_00fc;
			__obf_state_594_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CCommon)(this)).BattleAddLogic));
				goto IL_03f4;
			__obf_state_594_29:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(200))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CCommon)(this)).FreeTicket));
				goto IL_0632;
			__obf_state_594_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CCommon)(this)).ShopLevel4WinCnt));
				goto IL_040a;
			__obf_state_594_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CCommon)(this)).BattleAddWillPower));
				goto IL_0255;
			__obf_state_594_34:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Pvparena.CCommon)(this)).BattleTeamName));
				goto IL_08d1;
			__obf_state_594_8:
				if (((Cfg.Pvparena.CCommon)(this)).DefaultCellBoxID != 0)
				{
					goto __obf_state_594_48;
				}
				goto IL_0b3c;
			__obf_state_594_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-1283068237), (-1515113008)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CCommon)(this)).AttributePointValue));
				goto IL_0b31;
			__obf_state_594_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)192)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CCommon)(this)).MaxStyleRefreshCnt));
				goto IL_044a;
			__obf_state_594_55:
				if (((Cfg.Pvparena.CCommon)(this)).AttributePointValue != 0)
				{
					goto __obf_state_594_21;
				}
				goto IL_0b31;
			__obf_state_594_32:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_594_54:
				if (_unknownFields != null)
				{
					goto __obf_state_594_32;
				}
				return;
			__obf_state_594_51:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1094467435), (-1094467299)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CCommon)(this)).WinReward));
				goto IL_07cf;
			__obf_state_594_11:
				if (((Cfg.Pvparena.CCommon)(this)).BattleAddWillPower != 0)
				{
					goto __obf_state_594_16;
				}
				goto IL_0255;
			__obf_state_594_42:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CCommon)(this)).ExtraAttributePoint));
				goto IL_00fc;
			__obf_state_594_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((44239451), (-44239235)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CCommon)(this)).StrategyCountdown));
				goto IL_0676;
			__obf_state_594_37:
				if (((Cfg.Pvparena.CCommon)(this)).InitAttributePoint != 0)
				{
					goto __obf_state_594_31;
				}
				goto IL_0460;
			__obf_state_594_31:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CCommon)(this)).InitAttributePoint));
				goto IL_0460;
			__obf_state_594_53:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(208))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CCommon)(this)).TotalScheduleCount));
				goto IL_09d0;
			__obf_state_594_49:
				if (((Cfg.Pvparena.CCommon)(this)).LoseReward != 0)
				{
					goto __obf_state_594_36;
				}
				goto IL_03ff;
			__obf_state_594_41:
				if (((Cfg.Pvparena.CCommon)(this)).TotalScheduleCount != 0)
				{
					goto __obf_state_594_53;
				}
				goto IL_09d0;
			__obf_state_594_24:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)176)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CCommon)(this)).BuyTicketItemID));
				goto IL_05c4;
			__obf_state_594_27:
				if (((Cfg.Pvparena.CCommon)(this)).ShopLevel2WinCnt != 0)
				{
					goto __obf_state_594_13;
				}
				goto IL_0b26;
			__obf_state_594_35:
				if (((Cfg.Pvparena.CCommon)(this)).InitialLosePoint != 0)
				{
					goto __obf_state_594_30;
				}
				goto IL_0176;
			__obf_state_594_52:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)160)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CCommon)(this)).TicketItemID));
				goto IL_0455;
			__obf_state_594_19:
				if (((Cfg.Pvparena.CCommon)(this)).BattleAddLogic != 0)
				{
					goto __obf_state_594_0;
				}
				goto IL_03f4;
			__obf_state_594_44:
				if (((Cfg.Pvparena.CCommon)(this)).TicketITemCnt != 0)
				{
					goto __obf_state_594_4;
				}
				goto IL_0681;
			__obf_state_594_45:
				if (((Cfg.Pvparena.CCommon)(this)).BattleTeamName.Length != 0)
				{
					goto __obf_state_594_34;
				}
				goto IL_08d1;
			__obf_state_594_20:
				if (((Cfg.Pvparena.CCommon)(this)).MaxStyleRefreshCnt != 0)
				{
					goto __obf_state_594_10;
				}
				goto IL_044a;
			__obf_state_594_36:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)152)), (((byte)(1))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Pvparena.CCommon)(this)).LoseReward));
					goto IL_03ff;
				}
			IL_03c4:
				goto __obf_state_594_37;
			IL_0632:
				goto __obf_state_594_41;
			IL_0681:
				goto __obf_state_594_1;
			IL_057b:
				goto __obf_state_594_45;
			IL_03ff:
				goto __obf_state_594_14;
			IL_09d0:
				goto __obf_state_594_17;
			IL_0460:
				goto __obf_state_594_19;
			IL_0598:
				goto __obf_state_594_8;
			IL_0455:
				goto __obf_state_594_44;
			IL_044a:
				goto __obf_state_594_5;
			IL_0b31:
				goto __obf_state_594_26;
			IL_0aa1:
				goto __obf_state_594_28;
			IL_08d1:
				goto __obf_state_594_35;
			IL_0255:
				goto __obf_state_594_7;
			IL_03f4:
				goto __obf_state_594_11;
			IL_00fc:
				goto __obf_state_594_27;
			IL_06cd:
				goto __obf_state_594_38;
			IL_08b0:
				goto __obf_state_594_49;
			IL_05c4:
				goto __obf_state_594_40;
			IL_01cc:
				goto __obf_state_594_20;
			IL_0676:
				goto __obf_state_594_54;
			IL_01d7:
				goto __obf_state_594_39;
			IL_040a:
				goto __obf_state_594_15;
			IL_0b26:
				goto __obf_state_594_9;
			IL_0b3c:
				goto __obf_state_594_3;
			IL_0176:
				goto __obf_state_594_55;
			IL_07cf:
				goto __obf_state_594_23;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 29:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 4:
					if (((Cfg.Pvparena.CCommon)(this)).BattleTeamName.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0368;
				case 40:
					if (((Cfg.Pvparena.CCommon)(this)).RandomStyle != 0)
					{
						num = 1;
						continue;
					}
					goto IL_084d;
				case 11:
					if (((Cfg.Pvparena.CCommon)(this)).DefaultCellBoxIDList.Length != 0)
					{
						num = 46;
						continue;
					}
					goto IL_097e;
				case 2:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CCommon)(this)).TicketItemID));
					goto IL_09c6;
				case 14:
					if (((Cfg.Pvparena.CCommon)(this)).TicketITemCnt != 0)
					{
						num = 25;
						continue;
					}
					goto IL_048e;
				case 44:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CCommon)(this)).TotalScheduleCount))))));
					goto IL_0585;
				case 27:
					if (((Cfg.Pvparena.CCommon)(this)).DefaultCellBoxID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_07bc;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CCommon)(this)).InitialLosePoint));
					goto IL_078e;
				default:
					num2 = 0;
					if (((Cfg.Pvparena.CCommon)(this)).MaxWinCnt != 0)
					{
						num = 20;
						continue;
					}
					goto IL_02e0;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CCommon)(this)).RandomStyle));
					goto IL_084d;
				case 5:
					if (((Cfg.Pvparena.CCommon)(this)).TicketItemID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_09c6;
				case 45:
					if (((Cfg.Pvparena.CCommon)(this)).ExtraAttributePoint != 0)
					{
						num = 18;
						continue;
					}
					goto IL_088a;
				case 18:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CCommon)(this)).ExtraAttributePoint));
					goto IL_088a;
				case 32:
					if (((Cfg.Pvparena.CCommon)(this)).BuyTicketItemID != 0)
					{
						num = 13;
						continue;
					}
					goto IL_066f;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CCommon)(this)).DefaultCellBoxID));
					goto IL_07bc;
				case 53:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CCommon)(this)).ShopLevel4WinCnt))));
					goto IL_07d2;
				case 42:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Pvparena.CCommon)(this)).CellBoxTeamName))));
					goto IL_0232;
				case 19:
					if (((Cfg.Pvparena.CCommon)(this)).BattleAddPerception != 0)
					{
						num = 28;
						continue;
					}
					goto IL_053f;
				case 50:
					if (((Cfg.Pvparena.CCommon)(this)).BattleField.Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0534;
				case 21:
					if (((Cfg.Pvparena.CCommon)(this)).BuyTicketItemCnt != 0)
					{
						num = 54;
						continue;
					}
					goto IL_013e;
				case 23:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CCommon)(this)).InitAttributePoint));
					goto IL_060f;
				case 48:
					if (((Cfg.Pvparena.CCommon)(this)).InitAttributePoint != 0)
					{
						num = 23;
						continue;
					}
					goto IL_060f;
				case 17:
					if (((Cfg.Pvparena.CCommon)(this)).ShopLevel4WinCnt != 0)
					{
						num = 53;
						continue;
					}
					goto IL_07d2;
				case 20:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CCommon)(this)).MaxWinCnt))));
					goto IL_02e0;
				case 39:
					if (((Cfg.Pvparena.CCommon)(this)).ShopLevel2WinCnt != 0)
					{
						num = 15;
						continue;
					}
					goto IL_02b5;
				case 41:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CCommon)(this)).AttributePointValue))));
					goto IL_0133;
				case 9:
					if (((Cfg.Pvparena.CCommon)(this)).CellBoxTeamName.Length != 0)
					{
						num = 42;
						continue;
					}
					goto IL_0232;
				case 47:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CCommon)(this)).ShopLevel3WinCnt))))));
					goto IL_011d;
				case 24:
					if (((Cfg.Pvparena.CCommon)(this)).LoseReward != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0895;
				case 34:
					if (((Cfg.Pvparena.CCommon)(this)).FreeTicket != 0)
					{
						num = 52;
						continue;
					}
					goto IL_02eb;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Pvparena.CCommon)(this)).BattleTeamName));
					goto IL_0368;
				case 54:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CCommon)(this)).BuyTicketItemCnt))));
					goto IL_013e;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CCommon)(this)).BattleAddLogic));
					goto IL_04fe;
				case 35:
					if (((Cfg.Pvparena.CCommon)(this)).InitialLosePoint != 0)
					{
						num = 10;
						continue;
					}
					goto IL_078e;
				case 49:
					if (((Cfg.Pvparena.CCommon)(this)).ShopLevel3WinCnt != 0)
					{
						num = 47;
						continue;
					}
					goto IL_011d;
				case 25:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CCommon)(this)).TicketITemCnt))));
					goto IL_048e;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Pvparena.CCommon)(this)).BattleField))));
					goto IL_0534;
				case 51:
					if (_unknownFields != null)
					{
						num = 29;
						continue;
					}
					break;
				case 36:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CCommon)(this)).MaxStyleRefreshCnt));
					goto IL_0529;
				case 12:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CCommon)(this)).LoseReward));
					goto IL_0895;
				case 46:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeStringSize((string)(((Cfg.Pvparena.CCommon)(this)).DefaultCellBoxIDList))));
					goto IL_097e;
				case 15:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CCommon)(this)).ShopLevel2WinCnt))));
					goto IL_02b5;
				case 13:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CCommon)(this)).BuyTicketItemID))));
					goto IL_066f;
				case 43:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CCommon)(this)).BattleAddWillPower));
					goto IL_0227;
				case 52:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CCommon)(this)).FreeTicket))));
					goto IL_02eb;
				case 30:
					if (((Cfg.Pvparena.CCommon)(this)).TotalScheduleCount != 0)
					{
						num = 44;
						continue;
					}
					goto IL_0585;
				case 55:
					if (((Cfg.Pvparena.CCommon)(this)).MaxStyleRefreshCnt != 0)
					{
						num = 36;
						continue;
					}
					goto IL_0529;
				case 38:
					if (((Cfg.Pvparena.CCommon)(this)).StrategyCountdown != 0)
					{
						num = 33;
						continue;
					}
					goto IL_06ac;
				case 26:
					if (((Cfg.Pvparena.CCommon)(this)).BattleAddLogic != 0)
					{
						num = 6;
						continue;
					}
					goto IL_04fe;
				case 37:
					if (((Cfg.Pvparena.CCommon)(this)).BattleAddWillPower != 0)
					{
						num = 43;
						continue;
					}
					goto IL_0227;
				case 22:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CCommon)(this)).WinReward))));
					goto IL_0348;
				case 16:
					if (((Cfg.Pvparena.CCommon)(this)).AttributePointValue != 0)
					{
						num = 41;
						continue;
					}
					goto IL_0133;
				case 31:
					if (((Cfg.Pvparena.CCommon)(this)).WinReward != 0)
					{
						num = 22;
						continue;
					}
					goto IL_0348;
				case 28:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CCommon)(this)).BattleAddPerception))));
					goto IL_053f;
				case 33:
					{
						num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Pvparena.CCommon)(this)).StrategyCountdown))));
						goto IL_06ac;
					}
					IL_0348:
					num = 11;
					continue;
					IL_0368:
					num = 35;
					continue;
					IL_06ac:
					num = 51;
					continue;
					IL_02e0:
					num = 48;
					continue;
					IL_0227:
					num = 19;
					continue;
					IL_0529:
					num = 34;
					continue;
					IL_078e:
					num = 16;
					continue;
					IL_084d:
					num = 9;
					continue;
					IL_04fe:
					num = 37;
					continue;
					IL_07bc:
					num = 45;
					continue;
					IL_02eb:
					num = 30;
					continue;
					IL_0895:
					num = 5;
					continue;
					IL_011d:
					num = 17;
					continue;
					IL_0585:
					num = 38;
					continue;
					IL_0133:
					num = 40;
					continue;
					IL_02b5:
					num = 49;
					continue;
					IL_048e:
					num = 32;
					continue;
					IL_060f:
					num = 26;
					continue;
					IL_013e:
					num = 55;
					continue;
					IL_09c6:
					num = 14;
					continue;
					IL_0534:
					num = 4;
					continue;
					IL_053f:
					num = 27;
					continue;
					IL_0232:
					num = 31;
					continue;
					IL_07d2:
					num = 50;
					continue;
					IL_066f:
					num = 21;
					continue;
					IL_097e:
					num = 24;
					continue;
					IL_088a:
					num = 39;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCommon other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_595_default;
			__obf_state_595_33:
				if (((Cfg.Pvparena.CCommon)(other)).RandomStyle != 0)
				{
					goto __obf_state_595_51;
				}
				goto IL_0591;
			__obf_state_595_35:
				if (((Cfg.Pvparena.CCommon)(other)).AttributePointValue != 0)
				{
					goto __obf_state_595_17;
				}
				goto IL_07b5;
			__obf_state_595_21:
				((Cfg.Pvparena.CCommon)(this)).ShopLevel3WinCnt = (((Cfg.Pvparena.CCommon)(other)).ShopLevel3WinCnt);
				goto IL_040d;
			__obf_state_595_51:
				((Cfg.Pvparena.CCommon)(this)).RandomStyle = (((Cfg.Pvparena.CCommon)(other)).RandomStyle);
				goto IL_0591;
			__obf_state_595_23:
				if (((Cfg.Pvparena.CCommon)(other)).TotalScheduleCount != 0)
				{
					goto __obf_state_595_5;
				}
				goto IL_0520;
			__obf_state_595_25:
				if (((Cfg.Pvparena.CCommon)(other)).BattleAddWillPower != 0)
				{
					goto __obf_state_595_39;
				}
				goto IL_00f2;
			__obf_state_595_32:
				((Cfg.Pvparena.CCommon)(this)).BattleTeamName = (string)(((Cfg.Pvparena.CCommon)(other)).BattleTeamName);
				goto IL_0734;
			__obf_state_595_20:
				if (((Cfg.Pvparena.CCommon)(other)).MaxStyleRefreshCnt != 0)
				{
					goto __obf_state_595_43;
				}
				goto IL_0335;
			__obf_state_595_2:
				if (((Cfg.Pvparena.CCommon)(other)).BattleAddPerception != 0)
				{
					goto __obf_state_595_40;
				}
				goto IL_04f5;
			__obf_state_595_47:
				if (((Cfg.Pvparena.CCommon)(other)).WinReward != 0)
				{
					goto __obf_state_595_36;
				}
				goto IL_0701;
			__obf_state_595_43:
				((Cfg.Pvparena.CCommon)(this)).MaxStyleRefreshCnt = (((Cfg.Pvparena.CCommon)(other)).MaxStyleRefreshCnt);
				goto IL_0335;
			__obf_state_595_13:
				((Cfg.Pvparena.CCommon)(this)).BattleAddLogic = (((Cfg.Pvparena.CCommon)(other)).BattleAddLogic);
				goto IL_0536;
			__obf_state_595_38:
				if (((Cfg.Pvparena.CCommon)(other)).ShopLevel4WinCnt != 0)
				{
					goto __obf_state_595_42;
				}
				goto IL_0825;
			__obf_state_595_37:
				((Cfg.Pvparena.CCommon)(this)).StrategyCountdown = (((Cfg.Pvparena.CCommon)(other)).StrategyCountdown);
				goto IL_0856;
			__obf_state_595_49:
				((Cfg.Pvparena.CCommon)(this)).CellBoxTeamName = (string)(((Cfg.Pvparena.CCommon)(other)).CellBoxTeamName);
				goto IL_02a0;
			__obf_state_595_29:
				if (((Cfg.Pvparena.CCommon)(other)).BuyTicketItemID != 0)
				{
					goto __obf_state_595_10;
				}
				goto IL_071e;
			__obf_state_595_24:
				if (((Cfg.Pvparena.CCommon)(other)).BuyTicketItemCnt != 0)
				{
					goto __obf_state_595_0;
				}
				goto IL_02ff;
			__obf_state_595_3:
				if (((Cfg.Pvparena.CCommon)(other)).InitialLosePoint != 0)
				{
					goto __obf_state_595_22;
				}
				goto IL_02c1;
			__obf_state_595_54:
				if (((Cfg.Pvparena.CCommon)(other)).InitAttributePoint != 0)
				{
					goto __obf_state_595_34;
				}
				goto IL_052b;
			__obf_state_595_4:
				if (((Cfg.Pvparena.CCommon)(other)).FreeTicket != 0)
				{
					goto __obf_state_595_7;
				}
				goto IL_015f;
			__obf_state_595_18:
				if (((Cfg.Pvparena.CCommon)(other)).LoseReward != 0)
				{
					goto __obf_state_595_48;
				}
				goto IL_0433;
			__obf_state_595_31:
				((Cfg.Pvparena.CCommon)(this)).TicketItemID = (((Cfg.Pvparena.CCommon)(other)).TicketItemID);
				goto IL_03f7;
			__obf_state_595_17:
				((Cfg.Pvparena.CCommon)(this)).AttributePointValue = (((Cfg.Pvparena.CCommon)(other)).AttributePointValue);
				goto IL_07b5;
			__obf_state_595_0:
				((Cfg.Pvparena.CCommon)(this)).BuyTicketItemCnt = (((Cfg.Pvparena.CCommon)(other)).BuyTicketItemCnt);
				goto IL_02ff;
			__obf_state_595_48:
				((Cfg.Pvparena.CCommon)(this)).LoseReward = (((Cfg.Pvparena.CCommon)(other)).LoseReward);
				goto IL_0433;
			__obf_state_595_15:
				((Cfg.Pvparena.CCommon)(this)).MaxWinCnt = (((Cfg.Pvparena.CCommon)(other)).MaxWinCnt);
				goto IL_06d0;
			__obf_state_595_26:
				if (((Cfg.Pvparena.CCommon)(other)).TicketItemID != 0)
				{
					goto __obf_state_595_31;
				}
				goto IL_03f7;
			__obf_state_595_28:
				((Cfg.Pvparena.CCommon)(this)).DefaultCellBoxIDList = (string)(((Cfg.Pvparena.CCommon)(other)).DefaultCellBoxIDList);
				goto IL_032a;
			__obf_state_595_45:
				((Cfg.Pvparena.CCommon)(this)).ShopLevel2WinCnt = (((Cfg.Pvparena.CCommon)(other)).ShopLevel2WinCnt);
				goto IL_030a;
			__obf_state_595_40:
				((Cfg.Pvparena.CCommon)(this)).BattleAddPerception = (((Cfg.Pvparena.CCommon)(other)).BattleAddPerception);
				goto IL_04f5;
			__obf_state_595_53:
				if (((Cfg.Pvparena.CCommon)(other)).DefaultCellBoxID != 0)
				{
					goto __obf_state_595_41;
				}
				goto IL_043e;
			__obf_state_595_7:
				((Cfg.Pvparena.CCommon)(this)).FreeTicket = (((Cfg.Pvparena.CCommon)(other)).FreeTicket);
				goto IL_015f;
			__obf_state_595_36:
				((Cfg.Pvparena.CCommon)(this)).WinReward = (((Cfg.Pvparena.CCommon)(other)).WinReward);
				goto IL_0701;
			__obf_state_595_9:
				if (((Cfg.Pvparena.CCommon)(other)).BattleTeamName.Length != 0)
				{
					goto __obf_state_595_32;
				}
				goto IL_0734;
			__obf_state_595_41:
				((Cfg.Pvparena.CCommon)(this)).DefaultCellBoxID = (((Cfg.Pvparena.CCommon)(other)).DefaultCellBoxID);
				goto IL_043e;
			__obf_state_595_52:
				if (((Cfg.Pvparena.CCommon)(other)).StrategyCountdown != 0)
				{
					goto __obf_state_595_37;
				}
				goto IL_0856;
			__obf_state_595_11:
				((Cfg.Pvparena.CCommon)(this)).TicketITemCnt = (((Cfg.Pvparena.CCommon)(other)).TicketITemCnt);
				goto IL_084b;
			__obf_state_595_46:
				((Cfg.Pvparena.CCommon)(this)).ExtraAttributePoint = (((Cfg.Pvparena.CCommon)(other)).ExtraAttributePoint);
				goto IL_011d;
			__obf_state_595_39:
				((Cfg.Pvparena.CCommon)(this)).BattleAddWillPower = (((Cfg.Pvparena.CCommon)(other)).BattleAddWillPower);
				goto IL_00f2;
			__obf_state_595_50:
				if (((Cfg.Pvparena.CCommon)(other)).ShopLevel3WinCnt != 0)
				{
					goto __obf_state_595_21;
				}
				goto IL_040d;
			__obf_state_595_10:
				((Cfg.Pvparena.CCommon)(this)).BuyTicketItemID = (((Cfg.Pvparena.CCommon)(other)).BuyTicketItemID);
				goto IL_071e;
			__obf_state_595_12:
				if (((Cfg.Pvparena.CCommon)(other)).ExtraAttributePoint != 0)
				{
					goto __obf_state_595_46;
				}
				goto IL_011d;
			__obf_state_595_1:
				if (((Cfg.Pvparena.CCommon)(other)).CellBoxTeamName.Length != 0)
				{
					goto __obf_state_595_49;
				}
				goto IL_02a0;
			__obf_state_595_default:
				if (((Cfg.Pvparena.CCommon)(other)).MaxWinCnt != 0)
				{
					goto __obf_state_595_15;
				}
				goto IL_06d0;
			__obf_state_595_42:
				((Cfg.Pvparena.CCommon)(this)).ShopLevel4WinCnt = (((Cfg.Pvparena.CCommon)(other)).ShopLevel4WinCnt);
				goto IL_0825;
			__obf_state_595_16:
				if (((Cfg.Pvparena.CCommon)(other)).TicketITemCnt != 0)
				{
					goto __obf_state_595_11;
				}
				goto IL_084b;
			__obf_state_595_30:
				if (((Cfg.Pvparena.CCommon)(other)).BattleField.Length != 0)
				{
					goto __obf_state_595_44;
				}
				goto IL_01fb;
			__obf_state_595_34:
				((Cfg.Pvparena.CCommon)(this)).InitAttributePoint = (((Cfg.Pvparena.CCommon)(other)).InitAttributePoint);
				goto IL_052b;
			__obf_state_595_19:
				if (((Cfg.Pvparena.CCommon)(other)).BattleAddLogic != 0)
				{
					goto __obf_state_595_13;
				}
				goto IL_0536;
			__obf_state_595_22:
				((Cfg.Pvparena.CCommon)(this)).InitialLosePoint = (((Cfg.Pvparena.CCommon)(other)).InitialLosePoint);
				goto IL_02c1;
			__obf_state_595_44:
				((Cfg.Pvparena.CCommon)(this)).BattleField = (string)(((Cfg.Pvparena.CCommon)(other)).BattleField);
				goto IL_01fb;
			__obf_state_595_14:
				if (((Cfg.Pvparena.CCommon)(other)).DefaultCellBoxIDList.Length != 0)
				{
					goto __obf_state_595_28;
				}
				goto IL_032a;
			__obf_state_595_8:
				if (((Cfg.Pvparena.CCommon)(other)).ShopLevel2WinCnt != 0)
				{
					goto __obf_state_595_45;
				}
				goto IL_030a;
			__obf_state_595_5:
				((Cfg.Pvparena.CCommon)(this)).TotalScheduleCount = (((Cfg.Pvparena.CCommon)(other)).TotalScheduleCount);
				goto IL_0520;
			__obf_state_595_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_040d:
				goto __obf_state_595_38;
			IL_0701:
				goto __obf_state_595_14;
			IL_01fb:
				goto __obf_state_595_9;
			IL_04f5:
				goto __obf_state_595_53;
			IL_0591:
				goto __obf_state_595_1;
			IL_011d:
				goto __obf_state_595_8;
			IL_084b:
				goto __obf_state_595_29;
			IL_0335:
				goto __obf_state_595_4;
			IL_0734:
				goto __obf_state_595_3;
			IL_043e:
				goto __obf_state_595_12;
			IL_030a:
				goto __obf_state_595_50;
			IL_032a:
				goto __obf_state_595_18;
			IL_06d0:
				goto __obf_state_595_54;
			IL_03f7:
				goto __obf_state_595_16;
			IL_07b5:
				goto __obf_state_595_33;
			IL_0433:
				goto __obf_state_595_26;
			IL_00f2:
				goto __obf_state_595_2;
			IL_015f:
				goto __obf_state_595_23;
			IL_052b:
				goto __obf_state_595_19;
			IL_02c1:
				goto __obf_state_595_35;
			IL_0520:
				goto __obf_state_595_52;
			IL_02ff:
				goto __obf_state_595_20;
			IL_071e:
				goto __obf_state_595_24;
			IL_02a0:
				goto __obf_state_595_47;
			IL_0856:
				goto __obf_state_595_6;
			IL_0825:
				goto __obf_state_595_30;
			IL_0536:
				goto __obf_state_595_25;


		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			uint num2 = default;
			while (true)
			{
				int num = 23;
				while (true)
				{
					switch (num)
					{
					case 47:
						((Cfg.Pvparena.CCommon)(this)).ShopLevel4WinCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						num = ((num2 == (uint)(136)) ? 19 : 35);
						continue;
					case 32:
						num = ((num2 == (uint)152) ? 36 : 40);
						continue;
					case 8:
						num = ((num2 != (uint)ExprUtility.Multiply((-1283068237), (-1515113008))) ? 61 : 45);
						continue;
					case 35:
						if (num2 != (uint)(146))
						{
							goto IL_074b;
						}
						num = 12;
						continue;
					case 11:
						num = ((num2 <= (uint)(146)) ? 17 : 32);
						continue;
					case 50:
						((Cfg.Pvparena.CCommon)(this)).TicketITemCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 42:
						((Cfg.Pvparena.CCommon)(this)).MaxWinCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 56:
						((Cfg.Pvparena.CCommon)(this)).BuyTicketItemID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 39:
						((Cfg.Pvparena.CCommon)(this)).ShopLevel3WinCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						if (num2 != (uint)90)
						{
							goto IL_074b;
						}
						num = 49;
						continue;
					case 55:
						num = ((num2 <= (uint)(130)) ? 8 : 11);
						continue;
					case 13:
						((Cfg.Pvparena.CCommon)(this)).InitAttributePoint = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((Cfg.Pvparena.CCommon)(this)).BuyTicketItemCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						((Cfg.Pvparena.CCommon)(this)).WinReward = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 49:
						((Cfg.Pvparena.CCommon)(this)).BattleField = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 58:
						((Cfg.Pvparena.CCommon)(this)).ExtraAttributePoint = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if (num2 == (uint)(2107430259 ^ 0x7D9CD543))
						{
							num = 24;
							continue;
						}
						goto IL_074b;
					case 3:
						((Cfg.Pvparena.CCommon)(this)).ShopLevel2WinCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 != (uint)ExprUtility.Xor((-110743789), (-110743613))) ? 22 : 64);
						continue;
					case 12:
						((Cfg.Pvparena.CCommon)(this)).DefaultCellBoxIDList = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 52:
						((Cfg.Pvparena.CCommon)(this)).BattleAddPerception = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						((Cfg.Pvparena.CCommon)(this)).FreeTicket = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						num = ((num2 != (uint)80) ? 15 : 47);
						continue;
					case 62:
						num = ((num2 != (uint)64) ? 59 : 3);
						continue;
					case 61:
						num = ((num2 == (uint)(120)) ? 30 : 0);
						continue;
					case 37:
						num = ((num2 == (uint)98) ? 44 : 14);
						continue;
					case 24:
						((Cfg.Pvparena.CCommon)(this)).DefaultCellBoxID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 27:
						num = ((num2 == (uint)192) ? 51 : 20);
						continue;
					case 53:
						num = ((num2 == (uint)176) ? 56 : 31);
						continue;
					case 1:
						num = ((num2 > (uint)72) ? 48 : 65);
						continue;
					case 29:
						((Cfg.Pvparena.CCommon)(this)).BattleAddWillPower = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 59:
						if (num2 != (uint)72)
						{
							goto IL_074b;
						}
						num = 39;
						continue;
					case 33:
						num = ((num2 > (uint)(200)) ? 6 : 27);
						continue;
					case 30:
						((Cfg.Pvparena.CCommon)(this)).RandomStyle = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)104) ? 46 : 21);
						continue;
					case 57:
						num = ((num2 <= (uint)(24)) ? 43 : 26);
						continue;
					case 60:
						((Cfg.Pvparena.CCommon)(this)).CellBoxTeamName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 23:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 54;
						continue;
					case 26:
						num = ((num2 != (uint)32) ? 28 : 29);
						continue;
					case 43:
						num = ((num2 == (uint)8) ? 42 : 41);
						continue;
					case 41:
						num = ((num2 != (uint)16) ? 18 : 13);
						continue;
					case 5:
						num = ((num2 == (uint)ExprUtility.Add((1479648651), (-1479648483))) ? 50 : 53);
						continue;
					case 25:
						((Cfg.Pvparena.CCommon)(this)).BattleAddLogic = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						num = ((num2 > (uint)(2107430259 ^ 0x7D9CD543)) ? 1 : 57);
						continue;
					case 31:
						if (num2 == (uint)184)
						{
							num = 4;
							continue;
						}
						goto IL_074b;
					case 22:
						if (num2 == (uint)ExprUtility.Add((44239451), (-44239235)))
						{
							num = 34;
							continue;
						}
						goto IL_074b;
					case 36:
						((Cfg.Pvparena.CCommon)(this)).LoseReward = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 64:
						((Cfg.Pvparena.CCommon)(this)).TotalScheduleCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if (num2 == (uint)(130))
						{
							num = 60;
							continue;
						}
						goto IL_074b;
					case 44:
						((Cfg.Pvparena.CCommon)(this)).BattleTeamName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 18:
						if (num2 != (uint)(24))
						{
							goto IL_074b;
						}
						num = 25;
						continue;
					case 65:
						num = ((num2 == (uint)56) ? 58 : 62);
						continue;
					case 45:
						((Cfg.Pvparena.CCommon)(this)).AttributePointValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 46:
						num = ((num2 > (uint)160) ? 63 : 55);
						continue;
					case 20:
						if (num2 == (uint)(200))
						{
							num = 16;
							continue;
						}
						goto IL_074b;
					case 38:
						((Cfg.Pvparena.CCommon)(this)).InitialLosePoint = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 51:
						((Cfg.Pvparena.CCommon)(this)).MaxStyleRefreshCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 63:
						num = ((num2 <= (uint)184) ? 5 : 33);
						continue;
					case 34:
						((Cfg.Pvparena.CCommon)(this)).StrategyCountdown = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 40:
						if (num2 == (uint)160)
						{
							num = 2;
							continue;
						}
						goto IL_074b;
					case 48:
						num = ((num2 > (uint)90) ? 37 : 10);
						continue;
					case 28:
						num = ((num2 != (uint)ExprUtility.Add((878968331), (-878968291))) ? 7 : 52);
						continue;
					case 2:
						((Cfg.Pvparena.CCommon)(this)).TicketItemID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						{
							if (num2 == (uint)104)
							{
								num = 38;
								continue;
							}
							goto IL_074b;
						}
						IL_074b:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
