namespace Cfg.Assist
{
	public sealed class CAssistSkillEnergy : IMessage<CAssistSkillEnergy>, IMessage, IEquatable<CAssistSkillEnergy>, IDeepCloneable<CAssistSkillEnergy>, IBufferMessage
	{
		private static readonly MessageParser<CAssistSkillEnergy> _parser = new MessageParser<CAssistSkillEnergy>(() => new CAssistSkillEnergy());

		private UnknownFieldSet _unknownFields;

		public const int EnergyCountFieldNumber = 1;

		private int energyCount_;

		public const int UnlockCostListFieldNumber = 2;

		private static readonly FieldCodec<CAssistUpgradItem> _repeated_unlockCostList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<CAssistUpgradItem>)(CAssistUpgradItem.Parser));

		private readonly RepeatedField<CAssistUpgradItem> unlockCostList_ = new RepeatedField<CAssistUpgradItem>();

		[DebuggerNonUserCode]
		public static MessageParser<CAssistSkillEnergy> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgAssistReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CAssistSkillEnergy.Descriptor;

		[DebuggerNonUserCode]
		public int EnergyCount
		{
			get
			{
				return energyCount_;
			}
			set
			{
				energyCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<CAssistUpgradItem> UnlockCostList => unlockCostList_;

		[DebuggerNonUserCode]
		public CAssistSkillEnergy()
		{
		}

		[DebuggerNonUserCode]
		public CAssistSkillEnergy(CAssistSkillEnergy other)
			: this()
		{
			energyCount_ = other.energyCount_;
			unlockCostList_ = ((RepeatedField<CAssistUpgradItem>)(other.unlockCostList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CAssistSkillEnergy Clone()
		{
			return new CAssistSkillEnergy(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CAssistSkillEnergy)(this)).Equals((CAssistSkillEnergy)(other as CAssistSkillEnergy));
		}

		[DebuggerNonUserCode]
		public bool Equals(CAssistSkillEnergy other)
		{
			int num = ((other == null) ? 7 : 6);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((!((RepeatedField<CAssistUpgradItem>)(unlockCostList_)).Equals((RepeatedField<CAssistUpgradItem>)(other.unlockCostList_))) ? 4 : 3);
					break;
				case 1:
					num = ((((CAssistSkillEnergy)(this)).EnergyCount != ((CAssistSkillEnergy)(other)).EnergyCount) ? 2 : 5);
					break;
				case 4:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 6:
					num = ((other != this) ? 1 : 0);
					break;
				case 3:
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
					num2 = 1;
					if (((CAssistSkillEnergy)(this)).EnergyCount != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0059;
				case 0:
					num2 ^= ((CAssistSkillEnergy)(this)).EnergyCount.GetHashCode();
					goto IL_0059;
				case 2:
					num2 = ExprUtility.Xor((num2), (unlockCostList_.GetHashCode()));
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
					IL_0059:
					num = 2;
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
						goto __obf_state_1432_default;
			__obf_state_1432_0:
				((RepeatedField<CAssistUpgradItem>)(unlockCostList_)).WriteTo(ref output, (FieldCodec<CAssistUpgradItem>)(_repeated_unlockCostList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1432_1;
				}
				return;
			__obf_state_1432_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CAssistSkillEnergy)(this)).EnergyCount));
				goto IL_001e;
			__obf_state_1432_default:
				if (((CAssistSkillEnergy)(this)).EnergyCount != 0)
				{
					goto __obf_state_1432_2;
				}
				goto IL_001e;
			__obf_state_1432_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_001e:
				goto __obf_state_1432_0;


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
				default:
					num2 = 0;
					if (((CAssistSkillEnergy)(this)).EnergyCount != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0039;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += ((RepeatedField<CAssistUpgradItem>)(unlockCostList_)).CalculateSize((FieldCodec<CAssistUpgradItem>)(_repeated_unlockCostList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((CAssistSkillEnergy)(this)).EnergyCount));
						goto IL_0039;
					}
					IL_0039:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CAssistSkillEnergy other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1433_default;
			__obf_state_1433_default:
				if (((CAssistSkillEnergy)(other)).EnergyCount != 0)
				{
					goto __obf_state_1433_2;
				}
				goto IL_003b;
			__obf_state_1433_2:
				((CAssistSkillEnergy)(this)).EnergyCount = (((CAssistSkillEnergy)(other)).EnergyCount);
				goto IL_003b;
			__obf_state_1433_1:
				{
					((RepeatedField<CAssistUpgradItem>)(unlockCostList_)).Add((IEnumerable<CAssistUpgradItem>)(other.unlockCostList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003b:
				goto __obf_state_1433_1;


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
						num = ((num2 != (uint)8) ? 2 : 0);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 4:
						((RepeatedField<CAssistUpgradItem>)(unlockCostList_)).AddEntriesFrom(ref input, (FieldCodec<CAssistUpgradItem>)(_repeated_unlockCostList_codec));
						break;
					case 0:
						((CAssistSkillEnergy)(this)).EnergyCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						num = ((num2 != (uint)18) ? 3 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
