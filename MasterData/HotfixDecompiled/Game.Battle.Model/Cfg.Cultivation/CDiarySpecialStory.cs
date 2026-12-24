namespace Cfg.Cultivation
{
	public sealed class CDiarySpecialStory : IMessage<CDiarySpecialStory>, IMessage, IEquatable<CDiarySpecialStory>, IDeepCloneable<CDiarySpecialStory>, IBufferMessage
	{
		private static readonly MessageParser<CDiarySpecialStory> _parser = new MessageParser<CDiarySpecialStory>(() => new CDiarySpecialStory());

		private UnknownFieldSet _unknownFields;

		public const int DiaryIDFieldNumber = 1;

		private int diaryID_;

		public const int PriorityFieldNumber = 2;

		private int priority_;

		public const int TextListFieldNumber = 3;

		private static readonly FieldCodec<DiaryTextItem> _repeated_textList_codec = FieldCodec.ForMessage(((uint)(26)), (MessageParser<DiaryTextItem>)(DiaryTextItem.Parser));

		private readonly RepeatedField<DiaryTextItem> textList_ = new RepeatedField<DiaryTextItem>();

		[DebuggerNonUserCode]
		public static MessageParser<CDiarySpecialStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[64];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CDiarySpecialStory.Descriptor;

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
		public RepeatedField<DiaryTextItem> TextList => textList_;

		[DebuggerNonUserCode]
		public CDiarySpecialStory()
		{
		}

		[DebuggerNonUserCode]
		public CDiarySpecialStory(CDiarySpecialStory other)
			: this()
		{
			diaryID_ = other.diaryID_;
			priority_ = other.priority_;
			textList_ = ((RepeatedField<DiaryTextItem>)(other.textList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CDiarySpecialStory Clone()
		{
			return new CDiarySpecialStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CDiarySpecialStory)(this)).Equals((CDiarySpecialStory)(other as CDiarySpecialStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(CDiarySpecialStory other)
		{
			int num = ((other == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 4 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					num = (((RepeatedField<DiaryTextItem>)(textList_)).Equals((RepeatedField<DiaryTextItem>)(other.textList_)) ? 6 : 9);
					break;
				case 4:
					num = ((((CDiarySpecialStory)(this)).DiaryID != ((CDiarySpecialStory)(other)).DiaryID) ? 8 : 5);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((CDiarySpecialStory)(this)).Priority != ((CDiarySpecialStory)(other)).Priority) ? 3 : 2);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(1) != 0;
				case 6:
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
				case 2:
					num2 ^= ((CDiarySpecialStory)(this)).Priority.GetHashCode();
					goto IL_00a3;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CDiarySpecialStory)(this)).DiaryID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0026;
				case 5:
					num2 ^= ((CDiarySpecialStory)(this)).DiaryID.GetHashCode();
					goto IL_0026;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					if (((CDiarySpecialStory)(this)).Priority != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00a3;
				case 4:
					{
						num2 ^= textList_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0026:
					num = 1;
					continue;
					IL_00a3:
					num = 4;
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
						goto __obf_state_1023_default;
			__obf_state_1023_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CDiarySpecialStory)(this)).Priority));
				goto IL_0083;
			__obf_state_1023_default:
				if (((CDiarySpecialStory)(this)).DiaryID != 0)
				{
					goto __obf_state_1023_4;
				}
				goto IL_00db;
			__obf_state_1023_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1023_2:
				if (((CDiarySpecialStory)(this)).Priority != 0)
				{
					goto __obf_state_1023_1;
				}
				goto IL_0083;
			__obf_state_1023_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CDiarySpecialStory)(this)).DiaryID));
				goto IL_00db;
			__obf_state_1023_0:
				{
					((RepeatedField<DiaryTextItem>)(textList_)).WriteTo(ref output, (FieldCodec<DiaryTextItem>)(_repeated_textList_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_1023_5;
					}
					return;
				}
			IL_00db:
				goto __obf_state_1023_2;
			IL_0083:
				goto __obf_state_1023_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += ((RepeatedField<DiaryTextItem>)(textList_)).CalculateSize((FieldCodec<DiaryTextItem>)(_repeated_textList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CDiarySpecialStory)(this)).DiaryID));
					goto IL_00bb;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CDiarySpecialStory)(this)).Priority))));
					goto IL_0029;
				default:
					num2 = 0;
					if (((CDiarySpecialStory)(this)).DiaryID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00bb;
				case 0:
					{
						if (((CDiarySpecialStory)(this)).Priority != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0029;
					}
					IL_0029:
					num = 2;
					continue;
					IL_00bb:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CDiarySpecialStory other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1024_default;
			__obf_state_1024_4:
				if (((CDiarySpecialStory)(other)).Priority != 0)
				{
					goto __obf_state_1024_1;
				}
				goto IL_003c;
			__obf_state_1024_1:
				((CDiarySpecialStory)(this)).Priority = (((CDiarySpecialStory)(other)).Priority);
				goto IL_003c;
			__obf_state_1024_default:
				if (((CDiarySpecialStory)(other)).DiaryID != 0)
				{
					goto __obf_state_1024_2;
				}
				goto IL_006b;
			__obf_state_1024_2:
				((CDiarySpecialStory)(this)).DiaryID = (((CDiarySpecialStory)(other)).DiaryID);
				goto IL_006b;
			__obf_state_1024_3:
				{
					((RepeatedField<DiaryTextItem>)(textList_)).Add((IEnumerable<DiaryTextItem>)(other.textList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003c:
				goto __obf_state_1024_3;
			IL_006b:
				goto __obf_state_1024_4;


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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 6:
						((CDiarySpecialStory)(this)).Priority = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((CDiarySpecialStory)(this)).DiaryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 == (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 1 : 5);
						continue;
					case 2:
						num = ((num2 != (uint)16) ? 3 : 6);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((RepeatedField<DiaryTextItem>)(textList_)).AddEntriesFrom(ref input, (FieldCodec<DiaryTextItem>)(_repeated_textList_codec));
						break;
					default:
						num = ((num2 == (uint)8) ? 7 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
