namespace Cfg.Passiveskill
{
	public sealed class PSkillInfo : IMessage<PSkillInfo>, IMessage, IEquatable<PSkillInfo>, IDeepCloneable<PSkillInfo>, IBufferMessage
	{
		private static readonly MessageParser<PSkillInfo> _parser = new MessageParser<PSkillInfo>(() => new PSkillInfo());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int LevelFieldNumber = 2;

		private int level_;

		[DebuggerNonUserCode]
		public static MessageParser<PSkillInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPassiveskillReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Passiveskill.PSkillInfo.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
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
		public PSkillInfo()
		{
		}

		[DebuggerNonUserCode]
		public PSkillInfo(PSkillInfo other)
			: this()
		{
			id_ = other.id_;
			level_ = other.level_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PSkillInfo Clone()
		{
			return new PSkillInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Passiveskill.PSkillInfo)(this)).Equals((Cfg.Passiveskill.PSkillInfo)(other as PSkillInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(PSkillInfo other)
		{
			int num = ((other != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((Cfg.Passiveskill.PSkillInfo)(this)).Id != ((Cfg.Passiveskill.PSkillInfo)(other)).Id) ? 3 : 1);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((Cfg.Passiveskill.PSkillInfo)(this)).Level == ((Cfg.Passiveskill.PSkillInfo)(other)).Level) ? 5 : 7);
					break;
				case 4:
					return (byte)(1) != 0;
				case 0:
					num = ((other == this) ? 4 : 6);
					break;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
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
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 ^= ((Cfg.Passiveskill.PSkillInfo)(this)).Level.GetHashCode();
					goto IL_0051;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Passiveskill.PSkillInfo)(this)).Id != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00c1;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.PSkillInfo)(this)).Id.GetHashCode()));
					goto IL_00c1;
				case 0:
					{
						if (((Cfg.Passiveskill.PSkillInfo)(this)).Level != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0051;
					}
					IL_0051:
					num = 2;
					continue;
					IL_00c1:
					num = 0;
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
						goto __obf_state_636_default;
			__obf_state_636_default:
				if (((Cfg.Passiveskill.PSkillInfo)(this)).Id != 0)
				{
					goto __obf_state_636_1;
				}
				goto IL_0048;
			__obf_state_636_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.PSkillInfo)(this)).Level));
				goto IL_00e2;
			__obf_state_636_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.PSkillInfo)(this)).Id));
				goto IL_0048;
			__obf_state_636_4:
				if (((Cfg.Passiveskill.PSkillInfo)(this)).Level != 0)
				{
					goto __obf_state_636_3;
				}
				goto IL_00e2;
			__obf_state_636_5:
				if (_unknownFields != null)
				{
					goto __obf_state_636_0;
				}
				return;
			__obf_state_636_0:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0048:
				goto __obf_state_636_4;
			IL_00e2:
				goto __obf_state_636_5;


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
					if (((Cfg.Passiveskill.PSkillInfo)(this)).Level != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00fc;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.PSkillInfo)(this)).Level))));
					goto IL_00fc;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.PSkillInfo)(this)).Id))));
					goto IL_0107;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Passiveskill.PSkillInfo)(this)).Id != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0107;
					}
					IL_00fc:
					num = 5;
					continue;
					IL_0107:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PSkillInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_637_default;
			__obf_state_637_1:
				if (((Cfg.Passiveskill.PSkillInfo)(other)).Level != 0)
				{
					goto __obf_state_637_0;
				}
				goto IL_0029;
			__obf_state_637_2:
				((Cfg.Passiveskill.PSkillInfo)(this)).Id = (((Cfg.Passiveskill.PSkillInfo)(other)).Id);
				goto IL_0060;
			__obf_state_637_0:
				((Cfg.Passiveskill.PSkillInfo)(this)).Level = (((Cfg.Passiveskill.PSkillInfo)(other)).Level);
				goto IL_0029;
			__obf_state_637_default:
				if (((Cfg.Passiveskill.PSkillInfo)(other)).Id != 0)
				{
					goto __obf_state_637_2;
				}
				goto IL_0060;
			__obf_state_637_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0029:
				goto __obf_state_637_4;
			IL_0060:
				goto __obf_state_637_1;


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
					default:
						num = ((num2 == (uint)8) ? 5 : 3);
						continue;
					case 3:
						num = ((num2 != (uint)16) ? 1 : 4);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((Cfg.Passiveskill.PSkillInfo)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((Cfg.Passiveskill.PSkillInfo)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
