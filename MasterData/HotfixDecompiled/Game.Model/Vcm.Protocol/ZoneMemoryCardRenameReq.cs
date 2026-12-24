namespace Vcm.Protocol
{
	public sealed class ZoneMemoryCardRenameReq : IMessage<ZoneMemoryCardRenameReq>, IMessage, IEquatable<ZoneMemoryCardRenameReq>, IDeepCloneable<ZoneMemoryCardRenameReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneMemoryCardRenameReq> _parser = new MessageParser<ZoneMemoryCardRenameReq>(() => new ZoneMemoryCardRenameReq());

		private UnknownFieldSet _unknownFields;

		public const int CardIdFieldNumber = 1;

		private int cardId_;

		public const int NameFieldNumber = 2;

		private string name_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMemoryCardRenameReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMemoryCardReflection.Descriptor)).MessageTypes[10];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMemoryCardRenameReq.Descriptor;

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
		public ZoneMemoryCardRenameReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardRenameReq(ZoneMemoryCardRenameReq other)
			: this()
		{
			cardId_ = other.cardId_;
			name_ = other.name_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardRenameReq Clone()
		{
			return new ZoneMemoryCardRenameReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMemoryCardRenameReq)(this)).Equals((ZoneMemoryCardRenameReq)(other as ZoneMemoryCardRenameReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMemoryCardRenameReq other)
		{
			int num = ((other != null) ? 4 : 3);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other == this) ? 0 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((ZoneMemoryCardRenameReq)(this)).Name != ((ZoneMemoryCardRenameReq)(other)).Name) ? 6 : 2);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = ((((ZoneMemoryCardRenameReq)(this)).CardId == ((ZoneMemoryCardRenameReq)(other)).CardId) ? 1 : 7);
					break;
				case 7:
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
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 ^= ((ZoneMemoryCardRenameReq)(this)).CardId.GetHashCode();
					goto IL_0036;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((ZoneMemoryCardRenameReq)(this)).CardId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0036;
				case 4:
					num2 ^= ((ZoneMemoryCardRenameReq)(this)).Name.GetHashCode();
					goto IL_00cd;
				case 0:
					{
						if (((ZoneMemoryCardRenameReq)(this)).Name.Length != 0)
						{
							num = 4;
							continue;
						}
						goto IL_00cd;
					}
					IL_0036:
					num = 0;
					continue;
					IL_00cd:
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
						goto __obf_state_994_default;
			__obf_state_994_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_994_0:
				if (((ZoneMemoryCardRenameReq)(this)).Name.Length != 0)
				{
					goto __obf_state_994_4;
				}
				goto IL_00b4;
			__obf_state_994_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneMemoryCardRenameReq)(this)).Name));
				goto IL_00b4;
			__obf_state_994_default:
				if (((ZoneMemoryCardRenameReq)(this)).CardId != 0)
				{
					goto __obf_state_994_1;
				}
				goto IL_0058;
			__obf_state_994_5:
				if (_unknownFields != null)
				{
					goto __obf_state_994_3;
				}
				return;
			__obf_state_994_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardRenameReq)(this)).CardId));
					goto IL_0058;
				}
			IL_00b4:
				goto __obf_state_994_5;
			IL_0058:
				goto __obf_state_994_0;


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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((ZoneMemoryCardRenameReq)(this)).CardId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_002e;
				case 5:
					if (((ZoneMemoryCardRenameReq)(this)).Name.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0109;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((ZoneMemoryCardRenameReq)(this)).Name));
					goto IL_0109;
				case 2:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardRenameReq)(this)).CardId));
						goto IL_002e;
					}
					IL_0109:
					num = 3;
					continue;
					IL_002e:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMemoryCardRenameReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_995_default;
			__obf_state_995_1:
				((ZoneMemoryCardRenameReq)(this)).Name = (string)(((ZoneMemoryCardRenameReq)(other)).Name);
				goto IL_0045;
			__obf_state_995_default:
				if (((ZoneMemoryCardRenameReq)(other)).CardId != 0)
				{
					goto __obf_state_995_4;
				}
				goto IL_004d;
			__obf_state_995_3:
				if (((ZoneMemoryCardRenameReq)(other)).Name.Length != 0)
				{
					goto __obf_state_995_1;
				}
				goto IL_0045;
			__obf_state_995_4:
				((ZoneMemoryCardRenameReq)(this)).CardId = (((ZoneMemoryCardRenameReq)(other)).CardId);
				goto IL_004d;
			__obf_state_995_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0045:
				goto __obf_state_995_2;
			IL_004d:
				goto __obf_state_995_3;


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
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((ZoneMemoryCardRenameReq)(this)).CardId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 0:
						((ZoneMemoryCardRenameReq)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 5:
						num = ((num2 == (uint)18) ? 0 : 4);
						continue;
					default:
						num = ((num2 != (uint)8) ? 5 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
