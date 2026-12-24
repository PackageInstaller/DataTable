namespace Vcm.Protocol
{
	public sealed class ZoneFcmJudgePayReq : IMessage<ZoneFcmJudgePayReq>, IMessage, IEquatable<ZoneFcmJudgePayReq>, IDeepCloneable<ZoneFcmJudgePayReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneFcmJudgePayReq> _parser = new MessageParser<ZoneFcmJudgePayReq>(() => new ZoneFcmJudgePayReq());

		private UnknownFieldSet _unknownFields;

		public const int PayAmountFieldNumber = 1;

		private long payAmount_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFcmJudgePayReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[49];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFcmJudgePayReq.Descriptor;

		[DebuggerNonUserCode]
		public long PayAmount
		{
			get
			{
				return payAmount_;
			}
			set
			{
				payAmount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFcmJudgePayReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFcmJudgePayReq(ZoneFcmJudgePayReq other)
			: this()
		{
			payAmount_ = other.payAmount_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneFcmJudgePayReq Clone()
		{
			return new ZoneFcmJudgePayReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFcmJudgePayReq)(this)).Equals((ZoneFcmJudgePayReq)(other as ZoneFcmJudgePayReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFcmJudgePayReq other)
		{
			int num = ((other != null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other != this) ? 1 : 4);
					break;
				case 4:
					return (byte)(1) != 0;
				case 1:
					num = ((((ZoneFcmJudgePayReq)(this)).PayAmount != ((ZoneFcmJudgePayReq)(other)).PayAmount) ? 2 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 0:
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
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneFcmJudgePayReq)(this)).PayAmount != 0L)
					{
						num = 3;
						continue;
					}
					goto IL_001e;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneFcmJudgePayReq)(this)).PayAmount.GetHashCode()));
						goto IL_001e;
					}
					IL_001e:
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
						goto __obf_state_565_default;
			__obf_state_565_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_565_default:
				if (((ZoneFcmJudgePayReq)(this)).PayAmount != 0L)
				{
					goto __obf_state_565_3;
				}
				goto IL_0078;
			__obf_state_565_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneFcmJudgePayReq)(this)).PayAmount));
				goto IL_0078;
			__obf_state_565_0:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_565_1;
					}
					return;
				}
			IL_0078:
				goto __obf_state_565_0;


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
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((ZoneFcmJudgePayReq)(this)).PayAmount));
					goto IL_0096;
				default:
					{
						num2 = 0;
						if (((ZoneFcmJudgePayReq)(this)).PayAmount != 0L)
						{
							num = 3;
							continue;
						}
						goto IL_0096;
					}
					IL_0096:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFcmJudgePayReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_566_default;
			__obf_state_566_default:
				if (((ZoneFcmJudgePayReq)(other)).PayAmount != 0L)
				{
					goto __obf_state_566_0;
				}
				goto IL_0029;
			__obf_state_566_0:
				((ZoneFcmJudgePayReq)(this)).PayAmount = (((ZoneFcmJudgePayReq)(other)).PayAmount);
				goto IL_0029;
			__obf_state_566_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0029:
				goto __obf_state_566_2;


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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 1);
						continue;
					case 2:
						((ZoneFcmJudgePayReq)(this)).PayAmount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					}
					break;
				}
			}
		}
	}
}
