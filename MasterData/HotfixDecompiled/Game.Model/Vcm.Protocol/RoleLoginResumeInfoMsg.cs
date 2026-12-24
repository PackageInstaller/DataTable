namespace Vcm.Protocol
{
	public sealed class RoleLoginResumeInfoMsg : IMessage<RoleLoginResumeInfoMsg>, IMessage, IEquatable<RoleLoginResumeInfoMsg>, IDeepCloneable<RoleLoginResumeInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<RoleLoginResumeInfoMsg> _parser = new MessageParser<RoleLoginResumeInfoMsg>(() => new RoleLoginResumeInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int DungeonIdFieldNumber = 1;

		private int dungeonId_;

		public const int DungeonBattleIdFieldNumber = 2;

		private int dungeonBattleId_;

		public const int DungeonTypeFieldNumber = 3;

		private int dungeonType_;

		public const int DungeonStateFieldNumber = 4;

		private int dungeonState_;

		[DebuggerNonUserCode]
		public static MessageParser<RoleLoginResumeInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[79];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => RoleLoginResumeInfoMsg.Descriptor;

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
		public int DungeonBattleId
		{
			get
			{
				return dungeonBattleId_;
			}
			set
			{
				dungeonBattleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DungeonType
		{
			get
			{
				return dungeonType_;
			}
			set
			{
				dungeonType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DungeonState
		{
			get
			{
				return dungeonState_;
			}
			set
			{
				dungeonState_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RoleLoginResumeInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public RoleLoginResumeInfoMsg(RoleLoginResumeInfoMsg other)
			: this()
		{
			dungeonId_ = other.dungeonId_;
			dungeonBattleId_ = other.dungeonBattleId_;
			dungeonType_ = other.dungeonType_;
			dungeonState_ = other.dungeonState_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public RoleLoginResumeInfoMsg Clone()
		{
			return new RoleLoginResumeInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((RoleLoginResumeInfoMsg)(this)).Equals((RoleLoginResumeInfoMsg)(other as RoleLoginResumeInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(RoleLoginResumeInfoMsg other)
		{
			int num = ((other != null) ? 5 : 0);
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)(1) != 0;
				case 5:
					num = ((other == this) ? 9 : 2);
					break;
				case 6:
					num = ((((RoleLoginResumeInfoMsg)(this)).DungeonState == ((RoleLoginResumeInfoMsg)(other)).DungeonState) ? 3 : 8);
					break;
				case 2:
					num = ((((RoleLoginResumeInfoMsg)(this)).DungeonId == ((RoleLoginResumeInfoMsg)(other)).DungeonId) ? 7 : 11);
					break;
				case 11:
					return (byte)(0) != 0;
				case 1:
					num = ((((RoleLoginResumeInfoMsg)(this)).DungeonType == ((RoleLoginResumeInfoMsg)(other)).DungeonType) ? 6 : 4);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((RoleLoginResumeInfoMsg)(this)).DungeonBattleId == ((RoleLoginResumeInfoMsg)(other)).DungeonBattleId) ? 1 : 10);
					break;
				case 8:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 0:
					if (((RoleLoginResumeInfoMsg)(this)).DungeonType != 0)
					{
						num = 8;
						continue;
					}
					goto IL_016d;
				case 1:
					if (((RoleLoginResumeInfoMsg)(this)).DungeonBattleId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_006c;
				case 4:
					if (((RoleLoginResumeInfoMsg)(this)).DungeonState != 0)
					{
						num = 3;
						continue;
					}
					goto IL_004c;
				case 3:
					num2 ^= ((RoleLoginResumeInfoMsg)(this)).DungeonState.GetHashCode();
					goto IL_004c;
				case 9:
					num2 ^= ((RoleLoginResumeInfoMsg)(this)).DungeonBattleId.GetHashCode();
					goto IL_006c;
				case 2:
					num2 = ExprUtility.Xor((num2), (((RoleLoginResumeInfoMsg)(this)).DungeonId.GetHashCode()));
					goto IL_014a;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((RoleLoginResumeInfoMsg)(this)).DungeonId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_014a;
				case 8:
					{
						num2 ^= ((RoleLoginResumeInfoMsg)(this)).DungeonType.GetHashCode();
						goto IL_016d;
					}
					IL_014a:
					num = 1;
					continue;
					IL_016d:
					num = 4;
					continue;
					IL_004c:
					num = 7;
					continue;
					IL_006c:
					num = 0;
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
						goto __obf_state_167_default;
			__obf_state_167_4:
				if (((RoleLoginResumeInfoMsg)(this)).DungeonState != 0)
				{
					goto __obf_state_167_9;
				}
				goto IL_01ad;
			__obf_state_167_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RoleLoginResumeInfoMsg)(this)).DungeonType));
				goto IL_0177;
			__obf_state_167_5:
				if (((RoleLoginResumeInfoMsg)(this)).DungeonType != 0)
				{
					goto __obf_state_167_7;
				}
				goto IL_0177;
			__obf_state_167_2:
				if (((RoleLoginResumeInfoMsg)(this)).DungeonBattleId != 0)
				{
					goto __obf_state_167_8;
				}
				goto IL_0049;
			__obf_state_167_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_167_0:
				if (_unknownFields != null)
				{
					goto __obf_state_167_1;
				}
				return;
			__obf_state_167_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RoleLoginResumeInfoMsg)(this)).DungeonState));
				goto IL_01ad;
			__obf_state_167_default:
				if (((RoleLoginResumeInfoMsg)(this)).DungeonId != 0)
				{
					goto __obf_state_167_6;
				}
				goto IL_0039;
			__obf_state_167_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RoleLoginResumeInfoMsg)(this)).DungeonBattleId));
				goto IL_0049;
			__obf_state_167_6:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RoleLoginResumeInfoMsg)(this)).DungeonId));
					goto IL_0039;
				}
			IL_0039:
				goto __obf_state_167_2;
			IL_0177:
				goto __obf_state_167_4;
			IL_0049:
				goto __obf_state_167_5;
			IL_01ad:
				goto __obf_state_167_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((RoleLoginResumeInfoMsg)(this)).DungeonType));
					goto IL_00b6;
				case 4:
					if (((RoleLoginResumeInfoMsg)(this)).DungeonState != 0)
					{
						num = 8;
						continue;
					}
					goto IL_01c2;
				case 8:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((RoleLoginResumeInfoMsg)(this)).DungeonState))));
					goto IL_01c2;
				case 6:
					if (((RoleLoginResumeInfoMsg)(this)).DungeonType != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00b6;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((RoleLoginResumeInfoMsg)(this)).DungeonId));
					goto IL_0067;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((RoleLoginResumeInfoMsg)(this)).DungeonId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0067;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((RoleLoginResumeInfoMsg)(this)).DungeonBattleId));
					goto IL_01aa;
				case 5:
					if (((RoleLoginResumeInfoMsg)(this)).DungeonBattleId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_01aa;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_00b6:
					num = 4;
					continue;
					IL_01aa:
					num = 6;
					continue;
					IL_01c2:
					num = 1;
					continue;
					IL_0067:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(RoleLoginResumeInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_168_default;
			__obf_state_168_default:
				if (((RoleLoginResumeInfoMsg)(other)).DungeonId != 0)
				{
					goto __obf_state_168_6;
				}
				goto IL_00ed;
			__obf_state_168_3:
				if (((RoleLoginResumeInfoMsg)(other)).DungeonType != 0)
				{
					goto __obf_state_168_2;
				}
				goto IL_013d;
			__obf_state_168_0:
				((RoleLoginResumeInfoMsg)(this)).DungeonState = (((RoleLoginResumeInfoMsg)(other)).DungeonState);
				goto IL_0103;
			__obf_state_168_6:
				((RoleLoginResumeInfoMsg)(this)).DungeonId = (((RoleLoginResumeInfoMsg)(other)).DungeonId);
				goto IL_00ed;
			__obf_state_168_8:
				((RoleLoginResumeInfoMsg)(this)).DungeonBattleId = (((RoleLoginResumeInfoMsg)(other)).DungeonBattleId);
				goto IL_00c2;
			__obf_state_168_2:
				((RoleLoginResumeInfoMsg)(this)).DungeonType = (((RoleLoginResumeInfoMsg)(other)).DungeonType);
				goto IL_013d;
			__obf_state_168_1:
				if (((RoleLoginResumeInfoMsg)(other)).DungeonState != 0)
				{
					goto __obf_state_168_0;
				}
				goto IL_0103;
			__obf_state_168_7:
				if (((RoleLoginResumeInfoMsg)(other)).DungeonBattleId != 0)
				{
					goto __obf_state_168_8;
				}
				goto IL_00c2;
			__obf_state_168_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_013d:
				goto __obf_state_168_1;
			IL_00c2:
				goto __obf_state_168_3;
			IL_0103:
				goto __obf_state_168_4;
			IL_00ed:
				goto __obf_state_168_7;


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
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 7;
						continue;
					case 8:
						((RoleLoginResumeInfoMsg)(this)).DungeonType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if (num2 != (uint)16)
						{
							goto IL_003f;
						}
						num = 2;
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 <= (uint)16) ? 0 : 10);
						continue;
					case 6:
						if (num2 != (uint)32)
						{
							goto IL_003f;
						}
						num = 3;
						continue;
					case 3:
						((RoleLoginResumeInfoMsg)(this)).DungeonState = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						num = ((num2 == (uint)(24)) ? 8 : 6);
						continue;
					case 2:
						((RoleLoginResumeInfoMsg)(this)).DungeonBattleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((RoleLoginResumeInfoMsg)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						{
							num = ((num2 != (uint)8) ? 1 : 9);
							continue;
						}
						IL_003f:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
