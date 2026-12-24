namespace Cfg.Dungeonconf
{
	public sealed class CDungeonConf : IMessage<CDungeonConf>, IMessage, IEquatable<CDungeonConf>, IDeepCloneable<CDungeonConf>, IBufferMessage
	{
		private static readonly MessageParser<CDungeonConf> _parser = new MessageParser<CDungeonConf>(() => new CDungeonConf());

		private UnknownFieldSet _unknownFields;

		public const int DungeonIDFieldNumber = 1;

		private int dungeonID_;

		public const int TypeFieldNumber = 2;

		private EDungeonType type_;

		public const int LevelIDFieldNumber = 3;

		private int levelID_;

		public const int EnemyFieldNumber = 4;

		private int enemy_;

		public const int ExplosionFieldNumber = 5;

		private int explosion_;

		public const int IntervalCommentaryFieldNumber = 6;

		private int intervalCommentary_;

		public const int IntervalBubbleFieldNumber = 7;

		private int intervalBubble_;

		public const int FinishTypeFieldNumber = 8;

		private EBattleFinishType finishType_;

		[DebuggerNonUserCode]
		public static MessageParser<CDungeonConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgDungeonconfReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Dungeonconf.CDungeonConf.Descriptor;

		[DebuggerNonUserCode]
		public int DungeonID
		{
			get
			{
				return dungeonID_;
			}
			set
			{
				dungeonID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EDungeonType Type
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
		public int LevelID
		{
			get
			{
				return levelID_;
			}
			set
			{
				levelID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Enemy
		{
			get
			{
				return enemy_;
			}
			set
			{
				enemy_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Explosion
		{
			get
			{
				return explosion_;
			}
			set
			{
				explosion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IntervalCommentary
		{
			get
			{
				return intervalCommentary_;
			}
			set
			{
				intervalCommentary_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IntervalBubble
		{
			get
			{
				return intervalBubble_;
			}
			set
			{
				intervalBubble_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EBattleFinishType FinishType
		{
			get
			{
				return finishType_;
			}
			set
			{
				finishType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CDungeonConf()
		{
		}

		[DebuggerNonUserCode]
		public CDungeonConf(CDungeonConf other)
			: this()
		{
			dungeonID_ = other.dungeonID_;
			type_ = other.type_;
			levelID_ = other.levelID_;
			enemy_ = other.enemy_;
			explosion_ = other.explosion_;
			intervalCommentary_ = other.intervalCommentary_;
			intervalBubble_ = other.intervalBubble_;
			finishType_ = other.finishType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CDungeonConf Clone()
		{
			return new CDungeonConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Dungeonconf.CDungeonConf)(this)).Equals((Cfg.Dungeonconf.CDungeonConf)(other as CDungeonConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CDungeonConf other)
		{
			int num = ((other != null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 19:
					num = ((((Cfg.Dungeonconf.CDungeonConf)(this)).IntervalCommentary != ((Cfg.Dungeonconf.CDungeonConf)(other)).IntervalCommentary) ? 15 : 7);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other != this) ? 5 : 0);
					break;
				case 7:
					num = ((((Cfg.Dungeonconf.CDungeonConf)(this)).IntervalBubble != ((Cfg.Dungeonconf.CDungeonConf)(other)).IntervalBubble) ? 10 : 1);
					break;
				case 11:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 14:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Dungeonconf.CDungeonConf)(this)).Type != ((Cfg.Dungeonconf.CDungeonConf)(other)).Type) ? 16 : 18);
					break;
				case 0:
					return (byte)(1) != 0;
				case 15:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Dungeonconf.CDungeonConf)(this)).Enemy == ((Cfg.Dungeonconf.CDungeonConf)(other)).Enemy) ? 12 : 11);
					break;
				case 5:
					num = ((((Cfg.Dungeonconf.CDungeonConf)(this)).DungeonID == ((Cfg.Dungeonconf.CDungeonConf)(other)).DungeonID) ? 9 : 14);
					break;
				case 1:
					num = ((((Cfg.Dungeonconf.CDungeonConf)(this)).FinishType != ((Cfg.Dungeonconf.CDungeonConf)(other)).FinishType) ? 13 : 3);
					break;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					num = ((((Cfg.Dungeonconf.CDungeonConf)(this)).Explosion != ((Cfg.Dungeonconf.CDungeonConf)(other)).Explosion) ? 6 : 19);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return (byte)(0) != 0;
				case 18:
					num = ((((Cfg.Dungeonconf.CDungeonConf)(this)).LevelID == ((Cfg.Dungeonconf.CDungeonConf)(other)).LevelID) ? 8 : 17);
					break;
				case 16:
					return (byte)(0) != 0;
				case 3:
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
				case 14:
					num2 = ExprUtility.Xor((num2), (((Cfg.Dungeonconf.CDungeonConf)(this)).LevelID.GetHashCode()));
					goto IL_0135;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 ^= ((Cfg.Dungeonconf.CDungeonConf)(this)).Explosion.GetHashCode();
					goto IL_02b5;
				case 8:
					if (((Cfg.Dungeonconf.CDungeonConf)(this)).Type != EDungeonType.Unknown)
					{
						num = 11;
						continue;
					}
					goto IL_0177;
				case 16:
					if (((Cfg.Dungeonconf.CDungeonConf)(this)).FinishType != EBattleFinishType.Normal)
					{
						num = 6;
						continue;
					}
					goto IL_01a7;
				case 9:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 13:
					if (((Cfg.Dungeonconf.CDungeonConf)(this)).LevelID != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0135;
				case 2:
					if (((Cfg.Dungeonconf.CDungeonConf)(this)).Enemy != 0)
					{
						num = 10;
						continue;
					}
					goto IL_02c1;
				case 11:
					num2 ^= ((Cfg.Dungeonconf.CDungeonConf)(this)).Type.GetHashCode();
					goto IL_0177;
				case 17:
					num2 ^= ((Cfg.Dungeonconf.CDungeonConf)(this)).DungeonID.GetHashCode();
					goto IL_021f;
				case 15:
					if (((Cfg.Dungeonconf.CDungeonConf)(this)).IntervalBubble != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0129;
				case 7:
					if (((Cfg.Dungeonconf.CDungeonConf)(this)).Explosion != 0)
					{
						num = 1;
						continue;
					}
					goto IL_02b5;
				case 12:
					if (((Cfg.Dungeonconf.CDungeonConf)(this)).IntervalCommentary != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0270;
				case 10:
					num2 ^= ((Cfg.Dungeonconf.CDungeonConf)(this)).Enemy.GetHashCode();
					goto IL_02c1;
				case 4:
					num2 ^= ((Cfg.Dungeonconf.CDungeonConf)(this)).IntervalBubble.GetHashCode();
					goto IL_0129;
				default:
					num2 = 1;
					if (((Cfg.Dungeonconf.CDungeonConf)(this)).DungeonID != 0)
					{
						num = 17;
						continue;
					}
					goto IL_021f;
				case 6:
					num2 ^= ((Cfg.Dungeonconf.CDungeonConf)(this)).FinishType.GetHashCode();
					goto IL_01a7;
				case 0:
					{
						num2 ^= ((Cfg.Dungeonconf.CDungeonConf)(this)).IntervalCommentary.GetHashCode();
						goto IL_0270;
					}
					IL_01a7:
					num = 9;
					continue;
					IL_0270:
					num = 15;
					continue;
					IL_0135:
					num = 2;
					continue;
					IL_0177:
					num = 13;
					continue;
					IL_0129:
					num = 16;
					continue;
					IL_021f:
					num = 8;
					continue;
					IL_02c1:
					num = 7;
					continue;
					IL_02b5:
					num = 12;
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
						goto __obf_state_899_default;
			__obf_state_899_11:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_899_4:
				if (((Cfg.Dungeonconf.CDungeonConf)(this)).LevelID != 0)
				{
					goto __obf_state_899_9;
				}
				goto IL_0281;
			__obf_state_899_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Dungeonconf.CDungeonConf)(this)).Explosion));
				goto IL_0314;
			__obf_state_899_14:
				if (((Cfg.Dungeonconf.CDungeonConf)(this)).Enemy != 0)
				{
					goto __obf_state_899_17;
				}
				goto IL_0150;
			__obf_state_899_15:
				if (((Cfg.Dungeonconf.CDungeonConf)(this)).IntervalBubble != 0)
				{
					goto __obf_state_899_10;
				}
				goto IL_006f;
			__obf_state_899_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Dungeonconf.CDungeonConf)(this)).DungeonID));
				goto IL_0276;
			__obf_state_899_6:
				if (_unknownFields != null)
				{
					goto __obf_state_899_11;
				}
				return;
			__obf_state_899_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Dungeonconf.CDungeonConf)(this)).Type));
				goto IL_0203;
			__obf_state_899_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Dungeonconf.CDungeonConf)(this)).LevelID));
				goto IL_0281;
			__obf_state_899_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Dungeonconf.CDungeonConf)(this)).IntervalCommentary));
				goto IL_0259;
			__obf_state_899_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Dungeonconf.CDungeonConf)(this)).FinishType));
				goto IL_00cf;
			__obf_state_899_13:
				if (((Cfg.Dungeonconf.CDungeonConf)(this)).Explosion != 0)
				{
					goto __obf_state_899_5;
				}
				goto IL_0314;
			__obf_state_899_default:
				if (((Cfg.Dungeonconf.CDungeonConf)(this)).DungeonID != 0)
				{
					goto __obf_state_899_12;
				}
				goto IL_0276;
			__obf_state_899_1:
				if (((Cfg.Dungeonconf.CDungeonConf)(this)).FinishType != EBattleFinishType.Normal)
				{
					goto __obf_state_899_16;
				}
				goto IL_00cf;
			__obf_state_899_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Dungeonconf.CDungeonConf)(this)).IntervalBubble));
				goto IL_006f;
			__obf_state_899_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Dungeonconf.CDungeonConf)(this)).Enemy));
				goto IL_0150;
			__obf_state_899_3:
				if (((Cfg.Dungeonconf.CDungeonConf)(this)).IntervalCommentary != 0)
				{
					goto __obf_state_899_0;
				}
				goto IL_0259;
			__obf_state_899_7:
				{
					if (((Cfg.Dungeonconf.CDungeonConf)(this)).Type != EDungeonType.Unknown)
					{
						goto __obf_state_899_2;
					}
					goto IL_0203;
				}
			IL_0281:
				goto __obf_state_899_14;
			IL_0150:
				goto __obf_state_899_13;
			IL_0314:
				goto __obf_state_899_3;
			IL_00cf:
				goto __obf_state_899_6;
			IL_0259:
				goto __obf_state_899_15;
			IL_0203:
				goto __obf_state_899_4;
			IL_0276:
				goto __obf_state_899_7;
			IL_006f:
				goto __obf_state_899_1;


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
				case 7:
					if (((Cfg.Dungeonconf.CDungeonConf)(this)).IntervalCommentary != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0294;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Dungeonconf.CDungeonConf)(this)).FinishType));
					goto IL_01d6;
				case 6:
					if (((Cfg.Dungeonconf.CDungeonConf)(this)).LevelID != 0)
					{
						num = 17;
						continue;
					}
					goto IL_00cc;
				case 13:
					if (((Cfg.Dungeonconf.CDungeonConf)(this)).Enemy != 0)
					{
						num = 16;
						continue;
					}
					goto IL_00f2;
				case 11:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 8:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Dungeonconf.CDungeonConf)(this)).Type))));
					goto IL_01cb;
				case 14:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Dungeonconf.CDungeonConf)(this)).DungeonID))));
					goto IL_013a;
				case 17:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Dungeonconf.CDungeonConf)(this)).LevelID));
					goto IL_00cc;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					if (((Cfg.Dungeonconf.CDungeonConf)(this)).FinishType != EBattleFinishType.Normal)
					{
						num = 5;
						continue;
					}
					goto IL_01d6;
				case 16:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Dungeonconf.CDungeonConf)(this)).Enemy))));
					goto IL_00f2;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Dungeonconf.CDungeonConf)(this)).IntervalBubble));
					goto IL_0349;
				case 2:
					if (((Cfg.Dungeonconf.CDungeonConf)(this)).Type != EDungeonType.Unknown)
					{
						num = 8;
						continue;
					}
					goto IL_01cb;
				case 15:
					if (((Cfg.Dungeonconf.CDungeonConf)(this)).Explosion != 0)
					{
						num = 3;
						continue;
					}
					goto IL_029f;
				default:
					num2 = 0;
					if (((Cfg.Dungeonconf.CDungeonConf)(this)).DungeonID != 0)
					{
						num = 14;
						continue;
					}
					goto IL_013a;
				case 10:
					if (((Cfg.Dungeonconf.CDungeonConf)(this)).IntervalBubble != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0349;
				case 9:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Dungeonconf.CDungeonConf)(this)).IntervalCommentary))));
					goto IL_0294;
				case 3:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Dungeonconf.CDungeonConf)(this)).Explosion))));
						goto IL_029f;
					}
					IL_00f2:
					num = 15;
					continue;
					IL_0294:
					num = 10;
					continue;
					IL_029f:
					num = 7;
					continue;
					IL_00cc:
					num = 13;
					continue;
					IL_0349:
					num = 1;
					continue;
					IL_013a:
					num = 2;
					continue;
					IL_01cb:
					num = 6;
					continue;
					IL_01d6:
					num = 11;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CDungeonConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_900_default;
			__obf_state_900_8:
				((Cfg.Dungeonconf.CDungeonConf)(this)).Type = (Cfg.Dungeonconf.EDungeonType)((int)((Cfg.Dungeonconf.CDungeonConf)(other)).Type);
				goto IL_0251;
			__obf_state_900_1:
				((Cfg.Dungeonconf.CDungeonConf)(this)).IntervalCommentary = (((Cfg.Dungeonconf.CDungeonConf)(other)).IntervalCommentary);
				goto IL_0194;
			__obf_state_900_10:
				if (((Cfg.Dungeonconf.CDungeonConf)(other)).IntervalCommentary != 0)
				{
					goto __obf_state_900_1;
				}
				goto IL_0194;
			__obf_state_900_14:
				((Cfg.Dungeonconf.CDungeonConf)(this)).Enemy = (((Cfg.Dungeonconf.CDungeonConf)(other)).Enemy);
				goto IL_00b8;
			__obf_state_900_0:
				((Cfg.Dungeonconf.CDungeonConf)(this)).IntervalBubble = (((Cfg.Dungeonconf.CDungeonConf)(other)).IntervalBubble);
				goto IL_019f;
			__obf_state_900_7:
				if (((Cfg.Dungeonconf.CDungeonConf)(other)).FinishType != EBattleFinishType.Normal)
				{
					goto __obf_state_900_12;
				}
				goto IL_010c;
			__obf_state_900_6:
				if (((Cfg.Dungeonconf.CDungeonConf)(other)).LevelID != 0)
				{
					goto __obf_state_900_2;
				}
				goto IL_01bc;
			__obf_state_900_2:
				((Cfg.Dungeonconf.CDungeonConf)(this)).LevelID = (((Cfg.Dungeonconf.CDungeonConf)(other)).LevelID);
				goto IL_01bc;
			__obf_state_900_13:
				if (((Cfg.Dungeonconf.CDungeonConf)(other)).IntervalBubble != 0)
				{
					goto __obf_state_900_0;
				}
				goto IL_019f;
			__obf_state_900_12:
				((Cfg.Dungeonconf.CDungeonConf)(this)).FinishType = (Cfg.Dungeonconf.EBattleFinishType)((int)((Cfg.Dungeonconf.CDungeonConf)(other)).FinishType);
				goto IL_010c;
			__obf_state_900_3:
				if (((Cfg.Dungeonconf.CDungeonConf)(other)).Explosion != 0)
				{
					goto __obf_state_900_15;
				}
				goto IL_0223;
			__obf_state_900_4:
				if (((Cfg.Dungeonconf.CDungeonConf)(other)).Enemy != 0)
				{
					goto __obf_state_900_14;
				}
				goto IL_00b8;
			__obf_state_900_5:
				if (((Cfg.Dungeonconf.CDungeonConf)(other)).Type != EDungeonType.Unknown)
				{
					goto __obf_state_900_8;
				}
				goto IL_0251;
			__obf_state_900_default:
				if (((Cfg.Dungeonconf.CDungeonConf)(other)).DungeonID != 0)
				{
					goto __obf_state_900_9;
				}
				goto IL_0075;
			__obf_state_900_9:
				((Cfg.Dungeonconf.CDungeonConf)(this)).DungeonID = (((Cfg.Dungeonconf.CDungeonConf)(other)).DungeonID);
				goto IL_0075;
			__obf_state_900_15:
				((Cfg.Dungeonconf.CDungeonConf)(this)).Explosion = (((Cfg.Dungeonconf.CDungeonConf)(other)).Explosion);
				goto IL_0223;
			__obf_state_900_16:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0075:
				goto __obf_state_900_5;
			IL_00b8:
				goto __obf_state_900_3;
			IL_0251:
				goto __obf_state_900_6;
			IL_0223:
				goto __obf_state_900_10;
			IL_0194:
				goto __obf_state_900_13;
			IL_01bc:
				goto __obf_state_900_4;
			IL_010c:
				goto __obf_state_900_16;
			IL_019f:
				goto __obf_state_900_7;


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
					case 10:
						((Cfg.Dungeonconf.CDungeonConf)(this)).Explosion = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 18:
						if (num2 == (uint)32)
						{
							num = 19;
							continue;
						}
						goto IL_01c3;
					case 14:
						if (num2 != (uint)64)
						{
							goto IL_01c3;
						}
						num = 2;
						continue;
					case 12:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 9:
						num = ((num2 != (uint)56) ? 14 : 13);
						continue;
					case 17:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 5 : 18);
						continue;
					case 6:
						num = ((num2 != (uint)(40)) ? 7 : 10);
						continue;
					case 4:
						((Cfg.Dungeonconf.CDungeonConf)(this)).Type = (Cfg.Dungeonconf.EDungeonType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						((Cfg.Dungeonconf.CDungeonConf)(this)).FinishType = (Cfg.Dungeonconf.EBattleFinishType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						((Cfg.Dungeonconf.CDungeonConf)(this)).LevelID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						num = ((num2 == (uint)8) ? 3 : 0);
						continue;
					case 20:
						num = ((num2 <= (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 6 : 9);
						continue;
					case 7:
						if (num2 != (uint)ExprUtility.Xor((2107430259), (2107430211)))
						{
							goto IL_01c3;
						}
						num = 8;
						continue;
					case 3:
						((Cfg.Dungeonconf.CDungeonConf)(this)).DungeonID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						((Cfg.Dungeonconf.CDungeonConf)(this)).Enemy = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						((Cfg.Dungeonconf.CDungeonConf)(this)).IntervalCommentary = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)32) ? 20 : 15);
						continue;
					case 13:
						((Cfg.Dungeonconf.CDungeonConf)(this)).IntervalBubble = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						num = ((num2 > (uint)16) ? 17 : 16);
						continue;
					case 0:
						{
							if (num2 == (uint)16)
							{
								num = 4;
								continue;
							}
							goto IL_01c3;
						}
						IL_01c3:
						num = 11;
						continue;
					}
					break;
				}
			}
		}
	}
}
