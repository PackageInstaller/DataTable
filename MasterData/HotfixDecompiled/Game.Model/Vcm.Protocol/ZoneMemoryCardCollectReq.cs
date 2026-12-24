namespace Vcm.Protocol
{
	public sealed class ZoneMemoryCardCollectReq : IMessage<ZoneMemoryCardCollectReq>, IMessage, IEquatable<ZoneMemoryCardCollectReq>, IDeepCloneable<ZoneMemoryCardCollectReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneMemoryCardCollectReq> _parser = new MessageParser<ZoneMemoryCardCollectReq>(() => new ZoneMemoryCardCollectReq());

		private UnknownFieldSet _unknownFields;

		public const int CardIdFieldNumber = 1;

		private int cardId_;

		public const int IsFavoritedFieldNumber = 2;

		private bool isFavorited_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMemoryCardCollectReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMemoryCardReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMemoryCardCollectReq.Descriptor;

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
		public bool IsFavorited
		{
			get
			{
				return isFavorited_;
			}
			set
			{
				isFavorited_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardCollectReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardCollectReq(ZoneMemoryCardCollectReq other)
			: this()
		{
			cardId_ = other.cardId_;
			isFavorited_ = other.isFavorited_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardCollectReq Clone()
		{
			return new ZoneMemoryCardCollectReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMemoryCardCollectReq)(this)).Equals((ZoneMemoryCardCollectReq)(other as ZoneMemoryCardCollectReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMemoryCardCollectReq other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 6:
					num = ((((ZoneMemoryCardCollectReq)(this)).CardId != ((ZoneMemoryCardCollectReq)(other)).CardId) ? 7 : 5);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 1 : 6);
					break;
				case 5:
					num = ((((ZoneMemoryCardCollectReq)(this)).IsFavorited == ((ZoneMemoryCardCollectReq)(other)).IsFavorited) ? 4 : 2);
					break;
				case 4:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneMemoryCardCollectReq)(this)).CardId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00de;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneMemoryCardCollectReq)(this)).CardId.GetHashCode()));
					goto IL_00de;
				case 0:
					if (((ZoneMemoryCardCollectReq)(this)).IsFavorited)
					{
						num = 1;
						continue;
					}
					goto IL_00d3;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneMemoryCardCollectReq)(this)).IsFavorited.GetHashCode()));
					goto IL_00d3;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_00de:
					num = 0;
					continue;
					IL_00d3:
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
						goto __obf_state_990_default;
			__obf_state_990_default:
				if (((ZoneMemoryCardCollectReq)(this)).CardId != 0)
				{
					goto __obf_state_990_3;
				}
				goto IL_00c7;
			__obf_state_990_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_990_5:
				if (((ZoneMemoryCardCollectReq)(this)).IsFavorited)
				{
					goto __obf_state_990_1;
				}
				goto IL_00d2;
			__obf_state_990_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardCollectReq)(this)).CardId));
				goto IL_00c7;
			__obf_state_990_4:
				if (_unknownFields != null)
				{
					goto __obf_state_990_2;
				}
				return;
			__obf_state_990_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneMemoryCardCollectReq)(this)).IsFavorited ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00d2;
				}
			IL_00c7:
				goto __obf_state_990_5;
			IL_00d2:
				goto __obf_state_990_4;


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
					num2 = 0;
					if (((ZoneMemoryCardCollectReq)(this)).CardId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0082;
				case 5:
					if (((ZoneMemoryCardCollectReq)(this)).IsFavorited)
					{
						num = 4;
						continue;
					}
					goto IL_00bc;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardCollectReq)(this)).CardId));
					goto IL_0082;
				case 4:
					{
						num2 += 2;
						goto IL_00bc;
					}
					IL_0082:
					num = 5;
					continue;
					IL_00bc:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMemoryCardCollectReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_991_default;
			__obf_state_991_3:
				if (((ZoneMemoryCardCollectReq)(other)).IsFavorited)
				{
					goto __obf_state_991_1;
				}
				goto IL_0090;
			__obf_state_991_4:
				((ZoneMemoryCardCollectReq)(this)).CardId = (((ZoneMemoryCardCollectReq)(other)).CardId);
				goto IL_006b;
			__obf_state_991_default:
				if (((ZoneMemoryCardCollectReq)(other)).CardId != 0)
				{
					goto __obf_state_991_4;
				}
				goto IL_006b;
			__obf_state_991_1:
				((ZoneMemoryCardCollectReq)(this)).IsFavorited = ((((ZoneMemoryCardCollectReq)(other)).IsFavorited ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0090;
			__obf_state_991_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0090:
				goto __obf_state_991_2;
			IL_006b:
				goto __obf_state_991_3;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 5:
						((ZoneMemoryCardCollectReq)(this)).CardId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((ZoneMemoryCardCollectReq)(this)).IsFavorited = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					default:
						num = ((num2 == (uint)8) ? 5 : 1);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 != (uint)16) ? 4 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
