namespace Vcm.Protocol
{
	public sealed class ChessCardShopInfo : IMessage<ChessCardShopInfo>, IMessage, IEquatable<ChessCardShopInfo>, IDeepCloneable<ChessCardShopInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ChessCardShopInfo> _parser = new MessageParser<ChessCardShopInfo>(() => new ChessCardShopInfo());

		private UnknownFieldSet _unknownFields;

		public const int LevelFieldNumber = 1;

		private int level_;

		public const int RefreshCountFieldNumber = 2;

		private int refreshCount_;

		public const int FansFieldNumber = 3;

		private int fans_;

		public const int PointsFieldNumber = 4;

		private int points_;

		public const int AllRefreshCountFieldNumber = 7;

		private int allRefreshCount_;

		public const int CardListFieldNumber = 11;

		private static readonly FieldCodec<ChessCardShopCardInfo> _repeated_cardList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<ChessCardShopCardInfo>)(ChessCardShopCardInfo.Parser));

		private readonly RepeatedField<ChessCardShopCardInfo> cardList_ = new RepeatedField<ChessCardShopCardInfo>();

		public const int BackpackListFieldNumber = 12;

		private static readonly FieldCodec<ChessCardShopCardInfo> _repeated_backpackList_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<ChessCardShopCardInfo>)(ChessCardShopCardInfo.Parser));

		private readonly RepeatedField<ChessCardShopCardInfo> backpackList_ = new RepeatedField<ChessCardShopCardInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<ChessCardShopInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Add((1108619749), (-1108619635))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ChessCardShopInfo.Descriptor;

		[DebuggerNonUserCode]
		public int Level
		{
			get
			{
				return level_;
			}
			set
			{
				level_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RefreshCount
		{
			get
			{
				return refreshCount_;
			}
			set
			{
				refreshCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Fans
		{
			get
			{
				return fans_;
			}
			set
			{
				fans_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Points
		{
			get
			{
				return points_;
			}
			set
			{
				points_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AllRefreshCount
		{
			get
			{
				return allRefreshCount_;
			}
			set
			{
				allRefreshCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ChessCardShopCardInfo> CardList => cardList_;

		[DebuggerNonUserCode]
		public RepeatedField<ChessCardShopCardInfo> BackpackList => backpackList_;

		[DebuggerNonUserCode]
		public ChessCardShopInfo()
		{
		}

		[DebuggerNonUserCode]
		public ChessCardShopInfo(ChessCardShopInfo other)
			: this()
		{
			level_ = other.level_;
			refreshCount_ = other.refreshCount_;
			fans_ = other.fans_;
			points_ = other.points_;
			allRefreshCount_ = other.allRefreshCount_;
			cardList_ = ((RepeatedField<ChessCardShopCardInfo>)(other.cardList_)).Clone();
			backpackList_ = ((RepeatedField<ChessCardShopCardInfo>)(other.backpackList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ChessCardShopInfo Clone()
		{
			return new ChessCardShopInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ChessCardShopInfo)(this)).Equals((ChessCardShopInfo)(other as ChessCardShopInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ChessCardShopInfo other)
		{
			int num = ((other == null) ? 14 : 4);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((((ChessCardShopInfo)(this)).Level != ((ChessCardShopInfo)(other)).Level) ? 3 : 6);
					break;
				case 9:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 6:
					num = ((((ChessCardShopInfo)(this)).RefreshCount == ((ChessCardShopInfo)(other)).RefreshCount) ? 7 : 8);
					break;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 7:
					num = ((((ChessCardShopInfo)(this)).Fans == ((ChessCardShopInfo)(other)).Fans) ? 15 : 16);
					break;
				case 13:
					num = ((!((RepeatedField<ChessCardShopCardInfo>)(cardList_)).Equals((RepeatedField<ChessCardShopCardInfo>)(other.cardList_))) ? 17 : 12);
					break;
				case 12:
					num = (((RepeatedField<ChessCardShopCardInfo>)(backpackList_)).Equals((RepeatedField<ChessCardShopCardInfo>)(other.backpackList_)) ? 10 : 1);
					break;
				case 11:
					return (byte)(1) != 0;
				case 4:
					num = ((other == this) ? 11 : 0);
					break;
				case 15:
					num = ((((ChessCardShopInfo)(this)).Points == ((ChessCardShopInfo)(other)).Points) ? 5 : 9);
					break;
				case 16:
					return (byte)(0) != 0;
				case 5:
					num = ((((ChessCardShopInfo)(this)).AllRefreshCount == ((ChessCardShopInfo)(other)).AllRefreshCount) ? 13 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 10:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((ChessCardShopInfo)(this)).Level != 0)
					{
						num = 8;
						continue;
					}
					goto IL_003e;
				case 1:
					if (((ChessCardShopInfo)(this)).Fans != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0061;
				case 7:
					if (((ChessCardShopInfo)(this)).RefreshCount != 0)
					{
						num = 0;
						continue;
					}
					goto IL_008f;
				case 6:
					if (((ChessCardShopInfo)(this)).AllRefreshCount != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0069;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ChessCardShopInfo)(this)).Points.GetHashCode()));
					goto IL_00b7;
				case 3:
					if (((ChessCardShopInfo)(this)).Points != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00b7;
				case 2:
					num2 ^= cardList_.GetHashCode();
					num2 ^= backpackList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 9:
					num2 ^= ((ChessCardShopInfo)(this)).Fans.GetHashCode();
					goto IL_0061;
				case 0:
					num2 ^= ((ChessCardShopInfo)(this)).RefreshCount.GetHashCode();
					goto IL_008f;
				case 10:
					num2 ^= ((ChessCardShopInfo)(this)).AllRefreshCount.GetHashCode();
					goto IL_0069;
				case 8:
					{
						num2 ^= ((ChessCardShopInfo)(this)).Level.GetHashCode();
						goto IL_003e;
					}
					IL_003e:
					num = 7;
					continue;
					IL_0061:
					num = 3;
					continue;
					IL_00b7:
					num = 6;
					continue;
					IL_0069:
					num = 2;
					continue;
					IL_008f:
					num = 1;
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
						goto __obf_state_227_default;
			__obf_state_227_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ChessCardShopInfo)(this)).RefreshCount));
				goto IL_0155;
			__obf_state_227_default:
				if (((ChessCardShopInfo)(this)).Level != 0)
				{
					goto __obf_state_227_6;
				}
				goto IL_010d;
			__obf_state_227_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ChessCardShopInfo)(this)).Fans));
				goto IL_01cc;
			__obf_state_227_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ChessCardShopInfo)(this)).Level));
				goto IL_010d;
			__obf_state_227_10:
				if (((ChessCardShopInfo)(this)).AllRefreshCount != 0)
				{
					goto __obf_state_227_4;
				}
				goto IL_01d7;
			__obf_state_227_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ChessCardShopInfo)(this)).Points));
				goto IL_0215;
			__obf_state_227_5:
				if (((ChessCardShopInfo)(this)).Fans != 0)
				{
					goto __obf_state_227_0;
				}
				goto IL_01cc;
			__obf_state_227_3:
				if (((ChessCardShopInfo)(this)).Points != 0)
				{
					goto __obf_state_227_9;
				}
				goto IL_0215;
			__obf_state_227_1:
				((RepeatedField<ChessCardShopCardInfo>)(cardList_)).WriteTo(ref output, (FieldCodec<ChessCardShopCardInfo>)(_repeated_cardList_codec));
				((RepeatedField<ChessCardShopCardInfo>)(backpackList_)).WriteTo(ref output, (FieldCodec<ChessCardShopCardInfo>)(_repeated_backpackList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_227_11;
				}
				return;
			__obf_state_227_7:
				if (((ChessCardShopInfo)(this)).RefreshCount != 0)
				{
					goto __obf_state_227_2;
				}
				goto IL_0155;
			__obf_state_227_11:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_227_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ChessCardShopInfo)(this)).AllRefreshCount));
					goto IL_01d7;
				}
			IL_01cc:
				goto __obf_state_227_3;
			IL_0155:
				goto __obf_state_227_5;
			IL_010d:
				goto __obf_state_227_7;
			IL_0215:
				goto __obf_state_227_10;
			IL_01d7:
				goto __obf_state_227_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (((ChessCardShopInfo)(this)).Level != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0236;
				case 1:
					if (((ChessCardShopInfo)(this)).RefreshCount != 0)
					{
						num = 0;
						continue;
					}
					goto IL_003e;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ChessCardShopInfo)(this)).Points));
					goto IL_013c;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ChessCardShopInfo)(this)).Level))));
					goto IL_0236;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ChessCardShopInfo)(this)).RefreshCount));
					goto IL_003e;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ChessCardShopInfo)(this)).AllRefreshCount));
					goto IL_01e8;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ChessCardShopInfo)(this)).Fans))));
					goto IL_01c7;
				case 8:
					if (((ChessCardShopInfo)(this)).Points != 0)
					{
						num = 11;
						continue;
					}
					goto IL_013c;
				case 7:
					if (((ChessCardShopInfo)(this)).AllRefreshCount != 0)
					{
						num = 4;
						continue;
					}
					goto IL_01e8;
				case 10:
					if (((ChessCardShopInfo)(this)).Fans != 0)
					{
						num = 2;
						continue;
					}
					goto IL_01c7;
				case 6:
					num2 = ExprUtility.Add((num2), (((RepeatedField<ChessCardShopCardInfo>)(cardList_)).CalculateSize((FieldCodec<ChessCardShopCardInfo>)(_repeated_cardList_codec))));
					num2 += ((RepeatedField<ChessCardShopCardInfo>)(backpackList_)).CalculateSize((FieldCodec<ChessCardShopCardInfo>)(_repeated_backpackList_codec));
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 9:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0236:
					num = 1;
					continue;
					IL_003e:
					num = 10;
					continue;
					IL_01c7:
					num = 8;
					continue;
					IL_01e8:
					num = 6;
					continue;
					IL_013c:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ChessCardShopInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_228_default;
			__obf_state_228_5:
				((ChessCardShopInfo)(this)).Fans = (((ChessCardShopInfo)(other)).Fans);
				goto IL_00c6;
			__obf_state_228_10:
				if (((ChessCardShopInfo)(other)).RefreshCount != 0)
				{
					goto __obf_state_228_6;
				}
				goto IL_00d1;
			__obf_state_228_default:
				if (((ChessCardShopInfo)(other)).Level != 0)
				{
					goto __obf_state_228_8;
				}
				goto IL_00dd;
			__obf_state_228_1:
				((ChessCardShopInfo)(this)).AllRefreshCount = (((ChessCardShopInfo)(other)).AllRefreshCount);
				goto IL_0174;
			__obf_state_228_3:
				((ChessCardShopInfo)(this)).Points = (((ChessCardShopInfo)(other)).Points);
				goto IL_0121;
			__obf_state_228_4:
				if (((ChessCardShopInfo)(other)).AllRefreshCount != 0)
				{
					goto __obf_state_228_1;
				}
				goto IL_0174;
			__obf_state_228_7:
				if (((ChessCardShopInfo)(other)).Points != 0)
				{
					goto __obf_state_228_3;
				}
				goto IL_0121;
			__obf_state_228_6:
				((ChessCardShopInfo)(this)).RefreshCount = (((ChessCardShopInfo)(other)).RefreshCount);
				goto IL_00d1;
			__obf_state_228_8:
				((ChessCardShopInfo)(this)).Level = (((ChessCardShopInfo)(other)).Level);
				goto IL_00dd;
			__obf_state_228_2:
				if (((ChessCardShopInfo)(other)).Fans != 0)
				{
					goto __obf_state_228_5;
				}
				goto IL_00c6;
			__obf_state_228_0:
				{
					((RepeatedField<ChessCardShopCardInfo>)(cardList_)).Add((IEnumerable<ChessCardShopCardInfo>)(other.cardList_));
					((RepeatedField<ChessCardShopCardInfo>)(backpackList_)).Add((IEnumerable<ChessCardShopCardInfo>)(other.backpackList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00c6:
				goto __obf_state_228_7;
			IL_00d1:
				goto __obf_state_228_2;
			IL_0121:
				goto __obf_state_228_4;
			IL_0174:
				goto __obf_state_228_0;
			IL_00dd:
				goto __obf_state_228_10;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 <= (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 16 : 5);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 9:
						num = ((num2 != (uint)16) ? 4 : 11);
						continue;
					case 6:
						num = ((num2 == (uint)32) ? 12 : 8);
						continue;
					case 14:
						((RepeatedField<ChessCardShopCardInfo>)(backpackList_)).AddEntriesFrom(ref input, (FieldCodec<ChessCardShopCardInfo>)(_repeated_backpackList_codec));
						break;
					case 8:
						if (num2 == (uint)56)
						{
							num = 7;
							continue;
						}
						goto IL_025c;
					case 13:
						((ChessCardShopInfo)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if (num2 == (uint)(24))
						{
							num = 10;
							continue;
						}
						goto IL_025c;
					case 10:
						((ChessCardShopInfo)(this)).Fans = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 15:
						if (num2 == (uint)98)
						{
							num = 14;
							continue;
						}
						goto IL_025c;
					case 12:
						((ChessCardShopInfo)(this)).Points = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((ChessCardShopInfo)(this)).AllRefreshCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((RepeatedField<ChessCardShopCardInfo>)(cardList_)).AddEntriesFrom(ref input, (FieldCodec<ChessCardShopCardInfo>)(_repeated_cardList_codec));
						break;
					case 5:
						num = ((num2 > (uint)56) ? 2 : 6);
						continue;
					case 16:
						num = ((num2 == (uint)8) ? 13 : 9);
						continue;
					case 2:
						num = ((num2 == (uint)90) ? 1 : 15);
						continue;
					case 11:
						{
							((ChessCardShopInfo)(this)).RefreshCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_025c:
						num = 17;
						continue;
					}
					break;
				}
			}
		}
	}
}
