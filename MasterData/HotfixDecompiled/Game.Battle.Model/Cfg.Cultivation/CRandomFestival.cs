namespace Cfg.Cultivation
{
	public sealed class CRandomFestival : IMessage<CRandomFestival>, IMessage, IEquatable<CRandomFestival>, IDeepCloneable<CRandomFestival>, IBufferMessage
	{
		private static readonly MessageParser<CRandomFestival> _parser = new MessageParser<CRandomFestival>(() => new CRandomFestival());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int FestivalProbFieldNumber = 2;

		private static readonly FieldCodec<ScheduleProb> _repeated_festivalProb_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ScheduleProb>)(ScheduleProb.Parser));

		private readonly RepeatedField<ScheduleProb> festivalProb_ = new RepeatedField<ScheduleProb>();

		[DebuggerNonUserCode]
		public static MessageParser<CRandomFestival> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[76];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CRandomFestival.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ScheduleProb> FestivalProb => festivalProb_;

		[DebuggerNonUserCode]
		public CRandomFestival()
		{
		}

		[DebuggerNonUserCode]
		public CRandomFestival(CRandomFestival other)
			: this()
		{
			iD_ = other.iD_;
			festivalProb_ = ((RepeatedField<ScheduleProb>)(other.festivalProb_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CRandomFestival Clone()
		{
			return new CRandomFestival(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CRandomFestival)(this)).Equals((CRandomFestival)(other as CRandomFestival));
		}

		[DebuggerNonUserCode]
		public bool Equals(CRandomFestival other)
		{
			int num = ((other != null) ? 0 : 7);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((other != this) ? 2 : 1);
					break;
				case 5:
					num = (((RepeatedField<ScheduleProb>)(festivalProb_)).Equals((RepeatedField<ScheduleProb>)(other.festivalProb_)) ? 4 : 6);
					break;
				case 6:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((((CRandomFestival)(this)).ID != ((CRandomFestival)(other)).ID) ? 3 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
				default:
					num2 = 1;
					if (((CRandomFestival)(this)).ID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0061;
				case 0:
					num2 ^= ((CRandomFestival)(this)).ID.GetHashCode();
					goto IL_0061;
				case 1:
					num2 ^= festivalProb_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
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
						goto __obf_state_1042_default;
			__obf_state_1042_2:
				((RepeatedField<ScheduleProb>)(festivalProb_)).WriteTo(ref output, (FieldCodec<ScheduleProb>)(_repeated_festivalProb_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1042_1;
				}
				return;
			__obf_state_1042_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CRandomFestival)(this)).ID));
				goto IL_006e;
			__obf_state_1042_default:
				if (((CRandomFestival)(this)).ID != 0)
				{
					goto __obf_state_1042_0;
				}
				goto IL_006e;
			__obf_state_1042_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_006e:
				goto __obf_state_1042_2;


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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CRandomFestival)(this)).ID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_001e;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += ((RepeatedField<ScheduleProb>)(festivalProb_)).CalculateSize((FieldCodec<ScheduleProb>)(_repeated_festivalProb_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((CRandomFestival)(this)).ID));
						goto IL_001e;
					}
					IL_001e:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CRandomFestival other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1043_default;
			__obf_state_1043_default:
				if (((CRandomFestival)(other)).ID != 0)
				{
					goto __obf_state_1043_1;
				}
				goto IL_002b;
			__obf_state_1043_1:
				((CRandomFestival)(this)).ID = (((CRandomFestival)(other)).ID);
				goto IL_002b;
			__obf_state_1043_0:
				{
					((RepeatedField<ScheduleProb>)(festivalProb_)).Add((IEnumerable<ScheduleProb>)(other.festivalProb_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002b:
				goto __obf_state_1043_0;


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
					case 4:
						num = ((num2 == (uint)18) ? 2 : 5);
						continue;
					case 2:
						((RepeatedField<ScheduleProb>)(festivalProb_)).AddEntriesFrom(ref input, (FieldCodec<ScheduleProb>)(_repeated_festivalProb_codec));
						break;
					case 0:
						((CRandomFestival)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)8) ? 0 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
