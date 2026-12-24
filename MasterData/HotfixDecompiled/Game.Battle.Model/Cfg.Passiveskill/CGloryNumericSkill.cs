namespace Cfg.Passiveskill
{
	public sealed class CGloryNumericSkill : IMessage<CGloryNumericSkill>, IMessage, IEquatable<CGloryNumericSkill>, IDeepCloneable<CGloryNumericSkill>, IBufferMessage
	{
		private static readonly MessageParser<CGloryNumericSkill> _parser = new MessageParser<CGloryNumericSkill>(() => new CGloryNumericSkill());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int IPIDFieldNumber = 2;

		private global::Cfg.IpCharacter.IPCharacterEnum iPID_;

		public const int NumFieldNumber = 6;

		private static readonly FieldCodec<NumGroup> _repeated_num_codec = FieldCodec.ForMessage(((uint)(50)), (MessageParser<Cfg.Passiveskill.NumGroup>)(Cfg.Passiveskill.NumGroup.Parser));

		private readonly RepeatedField<NumGroup> num_ = new RepeatedField<NumGroup>();

		public const int LevelFieldNumber = 7;

		private global::Cfg.Passive.EPSkillLevel level_;

		[DebuggerNonUserCode]
		public static MessageParser<CGloryNumericSkill> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPassiveskillReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Passiveskill.CGloryNumericSkill.Descriptor;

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
		public global::Cfg.IpCharacter.IPCharacterEnum IPID
		{
			get
			{
				return iPID_;
			}
			set
			{
				iPID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<NumGroup> Num => num_;

		[DebuggerNonUserCode]
		public global::Cfg.Passive.EPSkillLevel Level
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
		public CGloryNumericSkill()
		{
		}

		[DebuggerNonUserCode]
		public CGloryNumericSkill(CGloryNumericSkill other)
			: this()
		{
			id_ = other.id_;
			iPID_ = other.iPID_;
			num_ = ((RepeatedField<Cfg.Passiveskill.NumGroup>)(other.num_)).Clone();
			level_ = other.level_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CGloryNumericSkill Clone()
		{
			return new CGloryNumericSkill(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Passiveskill.CGloryNumericSkill)(this)).Equals((Cfg.Passiveskill.CGloryNumericSkill)(other as CGloryNumericSkill));
		}

		[DebuggerNonUserCode]
		public bool Equals(CGloryNumericSkill other)
		{
			int num = ((other == null) ? 8 : 0);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = (((RepeatedField<Cfg.Passiveskill.NumGroup>)(num_)).Equals((RepeatedField<Cfg.Passiveskill.NumGroup>)(other.num_)) ? 11 : 1);
					break;
				case 3:
					num = ((((Cfg.Passiveskill.CGloryNumericSkill)(this)).Id != ((Cfg.Passiveskill.CGloryNumericSkill)(other)).Id) ? 7 : 9);
					break;
				case 9:
					num = ((((Cfg.Passiveskill.CGloryNumericSkill)(this)).IPID != ((Cfg.Passiveskill.CGloryNumericSkill)(other)).IPID) ? 4 : 5);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 11:
					num = ((((Cfg.Passiveskill.CGloryNumericSkill)(this)).Level != ((Cfg.Passiveskill.CGloryNumericSkill)(other)).Level) ? 2 : 6);
					break;
				case 0:
					num = ((other != this) ? 3 : 10);
					break;
				case 1:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return (byte)(1) != 0;
				case 6:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((Cfg.Passiveskill.CGloryNumericSkill)(this)).IPID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 1;
						continue;
					}
					goto IL_00ff;
				case 3:
					num2 ^= num_.GetHashCode();
					if (((Cfg.Passiveskill.CGloryNumericSkill)(this)).Level != global::Cfg.Passive.EPSkillLevel.White)
					{
						num = 6;
						continue;
					}
					goto IL_0033;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.CGloryNumericSkill)(this)).IPID.GetHashCode()));
					goto IL_00ff;
				case 6:
					num2 ^= ((Cfg.Passiveskill.CGloryNumericSkill)(this)).Level.GetHashCode();
					goto IL_0033;
				case 0:
					num2 ^= ((Cfg.Passiveskill.CGloryNumericSkill)(this)).Id.GetHashCode();
					goto IL_0080;
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					{
						num2 = 1;
						if (((Cfg.Passiveskill.CGloryNumericSkill)(this)).Id != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0080;
					}
					IL_0033:
					num = 5;
					continue;
					IL_0080:
					num = 2;
					continue;
					IL_00ff:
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
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 4:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 1:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.CGloryNumericSkill)(this)).Id));
					goto IL_00d8;
				case 6:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.CGloryNumericSkill)(this)).Level));
					break;
				case 3:
					((RepeatedField<Cfg.Passiveskill.NumGroup>)(num_)).WriteTo(ref output, (FieldCodec<Cfg.Passiveskill.NumGroup>)(_repeated_num_codec));
					if (((Cfg.Passiveskill.CGloryNumericSkill)(this)).Level != global::Cfg.Passive.EPSkillLevel.White)
					{
						num = 6;
						continue;
					}
					break;
				case 5:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.CGloryNumericSkill)(this)).IPID));
					goto IL_010b;
				case 0:
					if (((Cfg.Passiveskill.CGloryNumericSkill)(this)).IPID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 5;
						continue;
					}
					goto IL_010b;
				default:
					{
						if (((Cfg.Passiveskill.CGloryNumericSkill)(this)).Id != 0)
						{
							num = 2;
							continue;
						}
						goto IL_00d8;
					}
					IL_00d8:
					num = 0;
					continue;
					IL_010b:
					num = 3;
					continue;
				}
				num = 1;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Passiveskill.CGloryNumericSkill)(this)).Id != 0)
					{
						num = 6;
						continue;
					}
					goto IL_005a;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.CGloryNumericSkill)(this)).Level))))));
					goto IL_00f2;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.CGloryNumericSkill)(this)).Id));
					goto IL_005a;
				case 7:
					num2 += ((RepeatedField<Cfg.Passiveskill.NumGroup>)(num_)).CalculateSize((FieldCodec<Cfg.Passiveskill.NumGroup>)(_repeated_num_codec));
					if (((Cfg.Passiveskill.CGloryNumericSkill)(this)).Level != global::Cfg.Passive.EPSkillLevel.White)
					{
						num = 0;
						continue;
					}
					goto IL_00f2;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.CGloryNumericSkill)(this)).IPID));
					goto IL_0113;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					{
						if (((Cfg.Passiveskill.CGloryNumericSkill)(this)).IPID != global::Cfg.IpCharacter.IPCharacterEnum.None)
						{
							num = 2;
							continue;
						}
						goto IL_0113;
					}
					IL_005a:
					num = 1;
					continue;
					IL_0113:
					num = 7;
					continue;
					IL_00f2:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CGloryNumericSkill other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_642_default;
			__obf_state_642_6:
				((Cfg.Passiveskill.CGloryNumericSkill)(this)).IPID = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Passiveskill.CGloryNumericSkill)(other)).IPID);
				goto IL_00c1;
			__obf_state_642_1:
				((Cfg.Passiveskill.CGloryNumericSkill)(this)).Level = (Cfg.Passive.EPSkillLevel)((int)((Cfg.Passiveskill.CGloryNumericSkill)(other)).Level);
				goto IL_00f7;
			__obf_state_642_5:
				((Cfg.Passiveskill.CGloryNumericSkill)(this)).Id = (((Cfg.Passiveskill.CGloryNumericSkill)(other)).Id);
				goto IL_0102;
			__obf_state_642_default:
				if (((Cfg.Passiveskill.CGloryNumericSkill)(other)).Id != 0)
				{
					goto __obf_state_642_5;
				}
				goto IL_0102;
			__obf_state_642_3:
				((RepeatedField<Cfg.Passiveskill.NumGroup>)(num_)).Add((IEnumerable<Cfg.Passiveskill.NumGroup>)(other.num_));
				if (((Cfg.Passiveskill.CGloryNumericSkill)(other)).Level != global::Cfg.Passive.EPSkillLevel.White)
				{
					goto __obf_state_642_1;
				}
				goto IL_00f7;
			__obf_state_642_0:
				if (((Cfg.Passiveskill.CGloryNumericSkill)(other)).IPID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_642_6;
				}
				goto IL_00c1;
			__obf_state_642_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00f7:
				goto __obf_state_642_2;
			IL_00c1:
				goto __obf_state_642_3;
			IL_0102:
				goto __obf_state_642_0;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 9:
						num = ((num2 != (uint)8) ? 3 : 6);
						continue;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if (num2 == (uint)56)
						{
							num = 4;
							continue;
						}
						goto IL_0057;
					case 4:
						((Cfg.Passiveskill.CGloryNumericSkill)(this)).Level = (Cfg.Passive.EPSkillLevel)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 6:
						((Cfg.Passiveskill.CGloryNumericSkill)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if (num2 != (uint)16)
						{
							goto IL_0057;
						}
						num = 2;
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					default:
						num = ((num2 <= (uint)16) ? 9 : 8);
						continue;
					case 2:
						((Cfg.Passiveskill.CGloryNumericSkill)(this)).IPID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 8:
						num = ((num2 != (uint)(50)) ? 1 : 10);
						continue;
					case 10:
						{
							((RepeatedField<Cfg.Passiveskill.NumGroup>)(num_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passiveskill.NumGroup>)(_repeated_num_codec));
							break;
						}
						IL_0057:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
