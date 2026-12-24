namespace Cfg.Style
{
	public sealed class CCharacterSkill : IMessage<CCharacterSkill>, IMessage, IEquatable<CCharacterSkill>, IDeepCloneable<CCharacterSkill>, IBufferMessage
	{
		private static readonly MessageParser<CCharacterSkill> _parser = new MessageParser<CCharacterSkill>(() => new CCharacterSkill());

		private UnknownFieldSet _unknownFields;

		public const int ConfigIDFieldNumber = 1;

		private int configID_;

		public const int SkillIDFieldNumber = 2;

		private int skillID_;

		public const int NameFieldNumber = 3;

		private string name_ = "";

		public const int IconFieldNumber = 4;

		private string icon_ = "";

		public const int ConditionSkillIDsFieldNumber = 5;

		private static readonly FieldCodec<int> _repeated_conditionSkillIDs_codec = FieldCodec.ForInt32(((uint)(42)));

		private readonly RepeatedField<int> conditionSkillIDs_ = new RepeatedField<int>();

		public const int ConditionStyleIDsFieldNumber = 6;

		private static readonly FieldCodec<int> _repeated_conditionStyleIDs_codec = FieldCodec.ForInt32(((uint)(50)));

		private readonly RepeatedField<int> conditionStyleIDs_ = new RepeatedField<int>();

		public const int UnlockLikeGradeFieldNumber = 7;

		private int unlockLikeGrade_;

		public const int UnlockShowValueFieldNumber = 8;

		private int unlockShowValue_;

		public const int DescFieldNumber = 9;

		private string desc_ = "";

		public const int VideoPathFieldNumber = 10;

		private string videoPath_ = "";

		public const int WWiseIDFieldNumber = 11;

		private int wWiseID_;

		[DebuggerNonUserCode]
		public static MessageParser<CCharacterSkill> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStyleReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Style.CCharacterSkill.Descriptor;

		[DebuggerNonUserCode]
		public int ConfigID
		{
			get
			{
				return configID_;
			}
			set
			{
				configID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SkillID
		{
			get
			{
				return skillID_;
			}
			set
			{
				skillID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Name
		{
			get
			{
				return name_;
			}
			set
			{
				name_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Icon
		{
			get
			{
				return icon_;
			}
			set
			{
				icon_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> ConditionSkillIDs => conditionSkillIDs_;

		[DebuggerNonUserCode]
		public RepeatedField<int> ConditionStyleIDs => conditionStyleIDs_;

		[DebuggerNonUserCode]
		public int UnlockLikeGrade
		{
			get
			{
				return unlockLikeGrade_;
			}
			set
			{
				unlockLikeGrade_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UnlockShowValue
		{
			get
			{
				return unlockShowValue_;
			}
			set
			{
				unlockShowValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Desc
		{
			get
			{
				return desc_;
			}
			set
			{
				desc_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string VideoPath
		{
			get
			{
				return videoPath_;
			}
			set
			{
				videoPath_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int WWiseID
		{
			get
			{
				return wWiseID_;
			}
			set
			{
				wWiseID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CCharacterSkill()
		{
		}

		[DebuggerNonUserCode]
		public CCharacterSkill(CCharacterSkill other)
			: this()
		{
			configID_ = other.configID_;
			skillID_ = other.skillID_;
			name_ = other.name_;
			icon_ = other.icon_;
			conditionSkillIDs_ = ((RepeatedField<int>)(other.conditionSkillIDs_)).Clone();
			conditionStyleIDs_ = ((RepeatedField<int>)(other.conditionStyleIDs_)).Clone();
			unlockLikeGrade_ = other.unlockLikeGrade_;
			unlockShowValue_ = other.unlockShowValue_;
			desc_ = other.desc_;
			videoPath_ = other.videoPath_;
			wWiseID_ = other.wWiseID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCharacterSkill Clone()
		{
			return new CCharacterSkill(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Style.CCharacterSkill)(this)).Equals((Cfg.Style.CCharacterSkill)(other as CCharacterSkill));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCharacterSkill other)
		{
			int num = ((other == null) ? 18 : 14);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Style.CCharacterSkill)(this)).Name != ((Cfg.Style.CCharacterSkill)(other)).Name) ? 21 : 0);
					break;
				case 25:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 9:
					num = ((((Cfg.Style.CCharacterSkill)(this)).UnlockShowValue == ((Cfg.Style.CCharacterSkill)(other)).UnlockShowValue) ? 17 : 13);
					break;
				case 20:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Style.CCharacterSkill)(this)).Icon != ((Cfg.Style.CCharacterSkill)(other)).Icon) ? 24 : 10);
					break;
				case 4:
					num = ((((Cfg.Style.CCharacterSkill)(this)).WWiseID == ((Cfg.Style.CCharacterSkill)(other)).WWiseID) ? 5 : 8);
					break;
				case 24:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((Cfg.Style.CCharacterSkill)(this)).SkillID == ((Cfg.Style.CCharacterSkill)(other)).SkillID) ? 1 : 12);
					break;
				case 6:
					return (byte)(0) != 0;
				case 14:
					num = ((other != this) ? 11 : 25);
					break;
				case 10:
					num = (((RepeatedField<int>)(conditionSkillIDs_)).Equals((RepeatedField<int>)(other.conditionSkillIDs_)) ? 15 : 6);
					break;
				case 15:
					num = (((RepeatedField<int>)(conditionStyleIDs_)).Equals((RepeatedField<int>)(other.conditionStyleIDs_)) ? 16 : 22);
					break;
				case 23:
					num = ((((Cfg.Style.CCharacterSkill)(this)).VideoPath != ((Cfg.Style.CCharacterSkill)(other)).VideoPath) ? 20 : 4);
					break;
				case 19:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((((Cfg.Style.CCharacterSkill)(this)).ConfigID == ((Cfg.Style.CCharacterSkill)(other)).ConfigID) ? 2 : 19);
					break;
				case 3:
					return (byte)(0) != 0;
				case 17:
					num = ((((Cfg.Style.CCharacterSkill)(this)).Desc != ((Cfg.Style.CCharacterSkill)(other)).Desc) ? 7 : 23);
					break;
				case 12:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 21:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 22:
					return (byte)(0) != 0;
				case 16:
					num = ((((Cfg.Style.CCharacterSkill)(this)).UnlockLikeGrade == ((Cfg.Style.CCharacterSkill)(other)).UnlockLikeGrade) ? 9 : 3);
					break;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (((Cfg.Style.CCharacterSkill)(this)).Name.Length != 0)
					{
						num = 19;
						continue;
					}
					goto IL_01f5;
				case 1:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 19:
					num2 ^= ((Cfg.Style.CCharacterSkill)(this)).Name.GetHashCode();
					goto IL_01f5;
				case 18:
					num2 ^= ((Cfg.Style.CCharacterSkill)(this)).SkillID.GetHashCode();
					goto IL_0110;
				case 15:
					if (((Cfg.Style.CCharacterSkill)(this)).Icon.Length != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0216;
				case 6:
					if (((Cfg.Style.CCharacterSkill)(this)).UnlockShowValue != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0105;
				case 4:
					num2 ^= ((Cfg.Style.CCharacterSkill)(this)).VideoPath.GetHashCode();
					goto IL_0083;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Style.CCharacterSkill)(this)).UnlockShowValue.GetHashCode()));
					goto IL_0105;
				case 9:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Style.CCharacterSkill)(this)).ConfigID != 0)
					{
						num = 12;
						continue;
					}
					goto IL_02c1;
				case 11:
					if (((Cfg.Style.CCharacterSkill)(this)).WWiseID != 0)
					{
						num = 16;
						continue;
					}
					goto IL_02d7;
				case 12:
					num2 ^= ((Cfg.Style.CCharacterSkill)(this)).ConfigID.GetHashCode();
					goto IL_02c1;
				case 8:
					num2 ^= ((Cfg.Style.CCharacterSkill)(this)).UnlockLikeGrade.GetHashCode();
					goto IL_020b;
				case 5:
					if (((Cfg.Style.CCharacterSkill)(this)).Desc.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0061;
				case 16:
					num2 = ExprUtility.Xor((num2), (((Cfg.Style.CCharacterSkill)(this)).WWiseID.GetHashCode()));
					goto IL_02d7;
				case 17:
					if (((Cfg.Style.CCharacterSkill)(this)).SkillID != 0)
					{
						num = 18;
						continue;
					}
					goto IL_0110;
				case 14:
					if (((Cfg.Style.CCharacterSkill)(this)).VideoPath.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0083;
				case 13:
					num2 ^= ((Cfg.Style.CCharacterSkill)(this)).Icon.GetHashCode();
					goto IL_0216;
				case 2:
					num2 ^= conditionSkillIDs_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (conditionStyleIDs_.GetHashCode()));
					if (((Cfg.Style.CCharacterSkill)(this)).UnlockLikeGrade != 0)
					{
						num = 8;
						continue;
					}
					goto IL_020b;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Style.CCharacterSkill)(this)).Desc.GetHashCode()));
						goto IL_0061;
					}
					IL_0216:
					num = 2;
					continue;
					IL_0110:
					num = 7;
					continue;
					IL_0061:
					num = 14;
					continue;
					IL_020b:
					num = 6;
					continue;
					IL_02d7:
					num = 1;
					continue;
					IL_02c1:
					num = 17;
					continue;
					IL_0083:
					num = 11;
					continue;
					IL_01f5:
					num = 15;
					continue;
					IL_0105:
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
						goto __obf_state_401_default;
			__obf_state_401_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Style.CCharacterSkill)(this)).UnlockShowValue));
				goto IL_00be;
			__obf_state_401_8:
				if (((Cfg.Style.CCharacterSkill)(this)).Desc.Length != 0)
				{
					goto __obf_state_401_12;
				}
				goto IL_02e0;
			__obf_state_401_11:
				if (_unknownFields != null)
				{
					goto __obf_state_401_14;
				}
				return;
			__obf_state_401_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Style.CCharacterSkill)(this)).ConfigID));
				goto IL_02ca;
			__obf_state_401_7:
				if (((Cfg.Style.CCharacterSkill)(this)).Name.Length != 0)
				{
					goto __obf_state_401_5;
				}
				goto IL_0197;
			__obf_state_401_4:
				if (((Cfg.Style.CCharacterSkill)(this)).VideoPath.Length != 0)
				{
					goto __obf_state_401_1;
				}
				goto IL_0333;
			__obf_state_401_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Style.CCharacterSkill)(this)).UnlockLikeGrade));
				goto IL_0291;
			__obf_state_401_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Style.CCharacterSkill)(this)).WWiseID));
				goto IL_0244;
			__obf_state_401_15:
				if (((Cfg.Style.CCharacterSkill)(this)).Icon.Length != 0)
				{
					goto __obf_state_401_9;
				}
				goto IL_00ff;
			__obf_state_401_default:
				if (((Cfg.Style.CCharacterSkill)(this)).ConfigID != 0)
				{
					goto __obf_state_401_13;
				}
				goto IL_02ca;
			__obf_state_401_17:
				if (((Cfg.Style.CCharacterSkill)(this)).SkillID != 0)
				{
					goto __obf_state_401_6;
				}
				goto IL_01bc;
			__obf_state_401_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)82)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Style.CCharacterSkill)(this)).VideoPath));
				goto IL_0333;
			__obf_state_401_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Style.CCharacterSkill)(this)).Icon));
				goto IL_00ff;
			__obf_state_401_14:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_401_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x21E7AF9D ^ 568831959))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Style.CCharacterSkill)(this)).Desc));
				goto IL_02e0;
			__obf_state_401_2:
				if (((Cfg.Style.CCharacterSkill)(this)).UnlockShowValue != 0)
				{
					goto __obf_state_401_16;
				}
				goto IL_00be;
			__obf_state_401_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Style.CCharacterSkill)(this)).SkillID));
				goto IL_01bc;
			__obf_state_401_10:
				((RepeatedField<int>)(conditionSkillIDs_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_conditionSkillIDs_codec));
				((RepeatedField<int>)(conditionStyleIDs_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_conditionStyleIDs_codec));
				if (((Cfg.Style.CCharacterSkill)(this)).UnlockLikeGrade != 0)
				{
					goto __obf_state_401_19;
				}
				goto IL_0291;
			__obf_state_401_0:
				if (((Cfg.Style.CCharacterSkill)(this)).WWiseID != 0)
				{
					goto __obf_state_401_18;
				}
				goto IL_0244;
			__obf_state_401_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Style.CCharacterSkill)(this)).Name));
					goto IL_0197;
				}
			IL_0197:
				goto __obf_state_401_15;
			IL_02ca:
				goto __obf_state_401_17;
			IL_01bc:
				goto __obf_state_401_7;
			IL_00ff:
				goto __obf_state_401_10;
			IL_0244:
				goto __obf_state_401_11;
			IL_0291:
				goto __obf_state_401_2;
			IL_00be:
				goto __obf_state_401_8;
			IL_0333:
				goto __obf_state_401_0;
			IL_02e0:
				goto __obf_state_401_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (((Cfg.Style.CCharacterSkill)(this)).Name.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_026e;
				case 18:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Style.CCharacterSkill)(this)).SkillID))))));
					goto IL_0263;
				default:
					num2 = 0;
					if (((Cfg.Style.CCharacterSkill)(this)).ConfigID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_029a;
				case 15:
					if (((Cfg.Style.CCharacterSkill)(this)).UnlockShowValue != 0)
					{
						num = 16;
						continue;
					}
					goto IL_03d3;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Style.CCharacterSkill)(this)).WWiseID));
					goto IL_0227;
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Style.CCharacterSkill)(this)).ConfigID))));
					goto IL_029a;
				case 8:
					if (((Cfg.Style.CCharacterSkill)(this)).Icon.Length != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0083;
				case 6:
					if (((Cfg.Style.CCharacterSkill)(this)).VideoPath.Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00d4;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Style.CCharacterSkill)(this)).Name))));
					goto IL_026e;
				case 17:
					if (((Cfg.Style.CCharacterSkill)(this)).SkillID != 0)
					{
						num = 18;
						continue;
					}
					goto IL_0263;
				case 19:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Style.CCharacterSkill)(this)).Desc));
					goto IL_02ce;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Style.CCharacterSkill)(this)).UnlockLikeGrade));
					goto IL_00df;
				case 16:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Style.CCharacterSkill)(this)).UnlockShowValue))))));
					goto IL_03d3;
				case 3:
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(conditionSkillIDs_)).CalculateSize((FieldCodec<int>)(_repeated_conditionSkillIDs_codec))));
					num2 += ((RepeatedField<int>)(conditionStyleIDs_)).CalculateSize((FieldCodec<int>)(_repeated_conditionStyleIDs_codec));
					if (((Cfg.Style.CCharacterSkill)(this)).UnlockLikeGrade != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00df;
				case 14:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Style.CCharacterSkill)(this)).Icon))));
					goto IL_0083;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Style.CCharacterSkill)(this)).VideoPath));
					goto IL_00d4;
				case 13:
					if (((Cfg.Style.CCharacterSkill)(this)).WWiseID != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0227;
				case 1:
					if (((Cfg.Style.CCharacterSkill)(this)).Desc.Length != 0)
					{
						num = 19;
						continue;
					}
					goto IL_02ce;
				case 4:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_03d3:
					num = 1;
					continue;
					IL_00df:
					num = 15;
					continue;
					IL_02ce:
					num = 6;
					continue;
					IL_026e:
					num = 8;
					continue;
					IL_029a:
					num = 17;
					continue;
					IL_00d4:
					num = 13;
					continue;
					IL_0083:
					num = 3;
					continue;
					IL_0227:
					num = 2;
					continue;
					IL_0263:
					num = 12;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCharacterSkill other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_402_default;
			__obf_state_402_5:
				((RepeatedField<int>)(conditionSkillIDs_)).Add((IEnumerable<int>)(other.conditionSkillIDs_));
				((RepeatedField<int>)(conditionStyleIDs_)).Add((IEnumerable<int>)(other.conditionStyleIDs_));
				if (((Cfg.Style.CCharacterSkill)(other)).UnlockLikeGrade != 0)
				{
					goto __obf_state_402_9;
				}
				goto IL_00df;
			__obf_state_402_14:
				if (((Cfg.Style.CCharacterSkill)(other)).VideoPath.Length != 0)
				{
					goto __obf_state_402_15;
				}
				goto IL_01d7;
			__obf_state_402_9:
				((Cfg.Style.CCharacterSkill)(this)).UnlockLikeGrade = (((Cfg.Style.CCharacterSkill)(other)).UnlockLikeGrade);
				goto IL_00df;
			__obf_state_402_0:
				((Cfg.Style.CCharacterSkill)(this)).Name = (string)(((Cfg.Style.CCharacterSkill)(other)).Name);
				goto IL_02f2;
			__obf_state_402_8:
				((Cfg.Style.CCharacterSkill)(this)).SkillID = (((Cfg.Style.CCharacterSkill)(other)).SkillID);
				goto IL_01e2;
			__obf_state_402_11:
				if (((Cfg.Style.CCharacterSkill)(other)).SkillID != 0)
				{
					goto __obf_state_402_8;
				}
				goto IL_01e2;
			__obf_state_402_4:
				if (((Cfg.Style.CCharacterSkill)(other)).WWiseID != 0)
				{
					goto __obf_state_402_7;
				}
				goto IL_0165;
			__obf_state_402_16:
				if (((Cfg.Style.CCharacterSkill)(other)).UnlockShowValue != 0)
				{
					goto __obf_state_402_1;
				}
				goto IL_022e;
			__obf_state_402_2:
				if (((Cfg.Style.CCharacterSkill)(other)).Desc.Length != 0)
				{
					goto __obf_state_402_6;
				}
				goto IL_01f8;
			__obf_state_402_12:
				if (((Cfg.Style.CCharacterSkill)(other)).Icon.Length != 0)
				{
					goto __obf_state_402_13;
				}
				goto IL_0170;
			__obf_state_402_1:
				((Cfg.Style.CCharacterSkill)(this)).UnlockShowValue = (((Cfg.Style.CCharacterSkill)(other)).UnlockShowValue);
				goto IL_022e;
			__obf_state_402_15:
				((Cfg.Style.CCharacterSkill)(this)).VideoPath = (string)(((Cfg.Style.CCharacterSkill)(other)).VideoPath);
				goto IL_01d7;
			__obf_state_402_7:
				((Cfg.Style.CCharacterSkill)(this)).WWiseID = (((Cfg.Style.CCharacterSkill)(other)).WWiseID);
				goto IL_0165;
			__obf_state_402_13:
				((Cfg.Style.CCharacterSkill)(this)).Icon = (string)(((Cfg.Style.CCharacterSkill)(other)).Icon);
				goto IL_0170;
			__obf_state_402_10:
				((Cfg.Style.CCharacterSkill)(this)).ConfigID = (((Cfg.Style.CCharacterSkill)(other)).ConfigID);
				goto IL_0192;
			__obf_state_402_default:
				if (((Cfg.Style.CCharacterSkill)(other)).ConfigID != 0)
				{
					goto __obf_state_402_10;
				}
				goto IL_0192;
			__obf_state_402_17:
				if (((Cfg.Style.CCharacterSkill)(other)).Name.Length != 0)
				{
					goto __obf_state_402_0;
				}
				goto IL_02f2;
			__obf_state_402_6:
				((Cfg.Style.CCharacterSkill)(this)).Desc = (string)(((Cfg.Style.CCharacterSkill)(other)).Desc);
				goto IL_01f8;
			__obf_state_402_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_02f2:
				goto __obf_state_402_12;
			IL_0192:
				goto __obf_state_402_11;
			IL_0170:
				goto __obf_state_402_5;
			IL_01f8:
				goto __obf_state_402_14;
			IL_00df:
				goto __obf_state_402_16;
			IL_022e:
				goto __obf_state_402_2;
			IL_01d7:
				goto __obf_state_402_4;
			IL_0165:
				goto __obf_state_402_3;
			IL_01e2:
				goto __obf_state_402_17;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 17:
						((Cfg.Style.CCharacterSkill)(this)).Desc = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 3:
						((RepeatedField<int>)(conditionSkillIDs_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_conditionSkillIDs_codec));
						break;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 27:
						((Cfg.Style.CCharacterSkill)(this)).WWiseID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 2:
						((Cfg.Style.CCharacterSkill)(this)).UnlockLikeGrade = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 24:
						num = ((num2 != (uint)34) ? 13 : 19);
						continue;
					case 9:
						if (num2 != (uint)(50))
						{
							num = 11;
							continue;
						}
						goto IL_03d9;
					case 1:
						num = ((num2 == (uint)8) ? 28 : 22);
						continue;
					case 6:
						if (num2 == (uint)(0x21E7AF9D ^ 568831959))
						{
							num = 17;
							continue;
						}
						goto IL_0351;
					case 25:
						if (num2 == (uint)(88))
						{
							num = 27;
							continue;
						}
						goto IL_0351;
					case 23:
						((Cfg.Style.CCharacterSkill)(this)).SkillID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 22:
						num = ((num2 == (uint)16) ? 23 : 21);
						continue;
					default:
						num = ((num2 <= (uint)(42)) ? 7 : 20);
						continue;
					case 7:
						num = ((num2 <= (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 1 : 24);
						continue;
					case 26:
						((Cfg.Style.CCharacterSkill)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 20:
						num = ((num2 > (uint)56) ? 18 : 29);
						continue;
					case 11:
						if (num2 != (uint)56)
						{
							goto IL_0351;
						}
						num = 2;
						continue;
					case 21:
						if (num2 != (uint)(26))
						{
							goto IL_0351;
						}
						num = 26;
						continue;
					case 10:
						((RepeatedField<int>)(conditionStyleIDs_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_conditionStyleIDs_codec));
						break;
					case 5:
						num = ((num2 == (uint)82) ? 16 : 25);
						continue;
					case 13:
						if (num2 != (uint)ExprUtility.Add((878968331), (-878968291)))
						{
							num = 12;
							continue;
						}
						goto IL_035c;
					case 18:
						num = ((num2 > (uint)(0x21E7AF9D ^ 568831959)) ? 5 : 14);
						continue;
					case 15:
						((Cfg.Style.CCharacterSkill)(this)).UnlockShowValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						num = ((num2 != (uint)64) ? 6 : 15);
						continue;
					case 19:
						((Cfg.Style.CCharacterSkill)(this)).Icon = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 29:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							num = 9;
							continue;
						}
						goto IL_03d9;
					case 16:
						((Cfg.Style.CCharacterSkill)(this)).VideoPath = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 28:
						((Cfg.Style.CCharacterSkill)(this)).ConfigID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						{
							if (num2 != (uint)(42))
							{
								goto IL_0351;
							}
							goto IL_035c;
						}
						IL_03d9:
						num = 10;
						continue;
						IL_035c:
						num = 3;
						continue;
						IL_0351:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
