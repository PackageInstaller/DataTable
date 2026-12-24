namespace Cfg.Chessbagconf
{
	public sealed class ChessInfo : IMessage<ChessInfo>, IMessage, IEquatable<ChessInfo>, IDeepCloneable<ChessInfo>, IBufferMessage
	{
		private static readonly MessageParser<ChessInfo> _parser = new MessageParser<ChessInfo>(() => new ChessInfo());

		private UnknownFieldSet _unknownFields;

		public const int ChessIdFieldNumber = 1;

		private int chessId_;

		public const int ChessUnlockPriceFieldNumber = 2;

		private int chessUnlockPrice_;

		[DebuggerNonUserCode]
		public static MessageParser<ChessInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgChessbagconfReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Chessbagconf.ChessInfo.Descriptor;

		[DebuggerNonUserCode]
		public int ChessId
		{
			get
			{
				return chessId_;
			}
			set
			{
				chessId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ChessUnlockPrice
		{
			get
			{
				return chessUnlockPrice_;
			}
			set
			{
				chessUnlockPrice_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ChessInfo()
		{
		}

		[DebuggerNonUserCode]
		public ChessInfo(ChessInfo other)
			: this()
		{
			chessId_ = other.chessId_;
			chessUnlockPrice_ = other.chessUnlockPrice_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ChessInfo Clone()
		{
			return new ChessInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Chessbagconf.ChessInfo)(this)).Equals((Cfg.Chessbagconf.ChessInfo)(other as ChessInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ChessInfo other)
		{
			int num = ((other != null) ? 4 : 3);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 1:
					num = ((((Cfg.Chessbagconf.ChessInfo)(this)).ChessId == ((Cfg.Chessbagconf.ChessInfo)(other)).ChessId) ? 6 : 7);
					break;
				case 6:
					num = ((((Cfg.Chessbagconf.ChessInfo)(this)).ChessUnlockPrice != ((Cfg.Chessbagconf.ChessInfo)(other)).ChessUnlockPrice) ? 5 : 0);
					break;
				case 4:
					num = ((other == this) ? 2 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((Cfg.Chessbagconf.ChessInfo)(this)).ChessUnlockPrice != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0029;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 ^= ((Cfg.Chessbagconf.ChessInfo)(this)).ChessId.GetHashCode();
					goto IL_00a2;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Chessbagconf.ChessInfo)(this)).ChessUnlockPrice.GetHashCode()));
					goto IL_0029;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.Chessbagconf.ChessInfo)(this)).ChessId != 0)
						{
							num = 0;
							continue;
						}
						goto IL_00a2;
					}
					IL_0029:
					num = 3;
					continue;
					IL_00a2:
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
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					return;
				case 0:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Chessbagconf.ChessInfo)(this)).ChessId));
					break;
				case 5:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Chessbagconf.ChessInfo)(this)).ChessUnlockPrice));
					goto IL_0097;
				default:
					if (((Cfg.Chessbagconf.ChessInfo)(this)).ChessId != 0)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					{
						if (((Cfg.Chessbagconf.ChessInfo)(this)).ChessUnlockPrice != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0097;
					}
					IL_0097:
					num = 1;
					continue;
				}
				num = 4;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Chessbagconf.ChessInfo)(this)).ChessUnlockPrice));
					goto IL_003e;
				default:
					num2 = 0;
					if (((Cfg.Chessbagconf.ChessInfo)(this)).ChessId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0036;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Chessbagconf.ChessInfo)(this)).ChessId));
					goto IL_0036;
				case 5:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 4:
					{
						if (((Cfg.Chessbagconf.ChessInfo)(this)).ChessUnlockPrice != 0)
						{
							num = 2;
							continue;
						}
						goto IL_003e;
					}
					IL_0036:
					num = 4;
					continue;
					IL_003e:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ChessInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1377_default;
			__obf_state_1377_2:
				((Cfg.Chessbagconf.ChessInfo)(this)).ChessUnlockPrice = (((Cfg.Chessbagconf.ChessInfo)(other)).ChessUnlockPrice);
				goto IL_003f;
			__obf_state_1377_3:
				if (((Cfg.Chessbagconf.ChessInfo)(other)).ChessUnlockPrice != 0)
				{
					goto __obf_state_1377_2;
				}
				goto IL_003f;
			__obf_state_1377_1:
				((Cfg.Chessbagconf.ChessInfo)(this)).ChessId = (((Cfg.Chessbagconf.ChessInfo)(other)).ChessId);
				goto IL_0085;
			__obf_state_1377_default:
				if (((Cfg.Chessbagconf.ChessInfo)(other)).ChessId != 0)
				{
					goto __obf_state_1377_1;
				}
				goto IL_0085;
			__obf_state_1377_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0085:
				goto __obf_state_1377_3;
			IL_003f:
				goto __obf_state_1377_0;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)8) ? 2 : 1);
						continue;
					case 2:
						num = ((num2 == (uint)16) ? 4 : 0);
						continue;
					case 1:
						((Cfg.Chessbagconf.ChessInfo)(this)).ChessId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((Cfg.Chessbagconf.ChessInfo)(this)).ChessUnlockPrice = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
