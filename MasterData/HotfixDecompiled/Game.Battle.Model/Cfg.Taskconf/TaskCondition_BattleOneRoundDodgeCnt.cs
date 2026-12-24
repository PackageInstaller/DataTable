namespace Cfg.Taskconf
{
	public sealed class TaskCondition_BattleOneRoundDodgeCnt : IMessage<TaskCondition_BattleOneRoundDodgeCnt>, IMessage, IEquatable<TaskCondition_BattleOneRoundDodgeCnt>, IDeepCloneable<TaskCondition_BattleOneRoundDodgeCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_BattleOneRoundDodgeCnt> _parser = new MessageParser<TaskCondition_BattleOneRoundDodgeCnt>(() => new TaskCondition_BattleOneRoundDodgeCnt());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int DungeonIdFieldNumber = 2;

		private int dungeonId_;

		public const int FieldKeyFieldNumber = 3;

		private int fieldKey_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_BattleOneRoundDodgeCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[34];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt.Descriptor;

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
		public int FieldKey
		{
			get
			{
				return fieldKey_;
			}
			set
			{
				fieldKey_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleOneRoundDodgeCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleOneRoundDodgeCnt(TaskCondition_BattleOneRoundDodgeCnt other)
			: this()
		{
			cnt_ = other.cnt_;
			dungeonId_ = other.dungeonId_;
			fieldKey_ = other.fieldKey_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleOneRoundDodgeCnt Clone()
		{
			return new TaskCondition_BattleOneRoundDodgeCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).Equals((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(other as TaskCondition_BattleOneRoundDodgeCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleOneRoundDodgeCnt other)
		{
			int num = ((other != null) ? 7 : 3);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((other == this) ? 5 : 9);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).FieldKey == ((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(other)).FieldKey) ? 4 : 0);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).DungeonId == ((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(other)).DungeonId) ? 1 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).Cnt != ((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(other)).Cnt) ? 6 : 8);
					break;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).FieldKey != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0048;
				case 5:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).Cnt.GetHashCode();
					goto IL_0078;
				case 7:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).DungeonId.GetHashCode();
					goto IL_00a0;
				case 6:
					if (((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).DungeonId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00a0;
				default:
					num2 = 1;
					if (((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).Cnt != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0078;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).FieldKey.GetHashCode()));
						goto IL_0048;
					}
					IL_0078:
					num = 6;
					continue;
					IL_00a0:
					num = 3;
					continue;
					IL_0048:
					num = 7;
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
						goto __obf_state_106_default;
			__obf_state_106_default:
				if (((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).Cnt != 0)
				{
					goto __obf_state_106_6;
				}
				goto IL_004d;
			__obf_state_106_1:
				if (((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).FieldKey != 0)
				{
					goto __obf_state_106_0;
				}
				goto IL_00bc;
			__obf_state_106_3:
				if (((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).DungeonId != 0)
				{
					goto __obf_state_106_5;
				}
				goto IL_006c;
			__obf_state_106_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_106_7:
				if (_unknownFields != null)
				{
					goto __obf_state_106_2;
				}
				return;
			__obf_state_106_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).DungeonId));
				goto IL_006c;
			__obf_state_106_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).Cnt));
				goto IL_004d;
			__obf_state_106_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).FieldKey));
					goto IL_00bc;
				}
			IL_00bc:
				goto __obf_state_106_7;
			IL_006c:
				goto __obf_state_106_1;
			IL_004d:
				goto __obf_state_106_3;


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
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).Cnt));
					goto IL_0110;
				case 6:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 7:
					if (((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).DungeonId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0081;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).DungeonId))));
					goto IL_0081;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).Cnt != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0110;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).FieldKey))));
					goto IL_0126;
				case 3:
					if (((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).FieldKey != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0126;
				case 4:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0126:
					num = 6;
					continue;
					IL_0110:
					num = 7;
					continue;
					IL_0081:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_BattleOneRoundDodgeCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_107_default;
			__obf_state_107_1:
				((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).FieldKey = (((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(other)).FieldKey);
				goto IL_0081;
			__obf_state_107_2:
				((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).DungeonId = (((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(other)).DungeonId);
				goto IL_00e6;
			__obf_state_107_default:
				if (((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(other)).Cnt != 0)
				{
					goto __obf_state_107_3;
				}
				goto IL_0051;
			__obf_state_107_3:
				((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(other)).Cnt);
				goto IL_0051;
			__obf_state_107_0:
				if (((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(other)).DungeonId != 0)
				{
					goto __obf_state_107_2;
				}
				goto IL_00e6;
			__obf_state_107_5:
				if (((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(other)).FieldKey != 0)
				{
					goto __obf_state_107_1;
				}
				goto IL_0081;
			__obf_state_107_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00e6:
				goto __obf_state_107_5;
			IL_0081:
				goto __obf_state_107_6;
			IL_0051:
				goto __obf_state_107_0;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 != (uint)8) ? 4 : 1);
						continue;
					case 7:
						((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).FieldKey = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 == (uint)16) ? 5 : 6);
						continue;
					case 1:
						((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 == (uint)(24)) ? 7 : 0);
						continue;
					case 5:
						((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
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
