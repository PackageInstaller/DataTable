namespace Vcm.Protocol
{
	public sealed class CultivateInquiryLittleStoryInfo : IMessage<CultivateInquiryLittleStoryInfo>, IMessage, IEquatable<CultivateInquiryLittleStoryInfo>, IDeepCloneable<CultivateInquiryLittleStoryInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<CultivateInquiryLittleStoryInfo> _parser = new MessageParser<CultivateInquiryLittleStoryInfo>(() => new CultivateInquiryLittleStoryInfo());

		private UnknownFieldSet _unknownFields;

		public const int LittleIdFieldNumber = 1;

		private int littleId_;

		public const int IsCompleteFieldNumber = 2;

		private int isComplete_;

		public const int StoryStatusFieldNumber = 3;

		private int storyStatus_;

		public const int TimeLimitFieldNumber = 4;

		private int timeLimit_;

		public const int StartTimeFieldNumber = 5;

		private long startTime_;

		public const int EndTimeFieldNumber = 6;

		private long endTime_;

		public const int RemainTimeFieldNumber = 7;

		private int remainTime_;

		[DebuggerNonUserCode]
		public static MessageParser<CultivateInquiryLittleStoryInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[17];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CultivateInquiryLittleStoryInfo.Descriptor;

		[DebuggerNonUserCode]
		public int LittleId
		{
			get
			{
				return littleId_;
			}
			set
			{
				littleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsComplete
		{
			get
			{
				return isComplete_;
			}
			set
			{
				isComplete_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StoryStatus
		{
			get
			{
				return storyStatus_;
			}
			set
			{
				storyStatus_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TimeLimit
		{
			get
			{
				return timeLimit_;
			}
			set
			{
				timeLimit_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long StartTime
		{
			get
			{
				return startTime_;
			}
			set
			{
				startTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long EndTime
		{
			get
			{
				return endTime_;
			}
			set
			{
				endTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RemainTime
		{
			get
			{
				return remainTime_;
			}
			set
			{
				remainTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CultivateInquiryLittleStoryInfo()
		{
		}

		[DebuggerNonUserCode]
		public CultivateInquiryLittleStoryInfo(CultivateInquiryLittleStoryInfo other)
			: this()
		{
			littleId_ = other.littleId_;
			isComplete_ = other.isComplete_;
			storyStatus_ = other.storyStatus_;
			timeLimit_ = other.timeLimit_;
			startTime_ = other.startTime_;
			endTime_ = other.endTime_;
			remainTime_ = other.remainTime_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CultivateInquiryLittleStoryInfo Clone()
		{
			return new CultivateInquiryLittleStoryInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CultivateInquiryLittleStoryInfo)(this)).Equals((CultivateInquiryLittleStoryInfo)(other as CultivateInquiryLittleStoryInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(CultivateInquiryLittleStoryInfo other)
		{
			int num = ((other == null) ? 12 : 4);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 7:
					num = ((((CultivateInquiryLittleStoryInfo)(this)).LittleId != ((CultivateInquiryLittleStoryInfo)(other)).LittleId) ? 5 : 15);
					break;
				case 11:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 6:
					num = ((((CultivateInquiryLittleStoryInfo)(this)).EndTime == ((CultivateInquiryLittleStoryInfo)(other)).EndTime) ? 13 : 11);
					break;
				case 8:
					num = ((((CultivateInquiryLittleStoryInfo)(this)).StoryStatus != ((CultivateInquiryLittleStoryInfo)(other)).StoryStatus) ? 9 : 10);
					break;
				case 0:
					num = ((((CultivateInquiryLittleStoryInfo)(this)).StartTime == ((CultivateInquiryLittleStoryInfo)(other)).StartTime) ? 6 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				case 17:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 13:
					num = ((((CultivateInquiryLittleStoryInfo)(this)).RemainTime == ((CultivateInquiryLittleStoryInfo)(other)).RemainTime) ? 16 : 14);
					break;
				case 14:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 15:
					num = ((((CultivateInquiryLittleStoryInfo)(this)).IsComplete != ((CultivateInquiryLittleStoryInfo)(other)).IsComplete) ? 3 : 8);
					break;
				case 10:
					num = ((((CultivateInquiryLittleStoryInfo)(this)).TimeLimit != ((CultivateInquiryLittleStoryInfo)(other)).TimeLimit) ? 2 : 0);
					break;
				case 4:
					num = ((other != this) ? 7 : 17);
					break;
				case 16:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (((CultivateInquiryLittleStoryInfo)(this)).LittleId != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0194;
				case 2:
					num2 ^= ((CultivateInquiryLittleStoryInfo)(this)).StartTime.GetHashCode();
					goto IL_021d;
				case 13:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 5:
					num2 ^= ((CultivateInquiryLittleStoryInfo)(this)).IsComplete.GetHashCode();
					goto IL_01e7;
				case 3:
					num2 = ExprUtility.Xor((num2), (((CultivateInquiryLittleStoryInfo)(this)).RemainTime.GetHashCode()));
					goto IL_027e;
				case 6:
					num2 = ExprUtility.Xor((num2), (((CultivateInquiryLittleStoryInfo)(this)).TimeLimit.GetHashCode()));
					goto IL_00c0;
				case 8:
					if (((CultivateInquiryLittleStoryInfo)(this)).StartTime != 0L)
					{
						num = 2;
						continue;
					}
					goto IL_021d;
				case 15:
					if (((CultivateInquiryLittleStoryInfo)(this)).StoryStatus != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0136;
				case 14:
					num2 ^= ((CultivateInquiryLittleStoryInfo)(this)).StoryStatus.GetHashCode();
					goto IL_0136;
				case 9:
					if (((CultivateInquiryLittleStoryInfo)(this)).RemainTime != 0)
					{
						num = 3;
						continue;
					}
					goto IL_027e;
				case 11:
					num2 ^= ((CultivateInquiryLittleStoryInfo)(this)).LittleId.GetHashCode();
					goto IL_0194;
				case 7:
					if (((CultivateInquiryLittleStoryInfo)(this)).EndTime != 0L)
					{
						num = 4;
						continue;
					}
					goto IL_004e;
				case 1:
					if (((CultivateInquiryLittleStoryInfo)(this)).IsComplete != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01e7;
				case 4:
					num2 = ExprUtility.Xor((num2), (((CultivateInquiryLittleStoryInfo)(this)).EndTime.GetHashCode()));
					goto IL_004e;
				case 12:
					{
						if (((CultivateInquiryLittleStoryInfo)(this)).TimeLimit != 0)
						{
							num = 6;
							continue;
						}
						goto IL_00c0;
					}
					IL_0194:
					num = 1;
					continue;
					IL_004e:
					num = 9;
					continue;
					IL_021d:
					num = 7;
					continue;
					IL_0136:
					num = 12;
					continue;
					IL_00c0:
					num = 8;
					continue;
					IL_027e:
					num = 13;
					continue;
					IL_01e7:
					num = 15;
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
						goto __obf_state_637_default;
			__obf_state_637_6:
				if (((CultivateInquiryLittleStoryInfo)(this)).RemainTime != 0)
				{
					goto __obf_state_637_1;
				}
				goto IL_0202;
			__obf_state_637_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CultivateInquiryLittleStoryInfo)(this)).LittleId));
				goto IL_00ec;
			__obf_state_637_5:
				if (_unknownFields != null)
				{
					goto __obf_state_637_3;
				}
				return;
			__obf_state_637_0:
				if (((CultivateInquiryLittleStoryInfo)(this)).EndTime != 0L)
				{
					goto __obf_state_637_2;
				}
				goto IL_011f;
			__obf_state_637_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_637_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CultivateInquiryLittleStoryInfo)(this)).IsComplete));
				goto IL_012a;
			__obf_state_637_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CultivateInquiryLittleStoryInfo)(this)).EndTime));
				goto IL_011f;
			__obf_state_637_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CultivateInquiryLittleStoryInfo)(this)).StartTime));
				goto IL_02c5;
			__obf_state_637_7:
				if (((CultivateInquiryLittleStoryInfo)(this)).StartTime != 0L)
				{
					goto __obf_state_637_11;
				}
				goto IL_02c5;
			__obf_state_637_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CultivateInquiryLittleStoryInfo)(this)).StoryStatus));
				goto IL_02e5;
			__obf_state_637_default:
				if (((CultivateInquiryLittleStoryInfo)(this)).LittleId != 0)
				{
					goto __obf_state_637_10;
				}
				goto IL_00ec;
			__obf_state_637_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CultivateInquiryLittleStoryInfo)(this)).RemainTime));
				goto IL_0202;
			__obf_state_637_15:
				if (((CultivateInquiryLittleStoryInfo)(this)).StoryStatus != 0)
				{
					goto __obf_state_637_4;
				}
				goto IL_02e5;
			__obf_state_637_12:
				if (((CultivateInquiryLittleStoryInfo)(this)).IsComplete != 0)
				{
					goto __obf_state_637_14;
				}
				goto IL_012a;
			__obf_state_637_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CultivateInquiryLittleStoryInfo)(this)).TimeLimit));
				goto IL_00a6;
			__obf_state_637_9:
				{
					if (((CultivateInquiryLittleStoryInfo)(this)).TimeLimit != 0)
					{
						goto __obf_state_637_13;
					}
					goto IL_00a6;
				}
			IL_011f:
				goto __obf_state_637_6;
			IL_00a6:
				goto __obf_state_637_7;
			IL_0202:
				goto __obf_state_637_5;
			IL_02e5:
				goto __obf_state_637_9;
			IL_00ec:
				goto __obf_state_637_12;
			IL_02c5:
				goto __obf_state_637_0;
			IL_012a:
				goto __obf_state_637_15;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 15;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (((CultivateInquiryLittleStoryInfo)(this)).StartTime != 0L)
					{
						num = 13;
						continue;
					}
					goto IL_0107;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CultivateInquiryLittleStoryInfo)(this)).LittleId != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0094;
				case 6:
					if (((CultivateInquiryLittleStoryInfo)(this)).EndTime != 0L)
					{
						num = 8;
						continue;
					}
					goto IL_01f0;
				case 10:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CultivateInquiryLittleStoryInfo)(this)).TimeLimit))));
					goto IL_030c;
				case 11:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CultivateInquiryLittleStoryInfo)(this)).RemainTime));
					goto IL_011d;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 14:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CultivateInquiryLittleStoryInfo)(this)).LittleId))));
					goto IL_0094;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CultivateInquiryLittleStoryInfo)(this)).IsComplete))))));
					goto IL_02cf;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CultivateInquiryLittleStoryInfo)(this)).StoryStatus));
					goto IL_0056;
				case 9:
					if (((CultivateInquiryLittleStoryInfo)(this)).StoryStatus != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0056;
				case 4:
					if (((CultivateInquiryLittleStoryInfo)(this)).TimeLimit != 0)
					{
						num = 10;
						continue;
					}
					goto IL_030c;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((CultivateInquiryLittleStoryInfo)(this)).StartTime));
					goto IL_0107;
				case 7:
					if (((CultivateInquiryLittleStoryInfo)(this)).RemainTime != 0)
					{
						num = 11;
						continue;
					}
					goto IL_011d;
				case 1:
					if (((CultivateInquiryLittleStoryInfo)(this)).IsComplete != 0)
					{
						num = 5;
						continue;
					}
					goto IL_02cf;
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 8:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt64Size((((CultivateInquiryLittleStoryInfo)(this)).EndTime));
						goto IL_01f0;
					}
					IL_01f0:
					num = 7;
					continue;
					IL_0107:
					num = 6;
					continue;
					IL_0094:
					num = 1;
					continue;
					IL_0056:
					num = 4;
					continue;
					IL_02cf:
					num = 9;
					continue;
					IL_011d:
					num = 0;
					continue;
					IL_030c:
					num = 12;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CultivateInquiryLittleStoryInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_638_default;
			__obf_state_638_default:
				if (((CultivateInquiryLittleStoryInfo)(other)).LittleId != 0)
				{
					goto __obf_state_638_4;
				}
				goto IL_004f;
			__obf_state_638_11:
				((CultivateInquiryLittleStoryInfo)(this)).TimeLimit = (((CultivateInquiryLittleStoryInfo)(other)).TimeLimit);
				goto IL_0169;
			__obf_state_638_4:
				((CultivateInquiryLittleStoryInfo)(this)).LittleId = (((CultivateInquiryLittleStoryInfo)(other)).LittleId);
				goto IL_004f;
			__obf_state_638_3:
				if (((CultivateInquiryLittleStoryInfo)(other)).RemainTime != 0)
				{
					goto __obf_state_638_7;
				}
				goto IL_018c;
			__obf_state_638_12:
				if (((CultivateInquiryLittleStoryInfo)(other)).TimeLimit != 0)
				{
					goto __obf_state_638_11;
				}
				goto IL_0169;
			__obf_state_638_14:
				if (((CultivateInquiryLittleStoryInfo)(other)).StartTime != 0L)
				{
					goto __obf_state_638_9;
				}
				goto IL_0136;
			__obf_state_638_7:
				((CultivateInquiryLittleStoryInfo)(this)).RemainTime = (((CultivateInquiryLittleStoryInfo)(other)).RemainTime);
				goto IL_018c;
			__obf_state_638_2:
				if (((CultivateInquiryLittleStoryInfo)(other)).IsComplete != 0)
				{
					goto __obf_state_638_10;
				}
				goto IL_0153;
			__obf_state_638_13:
				if (((CultivateInquiryLittleStoryInfo)(other)).StoryStatus != 0)
				{
					goto __obf_state_638_8;
				}
				goto IL_00da;
			__obf_state_638_10:
				((CultivateInquiryLittleStoryInfo)(this)).IsComplete = (((CultivateInquiryLittleStoryInfo)(other)).IsComplete);
				goto IL_0153;
			__obf_state_638_1:
				((CultivateInquiryLittleStoryInfo)(this)).EndTime = (((CultivateInquiryLittleStoryInfo)(other)).EndTime);
				goto IL_00c4;
			__obf_state_638_6:
				if (((CultivateInquiryLittleStoryInfo)(other)).EndTime != 0L)
				{
					goto __obf_state_638_1;
				}
				goto IL_00c4;
			__obf_state_638_8:
				((CultivateInquiryLittleStoryInfo)(this)).StoryStatus = (((CultivateInquiryLittleStoryInfo)(other)).StoryStatus);
				goto IL_00da;
			__obf_state_638_9:
				((CultivateInquiryLittleStoryInfo)(this)).StartTime = (((CultivateInquiryLittleStoryInfo)(other)).StartTime);
				goto IL_0136;
			__obf_state_638_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_018c:
				goto __obf_state_638_0;
			IL_00c4:
				goto __obf_state_638_3;
			IL_00da:
				goto __obf_state_638_12;
			IL_0153:
				goto __obf_state_638_13;
			IL_0169:
				goto __obf_state_638_14;
			IL_0136:
				goto __obf_state_638_6;
			IL_004f:
				goto __obf_state_638_2;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 4:
						if (num2 != (uint)(24))
						{
							goto IL_01e4;
						}
						num = 2;
						continue;
					default:
						num = ((num2 <= (uint)(24)) ? 9 : 3);
						continue;
					case 13:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 14;
						continue;
					case 10:
						((CultivateInquiryLittleStoryInfo)(this)).TimeLimit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						if (num2 != (uint)(40))
						{
							goto IL_01e4;
						}
						num = 11;
						continue;
					case 16:
						((CultivateInquiryLittleStoryInfo)(this)).IsComplete = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						((CultivateInquiryLittleStoryInfo)(this)).RemainTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 != (uint)32) ? 17 : 10);
						continue;
					case 2:
						((CultivateInquiryLittleStoryInfo)(this)).StoryStatus = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						num = ((num2 == (uint)8) ? 8 : 7);
						continue;
					case 3:
						num = ((num2 > (uint)(40)) ? 0 : 6);
						continue;
					case 8:
						((CultivateInquiryLittleStoryInfo)(this)).LittleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						((CultivateInquiryLittleStoryInfo)(this)).EndTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 7:
						num = ((num2 == (uint)16) ? 16 : 4);
						continue;
					case 5:
						if (num2 == (uint)56)
						{
							num = 15;
							continue;
						}
						goto IL_01e4;
					case 0:
						num = ((num2 != (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 5 : 12);
						continue;
					case 11:
						{
							((CultivateInquiryLittleStoryInfo)(this)).StartTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
							break;
						}
						IL_01e4:
						num = 13;
						continue;
					}
					break;
				}
			}
		}
	}
}
