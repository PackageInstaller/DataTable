namespace Vcm.Protocol
{
	public sealed class ZoneCoachTowerPrivilegeSwitchReq : IMessage<ZoneCoachTowerPrivilegeSwitchReq>, IMessage, IEquatable<ZoneCoachTowerPrivilegeSwitchReq>, IDeepCloneable<ZoneCoachTowerPrivilegeSwitchReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCoachTowerPrivilegeSwitchReq> _parser = new MessageParser<ZoneCoachTowerPrivilegeSwitchReq>(() => new ZoneCoachTowerPrivilegeSwitchReq());

		private UnknownFieldSet _unknownFields;

		public const int PrivilegeIdFieldNumber = 1;

		private int privilegeId_;

		public const int IsEnableFieldNumber = 2;

		private bool isEnable_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCoachTowerPrivilegeSwitchReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCoachTowerReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCoachTowerPrivilegeSwitchReq.Descriptor;

		[DebuggerNonUserCode]
		public int PrivilegeId
		{
			get
			{
				return privilegeId_;
			}
			set
			{
				privilegeId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsEnable
		{
			get
			{
				return isEnable_;
			}
			set
			{
				isEnable_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCoachTowerPrivilegeSwitchReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCoachTowerPrivilegeSwitchReq(ZoneCoachTowerPrivilegeSwitchReq other)
			: this()
		{
			privilegeId_ = other.privilegeId_;
			isEnable_ = other.isEnable_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCoachTowerPrivilegeSwitchReq Clone()
		{
			return new ZoneCoachTowerPrivilegeSwitchReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCoachTowerPrivilegeSwitchReq)(this)).Equals((ZoneCoachTowerPrivilegeSwitchReq)(other as ZoneCoachTowerPrivilegeSwitchReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCoachTowerPrivilegeSwitchReq other)
		{
			int num = ((other != null) ? 5 : 6);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((((ZoneCoachTowerPrivilegeSwitchReq)(this)).PrivilegeId == ((ZoneCoachTowerPrivilegeSwitchReq)(other)).PrivilegeId) ? 0 : 7);
					break;
				case 5:
					num = ((other != this) ? 2 : 1);
					break;
				case 0:
					num = ((((ZoneCoachTowerPrivilegeSwitchReq)(this)).IsEnable != ((ZoneCoachTowerPrivilegeSwitchReq)(other)).IsEnable) ? 3 : 4);
					break;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= ((ZoneCoachTowerPrivilegeSwitchReq)(this)).PrivilegeId.GetHashCode();
					goto IL_009c;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneCoachTowerPrivilegeSwitchReq)(this)).PrivilegeId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_009c;
				case 4:
					if (((ZoneCoachTowerPrivilegeSwitchReq)(this)).IsEnable)
					{
						num = 2;
						continue;
					}
					goto IL_0091;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((ZoneCoachTowerPrivilegeSwitchReq)(this)).IsEnable.GetHashCode();
					goto IL_0091;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 5;
							continue;
						}
						break;
					}
					IL_009c:
					num = 4;
					continue;
					IL_0091:
					num = 1;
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
						goto __obf_state_605_default;
			__obf_state_605_default:
				if (((ZoneCoachTowerPrivilegeSwitchReq)(this)).PrivilegeId != 0)
				{
					goto __obf_state_605_0;
				}
				goto IL_00ad;
			__obf_state_605_2:
				if (_unknownFields != null)
				{
					goto __obf_state_605_5;
				}
				return;
			__obf_state_605_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCoachTowerPrivilegeSwitchReq)(this)).PrivilegeId));
				goto IL_00ad;
			__obf_state_605_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneCoachTowerPrivilegeSwitchReq)(this)).IsEnable ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0038;
			__obf_state_605_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_605_4:
				{
					if (((ZoneCoachTowerPrivilegeSwitchReq)(this)).IsEnable)
					{
						goto __obf_state_605_1;
					}
					goto IL_0038;
				}
			IL_0038:
				goto __obf_state_605_2;
			IL_00ad:
				goto __obf_state_605_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (((ZoneCoachTowerPrivilegeSwitchReq)(this)).PrivilegeId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00b5;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_007c;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCoachTowerPrivilegeSwitchReq)(this)).PrivilegeId));
					goto IL_00b5;
				case 0:
					if (((ZoneCoachTowerPrivilegeSwitchReq)(this)).IsEnable)
					{
						num = 1;
						continue;
					}
					goto IL_007c;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 5;
							continue;
						}
						break;
					}
					IL_00b5:
					num = 0;
					continue;
					IL_007c:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCoachTowerPrivilegeSwitchReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_606_default;
			__obf_state_606_3:
				if (((ZoneCoachTowerPrivilegeSwitchReq)(other)).IsEnable)
				{
					goto __obf_state_606_4;
				}
				goto IL_0036;
			__obf_state_606_default:
				if (((ZoneCoachTowerPrivilegeSwitchReq)(other)).PrivilegeId != 0)
				{
					goto __obf_state_606_2;
				}
				goto IL_0055;
			__obf_state_606_2:
				((ZoneCoachTowerPrivilegeSwitchReq)(this)).PrivilegeId = (((ZoneCoachTowerPrivilegeSwitchReq)(other)).PrivilegeId);
				goto IL_0055;
			__obf_state_606_4:
				((ZoneCoachTowerPrivilegeSwitchReq)(this)).IsEnable = ((((ZoneCoachTowerPrivilegeSwitchReq)(other)).IsEnable ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0036;
			__obf_state_606_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0036:
				goto __obf_state_606_1;
			IL_0055:
				goto __obf_state_606_3;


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
					case 3:
						((ZoneCoachTowerPrivilegeSwitchReq)(this)).IsEnable = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 2);
						continue;
					case 1:
						((ZoneCoachTowerPrivilegeSwitchReq)(this)).PrivilegeId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 2:
						num = ((num2 == (uint)16) ? 3 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
