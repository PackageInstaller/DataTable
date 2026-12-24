namespace Cfg.Cultivation
{
	public sealed class ScheduleStory : IMessage<ScheduleStory>, IMessage, IEquatable<ScheduleStory>, IDeepCloneable<ScheduleStory>, IBufferMessage
	{
		private static readonly MessageParser<ScheduleStory> _parser = new MessageParser<ScheduleStory>(() => new ScheduleStory());

		private UnknownFieldSet _unknownFields;

		public const int RegionIDFieldNumber = 1;

		private int regionID_;

		public const int WeatherIDFieldNumber = 2;

		private int weatherID_;

		public const int P1StoryIDFieldNumber = 3;

		private int p1StoryID_;

		public const int P2StoryIDFieldNumber = 4;

		private int p2StoryID_;

		public const int P3StoryIDFieldNumber = 5;

		private int p3StoryID_;

		public const int P4StoryIDFieldNumber = 6;

		private int p4StoryID_;

		[DebuggerNonUserCode]
		public static MessageParser<ScheduleStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1705688535), (-2088206810))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ScheduleStory.Descriptor;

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
		public int P1StoryID
		{
			get
			{
				return p1StoryID_;
			}
			set
			{
				p1StoryID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int P2StoryID
		{
			get
			{
				return p2StoryID_;
			}
			set
			{
				p2StoryID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int P3StoryID
		{
			get
			{
				return p3StoryID_;
			}
			set
			{
				p3StoryID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int P4StoryID
		{
			get
			{
				return p4StoryID_;
			}
			set
			{
				p4StoryID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ScheduleStory()
		{
		}

		[DebuggerNonUserCode]
		public ScheduleStory(ScheduleStory other)
			: this()
		{
			regionID_ = other.regionID_;
			weatherID_ = other.weatherID_;
			p1StoryID_ = other.p1StoryID_;
			p2StoryID_ = other.p2StoryID_;
			p3StoryID_ = other.p3StoryID_;
			p4StoryID_ = other.p4StoryID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ScheduleStory Clone()
		{
			return new ScheduleStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ScheduleStory)(this)).Equals((ScheduleStory)(other as ScheduleStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(ScheduleStory other)
		{
			int num = ((other == null) ? 9 : 4);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 3:
					num = ((((ScheduleStory)(this)).RegionID == ((ScheduleStory)(other)).RegionID) ? 12 : 0);
					break;
				case 1:
					return (byte)(1) != 0;
				case 10:
					num = ((((ScheduleStory)(this)).P1StoryID == ((ScheduleStory)(other)).P1StoryID) ? 11 : 2);
					break;
				case 12:
					num = ((((ScheduleStory)(this)).WeatherID != ((ScheduleStory)(other)).WeatherID) ? 14 : 10);
					break;
				case 13:
					num = ((((ScheduleStory)(this)).P3StoryID != ((ScheduleStory)(other)).P3StoryID) ? 15 : 7);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((ScheduleStory)(this)).P4StoryID != ((ScheduleStory)(other)).P4StoryID) ? 6 : 5);
					break;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((((ScheduleStory)(this)).P2StoryID != ((ScheduleStory)(other)).P2StoryID) ? 8 : 13);
					break;
				case 6:
					return (byte)(0) != 0;
				case 4:
					num = ((other != this) ? 3 : 1);
					break;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num2 = ExprUtility.Xor((num2), (((ScheduleStory)(this)).P2StoryID.GetHashCode()));
					goto IL_020f;
				case 5:
					if (((ScheduleStory)(this)).P1StoryID != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0194;
				default:
					num2 = 1;
					if (((ScheduleStory)(this)).RegionID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_010c;
				case 12:
					num2 = ExprUtility.Xor((num2), (((ScheduleStory)(this)).P1StoryID.GetHashCode()));
					goto IL_0194;
				case 6:
					if (((ScheduleStory)(this)).WeatherID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0092;
				case 13:
					if (((ScheduleStory)(this)).P2StoryID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_020f;
				case 9:
					num2 ^= ((ScheduleStory)(this)).P3StoryID.GetHashCode();
					goto IL_0046;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 10:
					num2 = ExprUtility.Xor((num2), (((ScheduleStory)(this)).P4StoryID.GetHashCode()));
					goto IL_00f6;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					if (((ScheduleStory)(this)).P4StoryID != 0)
					{
						num = 10;
						continue;
					}
					goto IL_00f6;
				case 1:
					num2 ^= ((ScheduleStory)(this)).RegionID.GetHashCode();
					goto IL_010c;
				case 11:
					if (((ScheduleStory)(this)).P3StoryID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0046;
				case 4:
					{
						num2 ^= ((ScheduleStory)(this)).WeatherID.GetHashCode();
						goto IL_0092;
					}
					IL_010c:
					num = 6;
					continue;
					IL_00f6:
					num = 3;
					continue;
					IL_0046:
					num = 2;
					continue;
					IL_020f:
					num = 11;
					continue;
					IL_0194:
					num = 13;
					continue;
					IL_0092:
					num = 5;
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
						goto __obf_state_945_default;
			__obf_state_945_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ScheduleStory)(this)).WeatherID));
				goto IL_01a6;
			__obf_state_945_1:
				if (((ScheduleStory)(this)).P2StoryID != 0)
				{
					goto __obf_state_945_8;
				}
				goto IL_0164;
			__obf_state_945_11:
				if (((ScheduleStory)(this)).P3StoryID != 0)
				{
					goto __obf_state_945_2;
				}
				goto IL_01ee;
			__obf_state_945_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ScheduleStory)(this)).P3StoryID));
				goto IL_01ee;
			__obf_state_945_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_945_default:
				if (((ScheduleStory)(this)).RegionID != 0)
				{
					goto __obf_state_945_9;
				}
				goto IL_014e;
			__obf_state_945_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ScheduleStory)(this)).P1StoryID));
				goto IL_020f;
			__obf_state_945_6:
				if (((ScheduleStory)(this)).WeatherID != 0)
				{
					goto __obf_state_945_4;
				}
				goto IL_01a6;
			__obf_state_945_0:
				if (((ScheduleStory)(this)).P4StoryID != 0)
				{
					goto __obf_state_945_12;
				}
				goto IL_017e;
			__obf_state_945_13:
				if (((ScheduleStory)(this)).P1StoryID != 0)
				{
					goto __obf_state_945_10;
				}
				goto IL_020f;
			__obf_state_945_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ScheduleStory)(this)).P2StoryID));
				goto IL_0164;
			__obf_state_945_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ScheduleStory)(this)).RegionID));
				goto IL_014e;
			__obf_state_945_5:
				if (_unknownFields != null)
				{
					goto __obf_state_945_3;
				}
				return;
			__obf_state_945_12:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ScheduleStory)(this)).P4StoryID));
					goto IL_017e;
				}
			IL_01ee:
				goto __obf_state_945_0;
			IL_017e:
				goto __obf_state_945_5;
			IL_01a6:
				goto __obf_state_945_13;
			IL_020f:
				goto __obf_state_945_1;
			IL_0164:
				goto __obf_state_945_11;
			IL_014e:
				goto __obf_state_945_6;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((ScheduleStory)(this)).WeatherID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_016f;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ScheduleStory)(this)).P1StoryID));
					goto IL_0197;
				default:
					num2 = 0;
					if (((ScheduleStory)(this)).RegionID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00df;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 11:
					if (((ScheduleStory)(this)).P1StoryID != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0197;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ScheduleStory)(this)).P2StoryID));
					goto IL_027d;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ScheduleStory)(this)).P3StoryID));
					goto IL_00ea;
				case 10:
					if (((ScheduleStory)(this)).P2StoryID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_027d;
				case 13:
					if (((ScheduleStory)(this)).P4StoryID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00d4;
				case 7:
					if (((ScheduleStory)(this)).P3StoryID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00ea;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ScheduleStory)(this)).RegionID))));
					goto IL_00df;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ScheduleStory)(this)).P4StoryID))));
					goto IL_00d4;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ScheduleStory)(this)).WeatherID))));
					goto IL_016f;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_016f:
					num = 11;
					continue;
					IL_00df:
					num = 2;
					continue;
					IL_00d4:
					num = 0;
					continue;
					IL_00ea:
					num = 13;
					continue;
					IL_027d:
					num = 7;
					continue;
					IL_0197:
					num = 10;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ScheduleStory other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_946_default;
			__obf_state_946_11:
				if (((ScheduleStory)(other)).P1StoryID != 0)
				{
					goto __obf_state_946_10;
				}
				goto IL_00d3;
			__obf_state_946_8:
				((ScheduleStory)(this)).RegionID = (((ScheduleStory)(other)).RegionID);
				goto IL_0047;
			__obf_state_946_default:
				if (((ScheduleStory)(other)).RegionID != 0)
				{
					goto __obf_state_946_8;
				}
				goto IL_0047;
			__obf_state_946_3:
				((ScheduleStory)(this)).P4StoryID = (((ScheduleStory)(other)).P4StoryID);
				goto IL_018f;
			__obf_state_946_2:
				if (((ScheduleStory)(other)).P3StoryID != 0)
				{
					goto __obf_state_946_4;
				}
				goto IL_00c8;
			__obf_state_946_1:
				((ScheduleStory)(this)).P2StoryID = (((ScheduleStory)(other)).P2StoryID);
				goto IL_0101;
			__obf_state_946_4:
				((ScheduleStory)(this)).P3StoryID = (((ScheduleStory)(other)).P3StoryID);
				goto IL_00c8;
			__obf_state_946_7:
				((ScheduleStory)(this)).WeatherID = (((ScheduleStory)(other)).WeatherID);
				goto IL_0169;
			__obf_state_946_5:
				if (((ScheduleStory)(other)).WeatherID != 0)
				{
					goto __obf_state_946_7;
				}
				goto IL_0169;
			__obf_state_946_6:
				if (((ScheduleStory)(other)).P4StoryID != 0)
				{
					goto __obf_state_946_3;
				}
				goto IL_018f;
			__obf_state_946_9:
				if (((ScheduleStory)(other)).P2StoryID != 0)
				{
					goto __obf_state_946_1;
				}
				goto IL_0101;
			__obf_state_946_10:
				((ScheduleStory)(this)).P1StoryID = (((ScheduleStory)(other)).P1StoryID);
				goto IL_00d3;
			__obf_state_946_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00d3:
				goto __obf_state_946_9;
			IL_0047:
				goto __obf_state_946_5;
			IL_0169:
				goto __obf_state_946_11;
			IL_0101:
				goto __obf_state_946_2;
			IL_00c8:
				goto __obf_state_946_6;
			IL_018f:
				goto __obf_state_946_0;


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
				int num = 9;
				while (true)
				{
					switch (num)
					{
					case 7:
						num = ((num2 == (uint)8) ? 3 : 12);
						continue;
					case 6:
						num = ((num2 != (uint)32) ? 2 : 14);
						continue;
					case 4:
						((ScheduleStory)(this)).WeatherID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if (num2 != (uint)ExprUtility.Xor((2107430259), (2107430211)))
						{
							goto IL_0210;
						}
						num = 1;
						continue;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 10;
							continue;
						}
						return;
					case 1:
						((ScheduleStory)(this)).P4StoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 == (uint)(40)) ? 5 : 0);
						continue;
					case 3:
						((ScheduleStory)(this)).RegionID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((ScheduleStory)(this)).P3StoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						if (num2 == (uint)(24))
						{
							num = 8;
							continue;
						}
						goto IL_0210;
					case 12:
						num = ((num2 != (uint)16) ? 11 : 4);
						continue;
					case 8:
						((ScheduleStory)(this)).P1StoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 6 : 7);
						continue;
					case 13:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 14:
						{
							((ScheduleStory)(this)).P2StoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0210:
						num = 13;
						continue;
					}
					break;
				}
			}
		}
	}
}
