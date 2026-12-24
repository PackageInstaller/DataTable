namespace Cfg.Task
{
	public sealed class TaskCondition_BattleSubKeyEnoughValue : IMessage<TaskCondition_BattleSubKeyEnoughValue>, IMessage, IEquatable<TaskCondition_BattleSubKeyEnoughValue>, IDeepCloneable<TaskCondition_BattleSubKeyEnoughValue>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_BattleSubKeyEnoughValue> _parser = new MessageParser<TaskCondition_BattleSubKeyEnoughValue>(() => new TaskCondition_BattleSubKeyEnoughValue());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int VtypeFieldNumber = 2;

		private int vtype_;

		public const int SubKeyFieldNumber = 3;

		private global::Cfg.Achievement.EBattleSubKey subKey_;

		public const int ValueFieldNumber = 4;

		private int value_;

		public const int OperateTypeFieldNumber = 5;

		private int operateType_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_BattleSubKeyEnoughValue> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-1719841873), (-1719841917))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_BattleSubKeyEnoughValue.Descriptor;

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
		public global::Cfg.Achievement.EBattleSubKey SubKey
		{
			get
			{
				return subKey_;
			}
			set
			{
				subKey_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Value
		{
			get
			{
				return value_;
			}
			set
			{
				value_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int OperateType
		{
			get
			{
				return operateType_;
			}
			set
			{
				operateType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleSubKeyEnoughValue()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleSubKeyEnoughValue(TaskCondition_BattleSubKeyEnoughValue other)
			: this()
		{
			cnt_ = other.cnt_;
			vtype_ = other.vtype_;
			subKey_ = other.subKey_;
			value_ = other.value_;
			operateType_ = other.operateType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleSubKeyEnoughValue Clone()
		{
			return new TaskCondition_BattleSubKeyEnoughValue(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Equals((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(other as TaskCondition_BattleSubKeyEnoughValue));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleSubKeyEnoughValue other)
		{
			int num = ((other != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((other != this) ? 11 : 10);
					break;
				case 9:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return (byte)(1) != 0;
				case 8:
					num = ((((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Value == ((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(other)).Value) ? 2 : 12);
					break;
				case 1:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).OperateType != ((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(other)).OperateType) ? 4 : 6);
					break;
				case 11:
					num = ((((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Cnt == ((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(other)).Cnt) ? 13 : 9);
					break;
				case 4:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).SubKey != ((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(other)).SubKey) ? 1 : 8);
					break;
				case 13:
					num = ((((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Vtype == ((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(other)).Vtype) ? 7 : 5);
					break;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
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
					if (((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).SubKey != global::Cfg.Achievement.EBattleSubKey.None)
					{
						num = 2;
						continue;
					}
					goto IL_00af;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Cnt != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0161;
				case 10:
					if (((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).OperateType != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0107;
				case 9:
					num2 ^= ((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Vtype.GetHashCode();
					goto IL_00db;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Cnt.GetHashCode()));
					goto IL_0161;
				case 11:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 ^= ((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Value.GetHashCode();
					goto IL_00c5;
				case 2:
					num2 ^= ((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).SubKey.GetHashCode();
					goto IL_00af;
				case 4:
					if (((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Value != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00c5;
				case 7:
					if (((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Vtype != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00db;
				case 8:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 0:
					{
						num2 ^= ((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).OperateType.GetHashCode();
						goto IL_0107;
					}
					IL_00af:
					num = 4;
					continue;
					IL_0161:
					num = 7;
					continue;
					IL_00c5:
					num = 10;
					continue;
					IL_00db:
					num = 3;
					continue;
					IL_0107:
					num = 8;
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
						goto __obf_state_328_default;
			__obf_state_328_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Vtype));
				goto IL_012e;
			__obf_state_328_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Cnt));
				goto IL_014b;
			__obf_state_328_2:
				if (((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).SubKey != global::Cfg.Achievement.EBattleSubKey.None)
				{
					goto __obf_state_328_6;
				}
				goto IL_0156;
			__obf_state_328_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_328_default:
				if (((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Cnt != 0)
				{
					goto __obf_state_328_3;
				}
				goto IL_014b;
			__obf_state_328_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).OperateType));
				goto IL_0199;
			__obf_state_328_8:
				if (((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).OperateType != 0)
				{
					goto __obf_state_328_9;
				}
				goto IL_0199;
			__obf_state_328_10:
				if (((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Value != 0)
				{
					goto __obf_state_328_0;
				}
				goto IL_00e3;
			__obf_state_328_1:
				if (_unknownFields != null)
				{
					goto __obf_state_328_4;
				}
				return;
			__obf_state_328_7:
				if (((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Vtype != 0)
				{
					goto __obf_state_328_11;
				}
				goto IL_012e;
			__obf_state_328_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Value));
				goto IL_00e3;
			__obf_state_328_6:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).SubKey));
					goto IL_0156;
				}
			IL_012e:
				goto __obf_state_328_2;
			IL_0156:
				goto __obf_state_328_10;
			IL_00e3:
				goto __obf_state_328_8;
			IL_014b:
				goto __obf_state_328_7;
			IL_0199:
				goto __obf_state_328_1;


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
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).SubKey));
					goto IL_0185;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Value));
					goto IL_01b9;
				case 5:
					if (((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).SubKey != global::Cfg.Achievement.EBattleSubKey.None)
					{
						num = 6;
						continue;
					}
					goto IL_0185;
				case 7:
					if (((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Value != 0)
					{
						num = 2;
						continue;
					}
					goto IL_01b9;
				case 9:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Cnt))));
					goto IL_0118;
				case 4:
					if (((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Vtype != 0)
					{
						num = 11;
						continue;
					}
					goto IL_01c4;
				case 8:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).OperateType));
					goto IL_0041;
				default:
					num2 = 0;
					if (((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Cnt != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0118;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 10:
					if (((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).OperateType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0041;
				case 11:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Vtype));
						goto IL_01c4;
					}
					IL_0185:
					num = 7;
					continue;
					IL_0041:
					num = 8;
					continue;
					IL_01b9:
					num = 10;
					continue;
					IL_01c4:
					num = 5;
					continue;
					IL_0118:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_BattleSubKeyEnoughValue other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_329_default;
			__obf_state_329_3:
				if (((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(other)).SubKey != global::Cfg.Achievement.EBattleSubKey.None)
				{
					goto __obf_state_329_9;
				}
				goto IL_0086;
			__obf_state_329_7:
				((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).OperateType = (((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(other)).OperateType);
				goto IL_0054;
			__obf_state_329_5:
				if (((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(other)).Vtype != 0)
				{
					goto __obf_state_329_10;
				}
				goto IL_0146;
			__obf_state_329_2:
				((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Value = (((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(other)).Value);
				goto IL_00ca;
			__obf_state_329_10:
				((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Vtype = (((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(other)).Vtype);
				goto IL_0146;
			__obf_state_329_1:
				((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Cnt = (((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(other)).Cnt);
				goto IL_0091;
			__obf_state_329_0:
				if (((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(other)).Value != 0)
				{
					goto __obf_state_329_2;
				}
				goto IL_00ca;
			__obf_state_329_9:
				((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).SubKey = (Cfg.Achievement.EBattleSubKey)((int)((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(other)).SubKey);
				goto IL_0086;
			__obf_state_329_default:
				if (((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(other)).Cnt != 0)
				{
					goto __obf_state_329_1;
				}
				goto IL_0091;
			__obf_state_329_6:
				if (((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(other)).OperateType != 0)
				{
					goto __obf_state_329_7;
				}
				goto IL_0054;
			__obf_state_329_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0054:
				goto __obf_state_329_8;
			IL_0091:
				goto __obf_state_329_5;
			IL_00ca:
				goto __obf_state_329_6;
			IL_0086:
				goto __obf_state_329_0;
			IL_0146:
				goto __obf_state_329_3;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 0:
						((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Vtype = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						num = ((num2 == (uint)32) ? 1 : 5);
						continue;
					case 7:
						num = ((num2 != (uint)(24)) ? 11 : 12);
						continue;
					case 5:
						if (num2 != (uint)(40))
						{
							goto IL_0085;
						}
						num = 9;
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 9:
						((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).OperateType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if (num2 != (uint)16)
						{
							goto IL_0085;
						}
						num = 0;
						continue;
					default:
						num = ((num2 > (uint)16) ? 7 : 10);
						continue;
					case 1:
						((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						num = ((num2 == (uint)8) ? 6 : 2);
						continue;
					case 12:
						{
							((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(this)).SubKey = (Cfg.Achievement.EBattleSubKey)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
							break;
						}
						IL_0085:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
