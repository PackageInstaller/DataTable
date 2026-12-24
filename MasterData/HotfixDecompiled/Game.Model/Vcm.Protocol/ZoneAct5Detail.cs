namespace Vcm.Protocol
{
	public sealed class ZoneAct5Detail : IMessage<ZoneAct5Detail>, IMessage, IEquatable<ZoneAct5Detail>, IDeepCloneable<ZoneAct5Detail>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAct5Detail> _parser = new MessageParser<ZoneAct5Detail>(() => new ZoneAct5Detail());

		private UnknownFieldSet _unknownFields;

		public const int QuestionnaireFieldNumber = 1;

		private static readonly FieldCodec<CQuestionnaire> _repeated_questionnaire_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CQuestionnaire>)(CQuestionnaire.Parser));

		private readonly RepeatedField<CQuestionnaire> questionnaire_ = new RepeatedField<CQuestionnaire>();

		public const int RemainDayFieldNumber = 2;

		private int remainDay_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAct5Detail> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[37];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAct5Detail.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CQuestionnaire> Questionnaire => questionnaire_;

		[DebuggerNonUserCode]
		public int RemainDay
		{
			get
			{
				return remainDay_;
			}
			set
			{
				remainDay_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct5Detail()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAct5Detail(ZoneAct5Detail other)
			: this()
		{
			questionnaire_ = ((RepeatedField<CQuestionnaire>)(other.questionnaire_)).Clone();
			remainDay_ = other.remainDay_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneAct5Detail Clone()
		{
			return new ZoneAct5Detail(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAct5Detail)(this)).Equals((ZoneAct5Detail)(other as ZoneAct5Detail));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAct5Detail other)
		{
			int num = ((other == null) ? 1 : 4);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other != this) ? 0 : 7);
					break;
				case 0:
					num = (((RepeatedField<CQuestionnaire>)(questionnaire_)).Equals((RepeatedField<CQuestionnaire>)(other.questionnaire_)) ? 5 : 2);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((((ZoneAct5Detail)(this)).RemainDay == ((ZoneAct5Detail)(other)).RemainDay) ? 6 : 3);
					break;
				case 2:
					return (byte)(0) != 0;
				case 6:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					num2 ^= ((ZoneAct5Detail)(this)).RemainDay.GetHashCode();
					goto IL_006b;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						num2 = ExprUtility.Xor((num2), (questionnaire_.GetHashCode()));
						if (((ZoneAct5Detail)(this)).RemainDay != 0)
						{
							num = 0;
							continue;
						}
						goto IL_006b;
					}
					IL_006b:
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
						goto __obf_state_394_default;
			__obf_state_394_3:
				if (_unknownFields != null)
				{
					goto __obf_state_394_0;
				}
				return;
			__obf_state_394_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct5Detail)(this)).RemainDay));
				goto IL_0063;
			__obf_state_394_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_394_default:
				{
					((RepeatedField<CQuestionnaire>)(questionnaire_)).WriteTo(ref output, (FieldCodec<CQuestionnaire>)(_repeated_questionnaire_codec));
					if (((ZoneAct5Detail)(this)).RemainDay != 0)
					{
						goto __obf_state_394_2;
					}
					goto IL_0063;
				}
			IL_0063:
				goto __obf_state_394_3;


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
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneAct5Detail)(this)).RemainDay));
					goto IL_0026;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<CQuestionnaire>)(questionnaire_)).CalculateSize((FieldCodec<CQuestionnaire>)(_repeated_questionnaire_codec));
					if (((ZoneAct5Detail)(this)).RemainDay != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0026;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0026:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAct5Detail other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_395_default;
			__obf_state_395_default:
				((RepeatedField<CQuestionnaire>)(questionnaire_)).Add((IEnumerable<CQuestionnaire>)(other.questionnaire_));
				if (((ZoneAct5Detail)(other)).RemainDay != 0)
				{
					goto __obf_state_395_1;
				}
				goto IL_001c;
			__obf_state_395_1:
				((ZoneAct5Detail)(this)).RemainDay = (((ZoneAct5Detail)(other)).RemainDay);
				goto IL_001c;
			__obf_state_395_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_395_0;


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
						((RepeatedField<CQuestionnaire>)(questionnaire_)).AddEntriesFrom(ref input, (FieldCodec<CQuestionnaire>)(_repeated_questionnaire_codec));
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						num = ((num2 == (uint)16) ? 4 : 1);
						continue;
					case 4:
						((ZoneAct5Detail)(this)).RemainDay = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)(10)) ? 2 : 0);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
