namespace Vcm.Protocol
{
	public sealed class ZoneCosTmpKeyReq : IMessage<ZoneCosTmpKeyReq>, IMessage, IEquatable<ZoneCosTmpKeyReq>, IDeepCloneable<ZoneCosTmpKeyReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCosTmpKeyReq> _parser = new MessageParser<ZoneCosTmpKeyReq>(() => new ZoneCosTmpKeyReq());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private int type_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCosTmpKeyReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[55];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCosTmpKeyReq.Descriptor;

		[DebuggerNonUserCode]
		public int Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCosTmpKeyReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCosTmpKeyReq(ZoneCosTmpKeyReq other)
			: this()
		{
			type_ = other.type_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCosTmpKeyReq Clone()
		{
			return new ZoneCosTmpKeyReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCosTmpKeyReq)(this)).Equals((ZoneCosTmpKeyReq)(other as ZoneCosTmpKeyReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCosTmpKeyReq other)
		{
			int num = ((other != null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other != this) ? 4 : 3);
					break;
				case 4:
					num = ((((ZoneCosTmpKeyReq)(this)).Type != ((ZoneCosTmpKeyReq)(other)).Type) ? 2 : 0);
					break;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(1) != 0;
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
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneCosTmpKeyReq)(this)).Type.GetHashCode()));
					goto IL_0051;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneCosTmpKeyReq)(this)).Type != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0051;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0051:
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
						goto __obf_state_575_default;
			__obf_state_575_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_575_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCosTmpKeyReq)(this)).Type));
				goto IL_0073;
			__obf_state_575_2:
				if (_unknownFields != null)
				{
					goto __obf_state_575_1;
				}
				return;
			__obf_state_575_default:
				{
					if (((ZoneCosTmpKeyReq)(this)).Type != 0)
					{
						goto __obf_state_575_3;
					}
					goto IL_0073;
				}
			IL_0073:
				goto __obf_state_575_2;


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
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCosTmpKeyReq)(this)).Type))))));
					goto IL_00ab;
				default:
					num2 = 0;
					if (((ZoneCosTmpKeyReq)(this)).Type != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00ab;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_00ab:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCosTmpKeyReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_576_default;
			__obf_state_576_1:
				((ZoneCosTmpKeyReq)(this)).Type = (((ZoneCosTmpKeyReq)(other)).Type);
				goto IL_0024;
			__obf_state_576_default:
				if (((ZoneCosTmpKeyReq)(other)).Type != 0)
				{
					goto __obf_state_576_1;
				}
				goto IL_0024;
			__obf_state_576_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_576_0;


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
					default:
						num = ((num2 != (uint)8) ? 1 : 2);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((ZoneCosTmpKeyReq)(this)).Type = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
