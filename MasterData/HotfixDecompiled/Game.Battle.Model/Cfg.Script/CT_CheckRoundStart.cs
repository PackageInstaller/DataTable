namespace Cfg.Script
{
	public sealed class CT_CheckRoundStart : IMessage<CT_CheckRoundStart>, IMessage, IEquatable<CT_CheckRoundStart>, IDeepCloneable<CT_CheckRoundStart>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckRoundStart> _parser = new MessageParser<CT_CheckRoundStart>(() => new CT_CheckRoundStart());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int RoundNumFieldNumber = 2;

		private int roundNum_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckRoundStart> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[ExprUtility.Add((211491680), (-211491641))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckRoundStart.Descriptor;

		[DebuggerNonUserCode]
		public bool Invert
		{
			get
			{
				return invert_;
			}
			set
			{
				invert_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RoundNum
		{
			get
			{
				return roundNum_;
			}
			set
			{
				roundNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckRoundStart()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckRoundStart(CT_CheckRoundStart other)
			: this()
		{
			invert_ = other.invert_;
			roundNum_ = other.roundNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckRoundStart Clone()
		{
			return new CT_CheckRoundStart(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckRoundStart)(this)).Equals((Cfg.Script.CT_CheckRoundStart)(other as CT_CheckRoundStart));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckRoundStart other)
		{
			int num = ((other == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other != this) ? 7 : 4);
					break;
				case 6:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Script.CT_CheckRoundStart)(this)).RoundNum == ((Cfg.Script.CT_CheckRoundStart)(other)).RoundNum) ? 3 : 5);
					break;
				case 4:
					return (byte)(1) != 0;
				case 7:
					num = ((((Cfg.Script.CT_CheckRoundStart)(this)).Invert == ((Cfg.Script.CT_CheckRoundStart)(other)).Invert) ? 2 : 6);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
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
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckRoundStart)(this)).RoundNum.GetHashCode()));
					goto IL_00c2;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (((Cfg.Script.CT_CheckRoundStart)(this)).Invert)
					{
						num = 4;
						continue;
					}
					goto IL_00d8;
				case 2:
					if (((Cfg.Script.CT_CheckRoundStart)(this)).RoundNum != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00c2;
				case 4:
					{
						num2 ^= ((Cfg.Script.CT_CheckRoundStart)(this)).Invert.GetHashCode();
						goto IL_00d8;
					}
					IL_00c2:
					num = 3;
					continue;
					IL_00d8:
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
						goto __obf_state_528_default;
			__obf_state_528_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_528_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.CT_CheckRoundStart)(this)).RoundNum));
				goto IL_0031;
			__obf_state_528_1:
				if (((Cfg.Script.CT_CheckRoundStart)(this)).RoundNum != 0)
				{
					goto __obf_state_528_2;
				}
				goto IL_0031;
			__obf_state_528_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckRoundStart)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00d0;
			__obf_state_528_default:
				if (((Cfg.Script.CT_CheckRoundStart)(this)).Invert)
				{
					goto __obf_state_528_3;
				}
				goto IL_00d0;
			__obf_state_528_4:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_528_0;
					}
					return;
				}
			IL_0031:
				goto __obf_state_528_4;
			IL_00d0:
				goto __obf_state_528_1;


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
				case 3:
					num2 += 2;
					goto IL_0038;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					if (((Cfg.Script.CT_CheckRoundStart)(this)).RoundNum != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0058;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Script.CT_CheckRoundStart)(this)).Invert)
					{
						num = 3;
						continue;
					}
					goto IL_0038;
				case 4:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Script.CT_CheckRoundStart)(this)).RoundNum))))));
						goto IL_0058;
					}
					IL_0038:
					num = 2;
					continue;
					IL_0058:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckRoundStart other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_529_default;
			__obf_state_529_3:
				((Cfg.Script.CT_CheckRoundStart)(this)).RoundNum = (((Cfg.Script.CT_CheckRoundStart)(other)).RoundNum);
				goto IL_0071;
			__obf_state_529_default:
				if (((Cfg.Script.CT_CheckRoundStart)(other)).Invert)
				{
					goto __obf_state_529_0;
				}
				goto IL_005b;
			__obf_state_529_1:
				if (((Cfg.Script.CT_CheckRoundStart)(other)).RoundNum != 0)
				{
					goto __obf_state_529_3;
				}
				goto IL_0071;
			__obf_state_529_0:
				((Cfg.Script.CT_CheckRoundStart)(this)).Invert = ((((Cfg.Script.CT_CheckRoundStart)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_005b;
			__obf_state_529_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0071:
				goto __obf_state_529_4;
			IL_005b:
				goto __obf_state_529_1;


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
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 == (uint)16) ? 0 : 4);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					default:
						num = ((num2 != (uint)8) ? 1 : 5);
						continue;
					case 5:
						((Cfg.Script.CT_CheckRoundStart)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 0:
						((Cfg.Script.CT_CheckRoundStart)(this)).RoundNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
