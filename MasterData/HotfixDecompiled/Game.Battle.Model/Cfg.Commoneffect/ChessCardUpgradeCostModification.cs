namespace Cfg.Commoneffect
{
	public sealed class ChessCardUpgradeCostModification : IMessage<ChessCardUpgradeCostModification>, IMessage, IEquatable<ChessCardUpgradeCostModification>, IDeepCloneable<ChessCardUpgradeCostModification>, IBufferMessage
	{
		private static readonly MessageParser<ChessCardUpgradeCostModification> _parser = new MessageParser<ChessCardUpgradeCostModification>(() => new ChessCardUpgradeCostModification());

		private UnknownFieldSet _unknownFields;

		public const int EffectTimesFieldNumber = 1;

		private int effectTimes_;

		public const int ModificationTypeFieldNumber = 2;

		private global::Cfg.Cultivation.EValueModifierType modificationType_;

		public const int ModificationValueFieldNumber = 3;

		private int modificationValue_;

		[DebuggerNonUserCode]
		public static MessageParser<ChessCardUpgradeCostModification> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[43];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.ChessCardUpgradeCostModification.Descriptor;

		[DebuggerNonUserCode]
		public int EffectTimes
		{
			get
			{
				return effectTimes_;
			}
			set
			{
				effectTimes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.EValueModifierType ModificationType
		{
			get
			{
				return modificationType_;
			}
			set
			{
				modificationType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ModificationValue
		{
			get
			{
				return modificationValue_;
			}
			set
			{
				modificationValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ChessCardUpgradeCostModification()
		{
		}

		[DebuggerNonUserCode]
		public ChessCardUpgradeCostModification(ChessCardUpgradeCostModification other)
			: this()
		{
			effectTimes_ = other.effectTimes_;
			modificationType_ = other.modificationType_;
			modificationValue_ = other.modificationValue_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ChessCardUpgradeCostModification Clone()
		{
			return new ChessCardUpgradeCostModification(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).Equals((Cfg.Commoneffect.ChessCardUpgradeCostModification)(other as ChessCardUpgradeCostModification));
		}

		[DebuggerNonUserCode]
		public bool Equals(ChessCardUpgradeCostModification other)
		{
			int num = ((other == null) ? 3 : 1);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).ModificationType == ((Cfg.Commoneffect.ChessCardUpgradeCostModification)(other)).ModificationType) ? 2 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(1) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).EffectTimes == ((Cfg.Commoneffect.ChessCardUpgradeCostModification)(other)).EffectTimes) ? 7 : 0);
					break;
				case 2:
					num = ((((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).ModificationValue == ((Cfg.Commoneffect.ChessCardUpgradeCostModification)(other)).ModificationValue) ? 9 : 6);
					break;
				case 1:
					num = ((other != this) ? 8 : 5);
					break;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).ModificationValue.GetHashCode();
					goto IL_0061;
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).EffectTimes != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00ff;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).EffectTimes.GetHashCode()));
					goto IL_00ff;
				case 3:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 0:
					if (((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).ModificationType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
					{
						num = 1;
						continue;
					}
					goto IL_002e;
				case 5:
					if (((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).ModificationValue != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0061;
				case 1:
					{
						num2 ^= ((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).ModificationType.GetHashCode();
						goto IL_002e;
					}
					IL_00ff:
					num = 0;
					continue;
					IL_002e:
					num = 5;
					continue;
					IL_0061:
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
						goto __obf_state_1111_default;
			__obf_state_1111_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).EffectTimes));
				goto IL_00c0;
			__obf_state_1111_5:
				if (((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).ModificationType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
				{
					goto __obf_state_1111_1;
				}
				goto IL_0078;
			__obf_state_1111_4:
				if (((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).ModificationValue != 0)
				{
					goto __obf_state_1111_0;
				}
				goto IL_0039;
			__obf_state_1111_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).ModificationValue));
				goto IL_0039;
			__obf_state_1111_default:
				if (((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).EffectTimes != 0)
				{
					goto __obf_state_1111_7;
				}
				goto IL_00c0;
			__obf_state_1111_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).ModificationType));
				goto IL_0078;
			__obf_state_1111_6:
				if (_unknownFields != null)
				{
					goto __obf_state_1111_3;
				}
				return;
			__obf_state_1111_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00c0:
				goto __obf_state_1111_5;
			IL_0078:
				goto __obf_state_1111_4;
			IL_0039:
				goto __obf_state_1111_6;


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
				case 7:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).ModificationValue))));
					goto IL_016a;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					if (((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).ModificationType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
					{
						num = 6;
						continue;
					}
					goto IL_015f;
				case 1:
					if (((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).ModificationValue != 0)
					{
						num = 7;
						continue;
					}
					goto IL_016a;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).EffectTimes != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0154;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).EffectTimes));
					goto IL_0154;
				case 6:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).ModificationType))));
						goto IL_015f;
					}
					IL_016a:
					num = 4;
					continue;
					IL_0154:
					num = 5;
					continue;
					IL_015f:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ChessCardUpgradeCostModification other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1112_default;
			__obf_state_1112_2:
				if (((Cfg.Commoneffect.ChessCardUpgradeCostModification)(other)).ModificationType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
				{
					goto __obf_state_1112_0;
				}
				goto IL_0095;
			__obf_state_1112_default:
				if (((Cfg.Commoneffect.ChessCardUpgradeCostModification)(other)).EffectTimes != 0)
				{
					goto __obf_state_1112_6;
				}
				goto IL_00a0;
			__obf_state_1112_1:
				((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).ModificationValue = (((Cfg.Commoneffect.ChessCardUpgradeCostModification)(other)).ModificationValue);
				goto IL_0046;
			__obf_state_1112_6:
				((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).EffectTimes = (((Cfg.Commoneffect.ChessCardUpgradeCostModification)(other)).EffectTimes);
				goto IL_00a0;
			__obf_state_1112_0:
				((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).ModificationType = (Cfg.Cultivation.EValueModifierType)((int)((Cfg.Commoneffect.ChessCardUpgradeCostModification)(other)).ModificationType);
				goto IL_0095;
			__obf_state_1112_3:
				if (((Cfg.Commoneffect.ChessCardUpgradeCostModification)(other)).ModificationValue != 0)
				{
					goto __obf_state_1112_1;
				}
				goto IL_0046;
			__obf_state_1112_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0046:
				goto __obf_state_1112_4;
			IL_0095:
				goto __obf_state_1112_3;
			IL_00a0:
				goto __obf_state_1112_2;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 == (uint)8) ? 6 : 3);
						continue;
					case 3:
						num = ((num2 == (uint)16) ? 4 : 5);
						continue;
					case 6:
						((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).EffectTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 == (uint)(24)) ? 0 : 2);
						continue;
					case 0:
						((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).ModificationValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((Cfg.Commoneffect.ChessCardUpgradeCostModification)(this)).ModificationType = (Cfg.Cultivation.EValueModifierType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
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
