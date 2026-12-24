namespace Vcm.Protocol
{
	public sealed class ZoneMemoryCardRecycleReq : IMessage<ZoneMemoryCardRecycleReq>, IMessage, IEquatable<ZoneMemoryCardRecycleReq>, IDeepCloneable<ZoneMemoryCardRecycleReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneMemoryCardRecycleReq> _parser = new MessageParser<ZoneMemoryCardRecycleReq>(() => new ZoneMemoryCardRecycleReq());

		private UnknownFieldSet _unknownFields;

		public const int CardIdFieldNumber = 1;

		private int cardId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMemoryCardRecycleReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMemoryCardReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMemoryCardRecycleReq.Descriptor;

		[DebuggerNonUserCode]
		public int CardId
		{
			get
			{
				return cardId_;
			}
			set
			{
				cardId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardRecycleReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardRecycleReq(ZoneMemoryCardRecycleReq other)
			: this()
		{
			cardId_ = other.cardId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardRecycleReq Clone()
		{
			return new ZoneMemoryCardRecycleReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMemoryCardRecycleReq)(this)).Equals((ZoneMemoryCardRecycleReq)(other as ZoneMemoryCardRecycleReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMemoryCardRecycleReq other)
		{
			int num = ((other != null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other != this) ? 1 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((((ZoneMemoryCardRecycleReq)(this)).CardId != ((ZoneMemoryCardRecycleReq)(other)).CardId) ? 0 : 4);
					break;
				case 0:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= ((ZoneMemoryCardRecycleReq)(this)).CardId.GetHashCode();
					goto IL_0068;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					{
						num2 = 1;
						if (((ZoneMemoryCardRecycleReq)(this)).CardId != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0068;
					}
					IL_0068:
					num = 3;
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
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardRecycleReq)(this)).CardId));
					break;
				default:
					if (((ZoneMemoryCardRecycleReq)(this)).CardId != 0)
					{
						num = 0;
						continue;
					}
					break;
				}
				num = 3;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardRecycleReq)(this)).CardId))));
					goto IL_001e;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((ZoneMemoryCardRecycleReq)(this)).CardId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_001e:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMemoryCardRecycleReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_987_default;
			__obf_state_987_1:
				((ZoneMemoryCardRecycleReq)(this)).CardId = (((ZoneMemoryCardRecycleReq)(other)).CardId);
				goto IL_0029;
			__obf_state_987_default:
				if (((ZoneMemoryCardRecycleReq)(other)).CardId != 0)
				{
					goto __obf_state_987_1;
				}
				goto IL_0029;
			__obf_state_987_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0029:
				goto __obf_state_987_2;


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
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 1:
						((ZoneMemoryCardRecycleReq)(this)).CardId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
