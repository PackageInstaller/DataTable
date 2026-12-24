namespace Vcm.Protocol
{
	public sealed class PlayerVtuberIpCharacterAttributeMsg : IMessage<PlayerVtuberIpCharacterAttributeMsg>, IMessage, IEquatable<PlayerVtuberIpCharacterAttributeMsg>, IDeepCloneable<PlayerVtuberIpCharacterAttributeMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerVtuberIpCharacterAttributeMsg> _parser = new MessageParser<PlayerVtuberIpCharacterAttributeMsg>(() => new PlayerVtuberIpCharacterAttributeMsg());

		private UnknownFieldSet _unknownFields;

		public const int StarLevelFieldNumber = 1;

		private int starLevel_;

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

		public const int VtypeIdFieldNumber = 9;

		private int vtypeId_;

		[DebuggerNonUserCode]
		public static MessageParser<PlayerVtuberIpCharacterAttributeMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[84];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerVtuberIpCharacterAttributeMsg.Descriptor;

		[DebuggerNonUserCode]
		public int StarLevel
		{
			get
			{
				return starLevel_;
			}
			set
			{
				starLevel_ = value;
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
		public int VtypeId
		{
			get
			{
				return vtypeId_;
			}
			set
			{
				vtypeId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerVtuberIpCharacterAttributeMsg()
		{
		}

		[DebuggerNonUserCode]
		public PlayerVtuberIpCharacterAttributeMsg(PlayerVtuberIpCharacterAttributeMsg other)
			: this()
		{
			starLevel_ = other.starLevel_;
			basicWillPower_ = other.basicWillPower_;
			basicLogic_ = other.basicLogic_;
			basicPerception_ = other.basicPerception_;
			basicSingLevel_ = other.basicSingLevel_;
			basicDanceLevel_ = other.basicDanceLevel_;
			basicGameLevel_ = other.basicGameLevel_;
			basicTalkLevel_ = other.basicTalkLevel_;
			vtypeId_ = other.vtypeId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PlayerVtuberIpCharacterAttributeMsg Clone()
		{
			return new PlayerVtuberIpCharacterAttributeMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerVtuberIpCharacterAttributeMsg)(this)).Equals((PlayerVtuberIpCharacterAttributeMsg)(other as PlayerVtuberIpCharacterAttributeMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerVtuberIpCharacterAttributeMsg other)
		{
			int num = ((other == null) ? 21 : 3);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 19:
					num = ((((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicGameLevel != ((PlayerVtuberIpCharacterAttributeMsg)(other)).BasicGameLevel) ? 4 : 6);
					break;
				case 6:
					num = ((((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicTalkLevel != ((PlayerVtuberIpCharacterAttributeMsg)(other)).BasicTalkLevel) ? 20 : 18);
					break;
				case 20:
					return (byte)(0) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					num = ((((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicWillPower == ((PlayerVtuberIpCharacterAttributeMsg)(other)).BasicWillPower) ? 14 : 13);
					break;
				case 3:
					num = ((other == this) ? 17 : 10);
					break;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					num = ((((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicLogic == ((PlayerVtuberIpCharacterAttributeMsg)(other)).BasicLogic) ? 12 : 0);
					break;
				case 16:
					num = ((((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicDanceLevel == ((PlayerVtuberIpCharacterAttributeMsg)(other)).BasicDanceLevel) ? 19 : 5);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 18:
					num = ((((PlayerVtuberIpCharacterAttributeMsg)(this)).VtypeId != ((PlayerVtuberIpCharacterAttributeMsg)(other)).VtypeId) ? 1 : 9);
					break;
				case 8:
					return (byte)(0) != 0;
				case 12:
					num = ((((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicPerception == ((PlayerVtuberIpCharacterAttributeMsg)(other)).BasicPerception) ? 2 : 8);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					return (byte)(1) != 0;
				case 2:
					num = ((((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicSingLevel == ((PlayerVtuberIpCharacterAttributeMsg)(other)).BasicSingLevel) ? 16 : 11);
					break;
				case 5:
					return (byte)(0) != 0;
				case 10:
					num = ((((PlayerVtuberIpCharacterAttributeMsg)(this)).StarLevel != ((PlayerVtuberIpCharacterAttributeMsg)(other)).StarLevel) ? 7 : 15);
					break;
				case 9:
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
					if (((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicLogic != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0114;
				case 16:
					if (((PlayerVtuberIpCharacterAttributeMsg)(this)).VtypeId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0076;
				case 7:
					if (((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicDanceLevel != 0)
					{
						num = 19;
						continue;
					}
					goto IL_0227;
				case 12:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 17:
					if (((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicTalkLevel != 0)
					{
						num = 18;
						continue;
					}
					goto IL_008d;
				case 19:
					num2 = ExprUtility.Xor((num2), (((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicDanceLevel.GetHashCode()));
					goto IL_0227;
				case 13:
					num2 ^= ((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicPerception.GetHashCode();
					goto IL_0168;
				case 8:
					num2 ^= ((PlayerVtuberIpCharacterAttributeMsg)(this)).StarLevel.GetHashCode();
					goto IL_028d;
				case 10:
					if (((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicWillPower != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0282;
				case 1:
					if (((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicGameLevel != 0)
					{
						num = 3;
						continue;
					}
					goto IL_012a;
				case 2:
					num2 ^= ((PlayerVtuberIpCharacterAttributeMsg)(this)).VtypeId.GetHashCode();
					goto IL_0076;
				case 5:
					if (((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicSingLevel != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0232;
				case 18:
					num2 = ExprUtility.Xor((num2), (((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicTalkLevel.GetHashCode()));
					goto IL_008d;
				case 4:
					if (_unknownFields != null)
					{
						num = 12;
						continue;
					}
					break;
				case 6:
					num2 ^= ((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicWillPower.GetHashCode();
					goto IL_0282;
				case 0:
					if (((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicPerception != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0168;
				case 3:
					num2 ^= ((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicGameLevel.GetHashCode();
					goto IL_012a;
				case 14:
					num2 ^= ((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicSingLevel.GetHashCode();
					goto IL_0232;
				case 9:
					num2 ^= ((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicLogic.GetHashCode();
					goto IL_0114;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((PlayerVtuberIpCharacterAttributeMsg)(this)).StarLevel != 0)
						{
							num = 8;
							continue;
						}
						goto IL_028d;
					}
					IL_0227:
					num = 1;
					continue;
					IL_0232:
					num = 7;
					continue;
					IL_012a:
					num = 17;
					continue;
					IL_0114:
					num = 0;
					continue;
					IL_0282:
					num = 11;
					continue;
					IL_028d:
					num = 10;
					continue;
					IL_0168:
					num = 5;
					continue;
					IL_0076:
					num = 4;
					continue;
					IL_008d:
					num = 16;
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
						goto __obf_state_177_default;
			__obf_state_177_5:
				if (((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicTalkLevel != 0)
				{
					goto __obf_state_177_18;
				}
				goto IL_00b2;
			__obf_state_177_default:
				if (((PlayerVtuberIpCharacterAttributeMsg)(this)).StarLevel != 0)
				{
					goto __obf_state_177_14;
				}
				goto IL_015b;
			__obf_state_177_1:
				if (((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicPerception != 0)
				{
					goto __obf_state_177_3;
				}
				goto IL_035d;
			__obf_state_177_16:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_177_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicLogic));
				goto IL_026a;
			__obf_state_177_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicPerception));
				goto IL_035d;
			__obf_state_177_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterAttributeMsg)(this)).VtypeId));
				goto IL_0125;
			__obf_state_177_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicWillPower));
				goto IL_01d6;
			__obf_state_177_11:
				if (((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicSingLevel != 0)
				{
					goto __obf_state_177_6;
				}
				goto IL_02c0;
			__obf_state_177_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicGameLevel));
				goto IL_037d;
			__obf_state_177_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicSingLevel));
				goto IL_02c0;
			__obf_state_177_10:
				if (_unknownFields != null)
				{
					goto __obf_state_177_16;
				}
				return;
			__obf_state_177_17:
				if (((PlayerVtuberIpCharacterAttributeMsg)(this)).VtypeId != 0)
				{
					goto __obf_state_177_9;
				}
				goto IL_0125;
			__obf_state_177_4:
				if (((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicGameLevel != 0)
				{
					goto __obf_state_177_13;
				}
				goto IL_037d;
			__obf_state_177_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterAttributeMsg)(this)).StarLevel));
				goto IL_015b;
			__obf_state_177_8:
				if (((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicDanceLevel != 0)
				{
					goto __obf_state_177_2;
				}
				goto IL_00d3;
			__obf_state_177_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicDanceLevel));
				goto IL_00d3;
			__obf_state_177_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicTalkLevel));
				goto IL_00b2;
			__obf_state_177_7:
				if (((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicWillPower != 0)
				{
					goto __obf_state_177_19;
				}
				goto IL_01d6;
			__obf_state_177_12:
				{
					if (((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicLogic != 0)
					{
						goto __obf_state_177_0;
					}
					goto IL_026a;
				}
			IL_00d3:
				goto __obf_state_177_4;
			IL_035d:
				goto __obf_state_177_11;
			IL_00b2:
				goto __obf_state_177_17;
			IL_037d:
				goto __obf_state_177_5;
			IL_015b:
				goto __obf_state_177_7;
			IL_02c0:
				goto __obf_state_177_8;
			IL_01d6:
				goto __obf_state_177_12;
			IL_0125:
				goto __obf_state_177_10;
			IL_026a:
				goto __obf_state_177_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 11;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 19:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 16:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicTalkLevel))));
					goto IL_038b;
				case 17:
					if (((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicWillPower != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0307;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicDanceLevel));
					goto IL_0089;
				case 12:
					if (_unknownFields != null)
					{
						num = 19;
						continue;
					}
					break;
				case 1:
					if (((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicSingLevel != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0380;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterAttributeMsg)(this)).VtypeId));
					goto IL_0061;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicWillPower))));
					goto IL_0307;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicPerception));
					goto IL_0121;
				default:
					num2 = 0;
					if (((PlayerVtuberIpCharacterAttributeMsg)(this)).StarLevel != 0)
					{
						num = 0;
						continue;
					}
					goto IL_02e6;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicGameLevel));
					goto IL_036a;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicLogic));
					goto IL_0246;
				case 18:
					if (((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicPerception != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0121;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterAttributeMsg)(this)).StarLevel))));
					goto IL_02e6;
				case 7:
					if (((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicGameLevel != 0)
					{
						num = 10;
						continue;
					}
					goto IL_036a;
				case 15:
					if (((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicLogic != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0246;
				case 14:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicSingLevel))));
					goto IL_0380;
				case 5:
					if (((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicTalkLevel != 0)
					{
						num = 16;
						continue;
					}
					goto IL_038b;
				case 8:
					if (((PlayerVtuberIpCharacterAttributeMsg)(this)).VtypeId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0061;
				case 9:
					{
						if (((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicDanceLevel != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0089;
					}
					IL_038b:
					num = 8;
					continue;
					IL_0089:
					num = 7;
					continue;
					IL_0246:
					num = 18;
					continue;
					IL_036a:
					num = 5;
					continue;
					IL_0307:
					num = 15;
					continue;
					IL_02e6:
					num = 17;
					continue;
					IL_0121:
					num = 1;
					continue;
					IL_0061:
					num = 12;
					continue;
					IL_0380:
					num = 9;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerVtuberIpCharacterAttributeMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_178_default;
			__obf_state_178_10:
				((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicSingLevel = (((PlayerVtuberIpCharacterAttributeMsg)(other)).BasicSingLevel);
				goto IL_012a;
			__obf_state_178_0:
				((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicWillPower = (((PlayerVtuberIpCharacterAttributeMsg)(other)).BasicWillPower);
				goto IL_0224;
			__obf_state_178_6:
				((PlayerVtuberIpCharacterAttributeMsg)(this)).VtypeId = (((PlayerVtuberIpCharacterAttributeMsg)(other)).VtypeId);
				goto IL_0290;
			__obf_state_178_11:
				if (((PlayerVtuberIpCharacterAttributeMsg)(other)).BasicWillPower != 0)
				{
					goto __obf_state_178_0;
				}
				goto IL_0224;
			__obf_state_178_15:
				((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicPerception = (((PlayerVtuberIpCharacterAttributeMsg)(other)).BasicPerception);
				goto IL_0135;
			__obf_state_178_12:
				if (((PlayerVtuberIpCharacterAttributeMsg)(other)).VtypeId != 0)
				{
					goto __obf_state_178_6;
				}
				goto IL_0290;
			__obf_state_178_default:
				if (((PlayerVtuberIpCharacterAttributeMsg)(other)).StarLevel != 0)
				{
					goto __obf_state_178_16;
				}
				goto IL_00dc;
			__obf_state_178_1:
				if (((PlayerVtuberIpCharacterAttributeMsg)(other)).BasicSingLevel != 0)
				{
					goto __obf_state_178_10;
				}
				goto IL_012a;
			__obf_state_178_14:
				if (((PlayerVtuberIpCharacterAttributeMsg)(other)).BasicGameLevel != 0)
				{
					goto __obf_state_178_8;
				}
				goto IL_02b1;
			__obf_state_178_16:
				((PlayerVtuberIpCharacterAttributeMsg)(this)).StarLevel = (((PlayerVtuberIpCharacterAttributeMsg)(other)).StarLevel);
				goto IL_00dc;
			__obf_state_178_2:
				((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicDanceLevel = (((PlayerVtuberIpCharacterAttributeMsg)(other)).BasicDanceLevel);
				goto IL_01fe;
			__obf_state_178_4:
				((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicLogic = (((PlayerVtuberIpCharacterAttributeMsg)(other)).BasicLogic);
				goto IL_011f;
			__obf_state_178_8:
				((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicGameLevel = (((PlayerVtuberIpCharacterAttributeMsg)(other)).BasicGameLevel);
				goto IL_02b1;
			__obf_state_178_5:
				if (((PlayerVtuberIpCharacterAttributeMsg)(other)).BasicPerception != 0)
				{
					goto __obf_state_178_15;
				}
				goto IL_0135;
			__obf_state_178_9:
				if (((PlayerVtuberIpCharacterAttributeMsg)(other)).BasicDanceLevel != 0)
				{
					goto __obf_state_178_2;
				}
				goto IL_01fe;
			__obf_state_178_7:
				if (((PlayerVtuberIpCharacterAttributeMsg)(other)).BasicLogic != 0)
				{
					goto __obf_state_178_4;
				}
				goto IL_011f;
			__obf_state_178_17:
				if (((PlayerVtuberIpCharacterAttributeMsg)(other)).BasicTalkLevel != 0)
				{
					goto __obf_state_178_13;
				}
				goto IL_0085;
			__obf_state_178_13:
				((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicTalkLevel = (((PlayerVtuberIpCharacterAttributeMsg)(other)).BasicTalkLevel);
				goto IL_0085;
			__obf_state_178_18:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0135:
				goto __obf_state_178_1;
			IL_0085:
				goto __obf_state_178_12;
			IL_012a:
				goto __obf_state_178_9;
			IL_011f:
				goto __obf_state_178_5;
			IL_01fe:
				goto __obf_state_178_14;
			IL_0290:
				goto __obf_state_178_18;
			IL_02b1:
				goto __obf_state_178_17;
			IL_0224:
				goto __obf_state_178_7;
			IL_00dc:
				goto __obf_state_178_11;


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
				int num = 15;
				while (true)
				{
					switch (num)
					{
					case 4:
						((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicLogic = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						num = ((num2 == (uint)56) ? 12 : 1);
						continue;
					case 2:
						num = ((num2 != (uint)(24)) ? 6 : 4);
						continue;
					case 3:
						((PlayerVtuberIpCharacterAttributeMsg)(this)).VtypeId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						num = ((num2 == (uint)(40)) ? 14 : 7);
						continue;
					case 22:
						num = ((num2 <= (uint)(2107430259 ^ 0x7D9CD543)) ? 20 : 8);
						continue;
					case 1:
						num = ((num2 != (uint)64) ? 10 : 13);
						continue;
					case 6:
						if (num2 != (uint)32)
						{
							goto IL_02cf;
						}
						num = 21;
						continue;
					case 5:
						num = ((num2 != (uint)8) ? 0 : 9);
						continue;
					case 9:
						((PlayerVtuberIpCharacterAttributeMsg)(this)).StarLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicWillPower = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicDanceLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)32) ? 11 : 22);
						continue;
					case 21:
						((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicPerception = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						if (num2 == (uint)72)
						{
							num = 3;
							continue;
						}
						goto IL_02cf;
					case 0:
						if (num2 != (uint)16)
						{
							goto IL_02cf;
						}
						num = 18;
						continue;
					case 12:
						((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicGameLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if (num2 != (uint)ExprUtility.Xor((2107430259), (2107430211)))
						{
							goto IL_02cf;
						}
						num = 19;
						continue;
					case 11:
						num = ((num2 <= (uint)16) ? 5 : 2);
						continue;
					case 15:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 17;
							continue;
						}
						return;
					case 14:
						((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicSingLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						{
							((PlayerVtuberIpCharacterAttributeMsg)(this)).BasicTalkLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_02cf:
						num = 16;
						continue;
					}
					break;
				}
			}
		}
	}
}
