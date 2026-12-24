namespace Cfg.Logiccondition
{
	public sealed class ConditionWeather : IMessage<ConditionWeather>, IMessage, IEquatable<ConditionWeather>, IDeepCloneable<ConditionWeather>, IBufferMessage
	{
		private static readonly MessageParser<ConditionWeather> _parser = new MessageParser<ConditionWeather>(() => new ConditionWeather());

		private UnknownFieldSet _unknownFields;

		public const int WeatherFieldNumber = 1;

		private global::Cfg.Cultivation.EWeatherType weather_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionWeather> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[25];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionWeather.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.EWeatherType Weather
		{
			get
			{
				return weather_;
			}
			set
			{
				weather_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ConditionWeather()
		{
		}

		[DebuggerNonUserCode]
		public ConditionWeather(ConditionWeather other)
			: this()
		{
			weather_ = other.weather_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionWeather Clone()
		{
			return new ConditionWeather(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionWeather)(this)).Equals((Cfg.Logiccondition.ConditionWeather)(other as ConditionWeather));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionWeather other)
		{
			int num = ((other == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Logiccondition.ConditionWeather)(this)).Weather == ((Cfg.Logiccondition.ConditionWeather)(other)).Weather) ? 1 : 5);
					break;
				case 2:
					num = ((other != this) ? 3 : 4);
					break;
				case 1:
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
				case 0:
					num2 ^= ((Cfg.Logiccondition.ConditionWeather)(this)).Weather.GetHashCode();
					goto IL_001e;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.Logiccondition.ConditionWeather)(this)).Weather != global::Cfg.Cultivation.EWeatherType.EmptyPlaceholder)
						{
							num = 0;
							continue;
						}
						goto IL_001e;
					}
					IL_001e:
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
						goto __obf_state_773_default;
			__obf_state_773_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_773_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Logiccondition.ConditionWeather)(this)).Weather));
				goto IL_0039;
			__obf_state_773_3:
				if (_unknownFields != null)
				{
					goto __obf_state_773_0;
				}
				return;
			__obf_state_773_default:
				{
					if (((Cfg.Logiccondition.ConditionWeather)(this)).Weather != global::Cfg.Cultivation.EWeatherType.EmptyPlaceholder)
					{
						goto __obf_state_773_2;
					}
					goto IL_0039;
				}
			IL_0039:
				goto __obf_state_773_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Logiccondition.ConditionWeather)(this)).Weather));
					goto IL_001e;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((Cfg.Logiccondition.ConditionWeather)(this)).Weather != global::Cfg.Cultivation.EWeatherType.EmptyPlaceholder)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_001e:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionWeather other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_774_default;
			__obf_state_774_2:
				((Cfg.Logiccondition.ConditionWeather)(this)).Weather = (Cfg.Cultivation.EWeatherType)((int)((Cfg.Logiccondition.ConditionWeather)(other)).Weather);
				goto IL_0059;
			__obf_state_774_default:
				if (((Cfg.Logiccondition.ConditionWeather)(other)).Weather != global::Cfg.Cultivation.EWeatherType.EmptyPlaceholder)
				{
					goto __obf_state_774_2;
				}
				goto IL_0059;
			__obf_state_774_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_774_0;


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
					default:
						num = ((num2 == (uint)8) ? 0 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((Cfg.Logiccondition.ConditionWeather)(this)).Weather = (Cfg.Cultivation.EWeatherType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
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
