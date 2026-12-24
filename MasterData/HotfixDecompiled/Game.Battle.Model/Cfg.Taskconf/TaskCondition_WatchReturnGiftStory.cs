namespace Cfg.Taskconf
{
	public sealed class TaskCondition_WatchReturnGiftStory : IMessage<TaskCondition_WatchReturnGiftStory>, IMessage, IEquatable<TaskCondition_WatchReturnGiftStory>, IDeepCloneable<TaskCondition_WatchReturnGiftStory>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_WatchReturnGiftStory> _parser = new MessageParser<TaskCondition_WatchReturnGiftStory>(() => new TaskCondition_WatchReturnGiftStory());

		private UnknownFieldSet _unknownFields;

		public const int ActIDFieldNumber = 1;

		private int actID_;

		public const int CntFieldNumber = 2;

		private int cnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_WatchReturnGiftStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[111];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_WatchReturnGiftStory.Descriptor;

		[DebuggerNonUserCode]
		public int ActID
		{
			get
			{
				return actID_;
			}
			set
			{
				actID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Cnt
		{
			get
			{
				return cnt_;
			}
			set
			{
				cnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_WatchReturnGiftStory()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_WatchReturnGiftStory(TaskCondition_WatchReturnGiftStory other)
			: this()
		{
			actID_ = other.actID_;
			cnt_ = other.cnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_WatchReturnGiftStory Clone()
		{
			return new TaskCondition_WatchReturnGiftStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_WatchReturnGiftStory)(this)).Equals((TaskCondition_WatchReturnGiftStory)(other as TaskCondition_WatchReturnGiftStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_WatchReturnGiftStory other)
		{
			int num = ((other != null) ? 0 : 7);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(1) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((TaskCondition_WatchReturnGiftStory)(this)).Cnt != ((TaskCondition_WatchReturnGiftStory)(other)).Cnt) ? 4 : 3);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((other == this) ? 6 : 2);
					break;
				case 2:
					num = ((((TaskCondition_WatchReturnGiftStory)(this)).ActID != ((TaskCondition_WatchReturnGiftStory)(other)).ActID) ? 1 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_WatchReturnGiftStory)(this)).Cnt.GetHashCode()));
					goto IL_0047;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (((TaskCondition_WatchReturnGiftStory)(this)).Cnt != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0047;
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((TaskCondition_WatchReturnGiftStory)(this)).ActID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_007b;
				case 5:
					{
						num2 ^= ((TaskCondition_WatchReturnGiftStory)(this)).ActID.GetHashCode();
						goto IL_007b;
					}
					IL_007b:
					num = 3;
					continue;
					IL_0047:
					num = 2;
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
						goto __obf_state_246_default;
			__obf_state_246_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_WatchReturnGiftStory)(this)).ActID));
				goto IL_0096;
			__obf_state_246_3:
				if (_unknownFields != null)
				{
					goto __obf_state_246_5;
				}
				return;
			__obf_state_246_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_WatchReturnGiftStory)(this)).Cnt));
				goto IL_00bb;
			__obf_state_246_4:
				if (((TaskCondition_WatchReturnGiftStory)(this)).Cnt != 0)
				{
					goto __obf_state_246_0;
				}
				goto IL_00bb;
			__obf_state_246_default:
				if (((TaskCondition_WatchReturnGiftStory)(this)).ActID != 0)
				{
					goto __obf_state_246_2;
				}
				goto IL_0096;
			__obf_state_246_5:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0096:
				goto __obf_state_246_4;
			IL_00bb:
				goto __obf_state_246_3;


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
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_WatchReturnGiftStory)(this)).ActID));
					goto IL_004f;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (((TaskCondition_WatchReturnGiftStory)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0057;
				default:
					num2 = 0;
					if (((TaskCondition_WatchReturnGiftStory)(this)).ActID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_004f;
				case 1:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 2:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((TaskCondition_WatchReturnGiftStory)(this)).Cnt));
						goto IL_0057;
					}
					IL_004f:
					num = 3;
					continue;
					IL_0057:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_WatchReturnGiftStory other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_247_default;
			__obf_state_247_default:
				if (((TaskCondition_WatchReturnGiftStory)(other)).ActID != 0)
				{
					goto __obf_state_247_4;
				}
				goto IL_0038;
			__obf_state_247_4:
				((TaskCondition_WatchReturnGiftStory)(this)).ActID = (((TaskCondition_WatchReturnGiftStory)(other)).ActID);
				goto IL_0038;
			__obf_state_247_0:
				((TaskCondition_WatchReturnGiftStory)(this)).Cnt = (((TaskCondition_WatchReturnGiftStory)(other)).Cnt);
				goto IL_0027;
			__obf_state_247_3:
				if (((TaskCondition_WatchReturnGiftStory)(other)).Cnt != 0)
				{
					goto __obf_state_247_0;
				}
				goto IL_0027;
			__obf_state_247_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0038:
				goto __obf_state_247_3;
			IL_0027:
				goto __obf_state_247_1;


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
					case 2:
						num = ((num2 != (uint)16) ? 5 : 3);
						continue;
					case 0:
						((TaskCondition_WatchReturnGiftStory)(this)).ActID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 3:
						((TaskCondition_WatchReturnGiftStory)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
