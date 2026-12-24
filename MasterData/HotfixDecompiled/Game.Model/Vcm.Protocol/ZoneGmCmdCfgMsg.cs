namespace Vcm.Protocol
{
	public sealed class ZoneGmCmdCfgMsg : IMessage<ZoneGmCmdCfgMsg>, IMessage, IEquatable<ZoneGmCmdCfgMsg>, IDeepCloneable<ZoneGmCmdCfgMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGmCmdCfgMsg> _parser = new MessageParser<ZoneGmCmdCfgMsg>(() => new ZoneGmCmdCfgMsg());

		private UnknownFieldSet _unknownFields;

		public const int StoryFieldListFieldNumber = 1;

		private static readonly FieldCodec<Cfg.Story.GlobalStoryField> _repeated_storyFieldList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Story.GlobalStoryField>)(Cfg.Story.GlobalStoryField.Parser));

		private readonly RepeatedField<Cfg.Story.GlobalStoryField> storyFieldList_ = new RepeatedField<Cfg.Story.GlobalStoryField>();

		public const int VtuberUnlockIpIdListFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_vtuberUnlockIpIdList_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> vtuberUnlockIpIdList_ = new RepeatedField<int>();

		public const int AssistEffectListFieldNumber = 3;

		private static readonly FieldCodec<CAssistEffectConf> _repeated_assistEffectList_codec = FieldCodec.ForMessage(((uint)(26)), (MessageParser<CAssistEffectConf>)(CAssistEffectConf.Parser));

		private readonly RepeatedField<CAssistEffectConf> assistEffectList_ = new RepeatedField<CAssistEffectConf>();

		public const int StoryLogicListFieldNumber = 4;

		private static readonly FieldCodec<Cfg.Story.CTbStoryLogic> _repeated_storyLogicList_codec = FieldCodec.ForMessage(((uint)34), (MessageParser<Cfg.Story.CTbStoryLogic>)(Cfg.Story.CTbStoryLogic.Parser));

		private readonly RepeatedField<Cfg.Story.CTbStoryLogic> storyLogicList_ = new RepeatedField<Cfg.Story.CTbStoryLogic>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGmCmdCfgMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[25];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGmCmdCfgMsg.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<Cfg.Story.GlobalStoryField> StoryFieldList => storyFieldList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> VtuberUnlockIpIdList => vtuberUnlockIpIdList_;

		[DebuggerNonUserCode]
		public RepeatedField<CAssistEffectConf> AssistEffectList => assistEffectList_;

		[DebuggerNonUserCode]
		public RepeatedField<Cfg.Story.CTbStoryLogic> StoryLogicList => storyLogicList_;

		[DebuggerNonUserCode]
		public ZoneGmCmdCfgMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGmCmdCfgMsg(ZoneGmCmdCfgMsg other)
			: this()
		{
			storyFieldList_ = ((RepeatedField<Cfg.Story.GlobalStoryField>)(other.storyFieldList_)).Clone();
			vtuberUnlockIpIdList_ = ((RepeatedField<int>)(other.vtuberUnlockIpIdList_)).Clone();
			assistEffectList_ = ((RepeatedField<CAssistEffectConf>)(other.assistEffectList_)).Clone();
			storyLogicList_ = ((RepeatedField<Cfg.Story.CTbStoryLogic>)(other.storyLogicList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGmCmdCfgMsg Clone()
		{
			return new ZoneGmCmdCfgMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGmCmdCfgMsg)(this)).Equals((ZoneGmCmdCfgMsg)(other as ZoneGmCmdCfgMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGmCmdCfgMsg other)
		{
			int num = ((other == null) ? 3 : 10);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((other != this) ? 5 : 0);
					break;
				case 5:
					num = ((!((RepeatedField<Cfg.Story.GlobalStoryField>)(storyFieldList_)).Equals((RepeatedField<Cfg.Story.GlobalStoryField>)(other.storyFieldList_))) ? 8 : 2);
					break;
				case 7:
					num = (((RepeatedField<CAssistEffectConf>)(assistEffectList_)).Equals((RepeatedField<CAssistEffectConf>)(other.assistEffectList_)) ? 1 : 4);
					break;
				case 2:
					num = ((!((RepeatedField<int>)(vtuberUnlockIpIdList_)).Equals((RepeatedField<int>)(other.vtuberUnlockIpIdList_))) ? 9 : 7);
					break;
				case 1:
					num = (((RepeatedField<Cfg.Story.CTbStoryLogic>)(storyLogicList_)).Equals((RepeatedField<Cfg.Story.CTbStoryLogic>)(other.storyLogicList_)) ? 6 : 11);
					break;
				case 8:
					return (byte)(0) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)(0) != 0;
				case 6:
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
				default:
					num2 = 1;
					num2 ^= storyFieldList_.GetHashCode();
					num2 ^= vtuberUnlockIpIdList_.GetHashCode();
					num2 ^= assistEffectList_.GetHashCode();
					num2 ^= storyLogicList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0064;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_0064:
				num = 0;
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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((RepeatedField<Cfg.Story.GlobalStoryField>)(storyFieldList_)).WriteTo(ref output, (FieldCodec<Cfg.Story.GlobalStoryField>)(_repeated_storyFieldList_codec));
					((RepeatedField<int>)(vtuberUnlockIpIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_vtuberUnlockIpIdList_codec));
					((RepeatedField<CAssistEffectConf>)(assistEffectList_)).WriteTo(ref output, (FieldCodec<CAssistEffectConf>)(_repeated_assistEffectList_codec));
					((RepeatedField<Cfg.Story.CTbStoryLogic>)(storyLogicList_)).WriteTo(ref output, (FieldCodec<Cfg.Story.CTbStoryLogic>)(_repeated_storyLogicList_codec));
					if (_unknownFields != null)
					{
						break;
					}
					return;
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 0;
			}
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Story.GlobalStoryField>)(storyFieldList_)).CalculateSize((FieldCodec<Cfg.Story.GlobalStoryField>)(_repeated_storyFieldList_codec))));
					num2 += ((RepeatedField<int>)(vtuberUnlockIpIdList_)).CalculateSize((FieldCodec<int>)(_repeated_vtuberUnlockIpIdList_codec));
					num2 += ((RepeatedField<CAssistEffectConf>)(assistEffectList_)).CalculateSize((FieldCodec<CAssistEffectConf>)(_repeated_assistEffectList_codec));
					num2 += ((RepeatedField<Cfg.Story.CTbStoryLogic>)(storyLogicList_)).CalculateSize((FieldCodec<Cfg.Story.CTbStoryLogic>)(_repeated_storyLogicList_codec));
					if (_unknownFields != null)
					{
						goto IL_0095;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_0095:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGmCmdCfgMsg other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Story.GlobalStoryField>)(storyFieldList_)).Add((IEnumerable<Cfg.Story.GlobalStoryField>)(other.storyFieldList_));
				((RepeatedField<int>)(vtuberUnlockIpIdList_)).Add((IEnumerable<int>)(other.vtuberUnlockIpIdList_));
				((RepeatedField<CAssistEffectConf>)(assistEffectList_)).Add((IEnumerable<CAssistEffectConf>)(other.assistEffectList_));
				((RepeatedField<Cfg.Story.CTbStoryLogic>)(storyLogicList_)).Add((IEnumerable<Cfg.Story.CTbStoryLogic>)(other.storyLogicList_));
				_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
			}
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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 6:
						if (num2 == (uint)34)
						{
							num = 4;
							continue;
						}
						goto IL_0074;
					default:
						num = ((num2 <= (uint)16) ? 1 : 3);
						continue;
					case 1:
						num = ((num2 == (uint)(10)) ? 7 : 11);
						continue;
					case 8:
						num = ((num2 != (uint)(26)) ? 6 : 9);
						continue;
					case 0:
						((RepeatedField<int>)(vtuberUnlockIpIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_vtuberUnlockIpIdList_codec));
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 10;
							continue;
						}
						return;
					case 9:
						((RepeatedField<CAssistEffectConf>)(assistEffectList_)).AddEntriesFrom(ref input, (FieldCodec<CAssistEffectConf>)(_repeated_assistEffectList_codec));
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((RepeatedField<Cfg.Story.CTbStoryLogic>)(storyLogicList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Story.CTbStoryLogic>)(_repeated_storyLogicList_codec));
						break;
					case 3:
						if (num2 != (uint)18)
						{
							num = 8;
							continue;
						}
						goto IL_0099;
					case 11:
						if (num2 != (uint)16)
						{
							goto IL_0074;
						}
						goto IL_0099;
					case 7:
						{
							((RepeatedField<Cfg.Story.GlobalStoryField>)(storyFieldList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Story.GlobalStoryField>)(_repeated_storyFieldList_codec));
							break;
						}
						IL_0099:
						num = 0;
						continue;
						IL_0074:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
