namespace Cfg.Cultivation
{
	public sealed class CCultivationBubbleStory : IMessage<CCultivationBubbleStory>, IMessage, IEquatable<CCultivationBubbleStory>, IDeepCloneable<CCultivationBubbleStory>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationBubbleStory> _parser = new MessageParser<CCultivationBubbleStory>(() => new CCultivationBubbleStory());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int ScheduleIDFieldNumber = 2;

		private int scheduleID_;

		public const int ScheduleIDListFieldNumber = 3;

		private static readonly FieldCodec<int> _repeated_scheduleIDList_codec = FieldCodec.ForInt32(((uint)(26)));

		private readonly RepeatedField<int> scheduleIDList_ = new RepeatedField<int>();

		public const int TypeFieldNumber = 4;

		private EScheduleStageType type_;

		public const int BubbleStoryListFieldNumber = 5;

		private static readonly FieldCodec<BubbleStory> _repeated_bubbleStoryList_codec = FieldCodec.ForMessage(((uint)(42)), (MessageParser<Cfg.Cultivation.BubbleStory>)(Cfg.Cultivation.BubbleStory.Parser));

		private readonly RepeatedField<BubbleStory> bubbleStoryList_ = new RepeatedField<BubbleStory>();

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationBubbleStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.CCultivationBubbleStory.Descriptor;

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
		public int ScheduleID
		{
			get
			{
				return scheduleID_;
			}
			set
			{
				scheduleID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> ScheduleIDList => scheduleIDList_;

		[DebuggerNonUserCode]
		public EScheduleStageType Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<BubbleStory> BubbleStoryList => bubbleStoryList_;

		[DebuggerNonUserCode]
		public CCultivationBubbleStory()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationBubbleStory(CCultivationBubbleStory other)
			: this()
		{
			iD_ = other.iD_;
			scheduleID_ = other.scheduleID_;
			scheduleIDList_ = ((RepeatedField<int>)(other.scheduleIDList_)).Clone();
			type_ = other.type_;
			bubbleStoryList_ = ((RepeatedField<Cfg.Cultivation.BubbleStory>)(other.bubbleStoryList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationBubbleStory Clone()
		{
			return new CCultivationBubbleStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.CCultivationBubbleStory)(this)).Equals((Cfg.Cultivation.CCultivationBubbleStory)(other as CCultivationBubbleStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationBubbleStory other)
		{
			int num = ((other != null) ? 12 : 9);
			while (true)
			{
				switch (num)
				{
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
					num = ((((Cfg.Cultivation.CCultivationBubbleStory)(this)).ScheduleID != ((Cfg.Cultivation.CCultivationBubbleStory)(other)).ScheduleID) ? 5 : 11);
					break;
				case 5:
					return (byte)(0) != 0;
				case 11:
					num = (((RepeatedField<int>)(scheduleIDList_)).Equals((RepeatedField<int>)(other.scheduleIDList_)) ? 3 : 10);
					break;
				case 13:
					num = (((RepeatedField<Cfg.Cultivation.BubbleStory>)(bubbleStoryList_)).Equals((RepeatedField<Cfg.Cultivation.BubbleStory>)(other.bubbleStoryList_)) ? 6 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Cultivation.CCultivationBubbleStory)(this)).Type != ((Cfg.Cultivation.CCultivationBubbleStory)(other)).Type) ? 1 : 13);
					break;
				case 7:
					num = ((((Cfg.Cultivation.CCultivationBubbleStory)(this)).ID != ((Cfg.Cultivation.CCultivationBubbleStory)(other)).ID) ? 4 : 8);
					break;
				default:
					return (byte)(0) != 0;
				case 12:
					num = ((other == this) ? 2 : 7);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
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
				default:
					num2 = 1;
					if (((Cfg.Cultivation.CCultivationBubbleStory)(this)).ID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_008c;
				case 5:
					num2 ^= ((Cfg.Cultivation.CCultivationBubbleStory)(this)).ScheduleID.GetHashCode();
					goto IL_00bc;
				case 7:
					num2 ^= bubbleStoryList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					if (((Cfg.Cultivation.CCultivationBubbleStory)(this)).ScheduleID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00bc;
				case 6:
					num2 ^= scheduleIDList_.GetHashCode();
					if (((Cfg.Cultivation.CCultivationBubbleStory)(this)).Type != EScheduleStageType.EmptyPlaceholder)
					{
						num = 0;
						continue;
					}
					goto IL_0051;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationBubbleStory)(this)).Type.GetHashCode()));
					goto IL_0051;
				case 4:
					{
						num2 ^= ((Cfg.Cultivation.CCultivationBubbleStory)(this)).ID.GetHashCode();
						goto IL_008c;
					}
					IL_00bc:
					num = 6;
					continue;
					IL_0051:
					num = 7;
					continue;
					IL_008c:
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
						goto __obf_state_905_default;
			__obf_state_905_default:
				if (((Cfg.Cultivation.CCultivationBubbleStory)(this)).ID != 0)
				{
					goto __obf_state_905_0;
				}
				goto IL_009e;
			__obf_state_905_7:
				((RepeatedField<Cfg.Cultivation.BubbleStory>)(bubbleStoryList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.BubbleStory>)(_repeated_bubbleStoryList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_905_1;
				}
				return;
			__obf_state_905_6:
				((RepeatedField<int>)(scheduleIDList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_scheduleIDList_codec));
				if (((Cfg.Cultivation.CCultivationBubbleStory)(this)).Type != EScheduleStageType.EmptyPlaceholder)
				{
					goto __obf_state_905_5;
				}
				goto IL_00ee;
			__obf_state_905_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.CCultivationBubbleStory)(this)).Type));
				goto IL_00ee;
			__obf_state_905_3:
				if (((Cfg.Cultivation.CCultivationBubbleStory)(this)).ScheduleID != 0)
				{
					goto __obf_state_905_4;
				}
				goto IL_00d1;
			__obf_state_905_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationBubbleStory)(this)).ScheduleID));
				goto IL_00d1;
			__obf_state_905_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_905_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationBubbleStory)(this)).ID));
					goto IL_009e;
				}
			IL_009e:
				goto __obf_state_905_3;
			IL_00d1:
				goto __obf_state_905_6;
			IL_00ee:
				goto __obf_state_905_7;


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
				case 6:
					num2 += ((RepeatedField<int>)(scheduleIDList_)).CalculateSize((FieldCodec<int>)(_repeated_scheduleIDList_codec));
					if (((Cfg.Cultivation.CCultivationBubbleStory)(this)).Type != EScheduleStageType.EmptyPlaceholder)
					{
						num = 2;
						continue;
					}
					goto IL_0031;
				case 7:
					if (((Cfg.Cultivation.CCultivationBubbleStory)(this)).ScheduleID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00f6;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.CCultivationBubbleStory)(this)).Type))));
					goto IL_0031;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Cultivation.CCultivationBubbleStory)(this)).ID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0039;
				case 3:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Cultivation.BubbleStory>)(bubbleStoryList_)).CalculateSize((FieldCodec<Cfg.Cultivation.BubbleStory>)(_repeated_bubbleStoryList_codec))));
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationBubbleStory)(this)).ID))))));
					goto IL_0039;
				case 0:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationBubbleStory)(this)).ScheduleID));
						goto IL_00f6;
					}
					IL_00f6:
					num = 6;
					continue;
					IL_0039:
					num = 7;
					continue;
					IL_0031:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationBubbleStory other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_906_default;
			__obf_state_906_default:
				if (((Cfg.Cultivation.CCultivationBubbleStory)(other)).ID != 0)
				{
					goto __obf_state_906_2;
				}
				goto IL_0062;
			__obf_state_906_2:
				((Cfg.Cultivation.CCultivationBubbleStory)(this)).ID = (((Cfg.Cultivation.CCultivationBubbleStory)(other)).ID);
				goto IL_0062;
			__obf_state_906_3:
				((RepeatedField<int>)(scheduleIDList_)).Add((IEnumerable<int>)(other.scheduleIDList_));
				if (((Cfg.Cultivation.CCultivationBubbleStory)(other)).Type != EScheduleStageType.EmptyPlaceholder)
				{
					goto __obf_state_906_1;
				}
				goto IL_006a;
			__obf_state_906_0:
				if (((Cfg.Cultivation.CCultivationBubbleStory)(other)).ScheduleID != 0)
				{
					goto __obf_state_906_6;
				}
				goto IL_009c;
			__obf_state_906_6:
				((Cfg.Cultivation.CCultivationBubbleStory)(this)).ScheduleID = (((Cfg.Cultivation.CCultivationBubbleStory)(other)).ScheduleID);
				goto IL_009c;
			__obf_state_906_1:
				((Cfg.Cultivation.CCultivationBubbleStory)(this)).Type = (Cfg.Cultivation.EScheduleStageType)((int)((Cfg.Cultivation.CCultivationBubbleStory)(other)).Type);
				goto IL_006a;
			__obf_state_906_4:
				{
					((RepeatedField<Cfg.Cultivation.BubbleStory>)(bubbleStoryList_)).Add((IEnumerable<Cfg.Cultivation.BubbleStory>)(other.bubbleStoryList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009c:
				goto __obf_state_906_3;
			IL_0062:
				goto __obf_state_906_0;
			IL_006a:
				goto __obf_state_906_4;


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
					case 6:
						((RepeatedField<int>)(scheduleIDList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_scheduleIDList_codec));
						break;
					case 3:
						num = ((num2 == (uint)32) ? 11 : 4);
						continue;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 9:
						if (num2 != (uint)(26))
						{
							num = 3;
							continue;
						}
						goto IL_0135;
					case 11:
						((Cfg.Cultivation.CCultivationBubbleStory)(this)).Type = (Cfg.Cultivation.EScheduleStageType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 12:
						((RepeatedField<Cfg.Cultivation.BubbleStory>)(bubbleStoryList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.BubbleStory>)(_repeated_bubbleStoryList_codec));
						break;
					default:
						num = ((num2 > (uint)(24)) ? 9 : 10);
						continue;
					case 13:
						((Cfg.Cultivation.CCultivationBubbleStory)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if (num2 == (uint)ExprUtility.Add((-890109571), (890109613)))
						{
							num = 12;
							continue;
						}
						goto IL_01a4;
					case 7:
						num = ((num2 != (uint)16) ? 5 : 0);
						continue;
					case 5:
						if (num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							goto IL_0135;
						}
						goto IL_01a4;
					case 0:
						((Cfg.Cultivation.CCultivationBubbleStory)(this)).ScheduleID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						num = ((num2 != (uint)8) ? 7 : 13);
						continue;
					case 2:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_01a4:
						num = 2;
						continue;
						IL_0135:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
