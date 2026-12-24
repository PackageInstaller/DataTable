namespace Cfg.Task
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[47];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter.Descriptor;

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
			return ((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Equals((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(other as TaskCondition_BattleOnlyOneOnFieldCharacter));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleOnlyOneOnFieldCharacter other)
		{
			int num = ((other == null) ? 5 : 7);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Cnt != ((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(other)).Cnt) ? 0 : 4);
					break;
				case 2:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Vtype == ((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(other)).Vtype) ? 3 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((other != this) ? 6 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Cnt != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0075;
				case 0:
					num2 ^= ((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Vtype.GetHashCode();
					goto IL_0026;
				case 3:
					if (((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Vtype != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0026;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Cnt.GetHashCode()));
						goto IL_0075;
					}
					IL_0075:
					num = 3;
					continue;
					IL_0026:
					num = 1;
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
						goto __obf_state_334_default;
			__obf_state_334_3:
				if (((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Vtype != 0)
				{
					goto __obf_state_334_5;
				}
				goto IL_007c;
			__obf_state_334_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Vtype));
				goto IL_007c;
			__obf_state_334_default:
				if (((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Cnt != 0)
				{
					goto __obf_state_334_2;
				}
				goto IL_009a;
			__obf_state_334_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_334_1:
				if (_unknownFields != null)
				{
					goto __obf_state_334_0;
				}
				return;
			__obf_state_334_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Cnt));
					goto IL_009a;
				}
			IL_007c:
				goto __obf_state_334_1;
			IL_009a:
				goto __obf_state_334_3;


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
					if (((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Vtype != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0048;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Cnt))))));
					goto IL_0029;
				default:
					num2 = 0;
					if (((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0029;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Vtype));
					goto IL_0048;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0048:
					num = 2;
					continue;
					IL_0029:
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
						goto __obf_state_335_default;
			__obf_state_335_3:
				((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Cnt = (((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(other)).Cnt);
				goto IL_0070;
			__obf_state_335_0:
				((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Vtype = (((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(other)).Vtype);
				goto IL_0058;
			__obf_state_335_1:
				if (((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(other)).Vtype != 0)
				{
					goto __obf_state_335_0;
				}
				goto IL_0058;
			__obf_state_335_default:
				if (((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(other)).Cnt != 0)
				{
					goto __obf_state_335_3;
				}
				goto IL_0070;
			__obf_state_335_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0070:
				goto __obf_state_335_1;
			IL_0058:
				goto __obf_state_335_2;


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
					case 0:
						((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 != (uint)8) ? 4 : 0);
						continue;
					case 4:
						num = ((num2 == (uint)16) ? 5 : 3);
						continue;
					case 5:
						((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(this)).Vtype = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
