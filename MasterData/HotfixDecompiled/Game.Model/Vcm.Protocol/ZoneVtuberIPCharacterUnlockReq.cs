namespace Vcm.Protocol
{
	public sealed class ZoneVtuberIPCharacterUnlockReq : IMessage<ZoneVtuberIPCharacterUnlockReq>, IMessage, IEquatable<ZoneVtuberIPCharacterUnlockReq>, IDeepCloneable<ZoneVtuberIPCharacterUnlockReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneVtuberIPCharacterUnlockReq> _parser = new MessageParser<ZoneVtuberIPCharacterUnlockReq>(() => new ZoneVtuberIPCharacterUnlockReq());

		private UnknownFieldSet _unknownFields;

		public const int VtuberIpIdFieldNumber = 1;

		private int vtuberIpId_;

		public const int UnlockTypeFieldNumber = 2;

		private int unlockType_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneVtuberIPCharacterUnlockReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleVtuberReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneVtuberIPCharacterUnlockReq.Descriptor;

		[DebuggerNonUserCode]
		public int VtuberIpId
		{
			get
			{
				return vtuberIpId_;
			}
			set
			{
				vtuberIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UnlockType
		{
			get
			{
				return unlockType_;
			}
			set
			{
				unlockType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneVtuberIPCharacterUnlockReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneVtuberIPCharacterUnlockReq(ZoneVtuberIPCharacterUnlockReq other)
			: this()
		{
			vtuberIpId_ = other.vtuberIpId_;
			unlockType_ = other.unlockType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneVtuberIPCharacterUnlockReq Clone()
		{
			return new ZoneVtuberIPCharacterUnlockReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneVtuberIPCharacterUnlockReq)(this)).Equals((ZoneVtuberIPCharacterUnlockReq)(other as ZoneVtuberIPCharacterUnlockReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneVtuberIPCharacterUnlockReq other)
		{
			int num = ((other != null) ? 5 : 6);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((ZoneVtuberIPCharacterUnlockReq)(this)).VtuberIpId != ((ZoneVtuberIPCharacterUnlockReq)(other)).VtuberIpId) ? 7 : 0);
					break;
				case 5:
					num = ((other != this) ? 2 : 1);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(1) != 0;
				case 0:
					num = ((((ZoneVtuberIPCharacterUnlockReq)(this)).UnlockType != ((ZoneVtuberIPCharacterUnlockReq)(other)).UnlockType) ? 4 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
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
				default:
					num2 = 1;
					if (((ZoneVtuberIPCharacterUnlockReq)(this)).VtuberIpId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_009b;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ZoneVtuberIPCharacterUnlockReq)(this)).UnlockType.GetHashCode()));
					goto IL_006a;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					num2 ^= ((ZoneVtuberIPCharacterUnlockReq)(this)).VtuberIpId.GetHashCode();
					goto IL_009b;
				case 0:
					if (((ZoneVtuberIPCharacterUnlockReq)(this)).UnlockType != 0)
					{
						num = 5;
						continue;
					}
					goto IL_006a;
				case 4:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_009b:
					num = 0;
					continue;
					IL_006a:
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
						goto __obf_state_1146_default;
			__obf_state_1146_default:
				if (((ZoneVtuberIPCharacterUnlockReq)(this)).VtuberIpId != 0)
				{
					goto __obf_state_1146_4;
				}
				goto IL_0073;
			__obf_state_1146_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1146_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneVtuberIPCharacterUnlockReq)(this)).VtuberIpId));
				goto IL_0073;
			__obf_state_1146_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1146_5;
				}
				return;
			__obf_state_1146_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneVtuberIPCharacterUnlockReq)(this)).UnlockType));
				goto IL_006b;
			__obf_state_1146_2:
				{
					if (((ZoneVtuberIPCharacterUnlockReq)(this)).UnlockType != 0)
					{
						goto __obf_state_1146_1;
					}
					goto IL_006b;
				}
			IL_006b:
				goto __obf_state_1146_0;
			IL_0073:
				goto __obf_state_1146_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((ZoneVtuberIPCharacterUnlockReq)(this)).UnlockType != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00a9;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneVtuberIPCharacterUnlockReq)(this)).VtuberIpId))));
					goto IL_0040;
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneVtuberIPCharacterUnlockReq)(this)).UnlockType));
					goto IL_00a9;
				default:
					{
						num2 = 0;
						if (((ZoneVtuberIPCharacterUnlockReq)(this)).VtuberIpId != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0040;
					}
					IL_00a9:
					num = 0;
					continue;
					IL_0040:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneVtuberIPCharacterUnlockReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1147_default;
			__obf_state_1147_3:
				if (((ZoneVtuberIPCharacterUnlockReq)(other)).UnlockType != 0)
				{
					goto __obf_state_1147_1;
				}
				goto IL_0090;
			__obf_state_1147_1:
				((ZoneVtuberIPCharacterUnlockReq)(this)).UnlockType = (((ZoneVtuberIPCharacterUnlockReq)(other)).UnlockType);
				goto IL_0090;
			__obf_state_1147_2:
				((ZoneVtuberIPCharacterUnlockReq)(this)).VtuberIpId = (((ZoneVtuberIPCharacterUnlockReq)(other)).VtuberIpId);
				goto IL_0074;
			__obf_state_1147_default:
				if (((ZoneVtuberIPCharacterUnlockReq)(other)).VtuberIpId != 0)
				{
					goto __obf_state_1147_2;
				}
				goto IL_0074;
			__obf_state_1147_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0090:
				goto __obf_state_1147_4;
			IL_0074:
				goto __obf_state_1147_3;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 1);
						continue;
					case 5:
						((ZoneVtuberIPCharacterUnlockReq)(this)).UnlockType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((ZoneVtuberIPCharacterUnlockReq)(this)).VtuberIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)16) ? 2 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}
