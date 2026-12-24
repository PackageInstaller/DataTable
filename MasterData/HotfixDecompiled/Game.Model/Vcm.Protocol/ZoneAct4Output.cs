namespace Vcm.Protocol
{
	public sealed class ZoneAct4Output : IMessage<ZoneAct4Output>, IMessage, IEquatable<ZoneAct4Output>, IDeepCloneable<ZoneAct4Output>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAct4Output> _parser = new MessageParser<ZoneAct4Output>(() => new ZoneAct4Output());

		private UnknownFieldSet _unknownFields;

		public const int RedPointFlagFieldNumber = 1;

		private int redPointFlag_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAct4Output> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[36];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAct4Output.Descriptor;

		[DebuggerNonUserCode]
		public int RedPointFlag
		{
			get
			{
				return redPointFlag_;
			}
			set
			{
				redPointFlag_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct4Output()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAct4Output(ZoneAct4Output other)
			: this()
		{
			redPointFlag_ = other.redPointFlag_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneAct4Output Clone()
		{
			return new ZoneAct4Output(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAct4Output)(this)).Equals((ZoneAct4Output)(other as ZoneAct4Output));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAct4Output other)
		{
			int num = ((other != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other == this) ? 4 : 5);
					break;
				case 5:
					num = ((((ZoneAct4Output)(this)).RedPointFlag != ((ZoneAct4Output)(other)).RedPointFlag) ? 2 : 1);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 1:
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
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((ZoneAct4Output)(this)).RedPointFlag != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0049;
				case 1:
					num2 ^= ((ZoneAct4Output)(this)).RedPointFlag.GetHashCode();
					goto IL_0049;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0049:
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
						goto __obf_state_392_default;
			__obf_state_392_default:
				if (((ZoneAct4Output)(this)).RedPointFlag != 0)
				{
					goto __obf_state_392_2;
				}
				goto IL_0078;
			__obf_state_392_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_392_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct4Output)(this)).RedPointFlag));
				goto IL_0078;
			__obf_state_392_1:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_392_3;
					}
					return;
				}
			IL_0078:
				goto __obf_state_392_1;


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
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((ZoneAct4Output)(this)).RedPointFlag != 0)
					{
						num = 1;
						continue;
					}
					goto IL_001e;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneAct4Output)(this)).RedPointFlag));
					goto IL_001e;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_001e:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAct4Output other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_393_default;
			__obf_state_393_1:
				((ZoneAct4Output)(this)).RedPointFlag = (((ZoneAct4Output)(other)).RedPointFlag);
				goto IL_0042;
			__obf_state_393_default:
				if (((ZoneAct4Output)(other)).RedPointFlag != 0)
				{
					goto __obf_state_393_1;
				}
				goto IL_0042;
			__obf_state_393_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0042:
				goto __obf_state_393_0;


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
						num = ((num2 != (uint)8) ? 1 : 3);
						continue;
					case 3:
						((ZoneAct4Output)(this)).RedPointFlag = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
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
