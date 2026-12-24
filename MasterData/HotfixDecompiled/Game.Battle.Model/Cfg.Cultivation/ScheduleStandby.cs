namespace Cfg.Cultivation
{
	public sealed class ScheduleStandby : IMessage<ScheduleStandby>, IMessage, IEquatable<ScheduleStandby>, IDeepCloneable<ScheduleStandby>, IBufferMessage
	{
		private static readonly MessageParser<ScheduleStandby> _parser = new MessageParser<ScheduleStandby>(() => new ScheduleStandby());

		private UnknownFieldSet _unknownFields;

		public const int RegionIDFieldNumber = 1;

		private int regionID_;

		public const int WeatherIDFieldNumber = 2;

		private int weatherID_;

		public const int DayStandbyIDFieldNumber = 3;

		private int dayStandbyID_;

		public const int NightStandbyIDFieldNumber = 4;

		private int nightStandbyID_;

		[DebuggerNonUserCode]
		public static MessageParser<ScheduleStandby> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[32];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.ScheduleStandby.Descriptor;

		[DebuggerNonUserCode]
		public int RegionID
		{
			get
			{
				return regionID_;
			}
			set
			{
				regionID_ = value;
			}
		}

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
		public int DayStandbyID
		{
			get
			{
				return dayStandbyID_;
			}
			set
			{
				dayStandbyID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NightStandbyID
		{
			get
			{
				return nightStandbyID_;
			}
			set
			{
				nightStandbyID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ScheduleStandby()
		{
		}

		[DebuggerNonUserCode]
		public ScheduleStandby(ScheduleStandby other)
			: this()
		{
			regionID_ = other.regionID_;
			weatherID_ = other.weatherID_;
			dayStandbyID_ = other.dayStandbyID_;
			nightStandbyID_ = other.nightStandbyID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ScheduleStandby Clone()
		{
			return new ScheduleStandby(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.ScheduleStandby)(this)).Equals((Cfg.Cultivation.ScheduleStandby)(other as ScheduleStandby));
		}

		[DebuggerNonUserCode]
		public bool Equals(ScheduleStandby other)
		{
			int num = ((other != null) ? 8 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 10:
					return (byte)(1) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Cultivation.ScheduleStandby)(this)).WeatherID == ((Cfg.Cultivation.ScheduleStandby)(other)).WeatherID) ? 7 : 11);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((Cfg.Cultivation.ScheduleStandby)(this)).NightStandbyID != ((Cfg.Cultivation.ScheduleStandby)(other)).NightStandbyID) ? 0 : 9);
					break;
				case 11:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Cultivation.ScheduleStandby)(this)).DayStandbyID != ((Cfg.Cultivation.ScheduleStandby)(other)).DayStandbyID) ? 1 : 2);
					break;
				case 8:
					num = ((other != this) ? 4 : 10);
					break;
				case 4:
					num = ((((Cfg.Cultivation.ScheduleStandby)(this)).RegionID != ((Cfg.Cultivation.ScheduleStandby)(other)).RegionID) ? 6 : 5);
					break;
				case 9:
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
				case 8:
					if (((Cfg.Cultivation.ScheduleStandby)(this)).WeatherID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0075;
				case 6:
					num2 ^= ((Cfg.Cultivation.ScheduleStandby)(this)).DayStandbyID.GetHashCode();
					goto IL_0039;
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 5:
					num2 ^= ((Cfg.Cultivation.ScheduleStandby)(this)).RegionID.GetHashCode();
					goto IL_00a8;
				case 1:
					num2 ^= ((Cfg.Cultivation.ScheduleStandby)(this)).NightStandbyID.GetHashCode();
					goto IL_009d;
				default:
					num2 = 1;
					if (((Cfg.Cultivation.ScheduleStandby)(this)).RegionID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00a8;
				case 9:
					if (((Cfg.Cultivation.ScheduleStandby)(this)).NightStandbyID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_009d;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					if (((Cfg.Cultivation.ScheduleStandby)(this)).DayStandbyID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0039;
				case 0:
					{
						num2 ^= ((Cfg.Cultivation.ScheduleStandby)(this)).WeatherID.GetHashCode();
						goto IL_0075;
					}
					IL_0039:
					num = 9;
					continue;
					IL_009d:
					num = 4;
					continue;
					IL_00a8:
					num = 8;
					continue;
					IL_0075:
					num = 7;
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
						goto __obf_state_965_default;
			__obf_state_965_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.ScheduleStandby)(this)).NightStandbyID));
				goto IL_00c8;
			__obf_state_965_4:
				if (((Cfg.Cultivation.ScheduleStandby)(this)).WeatherID != 0)
				{
					goto __obf_state_965_8;
				}
				goto IL_013b;
			__obf_state_965_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.ScheduleStandby)(this)).WeatherID));
				goto IL_013b;
			__obf_state_965_default:
				if (((Cfg.Cultivation.ScheduleStandby)(this)).RegionID != 0)
				{
					goto __obf_state_965_3;
				}
				goto IL_00e0;
			__obf_state_965_6:
				if (_unknownFields != null)
				{
					goto __obf_state_965_7;
				}
				return;
			__obf_state_965_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.ScheduleStandby)(this)).RegionID));
				goto IL_00e0;
			__obf_state_965_9:
				if (((Cfg.Cultivation.ScheduleStandby)(this)).DayStandbyID != 0)
				{
					goto __obf_state_965_5;
				}
				goto IL_0125;
			__obf_state_965_0:
				if (((Cfg.Cultivation.ScheduleStandby)(this)).NightStandbyID != 0)
				{
					goto __obf_state_965_1;
				}
				goto IL_00c8;
			__obf_state_965_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_965_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.ScheduleStandby)(this)).DayStandbyID));
					goto IL_0125;
				}
			IL_00c8:
				goto __obf_state_965_6;
			IL_0125:
				goto __obf_state_965_0;
			IL_013b:
				goto __obf_state_965_9;
			IL_00e0:
				goto __obf_state_965_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.ScheduleStandby)(this)).WeatherID));
					goto IL_0113;
				case 2:
					if (((Cfg.Cultivation.ScheduleStandby)(this)).WeatherID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0113;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.ScheduleStandby)(this)).RegionID))));
					goto IL_011e;
				case 0:
					if (((Cfg.Cultivation.ScheduleStandby)(this)).DayStandbyID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00c9;
				case 9:
					if (((Cfg.Cultivation.ScheduleStandby)(this)).NightStandbyID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0039;
				case 3:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 8:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.ScheduleStandby)(this)).NightStandbyID))));
					goto IL_0039;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Cultivation.ScheduleStandby)(this)).RegionID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_011e;
				case 6:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.ScheduleStandby)(this)).DayStandbyID))))));
						goto IL_00c9;
					}
					IL_011e:
					num = 2;
					continue;
					IL_0113:
					num = 0;
					continue;
					IL_0039:
					num = 3;
					continue;
					IL_00c9:
					num = 9;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ScheduleStandby other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_966_default;
			__obf_state_966_7:
				if (((Cfg.Cultivation.ScheduleStandby)(other)).DayStandbyID != 0)
				{
					goto __obf_state_966_1;
				}
				goto IL_00b5;
			__obf_state_966_2:
				if (((Cfg.Cultivation.ScheduleStandby)(other)).NightStandbyID != 0)
				{
					goto __obf_state_966_6;
				}
				goto IL_0034;
			__obf_state_966_3:
				((Cfg.Cultivation.ScheduleStandby)(this)).RegionID = (((Cfg.Cultivation.ScheduleStandby)(other)).RegionID);
				goto IL_0104;
			__obf_state_966_1:
				((Cfg.Cultivation.ScheduleStandby)(this)).DayStandbyID = (((Cfg.Cultivation.ScheduleStandby)(other)).DayStandbyID);
				goto IL_00b5;
			__obf_state_966_default:
				if (((Cfg.Cultivation.ScheduleStandby)(other)).RegionID != 0)
				{
					goto __obf_state_966_3;
				}
				goto IL_0104;
			__obf_state_966_4:
				((Cfg.Cultivation.ScheduleStandby)(this)).WeatherID = (((Cfg.Cultivation.ScheduleStandby)(other)).WeatherID);
				goto IL_00d6;
			__obf_state_966_6:
				((Cfg.Cultivation.ScheduleStandby)(this)).NightStandbyID = (((Cfg.Cultivation.ScheduleStandby)(other)).NightStandbyID);
				goto IL_0034;
			__obf_state_966_5:
				if (((Cfg.Cultivation.ScheduleStandby)(other)).WeatherID != 0)
				{
					goto __obf_state_966_4;
				}
				goto IL_00d6;
			__obf_state_966_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0034:
				goto __obf_state_966_0;
			IL_00d6:
				goto __obf_state_966_7;
			IL_0104:
				goto __obf_state_966_5;
			IL_00b5:
				goto __obf_state_966_2;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 7:
						((Cfg.Cultivation.ScheduleStandby)(this)).DayStandbyID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 2:
						((Cfg.Cultivation.ScheduleStandby)(this)).RegionID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 != (uint)(24)) ? 3 : 7);
						continue;
					case 10:
						((Cfg.Cultivation.ScheduleStandby)(this)).WeatherID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if (num2 == (uint)32)
						{
							num = 1;
							continue;
						}
						goto IL_009b;
					default:
						num = ((num2 > (uint)16) ? 6 : 9);
						continue;
					case 9:
						num = ((num2 == (uint)8) ? 2 : 5);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if (num2 != (uint)16)
						{
							goto IL_009b;
						}
						num = 10;
						continue;
					case 1:
						{
							((Cfg.Cultivation.ScheduleStandby)(this)).NightStandbyID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_009b:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
