namespace Cfg.Cultivation
{
	public sealed class CRandomWeather : IMessage<CRandomWeather>, IMessage, IEquatable<CRandomWeather>, IDeepCloneable<CRandomWeather>, IBufferMessage
	{
		private static readonly MessageParser<CRandomWeather> _parser = new MessageParser<CRandomWeather>(() => new CRandomWeather());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int WeatherProbFieldNumber = 2;

		private static readonly FieldCodec<ScheduleProb> _repeated_weatherProb_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ScheduleProb>)(ScheduleProb.Parser));

		private readonly RepeatedField<ScheduleProb> weatherProb_ = new RepeatedField<ScheduleProb>();

		[DebuggerNonUserCode]
		public static MessageParser<CRandomWeather> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2046740191), (-2046740113))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CRandomWeather.Descriptor;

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
		public RepeatedField<ScheduleProb> WeatherProb => weatherProb_;

		[DebuggerNonUserCode]
		public CRandomWeather()
		{
		}

		[DebuggerNonUserCode]
		public CRandomWeather(CRandomWeather other)
			: this()
		{
			iD_ = other.iD_;
			weatherProb_ = ((RepeatedField<ScheduleProb>)(other.weatherProb_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CRandomWeather Clone()
		{
			return new CRandomWeather(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CRandomWeather)(this)).Equals((CRandomWeather)(other as CRandomWeather));
		}

		[DebuggerNonUserCode]
		public bool Equals(CRandomWeather other)
		{
			int num = ((other == null) ? 0 : 6);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(1) != 0;
				case 2:
					num = (((RepeatedField<ScheduleProb>)(weatherProb_)).Equals((RepeatedField<ScheduleProb>)(other.weatherProb_)) ? 3 : 4);
					break;
				case 7:
					num = ((((CRandomWeather)(this)).ID == ((CRandomWeather)(other)).ID) ? 2 : 5);
					break;
				case 4:
					return (byte)(0) != 0;
				case 6:
					num = ((other == this) ? 1 : 7);
					break;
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
				case 1:
					num2 ^= weatherProb_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 ^= ((CRandomWeather)(this)).ID.GetHashCode();
					goto IL_004e;
				default:
					num2 = 1;
					if (((CRandomWeather)(this)).ID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_004e;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_004e:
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
						goto __obf_state_1046_default;
			__obf_state_1046_default:
				if (((CRandomWeather)(this)).ID != 0)
				{
					goto __obf_state_1046_2;
				}
				goto IL_002d;
			__obf_state_1046_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CRandomWeather)(this)).ID));
				goto IL_002d;
			__obf_state_1046_0:
				((RepeatedField<ScheduleProb>)(weatherProb_)).WriteTo(ref output, (FieldCodec<ScheduleProb>)(_repeated_weatherProb_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1046_1;
				}
				return;
			__obf_state_1046_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_002d:
				goto __obf_state_1046_0;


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
					num2 = ExprUtility.Add((num2), (((RepeatedField<ScheduleProb>)(weatherProb_)).CalculateSize((FieldCodec<ScheduleProb>)(_repeated_weatherProb_codec))));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CRandomWeather)(this)).ID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_005c;
				case 2:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CRandomWeather)(this)).ID));
						goto IL_005c;
					}
					IL_005c:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CRandomWeather other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1047_default;
			__obf_state_1047_0:
				((CRandomWeather)(this)).ID = (((CRandomWeather)(other)).ID);
				goto IL_0049;
			__obf_state_1047_default:
				if (((CRandomWeather)(other)).ID != 0)
				{
					goto __obf_state_1047_0;
				}
				goto IL_0049;
			__obf_state_1047_2:
				{
					((RepeatedField<ScheduleProb>)(weatherProb_)).Add((IEnumerable<ScheduleProb>)(other.weatherProb_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0049:
				goto __obf_state_1047_2;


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
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 2:
						num = ((num2 == (uint)18) ? 0 : 5);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((RepeatedField<ScheduleProb>)(weatherProb_)).AddEntriesFrom(ref input, (FieldCodec<ScheduleProb>)(_repeated_weatherProb_codec));
						break;
					case 4:
						((CRandomWeather)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 4 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
