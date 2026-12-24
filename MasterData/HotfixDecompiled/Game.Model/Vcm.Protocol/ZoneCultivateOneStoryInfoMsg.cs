namespace Vcm.Protocol
{
	public sealed class ZoneCultivateOneStoryInfoMsg : IMessage<ZoneCultivateOneStoryInfoMsg>, IMessage, IEquatable<ZoneCultivateOneStoryInfoMsg>, IDeepCloneable<ZoneCultivateOneStoryInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateOneStoryInfoMsg> _parser = new MessageParser<ZoneCultivateOneStoryInfoMsg>(() => new ZoneCultivateOneStoryInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int StoryIdFieldNumber = 1;

		private int storyId_;

		public const int CompleteStateFieldNumber = 2;

		private int completeState_;

		public const int SkipTwoFieldNumber = 3;

		private int skipTwo_;

		public const int RandomChoicesListFieldNumber = 11;

		private static readonly FieldCodec<int> _repeated_randomChoicesList_codec = FieldCodec.ForInt32(((uint)90));

		private readonly RepeatedField<int> randomChoicesList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateOneStoryInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[98];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateOneStoryInfoMsg.Descriptor;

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
		public int CompleteState
		{
			get
			{
				return completeState_;
			}
			set
			{
				completeState_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SkipTwo
		{
			get
			{
				return skipTwo_;
			}
			set
			{
				skipTwo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> RandomChoicesList => randomChoicesList_;

		[DebuggerNonUserCode]
		public ZoneCultivateOneStoryInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateOneStoryInfoMsg(ZoneCultivateOneStoryInfoMsg other)
			: this()
		{
			storyId_ = other.storyId_;
			completeState_ = other.completeState_;
			skipTwo_ = other.skipTwo_;
			randomChoicesList_ = ((RepeatedField<int>)(other.randomChoicesList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateOneStoryInfoMsg Clone()
		{
			return new ZoneCultivateOneStoryInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateOneStoryInfoMsg)(this)).Equals((ZoneCultivateOneStoryInfoMsg)(other as ZoneCultivateOneStoryInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateOneStoryInfoMsg other)
		{
			int num = ((other == null) ? 4 : 9);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 0:
					num = ((((ZoneCultivateOneStoryInfoMsg)(this)).StoryId == ((ZoneCultivateOneStoryInfoMsg)(other)).StoryId) ? 1 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 6:
					num = ((((ZoneCultivateOneStoryInfoMsg)(this)).SkipTwo != ((ZoneCultivateOneStoryInfoMsg)(other)).SkipTwo) ? 2 : 3);
					break;
				case 10:
					return (byte)(1) != 0;
				case 3:
					num = (((RepeatedField<int>)(randomChoicesList_)).Equals((RepeatedField<int>)(other.randomChoicesList_)) ? 11 : 8);
					break;
				case 5:
					return (byte)(0) != 0;
				case 9:
					num = ((other != this) ? 0 : 10);
					break;
				case 1:
					num = ((((ZoneCultivateOneStoryInfoMsg)(this)).CompleteState != ((ZoneCultivateOneStoryInfoMsg)(other)).CompleteState) ? 7 : 6);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 11:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateOneStoryInfoMsg)(this)).StoryId.GetHashCode()));
					goto IL_013b;
				case 5:
					if (((ZoneCultivateOneStoryInfoMsg)(this)).SkipTwo != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0098;
				case 0:
					num2 = ExprUtility.Xor((num2), (randomChoicesList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					if (((ZoneCultivateOneStoryInfoMsg)(this)).CompleteState != 0)
					{
						num = 4;
						continue;
					}
					goto IL_008d;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneCultivateOneStoryInfoMsg)(this)).StoryId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_013b;
				case 4:
					num2 ^= ((ZoneCultivateOneStoryInfoMsg)(this)).CompleteState.GetHashCode();
					goto IL_008d;
				case 1:
					{
						num2 ^= ((ZoneCultivateOneStoryInfoMsg)(this)).SkipTwo.GetHashCode();
						goto IL_0098;
					}
					IL_0098:
					num = 0;
					continue;
					IL_008d:
					num = 5;
					continue;
					IL_013b:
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
						goto __obf_state_752_default;
			__obf_state_752_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateOneStoryInfoMsg)(this)).CompleteState));
				goto IL_0066;
			__obf_state_752_default:
				if (((ZoneCultivateOneStoryInfoMsg)(this)).StoryId != 0)
				{
					goto __obf_state_752_7;
				}
				goto IL_013b;
			__obf_state_752_3:
				((RepeatedField<int>)(randomChoicesList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_randomChoicesList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_752_6;
				}
				return;
			__obf_state_752_2:
				if (((ZoneCultivateOneStoryInfoMsg)(this)).CompleteState != 0)
				{
					goto __obf_state_752_1;
				}
				goto IL_0066;
			__obf_state_752_5:
				if (((ZoneCultivateOneStoryInfoMsg)(this)).SkipTwo != 0)
				{
					goto __obf_state_752_0;
				}
				goto IL_005e;
			__obf_state_752_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateOneStoryInfoMsg)(this)).SkipTwo));
				goto IL_005e;
			__obf_state_752_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateOneStoryInfoMsg)(this)).StoryId));
				goto IL_013b;
			__obf_state_752_6:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0066:
				goto __obf_state_752_5;
			IL_005e:
				goto __obf_state_752_3;
			IL_013b:
				goto __obf_state_752_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateOneStoryInfoMsg)(this)).SkipTwo))));
					goto IL_0151;
				case 1:
					if (((ZoneCultivateOneStoryInfoMsg)(this)).CompleteState != 0)
					{
						num = 4;
						continue;
					}
					goto IL_015c;
				default:
					num2 = 0;
					if (((ZoneCultivateOneStoryInfoMsg)(this)).StoryId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00ec;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateOneStoryInfoMsg)(this)).StoryId));
					goto IL_00ec;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (((ZoneCultivateOneStoryInfoMsg)(this)).SkipTwo != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0151;
				case 5:
					num2 += ((RepeatedField<int>)(randomChoicesList_)).CalculateSize((FieldCodec<int>)(_repeated_randomChoicesList_codec));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateOneStoryInfoMsg)(this)).CompleteState));
						goto IL_015c;
					}
					IL_0151:
					num = 5;
					continue;
					IL_015c:
					num = 2;
					continue;
					IL_00ec:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateOneStoryInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_753_default;
			__obf_state_753_default:
				if (((ZoneCultivateOneStoryInfoMsg)(other)).StoryId != 0)
				{
					goto __obf_state_753_1;
				}
				goto IL_00ca;
			__obf_state_753_6:
				if (((ZoneCultivateOneStoryInfoMsg)(other)).SkipTwo != 0)
				{
					goto __obf_state_753_4;
				}
				goto IL_007c;
			__obf_state_753_4:
				((ZoneCultivateOneStoryInfoMsg)(this)).SkipTwo = (((ZoneCultivateOneStoryInfoMsg)(other)).SkipTwo);
				goto IL_007c;
			__obf_state_753_1:
				((ZoneCultivateOneStoryInfoMsg)(this)).StoryId = (((ZoneCultivateOneStoryInfoMsg)(other)).StoryId);
				goto IL_00ca;
			__obf_state_753_5:
				((ZoneCultivateOneStoryInfoMsg)(this)).CompleteState = (((ZoneCultivateOneStoryInfoMsg)(other)).CompleteState);
				goto IL_0074;
			__obf_state_753_3:
				if (((ZoneCultivateOneStoryInfoMsg)(other)).CompleteState != 0)
				{
					goto __obf_state_753_5;
				}
				goto IL_0074;
			__obf_state_753_2:
				{
					((RepeatedField<int>)(randomChoicesList_)).Add((IEnumerable<int>)(other.randomChoicesList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0074:
				goto __obf_state_753_6;
			IL_00ca:
				goto __obf_state_753_3;
			IL_007c:
				goto __obf_state_753_2;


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
					case 7:
						((RepeatedField<int>)(randomChoicesList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_randomChoicesList_codec));
						break;
					case 3:
						num = ((num2 != (uint)8) ? 5 : 4);
						continue;
					case 4:
						((ZoneCultivateOneStoryInfoMsg)(this)).StoryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if (num2 != (uint)16)
						{
							goto IL_016f;
						}
						num = 8;
						continue;
					default:
						num = ((num2 <= (uint)16) ? 3 : 1);
						continue;
					case 9:
						((ZoneCultivateOneStoryInfoMsg)(this)).SkipTwo = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						if (num2 != (uint)(88))
						{
							num = 10;
							continue;
						}
						goto IL_005b;
					case 10:
						if (num2 == (uint)90)
						{
							goto IL_005b;
						}
						goto IL_016f;
					case 1:
						num = ((num2 == (uint)(24)) ? 9 : 11);
						continue;
					case 8:
						((ZoneCultivateOneStoryInfoMsg)(this)).CompleteState = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 6:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_016f:
						num = 6;
						continue;
						IL_005b:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
