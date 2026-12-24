namespace Vcm.Protocol
{
	public sealed class ClientValidHeartBeatReq : IMessage<ClientValidHeartBeatReq>, IMessage, IEquatable<ClientValidHeartBeatReq>, IDeepCloneable<ClientValidHeartBeatReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ClientValidHeartBeatReq> _parser = new MessageParser<ClientValidHeartBeatReq>(() => new ClientValidHeartBeatReq());

		private UnknownFieldSet _unknownFields;

		public const int SeqFieldNumber = 1;

		private ulong seq_;

		[DebuggerNonUserCode]
		public static MessageParser<ClientValidHeartBeatReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ClientValidCmdReflection.Descriptor)).MessageTypes[11];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ClientValidHeartBeatReq.Descriptor;

		[DebuggerNonUserCode]
		public ulong Seq
		{
			get
			{
				return seq_;
			}
			set
			{
				seq_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ClientValidHeartBeatReq()
		{
		}

		[DebuggerNonUserCode]
		public ClientValidHeartBeatReq(ClientValidHeartBeatReq other)
			: this()
		{
			seq_ = other.seq_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ClientValidHeartBeatReq Clone()
		{
			return new ClientValidHeartBeatReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ClientValidHeartBeatReq)(this)).Equals((ClientValidHeartBeatReq)(other as ClientValidHeartBeatReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ClientValidHeartBeatReq other)
		{
			int num = ((other == null) ? 4 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 3:
					num = ((((ClientValidHeartBeatReq)(this)).Seq != ((ClientValidHeartBeatReq)(other)).Seq) ? 2 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(1) != 0;
				case 1:
					num = ((other == this) ? 5 : 3);
					break;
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					num2 ^= ((ClientValidHeartBeatReq)(this)).Seq.GetHashCode();
					goto IL_0069;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((ClientValidHeartBeatReq)(this)).Seq != 0L)
						{
							num = 3;
							continue;
						}
						goto IL_0069;
					}
					IL_0069:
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
						goto __obf_state_30_default;
			__obf_state_30_default:
				if (((ClientValidHeartBeatReq)(this)).Seq != 0L)
				{
					goto __obf_state_30_3;
				}
				goto IL_002e;
			__obf_state_30_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((ClientValidHeartBeatReq)(this)).Seq));
				goto IL_002e;
			__obf_state_30_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_30_2:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_30_1;
					}
					return;
				}
			IL_002e:
				goto __obf_state_30_2;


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
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeUInt64Size((((ClientValidHeartBeatReq)(this)).Seq))));
					goto IL_00ae;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					{
						num2 = 0;
						if (((ClientValidHeartBeatReq)(this)).Seq != 0L)
						{
							num = 3;
							continue;
						}
						goto IL_00ae;
					}
					IL_00ae:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ClientValidHeartBeatReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_31_default;
			__obf_state_31_default:
				if (((ClientValidHeartBeatReq)(other)).Seq != 0L)
				{
					goto __obf_state_31_0;
				}
				goto IL_0058;
			__obf_state_31_0:
				((ClientValidHeartBeatReq)(this)).Seq = (((ClientValidHeartBeatReq)(other)).Seq);
				goto IL_0058;
			__obf_state_31_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0058:
				goto __obf_state_31_2;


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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 0 : 1);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 0:
						((ClientValidHeartBeatReq)(this)).Seq = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					}
					break;
				}
			}
		}
	}
}
