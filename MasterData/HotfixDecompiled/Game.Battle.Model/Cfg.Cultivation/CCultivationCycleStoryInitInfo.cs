namespace Cfg.Cultivation
{
	public sealed class CCultivationCycleStoryInitInfo : IMessage<CCultivationCycleStoryInitInfo>, IMessage, IEquatable<CCultivationCycleStoryInitInfo>, IDeepCloneable<CCultivationCycleStoryInitInfo>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationCycleStoryInitInfo> _parser = new MessageParser<CCultivationCycleStoryInitInfo>(() => new CCultivationCycleStoryInitInfo());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int StoryInitCardInfoListFieldNumber = 2;

		private static readonly FieldCodec<StoryInitCardInfo> _repeated_storyInitCardInfoList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<StoryInitCardInfo>)(StoryInitCardInfo.Parser));

		private readonly RepeatedField<StoryInitCardInfo> storyInitCardInfoList_ = new RepeatedField<StoryInitCardInfo>();

		public const int StoryInitIPCharacterInfoListFieldNumber = 3;

		private static readonly FieldCodec<StoryInitIPCharacterInfo> _repeated_storyInitIPCharacterInfoList_codec = FieldCodec.ForMessage(((uint)(26)), (MessageParser<StoryInitIPCharacterInfo>)(StoryInitIPCharacterInfo.Parser));

		private readonly RepeatedField<StoryInitIPCharacterInfo> storyInitIPCharacterInfoList_ = new RepeatedField<StoryInitIPCharacterInfo>();

		public const int AssistSkillFieldNumber = 4;

		private static readonly FieldCodec<int> _repeated_assistSkill_codec = FieldCodec.ForInt32(((uint)34));

		private readonly RepeatedField<int> assistSkill_ = new RepeatedField<int>();

		public const int AssistCardFieldNumber = 5;

		private static readonly FieldCodec<StoryAssistCardInitItem> _repeated_assistCard_codec = FieldCodec.ForMessage(((uint)(42)), (MessageParser<StoryAssistCardInitItem>)(StoryAssistCardInitItem.Parser));

		private readonly RepeatedField<StoryAssistCardInitItem> assistCard_ = new RepeatedField<StoryAssistCardInitItem>();

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationCycleStoryInitInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[ExprUtility.Add((-201418147), (201418157))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CCultivationCycleStoryInitInfo.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<StoryInitCardInfo> StoryInitCardInfoList => storyInitCardInfoList_;

		[DebuggerNonUserCode]
		public RepeatedField<StoryInitIPCharacterInfo> StoryInitIPCharacterInfoList => storyInitIPCharacterInfoList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> AssistSkill => assistSkill_;

		[DebuggerNonUserCode]
		public RepeatedField<StoryAssistCardInitItem> AssistCard => assistCard_;

		[DebuggerNonUserCode]
		public CCultivationCycleStoryInitInfo()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationCycleStoryInitInfo(CCultivationCycleStoryInitInfo other)
			: this()
		{
			iD_ = other.iD_;
			storyInitCardInfoList_ = ((RepeatedField<StoryInitCardInfo>)(other.storyInitCardInfoList_)).Clone();
			storyInitIPCharacterInfoList_ = ((RepeatedField<StoryInitIPCharacterInfo>)(other.storyInitIPCharacterInfoList_)).Clone();
			assistSkill_ = ((RepeatedField<int>)(other.assistSkill_)).Clone();
			assistCard_ = ((RepeatedField<StoryAssistCardInitItem>)(other.assistCard_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationCycleStoryInitInfo Clone()
		{
			return new CCultivationCycleStoryInitInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CCultivationCycleStoryInitInfo)(this)).Equals((CCultivationCycleStoryInitInfo)(other as CCultivationCycleStoryInitInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationCycleStoryInitInfo other)
		{
			int num = ((other != null) ? 3 : 10);
			while (true)
			{
				switch (num)
				{
				case 13:
					return (byte)(1) != 0;
				case 9:
					num = ((((CCultivationCycleStoryInitInfo)(this)).ID == ((CCultivationCycleStoryInitInfo)(other)).ID) ? 4 : 2);
					break;
				case 1:
					num = (((RepeatedField<StoryInitIPCharacterInfo>)(storyInitIPCharacterInfoList_)).Equals((RepeatedField<StoryInitIPCharacterInfo>)(other.storyInitIPCharacterInfoList_)) ? 6 : 5);
					break;
				case 11:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((other == this) ? 13 : 9);
					break;
				case 0:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 12:
					num = (((RepeatedField<StoryAssistCardInitItem>)(assistCard_)).Equals((RepeatedField<StoryAssistCardInitItem>)(other.assistCard_)) ? 8 : 7);
					break;
				case 4:
					num = (((RepeatedField<StoryInitCardInfo>)(storyInitCardInfoList_)).Equals((RepeatedField<StoryInitCardInfo>)(other.storyInitCardInfoList_)) ? 1 : 11);
					break;
				case 7:
					return (byte)(0) != 0;
				case 6:
					num = ((!((RepeatedField<int>)(assistSkill_)).Equals((RepeatedField<int>)(other.assistSkill_))) ? 0 : 12);
					break;
				case 8:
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
				case 0:
					num2 ^= storyInitCardInfoList_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (storyInitIPCharacterInfoList_.GetHashCode()));
					num2 ^= assistSkill_.GetHashCode();
					num2 ^= assistCard_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CCultivationCycleStoryInitInfo)(this)).ID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0071;
				case 2:
					num2 ^= ((CCultivationCycleStoryInitInfo)(this)).ID.GetHashCode();
					goto IL_0071;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0071:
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
						goto __obf_state_921_default;
			__obf_state_921_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationCycleStoryInitInfo)(this)).ID));
				goto IL_001e;
			__obf_state_921_default:
				if (((CCultivationCycleStoryInitInfo)(this)).ID != 0)
				{
					goto __obf_state_921_0;
				}
				goto IL_001e;
			__obf_state_921_2:
				((RepeatedField<StoryInitCardInfo>)(storyInitCardInfoList_)).WriteTo(ref output, (FieldCodec<StoryInitCardInfo>)(_repeated_storyInitCardInfoList_codec));
				((RepeatedField<StoryInitIPCharacterInfo>)(storyInitIPCharacterInfoList_)).WriteTo(ref output, (FieldCodec<StoryInitIPCharacterInfo>)(_repeated_storyInitIPCharacterInfoList_codec));
				((RepeatedField<int>)(assistSkill_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_assistSkill_codec));
				((RepeatedField<StoryAssistCardInitItem>)(assistCard_)).WriteTo(ref output, (FieldCodec<StoryAssistCardInitItem>)(_repeated_assistCard_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_921_1;
				}
				return;
			__obf_state_921_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_001e:
				goto __obf_state_921_2;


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
					num2 += ((RepeatedField<StoryInitCardInfo>)(storyInitCardInfoList_)).CalculateSize((FieldCodec<StoryInitCardInfo>)(_repeated_storyInitCardInfoList_codec));
					num2 += ((RepeatedField<StoryInitIPCharacterInfo>)(storyInitIPCharacterInfoList_)).CalculateSize((FieldCodec<StoryInitIPCharacterInfo>)(_repeated_storyInitIPCharacterInfoList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(assistSkill_)).CalculateSize((FieldCodec<int>)(_repeated_assistSkill_codec))));
					num2 += ((RepeatedField<StoryAssistCardInitItem>)(assistCard_)).CalculateSize((FieldCodec<StoryAssistCardInitItem>)(_repeated_assistCard_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((CCultivationCycleStoryInitInfo)(this)).ID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00aa;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CCultivationCycleStoryInitInfo)(this)).ID))));
						goto IL_00aa;
					}
					IL_00aa:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationCycleStoryInitInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_922_default;
			__obf_state_922_2:
				((CCultivationCycleStoryInitInfo)(this)).ID = (((CCultivationCycleStoryInitInfo)(other)).ID);
				goto IL_003d;
			__obf_state_922_default:
				if (((CCultivationCycleStoryInitInfo)(other)).ID != 0)
				{
					goto __obf_state_922_2;
				}
				goto IL_003d;
			__obf_state_922_1:
				{
					((RepeatedField<StoryInitCardInfo>)(storyInitCardInfoList_)).Add((IEnumerable<StoryInitCardInfo>)(other.storyInitCardInfoList_));
					((RepeatedField<StoryInitIPCharacterInfo>)(storyInitIPCharacterInfoList_)).Add((IEnumerable<StoryInitIPCharacterInfo>)(other.storyInitIPCharacterInfoList_));
					((RepeatedField<int>)(assistSkill_)).Add((IEnumerable<int>)(other.assistSkill_));
					((RepeatedField<StoryAssistCardInitItem>)(assistCard_)).Add((IEnumerable<StoryAssistCardInitItem>)(other.assistCard_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003d:
				goto __obf_state_922_1;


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
				int num = 12;
				while (true)
				{
					switch (num)
					{
					case 7:
						((RepeatedField<StoryAssistCardInitItem>)(assistCard_)).AddEntriesFrom(ref input, (FieldCodec<StoryAssistCardInitItem>)(_repeated_assistCard_codec));
						break;
					case 12:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					case 9:
						((RepeatedField<StoryInitIPCharacterInfo>)(storyInitIPCharacterInfoList_)).AddEntriesFrom(ref input, (FieldCodec<StoryInitIPCharacterInfo>)(_repeated_storyInitIPCharacterInfoList_codec));
						break;
					case 4:
						((RepeatedField<StoryInitCardInfo>)(storyInitCardInfoList_)).AddEntriesFrom(ref input, (FieldCodec<StoryInitCardInfo>)(_repeated_storyInitCardInfoList_codec));
						break;
					case 0:
						if (num2 != (uint)34)
						{
							num = 13;
							continue;
						}
						goto IL_0114;
					case 13:
						if (num2 != (uint)(42))
						{
							goto IL_00a8;
						}
						num = 7;
						continue;
					case 5:
						num = ((num2 == (uint)8) ? 10 : 6);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 10:
						((CCultivationCycleStoryInitInfo)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						if (num2 == (uint)(26))
						{
							num = 9;
							continue;
						}
						goto IL_00a8;
					case 6:
						num = ((num2 == (uint)18) ? 4 : 11);
						continue;
					case 3:
						((RepeatedField<int>)(assistSkill_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_assistSkill_codec));
						break;
					default:
						num = ((num2 > (uint)(26)) ? 2 : 5);
						continue;
					case 2:
						{
							if (num2 != (uint)32)
							{
								num = 0;
								continue;
							}
							goto IL_0114;
						}
						IL_00a8:
						num = 1;
						continue;
						IL_0114:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
