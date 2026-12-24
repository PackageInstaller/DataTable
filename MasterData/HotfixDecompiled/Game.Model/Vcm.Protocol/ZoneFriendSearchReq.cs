namespace Vcm.Protocol
{
	public sealed class ZoneFriendSearchReq : IMessage<ZoneFriendSearchReq>, IMessage, IEquatable<ZoneFriendSearchReq>, IDeepCloneable<ZoneFriendSearchReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneFriendSearchReq> _parser = new MessageParser<ZoneFriendSearchReq>(() => new ZoneFriendSearchReq());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private int type_;

		public const int GidFieldNumber = 2;

		private ulong gid_;

		public const int NameFieldNumber = 3;

		private string name_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFriendSearchReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleFriendReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFriendSearchReq.Descriptor;

		[DebuggerNonUserCode]
		public int Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ulong Gid
		{
			get
			{
				return gid_;
			}
			set
			{
				gid_ = value;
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
		public ZoneFriendSearchReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFriendSearchReq(ZoneFriendSearchReq other)
			: this()
		{
			type_ = other.type_;
			gid_ = other.gid_;
			name_ = other.name_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneFriendSearchReq Clone()
		{
			return new ZoneFriendSearchReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFriendSearchReq)(this)).Equals((ZoneFriendSearchReq)(other as ZoneFriendSearchReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFriendSearchReq other)
		{
			int num = ((other != null) ? 6 : 8);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((other == this) ? 5 : 1);
					break;
				case 1:
					num = ((((ZoneFriendSearchReq)(this)).Type == ((ZoneFriendSearchReq)(other)).Type) ? 4 : 3);
					break;
				case 0:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 4:
					num = ((((ZoneFriendSearchReq)(this)).Gid == ((ZoneFriendSearchReq)(other)).Gid) ? 9 : 2);
					break;
				case 9:
					num = ((!(((ZoneFriendSearchReq)(this)).Name != ((ZoneFriendSearchReq)(other)).Name)) ? 7 : 0);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 ^= ((ZoneFriendSearchReq)(this)).Gid.GetHashCode();
					goto IL_0036;
				default:
					num2 = 1;
					if (((ZoneFriendSearchReq)(this)).Type != 0)
					{
						num = 4;
						continue;
					}
					goto IL_003e;
				case 7:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					if (((ZoneFriendSearchReq)(this)).Gid != 0L)
					{
						num = 5;
						continue;
					}
					goto IL_0036;
				case 4:
					num2 ^= ((ZoneFriendSearchReq)(this)).Type.GetHashCode();
					goto IL_003e;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (((ZoneFriendSearchReq)(this)).Name.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00de;
				case 1:
					{
						num2 ^= ((ZoneFriendSearchReq)(this)).Name.GetHashCode();
						goto IL_00de;
					}
					IL_0036:
					num = 0;
					continue;
					IL_00de:
					num = 7;
					continue;
					IL_003e:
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
						goto __obf_state_876_default;
			__obf_state_876_3:
				if (((ZoneFriendSearchReq)(this)).Name.Length != 0)
				{
					goto __obf_state_876_0;
				}
				goto IL_00b9;
			__obf_state_876_7:
				if (_unknownFields != null)
				{
					goto __obf_state_876_4;
				}
				return;
			__obf_state_876_default:
				if (((ZoneFriendSearchReq)(this)).Type != 0)
				{
					goto __obf_state_876_2;
				}
				goto IL_0094;
			__obf_state_876_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((ZoneFriendSearchReq)(this)).Gid));
				goto IL_009f;
			__obf_state_876_6:
				if (((ZoneFriendSearchReq)(this)).Gid != 0L)
				{
					goto __obf_state_876_5;
				}
				goto IL_009f;
			__obf_state_876_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_876_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFriendSearchReq)(this)).Type));
				goto IL_0094;
			__obf_state_876_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneFriendSearchReq)(this)).Name));
					goto IL_00b9;
				}
			IL_00b9:
				goto __obf_state_876_7;
			IL_009f:
				goto __obf_state_876_3;
			IL_0094:
				goto __obf_state_876_6;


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
				case 7:
					if (((ZoneFriendSearchReq)(this)).Gid != 0L)
					{
						num = 6;
						continue;
					}
					goto IL_002e;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((ZoneFriendSearchReq)(this)).Name));
					goto IL_0055;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneFriendSearchReq)(this)).Type != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00e4;
				case 6:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeUInt64Size((((ZoneFriendSearchReq)(this)).Gid))));
					goto IL_002e;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneFriendSearchReq)(this)).Type));
					goto IL_00e4;
				case 0:
					if (((ZoneFriendSearchReq)(this)).Name.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0055;
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_0055:
					num = 2;
					continue;
					IL_002e:
					num = 0;
					continue;
					IL_00e4:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFriendSearchReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_877_default;
			__obf_state_877_5:
				if (((ZoneFriendSearchReq)(other)).Gid != 0L)
				{
					goto __obf_state_877_6;
				}
				goto IL_008f;
			__obf_state_877_2:
				((ZoneFriendSearchReq)(this)).Name = (string)(((ZoneFriendSearchReq)(other)).Name);
				goto IL_0046;
			__obf_state_877_4:
				if (((ZoneFriendSearchReq)(other)).Name.Length != 0)
				{
					goto __obf_state_877_2;
				}
				goto IL_0046;
			__obf_state_877_0:
				((ZoneFriendSearchReq)(this)).Type = (((ZoneFriendSearchReq)(other)).Type);
				goto IL_0084;
			__obf_state_877_default:
				if (((ZoneFriendSearchReq)(other)).Type != 0)
				{
					goto __obf_state_877_0;
				}
				goto IL_0084;
			__obf_state_877_6:
				((ZoneFriendSearchReq)(this)).Gid = (((ZoneFriendSearchReq)(other)).Gid);
				goto IL_008f;
			__obf_state_877_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0084:
				goto __obf_state_877_5;
			IL_008f:
				goto __obf_state_877_4;
			IL_0046:
				goto __obf_state_877_3;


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
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					case 4:
						((ZoneFriendSearchReq)(this)).Type = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 != (uint)16) ? 2 : 0);
						continue;
					case 0:
						((ZoneFriendSearchReq)(this)).Gid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					default:
						num = ((num2 != (uint)8) ? 1 : 4);
						continue;
					case 2:
						num = ((num2 != (uint)(26)) ? 5 : 7);
						continue;
					case 7:
						((ZoneFriendSearchReq)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					}
					break;
				}
			}
		}
	}
}
