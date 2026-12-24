namespace Cfg.Task
{
	public sealed class TaskCondition_BattleHealthAmount : IMessage<TaskCondition_BattleHealthAmount>, IMessage, IEquatable<TaskCondition_BattleHealthAmount>, IDeepCloneable<TaskCondition_BattleHealthAmount>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_BattleHealthAmount> _parser = new MessageParser<TaskCondition_BattleHealthAmount>(() => new TaskCondition_BattleHealthAmount());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int HealthAmountFieldNumber = 2;

		private int healthAmount_;

		public const int DungeonIdFieldNumber = 3;

		private int dungeonId_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_BattleHealthAmount> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[43];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_BattleHealthAmount.Descriptor;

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
		public int HealthAmount
		{
			get
			{
				return healthAmount_;
			}
			set
			{
				healthAmount_ = value;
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
		public TaskCondition_BattleHealthAmount()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleHealthAmount(TaskCondition_BattleHealthAmount other)
			: this()
		{
			cnt_ = other.cnt_;
			healthAmount_ = other.healthAmount_;
			dungeonId_ = other.dungeonId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleHealthAmount Clone()
		{
			return new TaskCondition_BattleHealthAmount(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).Equals((Cfg.Task.TaskCondition_BattleHealthAmount)(other as TaskCondition_BattleHealthAmount));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleHealthAmount other)
		{
			int num = ((other == null) ? 9 : 5);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).Cnt != ((Cfg.Task.TaskCondition_BattleHealthAmount)(other)).Cnt) ? 7 : 3);
					break;
				case 5:
					num = ((other != this) ? 8 : 4);
					break;
				case 2:
					num = ((((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).DungeonId == ((Cfg.Task.TaskCondition_BattleHealthAmount)(other)).DungeonId) ? 1 : 0);
					break;
				case 3:
					num = ((((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).HealthAmount == ((Cfg.Task.TaskCondition_BattleHealthAmount)(other)).HealthAmount) ? 2 : 6);
					break;
				case 4:
					return (byte)(1) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 1:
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
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).Cnt != 0)
					{
						num = 6;
						continue;
					}
					goto IL_002e;
				case 6:
					num2 ^= ((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).Cnt.GetHashCode();
					goto IL_002e;
				case 0:
					num2 ^= ((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).DungeonId.GetHashCode();
					goto IL_0069;
				case 4:
					num2 ^= ((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).HealthAmount.GetHashCode();
					goto IL_0061;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					if (((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).HealthAmount != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0061;
				case 1:
					{
						if (((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).DungeonId != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0069;
					}
					IL_002e:
					num = 2;
					continue;
					IL_0061:
					num = 1;
					continue;
					IL_0069:
					num = 5;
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
						goto __obf_state_326_default;
			__obf_state_326_default:
				if (((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).Cnt != 0)
				{
					goto __obf_state_326_0;
				}
				goto IL_00dc;
			__obf_state_326_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_326_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).Cnt));
				goto IL_00dc;
			__obf_state_326_1:
				if (_unknownFields != null)
				{
					goto __obf_state_326_3;
				}
				return;
			__obf_state_326_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).HealthAmount));
				goto IL_00a9;
			__obf_state_326_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).DungeonId));
				goto IL_00e7;
			__obf_state_326_6:
				if (((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).HealthAmount != 0)
				{
					goto __obf_state_326_2;
				}
				goto IL_00a9;
			__obf_state_326_4:
				{
					if (((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).DungeonId != 0)
					{
						goto __obf_state_326_5;
					}
					goto IL_00e7;
				}
			IL_00e7:
				goto __obf_state_326_1;
			IL_00a9:
				goto __obf_state_326_4;
			IL_00dc:
				goto __obf_state_326_6;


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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_007c;
				case 7:
					if (((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).DungeonId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_011b;
				case 0:
					if (((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).HealthAmount != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0110;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).Cnt))));
					goto IL_007c;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).DungeonId))))));
					goto IL_011b;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).HealthAmount))));
					goto IL_0110;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_011b:
					num = 1;
					continue;
					IL_0110:
					num = 7;
					continue;
					IL_007c:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_BattleHealthAmount other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_327_default;
			__obf_state_327_1:
				((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).DungeonId = (((Cfg.Task.TaskCondition_BattleHealthAmount)(other)).DungeonId);
				goto IL_005e;
			__obf_state_327_4:
				if (((Cfg.Task.TaskCondition_BattleHealthAmount)(other)).HealthAmount != 0)
				{
					goto __obf_state_327_5;
				}
				goto IL_00ce;
			__obf_state_327_default:
				if (((Cfg.Task.TaskCondition_BattleHealthAmount)(other)).Cnt != 0)
				{
					goto __obf_state_327_2;
				}
				goto IL_00e4;
			__obf_state_327_2:
				((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).Cnt = (((Cfg.Task.TaskCondition_BattleHealthAmount)(other)).Cnt);
				goto IL_00e4;
			__obf_state_327_5:
				((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).HealthAmount = (((Cfg.Task.TaskCondition_BattleHealthAmount)(other)).HealthAmount);
				goto IL_00ce;
			__obf_state_327_3:
				if (((Cfg.Task.TaskCondition_BattleHealthAmount)(other)).DungeonId != 0)
				{
					goto __obf_state_327_1;
				}
				goto IL_005e;
			__obf_state_327_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00ce:
				goto __obf_state_327_3;
			IL_00e4:
				goto __obf_state_327_4;
			IL_005e:
				goto __obf_state_327_6;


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
					case 3:
						num = ((num2 == (uint)(24)) ? 6 : 0);
						continue;
					case 6:
						((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 7;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)8) ? 1 : 4);
						continue;
					case 1:
						num = ((num2 != (uint)16) ? 3 : 5);
						continue;
					case 5:
						((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).HealthAmount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((Cfg.Task.TaskCondition_BattleHealthAmount)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
