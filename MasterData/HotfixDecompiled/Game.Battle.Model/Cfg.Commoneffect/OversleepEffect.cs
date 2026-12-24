namespace Cfg.Commoneffect
{
	public sealed class OversleepEffect : IMessage<OversleepEffect>, IMessage, IEquatable<OversleepEffect>, IDeepCloneable<OversleepEffect>, IBufferMessage
	{
		private static readonly MessageParser<OversleepEffect> _parser = new MessageParser<OversleepEffect>(() => new OversleepEffect());

		private UnknownFieldSet _unknownFields;

		public const int PressureThresholdFieldNumber = 1;

		private int pressureThreshold_;

		public const int PressureDecreaseFieldNumber = 2;

		private int pressureDecrease_;

		public const int StoryLogicIdFieldNumber = 3;

		private int storyLogicId_;

		public const int RewardModifyStatusIdFieldNumber = 4;

		private int rewardModifyStatusId_;

		[DebuggerNonUserCode]
		public static MessageParser<OversleepEffect> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[60];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.OversleepEffect.Descriptor;

		[DebuggerNonUserCode]
		public int PressureThreshold
		{
			get
			{
				return pressureThreshold_;
			}
			set
			{
				pressureThreshold_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PressureDecrease
		{
			get
			{
				return pressureDecrease_;
			}
			set
			{
				pressureDecrease_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StoryLogicId
		{
			get
			{
				return storyLogicId_;
			}
			set
			{
				storyLogicId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RewardModifyStatusId
		{
			get
			{
				return rewardModifyStatusId_;
			}
			set
			{
				rewardModifyStatusId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public OversleepEffect()
		{
		}

		[DebuggerNonUserCode]
		public OversleepEffect(OversleepEffect other)
			: this()
		{
			pressureThreshold_ = other.pressureThreshold_;
			pressureDecrease_ = other.pressureDecrease_;
			storyLogicId_ = other.storyLogicId_;
			rewardModifyStatusId_ = other.rewardModifyStatusId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public OversleepEffect Clone()
		{
			return new OversleepEffect(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.OversleepEffect)(this)).Equals((Cfg.Commoneffect.OversleepEffect)(other as OversleepEffect));
		}

		[DebuggerNonUserCode]
		public bool Equals(OversleepEffect other)
		{
			int num = ((other != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((((Cfg.Commoneffect.OversleepEffect)(this)).PressureThreshold == ((Cfg.Commoneffect.OversleepEffect)(other)).PressureThreshold) ? 8 : 0);
					break;
				case 2:
					num = ((other == this) ? 11 : 7);
					break;
				case 10:
					num = ((((Cfg.Commoneffect.OversleepEffect)(this)).StoryLogicId != ((Cfg.Commoneffect.OversleepEffect)(other)).StoryLogicId) ? 6 : 1);
					break;
				case 5:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Commoneffect.OversleepEffect)(this)).PressureDecrease != ((Cfg.Commoneffect.OversleepEffect)(other)).PressureDecrease) ? 5 : 10);
					break;
				case 6:
					return (byte)(0) != 0;
				case 11:
					return (byte)(1) != 0;
				case 1:
					num = ((((Cfg.Commoneffect.OversleepEffect)(this)).RewardModifyStatusId != ((Cfg.Commoneffect.OversleepEffect)(other)).RewardModifyStatusId) ? 4 : 9);
					break;
				case 9:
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
				case 7:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (((Cfg.Commoneffect.OversleepEffect)(this)).StoryLogicId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0119;
				case 9:
					if (((Cfg.Commoneffect.OversleepEffect)(this)).RewardModifyStatusId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00e0;
				case 0:
					num2 ^= ((Cfg.Commoneffect.OversleepEffect)(this)).StoryLogicId.GetHashCode();
					goto IL_0119;
				case 5:
					num2 ^= ((Cfg.Commoneffect.OversleepEffect)(this)).PressureThreshold.GetHashCode();
					goto IL_0071;
				case 2:
					num2 ^= ((Cfg.Commoneffect.OversleepEffect)(this)).RewardModifyStatusId.GetHashCode();
					goto IL_00e0;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.OversleepEffect)(this)).PressureDecrease.GetHashCode()));
					goto IL_0046;
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.OversleepEffect)(this)).PressureThreshold != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0071;
				case 8:
					{
						if (((Cfg.Commoneffect.OversleepEffect)(this)).PressureDecrease != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0046;
					}
					IL_0119:
					num = 9;
					continue;
					IL_0046:
					num = 3;
					continue;
					IL_0071:
					num = 8;
					continue;
					IL_00e0:
					num = 7;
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
						goto __obf_state_1137_default;
			__obf_state_1137_8:
				if (((Cfg.Commoneffect.OversleepEffect)(this)).PressureDecrease != 0)
				{
					goto __obf_state_1137_4;
				}
				goto IL_019e;
			__obf_state_1137_0:
				if (((Cfg.Commoneffect.OversleepEffect)(this)).RewardModifyStatusId != 0)
				{
					goto __obf_state_1137_2;
				}
				goto IL_006f;
			__obf_state_1137_3:
				if (((Cfg.Commoneffect.OversleepEffect)(this)).StoryLogicId != 0)
				{
					goto __obf_state_1137_6;
				}
				goto IL_0186;
			__obf_state_1137_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.OversleepEffect)(this)).PressureThreshold));
				goto IL_00cb;
			__obf_state_1137_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1137_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.OversleepEffect)(this)).PressureDecrease));
				goto IL_019e;
			__obf_state_1137_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.OversleepEffect)(this)).StoryLogicId));
				goto IL_0186;
			__obf_state_1137_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.OversleepEffect)(this)).RewardModifyStatusId));
				goto IL_006f;
			__obf_state_1137_9:
				if (_unknownFields != null)
				{
					goto __obf_state_1137_7;
				}
				return;
			__obf_state_1137_default:
				{
					if (((Cfg.Commoneffect.OversleepEffect)(this)).PressureThreshold != 0)
					{
						goto __obf_state_1137_5;
					}
					goto IL_00cb;
				}
			IL_019e:
				goto __obf_state_1137_3;
			IL_006f:
				goto __obf_state_1137_9;
			IL_00cb:
				goto __obf_state_1137_8;
			IL_0186:
				goto __obf_state_1137_0;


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
					if (((Cfg.Commoneffect.OversleepEffect)(this)).PressureDecrease != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00fe;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.OversleepEffect)(this)).PressureThreshold));
					goto IL_0166;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.OversleepEffect)(this)).PressureThreshold != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0166;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.OversleepEffect)(this)).RewardModifyStatusId))));
					goto IL_0109;
				case 9:
					if (((Cfg.Commoneffect.OversleepEffect)(this)).StoryLogicId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_011f;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.OversleepEffect)(this)).PressureDecrease));
					goto IL_00fe;
				case 7:
					if (((Cfg.Commoneffect.OversleepEffect)(this)).RewardModifyStatusId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0109;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.OversleepEffect)(this)).StoryLogicId))));
					goto IL_011f;
				case 5:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_0166:
					num = 2;
					continue;
					IL_011f:
					num = 7;
					continue;
					IL_0109:
					num = 5;
					continue;
					IL_00fe:
					num = 9;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(OversleepEffect other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1138_default;
			__obf_state_1138_5:
				((Cfg.Commoneffect.OversleepEffect)(this)).RewardModifyStatusId = (((Cfg.Commoneffect.OversleepEffect)(other)).RewardModifyStatusId);
				goto IL_00bf;
			__obf_state_1138_2:
				((Cfg.Commoneffect.OversleepEffect)(this)).PressureDecrease = (((Cfg.Commoneffect.OversleepEffect)(other)).PressureDecrease);
				goto IL_0120;
			__obf_state_1138_4:
				if (((Cfg.Commoneffect.OversleepEffect)(other)).RewardModifyStatusId != 0)
				{
					goto __obf_state_1138_5;
				}
				goto IL_00bf;
			__obf_state_1138_8:
				((Cfg.Commoneffect.OversleepEffect)(this)).StoryLogicId = (((Cfg.Commoneffect.OversleepEffect)(other)).StoryLogicId);
				goto IL_00ca;
			__obf_state_1138_1:
				if (((Cfg.Commoneffect.OversleepEffect)(other)).StoryLogicId != 0)
				{
					goto __obf_state_1138_8;
				}
				goto IL_00ca;
			__obf_state_1138_6:
				if (((Cfg.Commoneffect.OversleepEffect)(other)).PressureDecrease != 0)
				{
					goto __obf_state_1138_2;
				}
				goto IL_0120;
			__obf_state_1138_3:
				((Cfg.Commoneffect.OversleepEffect)(this)).PressureThreshold = (((Cfg.Commoneffect.OversleepEffect)(other)).PressureThreshold);
				goto IL_00fd;
			__obf_state_1138_default:
				if (((Cfg.Commoneffect.OversleepEffect)(other)).PressureThreshold != 0)
				{
					goto __obf_state_1138_3;
				}
				goto IL_00fd;
			__obf_state_1138_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00fd:
				goto __obf_state_1138_6;
			IL_0120:
				goto __obf_state_1138_1;
			IL_00ca:
				goto __obf_state_1138_4;
			IL_00bf:
				goto __obf_state_1138_0;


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
					case 10:
						if (num2 != (uint)16)
						{
							goto IL_00a9;
						}
						num = 9;
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						((Cfg.Commoneffect.OversleepEffect)(this)).StoryLogicId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 6:
						if (num2 != (uint)32)
						{
							goto IL_00a9;
						}
						num = 1;
						continue;
					case 7:
						num = ((num2 == (uint)8) ? 5 : 10);
						continue;
					default:
						num = ((num2 <= (uint)16) ? 7 : 0);
						continue;
					case 1:
						((Cfg.Commoneffect.OversleepEffect)(this)).RewardModifyStatusId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((Cfg.Commoneffect.OversleepEffect)(this)).PressureDecrease = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)(24)) ? 6 : 8);
						continue;
					case 5:
						{
							((Cfg.Commoneffect.OversleepEffect)(this)).PressureThreshold = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_00a9:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
