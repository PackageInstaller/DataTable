namespace Cfg.Taskconf
{
	public sealed class TaskCondition_GloryMemoryBattleContinueWinCnt : IMessage<TaskCondition_GloryMemoryBattleContinueWinCnt>, IMessage, IEquatable<TaskCondition_GloryMemoryBattleContinueWinCnt>, IDeepCloneable<TaskCondition_GloryMemoryBattleContinueWinCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_GloryMemoryBattleContinueWinCnt> _parser = new MessageParser<TaskCondition_GloryMemoryBattleContinueWinCnt>(() => new TaskCondition_GloryMemoryBattleContinueWinCnt());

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
		public static MessageParser<TaskCondition_GloryMemoryBattleContinueWinCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[57];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt.Descriptor;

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
		public TaskCondition_GloryMemoryBattleContinueWinCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryBattleContinueWinCnt(TaskCondition_GloryMemoryBattleContinueWinCnt other)
			: this()
		{
			dungeonType_ = other.dungeonType_;
			teamId_ = other.teamId_;
			ipId_ = other.ipId_;
			cnt_ = other.cnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryBattleContinueWinCnt Clone()
		{
			return new TaskCondition_GloryMemoryBattleContinueWinCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).Equals((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(other as TaskCondition_GloryMemoryBattleContinueWinCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_GloryMemoryBattleContinueWinCnt other)
		{
			int num = ((other != null) ? 2 : 8);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).IpId != ((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(other)).IpId) ? 7 : 11);
					break;
				case 2:
					num = ((other == this) ? 0 : 10);
					break;
				case 6:
					num = ((((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).TeamId == ((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(other)).TeamId) ? 9 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).Cnt != ((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(other)).Cnt) ? 3 : 5);
					break;
				case 0:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				case 10:
					num = ((((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).DungeonType != ((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(other)).DungeonType) ? 4 : 6);
					break;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= ((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).Cnt.GetHashCode();
					goto IL_00e4;
				case 8:
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 3;
						continue;
					}
					goto IL_00a4;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 9:
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).TeamId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_010d;
				case 7:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00e4;
				case 3:
					num2 ^= ((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).IpId.GetHashCode();
					goto IL_00a4;
				default:
					num2 = 1;
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).DungeonType != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0039;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).DungeonType.GetHashCode()));
					goto IL_0039;
				case 2:
					{
						num2 ^= ((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).TeamId.GetHashCode();
						goto IL_010d;
					}
					IL_0039:
					num = 9;
					continue;
					IL_00e4:
					num = 7;
					continue;
					IL_00a4:
					num = 1;
					continue;
					IL_010d:
					num = 8;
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
						goto __obf_state_145_default;
			__obf_state_145_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).DungeonType));
				goto IL_0105;
			__obf_state_145_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).IpId));
				goto IL_00ad;
			__obf_state_145_5:
				if (_unknownFields != null)
				{
					goto __obf_state_145_0;
				}
				return;
			__obf_state_145_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).TeamId));
				goto IL_00e0;
			__obf_state_145_9:
				if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).TeamId != 0)
				{
					goto __obf_state_145_8;
				}
				goto IL_00e0;
			__obf_state_145_default:
				if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).DungeonType != 0)
				{
					goto __obf_state_145_3;
				}
				goto IL_0105;
			__obf_state_145_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_145_6:
				if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).Cnt != 0)
				{
					goto __obf_state_145_4;
				}
				goto IL_0110;
			__obf_state_145_7:
				if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_145_2;
				}
				goto IL_00ad;
			__obf_state_145_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).Cnt));
					goto IL_0110;
				}
			IL_0105:
				goto __obf_state_145_9;
			IL_0110:
				goto __obf_state_145_5;
			IL_00ad:
				goto __obf_state_145_6;
			IL_00e0:
				goto __obf_state_145_7;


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
				case 8:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).TeamId))));
					goto IL_013b;
				case 1:
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).Cnt != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00f8;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).IpId));
					goto IL_0051;
				case 0:
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 5;
						continue;
					}
					goto IL_0051;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).DungeonType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0151;
				case 9:
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).TeamId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_013b;
				case 2:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).Cnt));
					goto IL_00f8;
				case 3:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).DungeonType))));
						goto IL_0151;
					}
					IL_00f8:
					num = 2;
					continue;
					IL_0151:
					num = 9;
					continue;
					IL_013b:
					num = 0;
					continue;
					IL_0051:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_GloryMemoryBattleContinueWinCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_146_default;
			__obf_state_146_6:
				if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(other)).Cnt != 0)
				{
					goto __obf_state_146_8;
				}
				goto IL_00e3;
			__obf_state_146_2:
				if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(other)).TeamId != 0)
				{
					goto __obf_state_146_5;
				}
				goto IL_00b5;
			__obf_state_146_7:
				((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(other)).IpId);
				goto IL_003a;
			__obf_state_146_0:
				((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).DungeonType = (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(other)).DungeonType);
				goto IL_00fd;
			__obf_state_146_5:
				((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).TeamId = (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(other)).TeamId);
				goto IL_00b5;
			__obf_state_146_default:
				if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(other)).DungeonType != 0)
				{
					goto __obf_state_146_0;
				}
				goto IL_00fd;
			__obf_state_146_8:
				((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(other)).Cnt);
				goto IL_00e3;
			__obf_state_146_3:
				if (((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_146_7;
				}
				goto IL_003a;
			__obf_state_146_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00b5:
				goto __obf_state_146_3;
			IL_00fd:
				goto __obf_state_146_2;
			IL_003a:
				goto __obf_state_146_6;
			IL_00e3:
				goto __obf_state_146_1;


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
					default:
						num = ((num2 > (uint)16) ? 9 : 2);
						continue;
					case 7:
						((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).TeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).DungeonType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 6:
						((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if (num2 != (uint)16)
						{
							goto IL_0061;
						}
						num = 7;
						continue;
					case 10:
						((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 9:
						num = ((num2 == (uint)(24)) ? 10 : 8);
						continue;
					case 8:
						if (num2 != (uint)32)
						{
							goto IL_0061;
						}
						num = 6;
						continue;
					case 2:
						num = ((num2 == (uint)8) ? 0 : 5);
						continue;
					case 1:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0061:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
