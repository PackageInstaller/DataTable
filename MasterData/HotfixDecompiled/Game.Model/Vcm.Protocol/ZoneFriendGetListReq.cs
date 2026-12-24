namespace Vcm.Protocol
{
	public sealed class ZoneFriendGetListReq : IMessage<ZoneFriendGetListReq>, IMessage, IEquatable<ZoneFriendGetListReq>, IDeepCloneable<ZoneFriendGetListReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneFriendGetListReq> _parser = new MessageParser<ZoneFriendGetListReq>(() => new ZoneFriendGetListReq());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private int type_;

		public const int OffsetFieldNumber = 2;

		private int offset_;

		public const int LimitFieldNumber = 3;

		private int limit_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFriendGetListReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleFriendReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFriendGetListReq.Descriptor;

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
		public int Offset
		{
			get
			{
				return offset_;
			}
			set
			{
				offset_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Limit
		{
			get
			{
				return limit_;
			}
			set
			{
				limit_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFriendGetListReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFriendGetListReq(ZoneFriendGetListReq other)
			: this()
		{
			type_ = other.type_;
			offset_ = other.offset_;
			limit_ = other.limit_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneFriendGetListReq Clone()
		{
			return new ZoneFriendGetListReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFriendGetListReq)(this)).Equals((ZoneFriendGetListReq)(other as ZoneFriendGetListReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFriendGetListReq other)
		{
			int num = ((other == null) ? 9 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other != this) ? 4 : 6);
					break;
				case 3:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 4:
					num = ((((ZoneFriendGetListReq)(this)).Type == ((ZoneFriendGetListReq)(other)).Type) ? 5 : 3);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				case 5:
					num = ((((ZoneFriendGetListReq)(this)).Offset != ((ZoneFriendGetListReq)(other)).Offset) ? 7 : 2);
					break;
				case 2:
					num = ((((ZoneFriendGetListReq)(this)).Limit != ((ZoneFriendGetListReq)(other)).Limit) ? 8 : 1);
					break;
				case 1:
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
					num2 ^= ((ZoneFriendGetListReq)(this)).Limit.GetHashCode();
					goto IL_00ad;
				case 7:
					if (((ZoneFriendGetListReq)(this)).Offset != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0036;
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 ^= ((ZoneFriendGetListReq)(this)).Offset.GetHashCode();
					goto IL_0036;
				default:
					num2 = 1;
					if (((ZoneFriendGetListReq)(this)).Type != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0100;
				case 0:
					num2 ^= ((ZoneFriendGetListReq)(this)).Type.GetHashCode();
					goto IL_0100;
				case 4:
					if (((ZoneFriendGetListReq)(this)).Limit != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00ad;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_00ad:
					num = 2;
					continue;
					IL_0036:
					num = 4;
					continue;
					IL_0100:
					num = 7;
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
						goto __obf_state_872_default;
			__obf_state_872_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFriendGetListReq)(this)).Limit));
				goto IL_00d8;
			__obf_state_872_4:
				if (_unknownFields != null)
				{
					goto __obf_state_872_3;
				}
				return;
			__obf_state_872_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFriendGetListReq)(this)).Offset));
				goto IL_00a4;
			__obf_state_872_2:
				if (((ZoneFriendGetListReq)(this)).Limit != 0)
				{
					goto __obf_state_872_6;
				}
				goto IL_00d8;
			__obf_state_872_default:
				if (((ZoneFriendGetListReq)(this)).Type != 0)
				{
					goto __obf_state_872_5;
				}
				goto IL_0116;
			__obf_state_872_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFriendGetListReq)(this)).Type));
				goto IL_0116;
			__obf_state_872_7:
				if (((ZoneFriendGetListReq)(this)).Offset != 0)
				{
					goto __obf_state_872_0;
				}
				goto IL_00a4;
			__obf_state_872_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00d8:
				goto __obf_state_872_4;
			IL_0116:
				goto __obf_state_872_7;
			IL_00a4:
				goto __obf_state_872_2;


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
				case 7:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((ZoneFriendGetListReq)(this)).Type != 0)
					{
						num = 6;
						continue;
					}
					goto IL_007e;
				case 3:
					if (((ZoneFriendGetListReq)(this)).Offset != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0102;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneFriendGetListReq)(this)).Offset))))));
					goto IL_0102;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneFriendGetListReq)(this)).Limit))));
					goto IL_0086;
				case 0:
					if (((ZoneFriendGetListReq)(this)).Limit != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0086;
				case 6:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneFriendGetListReq)(this)).Type))));
						goto IL_007e;
					}
					IL_007e:
					num = 3;
					continue;
					IL_0086:
					num = 7;
					continue;
					IL_0102:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFriendGetListReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_873_default;
			__obf_state_873_6:
				if (((ZoneFriendGetListReq)(other)).Limit != 0)
				{
					goto __obf_state_873_0;
				}
				goto IL_00c0;
			__obf_state_873_1:
				((ZoneFriendGetListReq)(this)).Type = (((ZoneFriendGetListReq)(other)).Type);
				goto IL_009d;
			__obf_state_873_default:
				if (((ZoneFriendGetListReq)(other)).Type != 0)
				{
					goto __obf_state_873_1;
				}
				goto IL_009d;
			__obf_state_873_5:
				((ZoneFriendGetListReq)(this)).Offset = (((ZoneFriendGetListReq)(other)).Offset);
				goto IL_00e8;
			__obf_state_873_0:
				((ZoneFriendGetListReq)(this)).Limit = (((ZoneFriendGetListReq)(other)).Limit);
				goto IL_00c0;
			__obf_state_873_2:
				if (((ZoneFriendGetListReq)(other)).Offset != 0)
				{
					goto __obf_state_873_5;
				}
				goto IL_00e8;
			__obf_state_873_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00e8:
				goto __obf_state_873_6;
			IL_00c0:
				goto __obf_state_873_3;
			IL_009d:
				goto __obf_state_873_2;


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
					case 7:
						num = ((num2 != (uint)(24)) ? 2 : 4);
						continue;
					case 4:
						((ZoneFriendGetListReq)(this)).Limit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 == (uint)16) ? 1 : 7);
						continue;
					default:
						num = ((num2 != (uint)8) ? 5 : 3);
						continue;
					case 3:
						((ZoneFriendGetListReq)(this)).Type = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 6;
							continue;
						}
						return;
					case 1:
						((ZoneFriendGetListReq)(this)).Offset = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
