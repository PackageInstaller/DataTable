namespace Cfg.Task
{
	public sealed class TaskCondition_BattleOneHitDamageCnt : IMessage<TaskCondition_BattleOneHitDamageCnt>, IMessage, IEquatable<TaskCondition_BattleOneHitDamageCnt>, IDeepCloneable<TaskCondition_BattleOneHitDamageCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_BattleOneHitDamageCnt> _parser = new MessageParser<TaskCondition_BattleOneHitDamageCnt>(() => new TaskCondition_BattleOneHitDamageCnt());

		private UnknownFieldSet _unknownFields;

		public const int DamageFieldNumber = 1;

		private int damage_;

		public const int DungeonIdFieldNumber = 2;

		private int dungeonId_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_BattleOneHitDamageCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[39];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_BattleOneHitDamageCnt.Descriptor;

		[DebuggerNonUserCode]
		public int Damage
		{
			get
			{
				return damage_;
			}
			set
			{
				damage_ = value;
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
		public TaskCondition_BattleOneHitDamageCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleOneHitDamageCnt(TaskCondition_BattleOneHitDamageCnt other)
			: this()
		{
			damage_ = other.damage_;
			dungeonId_ = other.dungeonId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleOneHitDamageCnt Clone()
		{
			return new TaskCondition_BattleOneHitDamageCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(this)).Equals((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(other as TaskCondition_BattleOneHitDamageCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleOneHitDamageCnt other)
		{
			int num = ((other == null) ? 5 : 7);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(this)).DungeonId == ((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(other)).DungeonId) ? 3 : 1);
					break;
				case 2:
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((other != this) ? 4 : 2);
					break;
				case 4:
					num = ((((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(this)).Damage != ((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(other)).Damage) ? 6 : 0);
					break;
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
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					num2 ^= ((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(this)).Damage.GetHashCode();
					goto IL_005b;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(this)).Damage != 0)
					{
						num = 4;
						continue;
					}
					goto IL_005b;
				case 1:
					if (((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(this)).DungeonId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00c8;
				case 3:
					{
						num2 ^= ((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(this)).DungeonId.GetHashCode();
						goto IL_00c8;
					}
					IL_005b:
					num = 1;
					continue;
					IL_00c8:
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
						goto __obf_state_318_default;
			__obf_state_318_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(this)).Damage));
				goto IL_00e8;
			__obf_state_318_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_318_5:
				if (((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(this)).DungeonId != 0)
				{
					goto __obf_state_318_3;
				}
				goto IL_0031;
			__obf_state_318_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(this)).DungeonId));
				goto IL_0031;
			__obf_state_318_default:
				if (((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(this)).Damage != 0)
				{
					goto __obf_state_318_1;
				}
				goto IL_00e8;
			__obf_state_318_0:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_318_4;
					}
					return;
				}
			IL_00e8:
				goto __obf_state_318_5;
			IL_0031:
				goto __obf_state_318_0;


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
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(this)).Damage))));
					goto IL_0036;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(this)).Damage != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0036;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(this)).DungeonId));
					goto IL_00ff;
				case 0:
					if (((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(this)).DungeonId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00ff;
				case 2:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0036:
					num = 0;
					continue;
					IL_00ff:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_BattleOneHitDamageCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_319_default;
			__obf_state_319_default:
				if (((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(other)).Damage != 0)
				{
					goto __obf_state_319_3;
				}
				goto IL_0034;
			__obf_state_319_3:
				((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(this)).Damage = (((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(other)).Damage);
				goto IL_0034;
			__obf_state_319_0:
				((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(this)).DungeonId = (((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(other)).DungeonId);
				goto IL_0059;
			__obf_state_319_1:
				if (((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(other)).DungeonId != 0)
				{
					goto __obf_state_319_0;
				}
				goto IL_0059;
			__obf_state_319_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0034:
				goto __obf_state_319_1;
			IL_0059:
				goto __obf_state_319_2;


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
					case 1:
						((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 != (uint)16) ? 0 : 1);
						continue;
					case 4:
						((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(this)).Damage = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 3 : 4);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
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
