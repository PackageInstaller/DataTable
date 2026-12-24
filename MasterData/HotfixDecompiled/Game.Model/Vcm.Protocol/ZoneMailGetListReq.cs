namespace Vcm.Protocol
{
	public sealed class ZoneMailGetListReq : IMessage<ZoneMailGetListReq>, IMessage, IEquatable<ZoneMailGetListReq>, IDeepCloneable<ZoneMailGetListReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneMailGetListReq> _parser = new MessageParser<ZoneMailGetListReq>(() => new ZoneMailGetListReq());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private int type_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMailGetListReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMailReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMailGetListReq.Descriptor;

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
		public ZoneMailGetListReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMailGetListReq(ZoneMailGetListReq other)
			: this()
		{
			type_ = other.type_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneMailGetListReq Clone()
		{
			return new ZoneMailGetListReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMailGetListReq)(this)).Equals((ZoneMailGetListReq)(other as ZoneMailGetListReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMailGetListReq other)
		{
			int num = ((other == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 3:
					num = ((((ZoneMailGetListReq)(this)).Type == ((ZoneMailGetListReq)(other)).Type) ? 4 : 5);
					break;
				case 1:
					num = ((other == this) ? 2 : 3);
					break;
				case 4:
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
				default:
					num2 = 1;
					if (((ZoneMailGetListReq)(this)).Type != 0)
					{
						num = 3;
						continue;
					}
					goto IL_002e;
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneMailGetListReq)(this)).Type.GetHashCode()));
					goto IL_002e;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_002e:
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
						goto __obf_state_954_default;
			__obf_state_954_1:
				if (_unknownFields != null)
				{
					goto __obf_state_954_2;
				}
				return;
			__obf_state_954_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMailGetListReq)(this)).Type));
				goto IL_0067;
			__obf_state_954_default:
				if (((ZoneMailGetListReq)(this)).Type != 0)
				{
					goto __obf_state_954_3;
				}
				goto IL_0067;
			__obf_state_954_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0067:
				goto __obf_state_954_1;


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
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneMailGetListReq)(this)).Type != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00bd;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneMailGetListReq)(this)).Type))))));
						goto IL_00bd;
					}
					IL_00bd:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMailGetListReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_955_default;
			__obf_state_955_default:
				if (((ZoneMailGetListReq)(other)).Type != 0)
				{
					goto __obf_state_955_0;
				}
				goto IL_0058;
			__obf_state_955_0:
				((ZoneMailGetListReq)(this)).Type = (((ZoneMailGetListReq)(other)).Type);
				goto IL_0058;
			__obf_state_955_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0058:
				goto __obf_state_955_1;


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
						num = ((num2 != (uint)8) ? 2 : 1);
						continue;
					case 1:
						((ZoneMailGetListReq)(this)).Type = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
