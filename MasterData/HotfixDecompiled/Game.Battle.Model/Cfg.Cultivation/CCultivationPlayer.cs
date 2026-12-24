namespace Cfg.Cultivation
{
	public sealed class CCultivationPlayer : IMessage<CCultivationPlayer>, IMessage, IEquatable<CCultivationPlayer>, IDeepCloneable<CCultivationPlayer>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationPlayer> _parser = new MessageParser<CCultivationPlayer>(() => new CCultivationPlayer());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int NameFieldNumber = 2;

		private string name_ = "";

		public const int BasicWillPowerFieldNumber = 3;

		private int basicWillPower_;

		public const int BasicLogicFieldNumber = 4;

		private int basicLogic_;

		public const int BasicPerceptionFieldNumber = 5;

		private int basicPerception_;

		public const int BasicPressureFieldNumber = 6;

		private int basicPressure_;

		public const int MaxPressureFieldNumber = 7;

		private int maxPressure_;

		public const int BasicSingLevelFieldNumber = 8;

		private int basicSingLevel_;

		public const int BasicDanceLevelFieldNumber = 9;

		private int basicDanceLevel_;

		public const int BasicGameLevelFieldNumber = 10;

		private int basicGameLevel_;

		public const int BasicTalkLevelFieldNumber = 11;

		private int basicTalkLevel_;

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationPlayer> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[23];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CCultivationPlayer.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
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
		public int BasicPressure
		{
			get
			{
				return basicPressure_;
			}
			set
			{
				basicPressure_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxPressure
		{
			get
			{
				return maxPressure_;
			}
			set
			{
				maxPressure_ = value;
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
		public CCultivationPlayer()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationPlayer(CCultivationPlayer other)
			: this()
		{
			iD_ = other.iD_;
			name_ = other.name_;
			basicWillPower_ = other.basicWillPower_;
			basicLogic_ = other.basicLogic_;
			basicPerception_ = other.basicPerception_;
			basicPressure_ = other.basicPressure_;
			maxPressure_ = other.maxPressure_;
			basicSingLevel_ = other.basicSingLevel_;
			basicDanceLevel_ = other.basicDanceLevel_;
			basicGameLevel_ = other.basicGameLevel_;
			basicTalkLevel_ = other.basicTalkLevel_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationPlayer Clone()
		{
			return new CCultivationPlayer(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CCultivationPlayer)(this)).Equals((CCultivationPlayer)(other as CCultivationPlayer));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationPlayer other)
		{
			int num = ((other != null) ? 18 : 24);
			while (true)
			{
				switch (num)
				{
				case 20:
					return (byte)(0) != 0;
				case 11:
					num = ((!(((CCultivationPlayer)(this)).Name != ((CCultivationPlayer)(other)).Name)) ? 7 : 16);
					break;
				case 0:
					return (byte)(0) != 0;
				case 5:
					num = ((((CCultivationPlayer)(this)).BasicLogic != ((CCultivationPlayer)(other)).BasicLogic) ? 19 : 23);
					break;
				case 6:
					num = ((((CCultivationPlayer)(this)).BasicDanceLevel != ((CCultivationPlayer)(other)).BasicDanceLevel) ? 14 : 17);
					break;
				case 15:
					num = ((((CCultivationPlayer)(this)).ID != ((CCultivationPlayer)(other)).ID) ? 9 : 11);
					break;
				case 3:
					return (byte)(0) != 0;
				case 4:
					num = ((((CCultivationPlayer)(this)).MaxPressure == ((CCultivationPlayer)(other)).MaxPressure) ? 13 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 22:
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				case 17:
					num = ((((CCultivationPlayer)(this)).BasicGameLevel != ((CCultivationPlayer)(other)).BasicGameLevel) ? 3 : 12);
					break;
				case 10:
					num = ((((CCultivationPlayer)(this)).BasicPressure != ((CCultivationPlayer)(other)).BasicPressure) ? 2 : 4);
					break;
				case 7:
					num = ((((CCultivationPlayer)(this)).BasicWillPower != ((CCultivationPlayer)(other)).BasicWillPower) ? 25 : 5);
					break;
				case 12:
					num = ((((CCultivationPlayer)(this)).BasicTalkLevel == ((CCultivationPlayer)(other)).BasicTalkLevel) ? 21 : 20);
					break;
				case 18:
					num = ((other != this) ? 15 : 22);
					break;
				case 25:
					return (byte)(0) != 0;
				case 13:
					num = ((((CCultivationPlayer)(this)).BasicSingLevel != ((CCultivationPlayer)(other)).BasicSingLevel) ? 8 : 6);
					break;
				case 16:
					return (byte)(0) != 0;
				case 23:
					num = ((((CCultivationPlayer)(this)).BasicPerception == ((CCultivationPlayer)(other)).BasicPerception) ? 10 : 0);
					break;
				case 19:
					return (byte)(0) != 0;
				case 21:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 13;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					if (((CCultivationPlayer)(this)).BasicSingLevel != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01b2;
				case 18:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 19:
					if (((CCultivationPlayer)(this)).MaxPressure != 0)
					{
						num = 17;
						continue;
					}
					goto IL_02ec;
				case 3:
					num2 ^= ((CCultivationPlayer)(this)).BasicTalkLevel.GetHashCode();
					goto IL_013b;
				case 1:
					num2 = ExprUtility.Xor((num2), (((CCultivationPlayer)(this)).BasicPressure.GetHashCode()));
					goto IL_016a;
				case 22:
					num2 = ExprUtility.Xor((num2), (((CCultivationPlayer)(this)).BasicGameLevel.GetHashCode()));
					goto IL_0079;
				case 5:
					if (((CCultivationPlayer)(this)).BasicGameLevel != 0)
					{
						num = 22;
						continue;
					}
					goto IL_0079;
				case 20:
					if (((CCultivationPlayer)(this)).BasicPerception != 0)
					{
						num = 12;
						continue;
					}
					goto IL_02c1;
				case 14:
					if (((CCultivationPlayer)(this)).BasicDanceLevel != 0)
					{
						num = 21;
						continue;
					}
					goto IL_028a;
				case 2:
					if (((CCultivationPlayer)(this)).BasicWillPower != 0)
					{
						num = 4;
						continue;
					}
					goto IL_02e1;
				case 8:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					num2 = ExprUtility.Xor((num2), (((CCultivationPlayer)(this)).BasicSingLevel.GetHashCode()));
					goto IL_01b2;
				case 7:
					if (((CCultivationPlayer)(this)).BasicLogic != 0)
					{
						num = 9;
						continue;
					}
					goto IL_027f;
				case 9:
					num2 = ExprUtility.Xor((num2), (((CCultivationPlayer)(this)).BasicLogic.GetHashCode()));
					goto IL_027f;
				case 0:
					num2 = ExprUtility.Xor((num2), (((CCultivationPlayer)(this)).Name.GetHashCode()));
					goto IL_0295;
				default:
					num2 = 1;
					if (((CCultivationPlayer)(this)).ID != 0)
					{
						num = 10;
						continue;
					}
					goto IL_00e2;
				case 23:
					if (((CCultivationPlayer)(this)).BasicPressure != 0)
					{
						num = 1;
						continue;
					}
					goto IL_016a;
				case 11:
					if (((CCultivationPlayer)(this)).Name.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0295;
				case 12:
					num2 ^= ((CCultivationPlayer)(this)).BasicPerception.GetHashCode();
					goto IL_02c1;
				case 15:
					if (((CCultivationPlayer)(this)).BasicTalkLevel != 0)
					{
						num = 3;
						continue;
					}
					goto IL_013b;
				case 4:
					num2 ^= ((CCultivationPlayer)(this)).BasicWillPower.GetHashCode();
					goto IL_02e1;
				case 21:
					num2 ^= ((CCultivationPlayer)(this)).BasicDanceLevel.GetHashCode();
					goto IL_028a;
				case 17:
					num2 ^= ((CCultivationPlayer)(this)).MaxPressure.GetHashCode();
					goto IL_02ec;
				case 10:
					{
						num2 ^= ((CCultivationPlayer)(this)).ID.GetHashCode();
						goto IL_00e2;
					}
					IL_016a:
					num = 19;
					continue;
					IL_013b:
					num = 18;
					continue;
					IL_00e2:
					num = 11;
					continue;
					IL_0295:
					num = 2;
					continue;
					IL_027f:
					num = 20;
					continue;
					IL_02e1:
					num = 7;
					continue;
					IL_02ec:
					num = 16;
					continue;
					IL_028a:
					num = 5;
					continue;
					IL_02c1:
					num = 23;
					continue;
					IL_01b2:
					num = 14;
					continue;
					IL_0079:
					num = 15;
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
						goto __obf_state_947_default;
			__obf_state_947_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationPlayer)(this)).BasicWillPower));
				goto IL_0409;
			__obf_state_947_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationPlayer)(this)).BasicTalkLevel));
				goto IL_0382;
			__obf_state_947_default:
				if (((CCultivationPlayer)(this)).ID != 0)
				{
					goto __obf_state_947_9;
				}
				goto IL_03a2;
			__obf_state_947_12:
				if (((CCultivationPlayer)(this)).BasicTalkLevel != 0)
				{
					goto __obf_state_947_17;
				}
				goto IL_0382;
			__obf_state_947_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationPlayer)(this)).BasicSingLevel));
				goto IL_010f;
			__obf_state_947_0:
				if (((CCultivationPlayer)(this)).BasicWillPower != 0)
				{
					goto __obf_state_947_10;
				}
				goto IL_0409;
			__obf_state_947_22:
				if (((CCultivationPlayer)(this)).Name.Length != 0)
				{
					goto __obf_state_947_4;
				}
				goto IL_0125;
			__obf_state_947_15:
				if (((CCultivationPlayer)(this)).BasicPerception != 0)
				{
					goto __obf_state_947_6;
				}
				goto IL_011a;
			__obf_state_947_18:
				if (((CCultivationPlayer)(this)).BasicSingLevel != 0)
				{
					goto __obf_state_947_21;
				}
				goto IL_010f;
			__obf_state_947_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationPlayer)(this)).BasicLogic));
				goto IL_0130;
			__obf_state_947_20:
				if (((CCultivationPlayer)(this)).BasicLogic != 0)
				{
					goto __obf_state_947_5;
				}
				goto IL_0130;
			__obf_state_947_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationPlayer)(this)).BasicPerception));
				goto IL_011a;
			__obf_state_947_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CCultivationPlayer)(this)).Name));
				goto IL_0125;
			__obf_state_947_13:
				if (((CCultivationPlayer)(this)).BasicDanceLevel != 0)
				{
					goto __obf_state_947_1;
				}
				goto IL_03ad;
			__obf_state_947_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationPlayer)(this)).BasicPressure));
				goto IL_01c4;
			__obf_state_947_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationPlayer)(this)).BasicDanceLevel));
				goto IL_03ad;
			__obf_state_947_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationPlayer)(this)).MaxPressure));
				goto IL_013b;
			__obf_state_947_23:
				if (((CCultivationPlayer)(this)).BasicGameLevel != 0)
				{
					goto __obf_state_947_3;
				}
				goto IL_0158;
			__obf_state_947_16:
				if (((CCultivationPlayer)(this)).BasicPressure != 0)
				{
					goto __obf_state_947_8;
				}
				goto IL_01c4;
			__obf_state_947_11:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_947_14:
				if (_unknownFields != null)
				{
					goto __obf_state_947_11;
				}
				return;
			__obf_state_947_7:
				if (((CCultivationPlayer)(this)).MaxPressure != 0)
				{
					goto __obf_state_947_2;
				}
				goto IL_013b;
			__obf_state_947_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationPlayer)(this)).BasicGameLevel));
				goto IL_0158;
			__obf_state_947_9:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationPlayer)(this)).ID));
					goto IL_03a2;
				}
			IL_0382:
				goto __obf_state_947_14;
			IL_010f:
				goto __obf_state_947_13;
			IL_0158:
				goto __obf_state_947_12;
			IL_013b:
				goto __obf_state_947_18;
			IL_01c4:
				goto __obf_state_947_7;
			IL_03ad:
				goto __obf_state_947_23;
			IL_0130:
				goto __obf_state_947_15;
			IL_0409:
				goto __obf_state_947_20;
			IL_03a2:
				goto __obf_state_947_22;
			IL_011a:
				goto __obf_state_947_16;
			IL_0125:
				goto __obf_state_947_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 14;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 19:
					if (((CCultivationPlayer)(this)).BasicWillPower != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0390;
				case 8:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CCultivationPlayer)(this)).MaxPressure));
					goto IL_039b;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CCultivationPlayer)(this)).BasicWillPower))));
					goto IL_0390;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 18:
					if (((CCultivationPlayer)(this)).BasicLogic != 0)
					{
						num = 22;
						continue;
					}
					goto IL_0129;
				case 12:
					if (((CCultivationPlayer)(this)).BasicTalkLevel != 0)
					{
						num = 13;
						continue;
					}
					goto IL_03bc;
				default:
					num2 = 0;
					if (((CCultivationPlayer)(this)).ID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_043f;
				case 7:
					if (((CCultivationPlayer)(this)).Name.Length != 0)
					{
						num = 9;
						continue;
					}
					goto IL_011e;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CCultivationPlayer)(this)).ID));
					goto IL_043f;
				case 16:
					if (((CCultivationPlayer)(this)).MaxPressure != 0)
					{
						num = 8;
						continue;
					}
					goto IL_039b;
				case 17:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((CCultivationPlayer)(this)).BasicDanceLevel))))));
					goto IL_00d6;
				case 11:
					if (((CCultivationPlayer)(this)).BasicPressure != 0)
					{
						num = 10;
						continue;
					}
					goto IL_03a6;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CCultivationPlayer)(this)).BasicPerception));
					goto IL_01c1;
				case 3:
					if (((CCultivationPlayer)(this)).BasicSingLevel != 0)
					{
						num = 21;
						continue;
					}
					goto IL_0071;
				case 22:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CCultivationPlayer)(this)).BasicLogic))));
					goto IL_0129;
				case 10:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((CCultivationPlayer)(this)).BasicPressure))));
					goto IL_03a6;
				case 4:
					if (((CCultivationPlayer)(this)).BasicPerception != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01c1;
				case 5:
					if (((CCultivationPlayer)(this)).BasicGameLevel != 0)
					{
						num = 20;
						continue;
					}
					goto IL_0419;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CCultivationPlayer)(this)).BasicTalkLevel));
					goto IL_03bc;
				case 15:
					if (((CCultivationPlayer)(this)).BasicDanceLevel != 0)
					{
						num = 17;
						continue;
					}
					goto IL_00d6;
				case 21:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CCultivationPlayer)(this)).BasicSingLevel))));
					goto IL_0071;
				case 23:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 20:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CCultivationPlayer)(this)).BasicGameLevel))));
					goto IL_0419;
				case 9:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((CCultivationPlayer)(this)).Name))))));
						goto IL_011e;
					}
					IL_03bc:
					num = 23;
					continue;
					IL_0419:
					num = 12;
					continue;
					IL_0390:
					num = 18;
					continue;
					IL_0129:
					num = 4;
					continue;
					IL_0071:
					num = 15;
					continue;
					IL_01c1:
					num = 11;
					continue;
					IL_03a6:
					num = 16;
					continue;
					IL_00d6:
					num = 5;
					continue;
					IL_011e:
					num = 19;
					continue;
					IL_039b:
					num = 3;
					continue;
					IL_043f:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationPlayer other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_948_default;
			__obf_state_948_10:
				((CCultivationPlayer)(this)).BasicTalkLevel = (((CCultivationPlayer)(other)).BasicTalkLevel);
				goto IL_0156;
			__obf_state_948_0:
				if (((CCultivationPlayer)(other)).BasicSingLevel != 0)
				{
					goto __obf_state_948_1;
				}
				goto IL_00f0;
			__obf_state_948_5:
				if (((CCultivationPlayer)(other)).MaxPressure != 0)
				{
					goto __obf_state_948_14;
				}
				goto IL_028f;
			__obf_state_948_13:
				((CCultivationPlayer)(this)).BasicWillPower = (((CCultivationPlayer)(other)).BasicWillPower);
				goto IL_02a5;
			__obf_state_948_21:
				((CCultivationPlayer)(this)).BasicPressure = (((CCultivationPlayer)(other)).BasicPressure);
				goto IL_0125;
			__obf_state_948_20:
				if (((CCultivationPlayer)(other)).BasicPressure != 0)
				{
					goto __obf_state_948_21;
				}
				goto IL_0125;
			__obf_state_948_17:
				((CCultivationPlayer)(this)).ID = (((CCultivationPlayer)(other)).ID);
				goto IL_033d;
			__obf_state_948_14:
				((CCultivationPlayer)(this)).MaxPressure = (((CCultivationPlayer)(other)).MaxPressure);
				goto IL_028f;
			__obf_state_948_11:
				((CCultivationPlayer)(this)).BasicLogic = (((CCultivationPlayer)(other)).BasicLogic);
				goto IL_01f3;
			__obf_state_948_4:
				((CCultivationPlayer)(this)).BasicDanceLevel = (((CCultivationPlayer)(other)).BasicDanceLevel);
				goto IL_019f;
			__obf_state_948_16:
				if (((CCultivationPlayer)(other)).BasicDanceLevel != 0)
				{
					goto __obf_state_948_4;
				}
				goto IL_019f;
			__obf_state_948_18:
				if (((CCultivationPlayer)(other)).BasicGameLevel != 0)
				{
					goto __obf_state_948_6;
				}
				goto IL_0252;
			__obf_state_948_7:
				if (((CCultivationPlayer)(other)).Name.Length != 0)
				{
					goto __obf_state_948_9;
				}
				goto IL_0247;
			__obf_state_948_1:
				((CCultivationPlayer)(this)).BasicSingLevel = (((CCultivationPlayer)(other)).BasicSingLevel);
				goto IL_00f0;
			__obf_state_948_19:
				if (((CCultivationPlayer)(other)).BasicLogic != 0)
				{
					goto __obf_state_948_11;
				}
				goto IL_01f3;
			__obf_state_948_default:
				if (((CCultivationPlayer)(other)).ID != 0)
				{
					goto __obf_state_948_17;
				}
				goto IL_033d;
			__obf_state_948_3:
				if (((CCultivationPlayer)(other)).BasicPerception != 0)
				{
					goto __obf_state_948_22;
				}
				goto IL_0327;
			__obf_state_948_2:
				if (((CCultivationPlayer)(other)).BasicWillPower != 0)
				{
					goto __obf_state_948_13;
				}
				goto IL_02a5;
			__obf_state_948_9:
				((CCultivationPlayer)(this)).Name = (string)(((CCultivationPlayer)(other)).Name);
				goto IL_0247;
			__obf_state_948_6:
				((CCultivationPlayer)(this)).BasicGameLevel = (((CCultivationPlayer)(other)).BasicGameLevel);
				goto IL_0252;
			__obf_state_948_15:
				if (((CCultivationPlayer)(other)).BasicTalkLevel != 0)
				{
					goto __obf_state_948_10;
				}
				goto IL_0156;
			__obf_state_948_22:
				((CCultivationPlayer)(this)).BasicPerception = (((CCultivationPlayer)(other)).BasicPerception);
				goto IL_0327;
			__obf_state_948_12:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0125:
				goto __obf_state_948_5;
			IL_02a5:
				goto __obf_state_948_19;
			IL_0327:
				goto __obf_state_948_20;
			IL_028f:
				goto __obf_state_948_0;
			IL_0247:
				goto __obf_state_948_2;
			IL_0252:
				goto __obf_state_948_15;
			IL_0156:
				goto __obf_state_948_12;
			IL_019f:
				goto __obf_state_948_18;
			IL_01f3:
				goto __obf_state_948_3;
			IL_033d:
				goto __obf_state_948_7;
			IL_00f0:
				goto __obf_state_948_16;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 18:
						num = ((num2 == (uint)56) ? 21 : 15);
						continue;
					case 15:
						if (num2 != (uint)64)
						{
							goto IL_0092;
						}
						num = 2;
						continue;
					case 19:
						num = ((num2 > (uint)18) ? 11 : 12);
						continue;
					case 17:
						((CCultivationPlayer)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 11:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 20 : 13);
						continue;
					case 8:
						((CCultivationPlayer)(this)).BasicDanceLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						num = ((num2 == (uint)(2107430259 ^ 0x7D9CD543)) ? 24 : 18);
						continue;
					case 20:
						((CCultivationPlayer)(this)).BasicWillPower = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						num = ((num2 == (uint)80) ? 6 : 3);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 10;
						continue;
					case 3:
						if (num2 != (uint)ExprUtility.Add((-1630708005), (1630708093)))
						{
							goto IL_0092;
						}
						num = 26;
						continue;
					case 25:
						((CCultivationPlayer)(this)).BasicPerception = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if (num2 != (uint)(40))
						{
							goto IL_0092;
						}
						num = 25;
						continue;
					case 26:
						((CCultivationPlayer)(this)).BasicTalkLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 24:
						((CCultivationPlayer)(this)).BasicPressure = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((CCultivationPlayer)(this)).BasicLogic = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 23:
						num = ((num2 <= (uint)64) ? 14 : 9);
						continue;
					case 4:
						if (num2 == (uint)18)
						{
							num = 17;
							continue;
						}
						goto IL_0092;
					case 2:
						((CCultivationPlayer)(this)).BasicSingLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						((CCultivationPlayer)(this)).MaxPressure = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)ExprUtility.Add((878968331), (-878968291))) ? 23 : 19);
						continue;
					case 6:
						((CCultivationPlayer)(this)).BasicGameLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 22:
						((CCultivationPlayer)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						num = ((num2 != (uint)32) ? 5 : 0);
						continue;
					case 12:
						num = ((num2 == (uint)8) ? 22 : 4);
						continue;
					case 9:
						{
							num = ((num2 == (uint)72) ? 8 : 7);
							continue;
						}
						IL_0092:
						num = 16;
						continue;
					}
					break;
				}
			}
		}
	}
}
