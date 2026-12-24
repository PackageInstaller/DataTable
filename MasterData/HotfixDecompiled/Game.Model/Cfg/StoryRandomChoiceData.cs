namespace Cfg
{
	public sealed class StoryRandomChoiceData : IMessage<StoryRandomChoiceData>, IMessage, IEquatable<StoryRandomChoiceData>, IDeepCloneable<StoryRandomChoiceData>, IBufferMessage
	{
		private static readonly MessageParser<StoryRandomChoiceData> _parser = new MessageParser<StoryRandomChoiceData>(() => new StoryRandomChoiceData());

		private UnknownFieldSet _unknownFields;

		public const int StoryIDFieldNumber = 1;

		private int storyID_;

		public const int RandomChoicePoolListFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_randomChoicePoolList_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> randomChoicePoolList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<StoryRandomChoiceData> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(StoryRandomChoiceReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => StoryRandomChoiceData.Descriptor;

		[DebuggerNonUserCode]
		public int StoryID
		{
			get
			{
				return storyID_;
			}
			set
			{
				storyID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> RandomChoicePoolList => randomChoicePoolList_;

		[DebuggerNonUserCode]
		public StoryRandomChoiceData()
		{
		}

		[DebuggerNonUserCode]
		public StoryRandomChoiceData(StoryRandomChoiceData other)
			: this()
		{
			storyID_ = other.storyID_;
			randomChoicePoolList_ = ((RepeatedField<int>)(other.randomChoicePoolList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public StoryRandomChoiceData Clone()
		{
			return new StoryRandomChoiceData(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((StoryRandomChoiceData)(this)).Equals((StoryRandomChoiceData)(other as StoryRandomChoiceData));
		}

		[DebuggerNonUserCode]
		public bool Equals(StoryRandomChoiceData other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other == this) ? 2 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 0:
					num = ((!((RepeatedField<int>)(randomChoicePoolList_)).Equals((RepeatedField<int>)(other.randomChoicePoolList_))) ? 6 : 1);
					break;
				case 7:
					return (byte)(0) != 0;
				case 4:
					num = ((((StoryRandomChoiceData)(this)).StoryID != ((StoryRandomChoiceData)(other)).StoryID) ? 7 : 0);
					break;
				case 2:
					return (byte)(1) != 0;
				case 1:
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
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((StoryRandomChoiceData)(this)).StoryID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0091;
				case 1:
					num2 ^= randomChoicePoolList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					{
						num2 ^= ((StoryRandomChoiceData)(this)).StoryID.GetHashCode();
						goto IL_0091;
					}
					IL_0091:
					num = 1;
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
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((RepeatedField<int>)(randomChoicePoolList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_randomChoicePoolList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StoryRandomChoiceData)(this)).StoryID));
					break;
				default:
					if (((StoryRandomChoiceData)(this)).StoryID != 0)
					{
						num = 3;
						continue;
					}
					break;
				}
				num = 0;
			}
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
					num2 += ((RepeatedField<int>)(randomChoicePoolList_)).CalculateSize((FieldCodec<int>)(_repeated_randomChoicePoolList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((StoryRandomChoiceData)(this)).StoryID))));
					goto IL_009e;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((StoryRandomChoiceData)(this)).StoryID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_009e;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_009e:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(StoryRandomChoiceData other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_10_default;
			__obf_state_10_1:
				((StoryRandomChoiceData)(this)).StoryID = (((StoryRandomChoiceData)(other)).StoryID);
				goto IL_0025;
			__obf_state_10_default:
				if (((StoryRandomChoiceData)(other)).StoryID != 0)
				{
					goto __obf_state_10_1;
				}
				goto IL_0025;
			__obf_state_10_2:
				{
					((RepeatedField<int>)(randomChoicePoolList_)).Add((IEnumerable<int>)(other.randomChoicePoolList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0025:
				goto __obf_state_10_2;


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
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if (num2 != (uint)18)
						{
							num = 5;
							continue;
						}
						goto IL_0075;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 0:
						((StoryRandomChoiceData)(this)).StoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if (num2 != (uint)16)
						{
							num = 4;
							continue;
						}
						goto IL_0075;
					default:
						num = ((num2 == (uint)8) ? 0 : 1);
						continue;
					case 6:
						{
							((RepeatedField<int>)(randomChoicePoolList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_randomChoicePoolList_codec));
							break;
						}
						IL_0075:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
