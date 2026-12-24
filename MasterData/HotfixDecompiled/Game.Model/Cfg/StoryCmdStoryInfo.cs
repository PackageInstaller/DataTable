namespace Cfg
{
	public sealed class StoryCmdStoryInfo : IMessage<StoryCmdStoryInfo>, IMessage, IEquatable<StoryCmdStoryInfo>, IDeepCloneable<StoryCmdStoryInfo>, IBufferMessage
	{
		private static readonly MessageParser<StoryCmdStoryInfo> _parser = new MessageParser<StoryCmdStoryInfo>(() => new StoryCmdStoryInfo());

		private UnknownFieldSet _unknownFields;

		public const int StoryIDFieldNumber = 1;

		private int storyID_;

		public const int NodesFieldNumber = 2;

		private static readonly FieldCodec<StoryCmdNode> _repeated_nodes_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<StoryCmdNode>)(StoryCmdNode.Parser));

		private readonly RepeatedField<StoryCmdNode> nodes_ = new RepeatedField<StoryCmdNode>();

		[DebuggerNonUserCode]
		public static MessageParser<StoryCmdStoryInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(StoryCmdReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => StoryCmdStoryInfo.Descriptor;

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
		public RepeatedField<StoryCmdNode> Nodes => nodes_;

		[DebuggerNonUserCode]
		public StoryCmdStoryInfo()
		{
		}

		[DebuggerNonUserCode]
		public StoryCmdStoryInfo(StoryCmdStoryInfo other)
			: this()
		{
			storyID_ = other.storyID_;
			nodes_ = ((RepeatedField<StoryCmdNode>)(other.nodes_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public StoryCmdStoryInfo Clone()
		{
			return new StoryCmdStoryInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((StoryCmdStoryInfo)(this)).Equals((StoryCmdStoryInfo)(other as StoryCmdStoryInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(StoryCmdStoryInfo other)
		{
			int num = ((other != null) ? 5 : 6);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!((RepeatedField<StoryCmdNode>)(nodes_)).Equals((RepeatedField<StoryCmdNode>)(other.nodes_))) ? 3 : 1);
					break;
				case 4:
					num = ((((StoryCmdStoryInfo)(this)).StoryID != ((StoryCmdStoryInfo)(other)).StoryID) ? 7 : 0);
					break;
				case 2:
					return (byte)(1) != 0;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other == this) ? 2 : 4);
					break;
				case 1:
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
					if (((StoryCmdStoryInfo)(this)).StoryID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0093;
				case 2:
					num2 = ExprUtility.Xor((num2), (((StoryCmdStoryInfo)(this)).StoryID.GetHashCode()));
					goto IL_0093;
				case 0:
					num2 ^= nodes_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0093:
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
						goto __obf_state_8_default;
			__obf_state_8_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StoryCmdStoryInfo)(this)).StoryID));
				goto IL_001e;
			__obf_state_8_1:
				((RepeatedField<StoryCmdNode>)(nodes_)).WriteTo(ref output, (FieldCodec<StoryCmdNode>)(_repeated_nodes_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_8_2;
				}
				return;
			__obf_state_8_default:
				if (((StoryCmdStoryInfo)(this)).StoryID != 0)
				{
					goto __obf_state_8_0;
				}
				goto IL_001e;
			__obf_state_8_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_001e:
				goto __obf_state_8_1;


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
				case 0:
					num2 = ExprUtility.Add((num2), (((RepeatedField<StoryCmdNode>)(nodes_)).CalculateSize((FieldCodec<StoryCmdNode>)(_repeated_nodes_codec))));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((StoryCmdStoryInfo)(this)).StoryID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0064;
				case 2:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((StoryCmdStoryInfo)(this)).StoryID))));
						goto IL_0064;
					}
					IL_0064:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(StoryCmdStoryInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_9_default;
			__obf_state_9_1:
				((StoryCmdStoryInfo)(this)).StoryID = (((StoryCmdStoryInfo)(other)).StoryID);
				goto IL_0034;
			__obf_state_9_default:
				if (((StoryCmdStoryInfo)(other)).StoryID != 0)
				{
					goto __obf_state_9_1;
				}
				goto IL_0034;
			__obf_state_9_0:
				{
					((RepeatedField<StoryCmdNode>)(nodes_)).Add((IEnumerable<StoryCmdNode>)(other.nodes_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0034:
				goto __obf_state_9_0;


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
					default:
						num = ((num2 == (uint)8) ? 4 : 2);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 2:
						num = ((num2 != (uint)18) ? 3 : 0);
						continue;
					case 4:
						((StoryCmdStoryInfo)(this)).StoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((RepeatedField<StoryCmdNode>)(nodes_)).AddEntriesFrom(ref input, (FieldCodec<StoryCmdNode>)(_repeated_nodes_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
