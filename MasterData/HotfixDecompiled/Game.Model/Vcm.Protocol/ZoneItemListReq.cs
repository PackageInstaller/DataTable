namespace Vcm.Protocol
{
	public sealed class ZoneItemListReq : IMessage<ZoneItemListReq>, IMessage, IEquatable<ZoneItemListReq>, IDeepCloneable<ZoneItemListReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneItemListReq> _parser = new MessageParser<ZoneItemListReq>(() => new ZoneItemListReq());

		private UnknownFieldSet _unknownFields;

		public const int BagTypeFieldNumber = 1;

		private int bagType_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneItemListReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleItemReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneItemListReq.Descriptor;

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
		public ZoneItemListReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneItemListReq(ZoneItemListReq other)
			: this()
		{
			bagType_ = other.bagType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneItemListReq Clone()
		{
			return new ZoneItemListReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneItemListReq)(this)).Equals((ZoneItemListReq)(other as ZoneItemListReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneItemListReq other)
		{
			int num = ((other == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((ZoneItemListReq)(this)).BagType != ((ZoneItemListReq)(other)).BagType) ? 5 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 1:
					num = ((other == this) ? 0 : 4);
					break;
				case 3:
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
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 ^= ((ZoneItemListReq)(this)).BagType.GetHashCode();
					goto IL_0060;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((ZoneItemListReq)(this)).BagType != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0060;
					}
					IL_0060:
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
						goto __obf_state_947_default;
			__obf_state_947_default:
				if (((ZoneItemListReq)(this)).BagType != 0)
				{
					goto __obf_state_947_2;
				}
				goto IL_007a;
			__obf_state_947_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_947_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneItemListReq)(this)).BagType));
				goto IL_007a;
			__obf_state_947_1:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_947_3;
					}
					return;
				}
			IL_007a:
				goto __obf_state_947_1;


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
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneItemListReq)(this)).BagType));
					goto IL_0094;
				default:
					{
						num2 = 0;
						if (((ZoneItemListReq)(this)).BagType != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0094;
					}
					IL_0094:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneItemListReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_948_default;
			__obf_state_948_default:
				if (((ZoneItemListReq)(other)).BagType != 0)
				{
					goto __obf_state_948_0;
				}
				goto IL_0040;
			__obf_state_948_0:
				((ZoneItemListReq)(this)).BagType = (((ZoneItemListReq)(other)).BagType);
				goto IL_0040;
			__obf_state_948_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0040:
				goto __obf_state_948_1;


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
						((ZoneItemListReq)(this)).BagType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 3 : 2);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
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
