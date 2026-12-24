namespace Cfg.Skill
{
	public sealed class CDamageDefine : IMessage<CDamageDefine>, IMessage, IEquatable<CDamageDefine>, IDeepCloneable<CDamageDefine>, IBufferMessage
	{
		private static readonly MessageParser<CDamageDefine> _parser = new MessageParser<CDamageDefine>(() => new CDamageDefine());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int StyleFieldNumber = 2;

		private int style_;

		public const int CharacterFieldNumber = 3;

		private int character_;

		public const int PPCostFieldNumber = 5;

		private long pPCost_;

		public const int DamageFieldNumber = 6;

		private long damage_;

		public const int ManaAddFieldNumber = 7;

		private long manaAdd_;

		public const int DmgCntFieldNumber = 8;

		private int dmgCnt_;

		public const int PerformTypeFieldNumber = 9;

		private global::Cfg.Perform.EPerformType performType_;

		[DebuggerNonUserCode]
		public static MessageParser<CDamageDefine> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSkillReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Skill.CDamageDefine.Descriptor;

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
		public int Style
		{
			get
			{
				return style_;
			}
			set
			{
				style_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Character
		{
			get
			{
				return character_;
			}
			set
			{
				character_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long PPCost
		{
			get
			{
				return pPCost_;
			}
			set
			{
				pPCost_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long Damage
		{
			get
			{
				return damage_;
			}
			set
			{
				damage_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long ManaAdd
		{
			get
			{
				return manaAdd_;
			}
			set
			{
				manaAdd_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DmgCnt
		{
			get
			{
				return dmgCnt_;
			}
			set
			{
				dmgCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Perform.EPerformType PerformType
		{
			get
			{
				return performType_;
			}
			set
			{
				performType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CDamageDefine()
		{
		}

		[DebuggerNonUserCode]
		public CDamageDefine(CDamageDefine other)
			: this()
		{
			id_ = other.id_;
			style_ = other.style_;
			character_ = other.character_;
			pPCost_ = other.pPCost_;
			damage_ = other.damage_;
			manaAdd_ = other.manaAdd_;
			dmgCnt_ = other.dmgCnt_;
			performType_ = other.performType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CDamageDefine Clone()
		{
			return new CDamageDefine(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Skill.CDamageDefine)(this)).Equals((Cfg.Skill.CDamageDefine)(other as CDamageDefine));
		}

		[DebuggerNonUserCode]
		public bool Equals(CDamageDefine other)
		{
			int num = ((other != null) ? 12 : 16);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Skill.CDamageDefine)(this)).PerformType == ((Cfg.Skill.CDamageDefine)(other)).PerformType) ? 10 : 7);
					break;
				case 1:
					num = ((((Cfg.Skill.CDamageDefine)(this)).Id == ((Cfg.Skill.CDamageDefine)(other)).Id) ? 19 : 0);
					break;
				case 4:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Skill.CDamageDefine)(this)).DmgCnt == ((Cfg.Skill.CDamageDefine)(other)).DmgCnt) ? 6 : 18);
					break;
				case 8:
					num = ((((Cfg.Skill.CDamageDefine)(this)).Damage != ((Cfg.Skill.CDamageDefine)(other)).Damage) ? 4 : 14);
					break;
				case 9:
					num = ((((Cfg.Skill.CDamageDefine)(this)).PPCost == ((Cfg.Skill.CDamageDefine)(other)).PPCost) ? 8 : 11);
					break;
				case 5:
					return (byte)(0) != 0;
				case 19:
					num = ((((Cfg.Skill.CDamageDefine)(this)).Style == ((Cfg.Skill.CDamageDefine)(other)).Style) ? 13 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					num = ((((Cfg.Skill.CDamageDefine)(this)).Character == ((Cfg.Skill.CDamageDefine)(other)).Character) ? 9 : 17);
					break;
				case 15:
					return (byte)(1) != 0;
				case 14:
					num = ((((Cfg.Skill.CDamageDefine)(this)).ManaAdd != ((Cfg.Skill.CDamageDefine)(other)).ManaAdd) ? 3 : 2);
					break;
				case 18:
					return (byte)(0) != 0;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 12:
					num = ((other == this) ? 15 : 1);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 17;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((Cfg.Skill.CDamageDefine)(this)).Style != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00e2;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Skill.CDamageDefine)(this)).Damage.GetHashCode()));
					goto IL_0139;
				case 14:
					num2 ^= ((Cfg.Skill.CDamageDefine)(this)).Character.GetHashCode();
					goto IL_006d;
				case 5:
					if (((Cfg.Skill.CDamageDefine)(this)).Character != 0)
					{
						num = 14;
						continue;
					}
					goto IL_006d;
				case 12:
					if (((Cfg.Skill.CDamageDefine)(this)).PPCost != 0L)
					{
						num = 0;
						continue;
					}
					goto IL_0200;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Skill.CDamageDefine)(this)).Id != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0287;
				case 9:
					num2 ^= ((Cfg.Skill.CDamageDefine)(this)).ManaAdd.GetHashCode();
					goto IL_026f;
				case 4:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 16:
					if (((Cfg.Skill.CDamageDefine)(this)).ManaAdd != 0L)
					{
						num = 9;
						continue;
					}
					goto IL_026f;
				case 7:
					num2 ^= ((Cfg.Skill.CDamageDefine)(this)).Id.GetHashCode();
					goto IL_0287;
				case 10:
					num2 ^= ((Cfg.Skill.CDamageDefine)(this)).DmgCnt.GetHashCode();
					goto IL_0151;
				case 6:
					if (((Cfg.Skill.CDamageDefine)(this)).Damage != 0L)
					{
						num = 2;
						continue;
					}
					goto IL_0139;
				case 13:
					if (((Cfg.Skill.CDamageDefine)(this)).PerformType != global::Cfg.Perform.EPerformType.Nan)
					{
						num = 15;
						continue;
					}
					goto IL_01a9;
				case 3:
					num2 ^= ((Cfg.Skill.CDamageDefine)(this)).Style.GetHashCode();
					goto IL_00e2;
				case 8:
					if (((Cfg.Skill.CDamageDefine)(this)).DmgCnt != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0151;
				case 0:
					num2 ^= ((Cfg.Skill.CDamageDefine)(this)).PPCost.GetHashCode();
					goto IL_0200;
				case 15:
					num2 = ExprUtility.Xor((num2), (((Cfg.Skill.CDamageDefine)(this)).PerformType.GetHashCode()));
					goto IL_01a9;
				case 11:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_00e2:
					num = 5;
					continue;
					IL_01a9:
					num = 4;
					continue;
					IL_0151:
					num = 13;
					continue;
					IL_006d:
					num = 12;
					continue;
					IL_026f:
					num = 8;
					continue;
					IL_0139:
					num = 16;
					continue;
					IL_0287:
					num = 1;
					continue;
					IL_0200:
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
						goto __obf_state_447_default;
			__obf_state_447_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_447_default:
				if (((Cfg.Skill.CDamageDefine)(this)).Id != 0)
				{
					goto __obf_state_447_7;
				}
				goto IL_0140;
			__obf_state_447_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)57)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteSFixed64((((Cfg.Skill.CDamageDefine)(this)).ManaAdd));
				goto IL_026c;
			__obf_state_447_1:
				if (((Cfg.Skill.CDamageDefine)(this)).PerformType != global::Cfg.Perform.EPerformType.Nan)
				{
					goto __obf_state_447_15;
				}
				goto IL_009c;
			__obf_state_447_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(49))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteSFixed64((((Cfg.Skill.CDamageDefine)(this)).Damage));
				goto IL_022f;
			__obf_state_447_11:
				if (((Cfg.Skill.CDamageDefine)(this)).Character != 0)
				{
					goto __obf_state_447_10;
				}
				goto IL_02e9;
			__obf_state_447_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Skill.CDamageDefine)(this)).Style));
				goto IL_00d2;
			__obf_state_447_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Skill.CDamageDefine)(this)).DmgCnt));
				goto IL_00ef;
			__obf_state_447_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Skill.CDamageDefine)(this)).Id));
				goto IL_0140;
			__obf_state_447_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((589979090), (-589979049)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteSFixed64((((Cfg.Skill.CDamageDefine)(this)).PPCost));
				goto IL_01ed;
			__obf_state_447_17:
				if (((Cfg.Skill.CDamageDefine)(this)).ManaAdd != 0L)
				{
					goto __obf_state_447_9;
				}
				goto IL_026c;
			__obf_state_447_6:
				if (((Cfg.Skill.CDamageDefine)(this)).Style != 0)
				{
					goto __obf_state_447_4;
				}
				goto IL_00d2;
			__obf_state_447_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Skill.CDamageDefine)(this)).PerformType));
				goto IL_009c;
			__obf_state_447_5:
				if (((Cfg.Skill.CDamageDefine)(this)).Damage != 0L)
				{
					goto __obf_state_447_8;
				}
				goto IL_022f;
			__obf_state_447_16:
				if (((Cfg.Skill.CDamageDefine)(this)).PPCost != 0L)
				{
					goto __obf_state_447_13;
				}
				goto IL_01ed;
			__obf_state_447_14:
				if (_unknownFields != null)
				{
					goto __obf_state_447_3;
				}
				return;
			__obf_state_447_0:
				if (((Cfg.Skill.CDamageDefine)(this)).DmgCnt != 0)
				{
					goto __obf_state_447_12;
				}
				goto IL_00ef;
			__obf_state_447_10:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Skill.CDamageDefine)(this)).Character));
					goto IL_02e9;
				}
			IL_0140:
				goto __obf_state_447_6;
			IL_009c:
				goto __obf_state_447_14;
			IL_026c:
				goto __obf_state_447_0;
			IL_01ed:
				goto __obf_state_447_5;
			IL_00ef:
				goto __obf_state_447_1;
			IL_00d2:
				goto __obf_state_447_11;
			IL_02e9:
				goto __obf_state_447_16;
			IL_022f:
				goto __obf_state_447_17;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((Cfg.Skill.CDamageDefine)(this)).PPCost != 0L)
					{
						num = 13;
						continue;
					}
					goto IL_015f;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Skill.CDamageDefine)(this)).Style));
					goto IL_0214;
				case 5:
					if (((Cfg.Skill.CDamageDefine)(this)).DmgCnt != 0)
					{
						num = 16;
						continue;
					}
					goto IL_0235;
				default:
					num2 = 0;
					if (((Cfg.Skill.CDamageDefine)(this)).Id != 0)
					{
						num = 8;
						continue;
					}
					goto IL_01f6;
				case 17:
					if (((Cfg.Skill.CDamageDefine)(this)).ManaAdd != 0L)
					{
						num = 15;
						continue;
					}
					goto IL_02a5;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Skill.CDamageDefine)(this)).PerformType));
					goto IL_013c;
				case 6:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 15:
					num2 += 9;
					goto IL_02a5;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Skill.CDamageDefine)(this)).Character))));
					goto IL_022a;
				case 13:
					num2 += 9;
					goto IL_015f;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Skill.CDamageDefine)(this)).Id));
					goto IL_01f6;
				case 12:
					num2 = ExprUtility.Add((num2), (9));
					goto IL_0284;
				case 14:
					if (((Cfg.Skill.CDamageDefine)(this)).PerformType != global::Cfg.Perform.EPerformType.Nan)
					{
						num = 0;
						continue;
					}
					goto IL_013c;
				case 2:
					if (((Cfg.Skill.CDamageDefine)(this)).Damage != 0L)
					{
						num = 12;
						continue;
					}
					goto IL_0284;
				case 11:
					if (((Cfg.Skill.CDamageDefine)(this)).Character != 0)
					{
						num = 7;
						continue;
					}
					goto IL_022a;
				case 9:
					if (((Cfg.Skill.CDamageDefine)(this)).Style != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0214;
				case 4:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 16:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Skill.CDamageDefine)(this)).DmgCnt))));
						goto IL_0235;
					}
					IL_01f6:
					num = 9;
					continue;
					IL_015f:
					num = 2;
					continue;
					IL_0235:
					num = 14;
					continue;
					IL_0284:
					num = 17;
					continue;
					IL_022a:
					num = 3;
					continue;
					IL_013c:
					num = 4;
					continue;
					IL_0214:
					num = 11;
					continue;
					IL_02a5:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CDamageDefine other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_448_default;
			__obf_state_448_4:
				((Cfg.Skill.CDamageDefine)(this)).PerformType = (Cfg.Perform.EPerformType)((int)((Cfg.Skill.CDamageDefine)(other)).PerformType);
				goto IL_00aa;
			__obf_state_448_6:
				if (((Cfg.Skill.CDamageDefine)(other)).PerformType != global::Cfg.Perform.EPerformType.Nan)
				{
					goto __obf_state_448_4;
				}
				goto IL_00aa;
			__obf_state_448_14:
				if (((Cfg.Skill.CDamageDefine)(other)).Style != 0)
				{
					goto __obf_state_448_9;
				}
				goto IL_01ff;
			__obf_state_448_8:
				((Cfg.Skill.CDamageDefine)(this)).ManaAdd = (((Cfg.Skill.CDamageDefine)(other)).ManaAdd);
				goto IL_00f8;
			__obf_state_448_16:
				((Cfg.Skill.CDamageDefine)(this)).Character = (((Cfg.Skill.CDamageDefine)(other)).Character);
				goto IL_018f;
			__obf_state_448_9:
				((Cfg.Skill.CDamageDefine)(this)).Style = (((Cfg.Skill.CDamageDefine)(other)).Style);
				goto IL_01ff;
			__obf_state_448_2:
				if (((Cfg.Skill.CDamageDefine)(other)).Damage != 0L)
				{
					goto __obf_state_448_10;
				}
				goto IL_00ca;
			__obf_state_448_0:
				((Cfg.Skill.CDamageDefine)(this)).Id = (((Cfg.Skill.CDamageDefine)(other)).Id);
				goto IL_0247;
			__obf_state_448_default:
				if (((Cfg.Skill.CDamageDefine)(other)).Id != 0)
				{
					goto __obf_state_448_0;
				}
				goto IL_0247;
			__obf_state_448_3:
				((Cfg.Skill.CDamageDefine)(this)).PPCost = (((Cfg.Skill.CDamageDefine)(other)).PPCost);
				goto IL_0272;
			__obf_state_448_13:
				if (((Cfg.Skill.CDamageDefine)(other)).Character != 0)
				{
					goto __obf_state_448_16;
				}
				goto IL_018f;
			__obf_state_448_12:
				((Cfg.Skill.CDamageDefine)(this)).DmgCnt = (((Cfg.Skill.CDamageDefine)(other)).DmgCnt);
				goto IL_0164;
			__obf_state_448_1:
				if (((Cfg.Skill.CDamageDefine)(other)).DmgCnt != 0)
				{
					goto __obf_state_448_12;
				}
				goto IL_0164;
			__obf_state_448_10:
				((Cfg.Skill.CDamageDefine)(this)).Damage = (((Cfg.Skill.CDamageDefine)(other)).Damage);
				goto IL_00ca;
			__obf_state_448_5:
				if (((Cfg.Skill.CDamageDefine)(other)).PPCost != 0L)
				{
					goto __obf_state_448_3;
				}
				goto IL_0272;
			__obf_state_448_7:
				if (((Cfg.Skill.CDamageDefine)(other)).ManaAdd != 0L)
				{
					goto __obf_state_448_8;
				}
				goto IL_00f8;
			__obf_state_448_15:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00f8:
				goto __obf_state_448_1;
			IL_0164:
				goto __obf_state_448_6;
			IL_01ff:
				goto __obf_state_448_13;
			IL_0272:
				goto __obf_state_448_2;
			IL_0247:
				goto __obf_state_448_14;
			IL_00aa:
				goto __obf_state_448_15;
			IL_00ca:
				goto __obf_state_448_7;
			IL_018f:
				goto __obf_state_448_5;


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
					case 16:
						if (num2 != (uint)ExprUtility.Add((589979090), (-589979049)))
						{
							goto IL_0214;
						}
						num = 5;
						continue;
					case 2:
						((Cfg.Skill.CDamageDefine)(this)).PerformType = (Cfg.Perform.EPerformType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 10:
						((Cfg.Skill.CDamageDefine)(this)).Style = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						num = ((num2 == (uint)8) ? 6 : 3);
						continue;
					case 6:
						((Cfg.Skill.CDamageDefine)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						((Cfg.Skill.CDamageDefine)(this)).ManaAdd = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadSFixed64());
						break;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 13:
						num = ((num2 == (uint)(24)) ? 8 : 16);
						continue;
					case 15:
						if (num2 == (uint)57)
						{
							num = 14;
							continue;
						}
						goto IL_0214;
					case 18:
						num = ((num2 == (uint)64) ? 19 : 1);
						continue;
					case 11:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 17:
						num = ((num2 != (uint)ExprUtility.Multiply((1701099547), (-457783901))) ? 15 : 7);
						continue;
					default:
						num = ((num2 > (uint)ExprUtility.Add((589979090), (-589979049))) ? 4 : 12);
						continue;
					case 12:
						num = ((num2 <= (uint)16) ? 20 : 13);
						continue;
					case 7:
						((Cfg.Skill.CDamageDefine)(this)).Damage = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadSFixed64());
						break;
					case 19:
						((Cfg.Skill.CDamageDefine)(this)).DmgCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if (num2 == (uint)16)
						{
							num = 10;
							continue;
						}
						goto IL_0214;
					case 5:
						((Cfg.Skill.CDamageDefine)(this)).PPCost = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadSFixed64());
						break;
					case 4:
						num = ((num2 > (uint)57) ? 18 : 17);
						continue;
					case 8:
						((Cfg.Skill.CDamageDefine)(this)).Character = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						{
							if (num2 == (uint)72)
							{
								num = 2;
								continue;
							}
							goto IL_0214;
						}
						IL_0214:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
