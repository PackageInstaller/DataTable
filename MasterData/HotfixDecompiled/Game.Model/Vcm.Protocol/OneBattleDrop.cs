namespace Vcm.Protocol
{
	public sealed class OneBattleDrop : IMessage<OneBattleDrop>, IMessage, IEquatable<OneBattleDrop>, IDeepCloneable<OneBattleDrop>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<OneBattleDrop> _parser = new MessageParser<OneBattleDrop>(() => new OneBattleDrop());

		private UnknownFieldSet _unknownFields;

		public const int ItemsFieldNumber = 1;

		private static readonly FieldCodec<PackDropItem> _repeated_items_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<PackDropItem>)(PackDropItem.Parser));

		private readonly RepeatedField<PackDropItem> items_ = new RepeatedField<PackDropItem>();

		public const int TimeStampFieldNumber = 2;

		private long timeStamp_;

		[DebuggerNonUserCode]
		public static MessageParser<OneBattleDrop> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((204414885), (71198922))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => OneBattleDrop.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<PackDropItem> Items => items_;

		[DebuggerNonUserCode]
		public long TimeStamp
		{
			get
			{
				return timeStamp_;
			}
			set
			{
				timeStamp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public OneBattleDrop()
		{
		}

		[DebuggerNonUserCode]
		public OneBattleDrop(OneBattleDrop other)
			: this()
		{
			items_ = ((RepeatedField<PackDropItem>)(other.items_)).Clone();
			timeStamp_ = other.timeStamp_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public OneBattleDrop Clone()
		{
			return new OneBattleDrop(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((OneBattleDrop)(this)).Equals((OneBattleDrop)(other as OneBattleDrop));
		}

		[DebuggerNonUserCode]
		public bool Equals(OneBattleDrop other)
		{
			int num = ((other != null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((other != this) ? 6 : 0);
					break;
				case 7:
					num = ((((OneBattleDrop)(this)).TimeStamp != ((OneBattleDrop)(other)).TimeStamp) ? 1 : 2);
					break;
				case 4:
					return (byte)(0) != 0;
				case 6:
					num = (((RepeatedField<PackDropItem>)(items_)).Equals((RepeatedField<PackDropItem>)(other.items_)) ? 7 : 4);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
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
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 ^= ((OneBattleDrop)(this)).TimeStamp.GetHashCode();
					goto IL_0030;
				default:
					num2 = 1;
					num2 ^= items_.GetHashCode();
					if (((OneBattleDrop)(this)).TimeStamp != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_0030;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0030:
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
						goto __obf_state_120_default;
			__obf_state_120_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_120_default:
				((RepeatedField<PackDropItem>)(items_)).WriteTo(ref output, (FieldCodec<PackDropItem>)(_repeated_items_codec));
				if (((OneBattleDrop)(this)).TimeStamp != 0L)
				{
					goto __obf_state_120_1;
				}
				goto IL_0034;
			__obf_state_120_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((OneBattleDrop)(this)).TimeStamp));
				goto IL_0034;
			__obf_state_120_2:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_120_3;
					}
					return;
				}
			IL_0034:
				goto __obf_state_120_2;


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
				default:
					num2 = 0;
					num2 += ((RepeatedField<PackDropItem>)(items_)).CalculateSize((FieldCodec<PackDropItem>)(_repeated_items_codec));
					if (((OneBattleDrop)(this)).TimeStamp != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_00a5;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((OneBattleDrop)(this)).TimeStamp));
					goto IL_00a5;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_00a5:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(OneBattleDrop other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_121_default;
			__obf_state_121_0:
				((OneBattleDrop)(this)).TimeStamp = (((OneBattleDrop)(other)).TimeStamp);
				goto IL_0034;
			__obf_state_121_default:
				((RepeatedField<PackDropItem>)(items_)).Add((IEnumerable<PackDropItem>)(other.items_));
				if (((OneBattleDrop)(other)).TimeStamp != 0L)
				{
					goto __obf_state_121_0;
				}
				goto IL_0034;
			__obf_state_121_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0034:
				goto __obf_state_121_1;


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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((OneBattleDrop)(this)).TimeStamp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					default:
						num = ((num2 != (uint)(10)) ? 2 : 5);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 5:
						((RepeatedField<PackDropItem>)(items_)).AddEntriesFrom(ref input, (FieldCodec<PackDropItem>)(_repeated_items_codec));
						break;
					case 2:
						num = ((num2 == (uint)16) ? 4 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
