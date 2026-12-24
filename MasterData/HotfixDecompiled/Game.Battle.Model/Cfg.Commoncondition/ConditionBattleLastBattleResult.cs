namespace Cfg.Commoncondition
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[0x7C58273A ^ 2086152043];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.ConditionBattleLastBattleResult.Descriptor;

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
			return ((Cfg.Commoncondition.ConditionBattleLastBattleResult)(this)).Equals((Cfg.Commoncondition.ConditionBattleLastBattleResult)(other as ConditionBattleLastBattleResult));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionBattleLastBattleResult other)
		{
			int num = ((other == null) ? 6 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((Cfg.Commoncondition.ConditionBattleLastBattleResult)(this)).BattleOriginType == ((Cfg.Commoncondition.ConditionBattleLastBattleResult)(other)).BattleOriginType) ? 0 : 3);
					break;
				case 2:
					return (byte)(1) != 0;
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((other != this) ? 4 : 2);
					break;
				case 3:
					return (byte)(0) != 0;
				case 0:
					num = (((RepeatedField<int>)(battleResultList_)).Equals((RepeatedField<int>)(other.battleResultList_)) ? 7 : 5);
					break;
				case 7:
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
				case 2:
					num2 = ExprUtility.Xor((num2), (battleResultList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.ConditionBattleLastBattleResult)(this)).BattleOriginType.GetHashCode()));
					goto IL_0068;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.ConditionBattleLastBattleResult)(this)).BattleOriginType != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0068;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0068:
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
						goto __obf_state_1309_default;
			__obf_state_1309_default:
				if (((Cfg.Commoncondition.ConditionBattleLastBattleResult)(this)).BattleOriginType != 0)
				{
					goto __obf_state_1309_0;
				}
				goto IL_0045;
			__obf_state_1309_2:
				((RepeatedField<int>)(battleResultList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_battleResultList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1309_1;
				}
				return;
			__obf_state_1309_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.ConditionBattleLastBattleResult)(this)).BattleOriginType));
				goto IL_0045;
			__obf_state_1309_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0045:
				goto __obf_state_1309_2;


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
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(battleResultList_)).CalculateSize((FieldCodec<int>)(_repeated_battleResultList_codec))));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoncondition.ConditionBattleLastBattleResult)(this)).BattleOriginType != 0)
					{
						num = 2;
						continue;
					}
					goto IL_004c;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.ConditionBattleLastBattleResult)(this)).BattleOriginType))))));
						goto IL_004c;
					}
					IL_004c:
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
						goto __obf_state_1310_default;
			__obf_state_1310_2:
				((Cfg.Commoncondition.ConditionBattleLastBattleResult)(this)).BattleOriginType = (((Cfg.Commoncondition.ConditionBattleLastBattleResult)(other)).BattleOriginType);
				goto IL_001c;
			__obf_state_1310_default:
				if (((Cfg.Commoncondition.ConditionBattleLastBattleResult)(other)).BattleOriginType != 0)
				{
					goto __obf_state_1310_2;
				}
				goto IL_001c;
			__obf_state_1310_0:
				{
					((RepeatedField<int>)(battleResultList_)).Add((IEnumerable<int>)(other.battleResultList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_1310_0;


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
					case 4:
						if (num2 != (uint)16)
						{
							num = 6;
							continue;
						}
						goto IL_0067;
					case 3:
						((Cfg.Commoncondition.ConditionBattleLastBattleResult)(this)).BattleOriginType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 1:
						((RepeatedField<int>)(battleResultList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_battleResultList_codec));
						break;
					case 6:
						if (num2 != (uint)18)
						{
							num = 0;
							continue;
						}
						goto IL_0067;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						{
							num = ((num2 == (uint)8) ? 3 : 4);
							continue;
						}
						IL_0067:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
