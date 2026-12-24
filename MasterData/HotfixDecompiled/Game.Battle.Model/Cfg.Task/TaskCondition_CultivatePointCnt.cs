namespace Cfg.Task
{
	public sealed class TaskCondition_CultivatePointCnt : IMessage<TaskCondition_CultivatePointCnt>, IMessage, IEquatable<TaskCondition_CultivatePointCnt>, IDeepCloneable<TaskCondition_CultivatePointCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_CultivatePointCnt> _parser = new MessageParser<TaskCondition_CultivatePointCnt>(() => new TaskCondition_CultivatePointCnt());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int TypeFieldNumber = 2;

		private int type_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_CultivatePointCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[0x23965891 ^ 597055631];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_CultivatePointCnt.Descriptor;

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
		public int Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivatePointCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivatePointCnt(TaskCondition_CultivatePointCnt other)
			: this()
		{
			cnt_ = other.cnt_;
			type_ = other.type_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivatePointCnt Clone()
		{
			return new TaskCondition_CultivatePointCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_CultivatePointCnt)(this)).Equals((Cfg.Task.TaskCondition_CultivatePointCnt)(other as TaskCondition_CultivatePointCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CultivatePointCnt other)
		{
			int num = ((other == null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 4:
					num = ((other != this) ? 2 : 1);
					break;
				case 5:
					num = ((((Cfg.Task.TaskCondition_CultivatePointCnt)(this)).Type != ((Cfg.Task.TaskCondition_CultivatePointCnt)(other)).Type) ? 6 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((Cfg.Task.TaskCondition_CultivatePointCnt)(this)).Cnt != ((Cfg.Task.TaskCondition_CultivatePointCnt)(other)).Cnt) ? 7 : 5);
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
				case 3:
					if (((Cfg.Task.TaskCondition_CultivatePointCnt)(this)).Type != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0026;
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_CultivatePointCnt)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00be;
				case 2:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskCondition_CultivatePointCnt)(this)).Cnt.GetHashCode()));
					goto IL_00be;
				case 4:
					num2 ^= ((Cfg.Task.TaskCondition_CultivatePointCnt)(this)).Type.GetHashCode();
					goto IL_0026;
				case 5:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0026:
					num = 2;
					continue;
					IL_00be:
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
						goto __obf_state_300_default;
			__obf_state_300_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_CultivatePointCnt)(this)).Type));
				goto IL_0072;
			__obf_state_300_2:
				if (_unknownFields != null)
				{
					goto __obf_state_300_5;
				}
				return;
			__obf_state_300_default:
				if (((Cfg.Task.TaskCondition_CultivatePointCnt)(this)).Cnt != 0)
				{
					goto __obf_state_300_0;
				}
				goto IL_004e;
			__obf_state_300_3:
				if (((Cfg.Task.TaskCondition_CultivatePointCnt)(this)).Type != 0)
				{
					goto __obf_state_300_4;
				}
				goto IL_0072;
			__obf_state_300_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_300_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_CultivatePointCnt)(this)).Cnt));
					goto IL_004e;
				}
			IL_0072:
				goto __obf_state_300_2;
			IL_004e:
				goto __obf_state_300_3;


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
					if (((Cfg.Task.TaskCondition_CultivatePointCnt)(this)).Type != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0026;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_CultivatePointCnt)(this)).Type))));
					goto IL_0026;
				default:
					num2 = 0;
					if (((Cfg.Task.TaskCondition_CultivatePointCnt)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0087;
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_CultivatePointCnt)(this)).Cnt))));
						goto IL_0087;
					}
					IL_0026:
					num = 4;
					continue;
					IL_0087:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_CultivatePointCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_301_default;
			__obf_state_301_default:
				if (((Cfg.Task.TaskCondition_CultivatePointCnt)(other)).Cnt != 0)
				{
					goto __obf_state_301_2;
				}
				goto IL_0037;
			__obf_state_301_1:
				((Cfg.Task.TaskCondition_CultivatePointCnt)(this)).Type = (((Cfg.Task.TaskCondition_CultivatePointCnt)(other)).Type);
				goto IL_007e;
			__obf_state_301_2:
				((Cfg.Task.TaskCondition_CultivatePointCnt)(this)).Cnt = (((Cfg.Task.TaskCondition_CultivatePointCnt)(other)).Cnt);
				goto IL_0037;
			__obf_state_301_3:
				if (((Cfg.Task.TaskCondition_CultivatePointCnt)(other)).Type != 0)
				{
					goto __obf_state_301_1;
				}
				goto IL_007e;
			__obf_state_301_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0037:
				goto __obf_state_301_3;
			IL_007e:
				goto __obf_state_301_0;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 2:
						num = ((num2 == (uint)16) ? 4 : 5);
						continue;
					case 4:
						((Cfg.Task.TaskCondition_CultivatePointCnt)(this)).Type = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 0);
						continue;
					case 0:
						((Cfg.Task.TaskCondition_CultivatePointCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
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
