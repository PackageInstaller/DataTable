namespace Cfg.Storyarchive
{
	public sealed class CBranch : IMessage<CBranch>, IMessage, IEquatable<CBranch>, IDeepCloneable<CBranch>, IBufferMessage
	{
		private static readonly MessageParser<CBranch> _parser = new MessageParser<CBranch>(() => new CBranch());

		private UnknownFieldSet _unknownFields;

		public const int StoryIDFieldNumber = 1;

		private int storyID_;

		public const int BranchItemListFieldNumber = 2;

		private static readonly FieldCodec<BranchItem> _repeated_branchItemList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<Cfg.Storyarchive.BranchItem>)(Cfg.Storyarchive.BranchItem.Parser));

		private readonly RepeatedField<BranchItem> branchItemList_ = new RepeatedField<BranchItem>();

		[DebuggerNonUserCode]
		public static MessageParser<CBranch> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryarchiveReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2097817526), (-2097817525))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Storyarchive.CBranch.Descriptor;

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
		public RepeatedField<BranchItem> BranchItemList => branchItemList_;

		[DebuggerNonUserCode]
		public CBranch()
		{
		}

		[DebuggerNonUserCode]
		public CBranch(CBranch other)
			: this()
		{
			storyID_ = other.storyID_;
			branchItemList_ = ((RepeatedField<Cfg.Storyarchive.BranchItem>)(other.branchItemList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CBranch Clone()
		{
			return new CBranch(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Storyarchive.CBranch)(this)).Equals((Cfg.Storyarchive.CBranch)(other as CBranch));
		}

		[DebuggerNonUserCode]
		public bool Equals(CBranch other)
		{
			int num = ((other == null) ? 1 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 7:
					return (byte)(1) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = (((RepeatedField<Cfg.Storyarchive.BranchItem>)(branchItemList_)).Equals((RepeatedField<Cfg.Storyarchive.BranchItem>)(other.branchItemList_)) ? 3 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 7 : 2);
					break;
				case 2:
					num = ((((Cfg.Storyarchive.CBranch)(this)).StoryID != ((Cfg.Storyarchive.CBranch)(other)).StoryID) ? 6 : 5);
					break;
				case 3:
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
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Storyarchive.CBranch)(this)).StoryID.GetHashCode()));
					goto IL_0082;
				default:
					num2 = 1;
					if (((Cfg.Storyarchive.CBranch)(this)).StoryID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0082;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					{
						num2 ^= branchItemList_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0082:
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
						goto __obf_state_420_default;
			__obf_state_420_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyarchive.CBranch)(this)).StoryID));
				goto IL_004e;
			__obf_state_420_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_420_default:
				if (((Cfg.Storyarchive.CBranch)(this)).StoryID != 0)
				{
					goto __obf_state_420_2;
				}
				goto IL_004e;
			__obf_state_420_3:
				{
					((RepeatedField<Cfg.Storyarchive.BranchItem>)(branchItemList_)).WriteTo(ref output, (FieldCodec<Cfg.Storyarchive.BranchItem>)(_repeated_branchItemList_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_420_0;
					}
					return;
				}
			IL_004e:
				goto __obf_state_420_3;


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
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					num2 += ((RepeatedField<Cfg.Storyarchive.BranchItem>)(branchItemList_)).CalculateSize((FieldCodec<Cfg.Storyarchive.BranchItem>)(_repeated_branchItemList_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Storyarchive.CBranch)(this)).StoryID))));
					goto IL_0074;
				default:
					{
						num2 = 0;
						if (((Cfg.Storyarchive.CBranch)(this)).StoryID != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0074;
					}
					IL_0074:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CBranch other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_421_default;
			__obf_state_421_default:
				if (((Cfg.Storyarchive.CBranch)(other)).StoryID != 0)
				{
					goto __obf_state_421_1;
				}
				goto IL_0059;
			__obf_state_421_1:
				((Cfg.Storyarchive.CBranch)(this)).StoryID = (((Cfg.Storyarchive.CBranch)(other)).StoryID);
				goto IL_0059;
			__obf_state_421_0:
				{
					((RepeatedField<Cfg.Storyarchive.BranchItem>)(branchItemList_)).Add((IEnumerable<Cfg.Storyarchive.BranchItem>)(other.branchItemList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_421_0;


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
					case 1:
						((Cfg.Storyarchive.CBranch)(this)).StoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 == (uint)18) ? 3 : 5);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 1);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 3:
						((RepeatedField<Cfg.Storyarchive.BranchItem>)(branchItemList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Storyarchive.BranchItem>)(_repeated_branchItemList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
