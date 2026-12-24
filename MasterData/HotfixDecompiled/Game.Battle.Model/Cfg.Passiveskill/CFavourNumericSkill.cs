namespace Cfg.Passiveskill
{
	public sealed class CFavourNumericSkill : IMessage<CFavourNumericSkill>, IMessage, IEquatable<CFavourNumericSkill>, IDeepCloneable<CFavourNumericSkill>, IBufferMessage
	{
		private static readonly MessageParser<CFavourNumericSkill> _parser = new MessageParser<CFavourNumericSkill>(() => new CFavourNumericSkill());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int IPIDFieldNumber = 2;

		private global::Cfg.IpCharacter.IPCharacterEnum iPID_;

		public const int NumFieldNumber = 6;

		private static readonly FieldCodec<NumGroup> _repeated_num_codec = FieldCodec.ForMessage(((uint)(50)), (MessageParser<Cfg.Passiveskill.NumGroup>)(Cfg.Passiveskill.NumGroup.Parser));

		private readonly RepeatedField<NumGroup> num_ = new RepeatedField<NumGroup>();

		public const int PSkillIDFieldNumber = 7;

		private int pSkillID_;

		[DebuggerNonUserCode]
		public static MessageParser<CFavourNumericSkill> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPassiveskillReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CFavourNumericSkill.Descriptor;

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
		public int PSkillID
		{
			get
			{
				return pSkillID_;
			}
			set
			{
				pSkillID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CFavourNumericSkill()
		{
		}

		[DebuggerNonUserCode]
		public CFavourNumericSkill(CFavourNumericSkill other)
			: this()
		{
			id_ = other.id_;
			iPID_ = other.iPID_;
			num_ = ((RepeatedField<Cfg.Passiveskill.NumGroup>)(other.num_)).Clone();
			pSkillID_ = other.pSkillID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CFavourNumericSkill Clone()
		{
			return new CFavourNumericSkill(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CFavourNumericSkill)(this)).Equals((CFavourNumericSkill)(other as CFavourNumericSkill));
		}

		[DebuggerNonUserCode]
		public bool Equals(CFavourNumericSkill other)
		{
			int num = ((other == null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 11:
					return (byte)(0) != 0;
				case 5:
					num = ((((CFavourNumericSkill)(this)).PSkillID == ((CFavourNumericSkill)(other)).PSkillID) ? 9 : 7);
					break;
				case 4:
					num = (((RepeatedField<Cfg.Passiveskill.NumGroup>)(num_)).Equals((RepeatedField<Cfg.Passiveskill.NumGroup>)(other.num_)) ? 5 : 8);
					break;
				case 10:
					num = ((((CFavourNumericSkill)(this)).Id == ((CFavourNumericSkill)(other)).Id) ? 6 : 0);
					break;
				case 2:
					num = ((other == this) ? 1 : 10);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 6:
					num = ((((CFavourNumericSkill)(this)).IPID != ((CFavourNumericSkill)(other)).IPID) ? 11 : 4);
					break;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (((CFavourNumericSkill)(this)).IPID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 5;
						continue;
					}
					goto IL_0070;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					num2 ^= ((CFavourNumericSkill)(this)).PSkillID.GetHashCode();
					goto IL_0121;
				default:
					num2 = 1;
					if (((CFavourNumericSkill)(this)).Id != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00ae;
				case 0:
					num2 = ExprUtility.Xor((num2), (((CFavourNumericSkill)(this)).Id.GetHashCode()));
					goto IL_00ae;
				case 6:
					num2 = ExprUtility.Xor((num2), (num_.GetHashCode()));
					if (((CFavourNumericSkill)(this)).PSkillID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0121;
				case 5:
					{
						num2 ^= ((CFavourNumericSkill)(this)).IPID.GetHashCode();
						goto IL_0070;
					}
					IL_00ae:
					num = 7;
					continue;
					IL_0121:
					num = 3;
					continue;
					IL_0070:
					num = 6;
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
						goto __obf_state_638_default;
			__obf_state_638_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_638_4:
				if (_unknownFields != null)
				{
					goto __obf_state_638_3;
				}
				return;
			__obf_state_638_default:
				if (((CFavourNumericSkill)(this)).Id != 0)
				{
					goto __obf_state_638_6;
				}
				goto IL_0069;
			__obf_state_638_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CFavourNumericSkill)(this)).PSkillID));
				goto IL_0088;
			__obf_state_638_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CFavourNumericSkill)(this)).Id));
				goto IL_0069;
			__obf_state_638_7:
				if (((CFavourNumericSkill)(this)).IPID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_638_5;
				}
				goto IL_0054;
			__obf_state_638_0:
				((RepeatedField<Cfg.Passiveskill.NumGroup>)(num_)).WriteTo(ref output, (FieldCodec<Cfg.Passiveskill.NumGroup>)(_repeated_num_codec));
				if (((CFavourNumericSkill)(this)).PSkillID != 0)
				{
					goto __obf_state_638_1;
				}
				goto IL_0088;
			__obf_state_638_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CFavourNumericSkill)(this)).IPID));
					goto IL_0054;
				}
			IL_0069:
				goto __obf_state_638_7;
			IL_0054:
				goto __obf_state_638_0;
			IL_0088:
				goto __obf_state_638_4;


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
				case 7:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((CFavourNumericSkill)(this)).Id))))));
					goto IL_0133;
				case 1:
					num2 += ((RepeatedField<Cfg.Passiveskill.NumGroup>)(num_)).CalculateSize((FieldCodec<Cfg.Passiveskill.NumGroup>)(_repeated_num_codec));
					if (((CFavourNumericSkill)(this)).PSkillID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00f9;
				case 3:
					if (((CFavourNumericSkill)(this)).IPID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 4;
						continue;
					}
					goto IL_00c7;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CFavourNumericSkill)(this)).Id != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0133;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((CFavourNumericSkill)(this)).IPID))));
					goto IL_00c7;
				case 6:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((CFavourNumericSkill)(this)).PSkillID));
						goto IL_00f9;
					}
					IL_0133:
					num = 3;
					continue;
					IL_00c7:
					num = 1;
					continue;
					IL_00f9:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CFavourNumericSkill other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_639_default;
			__obf_state_639_5:
				((RepeatedField<Cfg.Passiveskill.NumGroup>)(num_)).Add((IEnumerable<Cfg.Passiveskill.NumGroup>)(other.num_));
				if (((CFavourNumericSkill)(other)).PSkillID != 0)
				{
					goto __obf_state_639_3;
				}
				goto IL_0054;
			__obf_state_639_default:
				if (((CFavourNumericSkill)(other)).Id != 0)
				{
					goto __obf_state_639_6;
				}
				goto IL_0091;
			__obf_state_639_3:
				((CFavourNumericSkill)(this)).PSkillID = (((CFavourNumericSkill)(other)).PSkillID);
				goto IL_0054;
			__obf_state_639_0:
				((CFavourNumericSkill)(this)).IPID = (Cfg.IpCharacter.IPCharacterEnum)((int)((CFavourNumericSkill)(other)).IPID);
				goto IL_00b2;
			__obf_state_639_6:
				((CFavourNumericSkill)(this)).Id = (((CFavourNumericSkill)(other)).Id);
				goto IL_0091;
			__obf_state_639_1:
				if (((CFavourNumericSkill)(other)).IPID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_639_0;
				}
				goto IL_00b2;
			__obf_state_639_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00b2:
				goto __obf_state_639_5;
			IL_0054:
				goto __obf_state_639_4;
			IL_0091:
				goto __obf_state_639_1;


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
					case 2:
						((CFavourNumericSkill)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 <= (uint)16) ? 9 : 7);
						continue;
					case 4:
						if (num2 != (uint)16)
						{
							goto IL_0054;
						}
						num = 0;
						continue;
					case 7:
						num = ((num2 != (uint)(50)) ? 10 : 1);
						continue;
					case 10:
						if (num2 == (uint)56)
						{
							num = 6;
							continue;
						}
						goto IL_0054;
					case 9:
						num = ((num2 != (uint)8) ? 4 : 2);
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 1:
						((RepeatedField<Cfg.Passiveskill.NumGroup>)(num_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passiveskill.NumGroup>)(_repeated_num_codec));
						break;
					case 6:
						((CFavourNumericSkill)(this)).PSkillID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						{
							((CFavourNumericSkill)(this)).IPID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
							break;
						}
						IL_0054:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
