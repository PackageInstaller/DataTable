namespace Cfg.Commoncondition
{
	public sealed class ScheduleWeatherBonus : IMessage<ScheduleWeatherBonus>, IMessage, IEquatable<ScheduleWeatherBonus>, IDeepCloneable<ScheduleWeatherBonus>, IBufferMessage
	{
		private static readonly MessageParser<ScheduleWeatherBonus> _parser = new MessageParser<ScheduleWeatherBonus>(() => new ScheduleWeatherBonus());

		private UnknownFieldSet _unknownFields;

		public const int WeatherIDFieldNumber = 1;

		private int weatherID_;

		[DebuggerNonUserCode]
		public static MessageParser<ScheduleWeatherBonus> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[58];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.ScheduleWeatherBonus.Descriptor;

		[DebuggerNonUserCode]
		public int WeatherID
		{
			get
			{
				return weatherID_;
			}
			set
			{
				weatherID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ScheduleWeatherBonus()
		{
		}

		[DebuggerNonUserCode]
		public ScheduleWeatherBonus(ScheduleWeatherBonus other)
			: this()
		{
			weatherID_ = other.weatherID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ScheduleWeatherBonus Clone()
		{
			return new ScheduleWeatherBonus(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.ScheduleWeatherBonus)(this)).Equals((Cfg.Commoncondition.ScheduleWeatherBonus)(other as ScheduleWeatherBonus));
		}

		[DebuggerNonUserCode]
		public bool Equals(ScheduleWeatherBonus other)
		{
			int num = ((other != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Commoncondition.ScheduleWeatherBonus)(this)).WeatherID == ((Cfg.Commoncondition.ScheduleWeatherBonus)(other)).WeatherID) ? 5 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((other != this) ? 4 : 3);
					break;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= ((Cfg.Commoncondition.ScheduleWeatherBonus)(this)).WeatherID.GetHashCode();
					goto IL_0068;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.Commoncondition.ScheduleWeatherBonus)(this)).WeatherID != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0068;
					}
					IL_0068:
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
						goto __obf_state_1275_default;
			__obf_state_1275_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1275_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.ScheduleWeatherBonus)(this)).WeatherID));
				goto IL_0039;
			__obf_state_1275_3:
				if (_unknownFields != null)
				{
					goto __obf_state_1275_1;
				}
				return;
			__obf_state_1275_default:
				{
					if (((Cfg.Commoncondition.ScheduleWeatherBonus)(this)).WeatherID != 0)
					{
						goto __obf_state_1275_0;
					}
					goto IL_0039;
				}
			IL_0039:
				goto __obf_state_1275_3;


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
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.ScheduleWeatherBonus)(this)).WeatherID));
					goto IL_0026;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.ScheduleWeatherBonus)(this)).WeatherID != 0)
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
		public void MergeFrom(ScheduleWeatherBonus other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1276_default;
			__obf_state_1276_1:
				((Cfg.Commoncondition.ScheduleWeatherBonus)(this)).WeatherID = (((Cfg.Commoncondition.ScheduleWeatherBonus)(other)).WeatherID);
				goto IL_0051;
			__obf_state_1276_default:
				if (((Cfg.Commoncondition.ScheduleWeatherBonus)(other)).WeatherID != 0)
				{
					goto __obf_state_1276_1;
				}
				goto IL_0051;
			__obf_state_1276_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0051:
				goto __obf_state_1276_2;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 0:
						((Cfg.Commoncondition.ScheduleWeatherBonus)(this)).WeatherID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 0 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
