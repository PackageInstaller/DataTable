namespace Cfg.Task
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[38];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt.Descriptor;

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
			return ((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).Equals((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(other as TaskCondition_BattleOneRoundDodgeCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleOneRoundDodgeCnt other)
		{
			int num = ((other == null) ? 1 : 8);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 9:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).FieldKey == ((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(other)).FieldKey) ? 7 : 0);
					break;
				case 3:
					num = ((((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).Cnt == ((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(other)).Cnt) ? 5 : 6);
					break;
				case 8:
					num = ((other == this) ? 4 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).DungeonId != ((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(other)).DungeonId) ? 9 : 2);
					break;
				case 7:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00b6;
				case 7:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					if (((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).FieldKey != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0067;
				case 3:
					if (((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).DungeonId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_005f;
				case 5:
					num2 ^= ((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).DungeonId.GetHashCode();
					goto IL_005f;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).FieldKey.GetHashCode();
					goto IL_0067;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).Cnt.GetHashCode()));
						goto IL_00b6;
					}
					IL_00b6:
					num = 3;
					continue;
					IL_005f:
					num = 4;
					continue;
					IL_0067:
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
						goto __obf_state_316_default;
			__obf_state_316_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).FieldKey));
				goto IL_0031;
			__obf_state_316_2:
				if (((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).FieldKey != 0)
				{
					goto __obf_state_316_6;
				}
				goto IL_0031;
			__obf_state_316_7:
				if (_unknownFields != null)
				{
					goto __obf_state_316_1;
				}
				return;
			__obf_state_316_3:
				if (((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).DungeonId != 0)
				{
					goto __obf_state_316_5;
				}
				goto IL_009b;
			__obf_state_316_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).DungeonId));
				goto IL_009b;
			__obf_state_316_default:
				if (((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).Cnt != 0)
				{
					goto __obf_state_316_0;
				}
				goto IL_00b5;
			__obf_state_316_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_316_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).Cnt));
					goto IL_00b5;
				}
			IL_00b5:
				goto __obf_state_316_3;
			IL_0031:
				goto __obf_state_316_7;
			IL_009b:
				goto __obf_state_316_2;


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
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					if (((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).DungeonId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00ad;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					if (((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).FieldKey != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0137;
				default:
					num2 = 0;
					if (((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00de;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).FieldKey));
					goto IL_0137;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).Cnt))));
					goto IL_00de;
				case 5:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).DungeonId))));
						goto IL_00ad;
					}
					IL_00de:
					num = 7;
					continue;
					IL_0137:
					num = 6;
					continue;
					IL_00ad:
					num = 2;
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
						goto __obf_state_317_default;
			__obf_state_317_3:
				if (((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(other)).FieldKey != 0)
				{
					goto __obf_state_317_1;
				}
				goto IL_0083;
			__obf_state_317_0:
				((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).DungeonId = (((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(other)).DungeonId);
				goto IL_00d4;
			__obf_state_317_6:
				if (((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(other)).DungeonId != 0)
				{
					goto __obf_state_317_0;
				}
				goto IL_00d4;
			__obf_state_317_5:
				((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).Cnt = (((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(other)).Cnt);
				goto IL_0046;
			__obf_state_317_1:
				((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).FieldKey = (((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(other)).FieldKey);
				goto IL_0083;
			__obf_state_317_default:
				if (((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(other)).Cnt != 0)
				{
					goto __obf_state_317_5;
				}
				goto IL_0046;
			__obf_state_317_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0046:
				goto __obf_state_317_6;
			IL_0083:
				goto __obf_state_317_2;
			IL_00d4:
				goto __obf_state_317_3;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 != (uint)8) ? 1 : 6);
						continue;
					case 2:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 5 : 7);
						continue;
					case 7:
						((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).FieldKey = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 == (uint)16) ? 0 : 2);
						continue;
					case 6:
						((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
