namespace Cfg.Cultivation
{
	public sealed class StoryChapterList : IMessage<StoryChapterList>, IMessage, IEquatable<StoryChapterList>, IDeepCloneable<StoryChapterList>, IBufferMessage
	{
		private static readonly MessageParser<StoryChapterList> _parser = new MessageParser<StoryChapterList>(() => new StoryChapterList());

		private UnknownFieldSet _unknownFields;

		public const int LittleStoryIDFieldNumber = 1;

		private int littleStoryID_;

		public const int ChapterStoryIDFieldNumber = 2;

		private int chapterStoryID_;

		public const int TimeLimitFieldNumber = 3;

		private int timeLimit_;

		public const int StartScheduleIDFieldNumber = 4;

		private int startScheduleID_;

		public const int EndScheduleIDFieldNumber = 5;

		private int endScheduleID_;

		[DebuggerNonUserCode]
		public static MessageParser<StoryChapterList> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[0x21E7AF9D ^ 568831959];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.StoryChapterList.Descriptor;

		[DebuggerNonUserCode]
		public int LittleStoryID
		{
			get
			{
				return littleStoryID_;
			}
			set
			{
				littleStoryID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ChapterStoryID
		{
			get
			{
				return chapterStoryID_;
			}
			set
			{
				chapterStoryID_ = value;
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
		public int StartScheduleID
		{
			get
			{
				return startScheduleID_;
			}
			set
			{
				startScheduleID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int EndScheduleID
		{
			get
			{
				return endScheduleID_;
			}
			set
			{
				endScheduleID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public StoryChapterList()
		{
		}

		[DebuggerNonUserCode]
		public StoryChapterList(StoryChapterList other)
			: this()
		{
			littleStoryID_ = other.littleStoryID_;
			chapterStoryID_ = other.chapterStoryID_;
			timeLimit_ = other.timeLimit_;
			startScheduleID_ = other.startScheduleID_;
			endScheduleID_ = other.endScheduleID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public StoryChapterList Clone()
		{
			return new StoryChapterList(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.StoryChapterList)(this)).Equals((Cfg.Cultivation.StoryChapterList)(other as StoryChapterList));
		}

		[DebuggerNonUserCode]
		public bool Equals(StoryChapterList other)
		{
			int num = ((other == null) ? 13 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other == this) ? 2 : 3);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((((Cfg.Cultivation.StoryChapterList)(this)).TimeLimit != ((Cfg.Cultivation.StoryChapterList)(other)).TimeLimit) ? 7 : 9);
					break;
				case 9:
					num = ((((Cfg.Cultivation.StoryChapterList)(this)).StartScheduleID != ((Cfg.Cultivation.StoryChapterList)(other)).StartScheduleID) ? 0 : 12);
					break;
				case 3:
					num = ((((Cfg.Cultivation.StoryChapterList)(this)).LittleStoryID == ((Cfg.Cultivation.StoryChapterList)(other)).LittleStoryID) ? 4 : 11);
					break;
				case 4:
					num = ((((Cfg.Cultivation.StoryChapterList)(this)).ChapterStoryID == ((Cfg.Cultivation.StoryChapterList)(other)).ChapterStoryID) ? 6 : 10);
					break;
				default:
					return (byte)(0) != 0;
				case 12:
					num = ((((Cfg.Cultivation.StoryChapterList)(this)).EndScheduleID == ((Cfg.Cultivation.StoryChapterList)(other)).EndScheduleID) ? 5 : 8);
					break;
				case 0:
					return (byte)(0) != 0;
				case 5:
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
				case 10:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 8:
					if (((Cfg.Cultivation.StoryChapterList)(this)).ChapterStoryID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0049;
				case 1:
					num2 ^= ((Cfg.Cultivation.StoryChapterList)(this)).TimeLimit.GetHashCode();
					goto IL_00a8;
				case 7:
					if (((Cfg.Cultivation.StoryChapterList)(this)).StartScheduleID != 0)
					{
						num = 11;
						continue;
					}
					goto IL_009d;
				case 5:
					if (((Cfg.Cultivation.StoryChapterList)(this)).EndScheduleID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_011d;
				case 0:
					if (((Cfg.Cultivation.StoryChapterList)(this)).TimeLimit != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00a8;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Cultivation.StoryChapterList)(this)).LittleStoryID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0128;
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.StoryChapterList)(this)).EndScheduleID.GetHashCode()));
					goto IL_011d;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.StoryChapterList)(this)).ChapterStoryID.GetHashCode()));
					goto IL_0049;
				case 3:
					num2 ^= ((Cfg.Cultivation.StoryChapterList)(this)).LittleStoryID.GetHashCode();
					goto IL_0128;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 11:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.StoryChapterList)(this)).StartScheduleID.GetHashCode()));
						goto IL_009d;
					}
					IL_00a8:
					num = 7;
					continue;
					IL_0128:
					num = 8;
					continue;
					IL_011d:
					num = 10;
					continue;
					IL_0049:
					num = 0;
					continue;
					IL_009d:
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
						goto __obf_state_1038_default;
			__obf_state_1038_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.StoryChapterList)(this)).LittleStoryID));
				goto IL_00fe;
			__obf_state_1038_11:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1038_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.StoryChapterList)(this)).EndScheduleID));
				goto IL_0082;
			__obf_state_1038_1:
				if (((Cfg.Cultivation.StoryChapterList)(this)).ChapterStoryID != 0)
				{
					goto __obf_state_1038_0;
				}
				goto IL_01f2;
			__obf_state_1038_5:
				if (((Cfg.Cultivation.StoryChapterList)(this)).TimeLimit != 0)
				{
					goto __obf_state_1038_4;
				}
				goto IL_014d;
			__obf_state_1038_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.StoryChapterList)(this)).TimeLimit));
				goto IL_014d;
			__obf_state_1038_10:
				if (_unknownFields != null)
				{
					goto __obf_state_1038_11;
				}
				return;
			__obf_state_1038_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.StoryChapterList)(this)).StartScheduleID));
				goto IL_01bc;
			__obf_state_1038_default:
				if (((Cfg.Cultivation.StoryChapterList)(this)).LittleStoryID != 0)
				{
					goto __obf_state_1038_3;
				}
				goto IL_00fe;
			__obf_state_1038_7:
				if (((Cfg.Cultivation.StoryChapterList)(this)).StartScheduleID != 0)
				{
					goto __obf_state_1038_6;
				}
				goto IL_01bc;
			__obf_state_1038_2:
				if (((Cfg.Cultivation.StoryChapterList)(this)).EndScheduleID != 0)
				{
					goto __obf_state_1038_9;
				}
				goto IL_0082;
			__obf_state_1038_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.StoryChapterList)(this)).ChapterStoryID));
					goto IL_01f2;
				}
			IL_01f2:
				goto __obf_state_1038_5;
			IL_0082:
				goto __obf_state_1038_10;
			IL_01bc:
				goto __obf_state_1038_2;
			IL_014d:
				goto __obf_state_1038_7;
			IL_00fe:
				goto __obf_state_1038_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					if (((Cfg.Cultivation.StoryChapterList)(this)).TimeLimit != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0041;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.StoryChapterList)(this)).StartScheduleID));
					goto IL_0163;
				case 7:
					if (((Cfg.Cultivation.StoryChapterList)(this)).ChapterStoryID != 0)
					{
						num = 10;
						continue;
					}
					goto IL_00c7;
				case 10:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.StoryChapterList)(this)).ChapterStoryID))));
					goto IL_00c7;
				case 2:
					if (((Cfg.Cultivation.StoryChapterList)(this)).EndScheduleID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01a9;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.StoryChapterList)(this)).EndScheduleID))));
					goto IL_01a9;
				case 3:
					if (((Cfg.Cultivation.StoryChapterList)(this)).StartScheduleID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0163;
				default:
					num2 = 0;
					if (((Cfg.Cultivation.StoryChapterList)(this)).LittleStoryID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00dd;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.StoryChapterList)(this)).TimeLimit));
					goto IL_0041;
				case 8:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 6:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.StoryChapterList)(this)).LittleStoryID))));
						goto IL_00dd;
					}
					IL_0163:
					num = 2;
					continue;
					IL_00dd:
					num = 7;
					continue;
					IL_01a9:
					num = 8;
					continue;
					IL_0041:
					num = 3;
					continue;
					IL_00c7:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(StoryChapterList other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1039_default;
			__obf_state_1039_0:
				if (((Cfg.Cultivation.StoryChapterList)(other)).TimeLimit != 0)
				{
					goto __obf_state_1039_3;
				}
				goto IL_0057;
			__obf_state_1039_default:
				if (((Cfg.Cultivation.StoryChapterList)(other)).LittleStoryID != 0)
				{
					goto __obf_state_1039_5;
				}
				goto IL_0176;
			__obf_state_1039_9:
				if (((Cfg.Cultivation.StoryChapterList)(other)).ChapterStoryID != 0)
				{
					goto __obf_state_1039_6;
				}
				goto IL_013a;
			__obf_state_1039_8:
				if (((Cfg.Cultivation.StoryChapterList)(other)).EndScheduleID != 0)
				{
					goto __obf_state_1039_1;
				}
				goto IL_00fb;
			__obf_state_1039_4:
				if (((Cfg.Cultivation.StoryChapterList)(other)).StartScheduleID != 0)
				{
					goto __obf_state_1039_2;
				}
				goto IL_0047;
			__obf_state_1039_1:
				((Cfg.Cultivation.StoryChapterList)(this)).EndScheduleID = (((Cfg.Cultivation.StoryChapterList)(other)).EndScheduleID);
				goto IL_00fb;
			__obf_state_1039_6:
				((Cfg.Cultivation.StoryChapterList)(this)).ChapterStoryID = (((Cfg.Cultivation.StoryChapterList)(other)).ChapterStoryID);
				goto IL_013a;
			__obf_state_1039_5:
				((Cfg.Cultivation.StoryChapterList)(this)).LittleStoryID = (((Cfg.Cultivation.StoryChapterList)(other)).LittleStoryID);
				goto IL_0176;
			__obf_state_1039_3:
				((Cfg.Cultivation.StoryChapterList)(this)).TimeLimit = (((Cfg.Cultivation.StoryChapterList)(other)).TimeLimit);
				goto IL_0057;
			__obf_state_1039_2:
				((Cfg.Cultivation.StoryChapterList)(this)).StartScheduleID = (((Cfg.Cultivation.StoryChapterList)(other)).StartScheduleID);
				goto IL_0047;
			__obf_state_1039_10:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0057:
				goto __obf_state_1039_4;
			IL_0047:
				goto __obf_state_1039_8;
			IL_0176:
				goto __obf_state_1039_9;
			IL_00fb:
				goto __obf_state_1039_10;
			IL_013a:
				goto __obf_state_1039_0;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 7:
						((Cfg.Cultivation.StoryChapterList)(this)).ChapterStoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((Cfg.Cultivation.StoryChapterList)(this)).EndScheduleID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 11;
						continue;
					case 4:
						num = ((num2 == (uint)8) ? 8 : 0);
						continue;
					case 5:
						num = ((num2 != (uint)(24)) ? 9 : 1);
						continue;
					case 0:
						if (num2 == (uint)16)
						{
							num = 7;
							continue;
						}
						goto IL_008a;
					case 8:
						((Cfg.Cultivation.StoryChapterList)(this)).LittleStoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						num = ((num2 != (uint)32) ? 12 : 10);
						continue;
					case 1:
						((Cfg.Cultivation.StoryChapterList)(this)).TimeLimit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 10:
						((Cfg.Cultivation.StoryChapterList)(this)).StartScheduleID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)16) ? 5 : 4);
						continue;
					case 12:
						{
							if (num2 == (uint)ExprUtility.Add((878968331), (-878968291)))
							{
								num = 2;
								continue;
							}
							goto IL_008a;
						}
						IL_008a:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
