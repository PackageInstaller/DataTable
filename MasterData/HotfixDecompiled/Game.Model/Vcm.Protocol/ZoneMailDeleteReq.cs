namespace Vcm.Protocol
{
	public sealed class ZoneMailDeleteReq : IMessage<ZoneMailDeleteReq>, IMessage, IEquatable<ZoneMailDeleteReq>, IDeepCloneable<ZoneMailDeleteReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneMailDeleteReq> _parser = new MessageParser<ZoneMailDeleteReq>(() => new ZoneMailDeleteReq());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private int type_;

		public const int MailIdListFieldNumber = 2;

		private static readonly FieldCodec<ulong> _repeated_mailIdList_codec = FieldCodec.ForUInt64(((uint)18));

		private readonly RepeatedField<ulong> mailIdList_ = new RepeatedField<ulong>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMailDeleteReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMailReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMailDeleteReq.Descriptor;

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
		public RepeatedField<ulong> MailIdList => mailIdList_;

		[DebuggerNonUserCode]
		public ZoneMailDeleteReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMailDeleteReq(ZoneMailDeleteReq other)
			: this()
		{
			type_ = other.type_;
			mailIdList_ = ((RepeatedField<ulong>)(other.mailIdList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneMailDeleteReq Clone()
		{
			return new ZoneMailDeleteReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMailDeleteReq)(this)).Equals((ZoneMailDeleteReq)(other as ZoneMailDeleteReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMailDeleteReq other)
		{
			int num = ((other != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!((RepeatedField<ulong>)(mailIdList_)).Equals((RepeatedField<ulong>)(other.mailIdList_))) ? 6 : 0);
					break;
				case 2:
					num = ((other != this) ? 5 : 4);
					break;
				case 6:
					return (byte)(0) != 0;
				case 5:
					num = ((((ZoneMailDeleteReq)(this)).Type == ((ZoneMailDeleteReq)(other)).Type) ? 1 : 7);
					break;
				case 4:
					return (byte)(1) != 0;
				case 0:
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
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneMailDeleteReq)(this)).Type.GetHashCode()));
					goto IL_005f;
				case 2:
					num2 ^= mailIdList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneMailDeleteReq)(this)).Type != 0)
					{
						num = 0;
						continue;
					}
					goto IL_005f;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_005f:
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
						goto __obf_state_965_default;
			__obf_state_965_2:
				((RepeatedField<ulong>)(mailIdList_)).WriteTo(ref output, (FieldCodec<ulong>)(_repeated_mailIdList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_965_1;
				}
				return;
			__obf_state_965_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMailDeleteReq)(this)).Type));
				goto IL_003e;
			__obf_state_965_default:
				if (((ZoneMailDeleteReq)(this)).Type != 0)
				{
					goto __obf_state_965_0;
				}
				goto IL_003e;
			__obf_state_965_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_003e:
				goto __obf_state_965_2;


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
					num2 = ExprUtility.Add((num2), (((RepeatedField<ulong>)(mailIdList_)).CalculateSize((FieldCodec<ulong>)(_repeated_mailIdList_codec))));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((ZoneMailDeleteReq)(this)).Type != 0)
					{
						num = 0;
						continue;
					}
					goto IL_004c;
				case 0:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneMailDeleteReq)(this)).Type))));
						goto IL_004c;
					}
					IL_004c:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMailDeleteReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_966_default;
			__obf_state_966_default:
				if (((ZoneMailDeleteReq)(other)).Type != 0)
				{
					goto __obf_state_966_2;
				}
				goto IL_0050;
			__obf_state_966_2:
				((ZoneMailDeleteReq)(this)).Type = (((ZoneMailDeleteReq)(other)).Type);
				goto IL_0050;
			__obf_state_966_1:
				{
					((RepeatedField<ulong>)(mailIdList_)).Add((IEnumerable<ulong>)(other.mailIdList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0050:
				goto __obf_state_966_1;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (num2 != (uint)16)
						{
							num = 4;
							continue;
						}
						goto IL_00e5;
					case 6:
						((ZoneMailDeleteReq)(this)).Type = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if (num2 != (uint)18)
						{
							num = 0;
							continue;
						}
						goto IL_00e5;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					default:
						num = ((num2 == (uint)8) ? 6 : 3);
						continue;
					case 2:
						{
							((RepeatedField<ulong>)(mailIdList_)).AddEntriesFrom(ref input, (FieldCodec<ulong>)(_repeated_mailIdList_codec));
							break;
						}
						IL_00e5:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
