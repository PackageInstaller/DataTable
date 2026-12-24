namespace Cfg.Cultivation
{
	public sealed class CCultivationStory : IMessage<CCultivationStory>, IMessage, IEquatable<CCultivationStory>, IDeepCloneable<CCultivationStory>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationStory> _parser = new MessageParser<CCultivationStory>(() => new CCultivationStory());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int ScheduleListFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_scheduleList_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> scheduleList_ = new RepeatedField<int>();

		public const int ScriptIDFieldNumber = 3;

		private int scriptID_;

		public const int ForbidScheduleListFieldNumber = 4;

		private static readonly FieldCodec<int> _repeated_forbidScheduleList_codec = FieldCodec.ForInt32(((uint)34));

		private readonly RepeatedField<int> forbidScheduleList_ = new RepeatedField<int>();

		public const int TypeFieldNumber = 5;

		private EScheduleStageType type_;

		public const int NormalStoryListFieldNumber = 6;

		private static readonly FieldCodec<NormalStroy> _repeated_normalStoryList_codec = FieldCodec.ForMessage(((uint)(50)), (MessageParser<NormalStroy>)(NormalStroy.Parser));

		private readonly RepeatedField<NormalStroy> normalStoryList_ = new RepeatedField<NormalStroy>();

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[56];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CCultivationStory.Descriptor;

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
		public RepeatedField<int> ScheduleList => scheduleList_;

		[DebuggerNonUserCode]
		public int ScriptID
		{
			get
			{
				return scriptID_;
			}
			set
			{
				scriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> ForbidScheduleList => forbidScheduleList_;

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
		public RepeatedField<NormalStroy> NormalStoryList => normalStoryList_;

		[DebuggerNonUserCode]
		public CCultivationStory()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationStory(CCultivationStory other)
			: this()
		{
			iD_ = other.iD_;
			scheduleList_ = ((RepeatedField<int>)(other.scheduleList_)).Clone();
			scriptID_ = other.scriptID_;
			forbidScheduleList_ = ((RepeatedField<int>)(other.forbidScheduleList_)).Clone();
			type_ = other.type_;
			normalStoryList_ = ((RepeatedField<NormalStroy>)(other.normalStoryList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationStory Clone()
		{
			return new CCultivationStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CCultivationStory)(this)).Equals((CCultivationStory)(other as CCultivationStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationStory other)
		{
			int num = ((other != null) ? 0 : 15);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 13 : 2);
					break;
				case 14:
					num = (((RepeatedField<int>)(forbidScheduleList_)).Equals((RepeatedField<int>)(other.forbidScheduleList_)) ? 10 : 6);
					break;
				case 2:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				case 10:
					num = ((((CCultivationStory)(this)).Type != ((CCultivationStory)(other)).Type) ? 4 : 12);
					break;
				case 12:
					num = (((RepeatedField<NormalStroy>)(normalStoryList_)).Equals((RepeatedField<NormalStroy>)(other.normalStoryList_)) ? 8 : 1);
					break;
				case 5:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 11:
					num = ((!((RepeatedField<int>)(scheduleList_)).Equals((RepeatedField<int>)(other.scheduleList_))) ? 5 : 3);
					break;
				case 13:
					num = ((((CCultivationStory)(this)).ID == ((CCultivationStory)(other)).ID) ? 11 : 7);
					break;
				case 3:
					num = ((((CCultivationStory)(this)).ScriptID == ((CCultivationStory)(other)).ScriptID) ? 14 : 9);
					break;
				case 8:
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CCultivationStory)(this)).ID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00e1;
				case 4:
					num2 ^= ((CCultivationStory)(this)).ScriptID.GetHashCode();
					goto IL_0114;
				case 6:
					num2 ^= ((CCultivationStory)(this)).Type.GetHashCode();
					goto IL_0058;
				case 7:
					num2 ^= forbidScheduleList_.GetHashCode();
					if (((CCultivationStory)(this)).Type != EScheduleStageType.EmptyPlaceholder)
					{
						num = 6;
						continue;
					}
					goto IL_0058;
				case 0:
					num2 ^= ((CCultivationStory)(this)).ID.GetHashCode();
					goto IL_00e1;
				case 1:
					num2 ^= scheduleList_.GetHashCode();
					if (((CCultivationStory)(this)).ScriptID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0114;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					{
						num2 ^= normalStoryList_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0114:
					num = 7;
					continue;
					IL_00e1:
					num = 1;
					continue;
					IL_0058:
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
						goto __obf_state_1007_default;
			__obf_state_1007_1:
				((RepeatedField<int>)(scheduleList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_scheduleList_codec));
				if (((CCultivationStory)(this)).ScriptID != 0)
				{
					goto __obf_state_1007_6;
				}
				goto IL_011c;
			__obf_state_1007_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationStory)(this)).ScriptID));
				goto IL_011c;
			__obf_state_1007_default:
				if (((CCultivationStory)(this)).ID != 0)
				{
					goto __obf_state_1007_5;
				}
				goto IL_00b7;
			__obf_state_1007_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1007_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CCultivationStory)(this)).Type));
				goto IL_00e3;
			__obf_state_1007_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationStory)(this)).ID));
				goto IL_00b7;
			__obf_state_1007_7:
				((RepeatedField<int>)(forbidScheduleList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_forbidScheduleList_codec));
				if (((CCultivationStory)(this)).Type != EScheduleStageType.EmptyPlaceholder)
				{
					goto __obf_state_1007_0;
				}
				goto IL_00e3;
			__obf_state_1007_2:
				{
					((RepeatedField<NormalStroy>)(normalStoryList_)).WriteTo(ref output, (FieldCodec<NormalStroy>)(_repeated_normalStoryList_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_1007_4;
					}
					return;
				}
			IL_00e3:
				goto __obf_state_1007_2;
			IL_011c:
				goto __obf_state_1007_7;
			IL_00b7:
				goto __obf_state_1007_1;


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
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CCultivationStory)(this)).ID));
					goto IL_0049;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CCultivationStory)(this)).ScriptID));
					goto IL_0059;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((CCultivationStory)(this)).Type));
					goto IL_0092;
				case 1:
					num2 += ((RepeatedField<NormalStroy>)(normalStoryList_)).CalculateSize((FieldCodec<NormalStroy>)(_repeated_normalStoryList_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(forbidScheduleList_)).CalculateSize((FieldCodec<int>)(_repeated_forbidScheduleList_codec))));
					if (((CCultivationStory)(this)).Type != EScheduleStageType.EmptyPlaceholder)
					{
						num = 0;
						continue;
					}
					goto IL_0092;
				case 2:
					num2 += ((RepeatedField<int>)(scheduleList_)).CalculateSize((FieldCodec<int>)(_repeated_scheduleList_codec));
					if (((CCultivationStory)(this)).ScriptID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0059;
				default:
					{
						num2 = 0;
						if (((CCultivationStory)(this)).ID != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0049;
					}
					IL_0059:
					num = 4;
					continue;
					IL_0049:
					num = 2;
					continue;
					IL_0092:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationStory other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1008_default;
			__obf_state_1008_1:
				((RepeatedField<int>)(forbidScheduleList_)).Add((IEnumerable<int>)(other.forbidScheduleList_));
				if (((CCultivationStory)(other)).Type != EScheduleStageType.EmptyPlaceholder)
				{
					goto __obf_state_1008_6;
				}
				goto IL_0097;
			__obf_state_1008_6:
				((CCultivationStory)(this)).Type = (Cfg.Cultivation.EScheduleStageType)((int)((CCultivationStory)(other)).Type);
				goto IL_0097;
			__obf_state_1008_5:
				((RepeatedField<int>)(scheduleList_)).Add((IEnumerable<int>)(other.scheduleList_));
				if (((CCultivationStory)(other)).ScriptID != 0)
				{
					goto __obf_state_1008_2;
				}
				goto IL_00c5;
			__obf_state_1008_2:
				((CCultivationStory)(this)).ScriptID = (((CCultivationStory)(other)).ScriptID);
				goto IL_00c5;
			__obf_state_1008_default:
				if (((CCultivationStory)(other)).ID != 0)
				{
					goto __obf_state_1008_3;
				}
				goto IL_011e;
			__obf_state_1008_3:
				((CCultivationStory)(this)).ID = (((CCultivationStory)(other)).ID);
				goto IL_011e;
			__obf_state_1008_0:
				{
					((RepeatedField<NormalStroy>)(normalStoryList_)).Add((IEnumerable<NormalStroy>)(other.normalStoryList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_011e:
				goto __obf_state_1008_5;
			IL_0097:
				goto __obf_state_1008_0;
			IL_00c5:
				goto __obf_state_1008_1;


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
				int num = 16;
				while (true)
				{
					switch (num)
					{
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						((RepeatedField<NormalStroy>)(normalStoryList_)).AddEntriesFrom(ref input, (FieldCodec<NormalStroy>)(_repeated_normalStoryList_codec));
						break;
					case 4:
						((RepeatedField<int>)(forbidScheduleList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_forbidScheduleList_codec));
						break;
					case 0:
						if (num2 != (uint)(50))
						{
							goto IL_0274;
						}
						num = 7;
						continue;
					case 15:
						num = ((num2 <= (uint)16) ? 17 : 18);
						continue;
					case 17:
						num = ((num2 != (uint)8) ? 12 : 8);
						continue;
					case 12:
						if (num2 == (uint)16)
						{
							goto IL_0062;
						}
						goto IL_0274;
					case 13:
						((CCultivationStory)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((CCultivationStory)(this)).Type = (Cfg.Cultivation.EScheduleStageType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 1:
						num = ((num2 == (uint)ExprUtility.Add((878968331), (-878968291))) ? 2 : 0);
						continue;
					case 16:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 9:
						if (num2 == (uint)34)
						{
							goto IL_01c0;
						}
						goto IL_0274;
					case 14:
						num = ((num2 > (uint)34) ? 1 : 11);
						continue;
					case 11:
						if (num2 != (uint)32)
						{
							num = 9;
							continue;
						}
						goto IL_01c0;
					case 8:
						((CCultivationStory)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						if (num2 != (uint)(24))
						{
							goto IL_0274;
						}
						num = 13;
						continue;
					case 18:
						if (num2 != (uint)18)
						{
							num = 10;
							continue;
						}
						goto IL_0062;
					default:
						num = ((num2 > (uint)(24)) ? 14 : 15);
						continue;
					case 3:
						{
							((RepeatedField<int>)(scheduleList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_scheduleList_codec));
							break;
						}
						IL_0062:
						num = 3;
						continue;
						IL_0274:
						num = 6;
						continue;
						IL_01c0:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
