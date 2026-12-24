namespace Vcm.Protocol
{
	public sealed class ZoneChatRoleInfoMsg : IMessage<ZoneChatRoleInfoMsg>, IMessage, IEquatable<ZoneChatRoleInfoMsg>, IDeepCloneable<ZoneChatRoleInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneChatRoleInfoMsg> _parser = new MessageParser<ZoneChatRoleInfoMsg>(() => new ZoneChatRoleInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int PlayerIdFieldNumber = 1;

		private ulong playerId_;

		public const int ZoneIdFieldNumber = 2;

		private int zoneId_;

		public const int NameFieldNumber = 3;

		private string name_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<ZoneChatRoleInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[0x23965891 ^ 597055631];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneChatRoleInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public ulong PlayerId
		{
			get
			{
				return playerId_;
			}
			set
			{
				playerId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ZoneId
		{
			get
			{
				return zoneId_;
			}
			set
			{
				zoneId_ = value;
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
		public ZoneChatRoleInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneChatRoleInfoMsg(ZoneChatRoleInfoMsg other)
			: this()
		{
			playerId_ = other.playerId_;
			zoneId_ = other.zoneId_;
			name_ = other.name_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneChatRoleInfoMsg Clone()
		{
			return new ZoneChatRoleInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneChatRoleInfoMsg)(this)).Equals((ZoneChatRoleInfoMsg)(other as ZoneChatRoleInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneChatRoleInfoMsg other)
		{
			int num = ((other == null) ? 3 : 7);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((other != this) ? 0 : 5);
					break;
				case 4:
					num = ((((ZoneChatRoleInfoMsg)(this)).ZoneId == ((ZoneChatRoleInfoMsg)(other)).ZoneId) ? 9 : 1);
					break;
				case 9:
					num = ((!(((ZoneChatRoleInfoMsg)(this)).Name != ((ZoneChatRoleInfoMsg)(other)).Name)) ? 2 : 8);
					break;
				case 0:
					num = ((((ZoneChatRoleInfoMsg)(this)).PlayerId == ((ZoneChatRoleInfoMsg)(other)).PlayerId) ? 4 : 6);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				case 2:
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
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneChatRoleInfoMsg)(this)).ZoneId.GetHashCode()));
					goto IL_0105;
				case 4:
					if (((ZoneChatRoleInfoMsg)(this)).ZoneId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0105;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneChatRoleInfoMsg)(this)).PlayerId != 0L)
					{
						num = 6;
						continue;
					}
					goto IL_0036;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					if (((ZoneChatRoleInfoMsg)(this)).Name.Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00a0;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneChatRoleInfoMsg)(this)).Name.GetHashCode()));
					goto IL_00a0;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneChatRoleInfoMsg)(this)).PlayerId.GetHashCode()));
						goto IL_0036;
					}
					IL_00a0:
					num = 3;
					continue;
					IL_0105:
					num = 2;
					continue;
					IL_0036:
					num = 4;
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
						goto __obf_state_82_default;
			__obf_state_82_4:
				if (((ZoneChatRoleInfoMsg)(this)).ZoneId != 0)
				{
					goto __obf_state_82_1;
				}
				goto IL_002e;
			__obf_state_82_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneChatRoleInfoMsg)(this)).ZoneId));
				goto IL_002e;
			__obf_state_82_default:
				if (((ZoneChatRoleInfoMsg)(this)).PlayerId != 0L)
				{
					goto __obf_state_82_3;
				}
				goto IL_012e;
			__obf_state_82_5:
				if (((ZoneChatRoleInfoMsg)(this)).Name.Length != 0)
				{
					goto __obf_state_82_7;
				}
				goto IL_00f5;
			__obf_state_82_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_82_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((ZoneChatRoleInfoMsg)(this)).PlayerId));
				goto IL_012e;
			__obf_state_82_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneChatRoleInfoMsg)(this)).Name));
				goto IL_00f5;
			__obf_state_82_0:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_82_6;
					}
					return;
				}
			IL_00f5:
				goto __obf_state_82_0;
			IL_002e:
				goto __obf_state_82_5;
			IL_012e:
				goto __obf_state_82_4;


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
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((ZoneChatRoleInfoMsg)(this)).Name));
					goto IL_00fe;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneChatRoleInfoMsg)(this)).ZoneId))))));
					goto IL_00f3;
				default:
					num2 = 0;
					if (((ZoneChatRoleInfoMsg)(this)).PlayerId != 0L)
					{
						num = 7;
						continue;
					}
					goto IL_0161;
				case 4:
					if (((ZoneChatRoleInfoMsg)(this)).ZoneId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00f3;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeUInt64Size((((ZoneChatRoleInfoMsg)(this)).PlayerId))));
					goto IL_0161;
				case 5:
					{
						if (((ZoneChatRoleInfoMsg)(this)).Name.Length != 0)
						{
							num = 2;
							continue;
						}
						goto IL_00fe;
					}
					IL_00f3:
					num = 5;
					continue;
					IL_00fe:
					num = 1;
					continue;
					IL_0161:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneChatRoleInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_83_default;
			__obf_state_83_6:
				if (((ZoneChatRoleInfoMsg)(other)).Name.Length != 0)
				{
					goto __obf_state_83_2;
				}
				goto IL_0085;
			__obf_state_83_default:
				if (((ZoneChatRoleInfoMsg)(other)).PlayerId != 0L)
				{
					goto __obf_state_83_3;
				}
				goto IL_0046;
			__obf_state_83_3:
				((ZoneChatRoleInfoMsg)(this)).PlayerId = (((ZoneChatRoleInfoMsg)(other)).PlayerId);
				goto IL_0046;
			__obf_state_83_2:
				((ZoneChatRoleInfoMsg)(this)).Name = (string)(((ZoneChatRoleInfoMsg)(other)).Name);
				goto IL_0085;
			__obf_state_83_4:
				((ZoneChatRoleInfoMsg)(this)).ZoneId = (((ZoneChatRoleInfoMsg)(other)).ZoneId);
				goto IL_0090;
			__obf_state_83_0:
				if (((ZoneChatRoleInfoMsg)(other)).ZoneId != 0)
				{
					goto __obf_state_83_4;
				}
				goto IL_0090;
			__obf_state_83_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0090:
				goto __obf_state_83_6;
			IL_0085:
				goto __obf_state_83_5;
			IL_0046:
				goto __obf_state_83_0;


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
					case 6:
						num = ((num2 == (uint)16) ? 2 : 4);
						continue;
					case 4:
						num = ((num2 != (uint)(26)) ? 7 : 3);
						continue;
					case 1:
						((ZoneChatRoleInfoMsg)(this)).PlayerId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 2:
						((ZoneChatRoleInfoMsg)(this)).ZoneId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((ZoneChatRoleInfoMsg)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					default:
						num = ((num2 != (uint)8) ? 6 : 1);
						continue;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
