namespace Vcm.Protocol
{
	public sealed class CellBoxChessInfoMsg : IMessage<CellBoxChessInfoMsg>, IMessage, IEquatable<CellBoxChessInfoMsg>, IDeepCloneable<CellBoxChessInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<CellBoxChessInfoMsg> _parser = new MessageParser<CellBoxChessInfoMsg>(() => new CellBoxChessInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int ChessIdFieldNumber = 1;

		private int chessId_;

		public const int LevelFieldNumber = 2;

		private int level_;

		public const int InstanceIdFieldNumber = 3;

		private int instanceId_;

		[DebuggerNonUserCode]
		public static MessageParser<CellBoxChessInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[104];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CellBoxChessInfoMsg.Descriptor;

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
		public int InstanceId
		{
			get
			{
				return instanceId_;
			}
			set
			{
				instanceId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CellBoxChessInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public CellBoxChessInfoMsg(CellBoxChessInfoMsg other)
			: this()
		{
			chessId_ = other.chessId_;
			level_ = other.level_;
			instanceId_ = other.instanceId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CellBoxChessInfoMsg Clone()
		{
			return new CellBoxChessInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CellBoxChessInfoMsg)(this)).Equals((CellBoxChessInfoMsg)(other as CellBoxChessInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(CellBoxChessInfoMsg other)
		{
			int num = ((other != null) ? 8 : 9);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((other != this) ? 0 : 4);
					break;
				case 6:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((CellBoxChessInfoMsg)(this)).Level == ((CellBoxChessInfoMsg)(other)).Level) ? 1 : 6);
					break;
				case 3:
					return (byte)(0) != 0;
				case 1:
					num = ((((CellBoxChessInfoMsg)(this)).InstanceId != ((CellBoxChessInfoMsg)(other)).InstanceId) ? 3 : 2);
					break;
				case 7:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 0:
					num = ((((CellBoxChessInfoMsg)(this)).ChessId != ((CellBoxChessInfoMsg)(other)).ChessId) ? 7 : 5);
					break;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 = ExprUtility.Xor((num2), (((CellBoxChessInfoMsg)(this)).ChessId.GetHashCode()));
					goto IL_00f8;
				case 2:
					num2 = ExprUtility.Xor((num2), (((CellBoxChessInfoMsg)(this)).InstanceId.GetHashCode()));
					goto IL_00b4;
				case 6:
					if (((CellBoxChessInfoMsg)(this)).Level != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00e2;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 4:
					num2 ^= ((CellBoxChessInfoMsg)(this)).Level.GetHashCode();
					goto IL_00e2;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					if (((CellBoxChessInfoMsg)(this)).InstanceId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00b4;
				default:
					{
						num2 = 1;
						if (((CellBoxChessInfoMsg)(this)).ChessId != 0)
						{
							num = 5;
							continue;
						}
						goto IL_00f8;
					}
					IL_00b4:
					num = 0;
					continue;
					IL_00f8:
					num = 6;
					continue;
					IL_00e2:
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
						goto __obf_state_209_default;
			__obf_state_209_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CellBoxChessInfoMsg)(this)).ChessId));
				goto IL_0108;
			__obf_state_209_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CellBoxChessInfoMsg)(this)).InstanceId));
				goto IL_0113;
			__obf_state_209_4:
				if (((CellBoxChessInfoMsg)(this)).Level != 0)
				{
					goto __obf_state_209_1;
				}
				goto IL_00c7;
			__obf_state_209_0:
				if (((CellBoxChessInfoMsg)(this)).InstanceId != 0)
				{
					goto __obf_state_209_6;
				}
				goto IL_0113;
			__obf_state_209_2:
				if (_unknownFields != null)
				{
					goto __obf_state_209_3;
				}
				return;
			__obf_state_209_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_209_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CellBoxChessInfoMsg)(this)).Level));
				goto IL_00c7;
			__obf_state_209_default:
				{
					if (((CellBoxChessInfoMsg)(this)).ChessId != 0)
					{
						goto __obf_state_209_5;
					}
					goto IL_0108;
				}
			IL_0113:
				goto __obf_state_209_2;
			IL_0108:
				goto __obf_state_209_4;
			IL_00c7:
				goto __obf_state_209_0;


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
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CellBoxChessInfoMsg)(this)).ChessId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0134;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CellBoxChessInfoMsg)(this)).ChessId))))));
					goto IL_0134;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CellBoxChessInfoMsg)(this)).InstanceId));
					goto IL_0085;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CellBoxChessInfoMsg)(this)).Level));
					goto IL_0046;
				case 7:
					if (((CellBoxChessInfoMsg)(this)).InstanceId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0085;
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					{
						if (((CellBoxChessInfoMsg)(this)).Level != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0046;
					}
					IL_0134:
					num = 2;
					continue;
					IL_0046:
					num = 7;
					continue;
					IL_0085:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CellBoxChessInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_210_default;
			__obf_state_210_4:
				if (((CellBoxChessInfoMsg)(other)).InstanceId != 0)
				{
					goto __obf_state_210_5;
				}
				goto IL_008f;
			__obf_state_210_5:
				((CellBoxChessInfoMsg)(this)).InstanceId = (((CellBoxChessInfoMsg)(other)).InstanceId);
				goto IL_008f;
			__obf_state_210_3:
				if (((CellBoxChessInfoMsg)(other)).Level != 0)
				{
					goto __obf_state_210_2;
				}
				goto IL_00d8;
			__obf_state_210_default:
				if (((CellBoxChessInfoMsg)(other)).ChessId != 0)
				{
					goto __obf_state_210_1;
				}
				goto IL_0049;
			__obf_state_210_2:
				((CellBoxChessInfoMsg)(this)).Level = (((CellBoxChessInfoMsg)(other)).Level);
				goto IL_00d8;
			__obf_state_210_1:
				((CellBoxChessInfoMsg)(this)).ChessId = (((CellBoxChessInfoMsg)(other)).ChessId);
				goto IL_0049;
			__obf_state_210_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0049:
				goto __obf_state_210_3;
			IL_008f:
				goto __obf_state_210_0;
			IL_00d8:
				goto __obf_state_210_4;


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
						((CellBoxChessInfoMsg)(this)).InstanceId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((CellBoxChessInfoMsg)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((CellBoxChessInfoMsg)(this)).ChessId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 1);
						continue;
					case 3:
						num = ((num2 != (uint)(24)) ? 6 : 4);
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 7;
							continue;
						}
						return;
					case 2:
						num = ((num2 != (uint)16) ? 3 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}
