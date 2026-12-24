namespace Vcm.Protocol
{
	public sealed class PlayerVtuberPersonalStoryItem : IMessage<PlayerVtuberPersonalStoryItem>, IMessage, IEquatable<PlayerVtuberPersonalStoryItem>, IDeepCloneable<PlayerVtuberPersonalStoryItem>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerVtuberPersonalStoryItem> _parser = new MessageParser<PlayerVtuberPersonalStoryItem>(() => new PlayerVtuberPersonalStoryItem());

		private UnknownFieldSet _unknownFields;

		public const int StoryIdFieldNumber = 1;

		private int storyId_;

		public const int StatusFieldNumber = 2;

		private int status_;

		public const int TaskItemListFieldNumber = 11;

		private static readonly FieldCodec<PlayerVtuberPersonalStoryTaskItem> _repeated_taskItemList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<PlayerVtuberPersonalStoryTaskItem>)(PlayerVtuberPersonalStoryTaskItem.Parser));

		private readonly RepeatedField<PlayerVtuberPersonalStoryTaskItem> taskItemList_ = new RepeatedField<PlayerVtuberPersonalStoryTaskItem>();

		[DebuggerNonUserCode]
		public static MessageParser<PlayerVtuberPersonalStoryItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[88];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerVtuberPersonalStoryItem.Descriptor;

		[DebuggerNonUserCode]
		public int StoryId
		{
			get
			{
				return storyId_;
			}
			set
			{
				storyId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Status
		{
			get
			{
				return status_;
			}
			set
			{
				status_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<PlayerVtuberPersonalStoryTaskItem> TaskItemList => taskItemList_;

		[DebuggerNonUserCode]
		public PlayerVtuberPersonalStoryItem()
		{
		}

		[DebuggerNonUserCode]
		public PlayerVtuberPersonalStoryItem(PlayerVtuberPersonalStoryItem other)
			: this()
		{
			storyId_ = other.storyId_;
			status_ = other.status_;
			taskItemList_ = ((RepeatedField<PlayerVtuberPersonalStoryTaskItem>)(other.taskItemList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PlayerVtuberPersonalStoryItem Clone()
		{
			return new PlayerVtuberPersonalStoryItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerVtuberPersonalStoryItem)(this)).Equals((PlayerVtuberPersonalStoryItem)(other as PlayerVtuberPersonalStoryItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerVtuberPersonalStoryItem other)
		{
			int num = ((other == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)(0) != 0;
				case 6:
					num = ((((PlayerVtuberPersonalStoryItem)(this)).Status == ((PlayerVtuberPersonalStoryItem)(other)).Status) ? 0 : 5);
					break;
				case 8:
					num = ((((PlayerVtuberPersonalStoryItem)(this)).StoryId != ((PlayerVtuberPersonalStoryItem)(other)).StoryId) ? 7 : 6);
					break;
				case 3:
					num = ((other == this) ? 1 : 8);
					break;
				case 1:
					return (byte)(1) != 0;
				case 0:
					num = (((RepeatedField<PlayerVtuberPersonalStoryTaskItem>)(taskItemList_)).Equals((RepeatedField<PlayerVtuberPersonalStoryTaskItem>)(other.taskItemList_)) ? 4 : 9);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((PlayerVtuberPersonalStoryItem)(this)).StoryId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 1:
					num2 ^= taskItemList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					if (((PlayerVtuberPersonalStoryItem)(this)).Status != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0084;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 ^= ((PlayerVtuberPersonalStoryItem)(this)).StoryId.GetHashCode();
					goto IL_0026;
				case 4:
					{
						num2 = ExprUtility.Xor((num2), (((PlayerVtuberPersonalStoryItem)(this)).Status.GetHashCode()));
						goto IL_0084;
					}
					IL_0084:
					num = 1;
					continue;
					IL_0026:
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
						goto __obf_state_183_default;
			__obf_state_183_5:
				if (((PlayerVtuberPersonalStoryItem)(this)).Status != 0)
				{
					goto __obf_state_183_1;
				}
				goto IL_00e3;
			__obf_state_183_default:
				if (((PlayerVtuberPersonalStoryItem)(this)).StoryId != 0)
				{
					goto __obf_state_183_4;
				}
				goto IL_0052;
			__obf_state_183_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_183_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberPersonalStoryItem)(this)).Status));
				goto IL_00e3;
			__obf_state_183_3:
				((RepeatedField<PlayerVtuberPersonalStoryTaskItem>)(taskItemList_)).WriteTo(ref output, (FieldCodec<PlayerVtuberPersonalStoryTaskItem>)(_repeated_taskItemList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_183_2;
				}
				return;
			__obf_state_183_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberPersonalStoryItem)(this)).StoryId));
					goto IL_0052;
				}
			IL_00e3:
				goto __obf_state_183_3;
			IL_0052:
				goto __obf_state_183_5;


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
				case 2:
					if (((PlayerVtuberPersonalStoryItem)(this)).Status != 0)
					{
						num = 4;
						continue;
					}
					goto IL_007b;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((PlayerVtuberPersonalStoryItem)(this)).StoryId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0083;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PlayerVtuberPersonalStoryItem)(this)).Status))));
					goto IL_007b;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberPersonalStoryItem)(this)).StoryId));
					goto IL_0083;
				case 5:
					{
						num2 = ExprUtility.Add((num2), (((RepeatedField<PlayerVtuberPersonalStoryTaskItem>)(taskItemList_)).CalculateSize((FieldCodec<PlayerVtuberPersonalStoryTaskItem>)(_repeated_taskItemList_codec))));
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_007b:
					num = 5;
					continue;
					IL_0083:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerVtuberPersonalStoryItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_184_default;
			__obf_state_184_1:
				((PlayerVtuberPersonalStoryItem)(this)).StoryId = (((PlayerVtuberPersonalStoryItem)(other)).StoryId);
				goto IL_0052;
			__obf_state_184_0:
				((PlayerVtuberPersonalStoryItem)(this)).Status = (((PlayerVtuberPersonalStoryItem)(other)).Status);
				goto IL_0024;
			__obf_state_184_default:
				if (((PlayerVtuberPersonalStoryItem)(other)).StoryId != 0)
				{
					goto __obf_state_184_1;
				}
				goto IL_0052;
			__obf_state_184_2:
				if (((PlayerVtuberPersonalStoryItem)(other)).Status != 0)
				{
					goto __obf_state_184_0;
				}
				goto IL_0024;
			__obf_state_184_3:
				{
					((RepeatedField<PlayerVtuberPersonalStoryTaskItem>)(taskItemList_)).Add((IEnumerable<PlayerVtuberPersonalStoryTaskItem>)(other.taskItemList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0052:
				goto __obf_state_184_2;
			IL_0024:
				goto __obf_state_184_3;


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
					case 0:
						((PlayerVtuberPersonalStoryItem)(this)).Status = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 3:
						num = ((num2 != (uint)16) ? 1 : 0);
						continue;
					case 5:
						((PlayerVtuberPersonalStoryItem)(this)).StoryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 != (uint)90) ? 7 : 6);
						continue;
					default:
						num = ((num2 == (uint)8) ? 5 : 3);
						continue;
					case 6:
						((RepeatedField<PlayerVtuberPersonalStoryTaskItem>)(taskItemList_)).AddEntriesFrom(ref input, (FieldCodec<PlayerVtuberPersonalStoryTaskItem>)(_repeated_taskItemList_codec));
						break;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
