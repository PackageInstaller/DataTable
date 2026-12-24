namespace Vcm.Protocol
{
	public sealed class ZoneChessBagUnlockReq : IMessage<ZoneChessBagUnlockReq>, IMessage, IEquatable<ZoneChessBagUnlockReq>, IDeepCloneable<ZoneChessBagUnlockReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneChessBagUnlockReq> _parser = new MessageParser<ZoneChessBagUnlockReq>(() => new ZoneChessBagUnlockReq());

		private UnknownFieldSet _unknownFields;

		public const int BagSlotFieldNumber = 1;

		private int bagSlot_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneChessBagUnlockReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleChessReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneChessBagUnlockReq.Descriptor;

		[DebuggerNonUserCode]
		public int BagSlot
		{
			get
			{
				return bagSlot_;
			}
			set
			{
				bagSlot_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneChessBagUnlockReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneChessBagUnlockReq(ZoneChessBagUnlockReq other)
			: this()
		{
			bagSlot_ = other.bagSlot_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneChessBagUnlockReq Clone()
		{
			return new ZoneChessBagUnlockReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneChessBagUnlockReq)(this)).Equals((ZoneChessBagUnlockReq)(other as ZoneChessBagUnlockReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneChessBagUnlockReq other)
		{
			int num = ((other == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((ZoneChessBagUnlockReq)(this)).BagSlot == ((ZoneChessBagUnlockReq)(other)).BagSlot) ? 1 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((other == this) ? 2 : 4);
					break;
				case 5:
					return (byte)(0) != 0;
				case 1:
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
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 ^= ((ZoneChessBagUnlockReq)(this)).BagSlot.GetHashCode();
					goto IL_0038;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((ZoneChessBagUnlockReq)(this)).BagSlot != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0038;
					}
					IL_0038:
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
						goto __obf_state_593_default;
			__obf_state_593_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_593_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneChessBagUnlockReq)(this)).BagSlot));
				goto IL_0031;
			__obf_state_593_3:
				if (_unknownFields != null)
				{
					goto __obf_state_593_1;
				}
				return;
			__obf_state_593_default:
				{
					if (((ZoneChessBagUnlockReq)(this)).BagSlot != 0)
					{
						goto __obf_state_593_0;
					}
					goto IL_0031;
				}
			IL_0031:
				goto __obf_state_593_3;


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
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneChessBagUnlockReq)(this)).BagSlot))));
					goto IL_001e;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((ZoneChessBagUnlockReq)(this)).BagSlot != 0)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 1;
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
		public void MergeFrom(ZoneChessBagUnlockReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_594_default;
			__obf_state_594_default:
				if (((ZoneChessBagUnlockReq)(other)).BagSlot != 0)
				{
					goto __obf_state_594_2;
				}
				goto IL_0059;
			__obf_state_594_2:
				((ZoneChessBagUnlockReq)(this)).BagSlot = (((ZoneChessBagUnlockReq)(other)).BagSlot);
				goto IL_0059;
			__obf_state_594_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_594_0;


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
					case 2:
						((ZoneChessBagUnlockReq)(this)).BagSlot = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 3);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
