namespace Cfg.Taskconf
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[39];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_BattleHealthAmount.Descriptor;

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
			return ((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).Equals((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(other as TaskCondition_BattleHealthAmount));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleHealthAmount other)
		{
			int num = ((other != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(1) != 0;
				case 7:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).HealthAmount != ((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(other)).HealthAmount) ? 7 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).DungeonId != ((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(other)).DungeonId) ? 9 : 3);
					break;
				case 6:
					num = ((((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).Cnt != ((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(other)).Cnt) ? 0 : 8);
					break;
				case 2:
					num = ((other != this) ? 6 : 4);
					break;
				case 3:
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
				case 3:
					if (((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).DungeonId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00bb;
				case 0:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).DungeonId.GetHashCode();
					goto IL_00bb;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					if (((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).HealthAmount != 0)
					{
						num = 1;
						continue;
					}
					goto IL_010a;
				case 5:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).Cnt.GetHashCode();
					goto IL_00d1;
				case 6:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).HealthAmount.GetHashCode();
					goto IL_010a;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).Cnt != 0)
						{
							num = 5;
							continue;
						}
						goto IL_00d1;
					}
					IL_00d1:
					num = 2;
					continue;
					IL_00bb:
					num = 6;
					continue;
					IL_010a:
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
						goto __obf_state_115_default;
			__obf_state_115_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).Cnt));
				goto IL_0080;
			__obf_state_115_4:
				if (((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).DungeonId != 0)
				{
					goto __obf_state_115_0;
				}
				goto IL_008b;
			__obf_state_115_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_115_6:
				if (_unknownFields != null)
				{
					goto __obf_state_115_3;
				}
				return;
			__obf_state_115_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).HealthAmount));
				goto IL_0078;
			__obf_state_115_1:
				if (((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).HealthAmount != 0)
				{
					goto __obf_state_115_2;
				}
				goto IL_0078;
			__obf_state_115_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).DungeonId));
				goto IL_008b;
			__obf_state_115_default:
				{
					if (((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).Cnt != 0)
					{
						goto __obf_state_115_5;
					}
					goto IL_0080;
				}
			IL_0080:
				goto __obf_state_115_1;
			IL_008b:
				goto __obf_state_115_6;
			IL_0078:
				goto __obf_state_115_4;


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
				case 5:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					if (((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).DungeonId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00d6;
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).Cnt))));
					goto IL_003e;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_003e;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).HealthAmount))));
					goto IL_00e1;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).DungeonId));
					goto IL_00d6;
				case 4:
					{
						if (((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).HealthAmount != 0)
						{
							num = 1;
							continue;
						}
						goto IL_00e1;
					}
					IL_00d6:
					num = 5;
					continue;
					IL_00e1:
					num = 7;
					continue;
					IL_003e:
					num = 4;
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
						goto __obf_state_116_default;
			__obf_state_116_default:
				if (((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(other)).Cnt != 0)
				{
					goto __obf_state_116_1;
				}
				goto IL_00c5;
			__obf_state_116_2:
				if (((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(other)).HealthAmount != 0)
				{
					goto __obf_state_116_0;
				}
				goto IL_002f;
			__obf_state_116_5:
				((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).DungeonId = (((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(other)).DungeonId);
				goto IL_0057;
			__obf_state_116_1:
				((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(other)).Cnt);
				goto IL_00c5;
			__obf_state_116_4:
				if (((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(other)).DungeonId != 0)
				{
					goto __obf_state_116_5;
				}
				goto IL_0057;
			__obf_state_116_0:
				((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).HealthAmount = (((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(other)).HealthAmount);
				goto IL_002f;
			__obf_state_116_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0057:
				goto __obf_state_116_3;
			IL_00c5:
				goto __obf_state_116_2;
			IL_002f:
				goto __obf_state_116_4;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 7;
						continue;
					case 6:
						((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 != (uint)(24)) ? 4 : 6);
						continue;
					case 2:
						((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(this)).HealthAmount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 != (uint)16) ? 3 : 2);
						continue;
					default:
						num = ((num2 != (uint)8) ? 5 : 1);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
