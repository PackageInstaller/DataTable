namespace Cfg.Board
{
	public sealed class CMercenary : IMessage<CMercenary>, IMessage, IEquatable<CMercenary>, IDeepCloneable<CMercenary>, IBufferMessage
	{
		private static readonly MessageParser<CMercenary> _parser = new MessageParser<CMercenary>(() => new CMercenary());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int LevelFieldNumber = 3;

		private int level_;

		public const int VTypeIDFieldNumber = 4;

		private int vTypeID_;

		public const int StyleIDFieldNumber = 5;

		private int styleID_;

		public const int CharacterSkillFieldNumber = 6;

		private static readonly FieldCodec<int> _repeated_characterSkill_codec = FieldCodec.ForInt32(((uint)(50)));

		private readonly RepeatedField<int> characterSkill_ = new RepeatedField<int>();

		public const int OtherPSkillFieldNumber = 7;

		private static readonly FieldCodec<CPSkillInfo> _repeated_otherPSkill_codec = FieldCodec.ForMessage(((uint)(58)), (MessageParser<Cfg.Board.CPSkillInfo>)(Cfg.Board.CPSkillInfo.Parser));

		private readonly RepeatedField<CPSkillInfo> otherPSkill_ = new RepeatedField<CPSkillInfo>();

		public const int LogicFieldNumber = 8;

		private int logic_;

		public const int WillpowerFieldNumber = 9;

		private int willpower_;

		public const int PerceptionFieldNumber = 10;

		private int perception_;

		[DebuggerNonUserCode]
		public static MessageParser<CMercenary> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgBoardReflection.Descriptor)).MessageTypes[13];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Board.CMercenary.Descriptor;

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
		public int VTypeID
		{
			get
			{
				return vTypeID_;
			}
			set
			{
				vTypeID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StyleID
		{
			get
			{
				return styleID_;
			}
			set
			{
				styleID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> CharacterSkill => characterSkill_;

		[DebuggerNonUserCode]
		public RepeatedField<CPSkillInfo> OtherPSkill => otherPSkill_;

		[DebuggerNonUserCode]
		public int Logic
		{
			get
			{
				return logic_;
			}
			set
			{
				logic_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Willpower
		{
			get
			{
				return willpower_;
			}
			set
			{
				willpower_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Perception
		{
			get
			{
				return perception_;
			}
			set
			{
				perception_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CMercenary()
		{
		}

		[DebuggerNonUserCode]
		public CMercenary(CMercenary other)
			: this()
		{
			id_ = other.id_;
			level_ = other.level_;
			vTypeID_ = other.vTypeID_;
			styleID_ = other.styleID_;
			characterSkill_ = ((RepeatedField<int>)(other.characterSkill_)).Clone();
			otherPSkill_ = ((RepeatedField<Cfg.Board.CPSkillInfo>)(other.otherPSkill_)).Clone();
			logic_ = other.logic_;
			willpower_ = other.willpower_;
			perception_ = other.perception_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CMercenary Clone()
		{
			return new CMercenary(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Board.CMercenary)(this)).Equals((Cfg.Board.CMercenary)(other as CMercenary));
		}

		[DebuggerNonUserCode]
		public bool Equals(CMercenary other)
		{
			int num = ((other == null) ? 21 : 4);
			while (true)
			{
				switch (num)
				{
				case 20:
					num = ((((Cfg.Board.CMercenary)(this)).Willpower == ((Cfg.Board.CMercenary)(other)).Willpower) ? 19 : 7);
					break;
				case 13:
					return (byte)(0) != 0;
				case 12:
					num = (((RepeatedField<int>)(characterSkill_)).Equals((RepeatedField<int>)(other.characterSkill_)) ? 15 : 16);
					break;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Board.CMercenary)(this)).Logic != ((Cfg.Board.CMercenary)(other)).Logic) ? 8 : 20);
					break;
				case 7:
					return (byte)(0) != 0;
				case 11:
					num = ((((Cfg.Board.CMercenary)(this)).Level == ((Cfg.Board.CMercenary)(other)).Level) ? 5 : 2);
					break;
				case 19:
					num = ((((Cfg.Board.CMercenary)(this)).Perception != ((Cfg.Board.CMercenary)(other)).Perception) ? 9 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Board.CMercenary)(this)).VTypeID != ((Cfg.Board.CMercenary)(other)).VTypeID) ? 13 : 18);
					break;
				case 16:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 14 : 10);
					break;
				case 15:
					num = (((RepeatedField<Cfg.Board.CPSkillInfo>)(otherPSkill_)).Equals((RepeatedField<Cfg.Board.CPSkillInfo>)(other.otherPSkill_)) ? 3 : 0);
					break;
				case 14:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 9:
					return (byte)(0) != 0;
				case 18:
					num = ((((Cfg.Board.CMercenary)(this)).StyleID == ((Cfg.Board.CMercenary)(other)).StyleID) ? 12 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((((Cfg.Board.CMercenary)(this)).Id != ((Cfg.Board.CMercenary)(other)).Id) ? 17 : 11);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 12;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num2 = ExprUtility.Xor((num2), (characterSkill_.GetHashCode()));
					num2 ^= otherPSkill_.GetHashCode();
					if (((Cfg.Board.CMercenary)(this)).Logic != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00c3;
				case 15:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 14:
					num2 ^= ((Cfg.Board.CMercenary)(this)).StyleID.GetHashCode();
					goto IL_0061;
				case 2:
					num2 ^= ((Cfg.Board.CMercenary)(this)).Logic.GetHashCode();
					goto IL_00c3;
				case 1:
					if (((Cfg.Board.CMercenary)(this)).Willpower != 0)
					{
						num = 10;
						continue;
					}
					goto IL_009d;
				case 11:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					if (((Cfg.Board.CMercenary)(this)).StyleID != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0061;
				case 10:
					num2 ^= ((Cfg.Board.CMercenary)(this)).Willpower.GetHashCode();
					goto IL_009d;
				case 7:
					if (((Cfg.Board.CMercenary)(this)).Level != 0)
					{
						num = 13;
						continue;
					}
					goto IL_027b;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Board.CMercenary)(this)).Id != 0)
					{
						num = 5;
						continue;
					}
					goto IL_011e;
				case 5:
					num2 ^= ((Cfg.Board.CMercenary)(this)).Id.GetHashCode();
					goto IL_011e;
				case 8:
					if (((Cfg.Board.CMercenary)(this)).VTypeID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00e9;
				case 3:
					num2 ^= ((Cfg.Board.CMercenary)(this)).VTypeID.GetHashCode();
					goto IL_00e9;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Board.CMercenary)(this)).Perception.GetHashCode()));
					goto IL_0059;
				case 6:
					if (((Cfg.Board.CMercenary)(this)).Perception != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0059;
				case 13:
					{
						num2 ^= ((Cfg.Board.CMercenary)(this)).Level.GetHashCode();
						goto IL_027b;
					}
					IL_0059:
					num = 15;
					continue;
					IL_00e9:
					num = 4;
					continue;
					IL_0061:
					num = 9;
					continue;
					IL_011e:
					num = 7;
					continue;
					IL_027b:
					num = 8;
					continue;
					IL_00c3:
					num = 1;
					continue;
					IL_009d:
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
						goto __obf_state_1416_default;
			__obf_state_1416_15:
				if (_unknownFields != null)
				{
					goto __obf_state_1416_10;
				}
				return;
			__obf_state_1416_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CMercenary)(this)).Id));
				goto IL_02eb;
			__obf_state_1416_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CMercenary)(this)).StyleID));
				goto IL_0059;
			__obf_state_1416_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CMercenary)(this)).Perception));
				goto IL_0160;
			__obf_state_1416_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CMercenary)(this)).Level));
				goto IL_0256;
			__obf_state_1416_10:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1416_0:
				if (((Cfg.Board.CMercenary)(this)).StyleID != 0)
				{
					goto __obf_state_1416_14;
				}
				goto IL_0059;
			__obf_state_1416_default:
				if (((Cfg.Board.CMercenary)(this)).Id != 0)
				{
					goto __obf_state_1416_3;
				}
				goto IL_02eb;
			__obf_state_1416_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CMercenary)(this)).Logic));
				goto IL_01e6;
			__obf_state_1416_12:
				((RepeatedField<int>)(characterSkill_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_characterSkill_codec));
				((RepeatedField<Cfg.Board.CPSkillInfo>)(otherPSkill_)).WriteTo(ref output, (FieldCodec<Cfg.Board.CPSkillInfo>)(_repeated_otherPSkill_codec));
				if (((Cfg.Board.CMercenary)(this)).Logic != 0)
				{
					goto __obf_state_1416_4;
				}
				goto IL_01e6;
			__obf_state_1416_8:
				if (((Cfg.Board.CMercenary)(this)).Level != 0)
				{
					goto __obf_state_1416_13;
				}
				goto IL_0256;
			__obf_state_1416_7:
				if (((Cfg.Board.CMercenary)(this)).Perception != 0)
				{
					goto __obf_state_1416_5;
				}
				goto IL_0160;
			__obf_state_1416_9:
				if (((Cfg.Board.CMercenary)(this)).VTypeID != 0)
				{
					goto __obf_state_1416_6;
				}
				goto IL_02d5;
			__obf_state_1416_1:
				if (((Cfg.Board.CMercenary)(this)).Willpower != 0)
				{
					goto __obf_state_1416_11;
				}
				goto IL_02e0;
			__obf_state_1416_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CMercenary)(this)).VTypeID));
				goto IL_02d5;
			__obf_state_1416_11:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CMercenary)(this)).Willpower));
					goto IL_02e0;
				}
			IL_02e0:
				goto __obf_state_1416_7;
			IL_0160:
				goto __obf_state_1416_15;
			IL_02d5:
				goto __obf_state_1416_0;
			IL_0059:
				goto __obf_state_1416_12;
			IL_01e6:
				goto __obf_state_1416_1;
			IL_02eb:
				goto __obf_state_1416_8;
			IL_0256:
				goto __obf_state_1416_9;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Board.CMercenary)(this)).StyleID));
					goto IL_00bf;
				case 2:
					if (((Cfg.Board.CMercenary)(this)).Level != 0)
					{
						num = 5;
						continue;
					}
					goto IL_02aa;
				case 14:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Board.CMercenary)(this)).Logic))));
					goto IL_023c;
				case 7:
					if (((Cfg.Board.CMercenary)(this)).StyleID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00bf;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Board.CMercenary)(this)).Id));
					goto IL_009f;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Board.CMercenary)(this)).Level));
					goto IL_02aa;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Board.CMercenary)(this)).Perception));
					goto IL_0051;
				case 1:
					num2 += ((RepeatedField<int>)(characterSkill_)).CalculateSize((FieldCodec<int>)(_repeated_characterSkill_codec));
					num2 += ((RepeatedField<Cfg.Board.CPSkillInfo>)(otherPSkill_)).CalculateSize((FieldCodec<Cfg.Board.CPSkillInfo>)(_repeated_otherPSkill_codec));
					if (((Cfg.Board.CMercenary)(this)).Logic != 0)
					{
						num = 14;
						continue;
					}
					goto IL_023c;
				default:
					num2 = 0;
					if (((Cfg.Board.CMercenary)(this)).Id != 0)
					{
						num = 3;
						continue;
					}
					goto IL_009f;
				case 4:
					if (((Cfg.Board.CMercenary)(this)).VTypeID != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0278;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Board.CMercenary)(this)).VTypeID));
					goto IL_0278;
				case 15:
					if (((Cfg.Board.CMercenary)(this)).Willpower != 0)
					{
						num = 13;
						continue;
					}
					goto IL_026d;
				case 12:
					if (((Cfg.Board.CMercenary)(this)).Perception != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0051;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Board.CMercenary)(this)).Willpower));
					goto IL_026d;
				case 6:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_023c:
					num = 15;
					continue;
					IL_026d:
					num = 12;
					continue;
					IL_0278:
					num = 7;
					continue;
					IL_02aa:
					num = 4;
					continue;
					IL_0051:
					num = 8;
					continue;
					IL_009f:
					num = 2;
					continue;
					IL_00bf:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CMercenary other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1417_default;
			__obf_state_1417_2:
				((Cfg.Board.CMercenary)(this)).Logic = (((Cfg.Board.CMercenary)(other)).Logic);
				goto IL_01c0;
			__obf_state_1417_8:
				((Cfg.Board.CMercenary)(this)).Perception = (((Cfg.Board.CMercenary)(other)).Perception);
				goto IL_011b;
			__obf_state_1417_6:
				((Cfg.Board.CMercenary)(this)).StyleID = (((Cfg.Board.CMercenary)(other)).StyleID);
				goto IL_00c8;
			__obf_state_1417_0:
				if (((Cfg.Board.CMercenary)(other)).Level != 0)
				{
					goto __obf_state_1417_10;
				}
				goto IL_013e;
			__obf_state_1417_5:
				if (((Cfg.Board.CMercenary)(other)).Perception != 0)
				{
					goto __obf_state_1417_8;
				}
				goto IL_011b;
			__obf_state_1417_11:
				((Cfg.Board.CMercenary)(this)).Willpower = (((Cfg.Board.CMercenary)(other)).Willpower);
				goto IL_01a3;
			__obf_state_1417_1:
				((Cfg.Board.CMercenary)(this)).Id = (((Cfg.Board.CMercenary)(other)).Id);
				goto IL_0253;
			__obf_state_1417_10:
				((Cfg.Board.CMercenary)(this)).Level = (((Cfg.Board.CMercenary)(other)).Level);
				goto IL_013e;
			__obf_state_1417_4:
				if (((Cfg.Board.CMercenary)(other)).StyleID != 0)
				{
					goto __obf_state_1417_6;
				}
				goto IL_00c8;
			__obf_state_1417_9:
				((Cfg.Board.CMercenary)(this)).VTypeID = (((Cfg.Board.CMercenary)(other)).VTypeID);
				goto IL_0198;
			__obf_state_1417_14:
				if (((Cfg.Board.CMercenary)(other)).VTypeID != 0)
				{
					goto __obf_state_1417_9;
				}
				goto IL_0198;
			__obf_state_1417_7:
				((RepeatedField<int>)(characterSkill_)).Add((IEnumerable<int>)(other.characterSkill_));
				((RepeatedField<Cfg.Board.CPSkillInfo>)(otherPSkill_)).Add((IEnumerable<Cfg.Board.CPSkillInfo>)(other.otherPSkill_));
				if (((Cfg.Board.CMercenary)(other)).Logic != 0)
				{
					goto __obf_state_1417_2;
				}
				goto IL_01c0;
			__obf_state_1417_3:
				if (((Cfg.Board.CMercenary)(other)).Willpower != 0)
				{
					goto __obf_state_1417_11;
				}
				goto IL_01a3;
			__obf_state_1417_default:
				if (((Cfg.Board.CMercenary)(other)).Id != 0)
				{
					goto __obf_state_1417_1;
				}
				goto IL_0253;
			__obf_state_1417_12:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_013e:
				goto __obf_state_1417_14;
			IL_00c8:
				goto __obf_state_1417_7;
			IL_0198:
				goto __obf_state_1417_4;
			IL_011b:
				goto __obf_state_1417_12;
			IL_0253:
				goto __obf_state_1417_0;
			IL_01a3:
				goto __obf_state_1417_5;
			IL_01c0:
				goto __obf_state_1417_3;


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
				int num = 12;
				while (true)
				{
					switch (num)
					{
					case 17:
						num = ((num2 != (uint)72) ? 8 : 13);
						continue;
					case 15:
						num = ((num2 <= (uint)(58)) ? 9 : 5);
						continue;
					case 7:
						num = ((num2 == (uint)ExprUtility.Add((878968331), (-878968291))) ? 16 : 21);
						continue;
					case 5:
						num = ((num2 == (uint)64) ? 1 : 17);
						continue;
					case 10:
						num = ((num2 != (uint)8) ? 18 : 22);
						continue;
					case 14:
						((Cfg.Board.CMercenary)(this)).Perception = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						if (num2 != (uint)ExprUtility.Multiply((204414885), (71198922)))
						{
							num = 23;
							continue;
						}
						goto IL_0283;
					default:
						num = ((num2 <= (uint)(2107430259 ^ 0x7D9CD543)) ? 19 : 15);
						continue;
					case 1:
						((Cfg.Board.CMercenary)(this)).Logic = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						((Cfg.Board.CMercenary)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 23:
						if (num2 == (uint)(58))
						{
							num = 2;
							continue;
						}
						goto IL_01f9;
					case 13:
						((Cfg.Board.CMercenary)(this)).Willpower = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_01f9;
						}
						goto IL_0283;
					case 19:
						num = ((num2 <= (uint)(24)) ? 10 : 3);
						continue;
					case 22:
						((Cfg.Board.CMercenary)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					case 18:
						if (num2 != (uint)(24))
						{
							goto IL_01f9;
						}
						num = 20;
						continue;
					case 8:
						if (num2 != (uint)80)
						{
							goto IL_01f9;
						}
						num = 14;
						continue;
					case 11:
						((Cfg.Board.CMercenary)(this)).VTypeID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((RepeatedField<int>)(characterSkill_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_characterSkill_codec));
						break;
					case 3:
						num = ((num2 == (uint)32) ? 11 : 7);
						continue;
					case 16:
						((Cfg.Board.CMercenary)(this)).StyleID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						{
							((RepeatedField<Cfg.Board.CPSkillInfo>)(otherPSkill_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Board.CPSkillInfo>)(_repeated_otherPSkill_codec));
							break;
						}
						IL_0283:
						num = 4;
						continue;
						IL_01f9:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
