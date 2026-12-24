namespace Cfg.Cultivation
{
	public sealed class CWeather : IMessage<CWeather>, IMessage, IEquatable<CWeather>, IDeepCloneable<CWeather>, IBufferMessage
	{
		private static readonly MessageParser<CWeather> _parser = new MessageParser<CWeather>(() => new CWeather());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int TextFieldNumber = 2;

		private string text_ = "";

		public const int HeaderIconFieldNumber = 3;

		private string headerIcon_ = "";

		public const int IconFieldNumber = 4;

		private string icon_ = "";

		public const int WeatherTypeFieldNumber = 5;

		private EWeatherType weatherType_;

		[DebuggerNonUserCode]
		public static MessageParser<CWeather> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[ExprUtility.Xor((2086151994), (2086152043))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.CWeather.Descriptor;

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
		public string Text
		{
			get
			{
				return text_;
			}
			set
			{
				text_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string HeaderIcon
		{
			get
			{
				return headerIcon_;
			}
			set
			{
				headerIcon_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Icon
		{
			get
			{
				return icon_;
			}
			set
			{
				icon_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public EWeatherType WeatherType
		{
			get
			{
				return weatherType_;
			}
			set
			{
				weatherType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CWeather()
		{
		}

		[DebuggerNonUserCode]
		public CWeather(CWeather other)
			: this()
		{
			iD_ = other.iD_;
			text_ = other.text_;
			headerIcon_ = other.headerIcon_;
			icon_ = other.icon_;
			weatherType_ = other.weatherType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CWeather Clone()
		{
			return new CWeather(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.CWeather)(this)).Equals((Cfg.Cultivation.CWeather)(other as CWeather));
		}

		[DebuggerNonUserCode]
		public bool Equals(CWeather other)
		{
			int num = ((other != null) ? 6 : 11);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 0:
					num = ((!(((Cfg.Cultivation.CWeather)(this)).Text != ((Cfg.Cultivation.CWeather)(other)).Text)) ? 9 : 8);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((!(((Cfg.Cultivation.CWeather)(this)).HeaderIcon != ((Cfg.Cultivation.CWeather)(other)).HeaderIcon)) ? 2 : 4);
					break;
				case 5:
					num = ((((Cfg.Cultivation.CWeather)(this)).WeatherType == ((Cfg.Cultivation.CWeather)(other)).WeatherType) ? 3 : 12);
					break;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((((Cfg.Cultivation.CWeather)(this)).ID == ((Cfg.Cultivation.CWeather)(other)).ID) ? 0 : 7);
					break;
				case 6:
					num = ((other == this) ? 1 : 10);
					break;
				case 1:
					return (byte)(1) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((Cfg.Cultivation.CWeather)(this)).Icon != ((Cfg.Cultivation.CWeather)(other)).Icon) ? 13 : 5);
					break;
				case 3:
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
				case 10:
					num2 ^= ((Cfg.Cultivation.CWeather)(this)).Text.GetHashCode();
					goto IL_0097;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CWeather)(this)).HeaderIcon.GetHashCode()));
					goto IL_0137;
				case 2:
					num2 ^= ((Cfg.Cultivation.CWeather)(this)).Icon.GetHashCode();
					goto IL_0081;
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					if (((Cfg.Cultivation.CWeather)(this)).Icon.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0081;
				case 9:
					if (((Cfg.Cultivation.CWeather)(this)).Text.Length != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0097;
				default:
					num2 = 1;
					if (((Cfg.Cultivation.CWeather)(this)).ID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00f0;
				case 11:
					if (((Cfg.Cultivation.CWeather)(this)).WeatherType != EWeatherType.EmptyPlaceholder)
					{
						num = 3;
						continue;
					}
					goto IL_01a7;
				case 3:
					num2 ^= ((Cfg.Cultivation.CWeather)(this)).WeatherType.GetHashCode();
					goto IL_01a7;
				case 8:
					if (((Cfg.Cultivation.CWeather)(this)).HeaderIcon.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0137;
				case 7:
					{
						num2 ^= ((Cfg.Cultivation.CWeather)(this)).ID.GetHashCode();
						goto IL_00f0;
					}
					IL_0081:
					num = 11;
					continue;
					IL_01a7:
					num = 5;
					continue;
					IL_0137:
					num = 1;
					continue;
					IL_00f0:
					num = 9;
					continue;
					IL_0097:
					num = 8;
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
						goto __obf_state_1052_default;
			__obf_state_1052_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.CWeather)(this)).WeatherType));
				goto IL_00a4;
			__obf_state_1052_9:
				if (_unknownFields != null)
				{
					goto __obf_state_1052_6;
				}
				return;
			__obf_state_1052_0:
				if (((Cfg.Cultivation.CWeather)(this)).WeatherType != EWeatherType.EmptyPlaceholder)
				{
					goto __obf_state_1052_8;
				}
				goto IL_00a4;
			__obf_state_1052_3:
				if (((Cfg.Cultivation.CWeather)(this)).Text.Length != 0)
				{
					goto __obf_state_1052_5;
				}
				goto IL_00c5;
			__obf_state_1052_default:
				if (((Cfg.Cultivation.CWeather)(this)).ID != 0)
				{
					goto __obf_state_1052_7;
				}
				goto IL_00e7;
			__obf_state_1052_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Cultivation.CWeather)(this)).Text));
				goto IL_00c5;
			__obf_state_1052_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1052_10:
				if (((Cfg.Cultivation.CWeather)(this)).Icon.Length != 0)
				{
					goto __obf_state_1052_4;
				}
				goto IL_0101;
			__obf_state_1052_1:
				if (((Cfg.Cultivation.CWeather)(this)).HeaderIcon.Length != 0)
				{
					goto __obf_state_1052_2;
				}
				goto IL_008e;
			__obf_state_1052_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Cultivation.CWeather)(this)).HeaderIcon));
				goto IL_008e;
			__obf_state_1052_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Cultivation.CWeather)(this)).Icon));
				goto IL_0101;
			__obf_state_1052_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CWeather)(this)).ID));
					goto IL_00e7;
				}
			IL_008e:
				goto __obf_state_1052_10;
			IL_0101:
				goto __obf_state_1052_0;
			IL_00e7:
				goto __obf_state_1052_3;
			IL_00a4:
				goto __obf_state_1052_9;
			IL_00c5:
				goto __obf_state_1052_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Cultivation.CWeather)(this)).Icon));
					goto IL_01fa;
				case 1:
					if (((Cfg.Cultivation.CWeather)(this)).Icon.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_01fa;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Cultivation.CWeather)(this)).Text));
					goto IL_0205;
				case 11:
					if (((Cfg.Cultivation.CWeather)(this)).WeatherType != EWeatherType.EmptyPlaceholder)
					{
						num = 2;
						continue;
					}
					goto IL_0157;
				case 3:
					if (((Cfg.Cultivation.CWeather)(this)).Text.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0205;
				case 10:
					if (((Cfg.Cultivation.CWeather)(this)).HeaderIcon.Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0162;
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((Cfg.Cultivation.CWeather)(this)).ID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0041;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.CWeather)(this)).WeatherType));
					goto IL_0157;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Cultivation.CWeather)(this)).HeaderIcon))));
					goto IL_0162;
				case 5:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CWeather)(this)).ID));
						goto IL_0041;
					}
					IL_0041:
					num = 3;
					continue;
					IL_0162:
					num = 1;
					continue;
					IL_01fa:
					num = 11;
					continue;
					IL_0157:
					num = 6;
					continue;
					IL_0205:
					num = 10;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CWeather other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1053_default;
			__obf_state_1053_5:
				((Cfg.Cultivation.CWeather)(this)).Text = (string)(((Cfg.Cultivation.CWeather)(other)).Text);
				goto IL_015b;
			__obf_state_1053_default:
				if (((Cfg.Cultivation.CWeather)(other)).ID != 0)
				{
					goto __obf_state_1053_3;
				}
				goto IL_0189;
			__obf_state_1053_7:
				((Cfg.Cultivation.CWeather)(this)).WeatherType = (Cfg.Cultivation.EWeatherType)((int)((Cfg.Cultivation.CWeather)(other)).WeatherType);
				goto IL_003c;
			__obf_state_1053_4:
				if (((Cfg.Cultivation.CWeather)(other)).Text.Length != 0)
				{
					goto __obf_state_1053_5;
				}
				goto IL_015b;
			__obf_state_1053_6:
				if (((Cfg.Cultivation.CWeather)(other)).Icon.Length != 0)
				{
					goto __obf_state_1053_8;
				}
				goto IL_00be;
			__obf_state_1053_10:
				if (((Cfg.Cultivation.CWeather)(other)).HeaderIcon.Length != 0)
				{
					goto __obf_state_1053_0;
				}
				goto IL_0166;
			__obf_state_1053_2:
				if (((Cfg.Cultivation.CWeather)(other)).WeatherType != EWeatherType.EmptyPlaceholder)
				{
					goto __obf_state_1053_7;
				}
				goto IL_003c;
			__obf_state_1053_3:
				((Cfg.Cultivation.CWeather)(this)).ID = (((Cfg.Cultivation.CWeather)(other)).ID);
				goto IL_0189;
			__obf_state_1053_8:
				((Cfg.Cultivation.CWeather)(this)).Icon = (string)(((Cfg.Cultivation.CWeather)(other)).Icon);
				goto IL_00be;
			__obf_state_1053_0:
				((Cfg.Cultivation.CWeather)(this)).HeaderIcon = (string)(((Cfg.Cultivation.CWeather)(other)).HeaderIcon);
				goto IL_0166;
			__obf_state_1053_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_015b:
				goto __obf_state_1053_10;
			IL_0166:
				goto __obf_state_1053_6;
			IL_0189:
				goto __obf_state_1053_4;
			IL_00be:
				goto __obf_state_1053_2;
			IL_003c:
				goto __obf_state_1053_1;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 11:
						if (num2 != (uint)(40))
						{
							goto IL_017e;
						}
						num = 2;
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 9:
						num = ((num2 != (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 3 : 1);
						continue;
					case 2:
						((Cfg.Cultivation.CWeather)(this)).WeatherType = (Cfg.Cultivation.EWeatherType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 6:
						((Cfg.Cultivation.CWeather)(this)).Icon = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 8:
						num = ((num2 != (uint)8) ? 10 : 4);
						continue;
					case 10:
						if (num2 != (uint)18)
						{
							goto IL_017e;
						}
						num = 12;
						continue;
					case 4:
						((Cfg.Cultivation.CWeather)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.Cultivation.CWeather)(this)).HeaderIcon = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 12:
						((Cfg.Cultivation.CWeather)(this)).Text = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 3:
						num = ((num2 == (uint)34) ? 6 : 11);
						continue;
					default:
						num = ((num2 <= (uint)18) ? 8 : 9);
						continue;
					case 7:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_017e:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
