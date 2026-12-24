namespace Vcm.Protocol
{
	public sealed class PlayerVtuberBattleCharacterStyleMsg : IMessage<PlayerVtuberBattleCharacterStyleMsg>, IMessage, IEquatable<PlayerVtuberBattleCharacterStyleMsg>, IDeepCloneable<PlayerVtuberBattleCharacterStyleMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerVtuberBattleCharacterStyleMsg> _parser = new MessageParser<PlayerVtuberBattleCharacterStyleMsg>(() => new PlayerVtuberBattleCharacterStyleMsg());

		private UnknownFieldSet _unknownFields;

		public const int StyleIdFieldNumber = 1;

		private int styleId_;

		[DebuggerNonUserCode]
		public static MessageParser<PlayerVtuberBattleCharacterStyleMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[0x7C58273A ^ 2086152043];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerVtuberBattleCharacterStyleMsg.Descriptor;

		[DebuggerNonUserCode]
		public int StyleId
		{
			get
			{
				return styleId_;
			}
			set
			{
				styleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerVtuberBattleCharacterStyleMsg()
		{
		}

		[DebuggerNonUserCode]
		public PlayerVtuberBattleCharacterStyleMsg(PlayerVtuberBattleCharacterStyleMsg other)
			: this()
		{
			styleId_ = other.styleId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PlayerVtuberBattleCharacterStyleMsg Clone()
		{
			return new PlayerVtuberBattleCharacterStyleMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerVtuberBattleCharacterStyleMsg)(this)).Equals((PlayerVtuberBattleCharacterStyleMsg)(other as PlayerVtuberBattleCharacterStyleMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerVtuberBattleCharacterStyleMsg other)
		{
			int num = ((other != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 5 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((PlayerVtuberBattleCharacterStyleMsg)(this)).StyleId == ((PlayerVtuberBattleCharacterStyleMsg)(other)).StyleId) ? 1 : 3);
					break;
				case 1:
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
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((PlayerVtuberBattleCharacterStyleMsg)(this)).StyleId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 0:
					{
						num2 ^= ((PlayerVtuberBattleCharacterStyleMsg)(this)).StyleId.GetHashCode();
						goto IL_001e;
					}
					IL_001e:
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
						goto __obf_state_171_default;
			__obf_state_171_0:
				if (_unknownFields != null)
				{
					goto __obf_state_171_1;
				}
				return;
			__obf_state_171_default:
				if (((PlayerVtuberBattleCharacterStyleMsg)(this)).StyleId != 0)
				{
					goto __obf_state_171_2;
				}
				goto IL_0030;
			__obf_state_171_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_171_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberBattleCharacterStyleMsg)(this)).StyleId));
					goto IL_0030;
				}
			IL_0030:
				goto __obf_state_171_0;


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
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberBattleCharacterStyleMsg)(this)).StyleId));
					goto IL_001e;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((PlayerVtuberBattleCharacterStyleMsg)(this)).StyleId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_001e:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerVtuberBattleCharacterStyleMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_172_default;
			__obf_state_172_1:
				((PlayerVtuberBattleCharacterStyleMsg)(this)).StyleId = (((PlayerVtuberBattleCharacterStyleMsg)(other)).StyleId);
				goto IL_0034;
			__obf_state_172_default:
				if (((PlayerVtuberBattleCharacterStyleMsg)(other)).StyleId != 0)
				{
					goto __obf_state_172_1;
				}
				goto IL_0034;
			__obf_state_172_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0034:
				goto __obf_state_172_0;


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
					default:
						num = ((num2 != (uint)8) ? 0 : 2);
						continue;
					case 2:
						((PlayerVtuberBattleCharacterStyleMsg)(this)).StyleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
