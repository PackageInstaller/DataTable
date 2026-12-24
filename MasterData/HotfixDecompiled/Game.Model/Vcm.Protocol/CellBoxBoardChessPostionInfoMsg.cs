namespace Vcm.Protocol
{
	public sealed class CellBoxBoardChessPostionInfoMsg : IMessage<CellBoxBoardChessPostionInfoMsg>, IMessage, IEquatable<CellBoxBoardChessPostionInfoMsg>, IDeepCloneable<CellBoxBoardChessPostionInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<CellBoxBoardChessPostionInfoMsg> _parser = new MessageParser<CellBoxBoardChessPostionInfoMsg>(() => new CellBoxBoardChessPostionInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int XFieldNumber = 1;

		private int x_;

		public const int YFieldNumber = 2;

		private int y_;

		[DebuggerNonUserCode]
		public static MessageParser<CellBoxBoardChessPostionInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[103];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CellBoxBoardChessPostionInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public int X
		{
			get
			{
				return x_;
			}
			set
			{
				x_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Y
		{
			get
			{
				return y_;
			}
			set
			{
				y_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CellBoxBoardChessPostionInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public CellBoxBoardChessPostionInfoMsg(CellBoxBoardChessPostionInfoMsg other)
			: this()
		{
			x_ = other.x_;
			y_ = other.y_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CellBoxBoardChessPostionInfoMsg Clone()
		{
			return new CellBoxBoardChessPostionInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CellBoxBoardChessPostionInfoMsg)(this)).Equals((CellBoxBoardChessPostionInfoMsg)(other as CellBoxBoardChessPostionInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(CellBoxBoardChessPostionInfoMsg other)
		{
			int num = ((other == null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 2:
					num = ((((CellBoxBoardChessPostionInfoMsg)(this)).X != ((CellBoxBoardChessPostionInfoMsg)(other)).X) ? 6 : 0);
					break;
				case 5:
					num = ((other != this) ? 2 : 4);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((((CellBoxBoardChessPostionInfoMsg)(this)).Y == ((CellBoxBoardChessPostionInfoMsg)(other)).Y) ? 3 : 1);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					if (((CellBoxBoardChessPostionInfoMsg)(this)).X != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0059;
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (((CellBoxBoardChessPostionInfoMsg)(this)).X.GetHashCode()));
					goto IL_0059;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((CellBoxBoardChessPostionInfoMsg)(this)).Y.GetHashCode()));
					goto IL_0041;
				case 1:
					{
						if (((CellBoxBoardChessPostionInfoMsg)(this)).Y != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0041;
					}
					IL_0041:
					num = 4;
					continue;
					IL_0059:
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
						goto __obf_state_207_default;
			__obf_state_207_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_207_default:
				if (((CellBoxBoardChessPostionInfoMsg)(this)).X != 0)
				{
					goto __obf_state_207_0;
				}
				goto IL_00d9;
			__obf_state_207_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CellBoxBoardChessPostionInfoMsg)(this)).X));
				goto IL_00d9;
			__obf_state_207_3:
				if (_unknownFields != null)
				{
					goto __obf_state_207_5;
				}
				return;
			__obf_state_207_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CellBoxBoardChessPostionInfoMsg)(this)).Y));
				goto IL_007e;
			__obf_state_207_2:
				{
					if (((CellBoxBoardChessPostionInfoMsg)(this)).Y != 0)
					{
						goto __obf_state_207_1;
					}
					goto IL_007e;
				}
			IL_007e:
				goto __obf_state_207_3;
			IL_00d9:
				goto __obf_state_207_2;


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
				case 5:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CellBoxBoardChessPostionInfoMsg)(this)).Y))));
					goto IL_0107;
				case 4:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 1:
					if (((CellBoxBoardChessPostionInfoMsg)(this)).Y != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0107;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CellBoxBoardChessPostionInfoMsg)(this)).X))));
					goto IL_00c2;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((CellBoxBoardChessPostionInfoMsg)(this)).X != 0)
						{
							num = 0;
							continue;
						}
						goto IL_00c2;
					}
					IL_00c2:
					num = 1;
					continue;
					IL_0107:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CellBoxBoardChessPostionInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_208_default;
			__obf_state_208_4:
				((CellBoxBoardChessPostionInfoMsg)(this)).X = (((CellBoxBoardChessPostionInfoMsg)(other)).X);
				goto IL_0093;
			__obf_state_208_default:
				if (((CellBoxBoardChessPostionInfoMsg)(other)).X != 0)
				{
					goto __obf_state_208_4;
				}
				goto IL_0093;
			__obf_state_208_2:
				((CellBoxBoardChessPostionInfoMsg)(this)).Y = (((CellBoxBoardChessPostionInfoMsg)(other)).Y);
				goto IL_0024;
			__obf_state_208_3:
				if (((CellBoxBoardChessPostionInfoMsg)(other)).Y != 0)
				{
					goto __obf_state_208_2;
				}
				goto IL_0024;
			__obf_state_208_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_208_1;
			IL_0093:
				goto __obf_state_208_3;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					case 0:
						num = ((num2 != (uint)16) ? 5 : 1);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((CellBoxBoardChessPostionInfoMsg)(this)).X = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((CellBoxBoardChessPostionInfoMsg)(this)).Y = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
