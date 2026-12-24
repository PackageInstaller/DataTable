namespace Vcm.Protocol
{
	public sealed class ItemMsg : IMessage<ItemMsg>, IMessage, IEquatable<ItemMsg>, IDeepCloneable<ItemMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ItemMsg> _parser = new MessageParser<ItemMsg>(() => new ItemMsg());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int CountFieldNumber = 2;

		private long count_;

		public const int ChangeCountFieldNumber = 3;

		private long changeCount_;

		public const int BagTypeFieldNumber = 4;

		private int bagType_;

		public const int PosFieldNumber = 5;

		private int pos_;

		public const int ExpiredTimeFieldNumber = 6;

		private long expiredTime_;

		public const int StateFieldNumber = 7;

		private int state_;

		public const int ChessCardFieldNumber = 21;

		private ItemChessCardMsg chessCard_;

		[DebuggerNonUserCode]
		public static MessageParser<ItemMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[17];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ItemMsg.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long Count
		{
			get
			{
				return count_;
			}
			set
			{
				count_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long ChangeCount
		{
			get
			{
				return changeCount_;
			}
			set
			{
				changeCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BagType
		{
			get
			{
				return bagType_;
			}
			set
			{
				bagType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Pos
		{
			get
			{
				return pos_;
			}
			set
			{
				pos_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long ExpiredTime
		{
			get
			{
				return expiredTime_;
			}
			set
			{
				expiredTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int State
		{
			get
			{
				return state_;
			}
			set
			{
				state_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ItemChessCardMsg ChessCard
		{
			get
			{
				return chessCard_;
			}
			set
			{
				chessCard_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ItemMsg()
		{
		}

		[DebuggerNonUserCode]
		public ItemMsg(ItemMsg other)
		{
			int num = 1;
			ItemMsg itemMsg3 = default;
			ItemMsg itemMsg = default;
			object obj = default;
			while (true)
			{
				ItemMsg itemMsg2;
				object obj2;
				switch (num)
				{
				case 2:
					itemMsg2 = itemMsg3;
					obj2 = null;
					goto IL_00c0;
				case 0:
					itemMsg2 = itemMsg3;
					obj2 = ((ItemChessCardMsg)(other.chessCard_)).Clone();
					goto IL_00c0;
				case 3:
					{
						itemMsg.chessCard_ = (ItemChessCardMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00c0:
					obj = obj2;
					itemMsg = itemMsg2;
					num = 3;
					continue;
				}
				this..ctor();
				id_ = other.id_;
				count_ = other.count_;
				changeCount_ = other.changeCount_;
				bagType_ = other.bagType_;
				pos_ = other.pos_;
				expiredTime_ = other.expiredTime_;
				state_ = other.state_;
				if (other.chessCard_ == null)
				{
					itemMsg3 = this;
					num = 2;
				}
				else
				{
					itemMsg3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ItemMsg Clone()
		{
			return new ItemMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ItemMsg)(this)).Equals((ItemMsg)(other as ItemMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ItemMsg other)
		{
			int num = ((other == null) ? 9 : 8);
			while (true)
			{
				switch (num)
				{
				case 14:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 8:
					num = ((other != this) ? 7 : 18);
					break;
				case 4:
					return (byte)(0) != 0;
				case 19:
					return (byte)(0) != 0;
				case 18:
					return (byte)(1) != 0;
				case 12:
					num = ((((ItemMsg)(this)).Pos == ((ItemMsg)(other)).Pos) ? 0 : 4);
					break;
				case 11:
					num = ((((ItemMsg)(this)).Count == ((ItemMsg)(other)).Count) ? 16 : 13);
					break;
				case 13:
					return (byte)(0) != 0;
				case 7:
					num = ((((ItemMsg)(this)).Id != ((ItemMsg)(other)).Id) ? 14 : 11);
					break;
				case 15:
					num = (object.Equals(((ItemMsg)(this)).ChessCard, ((ItemMsg)(other)).ChessCard) ? 5 : 19);
					break;
				case 16:
					num = ((((ItemMsg)(this)).ChangeCount != ((ItemMsg)(other)).ChangeCount) ? 2 : 17);
					break;
				case 2:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 17:
					num = ((((ItemMsg)(this)).BagType == ((ItemMsg)(other)).BagType) ? 12 : 10);
					break;
				case 6:
					num = ((((ItemMsg)(this)).State == ((ItemMsg)(other)).State) ? 15 : 3);
					break;
				case 0:
					num = ((((ItemMsg)(this)).ExpiredTime != ((ItemMsg)(other)).ExpiredTime) ? 1 : 6);
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 16;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (((ItemMsg)(this)).Pos != 0)
					{
						num = 10;
						continue;
					}
					goto IL_00aa;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ItemMsg)(this)).Id != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0123;
				case 10:
					num2 ^= ((ItemMsg)(this)).Pos.GetHashCode();
					goto IL_00aa;
				case 0:
					num2 ^= ((ItemMsg)(this)).Count.GetHashCode();
					goto IL_0181;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (((ItemMsg)(this)).Count != 0L)
					{
						num = 0;
						continue;
					}
					goto IL_0181;
				case 13:
					num2 ^= ((ItemMsg)(this)).ChessCard.GetHashCode();
					goto IL_0118;
				case 15:
					num2 ^= ((ItemMsg)(this)).Id.GetHashCode();
					goto IL_0123;
				case 11:
					if (((ItemMsg)(this)).ExpiredTime != 0L)
					{
						num = 12;
						continue;
					}
					goto IL_01f7;
				case 6:
					num2 ^= ((ItemMsg)(this)).State.GetHashCode();
					goto IL_0270;
				case 12:
					num2 ^= ((ItemMsg)(this)).ExpiredTime.GetHashCode();
					goto IL_01f7;
				case 1:
					if (chessCard_ != null)
					{
						num = 13;
						continue;
					}
					goto IL_0118;
				case 17:
					if (((ItemMsg)(this)).BagType != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0265;
				case 8:
					num2 ^= ((ItemMsg)(this)).BagType.GetHashCode();
					goto IL_0265;
				case 14:
					num2 ^= ((ItemMsg)(this)).ChangeCount.GetHashCode();
					goto IL_01d2;
				case 3:
					if (((ItemMsg)(this)).ChangeCount != 0L)
					{
						num = 14;
						continue;
					}
					goto IL_01d2;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 7:
					{
						if (((ItemMsg)(this)).State != 0)
						{
							num = 6;
							continue;
						}
						goto IL_0270;
					}
					IL_0181:
					num = 3;
					continue;
					IL_01d2:
					num = 17;
					continue;
					IL_0265:
					num = 9;
					continue;
					IL_00aa:
					num = 11;
					continue;
					IL_0270:
					num = 1;
					continue;
					IL_0123:
					num = 5;
					continue;
					IL_01f7:
					num = 7;
					continue;
					IL_0118:
					num = 2;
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
						goto __obf_state_68_default;
			__obf_state_68_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ItemMsg)(this)).BagType));
				goto IL_00a1;
			__obf_state_68_12:
				if (((ItemMsg)(this)).State != 0)
				{
					goto __obf_state_68_7;
				}
				goto IL_0061;
			__obf_state_68_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ItemMsg)(this)).ChessCard));
				goto IL_015d;
			__obf_state_68_9:
				if (((ItemMsg)(this)).Pos != 0)
				{
					goto __obf_state_68_13;
				}
				goto IL_02b9;
			__obf_state_68_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ItemMsg)(this)).Pos));
				goto IL_02b9;
			__obf_state_68_2:
				if (((ItemMsg)(this)).BagType != 0)
				{
					goto __obf_state_68_8;
				}
				goto IL_00a1;
			__obf_state_68_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ItemMsg)(this)).Id));
				goto IL_02e2;
			__obf_state_68_default:
				if (((ItemMsg)(this)).Id != 0)
				{
					goto __obf_state_68_15;
				}
				goto IL_02e2;
			__obf_state_68_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ItemMsg)(this)).ChangeCount));
				goto IL_00bb;
			__obf_state_68_17:
				if (((ItemMsg)(this)).ExpiredTime != 0L)
				{
					goto __obf_state_68_10;
				}
				goto IL_01a5;
			__obf_state_68_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ItemMsg)(this)).State));
				goto IL_0061;
			__obf_state_68_14:
				if (_unknownFields != null)
				{
					goto __obf_state_68_4;
				}
				return;
			__obf_state_68_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ItemMsg)(this)).ExpiredTime));
				goto IL_01a5;
			__obf_state_68_1:
				if (chessCard_ != null)
				{
					goto __obf_state_68_3;
				}
				goto IL_015d;
			__obf_state_68_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_68_11:
				if (((ItemMsg)(this)).Count != 0L)
				{
					goto __obf_state_68_0;
				}
				goto IL_0252;
			__obf_state_68_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ItemMsg)(this)).Count));
				goto IL_0252;
			__obf_state_68_16:
				{
					if (((ItemMsg)(this)).ChangeCount != 0L)
					{
						goto __obf_state_68_6;
					}
					goto IL_00bb;
				}
			IL_02b9:
				goto __obf_state_68_17;
			IL_0252:
				goto __obf_state_68_16;
			IL_015d:
				goto __obf_state_68_14;
			IL_01a5:
				goto __obf_state_68_12;
			IL_00bb:
				goto __obf_state_68_2;
			IL_00a1:
				goto __obf_state_68_9;
			IL_02e2:
				goto __obf_state_68_11;
			IL_0061:
				goto __obf_state_68_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (((ItemMsg)(this)).ExpiredTime != 0L)
					{
						num = 16;
						continue;
					}
					goto IL_02d0;
				case 3:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ItemMsg)(this)).Id))));
					goto IL_02e6;
				default:
					num2 = 0;
					if (((ItemMsg)(this)).Id != 0)
					{
						num = 3;
						continue;
					}
					goto IL_02e6;
				case 8:
					if (((ItemMsg)(this)).State != 0)
					{
						num = 15;
						continue;
					}
					goto IL_02c5;
				case 9:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((ItemMsg)(this)).ChangeCount));
					goto IL_0179;
				case 17:
					if (chessCard_ != null)
					{
						num = 13;
						continue;
					}
					goto IL_0156;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ItemMsg)(this)).BagType));
					goto IL_00b6;
				case 6:
					if (((ItemMsg)(this)).ChangeCount != 0L)
					{
						num = 2;
						continue;
					}
					goto IL_0179;
				case 10:
					if (((ItemMsg)(this)).Pos != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00c1;
				case 16:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt64Size((((ItemMsg)(this)).ExpiredTime))));
					goto IL_02d0;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ItemMsg)(this)).Pos));
					goto IL_00c1;
				case 14:
					if (((ItemMsg)(this)).Count != 0L)
					{
						num = 7;
						continue;
					}
					goto IL_0056;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt64Size((((ItemMsg)(this)).Count))));
					goto IL_0056;
				case 15:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ItemMsg)(this)).State));
					goto IL_02c5;
				case 13:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((ItemMsg)(this)).ChessCard));
					goto IL_0156;
				case 0:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 1:
					{
						if (((ItemMsg)(this)).BagType != 0)
						{
							num = 12;
							continue;
						}
						goto IL_00b6;
					}
					IL_02c5:
					num = 17;
					continue;
					IL_0056:
					num = 6;
					continue;
					IL_02d0:
					num = 8;
					continue;
					IL_00c1:
					num = 11;
					continue;
					IL_00b6:
					num = 10;
					continue;
					IL_02e6:
					num = 14;
					continue;
					IL_0156:
					num = 0;
					continue;
					IL_0179:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ItemMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_69_default;
			__obf_state_69_14:
				((ItemMsg)(this)).BagType = (((ItemMsg)(other)).BagType);
				goto IL_01c8;
			__obf_state_69_10:
				if (((ItemMsg)(other)).ChangeCount != 0L)
				{
					goto __obf_state_69_16;
				}
				goto IL_01f3;
			__obf_state_69_17:
				((ItemChessCardMsg)(((ItemMsg)(this)).ChessCard)).MergeFrom((ItemChessCardMsg)(((ItemMsg)(other)).ChessCard));
				goto IL_020b;
			__obf_state_69_3:
				((ItemMsg)(this)).Count = (((ItemMsg)(other)).Count);
				goto IL_0294;
			__obf_state_69_13:
				if (((ItemMsg)(other)).Pos != 0)
				{
					goto __obf_state_69_18;
				}
				goto IL_0112;
			__obf_state_69_7:
				if (other.chessCard_ != null)
				{
					goto __obf_state_69_5;
				}
				goto IL_020b;
			__obf_state_69_default:
				if (((ItemMsg)(other)).Id != 0)
				{
					goto __obf_state_69_11;
				}
				goto IL_0128;
			__obf_state_69_18:
				((ItemMsg)(this)).Pos = (((ItemMsg)(other)).Pos);
				goto IL_0112;
			__obf_state_69_6:
				if (((ItemMsg)(other)).Count != 0L)
				{
					goto __obf_state_69_3;
				}
				goto IL_0294;
			__obf_state_69_15:
				if (((ItemMsg)(other)).State != 0)
				{
					goto __obf_state_69_0;
				}
				goto IL_025f;
			__obf_state_69_8:
				if (((ItemMsg)(other)).BagType != 0)
				{
					goto __obf_state_69_14;
				}
				goto IL_01c8;
			__obf_state_69_4:
				((ItemMsg)(this)).ExpiredTime = (((ItemMsg)(other)).ExpiredTime);
				goto IL_00ef;
			__obf_state_69_5:
				if (chessCard_ == null)
				{
					goto __obf_state_69_1;
				}
				goto IL_019f;
			__obf_state_69_16:
				((ItemMsg)(this)).ChangeCount = (((ItemMsg)(other)).ChangeCount);
				goto IL_01f3;
			__obf_state_69_11:
				((ItemMsg)(this)).Id = (((ItemMsg)(other)).Id);
				goto IL_0128;
			__obf_state_69_9:
				if (((ItemMsg)(other)).ExpiredTime != 0L)
				{
					goto __obf_state_69_4;
				}
				goto IL_00ef;
			__obf_state_69_1:
				((ItemMsg)(this)).ChessCard = (ItemChessCardMsg)(new ItemChessCardMsg());
				goto IL_019f;
			__obf_state_69_0:
				((ItemMsg)(this)).State = (((ItemMsg)(other)).State);
				goto IL_025f;
			__obf_state_69_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0294:
				goto __obf_state_69_10;
			IL_019f:
				goto __obf_state_69_17;
			IL_00ef:
				goto __obf_state_69_15;
			IL_020b:
				goto __obf_state_69_2;
			IL_025f:
				goto __obf_state_69_7;
			IL_01c8:
				goto __obf_state_69_13;
			IL_0128:
				goto __obf_state_69_6;
			IL_01f3:
				goto __obf_state_69_8;
			IL_0112:
				goto __obf_state_69_9;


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
				int num = 10;
				while (true)
				{
					switch (num)
					{
					case 15:
						num = ((num2 != (uint)8) ? 9 : 12);
						continue;
					case 22:
						((ItemMsg)(this)).ExpiredTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 19:
						((ItemMsg)(this)).State = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						((ItemMsg)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						num = ((num2 == (uint)(24)) ? 14 : 4);
						continue;
					case 14:
						((ItemMsg)(this)).ChangeCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 8:
						if (chessCard_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_02a7;
					case 10:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 18;
						continue;
					case 13:
						num = ((num2 == (uint)56) ? 19 : 6);
						continue;
					case 2:
						num = ((num2 <= (uint)16) ? 15 : 21);
						continue;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						if (num2 != (uint)170)
						{
							goto IL_0311;
						}
						num = 8;
						continue;
					case 16:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ItemMsg)(this)).ChessCard));
						break;
					case 3:
						((ItemMsg)(this)).ChessCard = (ItemChessCardMsg)(new ItemChessCardMsg());
						goto IL_02a7;
					case 0:
						num = ((num2 == (uint)(40)) ? 17 : 20);
						continue;
					case 5:
						num = ((num2 > (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 13 : 0);
						continue;
					case 4:
						if (num2 == (uint)32)
						{
							num = 1;
							continue;
						}
						goto IL_0311;
					case 9:
						if (num2 != (uint)16)
						{
							goto IL_0311;
						}
						num = 11;
						continue;
					default:
						num = ((num2 <= (uint)32) ? 2 : 5);
						continue;
					case 17:
						((ItemMsg)(this)).Pos = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_0311;
						}
						num = 22;
						continue;
					case 1:
						((ItemMsg)(this)).BagType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						{
							((ItemMsg)(this)).Count = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
							break;
						}
						IL_0311:
						num = 7;
						continue;
						IL_02a7:
						num = 16;
						continue;
					}
					break;
				}
			}
		}
	}
}
