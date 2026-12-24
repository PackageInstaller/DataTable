namespace Cfg.Taskconf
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[35];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt.Descriptor;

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
			return ((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(this)).Equals((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(other as TaskCondition_BattleOneHitDamageCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleOneHitDamageCnt other)
		{
			int num = ((other != null) ? 4 : 6);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					num = ((other == this) ? 5 : 7);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(this)).DungeonId != ((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(other)).DungeonId) ? 2 : 3);
					break;
				case 1:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(this)).Damage == ((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(other)).Damage) ? 0 : 1);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(this)).DungeonId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00d7;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(this)).Damage.GetHashCode();
					goto IL_00cc;
				case 3:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(this)).DungeonId.GetHashCode();
					goto IL_00d7;
				default:
					num2 = 1;
					if (((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(this)).Damage != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00cc;
				case 4:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_00cc:
					num = 5;
					continue;
					IL_00d7:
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
						goto __obf_state_108_default;
			__obf_state_108_0:
				if (((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(this)).DungeonId != 0)
				{
					goto __obf_state_108_3;
				}
				goto IL_00df;
			__obf_state_108_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(this)).Damage));
				goto IL_0050;
			__obf_state_108_1:
				if (_unknownFields != null)
				{
					goto __obf_state_108_2;
				}
				return;
			__obf_state_108_default:
				if (((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(this)).Damage != 0)
				{
					goto __obf_state_108_4;
				}
				goto IL_0050;
			__obf_state_108_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(this)).DungeonId));
				goto IL_00df;
			__obf_state_108_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00df:
				goto __obf_state_108_1;
			IL_0050:
				goto __obf_state_108_0;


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
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(this)).Damage))))));
					goto IL_010d;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(this)).Damage != 0)
					{
						num = 1;
						continue;
					}
					goto IL_010d;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(this)).DungeonId));
					goto IL_00ea;
				case 5:
					if (((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(this)).DungeonId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00ea;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_010d:
					num = 5;
					continue;
					IL_00ea:
					num = 3;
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
						goto __obf_state_109_default;
			__obf_state_109_2:
				if (((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(other)).DungeonId != 0)
				{
					goto __obf_state_109_3;
				}
				goto IL_0098;
			__obf_state_109_3:
				((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(this)).DungeonId = (((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(other)).DungeonId);
				goto IL_0098;
			__obf_state_109_0:
				((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(this)).Damage = (((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(other)).Damage);
				goto IL_0033;
			__obf_state_109_default:
				if (((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(other)).Damage != 0)
				{
					goto __obf_state_109_0;
				}
				goto IL_0033;
			__obf_state_109_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0098:
				goto __obf_state_109_1;
			IL_0033:
				goto __obf_state_109_2;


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
						num = ((num2 == (uint)8) ? 1 : 5);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 5:
						num = ((num2 == (uint)16) ? 2 : 0);
						continue;
					case 1:
						((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(this)).Damage = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
