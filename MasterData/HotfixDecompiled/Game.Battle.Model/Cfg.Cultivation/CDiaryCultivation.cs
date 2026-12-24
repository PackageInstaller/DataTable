namespace Cfg.Cultivation
{
	public sealed class CDiaryCultivation : IMessage<CDiaryCultivation>, IMessage, IEquatable<CDiaryCultivation>, IDeepCloneable<CDiaryCultivation>, IBufferMessage
	{
		private static readonly MessageParser<CDiaryCultivation> _parser = new MessageParser<CDiaryCultivation>(() => new CDiaryCultivation());

		private UnknownFieldSet _unknownFields;

		public const int DiaryIDFieldNumber = 1;

		private int diaryID_;

		public const int PriorityFieldNumber = 2;

		private int priority_;

		public const int ScheduleTypeFieldNumber = 3;

		private ECharacterScheduleType scheduleType_;

		public const int ScheduleSubTypeFieldNumber = 4;

		private int scheduleSubType_;

		public const int IpIdFieldNumber = 5;

		private global::Cfg.IpCharacter.IPCharacterEnum ipId_;

		public const int PerformanceIDFieldNumber = 6;

		private int performanceID_;

		public const int RegionIDFieldNumber = 7;

		private int regionID_;

		public const int WeatherIDFieldNumber = 8;

		private int weatherID_;

		public const int ScheduleResultFieldNumber = 9;

		private EDiaryScheduleResult scheduleResult_;

		public const int ScheduleJoinFieldNumber = 10;

		private EDiaryScheduleJoin scheduleJoin_;

		public const int TextListFieldNumber = 11;

		private static readonly FieldCodec<DiaryTextItem> _repeated_textList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<DiaryTextItem>)(DiaryTextItem.Parser));

		private readonly RepeatedField<DiaryTextItem> textList_ = new RepeatedField<DiaryTextItem>();

		[DebuggerNonUserCode]
		public static MessageParser<CDiaryCultivation> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[61];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CDiaryCultivation.Descriptor;

		[DebuggerNonUserCode]
		public int DiaryID
		{
			get
			{
				return diaryID_;
			}
			set
			{
				diaryID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Priority
		{
			get
			{
				return priority_;
			}
			set
			{
				priority_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ECharacterScheduleType ScheduleType
		{
			get
			{
				return scheduleType_;
			}
			set
			{
				scheduleType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleSubType
		{
			get
			{
				return scheduleSubType_;
			}
			set
			{
				scheduleSubType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpId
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
		public int PerformanceID
		{
			get
			{
				return performanceID_;
			}
			set
			{
				performanceID_ = value;
			}
		}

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
		public EDiaryScheduleResult ScheduleResult
		{
			get
			{
				return scheduleResult_;
			}
			set
			{
				scheduleResult_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EDiaryScheduleJoin ScheduleJoin
		{
			get
			{
				return scheduleJoin_;
			}
			set
			{
				scheduleJoin_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<DiaryTextItem> TextList => textList_;

		[DebuggerNonUserCode]
		public CDiaryCultivation()
		{
		}

		[DebuggerNonUserCode]
		public CDiaryCultivation(CDiaryCultivation other)
			: this()
		{
			diaryID_ = other.diaryID_;
			priority_ = other.priority_;
			scheduleType_ = other.scheduleType_;
			scheduleSubType_ = other.scheduleSubType_;
			ipId_ = other.ipId_;
			performanceID_ = other.performanceID_;
			regionID_ = other.regionID_;
			weatherID_ = other.weatherID_;
			scheduleResult_ = other.scheduleResult_;
			scheduleJoin_ = other.scheduleJoin_;
			textList_ = ((RepeatedField<DiaryTextItem>)(other.textList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CDiaryCultivation Clone()
		{
			return new CDiaryCultivation(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CDiaryCultivation)(this)).Equals((CDiaryCultivation)(other as CDiaryCultivation));
		}

		[DebuggerNonUserCode]
		public bool Equals(CDiaryCultivation other)
		{
			int num = ((other == null) ? 1 : 24);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 25:
					num = ((((CDiaryCultivation)(this)).DiaryID != ((CDiaryCultivation)(other)).DiaryID) ? 20 : 5);
					break;
				case 8:
					num = ((!((RepeatedField<DiaryTextItem>)(textList_)).Equals((RepeatedField<DiaryTextItem>)(other.textList_))) ? 14 : 3);
					break;
				case 14:
					return (byte)(0) != 0;
				case 12:
					num = ((((CDiaryCultivation)(this)).IpId == ((CDiaryCultivation)(other)).IpId) ? 17 : 22);
					break;
				case 24:
					num = ((other == this) ? 18 : 25);
					break;
				case 2:
					return (byte)(0) != 0;
				case 22:
					return (byte)(0) != 0;
				case 6:
					num = ((((CDiaryCultivation)(this)).ScheduleJoin == ((CDiaryCultivation)(other)).ScheduleJoin) ? 8 : 2);
					break;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 20:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((((CDiaryCultivation)(this)).ScheduleSubType == ((CDiaryCultivation)(other)).ScheduleSubType) ? 12 : 16);
					break;
				case 10:
					return (byte)(0) != 0;
				case 15:
					return (byte)(0) != 0;
				case 13:
					num = ((((CDiaryCultivation)(this)).RegionID == ((CDiaryCultivation)(other)).RegionID) ? 9 : 4);
					break;
				case 5:
					num = ((((CDiaryCultivation)(this)).Priority != ((CDiaryCultivation)(other)).Priority) ? 23 : 19);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)(0) != 0;
				case 23:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 21:
					num = ((((CDiaryCultivation)(this)).ScheduleResult == ((CDiaryCultivation)(other)).ScheduleResult) ? 6 : 11);
					break;
				case 17:
					num = ((((CDiaryCultivation)(this)).PerformanceID == ((CDiaryCultivation)(other)).PerformanceID) ? 13 : 15);
					break;
				case 18:
					return (byte)(1) != 0;
				case 19:
					num = ((((CDiaryCultivation)(this)).ScheduleType != ((CDiaryCultivation)(other)).ScheduleType) ? 10 : 0);
					break;
				case 9:
					num = ((((CDiaryCultivation)(this)).WeatherID == ((CDiaryCultivation)(other)).WeatherID) ? 21 : 7);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 12;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (((CDiaryCultivation)(this)).Priority != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0350;
				case 0:
					num2 ^= ((CDiaryCultivation)(this)).ScheduleJoin.GetHashCode();
					goto IL_01de;
				case 7:
					if (((CDiaryCultivation)(this)).WeatherID != 0)
					{
						num = 11;
						continue;
					}
					goto IL_01d2;
				case 19:
					num2 ^= ((CDiaryCultivation)(this)).PerformanceID.GetHashCode();
					goto IL_01ea;
				case 11:
					num2 ^= ((CDiaryCultivation)(this)).WeatherID.GetHashCode();
					goto IL_01d2;
				case 2:
					num2 = ExprUtility.Xor((num2), (((CDiaryCultivation)(this)).ScheduleResult.GetHashCode()));
					goto IL_0111;
				case 5:
					num2 ^= ((CDiaryCultivation)(this)).IpId.GetHashCode();
					goto IL_02ba;
				case 4:
					num2 ^= ((CDiaryCultivation)(this)).Priority.GetHashCode();
					goto IL_0350;
				case 1:
					if (((CDiaryCultivation)(this)).ScheduleJoin != EDiaryScheduleJoin.None)
					{
						num = 0;
						continue;
					}
					goto IL_01de;
				default:
					num2 = 1;
					if (((CDiaryCultivation)(this)).DiaryID != 0)
					{
						num = 16;
						continue;
					}
					goto IL_01ba;
				case 6:
					num2 ^= ((CDiaryCultivation)(this)).ScheduleSubType.GetHashCode();
					goto IL_0238;
				case 13:
					if (((CDiaryCultivation)(this)).ScheduleType != ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 15;
						continue;
					}
					goto IL_035c;
				case 9:
					if (((CDiaryCultivation)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 5;
						continue;
					}
					goto IL_02ba;
				case 15:
					num2 = ExprUtility.Xor((num2), (((CDiaryCultivation)(this)).ScheduleType.GetHashCode()));
					goto IL_035c;
				case 18:
					if (((CDiaryCultivation)(this)).PerformanceID != 0)
					{
						num = 19;
						continue;
					}
					goto IL_01ea;
				case 14:
					num2 ^= ((CDiaryCultivation)(this)).RegionID.GetHashCode();
					goto IL_00c3;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 17:
					num2 ^= textList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 16:
					num2 ^= ((CDiaryCultivation)(this)).DiaryID.GetHashCode();
					goto IL_01ba;
				case 21:
					if (((CDiaryCultivation)(this)).ScheduleResult != EDiaryScheduleResult.None)
					{
						num = 2;
						continue;
					}
					goto IL_0111;
				case 10:
					if (((CDiaryCultivation)(this)).RegionID != 0)
					{
						num = 14;
						continue;
					}
					goto IL_00c3;
				case 20:
					{
						if (((CDiaryCultivation)(this)).ScheduleSubType != 0)
						{
							num = 6;
							continue;
						}
						goto IL_0238;
					}
					IL_01ea:
					num = 10;
					continue;
					IL_00c3:
					num = 7;
					continue;
					IL_0350:
					num = 13;
					continue;
					IL_01d2:
					num = 21;
					continue;
					IL_035c:
					num = 20;
					continue;
					IL_0238:
					num = 9;
					continue;
					IL_01de:
					num = 17;
					continue;
					IL_01ba:
					num = 8;
					continue;
					IL_02ba:
					num = 18;
					continue;
					IL_0111:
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
						goto __obf_state_1017_default;
			__obf_state_1017_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CDiaryCultivation)(this)).DiaryID));
				goto IL_0203;
			__obf_state_1017_2:
				if (((CDiaryCultivation)(this)).WeatherID != 0)
				{
					goto __obf_state_1017_18;
				}
				goto IL_03d7;
			__obf_state_1017_5:
				if (((CDiaryCultivation)(this)).PerformanceID != 0)
				{
					goto __obf_state_1017_7;
				}
				goto IL_03e2;
			__obf_state_1017_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CDiaryCultivation)(this)).WeatherID));
				goto IL_03d7;
			__obf_state_1017_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CDiaryCultivation)(this)).IpId));
				goto IL_010f;
			__obf_state_1017_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CDiaryCultivation)(this)).ScheduleType));
				goto IL_0265;
			__obf_state_1017_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CDiaryCultivation)(this)).RegionID));
				goto IL_023d;
			__obf_state_1017_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CDiaryCultivation)(this)).PerformanceID));
				goto IL_03e2;
			__obf_state_1017_17:
				if (((CDiaryCultivation)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1017_11;
				}
				goto IL_010f;
			__obf_state_1017_3:
				if (((CDiaryCultivation)(this)).ScheduleResult != EDiaryScheduleResult.None)
				{
					goto __obf_state_1017_8;
				}
				goto IL_0232;
			__obf_state_1017_9:
				if (((CDiaryCultivation)(this)).ScheduleType != ECharacterScheduleType.EmptyPlaceholder)
				{
					goto __obf_state_1017_15;
				}
				goto IL_0265;
			__obf_state_1017_16:
				if (((CDiaryCultivation)(this)).ScheduleSubType != 0)
				{
					goto __obf_state_1017_19;
				}
				goto IL_011a;
			__obf_state_1017_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CDiaryCultivation)(this)).ScheduleResult));
				goto IL_0232;
			__obf_state_1017_1:
				if (((CDiaryCultivation)(this)).ScheduleJoin != EDiaryScheduleJoin.None)
				{
					goto __obf_state_1017_14;
				}
				goto IL_0300;
			__obf_state_1017_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CDiaryCultivation)(this)).ScheduleSubType));
				goto IL_011a;
			__obf_state_1017_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CDiaryCultivation)(this)).ScheduleJoin));
				goto IL_0300;
			__obf_state_1017_6:
				((RepeatedField<DiaryTextItem>)(textList_)).WriteTo(ref output, (FieldCodec<DiaryTextItem>)(_repeated_textList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1017_12;
				}
				return;
			__obf_state_1017_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CDiaryCultivation)(this)).Priority));
				goto IL_0270;
			__obf_state_1017_21:
				if (((CDiaryCultivation)(this)).RegionID != 0)
				{
					goto __obf_state_1017_4;
				}
				goto IL_023d;
			__obf_state_1017_13:
				if (((CDiaryCultivation)(this)).Priority != 0)
				{
					goto __obf_state_1017_0;
				}
				goto IL_0270;
			__obf_state_1017_12:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1017_default:
				{
					if (((CDiaryCultivation)(this)).DiaryID != 0)
					{
						goto __obf_state_1017_20;
					}
					goto IL_0203;
				}
			IL_010f:
				goto __obf_state_1017_5;
			IL_0270:
				goto __obf_state_1017_9;
			IL_0300:
				goto __obf_state_1017_6;
			IL_03e2:
				goto __obf_state_1017_21;
			IL_011a:
				goto __obf_state_1017_17;
			IL_0203:
				goto __obf_state_1017_13;
			IL_0232:
				goto __obf_state_1017_1;
			IL_03d7:
				goto __obf_state_1017_3;
			IL_023d:
				goto __obf_state_1017_2;
			IL_0265:
				goto __obf_state_1017_16;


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
				case 16:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CDiaryCultivation)(this)).PerformanceID))));
					goto IL_01ac;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CDiaryCultivation)(this)).ScheduleSubType))));
					goto IL_00dd;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((CDiaryCultivation)(this)).ScheduleType));
					goto IL_0339;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CDiaryCultivation)(this)).WeatherID))));
					goto IL_02e6;
				case 1:
					if (((CDiaryCultivation)(this)).Priority != 0)
					{
						num = 19;
						continue;
					}
					goto IL_0164;
				case 6:
					if (((CDiaryCultivation)(this)).ScheduleJoin != EDiaryScheduleJoin.None)
					{
						num = 12;
						continue;
					}
					goto IL_00e8;
				case 5:
					if (((CDiaryCultivation)(this)).PerformanceID != 0)
					{
						num = 16;
						continue;
					}
					goto IL_01ac;
				case 15:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CDiaryCultivation)(this)).DiaryID))));
					goto IL_039c;
				case 11:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((CDiaryCultivation)(this)).IpId))))));
					goto IL_02f1;
				case 8:
					if (((CDiaryCultivation)(this)).RegionID != 0)
					{
						num = 10;
						continue;
					}
					goto IL_032e;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CDiaryCultivation)(this)).DiaryID != 0)
					{
						num = 15;
						continue;
					}
					goto IL_039c;
				case 18:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					num2 += ((RepeatedField<DiaryTextItem>)(textList_)).CalculateSize((FieldCodec<DiaryTextItem>)(_repeated_textList_codec));
					if (_unknownFields != null)
					{
						num = 18;
						continue;
					}
					break;
				case 20:
					if (((CDiaryCultivation)(this)).ScheduleResult != EDiaryScheduleResult.None)
					{
						num = 0;
						continue;
					}
					goto IL_03b9;
				case 17:
					if (((CDiaryCultivation)(this)).ScheduleSubType != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00dd;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((CDiaryCultivation)(this)).ScheduleResult));
					goto IL_03b9;
				case 12:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((CDiaryCultivation)(this)).ScheduleJoin));
					goto IL_00e8;
				case 13:
					if (((CDiaryCultivation)(this)).ScheduleType != ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 3;
						continue;
					}
					goto IL_0339;
				case 10:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CDiaryCultivation)(this)).RegionID))));
					goto IL_032e;
				case 19:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CDiaryCultivation)(this)).Priority));
					goto IL_0164;
				case 14:
					if (((CDiaryCultivation)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 11;
						continue;
					}
					goto IL_02f1;
				case 21:
					{
						if (((CDiaryCultivation)(this)).WeatherID != 0)
						{
							num = 4;
							continue;
						}
						goto IL_02e6;
					}
					IL_01ac:
					num = 8;
					continue;
					IL_0164:
					num = 13;
					continue;
					IL_02e6:
					num = 20;
					continue;
					IL_03b9:
					num = 6;
					continue;
					IL_0339:
					num = 17;
					continue;
					IL_032e:
					num = 21;
					continue;
					IL_02f1:
					num = 5;
					continue;
					IL_039c:
					num = 1;
					continue;
					IL_00dd:
					num = 14;
					continue;
					IL_00e8:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CDiaryCultivation other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1018_default;
			__obf_state_1018_20:
				if (((CDiaryCultivation)(other)).ScheduleSubType != 0)
				{
					goto __obf_state_1018_17;
				}
				goto IL_0296;
			__obf_state_1018_1:
				if (((CDiaryCultivation)(other)).PerformanceID != 0)
				{
					goto __obf_state_1018_18;
				}
				goto IL_00b2;
			__obf_state_1018_2:
				((CDiaryCultivation)(this)).RegionID = (((CDiaryCultivation)(other)).RegionID);
				goto IL_0141;
			__obf_state_1018_5:
				if (((CDiaryCultivation)(other)).ScheduleType != ECharacterScheduleType.EmptyPlaceholder)
				{
					goto __obf_state_1018_9;
				}
				goto IL_02bc;
			__obf_state_1018_12:
				if (((CDiaryCultivation)(other)).ScheduleJoin != EDiaryScheduleJoin.None)
				{
					goto __obf_state_1018_15;
				}
				goto IL_02c7;
			__obf_state_1018_9:
				((CDiaryCultivation)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)((int)((CDiaryCultivation)(other)).ScheduleType);
				goto IL_02bc;
			__obf_state_1018_0:
				((CDiaryCultivation)(this)).ScheduleResult = (Cfg.Cultivation.EDiaryScheduleResult)((int)((CDiaryCultivation)(other)).ScheduleResult);
				goto IL_00bd;
			__obf_state_1018_15:
				((CDiaryCultivation)(this)).ScheduleJoin = (Cfg.Cultivation.EDiaryScheduleJoin)((int)((CDiaryCultivation)(other)).ScheduleJoin);
				goto IL_02c7;
			__obf_state_1018_17:
				((CDiaryCultivation)(this)).ScheduleSubType = (((CDiaryCultivation)(other)).ScheduleSubType);
				goto IL_0296;
			__obf_state_1018_11:
				if (((CDiaryCultivation)(other)).ScheduleResult != EDiaryScheduleResult.None)
				{
					goto __obf_state_1018_0;
				}
				goto IL_00bd;
			__obf_state_1018_8:
				((CDiaryCultivation)(this)).WeatherID = (((CDiaryCultivation)(other)).WeatherID);
				goto IL_00de;
			__obf_state_1018_14:
				if (((CDiaryCultivation)(other)).RegionID != 0)
				{
					goto __obf_state_1018_2;
				}
				goto IL_0141;
			__obf_state_1018_13:
				((CDiaryCultivation)(this)).Priority = (((CDiaryCultivation)(other)).Priority);
				goto IL_0280;
			__obf_state_1018_10:
				((CDiaryCultivation)(this)).DiaryID = (((CDiaryCultivation)(other)).DiaryID);
				goto IL_028b;
			__obf_state_1018_default:
				if (((CDiaryCultivation)(other)).DiaryID != 0)
				{
					goto __obf_state_1018_10;
				}
				goto IL_028b;
			__obf_state_1018_4:
				if (((CDiaryCultivation)(other)).WeatherID != 0)
				{
					goto __obf_state_1018_8;
				}
				goto IL_00de;
			__obf_state_1018_3:
				((CDiaryCultivation)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((CDiaryCultivation)(other)).IpId);
				goto IL_00c8;
			__obf_state_1018_18:
				((CDiaryCultivation)(this)).PerformanceID = (((CDiaryCultivation)(other)).PerformanceID);
				goto IL_00b2;
			__obf_state_1018_7:
				if (((CDiaryCultivation)(other)).Priority != 0)
				{
					goto __obf_state_1018_13;
				}
				goto IL_0280;
			__obf_state_1018_6:
				if (((CDiaryCultivation)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1018_3;
				}
				goto IL_00c8;
			__obf_state_1018_16:
				{
					((RepeatedField<DiaryTextItem>)(textList_)).Add((IEnumerable<DiaryTextItem>)(other.textList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_02bc:
				goto __obf_state_1018_20;
			IL_00c8:
				goto __obf_state_1018_1;
			IL_0141:
				goto __obf_state_1018_4;
			IL_028b:
				goto __obf_state_1018_7;
			IL_0280:
				goto __obf_state_1018_5;
			IL_00de:
				goto __obf_state_1018_11;
			IL_0296:
				goto __obf_state_1018_6;
			IL_00bd:
				goto __obf_state_1018_12;
			IL_00b2:
				goto __obf_state_1018_14;
			IL_02c7:
				goto __obf_state_1018_16;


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
				int num = 17;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 > (uint)(40)) ? 12 : 25);
						continue;
					case 16:
						((CDiaryCultivation)(this)).PerformanceID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						if (num2 != (uint)16)
						{
							goto IL_00de;
						}
						num = 8;
						continue;
					case 7:
						((CDiaryCultivation)(this)).ScheduleJoin = (Cfg.Cultivation.EDiaryScheduleJoin)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 1:
						((RepeatedField<DiaryTextItem>)(textList_)).AddEntriesFrom(ref input, (FieldCodec<DiaryTextItem>)(_repeated_textList_codec));
						break;
					case 18:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 12:
						num = ((num2 <= (uint)64) ? 3 : 20);
						continue;
					case 14:
						num = ((num2 == (uint)80) ? 7 : 22);
						continue;
					case 26:
						if (num2 != (uint)(40))
						{
							goto IL_00de;
						}
						num = 21;
						continue;
					case 25:
						num = ((num2 > (uint)16) ? 6 : 2);
						continue;
					case 10:
						((CDiaryCultivation)(this)).ScheduleSubType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((CDiaryCultivation)(this)).ScheduleResult = (Cfg.Cultivation.EDiaryScheduleResult)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						((CDiaryCultivation)(this)).WeatherID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						((CDiaryCultivation)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 22:
						if (num2 == (uint)90)
						{
							num = 1;
							continue;
						}
						goto IL_00de;
					case 2:
						num = ((num2 == (uint)8) ? 24 : 19);
						continue;
					case 13:
						num = ((num2 != (uint)32) ? 26 : 10);
						continue;
					case 8:
						((CDiaryCultivation)(this)).Priority = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						if (num2 == (uint)64)
						{
							num = 0;
							continue;
						}
						goto IL_00de;
					case 5:
						num = ((num2 != (uint)56) ? 11 : 23);
						continue;
					case 3:
						num = ((num2 == (uint)(2107430259 ^ 0x7D9CD543)) ? 16 : 5);
						continue;
					case 23:
						((CDiaryCultivation)(this)).RegionID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((CDiaryCultivation)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 17:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 15;
							continue;
						}
						return;
					case 20:
						num = ((num2 == (uint)72) ? 4 : 14);
						continue;
					case 24:
						((CDiaryCultivation)(this)).DiaryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						{
							num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 9 : 13);
							continue;
						}
						IL_00de:
						num = 18;
						continue;
					}
					break;
				}
			}
		}
	}
}
