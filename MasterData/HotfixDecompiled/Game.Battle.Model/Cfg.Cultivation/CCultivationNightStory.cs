namespace Cfg.Cultivation
{
	public sealed class CCultivationNightStory : IMessage<CCultivationNightStory>, IMessage, IEquatable<CCultivationNightStory>, IDeepCloneable<CCultivationNightStory>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationNightStory> _parser = new MessageParser<CCultivationNightStory>(() => new CCultivationNightStory());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleIDFieldNumber = 1;

		private int scheduleID_;

		public const int CharacterStoryMapFieldNumber = 2;

		private static readonly FieldCodec<NightChatStory> _repeated_characterStoryMap_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<NightChatStory>)(NightChatStory.Parser));

		private readonly RepeatedField<NightChatStory> characterStoryMap_ = new RepeatedField<NightChatStory>();

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationNightStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[ExprUtility.Add((-603827156), (603827175))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CCultivationNightStory.Descriptor;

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
		public RepeatedField<NightChatStory> CharacterStoryMap => characterStoryMap_;

		[DebuggerNonUserCode]
		public CCultivationNightStory()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationNightStory(CCultivationNightStory other)
			: this()
		{
			scheduleID_ = other.scheduleID_;
			characterStoryMap_ = ((RepeatedField<NightChatStory>)(other.characterStoryMap_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationNightStory Clone()
		{
			return new CCultivationNightStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CCultivationNightStory)(this)).Equals((CCultivationNightStory)(other as CCultivationNightStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationNightStory other)
		{
			int num = ((other == null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 4:
					num = (((RepeatedField<NightChatStory>)(characterStoryMap_)).Equals((RepeatedField<NightChatStory>)(other.characterStoryMap_)) ? 6 : 3);
					break;
				case 3:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 1 : 7);
					break;
				case 7:
					num = ((((CCultivationNightStory)(this)).ScheduleID == ((CCultivationNightStory)(other)).ScheduleID) ? 4 : 0);
					break;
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
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CCultivationNightStory)(this)).ScheduleID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_008b;
				case 2:
					num2 = ExprUtility.Xor((num2), (((CCultivationNightStory)(this)).ScheduleID.GetHashCode()));
					goto IL_008b;
				case 3:
					{
						num2 ^= characterStoryMap_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_008b:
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
						goto __obf_state_939_default;
			__obf_state_939_default:
				if (((CCultivationNightStory)(this)).ScheduleID != 0)
				{
					goto __obf_state_939_2;
				}
				goto IL_0080;
			__obf_state_939_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_939_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationNightStory)(this)).ScheduleID));
				goto IL_0080;
			__obf_state_939_3:
				{
					((RepeatedField<NightChatStory>)(characterStoryMap_)).WriteTo(ref output, (FieldCodec<NightChatStory>)(_repeated_characterStoryMap_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_939_0;
					}
					return;
				}
			IL_0080:
				goto __obf_state_939_3;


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
				case 3:
					num2 = ExprUtility.Add((num2), (((RepeatedField<NightChatStory>)(characterStoryMap_)).CalculateSize((FieldCodec<NightChatStory>)(_repeated_characterStoryMap_codec))));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CCultivationNightStory)(this)).ScheduleID))));
					goto IL_0021;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = 0;
						if (((CCultivationNightStory)(this)).ScheduleID != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0021;
					}
					IL_0021:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationNightStory other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_940_default;
			__obf_state_940_0:
				((CCultivationNightStory)(this)).ScheduleID = (((CCultivationNightStory)(other)).ScheduleID);
				goto IL_0041;
			__obf_state_940_default:
				if (((CCultivationNightStory)(other)).ScheduleID != 0)
				{
					goto __obf_state_940_0;
				}
				goto IL_0041;
			__obf_state_940_2:
				{
					((RepeatedField<NightChatStory>)(characterStoryMap_)).Add((IEnumerable<NightChatStory>)(other.characterStoryMap_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0041:
				goto __obf_state_940_2;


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
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 4:
						((RepeatedField<NightChatStory>)(characterStoryMap_)).AddEntriesFrom(ref input, (FieldCodec<NightChatStory>)(_repeated_characterStoryMap_codec));
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 1);
						continue;
					case 0:
						num = ((num2 == (uint)18) ? 4 : 5);
						continue;
					case 1:
						((CCultivationNightStory)(this)).ScheduleID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
