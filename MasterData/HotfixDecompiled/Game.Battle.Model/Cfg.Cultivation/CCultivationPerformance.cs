namespace Cfg.Cultivation
{
	public sealed class CCultivationPerformance : IMessage<CCultivationPerformance>, IMessage, IEquatable<CCultivationPerformance>, IDeepCloneable<CCultivationPerformance>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationPerformance> _parser = new MessageParser<CCultivationPerformance>(() => new CCultivationPerformance());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int TypeFieldNumber = 2;

		private ECharacterScheduleType type_;

		public const int SubTypeFieldNumber = 3;

		private int subType_;

		public const int LiveIDListFieldNumber = 4;

		private static readonly FieldCodec<int> _repeated_liveIDList_codec = FieldCodec.ForInt32(((uint)34));

		private readonly RepeatedField<int> liveIDList_ = new RepeatedField<int>();

		public const int BasicStoryListFieldNumber = 5;

		private static readonly FieldCodec<ScheduleStory> _repeated_basicStoryList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-890109571), (890109613))), (MessageParser<ScheduleStory>)(ScheduleStory.Parser));

		private readonly RepeatedField<ScheduleStory> basicStoryList_ = new RepeatedField<ScheduleStory>();

		public const int AdvancedStoryListFieldNumber = 6;

		private static readonly FieldCodec<ScheduleStory> _repeated_advancedStoryList_codec = FieldCodec.ForMessage(((uint)(50)), (MessageParser<ScheduleStory>)(ScheduleStory.Parser));

		private readonly RepeatedField<ScheduleStory> advancedStoryList_ = new RepeatedField<ScheduleStory>();

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationPerformance> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[21];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CCultivationPerformance.Descriptor;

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
		public ECharacterScheduleType Type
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
		public int SubType
		{
			get
			{
				return subType_;
			}
			set
			{
				subType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> LiveIDList => liveIDList_;

		[DebuggerNonUserCode]
		public RepeatedField<ScheduleStory> BasicStoryList => basicStoryList_;

		[DebuggerNonUserCode]
		public RepeatedField<ScheduleStory> AdvancedStoryList => advancedStoryList_;

		[DebuggerNonUserCode]
		public CCultivationPerformance()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationPerformance(CCultivationPerformance other)
			: this()
		{
			iD_ = other.iD_;
			type_ = other.type_;
			subType_ = other.subType_;
			liveIDList_ = ((RepeatedField<int>)(other.liveIDList_)).Clone();
			basicStoryList_ = ((RepeatedField<ScheduleStory>)(other.basicStoryList_)).Clone();
			advancedStoryList_ = ((RepeatedField<ScheduleStory>)(other.advancedStoryList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationPerformance Clone()
		{
			return new CCultivationPerformance(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CCultivationPerformance)(this)).Equals((CCultivationPerformance)(other as CCultivationPerformance));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationPerformance other)
		{
			int num = ((other == null) ? 2 : 14);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 12:
					num = (((RepeatedField<ScheduleStory>)(basicStoryList_)).Equals((RepeatedField<ScheduleStory>)(other.basicStoryList_)) ? 13 : 0);
					break;
				case 15:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 13:
					num = ((!((RepeatedField<ScheduleStory>)(advancedStoryList_)).Equals((RepeatedField<ScheduleStory>)(other.advancedStoryList_))) ? 3 : 1);
					break;
				case 0:
					return (byte)(0) != 0;
				case 11:
					num = ((((CCultivationPerformance)(this)).SubType != ((CCultivationPerformance)(other)).SubType) ? 5 : 6);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((((CCultivationPerformance)(this)).ID != ((CCultivationPerformance)(other)).ID) ? 9 : 4);
					break;
				case 14:
					num = ((other == this) ? 10 : 8);
					break;
				case 4:
					num = ((((CCultivationPerformance)(this)).Type != ((CCultivationPerformance)(other)).Type) ? 7 : 11);
					break;
				case 6:
					num = (((RepeatedField<int>)(liveIDList_)).Equals((RepeatedField<int>)(other.liveIDList_)) ? 12 : 15);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= ((CCultivationPerformance)(this)).Type.GetHashCode();
					goto IL_016b;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 ^= liveIDList_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (basicStoryList_.GetHashCode()));
					num2 = ExprUtility.Xor((num2), (advancedStoryList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					if (((CCultivationPerformance)(this)).SubType != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00f3;
				case 6:
					if (((CCultivationPerformance)(this)).Type != ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 1;
						continue;
					}
					goto IL_016b;
				default:
					num2 = 1;
					if (((CCultivationPerformance)(this)).ID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00dd;
				case 4:
					num2 = ExprUtility.Xor((num2), (((CCultivationPerformance)(this)).ID.GetHashCode()));
					goto IL_00dd;
				case 7:
					{
						num2 ^= ((CCultivationPerformance)(this)).SubType.GetHashCode();
						goto IL_00f3;
					}
					IL_016b:
					num = 3;
					continue;
					IL_00dd:
					num = 6;
					continue;
					IL_00f3:
					num = 0;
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
						goto __obf_state_943_default;
			__obf_state_943_5:
				((RepeatedField<int>)(liveIDList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_liveIDList_codec));
				((RepeatedField<ScheduleStory>)(basicStoryList_)).WriteTo(ref output, (FieldCodec<ScheduleStory>)(_repeated_basicStoryList_codec));
				((RepeatedField<ScheduleStory>)(advancedStoryList_)).WriteTo(ref output, (FieldCodec<ScheduleStory>)(_repeated_advancedStoryList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_943_0;
				}
				return;
			__obf_state_943_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_943_1:
				if (((CCultivationPerformance)(this)).Type != ECharacterScheduleType.EmptyPlaceholder)
				{
					goto __obf_state_943_2;
				}
				goto IL_00df;
			__obf_state_943_default:
				if (((CCultivationPerformance)(this)).ID != 0)
				{
					goto __obf_state_943_3;
				}
				goto IL_00a4;
			__obf_state_943_6:
				if (((CCultivationPerformance)(this)).SubType != 0)
				{
					goto __obf_state_943_7;
				}
				goto IL_0083;
			__obf_state_943_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationPerformance)(this)).ID));
				goto IL_00a4;
			__obf_state_943_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CCultivationPerformance)(this)).Type));
				goto IL_00df;
			__obf_state_943_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationPerformance)(this)).SubType));
					goto IL_0083;
				}
			IL_00df:
				goto __obf_state_943_6;
			IL_0083:
				goto __obf_state_943_5;
			IL_00a4:
				goto __obf_state_943_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CCultivationPerformance)(this)).SubType));
					goto IL_01aa;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 6:
					if (((CCultivationPerformance)(this)).SubType != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01aa;
				case 4:
					num2 += ((RepeatedField<int>)(liveIDList_)).CalculateSize((FieldCodec<int>)(_repeated_liveIDList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<ScheduleStory>)(basicStoryList_)).CalculateSize((FieldCodec<ScheduleStory>)(_repeated_basicStoryList_codec))));
					num2 += ((RepeatedField<ScheduleStory>)(advancedStoryList_)).CalculateSize((FieldCodec<ScheduleStory>)(_repeated_advancedStoryList_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CCultivationPerformance)(this)).ID));
					goto IL_014f;
				default:
					num2 = 0;
					if (((CCultivationPerformance)(this)).ID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_014f;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((CCultivationPerformance)(this)).Type))))));
					goto IL_008f;
				case 5:
					{
						if (((CCultivationPerformance)(this)).Type != ECharacterScheduleType.EmptyPlaceholder)
						{
							num = 2;
							continue;
						}
						goto IL_008f;
					}
					IL_01aa:
					num = 4;
					continue;
					IL_008f:
					num = 6;
					continue;
					IL_014f:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationPerformance other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_944_default;
			__obf_state_944_4:
				((CCultivationPerformance)(this)).ID = (((CCultivationPerformance)(other)).ID);
				goto IL_002f;
			__obf_state_944_0:
				((CCultivationPerformance)(this)).SubType = (((CCultivationPerformance)(other)).SubType);
				goto IL_00a0;
			__obf_state_944_2:
				if (((CCultivationPerformance)(other)).SubType != 0)
				{
					goto __obf_state_944_0;
				}
				goto IL_00a0;
			__obf_state_944_default:
				if (((CCultivationPerformance)(other)).ID != 0)
				{
					goto __obf_state_944_4;
				}
				goto IL_002f;
			__obf_state_944_3:
				((CCultivationPerformance)(this)).Type = (Cfg.Cultivation.ECharacterScheduleType)((int)((CCultivationPerformance)(other)).Type);
				goto IL_0095;
			__obf_state_944_5:
				if (((CCultivationPerformance)(other)).Type != ECharacterScheduleType.EmptyPlaceholder)
				{
					goto __obf_state_944_3;
				}
				goto IL_0095;
			__obf_state_944_1:
				{
					((RepeatedField<int>)(liveIDList_)).Add((IEnumerable<int>)(other.liveIDList_));
					((RepeatedField<ScheduleStory>)(basicStoryList_)).Add((IEnumerable<ScheduleStory>)(other.basicStoryList_));
					((RepeatedField<ScheduleStory>)(advancedStoryList_)).Add((IEnumerable<ScheduleStory>)(other.advancedStoryList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00a0:
				goto __obf_state_944_1;
			IL_0095:
				goto __obf_state_944_2;
			IL_002f:
				goto __obf_state_944_5;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 15:
						((CCultivationPerformance)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)ExprUtility.Add((-890109571), (890109613))) ? 2 : 12);
						continue;
					case 5:
						((RepeatedField<ScheduleStory>)(advancedStoryList_)).AddEntriesFrom(ref input, (FieldCodec<ScheduleStory>)(_repeated_advancedStoryList_codec));
						break;
					case 12:
						((RepeatedField<ScheduleStory>)(basicStoryList_)).AddEntriesFrom(ref input, (FieldCodec<ScheduleStory>)(_repeated_basicStoryList_codec));
						break;
					case 6:
						num = ((num2 != (uint)16) ? 9 : 10);
						continue;
					case 14:
						num = ((num2 == (uint)8) ? 15 : 6);
						continue;
					case 7:
						num = ((num2 <= (uint)34) ? 11 : 0);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 16;
							continue;
						}
						return;
					case 2:
						if (num2 == (uint)(50))
						{
							num = 5;
							continue;
						}
						goto IL_00bc;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 10:
						((CCultivationPerformance)(this)).Type = (Cfg.Cultivation.ECharacterScheduleType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 3:
						if (num2 != (uint)34)
						{
							goto IL_00bc;
						}
						goto IL_015b;
					case 11:
						if (num2 != (uint)32)
						{
							num = 3;
							continue;
						}
						goto IL_015b;
					case 1:
						((RepeatedField<int>)(liveIDList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_liveIDList_codec));
						break;
					case 9:
						if (num2 != (uint)(24))
						{
							goto IL_00bc;
						}
						num = 13;
						continue;
					case 13:
						((CCultivationPerformance)(this)).SubType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						{
							num = ((num2 <= (uint)(24)) ? 14 : 7);
							continue;
						}
						IL_015b:
						num = 1;
						continue;
						IL_00bc:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
