namespace Cfg.Commoneffect
{
	public sealed class BattleSkill : IMessage<BattleSkill>, IMessage, IEquatable<BattleSkill>, IDeepCloneable<BattleSkill>, IBufferMessage
	{
		private static readonly MessageParser<BattleSkill> _parser = new MessageParser<BattleSkill>(() => new BattleSkill());

		private UnknownFieldSet _unknownFields;

		public const int SkillIdFieldNumber = 1;

		private int skillId_;

		public const int LevelFieldNumber = 2;

		private int level_;

		[DebuggerNonUserCode]
		public static MessageParser<BattleSkill> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[16];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.BattleSkill.Descriptor;

		[DebuggerNonUserCode]
		public int SkillId
		{
			get
			{
				return skillId_;
			}
			set
			{
				skillId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Level
		{
			get
			{
				return level_;
			}
			set
			{
				level_ = value;
			}
		}

		[DebuggerNonUserCode]
		public BattleSkill()
		{
		}

		[DebuggerNonUserCode]
		public BattleSkill(BattleSkill other)
			: this()
		{
			skillId_ = other.skillId_;
			level_ = other.level_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BattleSkill Clone()
		{
			return new BattleSkill(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.BattleSkill)(this)).Equals((Cfg.Commoneffect.BattleSkill)(other as BattleSkill));
		}

		[DebuggerNonUserCode]
		public bool Equals(BattleSkill other)
		{
			int num = ((other == null) ? 0 : 7);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Commoneffect.BattleSkill)(this)).Level == ((Cfg.Commoneffect.BattleSkill)(other)).Level) ? 6 : 3);
					break;
				case 1:
					num = ((((Cfg.Commoneffect.BattleSkill)(this)).SkillId == ((Cfg.Commoneffect.BattleSkill)(other)).SkillId) ? 2 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((other != this) ? 1 : 5);
					break;
				case 5:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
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
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.BattleSkill)(this)).SkillId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					num2 ^= ((Cfg.Commoneffect.BattleSkill)(this)).SkillId.GetHashCode();
					goto IL_0026;
				case 1:
					num2 ^= ((Cfg.Commoneffect.BattleSkill)(this)).Level.GetHashCode();
					goto IL_0083;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					{
						if (((Cfg.Commoneffect.BattleSkill)(this)).Level != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0083;
					}
					IL_0083:
					num = 2;
					continue;
					IL_0026:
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
						goto __obf_state_1075_default;
			__obf_state_1075_4:
				if (((Cfg.Commoneffect.BattleSkill)(this)).Level != 0)
				{
					goto __obf_state_1075_1;
				}
				goto IL_0067;
			__obf_state_1075_default:
				if (((Cfg.Commoneffect.BattleSkill)(this)).SkillId != 0)
				{
					goto __obf_state_1075_3;
				}
				goto IL_004a;
			__obf_state_1075_5:
				if (_unknownFields != null)
				{
					goto __obf_state_1075_2;
				}
				return;
			__obf_state_1075_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1075_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.BattleSkill)(this)).Level));
				goto IL_0067;
			__obf_state_1075_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.BattleSkill)(this)).SkillId));
					goto IL_004a;
				}
			IL_0067:
				goto __obf_state_1075_5;
			IL_004a:
				goto __obf_state_1075_4;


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
				case 2:
					if (((Cfg.Commoneffect.BattleSkill)(this)).Level != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00f6;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoneffect.BattleSkill)(this)).SkillId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00eb;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.BattleSkill)(this)).Level));
					goto IL_00f6;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.BattleSkill)(this)).SkillId));
						goto IL_00eb;
					}
					IL_00f6:
					num = 5;
					continue;
					IL_00eb:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BattleSkill other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1076_default;
			__obf_state_1076_3:
				((Cfg.Commoneffect.BattleSkill)(this)).SkillId = (((Cfg.Commoneffect.BattleSkill)(other)).SkillId);
				goto IL_0081;
			__obf_state_1076_default:
				if (((Cfg.Commoneffect.BattleSkill)(other)).SkillId != 0)
				{
					goto __obf_state_1076_3;
				}
				goto IL_0081;
			__obf_state_1076_0:
				((Cfg.Commoneffect.BattleSkill)(this)).Level = (((Cfg.Commoneffect.BattleSkill)(other)).Level);
				goto IL_0052;
			__obf_state_1076_1:
				if (((Cfg.Commoneffect.BattleSkill)(other)).Level != 0)
				{
					goto __obf_state_1076_0;
				}
				goto IL_0052;
			__obf_state_1076_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0052:
				goto __obf_state_1076_2;
			IL_0081:
				goto __obf_state_1076_1;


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
					case 5:
						((Cfg.Commoneffect.BattleSkill)(this)).SkillId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)8) ? 5 : 2);
						continue;
					case 1:
						((Cfg.Commoneffect.BattleSkill)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 != (uint)16) ? 4 : 1);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
