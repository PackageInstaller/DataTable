namespace Vcm.Protocol
{
	public sealed class ZoneChessBagRenameReq : IMessage<ZoneChessBagRenameReq>, IMessage, IEquatable<ZoneChessBagRenameReq>, IDeepCloneable<ZoneChessBagRenameReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneChessBagRenameReq> _parser = new MessageParser<ZoneChessBagRenameReq>(() => new ZoneChessBagRenameReq());

		private UnknownFieldSet _unknownFields;

		public const int BagSlotFieldNumber = 1;

		private int bagSlot_;

		public const int NameFieldNumber = 2;

		private string name_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<ZoneChessBagRenameReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleChessReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneChessBagRenameReq.Descriptor;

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
		public string Name
		{
			get
			{
				return name_;
			}
			set
			{
				name_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ZoneChessBagRenameReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneChessBagRenameReq(ZoneChessBagRenameReq other)
			: this()
		{
			bagSlot_ = other.bagSlot_;
			name_ = other.name_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneChessBagRenameReq Clone()
		{
			return new ZoneChessBagRenameReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneChessBagRenameReq)(this)).Equals((ZoneChessBagRenameReq)(other as ZoneChessBagRenameReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneChessBagRenameReq other)
		{
			int num = ((other == null) ? 6 : 1);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 0:
					num = ((((ZoneChessBagRenameReq)(this)).Name != ((ZoneChessBagRenameReq)(other)).Name) ? 5 : 7);
					break;
				case 3:
					return (byte)(0) != 0;
				case 4:
					num = ((((ZoneChessBagRenameReq)(this)).BagSlot == ((ZoneChessBagRenameReq)(other)).BagSlot) ? 0 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 1:
					num = ((other != this) ? 4 : 2);
					break;
				case 7:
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
					if (((ZoneChessBagRenameReq)(this)).Name.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_008e;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneChessBagRenameReq)(this)).BagSlot.GetHashCode()));
					goto IL_007b;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((ZoneChessBagRenameReq)(this)).BagSlot != 0)
					{
						num = 4;
						continue;
					}
					goto IL_007b;
				case 2:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneChessBagRenameReq)(this)).Name.GetHashCode()));
						goto IL_008e;
					}
					IL_008e:
					num = 2;
					continue;
					IL_007b:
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
						goto __obf_state_597_default;
			__obf_state_597_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneChessBagRenameReq)(this)).Name));
				goto IL_008a;
			__obf_state_597_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_597_3:
				if (((ZoneChessBagRenameReq)(this)).Name.Length != 0)
				{
					goto __obf_state_597_1;
				}
				goto IL_008a;
			__obf_state_597_default:
				if (((ZoneChessBagRenameReq)(this)).BagSlot != 0)
				{
					goto __obf_state_597_5;
				}
				goto IL_0077;
			__obf_state_597_2:
				if (_unknownFields != null)
				{
					goto __obf_state_597_0;
				}
				return;
			__obf_state_597_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneChessBagRenameReq)(this)).BagSlot));
					goto IL_0077;
				}
			IL_0077:
				goto __obf_state_597_3;
			IL_008a:
				goto __obf_state_597_2;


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
				case 3:
					if (((ZoneChessBagRenameReq)(this)).Name.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_008b;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((ZoneChessBagRenameReq)(this)).Name));
					goto IL_008b;
				case 1:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneChessBagRenameReq)(this)).BagSlot != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0080;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneChessBagRenameReq)(this)).BagSlot));
						goto IL_0080;
					}
					IL_0080:
					num = 3;
					continue;
					IL_008b:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneChessBagRenameReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_598_default;
			__obf_state_598_4:
				if (((ZoneChessBagRenameReq)(other)).Name.Length != 0)
				{
					goto __obf_state_598_3;
				}
				goto IL_0068;
			__obf_state_598_default:
				if (((ZoneChessBagRenameReq)(other)).BagSlot != 0)
				{
					goto __obf_state_598_0;
				}
				goto IL_0049;
			__obf_state_598_0:
				((ZoneChessBagRenameReq)(this)).BagSlot = (((ZoneChessBagRenameReq)(other)).BagSlot);
				goto IL_0049;
			__obf_state_598_3:
				((ZoneChessBagRenameReq)(this)).Name = (string)(((ZoneChessBagRenameReq)(other)).Name);
				goto IL_0068;
			__obf_state_598_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0068:
				goto __obf_state_598_2;
			IL_0049:
				goto __obf_state_598_4;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 0:
						num = ((num2 != (uint)18) ? 3 : 1);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((ZoneChessBagRenameReq)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					case 2:
						((ZoneChessBagRenameReq)(this)).BagSlot = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
