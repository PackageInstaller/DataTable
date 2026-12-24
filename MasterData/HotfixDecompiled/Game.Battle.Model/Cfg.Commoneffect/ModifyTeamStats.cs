namespace Cfg.Commoneffect
{
	public sealed class ModifyTeamStats : IMessage<ModifyTeamStats>, IMessage, IEquatable<ModifyTeamStats>, IDeepCloneable<ModifyTeamStats>, IBufferMessage
	{
		private static readonly MessageParser<ModifyTeamStats> _parser = new MessageParser<ModifyTeamStats>(() => new ModifyTeamStats());

		private UnknownFieldSet _unknownFields;

		public const int RewardTypeFieldNumber = 1;

		private global::Cfg.Cultivation.ERewardType rewardType_;

		[DebuggerNonUserCode]
		public static MessageParser<ModifyTeamStats> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[11];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.ModifyTeamStats.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.ERewardType RewardType
		{
			get
			{
				return rewardType_;
			}
			set
			{
				rewardType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ModifyTeamStats()
		{
		}

		[DebuggerNonUserCode]
		public ModifyTeamStats(ModifyTeamStats other)
			: this()
		{
			rewardType_ = other.rewardType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ModifyTeamStats Clone()
		{
			return new ModifyTeamStats(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.ModifyTeamStats)(this)).Equals((Cfg.Commoneffect.ModifyTeamStats)(other as ModifyTeamStats));
		}

		[DebuggerNonUserCode]
		public bool Equals(ModifyTeamStats other)
		{
			int num = ((other != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other == this) ? 5 : 3);
					break;
				case 5:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Commoneffect.ModifyTeamStats)(this)).RewardType == ((Cfg.Commoneffect.ModifyTeamStats)(other)).RewardType) ? 4 : 0);
					break;
				case 4:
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
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.ModifyTeamStats)(this)).RewardType != global::Cfg.Cultivation.ERewardType.Fans)
					{
						num = 0;
						continue;
					}
					goto IL_0026;
				case 0:
					{
						num2 ^= ((Cfg.Commoneffect.ModifyTeamStats)(this)).RewardType.GetHashCode();
						goto IL_0026;
					}
					IL_0026:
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
						goto __obf_state_1068_default;
			__obf_state_1068_default:
				if (((Cfg.Commoneffect.ModifyTeamStats)(this)).RewardType != global::Cfg.Cultivation.ERewardType.Fans)
				{
					goto __obf_state_1068_0;
				}
				goto IL_0045;
			__obf_state_1068_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1068_2:
				if (_unknownFields != null)
				{
					goto __obf_state_1068_1;
				}
				return;
			__obf_state_1068_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.ModifyTeamStats)(this)).RewardType));
					goto IL_0045;
				}
			IL_0045:
				goto __obf_state_1068_2;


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
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.ModifyTeamStats)(this)).RewardType != global::Cfg.Cultivation.ERewardType.Fans)
					{
						num = 2;
						continue;
					}
					goto IL_001e;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.ModifyTeamStats)(this)).RewardType));
					goto IL_001e;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_001e:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ModifyTeamStats other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1069_default;
			__obf_state_1069_0:
				((Cfg.Commoneffect.ModifyTeamStats)(this)).RewardType = (Cfg.Cultivation.ERewardType)((int)((Cfg.Commoneffect.ModifyTeamStats)(other)).RewardType);
				goto IL_001c;
			__obf_state_1069_default:
				if (((Cfg.Commoneffect.ModifyTeamStats)(other)).RewardType != global::Cfg.Cultivation.ERewardType.Fans)
				{
					goto __obf_state_1069_0;
				}
				goto IL_001c;
			__obf_state_1069_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_1069_2;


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
						((Cfg.Commoneffect.ModifyTeamStats)(this)).RewardType = (Cfg.Cultivation.ERewardType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 1);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
