namespace Vcm.Protocol
{
	public sealed class PlayerCultivateResidentCharacterInfoMsg : IMessage<PlayerCultivateResidentCharacterInfoMsg>, IMessage, IEquatable<PlayerCultivateResidentCharacterInfoMsg>, IDeepCloneable<PlayerCultivateResidentCharacterInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerCultivateResidentCharacterInfoMsg> _parser = new MessageParser<PlayerCultivateResidentCharacterInfoMsg>(() => new PlayerCultivateResidentCharacterInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		[DebuggerNonUserCode]
		public static MessageParser<PlayerCultivateResidentCharacterInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[80];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerCultivateResidentCharacterInfoMsg.Descriptor;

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
		public PlayerCultivateResidentCharacterInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public PlayerCultivateResidentCharacterInfoMsg(PlayerCultivateResidentCharacterInfoMsg other)
			: this()
		{
			ipId_ = other.ipId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PlayerCultivateResidentCharacterInfoMsg Clone()
		{
			return new PlayerCultivateResidentCharacterInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerCultivateResidentCharacterInfoMsg)(this)).Equals((PlayerCultivateResidentCharacterInfoMsg)(other as PlayerCultivateResidentCharacterInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerCultivateResidentCharacterInfoMsg other)
		{
			int num = ((other != null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other == this) ? 5 : 3);
					break;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((((PlayerCultivateResidentCharacterInfoMsg)(this)).IpId != ((PlayerCultivateResidentCharacterInfoMsg)(other)).IpId) ? 1 : 2);
					break;
				case 2:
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((PlayerCultivateResidentCharacterInfoMsg)(this)).IpId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_004a;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					{
						num2 ^= ((PlayerCultivateResidentCharacterInfoMsg)(this)).IpId.GetHashCode();
						goto IL_004a;
					}
					IL_004a:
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
						goto __obf_state_169_default;
			__obf_state_169_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_169_0:
				if (_unknownFields != null)
				{
					goto __obf_state_169_1;
				}
				return;
			__obf_state_169_default:
				if (((PlayerCultivateResidentCharacterInfoMsg)(this)).IpId != 0)
				{
					goto __obf_state_169_2;
				}
				goto IL_0049;
			__obf_state_169_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateResidentCharacterInfoMsg)(this)).IpId));
					goto IL_0049;
				}
			IL_0049:
				goto __obf_state_169_0;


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
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((PlayerCultivateResidentCharacterInfoMsg)(this)).IpId))));
					goto IL_006e;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((PlayerCultivateResidentCharacterInfoMsg)(this)).IpId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_006e;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_006e:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerCultivateResidentCharacterInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_170_default;
			__obf_state_170_default:
				if (((PlayerCultivateResidentCharacterInfoMsg)(other)).IpId != 0)
				{
					goto __obf_state_170_0;
				}
				goto IL_0058;
			__obf_state_170_0:
				((PlayerCultivateResidentCharacterInfoMsg)(this)).IpId = (((PlayerCultivateResidentCharacterInfoMsg)(other)).IpId);
				goto IL_0058;
			__obf_state_170_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0058:
				goto __obf_state_170_1;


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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 0);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 0:
						((PlayerCultivateResidentCharacterInfoMsg)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
