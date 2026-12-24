namespace Cfg.Taskconf
{
	public sealed class TaskCondition_BattleOnlyOneOnFieldCharacter : IMessage<TaskCondition_BattleOnlyOneOnFieldCharacter>, IMessage, IEquatable<TaskCondition_BattleOnlyOneOnFieldCharacter>, IDeepCloneable<TaskCondition_BattleOnlyOneOnFieldCharacter>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_BattleOnlyOneOnFieldCharacter> _parser = new MessageParser<TaskCondition_BattleOnlyOneOnFieldCharacter>(() => new TaskCondition_BattleOnlyOneOnFieldCharacter());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int VtypeFieldNumber = 2;

		private int vtype_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_BattleOnlyOneOnFieldCharacter> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-239410172), (-239410129))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter.Descriptor;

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
		public int Vtype
		{
			get
			{
				return vtype_;
			}
			set
			{
				vtype_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleOnlyOneOnFieldCharacter()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleOnlyOneOnFieldCharacter(TaskCondition_BattleOnlyOneOnFieldCharacter other)
			: this()
		{
			cnt_ = other.cnt_;
			vtype_ = other.vtype_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleOnlyOneOnFieldCharacter Clone()
		{
			return new TaskCondition_BattleOnlyOneOnFieldCharacter(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Equals((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(other as TaskCondition_BattleOnlyOneOnFieldCharacter));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleOnlyOneOnFieldCharacter other)
		{
			int num = ((other != null) ? 4 : 3);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Vtype != ((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(other)).Vtype) ? 2 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other == this) ? 6 : 5);
					break;
				case 5:
					num = ((((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Cnt == ((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(other)).Cnt) ? 1 : 7);
					break;
				case 0:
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
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 3:
					if (((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Vtype != 0)
					{
						num = 2;
						continue;
					}
					goto IL_005a;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Cnt != 0)
					{
						num = 4;
						continue;
					}
					goto IL_004a;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Vtype.GetHashCode();
					goto IL_005a;
				case 4:
					{
						num2 ^= ((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Cnt.GetHashCode();
						goto IL_004a;
					}
					IL_005a:
					num = 0;
					continue;
					IL_004a:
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
						goto __obf_state_123_default;
			__obf_state_123_2:
				if (_unknownFields != null)
				{
					goto __obf_state_123_5;
				}
				return;
			__obf_state_123_3:
				if (((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Vtype != 0)
				{
					goto __obf_state_123_1;
				}
				goto IL_004d;
			__obf_state_123_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_123_default:
				if (((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Cnt != 0)
				{
					goto __obf_state_123_0;
				}
				goto IL_0045;
			__obf_state_123_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Cnt));
				goto IL_0045;
			__obf_state_123_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Vtype));
					goto IL_004d;
				}
			IL_004d:
				goto __obf_state_123_2;
			IL_0045:
				goto __obf_state_123_3;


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
				case 3:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_003b;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Vtype));
					goto IL_00e0;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Cnt))));
					goto IL_003b;
				case 4:
					if (((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Vtype != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00e0;
				case 5:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_003b:
					num = 4;
					continue;
					IL_00e0:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_BattleOnlyOneOnFieldCharacter other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_124_default;
			__obf_state_124_default:
				if (((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(other)).Cnt != 0)
				{
					goto __obf_state_124_1;
				}
				goto IL_0024;
			__obf_state_124_0:
				((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Vtype = (((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(other)).Vtype);
				goto IL_002c;
			__obf_state_124_3:
				if (((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(other)).Vtype != 0)
				{
					goto __obf_state_124_0;
				}
				goto IL_002c;
			__obf_state_124_1:
				((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(other)).Cnt);
				goto IL_0024;
			__obf_state_124_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_124_3;
			IL_002c:
				goto __obf_state_124_4;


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
					case 4:
						((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Vtype = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)16) ? 3 : 5);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)8) ? 0 : 4);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
