namespace Vcm.Protocol
{
	public sealed class ZoneItemClearRecentReq : IMessage<ZoneItemClearRecentReq>, IMessage, IEquatable<ZoneItemClearRecentReq>, IDeepCloneable<ZoneItemClearRecentReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneItemClearRecentReq> _parser = new MessageParser<ZoneItemClearRecentReq>(() => new ZoneItemClearRecentReq());

		private UnknownFieldSet _unknownFields;

		public const int BagTypeFieldNumber = 1;

		private int bagType_;

		public const int PosListFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_posList_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> posList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneItemClearRecentReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleItemReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneItemClearRecentReq.Descriptor;

		[DebuggerNonUserCode]
		public int BagType
		{
			get
			{
				return bagType_;
			}
			set
			{
				bagType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> PosList => posList_;

		[DebuggerNonUserCode]
		public ZoneItemClearRecentReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneItemClearRecentReq(ZoneItemClearRecentReq other)
			: this()
		{
			bagType_ = other.bagType_;
			posList_ = ((RepeatedField<int>)(other.posList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneItemClearRecentReq Clone()
		{
			return new ZoneItemClearRecentReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneItemClearRecentReq)(this)).Equals((ZoneItemClearRecentReq)(other as ZoneItemClearRecentReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneItemClearRecentReq other)
		{
			int num = ((other != null) ? 5 : 7);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((!((RepeatedField<int>)(posList_)).Equals((RepeatedField<int>)(other.posList_))) ? 0 : 3);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((ZoneItemClearRecentReq)(this)).BagType != ((ZoneItemClearRecentReq)(other)).BagType) ? 2 : 6);
					break;
				case 1:
					return (byte)(1) != 0;
				case 5:
					num = ((other != this) ? 4 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneItemClearRecentReq)(this)).BagType != 0)
					{
						num = 1;
						continue;
					}
					goto IL_009e;
				case 2:
					num2 ^= posList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneItemClearRecentReq)(this)).BagType.GetHashCode()));
					goto IL_009e;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_009e:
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
						goto __obf_state_940_default;
			__obf_state_940_default:
				if (((ZoneItemClearRecentReq)(this)).BagType != 0)
				{
					goto __obf_state_940_2;
				}
				goto IL_009b;
			__obf_state_940_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_940_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneItemClearRecentReq)(this)).BagType));
				goto IL_009b;
			__obf_state_940_1:
				{
					((RepeatedField<int>)(posList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_posList_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_940_3;
					}
					return;
				}
			IL_009b:
				goto __obf_state_940_1;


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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(posList_)).CalculateSize((FieldCodec<int>)(_repeated_posList_codec))));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneItemClearRecentReq)(this)).BagType));
					goto IL_0036;
				default:
					{
						num2 = 0;
						if (((ZoneItemClearRecentReq)(this)).BagType != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0036;
					}
					IL_0036:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneItemClearRecentReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_941_default;
			__obf_state_941_default:
				if (((ZoneItemClearRecentReq)(other)).BagType != 0)
				{
					goto __obf_state_941_1;
				}
				goto IL_0034;
			__obf_state_941_1:
				((ZoneItemClearRecentReq)(this)).BagType = (((ZoneItemClearRecentReq)(other)).BagType);
				goto IL_0034;
			__obf_state_941_0:
				{
					((RepeatedField<int>)(posList_)).Add((IEnumerable<int>)(other.posList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0034:
				goto __obf_state_941_0;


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
					default:
						num = ((num2 == (uint)8) ? 4 : 2);
						continue;
					case 2:
						if (num2 != (uint)16)
						{
							num = 3;
							continue;
						}
						goto IL_0053;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 4:
						((ZoneItemClearRecentReq)(this)).BagType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((RepeatedField<int>)(posList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_posList_codec));
						break;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						{
							if (num2 != (uint)18)
							{
								num = 6;
								continue;
							}
							goto IL_0053;
						}
						IL_0053:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
