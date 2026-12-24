namespace Vcm.Protocol
{
	public sealed class NightBattleSettleCharacterInfoMsg : IMessage<NightBattleSettleCharacterInfoMsg>, IMessage, IEquatable<NightBattleSettleCharacterInfoMsg>, IDeepCloneable<NightBattleSettleCharacterInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<NightBattleSettleCharacterInfoMsg> _parser = new MessageParser<NightBattleSettleCharacterInfoMsg>(() => new NightBattleSettleCharacterInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		public const int ChangePressureFieldNumber = 2;

		private int changePressure_;

		[DebuggerNonUserCode]
		public static MessageParser<NightBattleSettleCharacterInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[118];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => NightBattleSettleCharacterInfoMsg.Descriptor;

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
		public int ChangePressure
		{
			get
			{
				return changePressure_;
			}
			set
			{
				changePressure_ = value;
			}
		}

		[DebuggerNonUserCode]
		public NightBattleSettleCharacterInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public NightBattleSettleCharacterInfoMsg(NightBattleSettleCharacterInfoMsg other)
			: this()
		{
			ipId_ = other.ipId_;
			changePressure_ = other.changePressure_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public NightBattleSettleCharacterInfoMsg Clone()
		{
			return new NightBattleSettleCharacterInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((NightBattleSettleCharacterInfoMsg)(this)).Equals((NightBattleSettleCharacterInfoMsg)(other as NightBattleSettleCharacterInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(NightBattleSettleCharacterInfoMsg other)
		{
			int num = ((other != null) ? 7 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 1:
					num = ((((NightBattleSettleCharacterInfoMsg)(this)).ChangePressure == ((NightBattleSettleCharacterInfoMsg)(other)).ChangePressure) ? 3 : 6);
					break;
				case 7:
					num = ((other == this) ? 0 : 4);
					break;
				case 4:
					num = ((((NightBattleSettleCharacterInfoMsg)(this)).IpId != ((NightBattleSettleCharacterInfoMsg)(other)).IpId) ? 5 : 1);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 3:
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
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 ^= ((NightBattleSettleCharacterInfoMsg)(this)).ChangePressure.GetHashCode();
					goto IL_002e;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((NightBattleSettleCharacterInfoMsg)(this)).IpId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0026;
				case 1:
					if (((NightBattleSettleCharacterInfoMsg)(this)).ChangePressure != 0)
					{
						num = 2;
						continue;
					}
					goto IL_002e;
				case 4:
					num2 ^= ((NightBattleSettleCharacterInfoMsg)(this)).IpId.GetHashCode();
					goto IL_0026;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_002e:
					num = 3;
					continue;
					IL_0026:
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
						goto __obf_state_235_default;
			__obf_state_235_default:
				if (((NightBattleSettleCharacterInfoMsg)(this)).IpId != 0)
				{
					goto __obf_state_235_3;
				}
				goto IL_00ca;
			__obf_state_235_5:
				if (((NightBattleSettleCharacterInfoMsg)(this)).ChangePressure != 0)
				{
					goto __obf_state_235_4;
				}
				goto IL_008a;
			__obf_state_235_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((NightBattleSettleCharacterInfoMsg)(this)).ChangePressure));
				goto IL_008a;
			__obf_state_235_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((NightBattleSettleCharacterInfoMsg)(this)).IpId));
				goto IL_00ca;
			__obf_state_235_2:
				if (_unknownFields != null)
				{
					goto __obf_state_235_1;
				}
				return;
			__obf_state_235_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00ca:
				goto __obf_state_235_5;
			IL_008a:
				goto __obf_state_235_2;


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
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((NightBattleSettleCharacterInfoMsg)(this)).IpId))))));
					goto IL_00e2;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((NightBattleSettleCharacterInfoMsg)(this)).IpId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00e2;
				case 2:
					if (((NightBattleSettleCharacterInfoMsg)(this)).ChangePressure != 0)
					{
						num = 1;
						continue;
					}
					goto IL_002e;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((NightBattleSettleCharacterInfoMsg)(this)).ChangePressure));
					goto IL_002e;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00e2:
					num = 2;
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
		public void MergeFrom(NightBattleSettleCharacterInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_236_default;
			__obf_state_236_default:
				if (((NightBattleSettleCharacterInfoMsg)(other)).IpId != 0)
				{
					goto __obf_state_236_3;
				}
				goto IL_0041;
			__obf_state_236_3:
				((NightBattleSettleCharacterInfoMsg)(this)).IpId = (((NightBattleSettleCharacterInfoMsg)(other)).IpId);
				goto IL_0041;
			__obf_state_236_0:
				if (((NightBattleSettleCharacterInfoMsg)(other)).ChangePressure != 0)
				{
					goto __obf_state_236_2;
				}
				goto IL_0059;
			__obf_state_236_2:
				((NightBattleSettleCharacterInfoMsg)(this)).ChangePressure = (((NightBattleSettleCharacterInfoMsg)(other)).ChangePressure);
				goto IL_0059;
			__obf_state_236_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0041:
				goto __obf_state_236_0;
			IL_0059:
				goto __obf_state_236_1;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 3:
						((NightBattleSettleCharacterInfoMsg)(this)).ChangePressure = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 4:
						((NightBattleSettleCharacterInfoMsg)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 4 : 1);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 != (uint)16) ? 0 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
