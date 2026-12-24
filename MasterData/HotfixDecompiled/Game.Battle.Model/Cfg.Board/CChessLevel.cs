namespace Cfg.Board
{
	public sealed class CChessLevel : IMessage<CChessLevel>, IMessage, IEquatable<CChessLevel>, IDeepCloneable<CChessLevel>, IBufferMessage
	{
		private static readonly MessageParser<CChessLevel> _parser = new MessageParser<CChessLevel>(() => new CChessLevel());

		private UnknownFieldSet _unknownFields;

		public const int ChessLevelFieldNumber = 1;

		private int chessLevel_;

		public const int BaseInfoFieldNumber = 2;

		private CChessInfo baseInfo_;

		public const int StarFieldNumber = 3;

		private int star_;

		public const int CultivateShopExchangeItemIdFieldNumber = 4;

		private int cultivateShopExchangeItemId_;

		public const int CultivateShopExchangeItemCountFieldNumber = 5;

		private int cultivateShopExchangeItemCount_;

		public const int ArenaShopExchangeItemIdFieldNumber = 6;

		private int arenaShopExchangeItemId_;

		public const int ArenaShopExchangeItemCountFieldNumber = 7;

		private int arenaShopExchangeItemCount_;

		public const int EnergyCostFieldNumber = 8;

		private int energyCost_;

		[DebuggerNonUserCode]
		public static MessageParser<CChessLevel> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgBoardReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Board.CChessLevel.Descriptor;

		[DebuggerNonUserCode]
		public int ChessLevel
		{
			get
			{
				return chessLevel_;
			}
			set
			{
				chessLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CChessInfo BaseInfo
		{
			get
			{
				return baseInfo_;
			}
			set
			{
				baseInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Star
		{
			get
			{
				return star_;
			}
			set
			{
				star_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CultivateShopExchangeItemId
		{
			get
			{
				return cultivateShopExchangeItemId_;
			}
			set
			{
				cultivateShopExchangeItemId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CultivateShopExchangeItemCount
		{
			get
			{
				return cultivateShopExchangeItemCount_;
			}
			set
			{
				cultivateShopExchangeItemCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ArenaShopExchangeItemId
		{
			get
			{
				return arenaShopExchangeItemId_;
			}
			set
			{
				arenaShopExchangeItemId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ArenaShopExchangeItemCount
		{
			get
			{
				return arenaShopExchangeItemCount_;
			}
			set
			{
				arenaShopExchangeItemCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int EnergyCost
		{
			get
			{
				return energyCost_;
			}
			set
			{
				energyCost_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CChessLevel()
		{
		}

		[DebuggerNonUserCode]
		public CChessLevel(CChessLevel other)
		{
			int num = 0;
			CChessLevel cChessLevel2 = default;
			CChessLevel cChessLevel = default;
			object obj = default;
			while (true)
			{
				CChessLevel cChessLevel3;
				object obj2;
				switch (num)
				{
				case 2:
					cChessLevel3 = cChessLevel2;
					obj2 = null;
					goto IL_006c;
				case 3:
					cChessLevel3 = cChessLevel2;
					obj2 = ((Cfg.Board.CChessInfo)(other.baseInfo_)).Clone();
					goto IL_006c;
				default:
					this..ctor();
					chessLevel_ = other.chessLevel_;
					if (other.baseInfo_ == null)
					{
						cChessLevel2 = this;
						num = 2;
					}
					else
					{
						cChessLevel2 = this;
						num = 3;
					}
					break;
				case 1:
					{
						cChessLevel.baseInfo_ = (CChessInfo)obj;
						star_ = other.star_;
						cultivateShopExchangeItemId_ = other.cultivateShopExchangeItemId_;
						cultivateShopExchangeItemCount_ = other.cultivateShopExchangeItemCount_;
						arenaShopExchangeItemId_ = other.arenaShopExchangeItemId_;
						arenaShopExchangeItemCount_ = other.arenaShopExchangeItemCount_;
						energyCost_ = other.energyCost_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_006c:
					obj = obj2;
					cChessLevel = cChessLevel3;
					num = 1;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public CChessLevel Clone()
		{
			return new CChessLevel(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Board.CChessLevel)(this)).Equals((Cfg.Board.CChessLevel)(other as CChessLevel));
		}

		[DebuggerNonUserCode]
		public bool Equals(CChessLevel other)
		{
			int num = ((other != null) ? 19 : 17);
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)(0) != 0;
				case 12:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Board.CChessLevel)(this)).CultivateShopExchangeItemCount == ((Cfg.Board.CChessLevel)(other)).CultivateShopExchangeItemCount) ? 6 : 0);
					break;
				case 16:
					num = ((((Cfg.Board.CChessLevel)(this)).ArenaShopExchangeItemCount == ((Cfg.Board.CChessLevel)(other)).ArenaShopExchangeItemCount) ? 7 : 11);
					break;
				case 5:
					return (byte)(0) != 0;
				case 13:
					num = (object.Equals(((Cfg.Board.CChessLevel)(this)).BaseInfo, ((Cfg.Board.CChessLevel)(other)).BaseInfo) ? 14 : 8);
					break;
				case 11:
					return (byte)(0) != 0;
				case 15:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 18:
					num = ((((Cfg.Board.CChessLevel)(this)).CultivateShopExchangeItemId != ((Cfg.Board.CChessLevel)(other)).CultivateShopExchangeItemId) ? 9 : 4);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((Cfg.Board.CChessLevel)(this)).ChessLevel != ((Cfg.Board.CChessLevel)(other)).ChessLevel) ? 1 : 13);
					break;
				case 6:
					num = ((((Cfg.Board.CChessLevel)(this)).ArenaShopExchangeItemId != ((Cfg.Board.CChessLevel)(other)).ArenaShopExchangeItemId) ? 3 : 16);
					break;
				case 14:
					num = ((((Cfg.Board.CChessLevel)(this)).Star == ((Cfg.Board.CChessLevel)(other)).Star) ? 18 : 12);
					break;
				case 7:
					num = ((((Cfg.Board.CChessLevel)(this)).EnergyCost == ((Cfg.Board.CChessLevel)(other)).EnergyCost) ? 10 : 5);
					break;
				case 19:
					num = ((other != this) ? 2 : 15);
					break;
				case 8:
					return (byte)(0) != 0;
				case 10:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Board.CChessLevel)(this)).ChessLevel != 0)
					{
						num = 9;
						continue;
					}
					goto IL_017b;
				case 12:
					if (((Cfg.Board.CChessLevel)(this)).CultivateShopExchangeItemId != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0251;
				case 14:
					if (((Cfg.Board.CChessLevel)(this)).ArenaShopExchangeItemId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0125;
				case 5:
					num2 ^= ((Cfg.Board.CChessLevel)(this)).CultivateShopExchangeItemCount.GetHashCode();
					goto IL_01c9;
				case 7:
					num2 ^= ((Cfg.Board.CChessLevel)(this)).ArenaShopExchangeItemCount.GetHashCode();
					goto IL_00b7;
				case 6:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 15:
					if (((Cfg.Board.CChessLevel)(this)).ArenaShopExchangeItemCount != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00b7;
				case 0:
					num2 ^= ((Cfg.Board.CChessLevel)(this)).ArenaShopExchangeItemId.GetHashCode();
					goto IL_0125;
				case 3:
					if (((Cfg.Board.CChessLevel)(this)).EnergyCost != 0)
					{
						num = 16;
						continue;
					}
					goto IL_0170;
				case 10:
					if (((Cfg.Board.CChessLevel)(this)).CultivateShopExchangeItemCount != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01c9;
				case 2:
					if (((Cfg.Board.CChessLevel)(this)).Star != 0)
					{
						num = 1;
						continue;
					}
					goto IL_021a;
				case 11:
					num2 ^= ((Cfg.Board.CChessLevel)(this)).BaseInfo.GetHashCode();
					goto IL_028f;
				case 13:
					if (baseInfo_ != null)
					{
						num = 11;
						continue;
					}
					goto IL_028f;
				case 17:
					num2 = ExprUtility.Xor((num2), (((Cfg.Board.CChessLevel)(this)).CultivateShopExchangeItemId.GetHashCode()));
					goto IL_0251;
				case 16:
					num2 ^= ((Cfg.Board.CChessLevel)(this)).EnergyCost.GetHashCode();
					goto IL_0170;
				case 1:
					num2 ^= ((Cfg.Board.CChessLevel)(this)).Star.GetHashCode();
					goto IL_021a;
				case 9:
					{
						num2 ^= ((Cfg.Board.CChessLevel)(this)).ChessLevel.GetHashCode();
						goto IL_017b;
					}
					IL_028f:
					num = 2;
					continue;
					IL_0125:
					num = 15;
					continue;
					IL_021a:
					num = 12;
					continue;
					IL_017b:
					num = 13;
					continue;
					IL_0170:
					num = 6;
					continue;
					IL_0251:
					num = 10;
					continue;
					IL_00b7:
					num = 3;
					continue;
					IL_01c9:
					num = 14;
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
						goto __obf_state_1406_default;
			__obf_state_1406_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CChessLevel)(this)).EnergyCost));
				goto IL_01cb;
			__obf_state_1406_8:
				if (((Cfg.Board.CChessLevel)(this)).EnergyCost != 0)
				{
					goto __obf_state_1406_1;
				}
				goto IL_01cb;
			__obf_state_1406_14:
				if (((Cfg.Board.CChessLevel)(this)).Star != 0)
				{
					goto __obf_state_1406_0;
				}
				goto IL_00a2;
			__obf_state_1406_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CChessLevel)(this)).ChessLevel));
				goto IL_015f;
			__obf_state_1406_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CChessLevel)(this)).ArenaShopExchangeItemCount));
				goto IL_016a;
			__obf_state_1406_15:
				if (((Cfg.Board.CChessLevel)(this)).ArenaShopExchangeItemCount != 0)
				{
					goto __obf_state_1406_4;
				}
				goto IL_016a;
			__obf_state_1406_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CChessLevel)(this)).CultivateShopExchangeItemCount));
				goto IL_01a3;
			__obf_state_1406_6:
				if (((Cfg.Board.CChessLevel)(this)).CultivateShopExchangeItemId != 0)
				{
					goto __obf_state_1406_9;
				}
				goto IL_008c;
			__obf_state_1406_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Board.CChessLevel)(this)).BaseInfo));
				goto IL_0281;
			__obf_state_1406_12:
				if (_unknownFields != null)
				{
					goto __obf_state_1406_5;
				}
				return;
			__obf_state_1406_default:
				if (((Cfg.Board.CChessLevel)(this)).ChessLevel != 0)
				{
					goto __obf_state_1406_2;
				}
				goto IL_015f;
			__obf_state_1406_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CChessLevel)(this)).Star));
				goto IL_00a2;
			__obf_state_1406_10:
				if (((Cfg.Board.CChessLevel)(this)).CultivateShopExchangeItemCount != 0)
				{
					goto __obf_state_1406_16;
				}
				goto IL_01a3;
			__obf_state_1406_13:
				if (((Cfg.Board.CChessLevel)(this)).ArenaShopExchangeItemId != 0)
				{
					goto __obf_state_1406_17;
				}
				goto IL_0059;
			__obf_state_1406_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1406_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CChessLevel)(this)).ArenaShopExchangeItemId));
				goto IL_0059;
			__obf_state_1406_7:
				if (baseInfo_ != null)
				{
					goto __obf_state_1406_11;
				}
				goto IL_0281;
			__obf_state_1406_9:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CChessLevel)(this)).CultivateShopExchangeItemId));
					goto IL_008c;
				}
			IL_015f:
				goto __obf_state_1406_7;
			IL_0059:
				goto __obf_state_1406_15;
			IL_00a2:
				goto __obf_state_1406_6;
			IL_0281:
				goto __obf_state_1406_14;
			IL_008c:
				goto __obf_state_1406_10;
			IL_01a3:
				goto __obf_state_1406_13;
			IL_01cb:
				goto __obf_state_1406_12;
			IL_016a:
				goto __obf_state_1406_8;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Board.CChessLevel)(this)).ChessLevel));
					goto IL_014d;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Board.CChessLevel)(this)).CultivateShopExchangeItemId));
					goto IL_0093;
				case 1:
					if (baseInfo_ != null)
					{
						num = 14;
						continue;
					}
					goto IL_00dc;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Board.CChessLevel)(this)).ArenaShopExchangeItemId))))));
					goto IL_035b;
				case 7:
					if (((Cfg.Board.CChessLevel)(this)).ArenaShopExchangeItemCount != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0289;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Board.CChessLevel)(this)).EnergyCost))));
					goto IL_00e7;
				case 8:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Board.CChessLevel)(this)).Star))));
					goto IL_01ec;
				case 5:
					if (((Cfg.Board.CChessLevel)(this)).EnergyCost != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00e7;
				case 10:
					if (((Cfg.Board.CChessLevel)(this)).Star != 0)
					{
						num = 8;
						continue;
					}
					goto IL_01ec;
				case 9:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 16:
					if (((Cfg.Board.CChessLevel)(this)).CultivateShopExchangeItemId != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0093;
				case 13:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 12:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Board.CChessLevel)(this)).ArenaShopExchangeItemCount))));
					goto IL_0289;
				case 3:
					if (((Cfg.Board.CChessLevel)(this)).ArenaShopExchangeItemId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_035b;
				default:
					num2 = 0;
					if (((Cfg.Board.CChessLevel)(this)).ChessLevel != 0)
					{
						num = 17;
						continue;
					}
					goto IL_014d;
				case 15:
					if (((Cfg.Board.CChessLevel)(this)).CultivateShopExchangeItemCount != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0158;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Board.CChessLevel)(this)).CultivateShopExchangeItemCount))));
					goto IL_0158;
				case 14:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Board.CChessLevel)(this)).BaseInfo));
						goto IL_00dc;
					}
					IL_0158:
					num = 3;
					continue;
					IL_035b:
					num = 7;
					continue;
					IL_014d:
					num = 1;
					continue;
					IL_00dc:
					num = 10;
					continue;
					IL_0093:
					num = 15;
					continue;
					IL_01ec:
					num = 16;
					continue;
					IL_00e7:
					num = 13;
					continue;
					IL_0289:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CChessLevel other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1407_default;
			__obf_state_1407_13:
				((Cfg.Board.CChessLevel)(this)).ChessLevel = (((Cfg.Board.CChessLevel)(other)).ChessLevel);
				goto IL_00d8;
			__obf_state_1407_6:
				((Cfg.Board.CChessLevel)(this)).CultivateShopExchangeItemCount = (((Cfg.Board.CChessLevel)(other)).CultivateShopExchangeItemCount);
				goto IL_02a7;
			__obf_state_1407_8:
				((Cfg.Board.CChessLevel)(this)).ArenaShopExchangeItemCount = (((Cfg.Board.CChessLevel)(other)).ArenaShopExchangeItemCount);
				goto IL_015d;
			__obf_state_1407_14:
				((Cfg.Board.CChessLevel)(this)).BaseInfo = (Cfg.Board.CChessInfo)(new CChessInfo());
				goto IL_00ee;
			__obf_state_1407_4:
				if (other.baseInfo_ != null)
				{
					goto __obf_state_1407_18;
				}
				goto IL_01fb;
			__obf_state_1407_11:
				if (((Cfg.Board.CChessLevel)(other)).ArenaShopExchangeItemCount != 0)
				{
					goto __obf_state_1407_8;
				}
				goto IL_015d;
			__obf_state_1407_5:
				if (((Cfg.Board.CChessLevel)(other)).ArenaShopExchangeItemId != 0)
				{
					goto __obf_state_1407_15;
				}
				goto IL_01ae;
			__obf_state_1407_7:
				((Cfg.Board.CChessLevel)(this)).EnergyCost = (((Cfg.Board.CChessLevel)(other)).EnergyCost);
				goto IL_0106;
			__obf_state_1407_18:
				if (baseInfo_ == null)
				{
					goto __obf_state_1407_14;
				}
				goto IL_00ee;
			__obf_state_1407_16:
				if (((Cfg.Board.CChessLevel)(other)).CultivateShopExchangeItemId != 0)
				{
					goto __obf_state_1407_9;
				}
				goto IL_029c;
			__obf_state_1407_default:
				if (((Cfg.Board.CChessLevel)(other)).ChessLevel != 0)
				{
					goto __obf_state_1407_13;
				}
				goto IL_00d8;
			__obf_state_1407_3:
				if (((Cfg.Board.CChessLevel)(other)).CultivateShopExchangeItemCount != 0)
				{
					goto __obf_state_1407_6;
				}
				goto IL_02a7;
			__obf_state_1407_10:
				((Cfg.Board.CChessLevel)(this)).Star = (((Cfg.Board.CChessLevel)(other)).Star);
				goto IL_0111;
			__obf_state_1407_17:
				if (((Cfg.Board.CChessLevel)(other)).Star != 0)
				{
					goto __obf_state_1407_10;
				}
				goto IL_0111;
			__obf_state_1407_15:
				((Cfg.Board.CChessLevel)(this)).ArenaShopExchangeItemId = (((Cfg.Board.CChessLevel)(other)).ArenaShopExchangeItemId);
				goto IL_01ae;
			__obf_state_1407_12:
				if (((Cfg.Board.CChessLevel)(other)).EnergyCost != 0)
				{
					goto __obf_state_1407_7;
				}
				goto IL_0106;
			__obf_state_1407_1:
				((Cfg.Board.CChessInfo)(((Cfg.Board.CChessLevel)(this)).BaseInfo)).MergeFrom((Cfg.Board.CChessInfo)(((Cfg.Board.CChessLevel)(other)).BaseInfo));
				goto IL_01fb;
			__obf_state_1407_9:
				((Cfg.Board.CChessLevel)(this)).CultivateShopExchangeItemId = (((Cfg.Board.CChessLevel)(other)).CultivateShopExchangeItemId);
				goto IL_029c;
			__obf_state_1407_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01fb:
				goto __obf_state_1407_17;
			IL_0111:
				goto __obf_state_1407_16;
			IL_00ee:
				goto __obf_state_1407_1;
			IL_015d:
				goto __obf_state_1407_12;
			IL_029c:
				goto __obf_state_1407_3;
			IL_0106:
				goto __obf_state_1407_2;
			IL_02a7:
				goto __obf_state_1407_5;
			IL_01ae:
				goto __obf_state_1407_11;
			IL_00d8:
				goto __obf_state_1407_4;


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
				int num = 12;
				while (true)
				{
					switch (num)
					{
					case 1:
						num = ((num2 == (uint)ExprUtility.Add((878968331), (-878968291))) ? 9 : 3);
						continue;
					case 19:
						if (num2 != (uint)32)
						{
							goto IL_02c5;
						}
						num = 5;
						continue;
					case 17:
						((Cfg.Board.CChessLevel)(this)).ArenaShopExchangeItemId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((Cfg.Board.CChessLevel)(this)).CultivateShopExchangeItemCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						if (baseInfo_ == null)
						{
							num = 7;
							continue;
						}
						goto IL_02e6;
					case 4:
						num = ((num2 > (uint)(2107430259 ^ 0x7D9CD543)) ? 15 : 1);
						continue;
					case 7:
						((Cfg.Board.CChessLevel)(this)).BaseInfo = (Cfg.Board.CChessInfo)(new CChessInfo());
						goto IL_02e6;
					case 12:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 16;
						continue;
					case 3:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_02c5;
						}
						num = 17;
						continue;
					case 22:
						((Cfg.Board.CChessLevel)(this)).ArenaShopExchangeItemCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						num = ((num2 != (uint)56) ? 20 : 22);
						continue;
					default:
						num = ((num2 <= (uint)32) ? 6 : 4);
						continue;
					case 18:
						num = ((num2 == (uint)8) ? 11 : 8);
						continue;
					case 21:
						((Cfg.Board.CChessLevel)(this)).EnergyCost = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						if (num2 == (uint)64)
						{
							num = 21;
							continue;
						}
						goto IL_02c5;
					case 13:
						((Cfg.Board.CChessLevel)(this)).Star = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						if (num2 == (uint)18)
						{
							num = 14;
							continue;
						}
						goto IL_02c5;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((Cfg.Board.CChessLevel)(this)).BaseInfo));
						break;
					case 5:
						((Cfg.Board.CChessLevel)(this)).CultivateShopExchangeItemId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 11:
						((Cfg.Board.CChessLevel)(this)).ChessLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 <= (uint)18) ? 18 : 2);
						continue;
					case 2:
						{
							num = ((num2 != (uint)(24)) ? 19 : 13);
							continue;
						}
						IL_02c5:
						num = 10;
						continue;
						IL_02e6:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
