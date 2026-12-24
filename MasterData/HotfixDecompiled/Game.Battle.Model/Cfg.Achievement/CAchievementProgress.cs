namespace Cfg.Achievement
{
	public sealed class CAchievementProgress : IMessage<CAchievementProgress>, IMessage, IEquatable<CAchievementProgress>, IDeepCloneable<CAchievementProgress>, IBufferMessage
	{
		private static readonly MessageParser<CAchievementProgress> _parser = new MessageParser<CAchievementProgress>(() => new CAchievementProgress());

		private UnknownFieldSet _unknownFields;

		public const int ProgressFieldNumber = 1;

		private int progress_;

		public const int RewardListFieldNumber = 2;

		private static readonly FieldCodec<Reward> _repeated_rewardList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<Cfg.Achievement.Reward>)(Cfg.Achievement.Reward.Parser));

		private readonly RepeatedField<Reward> rewardList_ = new RepeatedField<Reward>();

		[DebuggerNonUserCode]
		public static MessageParser<CAchievementProgress> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgAchievementReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2097817526), (-2097817525))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Achievement.CAchievementProgress.Descriptor;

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
		public RepeatedField<Reward> RewardList => rewardList_;

		[DebuggerNonUserCode]
		public CAchievementProgress()
		{
		}

		[DebuggerNonUserCode]
		public CAchievementProgress(CAchievementProgress other)
			: this()
		{
			progress_ = other.progress_;
			rewardList_ = ((RepeatedField<Cfg.Achievement.Reward>)(other.rewardList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CAchievementProgress Clone()
		{
			return new CAchievementProgress(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Achievement.CAchievementProgress)(this)).Equals((Cfg.Achievement.CAchievementProgress)(other as CAchievementProgress));
		}

		[DebuggerNonUserCode]
		public bool Equals(CAchievementProgress other)
		{
			int num = ((other != null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = (((RepeatedField<Cfg.Achievement.Reward>)(rewardList_)).Equals((RepeatedField<Cfg.Achievement.Reward>)(other.rewardList_)) ? 2 : 5);
					break;
				case 3:
					num = ((other != this) ? 1 : 0);
					break;
				case 1:
					num = ((((Cfg.Achievement.CAchievementProgress)(this)).Progress == ((Cfg.Achievement.CAchievementProgress)(other)).Progress) ? 7 : 6);
					break;
				case 0:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 2:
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
				case 3:
					num2 = ExprUtility.Xor((num2), (rewardList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 ^= ((Cfg.Achievement.CAchievementProgress)(this)).Progress.GetHashCode();
					goto IL_007f;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = 1;
						if (((Cfg.Achievement.CAchievementProgress)(this)).Progress != 0)
						{
							num = 0;
							continue;
						}
						goto IL_007f;
					}
					IL_007f:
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
						goto __obf_state_1471_default;
			__obf_state_1471_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Achievement.CAchievementProgress)(this)).Progress));
				goto IL_001e;
			__obf_state_1471_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1471_3:
				((RepeatedField<Cfg.Achievement.Reward>)(rewardList_)).WriteTo(ref output, (FieldCodec<Cfg.Achievement.Reward>)(_repeated_rewardList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1471_2;
				}
				return;
			__obf_state_1471_default:
				{
					if (((Cfg.Achievement.CAchievementProgress)(this)).Progress != 0)
					{
						goto __obf_state_1471_0;
					}
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_1471_3;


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
				default:
					num2 = 0;
					if (((Cfg.Achievement.CAchievementProgress)(this)).Progress != 0)
					{
						num = 2;
						continue;
					}
					goto IL_008c;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Achievement.CAchievementProgress)(this)).Progress));
					goto IL_008c;
				case 3:
					{
						num2 += ((RepeatedField<Cfg.Achievement.Reward>)(rewardList_)).CalculateSize((FieldCodec<Cfg.Achievement.Reward>)(_repeated_rewardList_codec));
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_008c:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CAchievementProgress other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1472_default;
			__obf_state_1472_0:
				((Cfg.Achievement.CAchievementProgress)(this)).Progress = (((Cfg.Achievement.CAchievementProgress)(other)).Progress);
				goto IL_0049;
			__obf_state_1472_default:
				if (((Cfg.Achievement.CAchievementProgress)(other)).Progress != 0)
				{
					goto __obf_state_1472_0;
				}
				goto IL_0049;
			__obf_state_1472_1:
				{
					((RepeatedField<Cfg.Achievement.Reward>)(rewardList_)).Add((IEnumerable<Cfg.Achievement.Reward>)(other.rewardList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0049:
				goto __obf_state_1472_1;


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
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((Cfg.Achievement.CAchievementProgress)(this)).Progress = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					default:
						num = ((num2 == (uint)8) ? 1 : 2);
						continue;
					case 2:
						num = ((num2 == (uint)18) ? 4 : 0);
						continue;
					case 4:
						((RepeatedField<Cfg.Achievement.Reward>)(rewardList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Achievement.Reward>)(_repeated_rewardList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
