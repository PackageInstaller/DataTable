namespace Cfg.Commoneffect
{
	public sealed class ChessPSkillPair : IMessage<ChessPSkillPair>, IMessage, IEquatable<ChessPSkillPair>, IDeepCloneable<ChessPSkillPair>, IBufferMessage
	{
		private static readonly MessageParser<ChessPSkillPair> _parser = new MessageParser<ChessPSkillPair>(() => new ChessPSkillPair());

		private UnknownFieldSet _unknownFields;

		public const int SkillIdFieldNumber = 1;

		private int skillId_;

		public const int LevelFieldNumber = 2;

		private int level_;

		[DebuggerNonUserCode]
		public static MessageParser<ChessPSkillPair> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[20];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.ChessPSkillPair.Descriptor;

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
		public ChessPSkillPair()
		{
		}

		[DebuggerNonUserCode]
		public ChessPSkillPair(ChessPSkillPair other)
			: this()
		{
			skillId_ = other.skillId_;
			level_ = other.level_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ChessPSkillPair Clone()
		{
			return new ChessPSkillPair(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.ChessPSkillPair)(this)).Equals((Cfg.Commoneffect.ChessPSkillPair)(other as ChessPSkillPair));
		}

		[DebuggerNonUserCode]
		public bool Equals(ChessPSkillPair other)
		{
			int num = ((other == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((((Cfg.Commoneffect.ChessPSkillPair)(this)).Level != ((Cfg.Commoneffect.ChessPSkillPair)(other)).Level) ? 2 : 1);
					break;
				case 3:
					num = ((other == this) ? 4 : 6);
					break;
				case 6:
					num = ((((Cfg.Commoneffect.ChessPSkillPair)(this)).SkillId == ((Cfg.Commoneffect.ChessPSkillPair)(other)).SkillId) ? 7 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.ChessPSkillPair)(this)).SkillId.GetHashCode()));
					goto IL_00f2;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.ChessPSkillPair)(this)).Level.GetHashCode()));
					goto IL_00e7;
				case 2:
					if (((Cfg.Commoneffect.ChessPSkillPair)(this)).Level != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00e7;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.Commoneffect.ChessPSkillPair)(this)).SkillId != 0)
						{
							num = 4;
							continue;
						}
						goto IL_00f2;
					}
					IL_00e7:
					num = 1;
					continue;
					IL_00f2:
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
						goto __obf_state_1081_default;
			__obf_state_1081_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.ChessPSkillPair)(this)).SkillId));
				goto IL_00ca;
			__obf_state_1081_default:
				if (((Cfg.Commoneffect.ChessPSkillPair)(this)).SkillId != 0)
				{
					goto __obf_state_1081_1;
				}
				goto IL_00ca;
			__obf_state_1081_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.ChessPSkillPair)(this)).Level));
				goto IL_00df;
			__obf_state_1081_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1081_4:
				if (((Cfg.Commoneffect.ChessPSkillPair)(this)).Level != 0)
				{
					goto __obf_state_1081_3;
				}
				goto IL_00df;
			__obf_state_1081_0:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1081_2;
					}
					return;
				}
			IL_00ca:
				goto __obf_state_1081_4;
			IL_00df:
				goto __obf_state_1081_0;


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
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.ChessPSkillPair)(this)).SkillId));
					goto IL_00e4;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.ChessPSkillPair)(this)).Level))));
					goto IL_0085;
				case 0:
					if (((Cfg.Commoneffect.ChessPSkillPair)(this)).Level != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0085;
				default:
					{
						num2 = 0;
						if (((Cfg.Commoneffect.ChessPSkillPair)(this)).SkillId != 0)
						{
							num = 4;
							continue;
						}
						goto IL_00e4;
					}
					IL_00e4:
					num = 0;
					continue;
					IL_0085:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ChessPSkillPair other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1082_default;
			__obf_state_1082_3:
				((Cfg.Commoneffect.ChessPSkillPair)(this)).SkillId = (((Cfg.Commoneffect.ChessPSkillPair)(other)).SkillId);
				goto IL_009b;
			__obf_state_1082_1:
				if (((Cfg.Commoneffect.ChessPSkillPair)(other)).Level != 0)
				{
					goto __obf_state_1082_0;
				}
				goto IL_0024;
			__obf_state_1082_0:
				((Cfg.Commoneffect.ChessPSkillPair)(this)).Level = (((Cfg.Commoneffect.ChessPSkillPair)(other)).Level);
				goto IL_0024;
			__obf_state_1082_default:
				if (((Cfg.Commoneffect.ChessPSkillPair)(other)).SkillId != 0)
				{
					goto __obf_state_1082_3;
				}
				goto IL_009b;
			__obf_state_1082_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009b:
				goto __obf_state_1082_1;
			IL_0024:
				goto __obf_state_1082_4;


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
					default:
						num = ((num2 == (uint)8) ? 1 : 4);
						continue;
					case 4:
						num = ((num2 != (uint)16) ? 2 : 3);
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 1:
						((Cfg.Commoneffect.ChessPSkillPair)(this)).SkillId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((Cfg.Commoneffect.ChessPSkillPair)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
