namespace Cfg.Taskconf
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[29];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_CultivatePointCnt.Descriptor;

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
			return ((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(this)).Equals((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(other as TaskCondition_CultivatePointCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CultivatePointCnt other)
		{
			int num = ((other == null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(this)).Type == ((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(other)).Type) ? 3 : 7);
					break;
				case 7:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 6 : 4);
					break;
				case 4:
					num = ((((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(this)).Cnt == ((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(other)).Cnt) ? 0 : 2);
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
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(this)).Type != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0082;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00c8;
				case 5:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					num2 ^= ((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(this)).Type.GetHashCode();
					goto IL_0082;
				case 3:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(this)).Cnt.GetHashCode()));
						goto IL_00c8;
					}
					IL_0082:
					num = 3;
					continue;
					IL_00c8:
					num = 4;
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
						goto __obf_state_96_default;
			__obf_state_96_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(this)).Type));
				goto IL_004e;
			__obf_state_96_3:
				if (((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(this)).Type != 0)
				{
					goto __obf_state_96_2;
				}
				goto IL_004e;
			__obf_state_96_default:
				if (((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(this)).Cnt != 0)
				{
					goto __obf_state_96_5;
				}
				goto IL_007c;
			__obf_state_96_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(this)).Cnt));
				goto IL_007c;
			__obf_state_96_0:
				if (_unknownFields != null)
				{
					goto __obf_state_96_4;
				}
				return;
			__obf_state_96_4:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_004e:
				goto __obf_state_96_0;
			IL_007c:
				goto __obf_state_96_3;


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
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0064;
				case 4:
					if (((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(this)).Type != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0074;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(this)).Cnt));
					goto IL_0064;
				case 5:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(this)).Type))));
						goto IL_0074;
					}
					IL_0074:
					num = 3;
					continue;
					IL_0064:
					num = 4;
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
						goto __obf_state_97_default;
			__obf_state_97_4:
				((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(this)).Type = (((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(other)).Type);
				goto IL_0076;
			__obf_state_97_1:
				if (((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(other)).Type != 0)
				{
					goto __obf_state_97_4;
				}
				goto IL_0076;
			__obf_state_97_2:
				((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(other)).Cnt);
				goto IL_003f;
			__obf_state_97_default:
				if (((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(other)).Cnt != 0)
				{
					goto __obf_state_97_2;
				}
				goto IL_003f;
			__obf_state_97_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003f:
				goto __obf_state_97_1;
			IL_0076:
				goto __obf_state_97_0;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(this)).Type = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 4:
						num = ((num2 != (uint)16) ? 3 : 2);
						continue;
					default:
						num = ((num2 == (uint)8) ? 0 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
