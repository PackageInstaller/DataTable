namespace Vcm.Protocol
{
	public sealed class ZoneCultivateSaveChessCardDetailMsg : IMessage<ZoneCultivateSaveChessCardDetailMsg>, IMessage, IEquatable<ZoneCultivateSaveChessCardDetailMsg>, IDeepCloneable<ZoneCultivateSaveChessCardDetailMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateSaveChessCardDetailMsg> _parser = new MessageParser<ZoneCultivateSaveChessCardDetailMsg>(() => new ZoneCultivateSaveChessCardDetailMsg());

		private UnknownFieldSet _unknownFields;

		public const int ChessIdFieldNumber = 1;

		private int chessId_;

		public const int LevelFieldNumber = 2;

		private int level_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateSaveChessCardDetailMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[137];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateSaveChessCardDetailMsg.Descriptor;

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
		public ZoneCultivateSaveChessCardDetailMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSaveChessCardDetailMsg(ZoneCultivateSaveChessCardDetailMsg other)
			: this()
		{
			chessId_ = other.chessId_;
			level_ = other.level_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSaveChessCardDetailMsg Clone()
		{
			return new ZoneCultivateSaveChessCardDetailMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateSaveChessCardDetailMsg)(this)).Equals((ZoneCultivateSaveChessCardDetailMsg)(other as ZoneCultivateSaveChessCardDetailMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateSaveChessCardDetailMsg other)
		{
			int num = ((other != null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other == this) ? 6 : 1);
					break;
				case 6:
					return (byte)(1) != 0;
				case 7:
					num = ((((ZoneCultivateSaveChessCardDetailMsg)(this)).Level == ((ZoneCultivateSaveChessCardDetailMsg)(other)).Level) ? 0 : 4);
					break;
				case 1:
					num = ((((ZoneCultivateSaveChessCardDetailMsg)(this)).ChessId == ((ZoneCultivateSaveChessCardDetailMsg)(other)).ChessId) ? 7 : 5);
					break;
				case 4:
					return (byte)(0) != 0;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 ^= ((ZoneCultivateSaveChessCardDetailMsg)(this)).ChessId.GetHashCode();
					goto IL_0046;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					if (((ZoneCultivateSaveChessCardDetailMsg)(this)).Level != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0098;
				default:
					num2 = 1;
					if (((ZoneCultivateSaveChessCardDetailMsg)(this)).ChessId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0046;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneCultivateSaveChessCardDetailMsg)(this)).Level.GetHashCode()));
						goto IL_0098;
					}
					IL_0046:
					num = 3;
					continue;
					IL_0098:
					num = 0;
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
						goto __obf_state_809_default;
			__obf_state_809_3:
				if (((ZoneCultivateSaveChessCardDetailMsg)(this)).Level != 0)
				{
					goto __obf_state_809_0;
				}
				goto IL_0069;
			__obf_state_809_2:
				if (_unknownFields != null)
				{
					goto __obf_state_809_5;
				}
				return;
			__obf_state_809_default:
				if (((ZoneCultivateSaveChessCardDetailMsg)(this)).ChessId != 0)
				{
					goto __obf_state_809_4;
				}
				goto IL_0059;
			__obf_state_809_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateSaveChessCardDetailMsg)(this)).Level));
				goto IL_0069;
			__obf_state_809_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_809_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateSaveChessCardDetailMsg)(this)).ChessId));
					goto IL_0059;
				}
			IL_0059:
				goto __obf_state_809_3;
			IL_0069:
				goto __obf_state_809_2;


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
				case 3:
					if (((ZoneCultivateSaveChessCardDetailMsg)(this)).Level != 0)
					{
						num = 1;
						continue;
					}
					goto IL_007f;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateSaveChessCardDetailMsg)(this)).ChessId))));
					goto IL_003b;
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateSaveChessCardDetailMsg)(this)).Level));
					goto IL_007f;
				default:
					num2 = 0;
					if (((ZoneCultivateSaveChessCardDetailMsg)(this)).ChessId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_003b;
				case 0:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_007f:
					num = 2;
					continue;
					IL_003b:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateSaveChessCardDetailMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_810_default;
			__obf_state_810_2:
				((ZoneCultivateSaveChessCardDetailMsg)(this)).Level = (((ZoneCultivateSaveChessCardDetailMsg)(other)).Level);
				goto IL_0025;
			__obf_state_810_default:
				if (((ZoneCultivateSaveChessCardDetailMsg)(other)).ChessId != 0)
				{
					goto __obf_state_810_4;
				}
				goto IL_002d;
			__obf_state_810_4:
				((ZoneCultivateSaveChessCardDetailMsg)(this)).ChessId = (((ZoneCultivateSaveChessCardDetailMsg)(other)).ChessId);
				goto IL_002d;
			__obf_state_810_0:
				if (((ZoneCultivateSaveChessCardDetailMsg)(other)).Level != 0)
				{
					goto __obf_state_810_2;
				}
				goto IL_0025;
			__obf_state_810_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0025:
				goto __obf_state_810_3;
			IL_002d:
				goto __obf_state_810_0;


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
					case 4:
						num = ((num2 == (uint)16) ? 5 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((ZoneCultivateSaveChessCardDetailMsg)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 4 : 1);
						continue;
					case 1:
						((ZoneCultivateSaveChessCardDetailMsg)(this)).ChessId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
