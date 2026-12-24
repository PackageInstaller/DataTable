namespace Cfg.IpCharacter
{
	public sealed class PersonalStoryProgressItem : IMessage<PersonalStoryProgressItem>, IMessage, IEquatable<PersonalStoryProgressItem>, IDeepCloneable<PersonalStoryProgressItem>, IBufferMessage
	{
		private static readonly MessageParser<PersonalStoryProgressItem> _parser = new MessageParser<PersonalStoryProgressItem>(() => new PersonalStoryProgressItem());

		private UnknownFieldSet _unknownFields;

		public const int ProgressFieldNumber = 1;

		private int progress_;

		public const int RewardListFieldNumber = 2;

		private static readonly FieldCodec<PersonalStoryRewardItem> _repeated_rewardList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<PersonalStoryRewardItem>)(PersonalStoryRewardItem.Parser));

		private readonly RepeatedField<PersonalStoryRewardItem> rewardList_ = new RepeatedField<PersonalStoryRewardItem>();

		[DebuggerNonUserCode]
		public static MessageParser<PersonalStoryProgressItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[20];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PersonalStoryProgressItem.Descriptor;

		[DebuggerNonUserCode]
		public int Progress
		{
			get
			{
				return progress_;
			}
			set
			{
				progress_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<PersonalStoryRewardItem> RewardList => rewardList_;

		[DebuggerNonUserCode]
		public PersonalStoryProgressItem()
		{
		}

		[DebuggerNonUserCode]
		public PersonalStoryProgressItem(PersonalStoryProgressItem other)
			: this()
		{
			progress_ = other.progress_;
			rewardList_ = ((RepeatedField<PersonalStoryRewardItem>)(other.rewardList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PersonalStoryProgressItem Clone()
		{
			return new PersonalStoryProgressItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PersonalStoryProgressItem)(this)).Equals((PersonalStoryProgressItem)(other as PersonalStoryProgressItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(PersonalStoryProgressItem other)
		{
			int num = ((other != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other != this) ? 0 : 6);
					break;
				case 0:
					num = ((((PersonalStoryProgressItem)(this)).Progress == ((PersonalStoryProgressItem)(other)).Progress) ? 5 : 4);
					break;
				case 4:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = (((RepeatedField<PersonalStoryRewardItem>)(rewardList_)).Equals((RepeatedField<PersonalStoryRewardItem>)(other.rewardList_)) ? 3 : 7);
					break;
				case 3:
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
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((PersonalStoryProgressItem)(this)).Progress != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0061;
				case 1:
					num2 ^= rewardList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					{
						num2 ^= ((PersonalStoryProgressItem)(this)).Progress.GetHashCode();
						goto IL_0061;
					}
					IL_0061:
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
						goto __obf_state_842_default;
			__obf_state_842_1:
				((RepeatedField<PersonalStoryRewardItem>)(rewardList_)).WriteTo(ref output, (FieldCodec<PersonalStoryRewardItem>)(_repeated_rewardList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_842_3;
				}
				return;
			__obf_state_842_default:
				if (((PersonalStoryProgressItem)(this)).Progress != 0)
				{
					goto __obf_state_842_2;
				}
				goto IL_0060;
			__obf_state_842_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_842_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PersonalStoryProgressItem)(this)).Progress));
					goto IL_0060;
				}
			IL_0060:
				goto __obf_state_842_1;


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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((PersonalStoryProgressItem)(this)).Progress != 0)
					{
						num = 1;
						continue;
					}
					goto IL_001e;
				case 2:
					num2 = ExprUtility.Add((num2), (((RepeatedField<PersonalStoryRewardItem>)(rewardList_)).CalculateSize((FieldCodec<PersonalStoryRewardItem>)(_repeated_rewardList_codec))));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((PersonalStoryProgressItem)(this)).Progress))));
						goto IL_001e;
					}
					IL_001e:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PersonalStoryProgressItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_843_default;
			__obf_state_843_default:
				if (((PersonalStoryProgressItem)(other)).Progress != 0)
				{
					goto __obf_state_843_1;
				}
				goto IL_0049;
			__obf_state_843_1:
				((PersonalStoryProgressItem)(this)).Progress = (((PersonalStoryProgressItem)(other)).Progress);
				goto IL_0049;
			__obf_state_843_2:
				{
					((RepeatedField<PersonalStoryRewardItem>)(rewardList_)).Add((IEnumerable<PersonalStoryRewardItem>)(other.rewardList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0049:
				goto __obf_state_843_2;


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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 2:
						((RepeatedField<PersonalStoryRewardItem>)(rewardList_)).AddEntriesFrom(ref input, (FieldCodec<PersonalStoryRewardItem>)(_repeated_rewardList_codec));
						break;
					default:
						num = ((num2 != (uint)8) ? 4 : 5);
						continue;
					case 5:
						((PersonalStoryProgressItem)(this)).Progress = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 != (uint)18) ? 1 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
