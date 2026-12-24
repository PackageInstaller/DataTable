namespace Cfg.Logiccondition
{
	public sealed class ConditionBattleLastBattleResult : IMessage<ConditionBattleLastBattleResult>, IMessage, IEquatable<ConditionBattleLastBattleResult>, IDeepCloneable<ConditionBattleLastBattleResult>, IBufferMessage
	{
		private static readonly MessageParser<ConditionBattleLastBattleResult> _parser = new MessageParser<ConditionBattleLastBattleResult>(() => new ConditionBattleLastBattleResult());

		private UnknownFieldSet _unknownFields;

		public const int BattleOriginTypeFieldNumber = 1;

		private int battleOriginType_;

		public const int BattleResultListFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_battleResultList_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> battleResultList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<ConditionBattleLastBattleResult> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1468429859), (1466438143))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionBattleLastBattleResult.Descriptor;

		[DebuggerNonUserCode]
		public int BattleOriginType
		{
			get
			{
				return battleOriginType_;
			}
			set
			{
				battleOriginType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> BattleResultList => battleResultList_;

		[DebuggerNonUserCode]
		public ConditionBattleLastBattleResult()
		{
		}

		[DebuggerNonUserCode]
		public ConditionBattleLastBattleResult(ConditionBattleLastBattleResult other)
			: this()
		{
			battleOriginType_ = other.battleOriginType_;
			battleResultList_ = ((RepeatedField<int>)(other.battleResultList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionBattleLastBattleResult Clone()
		{
			return new ConditionBattleLastBattleResult(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionBattleLastBattleResult)(this)).Equals((Cfg.Logiccondition.ConditionBattleLastBattleResult)(other as ConditionBattleLastBattleResult));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionBattleLastBattleResult other)
		{
			int num = ((other != null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = (((RepeatedField<int>)(battleResultList_)).Equals((RepeatedField<int>)(other.battleResultList_)) ? 6 : 0);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((Cfg.Logiccondition.ConditionBattleLastBattleResult)(this)).BattleOriginType == ((Cfg.Logiccondition.ConditionBattleLastBattleResult)(other)).BattleOriginType) ? 7 : 2);
					break;
				case 0:
					return (byte)(0) != 0;
				case 3:
					num = ((other != this) ? 1 : 5);
					break;
				case 5:
					return (byte)(1) != 0;
				case 6:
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
					num2 ^= ((Cfg.Logiccondition.ConditionBattleLastBattleResult)(this)).BattleOriginType.GetHashCode();
					goto IL_0046;
				default:
					num2 = 1;
					if (((Cfg.Logiccondition.ConditionBattleLastBattleResult)(this)).BattleOriginType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0046;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					{
						num2 ^= battleResultList_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0046:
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
						goto __obf_state_790_default;
			__obf_state_790_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionBattleLastBattleResult)(this)).BattleOriginType));
				goto IL_009b;
			__obf_state_790_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_790_default:
				if (((Cfg.Logiccondition.ConditionBattleLastBattleResult)(this)).BattleOriginType != 0)
				{
					goto __obf_state_790_3;
				}
				goto IL_009b;
			__obf_state_790_1:
				{
					((RepeatedField<int>)(battleResultList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_battleResultList_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_790_2;
					}
					return;
				}
			IL_009b:
				goto __obf_state_790_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionBattleLastBattleResult)(this)).BattleOriginType));
					goto IL_00bd;
				case 0:
					num2 += ((RepeatedField<int>)(battleResultList_)).CalculateSize((FieldCodec<int>)(_repeated_battleResultList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Logiccondition.ConditionBattleLastBattleResult)(this)).BattleOriginType != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00bd;
					}
					IL_00bd:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionBattleLastBattleResult other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_791_default;
			__obf_state_791_default:
				if (((Cfg.Logiccondition.ConditionBattleLastBattleResult)(other)).BattleOriginType != 0)
				{
					goto __obf_state_791_0;
				}
				goto IL_001c;
			__obf_state_791_0:
				((Cfg.Logiccondition.ConditionBattleLastBattleResult)(this)).BattleOriginType = (((Cfg.Logiccondition.ConditionBattleLastBattleResult)(other)).BattleOriginType);
				goto IL_001c;
			__obf_state_791_1:
				{
					((RepeatedField<int>)(battleResultList_)).Add((IEnumerable<int>)(other.battleResultList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_791_1;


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
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 2:
						if (num2 != (uint)18)
						{
							num = 5;
							continue;
						}
						goto IL_00b0;
					default:
						num = ((num2 != (uint)8) ? 6 : 0);
						continue;
					case 4:
						((RepeatedField<int>)(battleResultList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_battleResultList_codec));
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						if (num2 != (uint)16)
						{
							num = 2;
							continue;
						}
						goto IL_00b0;
					case 0:
						{
							((Cfg.Logiccondition.ConditionBattleLastBattleResult)(this)).BattleOriginType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_00b0:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
