namespace Vcm.Protocol
{
	public sealed class RoleLoginAssistCardInfoMsg : IMessage<RoleLoginAssistCardInfoMsg>, IMessage, IEquatable<RoleLoginAssistCardInfoMsg>, IDeepCloneable<RoleLoginAssistCardInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<RoleLoginAssistCardInfoMsg> _parser = new MessageParser<RoleLoginAssistCardInfoMsg>(() => new RoleLoginAssistCardInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int StarUpRedIdsFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_starUpRedIds_codec = FieldCodec.ForInt32(((uint)(10)));

		private readonly RepeatedField<int> starUpRedIds_ = new RepeatedField<int>();

		public const int NewCardIdsFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_newCardIds_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> newCardIds_ = new RepeatedField<int>();

		public const int SkillRedIdsFieldNumber = 3;

		private static readonly FieldCodec<int> _repeated_skillRedIds_codec = FieldCodec.ForInt32(((uint)(26)));

		private readonly RepeatedField<int> skillRedIds_ = new RepeatedField<int>();

		public const int OverloadStatusFieldNumber = 4;

		private bool overloadStatus_;

		[DebuggerNonUserCode]
		public static MessageParser<RoleLoginAssistCardInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[146];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => RoleLoginAssistCardInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> StarUpRedIds => starUpRedIds_;

		[DebuggerNonUserCode]
		public RepeatedField<int> NewCardIds => newCardIds_;

		[DebuggerNonUserCode]
		public RepeatedField<int> SkillRedIds => skillRedIds_;

		[DebuggerNonUserCode]
		public bool OverloadStatus
		{
			get
			{
				return overloadStatus_;
			}
			set
			{
				overloadStatus_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RoleLoginAssistCardInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public RoleLoginAssistCardInfoMsg(RoleLoginAssistCardInfoMsg other)
			: this()
		{
			starUpRedIds_ = ((RepeatedField<int>)(other.starUpRedIds_)).Clone();
			newCardIds_ = ((RepeatedField<int>)(other.newCardIds_)).Clone();
			skillRedIds_ = ((RepeatedField<int>)(other.skillRedIds_)).Clone();
			overloadStatus_ = other.overloadStatus_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public RoleLoginAssistCardInfoMsg Clone()
		{
			return new RoleLoginAssistCardInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((RoleLoginAssistCardInfoMsg)(this)).Equals((RoleLoginAssistCardInfoMsg)(other as RoleLoginAssistCardInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(RoleLoginAssistCardInfoMsg other)
		{
			int num = ((other == null) ? 6 : 3);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(1) != 0;
				case 10:
					num = ((!((RepeatedField<int>)(newCardIds_)).Equals((RepeatedField<int>)(other.newCardIds_))) ? 4 : 5);
					break;
				case 11:
					num = (((RepeatedField<int>)(starUpRedIds_)).Equals((RepeatedField<int>)(other.starUpRedIds_)) ? 10 : 8);
					break;
				case 3:
					num = ((other == this) ? 7 : 11);
					break;
				case 5:
					num = ((!((RepeatedField<int>)(skillRedIds_)).Equals((RepeatedField<int>)(other.skillRedIds_))) ? 2 : 9);
					break;
				case 2:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((((RoleLoginAssistCardInfoMsg)(this)).OverloadStatus == ((RoleLoginAssistCardInfoMsg)(other)).OverloadStatus) ? 0 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((RoleLoginAssistCardInfoMsg)(this)).OverloadStatus.GetHashCode();
					goto IL_0039;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 = ExprUtility.Xor((num2), (starUpRedIds_.GetHashCode()));
					num2 ^= newCardIds_.GetHashCode();
					num2 ^= skillRedIds_.GetHashCode();
					if (((RoleLoginAssistCardInfoMsg)(this)).OverloadStatus)
					{
						num = 2;
						continue;
					}
					goto IL_0039;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0039:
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
						goto __obf_state_283_default;
			__obf_state_283_0:
				if (_unknownFields != null)
				{
					goto __obf_state_283_3;
				}
				return;
			__obf_state_283_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((RoleLoginAssistCardInfoMsg)(this)).OverloadStatus ? ((byte)1) : ((byte)0))) != 0);
				goto IL_002b;
			__obf_state_283_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_283_default:
				{
					((RepeatedField<int>)(starUpRedIds_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_starUpRedIds_codec));
					((RepeatedField<int>)(newCardIds_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_newCardIds_codec));
					((RepeatedField<int>)(skillRedIds_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_skillRedIds_codec));
					if (((RoleLoginAssistCardInfoMsg)(this)).OverloadStatus)
					{
						goto __obf_state_283_1;
					}
					goto IL_002b;
				}
			IL_002b:
				goto __obf_state_283_0;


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
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 += 2;
					goto IL_00cd;
				default:
					{
						num2 = 0;
						num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(starUpRedIds_)).CalculateSize((FieldCodec<int>)(_repeated_starUpRedIds_codec))));
						num2 += ((RepeatedField<int>)(newCardIds_)).CalculateSize((FieldCodec<int>)(_repeated_newCardIds_codec));
						num2 += ((RepeatedField<int>)(skillRedIds_)).CalculateSize((FieldCodec<int>)(_repeated_skillRedIds_codec));
						if (((RoleLoginAssistCardInfoMsg)(this)).OverloadStatus)
						{
							num = 2;
							continue;
						}
						goto IL_00cd;
					}
					IL_00cd:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(RoleLoginAssistCardInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_284_default;
			__obf_state_284_2:
				((RoleLoginAssistCardInfoMsg)(this)).OverloadStatus = ((((RoleLoginAssistCardInfoMsg)(other)).OverloadStatus ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0094;
			__obf_state_284_default:
				((RepeatedField<int>)(starUpRedIds_)).Add((IEnumerable<int>)(other.starUpRedIds_));
				((RepeatedField<int>)(newCardIds_)).Add((IEnumerable<int>)(other.newCardIds_));
				((RepeatedField<int>)(skillRedIds_)).Add((IEnumerable<int>)(other.skillRedIds_));
				if (((RoleLoginAssistCardInfoMsg)(other)).OverloadStatus)
				{
					goto __obf_state_284_2;
				}
				goto IL_0094;
			__obf_state_284_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0094:
				goto __obf_state_284_1;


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
					case 11:
						if (num2 != (uint)18)
						{
							num = 0;
							continue;
						}
						goto IL_0178;
					case 12:
						if (num2 != (uint)8)
						{
							num = 10;
							continue;
						}
						goto IL_0162;
					case 0:
						if (num2 == (uint)(24))
						{
							goto IL_007c;
						}
						goto IL_0091;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 9:
						((RepeatedField<int>)(starUpRedIds_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_starUpRedIds_codec));
						break;
					case 8:
						if (num2 != (uint)16)
						{
							goto IL_0091;
						}
						goto IL_0178;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 7;
							continue;
						}
						return;
					default:
						num = ((num2 > (uint)16) ? 1 : 12);
						continue;
					case 13:
						((RoleLoginAssistCardInfoMsg)(this)).OverloadStatus = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 14:
						if (num2 != (uint)32)
						{
							goto IL_0091;
						}
						num = 13;
						continue;
					case 5:
						((RepeatedField<int>)(newCardIds_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_newCardIds_codec));
						break;
					case 4:
						if (num2 != (uint)ExprUtility.Add((2138361805), (-2138361779)))
						{
							num = 14;
							continue;
						}
						goto IL_007c;
					case 2:
						((RepeatedField<int>)(skillRedIds_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_skillRedIds_codec));
						break;
					case 10:
						if (num2 != (uint)ExprUtility.Add((-201418147), (201418157)))
						{
							num = 8;
							continue;
						}
						goto IL_0162;
					case 1:
						{
							num = ((num2 <= (uint)(24)) ? 11 : 4);
							continue;
						}
						IL_0091:
						num = 6;
						continue;
						IL_007c:
						num = 2;
						continue;
						IL_0178:
						num = 5;
						continue;
						IL_0162:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
