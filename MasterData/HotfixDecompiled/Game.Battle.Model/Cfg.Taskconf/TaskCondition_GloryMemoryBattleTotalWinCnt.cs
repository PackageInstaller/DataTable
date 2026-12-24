namespace Cfg.Taskconf
{
	public sealed class TaskCondition_GloryMemoryBattleTotalWinCnt : IMessage<TaskCondition_GloryMemoryBattleTotalWinCnt>, IMessage, IEquatable<TaskCondition_GloryMemoryBattleTotalWinCnt>, IDeepCloneable<TaskCondition_GloryMemoryBattleTotalWinCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_GloryMemoryBattleTotalWinCnt> _parser = new MessageParser<TaskCondition_GloryMemoryBattleTotalWinCnt>(() => new TaskCondition_GloryMemoryBattleTotalWinCnt());

		private UnknownFieldSet _unknownFields;

		public const int DungeonTypeFieldNumber = 1;

		private int dungeonType_;

		public const int TeamIdFieldNumber = 2;

		private int teamId_;

		public const int IpIdFieldNumber = 3;

		private global::Cfg.IpCharacter.IPCharacterEnum ipId_;

		public const int CntFieldNumber = 4;

		private int cnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_GloryMemoryBattleTotalWinCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[56];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt.Descriptor;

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
		public int TeamId
		{
			get
			{
				return teamId_;
			}
			set
			{
				teamId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Cnt
		{
			get
			{
				return cnt_;
			}
			set
			{
				cnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryBattleTotalWinCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryBattleTotalWinCnt(TaskCondition_GloryMemoryBattleTotalWinCnt other)
			: this()
		{
			dungeonType_ = other.dungeonType_;
			teamId_ = other.teamId_;
			ipId_ = other.ipId_;
			cnt_ = other.cnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryBattleTotalWinCnt Clone()
		{
			return new TaskCondition_GloryMemoryBattleTotalWinCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Equals((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(other as TaskCondition_GloryMemoryBattleTotalWinCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_GloryMemoryBattleTotalWinCnt other)
		{
			int num = ((other != null) ? 9 : 7);
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)(1) != 0;
				case 9:
					num = ((other == this) ? 8 : 3);
					break;
				case 6:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Cnt != ((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(other)).Cnt) ? 10 : 2);
					break;
				case 5:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).DungeonType == ((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(other)).DungeonType) ? 11 : 6);
					break;
				case 4:
					num = ((((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).IpId != ((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(other)).IpId) ? 5 : 0);
					break;
				case 10:
					return (byte)(0) != 0;
				case 11:
					num = ((((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).TeamId == ((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(other)).TeamId) ? 4 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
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
				case 8:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).IpId.GetHashCode()));
					goto IL_00f7;
				case 4:
					num2 ^= ((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).DungeonType.GetHashCode();
					goto IL_008b;
				case 1:
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).TeamId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_018f;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 7:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 9:
					num2 ^= ((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).TeamId.GetHashCode();
					goto IL_018f;
				case 5:
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 8;
						continue;
					}
					goto IL_00f7;
				case 2:
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Cnt != 0)
					{
						num = 6;
						continue;
					}
					goto IL_011c;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).DungeonType != 0)
					{
						num = 4;
						continue;
					}
					goto IL_008b;
				case 6:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Cnt.GetHashCode()));
						goto IL_011c;
					}
					IL_018f:
					num = 5;
					continue;
					IL_011c:
					num = 7;
					continue;
					IL_008b:
					num = 1;
					continue;
					IL_00f7:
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
						goto __obf_state_143_default;
			__obf_state_143_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).IpId));
				goto IL_0187;
			__obf_state_143_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Cnt));
				goto IL_0082;
			__obf_state_143_0:
				if (_unknownFields != null)
				{
					goto __obf_state_143_9;
				}
				return;
			__obf_state_143_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).TeamId));
				goto IL_0124;
			__obf_state_143_2:
				if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Cnt != 0)
				{
					goto __obf_state_143_6;
				}
				goto IL_0082;
			__obf_state_143_5:
				if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).TeamId != 0)
				{
					goto __obf_state_143_8;
				}
				goto IL_0124;
			__obf_state_143_4:
				if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_143_7;
				}
				goto IL_0187;
			__obf_state_143_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).DungeonType));
				goto IL_01a4;
			__obf_state_143_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_143_default:
				{
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).DungeonType != 0)
					{
						goto __obf_state_143_1;
					}
					goto IL_01a4;
				}
			IL_0187:
				goto __obf_state_143_2;
			IL_01a4:
				goto __obf_state_143_5;
			IL_0082:
				goto __obf_state_143_0;
			IL_0124:
				goto __obf_state_143_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Cnt))));
					goto IL_0070;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).TeamId))));
					goto IL_012c;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).IpId));
					goto IL_0137;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).DungeonType != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01a9;
				case 6:
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Cnt != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0070;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).DungeonType))));
					goto IL_01a9;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).TeamId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_012c;
				case 0:
					{
						if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
						{
							num = 9;
							continue;
						}
						goto IL_0137;
					}
					IL_0070:
					num = 1;
					continue;
					IL_012c:
					num = 0;
					continue;
					IL_01a9:
					num = 2;
					continue;
					IL_0137:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_GloryMemoryBattleTotalWinCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_144_default;
			__obf_state_144_4:
				if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_144_7;
				}
				goto IL_0077;
			__obf_state_144_default:
				if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(other)).DungeonType != 0)
				{
					goto __obf_state_144_0;
				}
				goto IL_005d;
			__obf_state_144_8:
				if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(other)).Cnt != 0)
				{
					goto __obf_state_144_6;
				}
				goto IL_0088;
			__obf_state_144_0:
				((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).DungeonType = (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(other)).DungeonType);
				goto IL_005d;
			__obf_state_144_1:
				if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(other)).TeamId != 0)
				{
					goto __obf_state_144_2;
				}
				goto IL_00c5;
			__obf_state_144_2:
				((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).TeamId = (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(other)).TeamId);
				goto IL_00c5;
			__obf_state_144_7:
				((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(other)).IpId);
				goto IL_0077;
			__obf_state_144_6:
				((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(other)).Cnt);
				goto IL_0088;
			__obf_state_144_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005d:
				goto __obf_state_144_1;
			IL_00c5:
				goto __obf_state_144_4;
			IL_0088:
				goto __obf_state_144_5;
			IL_0077:
				goto __obf_state_144_8;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 1:
						if (num2 != (uint)16)
						{
							goto IL_0082;
						}
						num = 2;
						continue;
					case 2:
						((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).TeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 != (uint)(24)) ? 4 : 8);
						continue;
					case 0:
						((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).DungeonType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 10;
						continue;
					case 6:
						num = ((num2 == (uint)8) ? 9 : 1);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if (num2 == (uint)32)
						{
							num = 0;
							continue;
						}
						goto IL_0082;
					case 8:
						((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						{
							num = ((num2 <= (uint)16) ? 6 : 3);
							continue;
						}
						IL_0082:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
