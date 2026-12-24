namespace Cfg.Task
{
	public sealed class TaskCondition_GloryMemoryBattleContinueWinCnt : IMessage<TaskCondition_GloryMemoryBattleContinueWinCnt>, IMessage, IEquatable<TaskCondition_GloryMemoryBattleContinueWinCnt>, IDeepCloneable<TaskCondition_GloryMemoryBattleContinueWinCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_GloryMemoryBattleContinueWinCnt> _parser = new MessageParser<TaskCondition_GloryMemoryBattleContinueWinCnt>(() => new TaskCondition_GloryMemoryBattleContinueWinCnt());

		private UnknownFieldSet _unknownFields;

		public const int DungeonTypeFieldNumber = 1;

		private int dungeonType_;

		public const int IpIdFieldNumber = 2;

		private int ipId_;

		public const int CntFieldNumber = 3;

		private int cnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_GloryMemoryBattleContinueWinCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[57];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt.Descriptor;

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
		public int IpId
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
			return ((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).Equals((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(other as TaskCondition_GloryMemoryBattleContinueWinCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_GloryMemoryBattleContinueWinCnt other)
		{
			int num = ((other == null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
					num = ((((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).DungeonType == ((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(other)).DungeonType) ? 0 : 1);
					break;
				case 7:
					num = ((((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).Cnt == ((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(other)).Cnt) ? 9 : 4);
					break;
				case 4:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 3 : 8);
					break;
				case 0:
					num = ((((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).IpId == ((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(other)).IpId) ? 7 : 6);
					break;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 ^= ((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).DungeonType.GetHashCode();
					goto IL_00c4;
				case 5:
					num2 ^= ((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).IpId.GetHashCode();
					goto IL_0056;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).DungeonType != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00c4;
				case 4:
					if (((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).IpId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0056;
				case 3:
					if (((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).Cnt != 0)
					{
						num = 6;
						continue;
					}
					goto IL_005e;
				case 6:
					{
						num2 ^= ((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).Cnt.GetHashCode();
						goto IL_005e;
					}
					IL_005e:
					num = 7;
					continue;
					IL_00c4:
					num = 4;
					continue;
					IL_0056:
					num = 3;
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
						goto __obf_state_352_default;
			__obf_state_352_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).DungeonType));
				goto IL_00e0;
			__obf_state_352_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).IpId));
				goto IL_0031;
			__obf_state_352_6:
				if (((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).IpId != 0)
				{
					goto __obf_state_352_5;
				}
				goto IL_0031;
			__obf_state_352_default:
				if (((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).DungeonType != 0)
				{
					goto __obf_state_352_2;
				}
				goto IL_00e0;
			__obf_state_352_7:
				if (_unknownFields != null)
				{
					goto __obf_state_352_3;
				}
				return;
			__obf_state_352_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_352_1:
				if (((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).Cnt != 0)
				{
					goto __obf_state_352_0;
				}
				goto IL_00f6;
			__obf_state_352_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).Cnt));
					goto IL_00f6;
				}
			IL_00f6:
				goto __obf_state_352_7;
			IL_0031:
				goto __obf_state_352_1;
			IL_00e0:
				goto __obf_state_352_6;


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
				case 7:
					if (((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).IpId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_007e;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).Cnt));
					goto IL_00e8;
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).IpId))));
					goto IL_007e;
				default:
					num2 = 0;
					if (((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).DungeonType != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0076;
				case 3:
					if (((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00e8;
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 6:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).DungeonType))));
					goto IL_0076;
				case 4:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00e8:
					num = 5;
					continue;
					IL_007e:
					num = 3;
					continue;
					IL_0076:
					num = 7;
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
						goto __obf_state_353_default;
			__obf_state_353_6:
				((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).DungeonType = (((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(other)).DungeonType);
				goto IL_0083;
			__obf_state_353_2:
				((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).Cnt = (((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(other)).Cnt);
				goto IL_008e;
			__obf_state_353_4:
				if (((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(other)).IpId != 0)
				{
					goto __obf_state_353_3;
				}
				goto IL_00b3;
			__obf_state_353_1:
				if (((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(other)).Cnt != 0)
				{
					goto __obf_state_353_2;
				}
				goto IL_008e;
			__obf_state_353_default:
				if (((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(other)).DungeonType != 0)
				{
					goto __obf_state_353_6;
				}
				goto IL_0083;
			__obf_state_353_3:
				((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).IpId = (((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(other)).IpId);
				goto IL_00b3;
			__obf_state_353_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_008e:
				goto __obf_state_353_0;
			IL_0083:
				goto __obf_state_353_4;
			IL_00b3:
				goto __obf_state_353_1;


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
						num = ((num2 != (uint)8) ? 2 : 0);
						continue;
					case 7:
						((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 7 : 5);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						num = ((num2 == (uint)16) ? 6 : 1);
						continue;
					case 6:
						((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(this)).DungeonType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
