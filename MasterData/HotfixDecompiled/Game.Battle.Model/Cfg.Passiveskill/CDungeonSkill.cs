namespace Cfg.Passiveskill
{
	public sealed class CDungeonSkill : IMessage<CDungeonSkill>, IMessage, IEquatable<CDungeonSkill>, IDeepCloneable<CDungeonSkill>, IBufferMessage
	{
		private static readonly MessageParser<CDungeonSkill> _parser = new MessageParser<CDungeonSkill>(() => new CDungeonSkill());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private global::Cfg.Dungeonconf.EDungeonType type_;

		public const int NumSelfFieldNumber = 2;

		private static readonly FieldCodec<NumGroup> _repeated_numSelf_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<Cfg.Passiveskill.NumGroup>)(Cfg.Passiveskill.NumGroup.Parser));

		private readonly RepeatedField<NumGroup> numSelf_ = new RepeatedField<NumGroup>();

		public const int PSkillSelfFieldNumber = 3;

		private static readonly FieldCodec<PSkillInfo> _repeated_pSkillSelf_codec = FieldCodec.ForMessage(((uint)(26)), (MessageParser<Cfg.Passiveskill.PSkillInfo>)(Cfg.Passiveskill.PSkillInfo.Parser));

		private readonly RepeatedField<PSkillInfo> pSkillSelf_ = new RepeatedField<PSkillInfo>();

		public const int NumEnemyFieldNumber = 4;

		private static readonly FieldCodec<NumGroup> _repeated_numEnemy_codec = FieldCodec.ForMessage(((uint)34), (MessageParser<Cfg.Passiveskill.NumGroup>)(Cfg.Passiveskill.NumGroup.Parser));

		private readonly RepeatedField<NumGroup> numEnemy_ = new RepeatedField<NumGroup>();

		public const int PSkillEnemyFieldNumber = 5;

		private static readonly FieldCodec<PSkillInfo> _repeated_pSkillEnemy_codec = FieldCodec.ForMessage(((uint)(42)), (MessageParser<Cfg.Passiveskill.PSkillInfo>)(Cfg.Passiveskill.PSkillInfo.Parser));

		private readonly RepeatedField<PSkillInfo> pSkillEnemy_ = new RepeatedField<PSkillInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<CDungeonSkill> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPassiveskillReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Passiveskill.CDungeonSkill.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Dungeonconf.EDungeonType Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<NumGroup> NumSelf => numSelf_;

		[DebuggerNonUserCode]
		public RepeatedField<PSkillInfo> PSkillSelf => pSkillSelf_;

		[DebuggerNonUserCode]
		public RepeatedField<NumGroup> NumEnemy => numEnemy_;

		[DebuggerNonUserCode]
		public RepeatedField<PSkillInfo> PSkillEnemy => pSkillEnemy_;

		[DebuggerNonUserCode]
		public CDungeonSkill()
		{
		}

		[DebuggerNonUserCode]
		public CDungeonSkill(CDungeonSkill other)
			: this()
		{
			type_ = other.type_;
			numSelf_ = ((RepeatedField<Cfg.Passiveskill.NumGroup>)(other.numSelf_)).Clone();
			pSkillSelf_ = ((RepeatedField<Cfg.Passiveskill.PSkillInfo>)(other.pSkillSelf_)).Clone();
			numEnemy_ = ((RepeatedField<Cfg.Passiveskill.NumGroup>)(other.numEnemy_)).Clone();
			pSkillEnemy_ = ((RepeatedField<Cfg.Passiveskill.PSkillInfo>)(other.pSkillEnemy_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CDungeonSkill Clone()
		{
			return new CDungeonSkill(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Passiveskill.CDungeonSkill)(this)).Equals((Cfg.Passiveskill.CDungeonSkill)(other as CDungeonSkill));
		}

		[DebuggerNonUserCode]
		public bool Equals(CDungeonSkill other)
		{
			int num = ((other == null) ? 7 : 1);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((!((RepeatedField<Cfg.Passiveskill.PSkillInfo>)(pSkillEnemy_)).Equals((RepeatedField<Cfg.Passiveskill.PSkillInfo>)(other.pSkillEnemy_))) ? 3 : 8);
					break;
				case 4:
					num = ((!((RepeatedField<Cfg.Passiveskill.NumGroup>)(numSelf_)).Equals((RepeatedField<Cfg.Passiveskill.NumGroup>)(other.numSelf_))) ? 5 : 10);
					break;
				case 0:
					return (byte)(1) != 0;
				case 1:
					num = ((other != this) ? 9 : 0);
					break;
				case 9:
					num = ((((Cfg.Passiveskill.CDungeonSkill)(this)).Type == ((Cfg.Passiveskill.CDungeonSkill)(other)).Type) ? 4 : 13);
					break;
				case 12:
					num = (((RepeatedField<Cfg.Passiveskill.NumGroup>)(numEnemy_)).Equals((RepeatedField<Cfg.Passiveskill.NumGroup>)(other.numEnemy_)) ? 2 : 6);
					break;
				case 5:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 10:
					num = ((!((RepeatedField<Cfg.Passiveskill.PSkillInfo>)(pSkillSelf_)).Equals((RepeatedField<Cfg.Passiveskill.PSkillInfo>)(other.pSkillSelf_))) ? 11 : 12);
					break;
				case 11:
					return (byte)(0) != 0;
				case 8:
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
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.CDungeonSkill)(this)).Type.GetHashCode()));
					goto IL_0034;
				case 3:
					num2 ^= numSelf_.GetHashCode();
					num2 ^= pSkillSelf_.GetHashCode();
					num2 ^= numEnemy_.GetHashCode();
					num2 ^= pSkillEnemy_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					{
						num2 = 1;
						if (((Cfg.Passiveskill.CDungeonSkill)(this)).Type != global::Cfg.Dungeonconf.EDungeonType.Unknown)
						{
							num = 0;
							continue;
						}
						goto IL_0034;
					}
					IL_0034:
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
						goto __obf_state_632_default;
			__obf_state_632_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_632_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.CDungeonSkill)(this)).Type));
				goto IL_0037;
			__obf_state_632_3:
				((RepeatedField<Cfg.Passiveskill.NumGroup>)(numSelf_)).WriteTo(ref output, (FieldCodec<Cfg.Passiveskill.NumGroup>)(_repeated_numSelf_codec));
				((RepeatedField<Cfg.Passiveskill.PSkillInfo>)(pSkillSelf_)).WriteTo(ref output, (FieldCodec<Cfg.Passiveskill.PSkillInfo>)(_repeated_pSkillSelf_codec));
				((RepeatedField<Cfg.Passiveskill.NumGroup>)(numEnemy_)).WriteTo(ref output, (FieldCodec<Cfg.Passiveskill.NumGroup>)(_repeated_numEnemy_codec));
				((RepeatedField<Cfg.Passiveskill.PSkillInfo>)(pSkillEnemy_)).WriteTo(ref output, (FieldCodec<Cfg.Passiveskill.PSkillInfo>)(_repeated_pSkillEnemy_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_632_0;
				}
				return;
			__obf_state_632_default:
				{
					if (((Cfg.Passiveskill.CDungeonSkill)(this)).Type != global::Cfg.Dungeonconf.EDungeonType.Unknown)
					{
						goto __obf_state_632_2;
					}
					goto IL_0037;
				}
			IL_0037:
				goto __obf_state_632_3;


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
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.CDungeonSkill)(this)).Type))));
					goto IL_005d;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((Cfg.Passiveskill.CDungeonSkill)(this)).Type != global::Cfg.Dungeonconf.EDungeonType.Unknown)
					{
						num = 0;
						continue;
					}
					goto IL_005d;
				case 3:
					{
						num2 += ((RepeatedField<Cfg.Passiveskill.NumGroup>)(numSelf_)).CalculateSize((FieldCodec<Cfg.Passiveskill.NumGroup>)(_repeated_numSelf_codec));
						num2 += ((RepeatedField<Cfg.Passiveskill.PSkillInfo>)(pSkillSelf_)).CalculateSize((FieldCodec<Cfg.Passiveskill.PSkillInfo>)(_repeated_pSkillSelf_codec));
						num2 += ((RepeatedField<Cfg.Passiveskill.NumGroup>)(numEnemy_)).CalculateSize((FieldCodec<Cfg.Passiveskill.NumGroup>)(_repeated_numEnemy_codec));
						num2 += ((RepeatedField<Cfg.Passiveskill.PSkillInfo>)(pSkillEnemy_)).CalculateSize((FieldCodec<Cfg.Passiveskill.PSkillInfo>)(_repeated_pSkillEnemy_codec));
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_005d:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CDungeonSkill other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_633_default;
			__obf_state_633_default:
				if (((Cfg.Passiveskill.CDungeonSkill)(other)).Type != global::Cfg.Dungeonconf.EDungeonType.Unknown)
				{
					goto __obf_state_633_2;
				}
				goto IL_0038;
			__obf_state_633_2:
				((Cfg.Passiveskill.CDungeonSkill)(this)).Type = (Cfg.Dungeonconf.EDungeonType)((int)((Cfg.Passiveskill.CDungeonSkill)(other)).Type);
				goto IL_0038;
			__obf_state_633_1:
				{
					((RepeatedField<Cfg.Passiveskill.NumGroup>)(numSelf_)).Add((IEnumerable<Cfg.Passiveskill.NumGroup>)(other.numSelf_));
					((RepeatedField<Cfg.Passiveskill.PSkillInfo>)(pSkillSelf_)).Add((IEnumerable<Cfg.Passiveskill.PSkillInfo>)(other.pSkillSelf_));
					((RepeatedField<Cfg.Passiveskill.NumGroup>)(numEnemy_)).Add((IEnumerable<Cfg.Passiveskill.NumGroup>)(other.numEnemy_));
					((RepeatedField<Cfg.Passiveskill.PSkillInfo>)(pSkillEnemy_)).Add((IEnumerable<Cfg.Passiveskill.PSkillInfo>)(other.pSkillEnemy_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0038:
				goto __obf_state_633_1;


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
				int num = 11;
				while (true)
				{
					switch (num)
					{
					case 5:
						((Cfg.Passiveskill.CDungeonSkill)(this)).Type = (Cfg.Dungeonconf.EDungeonType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						num = ((num2 == (uint)34) ? 12 : 7);
						continue;
					case 8:
						if (num2 != (uint)18)
						{
							goto IL_0182;
						}
						num = 9;
						continue;
					case 9:
						((RepeatedField<Cfg.Passiveskill.NumGroup>)(numSelf_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passiveskill.NumGroup>)(_repeated_numSelf_codec));
						break;
					case 0:
						((RepeatedField<Cfg.Passiveskill.PSkillInfo>)(pSkillEnemy_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passiveskill.PSkillInfo>)(_repeated_pSkillEnemy_codec));
						break;
					case 10:
						((RepeatedField<Cfg.Passiveskill.PSkillInfo>)(pSkillSelf_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passiveskill.PSkillInfo>)(_repeated_pSkillSelf_codec));
						break;
					case 7:
						if (num2 != (uint)(42))
						{
							goto IL_0182;
						}
						num = 0;
						continue;
					case 11:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					default:
						num = ((num2 <= (uint)18) ? 3 : 6);
						continue;
					case 3:
						num = ((num2 != (uint)8) ? 8 : 5);
						continue;
					case 12:
						((RepeatedField<Cfg.Passiveskill.NumGroup>)(numEnemy_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passiveskill.NumGroup>)(_repeated_numEnemy_codec));
						break;
					case 6:
						num = ((num2 == (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 10 : 2);
						continue;
					case 1:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0182:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
