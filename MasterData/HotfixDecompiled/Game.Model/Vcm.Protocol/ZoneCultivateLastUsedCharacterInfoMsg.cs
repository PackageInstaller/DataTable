namespace Vcm.Protocol
{
	public sealed class ZoneCultivateLastUsedCharacterInfoMsg : IMessage<ZoneCultivateLastUsedCharacterInfoMsg>, IMessage, IEquatable<ZoneCultivateLastUsedCharacterInfoMsg>, IDeepCloneable<ZoneCultivateLastUsedCharacterInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateLastUsedCharacterInfoMsg> _parser = new MessageParser<ZoneCultivateLastUsedCharacterInfoMsg>(() => new ZoneCultivateLastUsedCharacterInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateLastUsedCharacterInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[149];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateLastUsedCharacterInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public int IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateLastUsedCharacterInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateLastUsedCharacterInfoMsg(ZoneCultivateLastUsedCharacterInfoMsg other)
			: this()
		{
			ipId_ = other.ipId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateLastUsedCharacterInfoMsg Clone()
		{
			return new ZoneCultivateLastUsedCharacterInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateLastUsedCharacterInfoMsg)(this)).Equals((ZoneCultivateLastUsedCharacterInfoMsg)(other as ZoneCultivateLastUsedCharacterInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateLastUsedCharacterInfoMsg other)
		{
			int num = ((other == null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((ZoneCultivateLastUsedCharacterInfoMsg)(this)).IpId != ((ZoneCultivateLastUsedCharacterInfoMsg)(other)).IpId) ? 0 : 4);
					break;
				case 5:
					num = ((other == this) ? 2 : 1);
					break;
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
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
					num2 ^= ((ZoneCultivateLastUsedCharacterInfoMsg)(this)).IpId.GetHashCode();
					goto IL_0061;
				default:
					num2 = 1;
					if (((ZoneCultivateLastUsedCharacterInfoMsg)(this)).IpId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0061;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0061:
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
						goto __obf_state_829_default;
			__obf_state_829_2:
				if (_unknownFields != null)
				{
					goto __obf_state_829_1;
				}
				return;
			__obf_state_829_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateLastUsedCharacterInfoMsg)(this)).IpId));
				goto IL_0060;
			__obf_state_829_default:
				if (((ZoneCultivateLastUsedCharacterInfoMsg)(this)).IpId != 0)
				{
					goto __obf_state_829_0;
				}
				goto IL_0060;
			__obf_state_829_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0060:
				goto __obf_state_829_2;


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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((ZoneCultivateLastUsedCharacterInfoMsg)(this)).IpId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0070;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateLastUsedCharacterInfoMsg)(this)).IpId));
						goto IL_0070;
					}
					IL_0070:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateLastUsedCharacterInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_830_default;
			__obf_state_830_default:
				if (((ZoneCultivateLastUsedCharacterInfoMsg)(other)).IpId != 0)
				{
					goto __obf_state_830_1;
				}
				goto IL_0054;
			__obf_state_830_1:
				((ZoneCultivateLastUsedCharacterInfoMsg)(this)).IpId = (((ZoneCultivateLastUsedCharacterInfoMsg)(other)).IpId);
				goto IL_0054;
			__obf_state_830_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0054:
				goto __obf_state_830_0;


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
						num = 1;
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					case 2:
						((ZoneCultivateLastUsedCharacterInfoMsg)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
