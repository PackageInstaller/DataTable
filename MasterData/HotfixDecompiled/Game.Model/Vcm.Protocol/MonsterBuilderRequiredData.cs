namespace Vcm.Protocol
{
	public sealed class MonsterBuilderRequiredData : IMessage<MonsterBuilderRequiredData>, IMessage, IEquatable<MonsterBuilderRequiredData>, IDeepCloneable<MonsterBuilderRequiredData>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<MonsterBuilderRequiredData> _parser = new MessageParser<MonsterBuilderRequiredData>(() => new MonsterBuilderRequiredData());

		private UnknownFieldSet _unknownFields;

		public const int DungeonIdFieldNumber = 1;

		private int dungeonId_;

		public const int DifficultyFieldNumber = 2;

		private int difficulty_;

		public const int CalcSuppressFcFieldNumber = 3;

		private int calcSuppressFc_;

		public const int EnterRoleNumFieldNumber = 4;

		private int enterRoleNum_;

		public const int RandSeedFieldNumber = 5;

		private int randSeed_;

		[DebuggerNonUserCode]
		public static MessageParser<MonsterBuilderRequiredData> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[60];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => MonsterBuilderRequiredData.Descriptor;

		[DebuggerNonUserCode]
		public int DungeonId
		{
			get
			{
				return dungeonId_;
			}
			set
			{
				dungeonId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Difficulty
		{
			get
			{
				return difficulty_;
			}
			set
			{
				difficulty_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CalcSuppressFc
		{
			get
			{
				return calcSuppressFc_;
			}
			set
			{
				calcSuppressFc_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int EnterRoleNum
		{
			get
			{
				return enterRoleNum_;
			}
			set
			{
				enterRoleNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RandSeed
		{
			get
			{
				return randSeed_;
			}
			set
			{
				randSeed_ = value;
			}
		}

		[DebuggerNonUserCode]
		public MonsterBuilderRequiredData()
		{
		}

		[DebuggerNonUserCode]
		public MonsterBuilderRequiredData(MonsterBuilderRequiredData other)
			: this()
		{
			dungeonId_ = other.dungeonId_;
			difficulty_ = other.difficulty_;
			calcSuppressFc_ = other.calcSuppressFc_;
			enterRoleNum_ = other.enterRoleNum_;
			randSeed_ = other.randSeed_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public MonsterBuilderRequiredData Clone()
		{
			return new MonsterBuilderRequiredData(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((MonsterBuilderRequiredData)(this)).Equals((MonsterBuilderRequiredData)(other as MonsterBuilderRequiredData));
		}

		[DebuggerNonUserCode]
		public bool Equals(MonsterBuilderRequiredData other)
		{
			int num = ((other == null) ? 5 : 10);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((MonsterBuilderRequiredData)(this)).Difficulty == ((MonsterBuilderRequiredData)(other)).Difficulty) ? 1 : 11);
					break;
				case 9:
					num = ((((MonsterBuilderRequiredData)(this)).DungeonId != ((MonsterBuilderRequiredData)(other)).DungeonId) ? 12 : 0);
					break;
				case 1:
					num = ((((MonsterBuilderRequiredData)(this)).CalcSuppressFc != ((MonsterBuilderRequiredData)(other)).CalcSuppressFc) ? 8 : 6);
					break;
				case 8:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)(0) != 0;
				case 6:
					num = ((((MonsterBuilderRequiredData)(this)).EnterRoleNum == ((MonsterBuilderRequiredData)(other)).EnterRoleNum) ? 7 : 3);
					break;
				case 7:
					num = ((((MonsterBuilderRequiredData)(this)).RandSeed == ((MonsterBuilderRequiredData)(other)).RandSeed) ? 2 : 13);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 10:
					num = ((other == this) ? 4 : 9);
					break;
				case 2:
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
					if (((MonsterBuilderRequiredData)(this)).RandSeed != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0159;
				case 4:
					num2 ^= ((MonsterBuilderRequiredData)(this)).Difficulty.GetHashCode();
					goto IL_0185;
				case 11:
					num2 ^= ((MonsterBuilderRequiredData)(this)).DungeonId.GetHashCode();
					goto IL_003e;
				case 0:
					if (((MonsterBuilderRequiredData)(this)).EnterRoleNum != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0190;
				default:
					num2 = 1;
					if (((MonsterBuilderRequiredData)(this)).DungeonId != 0)
					{
						num = 11;
						continue;
					}
					goto IL_003e;
				case 5:
					if (((MonsterBuilderRequiredData)(this)).CalcSuppressFc != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0125;
				case 3:
					num2 = ExprUtility.Xor((num2), (((MonsterBuilderRequiredData)(this)).RandSeed.GetHashCode()));
					goto IL_0159;
				case 8:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 9:
					num2 = ExprUtility.Xor((num2), (((MonsterBuilderRequiredData)(this)).CalcSuppressFc.GetHashCode()));
					goto IL_0125;
				case 1:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 10:
					num2 ^= ((MonsterBuilderRequiredData)(this)).EnterRoleNum.GetHashCode();
					goto IL_0190;
				case 6:
					{
						if (((MonsterBuilderRequiredData)(this)).Difficulty != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0185;
					}
					IL_003e:
					num = 6;
					continue;
					IL_0185:
					num = 5;
					continue;
					IL_0125:
					num = 0;
					continue;
					IL_0159:
					num = 1;
					continue;
					IL_0190:
					num = 2;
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
						goto __obf_state_136_default;
			__obf_state_136_5:
				if (((MonsterBuilderRequiredData)(this)).Difficulty != 0)
				{
					goto __obf_state_136_3;
				}
				goto IL_00a8;
			__obf_state_136_default:
				if (((MonsterBuilderRequiredData)(this)).DungeonId != 0)
				{
					goto __obf_state_136_0;
				}
				goto IL_01c0;
			__obf_state_136_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((MonsterBuilderRequiredData)(this)).EnterRoleNum));
				goto IL_0148;
			__obf_state_136_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((MonsterBuilderRequiredData)(this)).DungeonId));
				goto IL_01c0;
			__obf_state_136_7:
				if (_unknownFields != null)
				{
					goto __obf_state_136_2;
				}
				return;
			__obf_state_136_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((MonsterBuilderRequiredData)(this)).RandSeed));
				goto IL_010f;
			__obf_state_136_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((MonsterBuilderRequiredData)(this)).CalcSuppressFc));
				goto IL_009d;
			__obf_state_136_8:
				if (((MonsterBuilderRequiredData)(this)).CalcSuppressFc != 0)
				{
					goto __obf_state_136_1;
				}
				goto IL_009d;
			__obf_state_136_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_136_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((MonsterBuilderRequiredData)(this)).Difficulty));
				goto IL_00a8;
			__obf_state_136_4:
				if (((MonsterBuilderRequiredData)(this)).RandSeed != 0)
				{
					goto __obf_state_136_11;
				}
				goto IL_010f;
			__obf_state_136_6:
				{
					if (((MonsterBuilderRequiredData)(this)).EnterRoleNum != 0)
					{
						goto __obf_state_136_9;
					}
					goto IL_0148;
				}
			IL_00a8:
				goto __obf_state_136_8;
			IL_01c0:
				goto __obf_state_136_5;
			IL_009d:
				goto __obf_state_136_6;
			IL_010f:
				goto __obf_state_136_7;
			IL_0148:
				goto __obf_state_136_4;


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
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((MonsterBuilderRequiredData)(this)).EnterRoleNum));
					goto IL_012c;
				case 5:
					if (((MonsterBuilderRequiredData)(this)).EnterRoleNum != 0)
					{
						num = 4;
						continue;
					}
					goto IL_012c;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 6:
					if (((MonsterBuilderRequiredData)(this)).Difficulty != 0)
					{
						num = 9;
						continue;
					}
					goto IL_01a0;
				case 7:
					if (((MonsterBuilderRequiredData)(this)).CalcSuppressFc != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00f1;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 10:
					if (((MonsterBuilderRequiredData)(this)).RandSeed != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00b9;
				case 9:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((MonsterBuilderRequiredData)(this)).Difficulty))));
					goto IL_01a0;
				case 8:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((MonsterBuilderRequiredData)(this)).DungeonId))));
					goto IL_0218;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((MonsterBuilderRequiredData)(this)).RandSeed))));
					goto IL_00b9;
				case 11:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((MonsterBuilderRequiredData)(this)).CalcSuppressFc))));
					goto IL_00f1;
				default:
					{
						num2 = 0;
						if (((MonsterBuilderRequiredData)(this)).DungeonId != 0)
						{
							num = 8;
							continue;
						}
						goto IL_0218;
					}
					IL_01a0:
					num = 7;
					continue;
					IL_0218:
					num = 6;
					continue;
					IL_00b9:
					num = 0;
					continue;
					IL_012c:
					num = 10;
					continue;
					IL_00f1:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(MonsterBuilderRequiredData other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_137_default;
			__obf_state_137_4:
				((MonsterBuilderRequiredData)(this)).Difficulty = (((MonsterBuilderRequiredData)(other)).Difficulty);
				goto IL_00e4;
			__obf_state_137_7:
				if (((MonsterBuilderRequiredData)(other)).Difficulty != 0)
				{
					goto __obf_state_137_4;
				}
				goto IL_00e4;
			__obf_state_137_6:
				((MonsterBuilderRequiredData)(this)).DungeonId = (((MonsterBuilderRequiredData)(other)).DungeonId);
				goto IL_0094;
			__obf_state_137_8:
				((MonsterBuilderRequiredData)(this)).EnterRoleNum = (((MonsterBuilderRequiredData)(other)).EnterRoleNum);
				goto IL_00bc;
			__obf_state_137_default:
				if (((MonsterBuilderRequiredData)(other)).DungeonId != 0)
				{
					goto __obf_state_137_6;
				}
				goto IL_0094;
			__obf_state_137_2:
				if (((MonsterBuilderRequiredData)(other)).RandSeed != 0)
				{
					goto __obf_state_137_1;
				}
				goto IL_00ef;
			__obf_state_137_10:
				if (((MonsterBuilderRequiredData)(other)).EnterRoleNum != 0)
				{
					goto __obf_state_137_8;
				}
				goto IL_00bc;
			__obf_state_137_5:
				((MonsterBuilderRequiredData)(this)).CalcSuppressFc = (((MonsterBuilderRequiredData)(other)).CalcSuppressFc);
				goto IL_00d9;
			__obf_state_137_1:
				((MonsterBuilderRequiredData)(this)).RandSeed = (((MonsterBuilderRequiredData)(other)).RandSeed);
				goto IL_00ef;
			__obf_state_137_3:
				if (((MonsterBuilderRequiredData)(other)).CalcSuppressFc != 0)
				{
					goto __obf_state_137_5;
				}
				goto IL_00d9;
			__obf_state_137_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0094:
				goto __obf_state_137_7;
			IL_00d9:
				goto __obf_state_137_10;
			IL_00e4:
				goto __obf_state_137_3;
			IL_00ef:
				goto __obf_state_137_0;
			IL_00bc:
				goto __obf_state_137_2;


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
					case 7:
						((MonsterBuilderRequiredData)(this)).RandSeed = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 == (uint)32) ? 11 : 6);
						continue;
					case 6:
						if (num2 != (uint)ExprUtility.Add((878968331), (-878968291)))
						{
							goto IL_00b6;
						}
						num = 7;
						continue;
					case 12:
						((MonsterBuilderRequiredData)(this)).Difficulty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						num = ((num2 != (uint)(24)) ? 0 : 4);
						continue;
					case 4:
						((MonsterBuilderRequiredData)(this)).CalcSuppressFc = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if (num2 != (uint)16)
						{
							goto IL_00b6;
						}
						num = 12;
						continue;
					case 11:
						((MonsterBuilderRequiredData)(this)).EnterRoleNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((MonsterBuilderRequiredData)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						num = ((num2 != (uint)8) ? 2 : 3);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 9;
							continue;
						}
						return;
					default:
						num = ((num2 <= (uint)16) ? 10 : 8);
						continue;
					case 5:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_00b6:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
