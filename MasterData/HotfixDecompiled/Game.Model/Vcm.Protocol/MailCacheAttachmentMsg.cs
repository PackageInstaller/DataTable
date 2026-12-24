namespace Vcm.Protocol
{
	public sealed class MailCacheAttachmentMsg : IMessage<MailCacheAttachmentMsg>, IMessage, IEquatable<MailCacheAttachmentMsg>, IDeepCloneable<MailCacheAttachmentMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<MailCacheAttachmentMsg> _parser = new MessageParser<MailCacheAttachmentMsg>(() => new MailCacheAttachmentMsg());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int CountFieldNumber = 2;

		private int count_;

		[DebuggerNonUserCode]
		public static MessageParser<MailCacheAttachmentMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[25];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => MailCacheAttachmentMsg.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Count
		{
			get
			{
				return count_;
			}
			set
			{
				count_ = value;
			}
		}

		[DebuggerNonUserCode]
		public MailCacheAttachmentMsg()
		{
		}

		[DebuggerNonUserCode]
		public MailCacheAttachmentMsg(MailCacheAttachmentMsg other)
			: this()
		{
			id_ = other.id_;
			count_ = other.count_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public MailCacheAttachmentMsg Clone()
		{
			return new MailCacheAttachmentMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((MailCacheAttachmentMsg)(this)).Equals((MailCacheAttachmentMsg)(other as MailCacheAttachmentMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(MailCacheAttachmentMsg other)
		{
			int num = ((other == null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((((MailCacheAttachmentMsg)(this)).Id == ((MailCacheAttachmentMsg)(other)).Id) ? 0 : 1);
					break;
				case 0:
					num = ((((MailCacheAttachmentMsg)(this)).Count == ((MailCacheAttachmentMsg)(other)).Count) ? 3 : 6);
					break;
				case 5:
					num = ((other == this) ? 7 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 3:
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					if (((MailCacheAttachmentMsg)(this)).Count != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00e3;
				case 3:
					num2 ^= ((MailCacheAttachmentMsg)(this)).Count.GetHashCode();
					goto IL_00e3;
				case 4:
					num2 = ExprUtility.Xor((num2), (((MailCacheAttachmentMsg)(this)).Id.GetHashCode()));
					goto IL_00af;
				default:
					{
						num2 = 1;
						if (((MailCacheAttachmentMsg)(this)).Id != 0)
						{
							num = 4;
							continue;
						}
						goto IL_00af;
					}
					IL_00af:
					num = 2;
					continue;
					IL_00e3:
					num = 5;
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
						goto __obf_state_76_default;
			__obf_state_76_1:
				if (((MailCacheAttachmentMsg)(this)).Count != 0)
				{
					goto __obf_state_76_3;
				}
				goto IL_00dd;
			__obf_state_76_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((MailCacheAttachmentMsg)(this)).Count));
				goto IL_00dd;
			__obf_state_76_0:
				if (_unknownFields != null)
				{
					goto __obf_state_76_4;
				}
				return;
			__obf_state_76_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((MailCacheAttachmentMsg)(this)).Id));
				goto IL_00c7;
			__obf_state_76_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_76_default:
				{
					if (((MailCacheAttachmentMsg)(this)).Id != 0)
					{
						goto __obf_state_76_2;
					}
					goto IL_00c7;
				}
			IL_00c7:
				goto __obf_state_76_1;
			IL_00dd:
				goto __obf_state_76_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((MailCacheAttachmentMsg)(this)).Id));
					goto IL_010d;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					if (((MailCacheAttachmentMsg)(this)).Count != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0095;
				default:
					num2 = 0;
					if (((MailCacheAttachmentMsg)(this)).Id != 0)
					{
						num = 2;
						continue;
					}
					goto IL_010d;
				case 4:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((MailCacheAttachmentMsg)(this)).Count))));
						goto IL_0095;
					}
					IL_010d:
					num = 1;
					continue;
					IL_0095:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(MailCacheAttachmentMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_77_default;
			__obf_state_77_4:
				((MailCacheAttachmentMsg)(this)).Count = (((MailCacheAttachmentMsg)(other)).Count);
				goto IL_00a1;
			__obf_state_77_1:
				if (((MailCacheAttachmentMsg)(other)).Count != 0)
				{
					goto __obf_state_77_4;
				}
				goto IL_00a1;
			__obf_state_77_2:
				((MailCacheAttachmentMsg)(this)).Id = (((MailCacheAttachmentMsg)(other)).Id);
				goto IL_0086;
			__obf_state_77_default:
				if (((MailCacheAttachmentMsg)(other)).Id != 0)
				{
					goto __obf_state_77_2;
				}
				goto IL_0086;
			__obf_state_77_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0086:
				goto __obf_state_77_1;
			IL_00a1:
				goto __obf_state_77_0;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 3:
						num = ((num2 == (uint)16) ? 4 : 1);
						continue;
					case 4:
						((MailCacheAttachmentMsg)(this)).Count = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)8) ? 3 : 2);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((MailCacheAttachmentMsg)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
