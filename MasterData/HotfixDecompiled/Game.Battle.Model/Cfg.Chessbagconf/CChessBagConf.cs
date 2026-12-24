namespace Cfg.Chessbagconf
{
	public sealed class CChessBagConf : IMessage<CChessBagConf>, IMessage, IEquatable<CChessBagConf>, IDeepCloneable<CChessBagConf>, IBufferMessage
	{
		private static readonly MessageParser<CChessBagConf> _parser = new MessageParser<CChessBagConf>(() => new CChessBagConf());

		private UnknownFieldSet _unknownFields;

		public const int ChessBagIdFieldNumber = 1;

		private int chessBagId_;

		public const int BagUnlockItemIdFieldNumber = 2;

		private int bagUnlockItemId_;

		public const int BagUnlockPriceFieldNumber = 3;

		private int bagUnlockPrice_;

		public const int ChessInfoListFieldNumber = 4;

		private static readonly FieldCodec<ChessInfo> _repeated_chessInfoList_codec = FieldCodec.ForMessage(((uint)34), (MessageParser<Cfg.Chessbagconf.ChessInfo>)(Cfg.Chessbagconf.ChessInfo.Parser));

		private readonly RepeatedField<ChessInfo> chessInfoList_ = new RepeatedField<ChessInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<CChessBagConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgChessbagconfReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Chessbagconf.CChessBagConf.Descriptor;

		[DebuggerNonUserCode]
		public int ChessBagId
		{
			get
			{
				return chessBagId_;
			}
			set
			{
				chessBagId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BagUnlockItemId
		{
			get
			{
				return bagUnlockItemId_;
			}
			set
			{
				bagUnlockItemId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BagUnlockPrice
		{
			get
			{
				return bagUnlockPrice_;
			}
			set
			{
				bagUnlockPrice_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ChessInfo> ChessInfoList => chessInfoList_;

		[DebuggerNonUserCode]
		public CChessBagConf()
		{
		}

		[DebuggerNonUserCode]
		public CChessBagConf(CChessBagConf other)
			: this()
		{
			chessBagId_ = other.chessBagId_;
			bagUnlockItemId_ = other.bagUnlockItemId_;
			bagUnlockPrice_ = other.bagUnlockPrice_;
			chessInfoList_ = ((RepeatedField<Cfg.Chessbagconf.ChessInfo>)(other.chessInfoList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CChessBagConf Clone()
		{
			return new CChessBagConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Chessbagconf.CChessBagConf)(this)).Equals((Cfg.Chessbagconf.CChessBagConf)(other as CChessBagConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CChessBagConf other)
		{
			int num = ((other != null) ? 1 : 4);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((Cfg.Chessbagconf.CChessBagConf)(this)).BagUnlockPrice != ((Cfg.Chessbagconf.CChessBagConf)(other)).BagUnlockPrice) ? 3 : 0);
					break;
				case 1:
					num = ((other != this) ? 7 : 11);
					break;
				case 8:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Chessbagconf.CChessBagConf)(this)).ChessBagId != ((Cfg.Chessbagconf.CChessBagConf)(other)).ChessBagId) ? 8 : 5);
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 0:
					num = ((!((RepeatedField<Cfg.Chessbagconf.ChessInfo>)(chessInfoList_)).Equals((RepeatedField<Cfg.Chessbagconf.ChessInfo>)(other.chessInfoList_))) ? 10 : 2);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)(1) != 0;
				case 5:
					num = ((((Cfg.Chessbagconf.CChessBagConf)(this)).BagUnlockItemId != ((Cfg.Chessbagconf.CChessBagConf)(other)).BagUnlockItemId) ? 9 : 6);
					break;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= ((Cfg.Chessbagconf.CChessBagConf)(this)).BagUnlockItemId.GetHashCode();
					goto IL_00d7;
				case 5:
					num2 ^= chessInfoList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 4:
					num2 ^= ((Cfg.Chessbagconf.CChessBagConf)(this)).ChessBagId.GetHashCode();
					goto IL_0148;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Chessbagconf.CChessBagConf)(this)).BagUnlockPrice.GetHashCode()));
					goto IL_00cc;
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Chessbagconf.CChessBagConf)(this)).ChessBagId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0148;
				case 2:
					if (((Cfg.Chessbagconf.CChessBagConf)(this)).BagUnlockItemId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00d7;
				case 6:
					{
						if (((Cfg.Chessbagconf.CChessBagConf)(this)).BagUnlockPrice != 0)
						{
							num = 1;
							continue;
						}
						goto IL_00cc;
					}
					IL_00d7:
					num = 6;
					continue;
					IL_00cc:
					num = 5;
					continue;
					IL_0148:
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
						goto __obf_state_1375_default;
			__obf_state_1375_5:
				if (((Cfg.Chessbagconf.CChessBagConf)(this)).BagUnlockPrice != 0)
				{
					goto __obf_state_1375_3;
				}
				goto IL_004b;
			__obf_state_1375_0:
				if (((Cfg.Chessbagconf.CChessBagConf)(this)).BagUnlockItemId != 0)
				{
					goto __obf_state_1375_4;
				}
				goto IL_0118;
			__obf_state_1375_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Chessbagconf.CChessBagConf)(this)).BagUnlockItemId));
				goto IL_0118;
			__obf_state_1375_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Chessbagconf.CChessBagConf)(this)).ChessBagId));
				goto IL_016b;
			__obf_state_1375_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1375_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Chessbagconf.CChessBagConf)(this)).BagUnlockPrice));
				goto IL_004b;
			__obf_state_1375_2:
				((RepeatedField<Cfg.Chessbagconf.ChessInfo>)(chessInfoList_)).WriteTo(ref output, (FieldCodec<Cfg.Chessbagconf.ChessInfo>)(_repeated_chessInfoList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1375_7;
				}
				return;
			__obf_state_1375_default:
				{
					if (((Cfg.Chessbagconf.CChessBagConf)(this)).ChessBagId != 0)
					{
						goto __obf_state_1375_1;
					}
					goto IL_016b;
				}
			IL_0118:
				goto __obf_state_1375_5;
			IL_016b:
				goto __obf_state_1375_0;
			IL_004b:
				goto __obf_state_1375_2;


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
				case 0:
					num2 += ((RepeatedField<Cfg.Chessbagconf.ChessInfo>)(chessInfoList_)).CalculateSize((FieldCodec<Cfg.Chessbagconf.ChessInfo>)(_repeated_chessInfoList_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Chessbagconf.CChessBagConf)(this)).ChessBagId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_014e;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Chessbagconf.CChessBagConf)(this)).ChessBagId))));
					goto IL_014e;
				case 1:
					if (((Cfg.Chessbagconf.CChessBagConf)(this)).BagUnlockItemId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_019c;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Chessbagconf.CChessBagConf)(this)).BagUnlockItemId))));
					goto IL_019c;
				case 5:
					if (((Cfg.Chessbagconf.CChessBagConf)(this)).BagUnlockPrice != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0131;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Chessbagconf.CChessBagConf)(this)).BagUnlockPrice))))));
						goto IL_0131;
					}
					IL_0131:
					num = 0;
					continue;
					IL_014e:
					num = 1;
					continue;
					IL_019c:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CChessBagConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1376_default;
			__obf_state_1376_4:
				((Cfg.Chessbagconf.CChessBagConf)(this)).BagUnlockPrice = (((Cfg.Chessbagconf.CChessBagConf)(other)).BagUnlockPrice);
				goto IL_00a8;
			__obf_state_1376_default:
				if (((Cfg.Chessbagconf.CChessBagConf)(other)).ChessBagId != 0)
				{
					goto __obf_state_1376_6;
				}
				goto IL_008e;
			__obf_state_1376_0:
				((Cfg.Chessbagconf.CChessBagConf)(this)).BagUnlockItemId = (((Cfg.Chessbagconf.CChessBagConf)(other)).BagUnlockItemId);
				goto IL_00b3;
			__obf_state_1376_1:
				if (((Cfg.Chessbagconf.CChessBagConf)(other)).BagUnlockItemId != 0)
				{
					goto __obf_state_1376_0;
				}
				goto IL_00b3;
			__obf_state_1376_6:
				((Cfg.Chessbagconf.CChessBagConf)(this)).ChessBagId = (((Cfg.Chessbagconf.CChessBagConf)(other)).ChessBagId);
				goto IL_008e;
			__obf_state_1376_2:
				if (((Cfg.Chessbagconf.CChessBagConf)(other)).BagUnlockPrice != 0)
				{
					goto __obf_state_1376_4;
				}
				goto IL_00a8;
			__obf_state_1376_3:
				{
					((RepeatedField<Cfg.Chessbagconf.ChessInfo>)(chessInfoList_)).Add((IEnumerable<Cfg.Chessbagconf.ChessInfo>)(other.chessInfoList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_008e:
				goto __obf_state_1376_1;
			IL_00b3:
				goto __obf_state_1376_2;
			IL_00a8:
				goto __obf_state_1376_3;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (num2 != (uint)34)
						{
							goto IL_0165;
						}
						num = 8;
						continue;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 10;
						continue;
					case 8:
						((RepeatedField<Cfg.Chessbagconf.ChessInfo>)(chessInfoList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Chessbagconf.ChessInfo>)(_repeated_chessInfoList_codec));
						break;
					default:
						num = ((num2 <= (uint)16) ? 5 : 3);
						continue;
					case 4:
						((Cfg.Chessbagconf.CChessBagConf)(this)).ChessBagId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.Chessbagconf.CChessBagConf)(this)).BagUnlockItemId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((Cfg.Chessbagconf.CChessBagConf)(this)).BagUnlockPrice = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 == (uint)(24)) ? 2 : 0);
						continue;
					case 9:
						if (num2 == (uint)16)
						{
							num = 1;
							continue;
						}
						goto IL_0165;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						{
							num = ((num2 == (uint)8) ? 4 : 9);
							continue;
						}
						IL_0165:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
