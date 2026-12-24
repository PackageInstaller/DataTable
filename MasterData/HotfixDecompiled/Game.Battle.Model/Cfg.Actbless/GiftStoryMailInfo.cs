namespace Cfg.Actbless
{
	public sealed class GiftStoryMailInfo : IMessage<GiftStoryMailInfo>, IMessage, IEquatable<GiftStoryMailInfo>, IDeepCloneable<GiftStoryMailInfo>, IBufferMessage
	{
		private static readonly MessageParser<GiftStoryMailInfo> _parser = new MessageParser<GiftStoryMailInfo>(() => new GiftStoryMailInfo());

		private UnknownFieldSet _unknownFields;

		public const int IpIDFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum ipID_;

		public const int TemplateMailIDFieldNumber = 2;

		private int templateMailID_;

		public const int RewardListFieldNumber = 3;

		private static readonly FieldCodec<Reward> _repeated_rewardList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((2138361805), (-2138361779))), (MessageParser<Cfg.Actbless.Reward>)(Cfg.Actbless.Reward.Parser));

		private readonly RepeatedField<Reward> rewardList_ = new RepeatedField<Reward>();

		[DebuggerNonUserCode]
		public static MessageParser<GiftStoryMailInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgActblessReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => GiftStoryMailInfo.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpID
		{
			get
			{
				return ipID_;
			}
			set
			{
				ipID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TemplateMailID
		{
			get
			{
				return templateMailID_;
			}
			set
			{
				templateMailID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<Reward> RewardList => rewardList_;

		[DebuggerNonUserCode]
		public GiftStoryMailInfo()
		{
		}

		[DebuggerNonUserCode]
		public GiftStoryMailInfo(GiftStoryMailInfo other)
			: this()
		{
			ipID_ = other.ipID_;
			templateMailID_ = other.templateMailID_;
			rewardList_ = ((RepeatedField<Cfg.Actbless.Reward>)(other.rewardList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public GiftStoryMailInfo Clone()
		{
			return new GiftStoryMailInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((GiftStoryMailInfo)(this)).Equals((GiftStoryMailInfo)(other as GiftStoryMailInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(GiftStoryMailInfo other)
		{
			int num = ((other != null) ? 3 : 7);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((GiftStoryMailInfo)(this)).IpID == ((GiftStoryMailInfo)(other)).IpID) ? 0 : 4);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((other == this) ? 9 : 5);
					break;
				case 2:
					num = ((!((RepeatedField<Cfg.Actbless.Reward>)(rewardList_)).Equals((RepeatedField<Cfg.Actbless.Reward>)(other.rewardList_))) ? 6 : 1);
					break;
				case 0:
					num = ((((GiftStoryMailInfo)(this)).TemplateMailID != ((GiftStoryMailInfo)(other)).TemplateMailID) ? 8 : 2);
					break;
				case 9:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= rewardList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((GiftStoryMailInfo)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 4;
						continue;
					}
					goto IL_00eb;
				case 5:
					if (((GiftStoryMailInfo)(this)).TemplateMailID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00bf;
				case 4:
					num2 ^= ((GiftStoryMailInfo)(this)).IpID.GetHashCode();
					goto IL_00eb;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (((GiftStoryMailInfo)(this)).TemplateMailID.GetHashCode()));
						goto IL_00bf;
					}
					IL_00bf:
					num = 1;
					continue;
					IL_00eb:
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
						goto __obf_state_1453_default;
			__obf_state_1453_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((GiftStoryMailInfo)(this)).IpID));
				goto IL_0051;
			__obf_state_1453_5:
				((RepeatedField<Cfg.Actbless.Reward>)(rewardList_)).WriteTo(ref output, (FieldCodec<Cfg.Actbless.Reward>)(_repeated_rewardList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1453_0;
				}
				return;
			__obf_state_1453_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((GiftStoryMailInfo)(this)).TemplateMailID));
				goto IL_00dd;
			__obf_state_1453_2:
				if (((GiftStoryMailInfo)(this)).TemplateMailID != 0)
				{
					goto __obf_state_1453_3;
				}
				goto IL_00dd;
			__obf_state_1453_default:
				if (((GiftStoryMailInfo)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1453_1;
				}
				goto IL_0051;
			__obf_state_1453_0:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0051:
				goto __obf_state_1453_2;
			IL_00dd:
				goto __obf_state_1453_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += ((RepeatedField<Cfg.Actbless.Reward>)(rewardList_)).CalculateSize((FieldCodec<Cfg.Actbless.Reward>)(_repeated_rewardList_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					if (((GiftStoryMailInfo)(this)).TemplateMailID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_012a;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((GiftStoryMailInfo)(this)).TemplateMailID))));
					goto IL_012a;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((GiftStoryMailInfo)(this)).IpID))));
					goto IL_0140;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((GiftStoryMailInfo)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
						{
							num = 1;
							continue;
						}
						goto IL_0140;
					}
					IL_012a:
					num = 0;
					continue;
					IL_0140:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(GiftStoryMailInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1454_default;
			__obf_state_1454_2:
				((GiftStoryMailInfo)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)((int)((GiftStoryMailInfo)(other)).IpID);
				goto IL_0079;
			__obf_state_1454_0:
				((GiftStoryMailInfo)(this)).TemplateMailID = (((GiftStoryMailInfo)(other)).TemplateMailID);
				goto IL_0071;
			__obf_state_1454_default:
				if (((GiftStoryMailInfo)(other)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1454_2;
				}
				goto IL_0079;
			__obf_state_1454_4:
				if (((GiftStoryMailInfo)(other)).TemplateMailID != 0)
				{
					goto __obf_state_1454_0;
				}
				goto IL_0071;
			__obf_state_1454_1:
				{
					((RepeatedField<Cfg.Actbless.Reward>)(rewardList_)).Add((IEnumerable<Cfg.Actbless.Reward>)(other.rewardList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0079:
				goto __obf_state_1454_4;
			IL_0071:
				goto __obf_state_1454_1;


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
					case 0:
						((GiftStoryMailInfo)(this)).TemplateMailID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 7 : 4);
						continue;
					case 4:
						((GiftStoryMailInfo)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 7:
						num = ((num2 == (uint)16) ? 0 : 5);
						continue;
					case 3:
						((RepeatedField<Cfg.Actbless.Reward>)(rewardList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Actbless.Reward>)(_repeated_rewardList_codec));
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 5:
						num = ((num2 != (uint)(26)) ? 6 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
