namespace Vcm.Protocol
{
	public sealed class PvpEndRespExtraParam : IMessage<PvpEndRespExtraParam>, IMessage, IEquatable<PvpEndRespExtraParam>, IDeepCloneable<PvpEndRespExtraParam>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PvpEndRespExtraParam> _parser = new MessageParser<PvpEndRespExtraParam>(() => new PvpEndRespExtraParam());

		private UnknownFieldSet _unknownFields;

		public const int EndTypeFieldNumber = 1;

		private int endType_;

		public const int WinCntFieldNumber = 2;

		private int winCnt_;

		public const int WinCntChangeFieldNumber = 3;

		private int winCntChange_;

		[DebuggerNonUserCode]
		public static MessageParser<PvpEndRespExtraParam> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[57];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PvpEndRespExtraParam.Descriptor;

		[DebuggerNonUserCode]
		public int EndType
		{
			get
			{
				return endType_;
			}
			set
			{
				endType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int WinCnt
		{
			get
			{
				return winCnt_;
			}
			set
			{
				winCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int WinCntChange
		{
			get
			{
				return winCntChange_;
			}
			set
			{
				winCntChange_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PvpEndRespExtraParam()
		{
		}

		[DebuggerNonUserCode]
		public PvpEndRespExtraParam(PvpEndRespExtraParam other)
			: this()
		{
			endType_ = other.endType_;
			winCnt_ = other.winCnt_;
			winCntChange_ = other.winCntChange_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PvpEndRespExtraParam Clone()
		{
			return new PvpEndRespExtraParam(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PvpEndRespExtraParam)(this)).Equals((PvpEndRespExtraParam)(other as PvpEndRespExtraParam));
		}

		[DebuggerNonUserCode]
		public bool Equals(PvpEndRespExtraParam other)
		{
			int num = ((other == null) ? 4 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((PvpEndRespExtraParam)(this)).WinCntChange == ((PvpEndRespExtraParam)(other)).WinCntChange) ? 7 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 6:
					num = ((((PvpEndRespExtraParam)(this)).EndType != ((PvpEndRespExtraParam)(other)).EndType) ? 3 : 9);
					break;
				case 8:
					return (byte)(1) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 1:
					num = ((other != this) ? 6 : 8);
					break;
				case 9:
					num = ((((PvpEndRespExtraParam)(this)).WinCnt == ((PvpEndRespExtraParam)(other)).WinCnt) ? 0 : 2);
					break;
				case 7:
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
				case 0:
					num2 = ExprUtility.Xor((num2), (((PvpEndRespExtraParam)(this)).EndType.GetHashCode()));
					goto IL_00a9;
				case 7:
					if (((PvpEndRespExtraParam)(this)).WinCnt != 0)
					{
						num = 5;
						continue;
					}
					goto IL_002e;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((PvpEndRespExtraParam)(this)).EndType != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00a9;
				case 2:
					num2 = ExprUtility.Xor((num2), (((PvpEndRespExtraParam)(this)).WinCntChange.GetHashCode()));
					goto IL_00d5;
				case 5:
					num2 ^= ((PvpEndRespExtraParam)(this)).WinCnt.GetHashCode();
					goto IL_002e;
				case 1:
					if (((PvpEndRespExtraParam)(this)).WinCntChange != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00d5;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_00a9:
					num = 7;
					continue;
					IL_00d5:
					num = 6;
					continue;
					IL_002e:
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
						goto __obf_state_132_default;
			__obf_state_132_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PvpEndRespExtraParam)(this)).WinCnt));
				goto IL_0145;
			__obf_state_132_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PvpEndRespExtraParam)(this)).EndType));
				goto IL_009e;
			__obf_state_132_3:
				if (((PvpEndRespExtraParam)(this)).WinCntChange != 0)
				{
					goto __obf_state_132_6;
				}
				goto IL_00a9;
			__obf_state_132_default:
				if (((PvpEndRespExtraParam)(this)).EndType != 0)
				{
					goto __obf_state_132_2;
				}
				goto IL_009e;
			__obf_state_132_0:
				if (_unknownFields != null)
				{
					goto __obf_state_132_4;
				}
				return;
			__obf_state_132_7:
				if (((PvpEndRespExtraParam)(this)).WinCnt != 0)
				{
					goto __obf_state_132_5;
				}
				goto IL_0145;
			__obf_state_132_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PvpEndRespExtraParam)(this)).WinCntChange));
				goto IL_00a9;
			__obf_state_132_4:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_009e:
				goto __obf_state_132_7;
			IL_0145:
				goto __obf_state_132_3;
			IL_00a9:
				goto __obf_state_132_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((PvpEndRespExtraParam)(this)).EndType != 0)
					{
						num = 0;
						continue;
					}
					goto IL_013b;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PvpEndRespExtraParam)(this)).WinCnt))));
					goto IL_010f;
				case 7:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 6:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PvpEndRespExtraParam)(this)).WinCntChange));
					goto IL_008a;
				case 3:
					if (((PvpEndRespExtraParam)(this)).WinCnt != 0)
					{
						num = 5;
						continue;
					}
					goto IL_010f;
				case 1:
					if (((PvpEndRespExtraParam)(this)).WinCntChange != 0)
					{
						num = 4;
						continue;
					}
					goto IL_008a;
				case 0:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((PvpEndRespExtraParam)(this)).EndType))));
						goto IL_013b;
					}
					IL_010f:
					num = 1;
					continue;
					IL_008a:
					num = 7;
					continue;
					IL_013b:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PvpEndRespExtraParam other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_133_default;
			__obf_state_133_default:
				if (((PvpEndRespExtraParam)(other)).EndType != 0)
				{
					goto __obf_state_133_3;
				}
				goto IL_0074;
			__obf_state_133_2:
				((PvpEndRespExtraParam)(this)).WinCntChange = (((PvpEndRespExtraParam)(other)).WinCntChange);
				goto IL_002d;
			__obf_state_133_4:
				((PvpEndRespExtraParam)(this)).WinCnt = (((PvpEndRespExtraParam)(other)).WinCnt);
				goto IL_004c;
			__obf_state_133_3:
				((PvpEndRespExtraParam)(this)).EndType = (((PvpEndRespExtraParam)(other)).EndType);
				goto IL_0074;
			__obf_state_133_0:
				if (((PvpEndRespExtraParam)(other)).WinCntChange != 0)
				{
					goto __obf_state_133_2;
				}
				goto IL_002d;
			__obf_state_133_6:
				if (((PvpEndRespExtraParam)(other)).WinCnt != 0)
				{
					goto __obf_state_133_4;
				}
				goto IL_004c;
			__obf_state_133_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0074:
				goto __obf_state_133_6;
			IL_004c:
				goto __obf_state_133_0;
			IL_002d:
				goto __obf_state_133_1;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 != (uint)8) ? 4 : 1);
						continue;
					case 0:
						((PvpEndRespExtraParam)(this)).WinCntChange = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((PvpEndRespExtraParam)(this)).EndType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((PvpEndRespExtraParam)(this)).WinCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 != (uint)(24)) ? 6 : 0);
						continue;
					case 4:
						num = ((num2 != (uint)16) ? 7 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}
