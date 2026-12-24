namespace Cfg.IpCharacter
{
	public sealed class UpgradeIPCharacterAttr : IMessage<UpgradeIPCharacterAttr>, IMessage, IEquatable<UpgradeIPCharacterAttr>, IDeepCloneable<UpgradeIPCharacterAttr>, IBufferMessage
	{
		private static readonly MessageParser<UpgradeIPCharacterAttr> _parser = new MessageParser<UpgradeIPCharacterAttr>(() => new UpgradeIPCharacterAttr());

		private UnknownFieldSet _unknownFields;

		public const int LevelFieldNumber = 1;

		private int level_;

		public const int BasicWillPowerFieldNumber = 2;

		private int basicWillPower_;

		public const int BasicLogicFieldNumber = 3;

		private int basicLogic_;

		public const int BasicPerceptionFieldNumber = 4;

		private int basicPerception_;

		public const int BasicSingLevelFieldNumber = 5;

		private int basicSingLevel_;

		public const int BasicDanceLevelFieldNumber = 6;

		private int basicDanceLevel_;

		public const int BasicGameLevelFieldNumber = 7;

		private int basicGameLevel_;

		public const int BasicTalkLevelFieldNumber = 8;

		private int basicTalkLevel_;

		public const int LeaderStatusFieldNumber = 9;

		private int leaderStatus_;

		public const int InitStatusFieldNumber = 10;

		private int initStatus_;

		[DebuggerNonUserCode]
		public static MessageParser<UpgradeIPCharacterAttr> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[0x663CB294 ^ 1715253903];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.UpgradeIPCharacterAttr.Descriptor;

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
		public int BasicWillPower
		{
			get
			{
				return basicWillPower_;
			}
			set
			{
				basicWillPower_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BasicLogic
		{
			get
			{
				return basicLogic_;
			}
			set
			{
				basicLogic_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BasicPerception
		{
			get
			{
				return basicPerception_;
			}
			set
			{
				basicPerception_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BasicSingLevel
		{
			get
			{
				return basicSingLevel_;
			}
			set
			{
				basicSingLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BasicDanceLevel
		{
			get
			{
				return basicDanceLevel_;
			}
			set
			{
				basicDanceLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BasicGameLevel
		{
			get
			{
				return basicGameLevel_;
			}
			set
			{
				basicGameLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BasicTalkLevel
		{
			get
			{
				return basicTalkLevel_;
			}
			set
			{
				basicTalkLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LeaderStatus
		{
			get
			{
				return leaderStatus_;
			}
			set
			{
				leaderStatus_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InitStatus
		{
			get
			{
				return initStatus_;
			}
			set
			{
				initStatus_ = value;
			}
		}

		[DebuggerNonUserCode]
		public UpgradeIPCharacterAttr()
		{
		}

		[DebuggerNonUserCode]
		public UpgradeIPCharacterAttr(UpgradeIPCharacterAttr other)
			: this()
		{
			level_ = other.level_;
			basicWillPower_ = other.basicWillPower_;
			basicLogic_ = other.basicLogic_;
			basicPerception_ = other.basicPerception_;
			basicSingLevel_ = other.basicSingLevel_;
			basicDanceLevel_ = other.basicDanceLevel_;
			basicGameLevel_ = other.basicGameLevel_;
			basicTalkLevel_ = other.basicTalkLevel_;
			leaderStatus_ = other.leaderStatus_;
			initStatus_ = other.initStatus_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public UpgradeIPCharacterAttr Clone()
		{
			return new UpgradeIPCharacterAttr(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).Equals((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other as UpgradeIPCharacterAttr));
		}

		[DebuggerNonUserCode]
		public bool Equals(UpgradeIPCharacterAttr other)
		{
			int num = ((other == null) ? 19 : 17);
			while (true)
			{
				switch (num)
				{
				case 16:
					num = ((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicSingLevel == ((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).BasicSingLevel) ? 4 : 18);
					break;
				case 6:
					return (byte)(0) != 0;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).Level != ((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).Level) ? 3 : 5);
					break;
				case 3:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicDanceLevel != ((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).BasicDanceLevel) ? 10 : 11);
					break;
				case 2:
					num = ((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicTalkLevel == ((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).BasicTalkLevel) ? 13 : 15);
					break;
				case 18:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 23:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 12:
					return (byte)(1) != 0;
				case 22:
					return (byte)(0) != 0;
				case 17:
					num = ((other != this) ? 0 : 12);
					break;
				case 9:
					num = ((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).InitStatus != ((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).InitStatus) ? 8 : 1);
					break;
				case 5:
					num = ((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicWillPower != ((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).BasicWillPower) ? 23 : 20);
					break;
				case 20:
					num = ((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicLogic != ((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).BasicLogic) ? 14 : 21);
					break;
				case 21:
					num = ((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicPerception != ((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).BasicPerception) ? 6 : 16);
					break;
				case 13:
					num = ((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).LeaderStatus != ((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).LeaderStatus) ? 22 : 9);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 11:
					num = ((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicGameLevel != ((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).BasicGameLevel) ? 7 : 2);
					break;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 15;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicLogic != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0205;
				default:
					num2 = 1;
					if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).Level != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0186;
				case 19:
					if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).InitStatus != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0351;
				case 8:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 4:
					num2 ^= ((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicWillPower.GetHashCode();
					goto IL_033b;
				case 6:
					if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicWillPower != 0)
					{
						num = 4;
						continue;
					}
					goto IL_033b;
				case 20:
					num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicDanceLevel.GetHashCode()));
					goto IL_02e4;
				case 2:
					if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicPerception != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0246;
				case 10:
					num2 ^= ((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicLogic.GetHashCode();
					goto IL_0205;
				case 0:
					if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).LeaderStatus != 0)
					{
						num = 9;
						continue;
					}
					goto IL_02a7;
				case 12:
					num2 ^= ((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicGameLevel.GetHashCode();
					goto IL_00b7;
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).LeaderStatus.GetHashCode()));
					goto IL_02a7;
				case 18:
					if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicGameLevel != 0)
					{
						num = 12;
						continue;
					}
					goto IL_00b7;
				case 13:
					num2 ^= ((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicPerception.GetHashCode();
					goto IL_0246;
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicDanceLevel != 0)
					{
						num = 20;
						continue;
					}
					goto IL_02e4;
				case 5:
					num2 ^= ((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).InitStatus.GetHashCode();
					goto IL_0351;
				case 21:
					num2 ^= ((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicSingLevel.GetHashCode();
					goto IL_0346;
				case 14:
					if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicTalkLevel != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0083;
				case 16:
					if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicSingLevel != 0)
					{
						num = 21;
						continue;
					}
					goto IL_0346;
				case 17:
					num2 ^= ((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).Level.GetHashCode();
					goto IL_0186;
				case 3:
					{
						num2 ^= ((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicTalkLevel.GetHashCode();
						goto IL_0083;
					}
					IL_0186:
					num = 6;
					continue;
					IL_0083:
					num = 0;
					continue;
					IL_0346:
					num = 1;
					continue;
					IL_00b7:
					num = 14;
					continue;
					IL_0351:
					num = 8;
					continue;
					IL_02a7:
					num = 19;
					continue;
					IL_0246:
					num = 16;
					continue;
					IL_02e4:
					num = 18;
					continue;
					IL_0205:
					num = 2;
					continue;
					IL_033b:
					num = 11;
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
						goto __obf_state_854_default;
			__obf_state_854_20:
				if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).LeaderStatus != 0)
				{
					goto __obf_state_854_0;
				}
				goto IL_037c;
			__obf_state_854_15:
				if (_unknownFields != null)
				{
					goto __obf_state_854_21;
				}
				return;
			__obf_state_854_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicSingLevel));
				goto IL_02a0;
			__obf_state_854_8:
				if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).InitStatus != 0)
				{
					goto __obf_state_854_2;
				}
				goto IL_03a7;
			__obf_state_854_3:
				if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicLogic != 0)
				{
					goto __obf_state_854_5;
				}
				goto IL_0254;
			__obf_state_854_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicWillPower));
				goto IL_01de;
			__obf_state_854_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicTalkLevel));
				goto IL_03f7;
			__obf_state_854_7:
				if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicSingLevel != 0)
				{
					goto __obf_state_854_13;
				}
				goto IL_02a0;
			__obf_state_854_19:
				if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicTalkLevel != 0)
				{
					goto __obf_state_854_11;
				}
				goto IL_03f7;
			__obf_state_854_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).Level));
				goto IL_02d5;
			__obf_state_854_6:
				if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicGameLevel != 0)
				{
					goto __obf_state_854_18;
				}
				goto IL_0333;
			__obf_state_854_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).LeaderStatus));
				goto IL_037c;
			__obf_state_854_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicLogic));
				goto IL_0254;
			__obf_state_854_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicPerception));
				goto IL_0366;
			__obf_state_854_10:
				if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicPerception != 0)
				{
					goto __obf_state_854_12;
				}
				goto IL_0366;
			__obf_state_854_14:
				if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicWillPower != 0)
				{
					goto __obf_state_854_17;
				}
				goto IL_01de;
			__obf_state_854_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).InitStatus));
				goto IL_03a7;
			__obf_state_854_21:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_854_default:
				if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).Level != 0)
				{
					goto __obf_state_854_9;
				}
				goto IL_02d5;
			__obf_state_854_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicGameLevel));
				goto IL_0333;
			__obf_state_854_1:
				if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicDanceLevel != 0)
				{
					goto __obf_state_854_4;
				}
				goto IL_025f;
			__obf_state_854_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicDanceLevel));
					goto IL_025f;
				}
			IL_0254:
				goto __obf_state_854_10;
			IL_025f:
				goto __obf_state_854_6;
			IL_03a7:
				goto __obf_state_854_15;
			IL_0366:
				goto __obf_state_854_7;
			IL_0333:
				goto __obf_state_854_19;
			IL_02d5:
				goto __obf_state_854_14;
			IL_02a0:
				goto __obf_state_854_1;
			IL_03f7:
				goto __obf_state_854_20;
			IL_01de:
				goto __obf_state_854_3;
			IL_037c:
				goto __obf_state_854_8;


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
				case 13:
					if (_unknownFields != null)
					{
						num = 20;
						continue;
					}
					break;
				case 14:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicPerception));
					goto IL_0246;
				case 15:
					if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).LeaderStatus != 0)
					{
						num = 21;
						continue;
					}
					goto IL_01f9;
				case 3:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicDanceLevel))));
					goto IL_042e;
				case 6:
					if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicPerception != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0246;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicLogic))));
					goto IL_0164;
				case 20:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 12:
					if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicWillPower != 0)
					{
						num = 10;
						continue;
					}
					goto IL_021a;
				case 16:
					if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicGameLevel != 0)
					{
						num = 1;
						continue;
					}
					goto IL_017a;
				case 10:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicWillPower))));
					goto IL_021a;
				case 2:
					if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicSingLevel != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0439;
				case 19:
					if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicDanceLevel != 0)
					{
						num = 3;
						continue;
					}
					goto IL_042e;
				case 17:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicSingLevel))));
					goto IL_0439;
				case 18:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).InitStatus))));
					goto IL_01a2;
				case 5:
					if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicTalkLevel != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0230;
				case 0:
					if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).InitStatus != 0)
					{
						num = 18;
						continue;
					}
					goto IL_01a2;
				default:
					num2 = 0;
					if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).Level != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0278;
				case 11:
					if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicLogic != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0164;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).Level));
					goto IL_0278;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicTalkLevel))));
					goto IL_0230;
				case 21:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).LeaderStatus));
					goto IL_01f9;
				case 1:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicGameLevel));
						goto IL_017a;
					}
					IL_0246:
					num = 2;
					continue;
					IL_0278:
					num = 12;
					continue;
					IL_042e:
					num = 16;
					continue;
					IL_0230:
					num = 15;
					continue;
					IL_01a2:
					num = 13;
					continue;
					IL_0439:
					num = 19;
					continue;
					IL_01f9:
					num = 0;
					continue;
					IL_017a:
					num = 5;
					continue;
					IL_021a:
					num = 11;
					continue;
					IL_0164:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(UpgradeIPCharacterAttr other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_855_default;
			__obf_state_855_default:
				if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).Level != 0)
				{
					goto __obf_state_855_11;
				}
				goto IL_00c6;
			__obf_state_855_15:
				((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicPerception = (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).BasicPerception);
				goto IL_02b4;
			__obf_state_855_19:
				((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicWillPower = (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).BasicWillPower);
				goto IL_028e;
			__obf_state_855_11:
				((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).Level = (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).Level);
				goto IL_00c6;
			__obf_state_855_12:
				((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).InitStatus = (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).InitStatus);
				goto IL_0108;
			__obf_state_855_16:
				if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).InitStatus != 0)
				{
					goto __obf_state_855_12;
				}
				goto IL_0108;
			__obf_state_855_9:
				if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).BasicPerception != 0)
				{
					goto __obf_state_855_15;
				}
				goto IL_02b4;
			__obf_state_855_13:
				if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).BasicGameLevel != 0)
				{
					goto __obf_state_855_4;
				}
				goto IL_00dc;
			__obf_state_855_20:
				if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).LeaderStatus != 0)
				{
					goto __obf_state_855_7;
				}
				goto IL_0113;
			__obf_state_855_2:
				if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).BasicWillPower != 0)
				{
					goto __obf_state_855_19;
				}
				goto IL_028e;
			__obf_state_855_7:
				((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).LeaderStatus = (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).LeaderStatus);
				goto IL_0113;
			__obf_state_855_18:
				if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).BasicDanceLevel != 0)
				{
					goto __obf_state_855_0;
				}
				goto IL_017e;
			__obf_state_855_4:
				((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicGameLevel = (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).BasicGameLevel);
				goto IL_00dc;
			__obf_state_855_10:
				((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicLogic = (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).BasicLogic);
				goto IL_02e9;
			__obf_state_855_0:
				((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicDanceLevel = (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).BasicDanceLevel);
				goto IL_017e;
			__obf_state_855_3:
				if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).BasicLogic != 0)
				{
					goto __obf_state_855_10;
				}
				goto IL_02e9;
			__obf_state_855_6:
				((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicTalkLevel = (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).BasicTalkLevel);
				goto IL_00bb;
			__obf_state_855_5:
				((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicSingLevel = (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).BasicSingLevel);
				goto IL_0274;
			__obf_state_855_8:
				if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).BasicSingLevel != 0)
				{
					goto __obf_state_855_5;
				}
				goto IL_0274;
			__obf_state_855_1:
				if (((Cfg.IpCharacter.UpgradeIPCharacterAttr)(other)).BasicTalkLevel != 0)
				{
					goto __obf_state_855_6;
				}
				goto IL_00bb;
			__obf_state_855_17:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0108:
				goto __obf_state_855_17;
			IL_0274:
				goto __obf_state_855_18;
			IL_00bb:
				goto __obf_state_855_20;
			IL_02e9:
				goto __obf_state_855_9;
			IL_017e:
				goto __obf_state_855_13;
			IL_028e:
				goto __obf_state_855_3;
			IL_0113:
				goto __obf_state_855_16;
			IL_02b4:
				goto __obf_state_855_8;
			IL_00dc:
				goto __obf_state_855_1;
			IL_00c6:
				goto __obf_state_855_2;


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
				int num = 16;
				while (true)
				{
					switch (num)
					{
					case 21:
						num = ((num2 > (uint)16) ? 8 : 15);
						continue;
					case 10:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 14:
						((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicDanceLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicSingLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).InitStatus = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						num = ((num2 != (uint)8) ? 24 : 5);
						continue;
					case 20:
						((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicPerception = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 == (uint)(2107430259 ^ 0x7D9CD543)) ? 14 : 6);
						continue;
					case 23:
						((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicWillPower = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						num = ((num2 == (uint)32) ? 20 : 3);
						continue;
					case 4:
						num = ((num2 == (uint)72) ? 1 : 19);
						continue;
					case 6:
						if (num2 != (uint)56)
						{
							goto IL_033f;
						}
						num = 0;
						continue;
					case 0:
						((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicGameLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 17;
						continue;
					case 5:
						((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).LeaderStatus = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						if (num2 != (uint)80)
						{
							goto IL_033f;
						}
						num = 18;
						continue;
					case 24:
						if (num2 != (uint)16)
						{
							goto IL_033f;
						}
						num = 23;
						continue;
					case 12:
						((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicTalkLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((Cfg.IpCharacter.UpgradeIPCharacterAttr)(this)).BasicLogic = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)(40)) ? 21 : 22);
						continue;
					case 22:
						num = ((num2 > (uint)56) ? 13 : 2);
						continue;
					case 13:
						num = ((num2 == (uint)64) ? 12 : 4);
						continue;
					case 8:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 11 : 9);
						continue;
					case 3:
						{
							if (num2 == (uint)ExprUtility.Add((878968331), (-878968291)))
							{
								num = 7;
								continue;
							}
							goto IL_033f;
						}
						IL_033f:
						num = 10;
						continue;
					}
					break;
				}
			}
		}
	}
}
