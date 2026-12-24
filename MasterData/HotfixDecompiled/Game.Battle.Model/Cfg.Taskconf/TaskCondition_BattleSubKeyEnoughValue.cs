namespace Cfg.Taskconf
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[ExprUtility.Add((878968331), (-878968291))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue.Descriptor;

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
			return ((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Equals((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(other as TaskCondition_BattleSubKeyEnoughValue));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleSubKeyEnoughValue other)
		{
			int num = ((other != null) ? 11 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 12:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 11:
					num = ((other == this) ? 3 : 4);
					break;
				case 5:
					num = ((((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Vtype == ((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(other)).Vtype) ? 13 : 8);
					break;
				case 6:
					num = ((((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Value != ((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(other)).Value) ? 10 : 7);
					break;
				case 10:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 13:
					num = ((((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).SubKey == ((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(other)).SubKey) ? 6 : 0);
					break;
				case 4:
					num = ((((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Cnt == ((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(other)).Cnt) ? 5 : 9);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).OperateType != ((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(other)).OperateType) ? 12 : 2);
					break;
				case 8:
					return (byte)(0) != 0;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Vtype != 0)
					{
						num = 2;
						continue;
					}
					goto IL_012b;
				case 0:
					if (((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).SubKey != global::Cfg.Achievement.EBattleSubKey.None)
					{
						num = 6;
						continue;
					}
					goto IL_0053;
				case 11:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Cnt.GetHashCode();
					goto IL_0136;
				case 10:
					if (((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).OperateType != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00b6;
				default:
					num2 = 1;
					if (((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Cnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0136;
				case 5:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 1:
					if (((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Value != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00c1;
				case 2:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Vtype.GetHashCode();
					goto IL_012b;
				case 4:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Value.GetHashCode();
					goto IL_00c1;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).SubKey.GetHashCode()));
					goto IL_0053;
				case 9:
					{
						num2 ^= ((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).OperateType.GetHashCode();
						goto IL_00b6;
					}
					IL_00c1:
					num = 10;
					continue;
					IL_012b:
					num = 0;
					continue;
					IL_0053:
					num = 1;
					continue;
					IL_00b6:
					num = 5;
					continue;
					IL_0136:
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
						goto __obf_state_117_default;
			__obf_state_117_7:
				if (_unknownFields != null)
				{
					goto __obf_state_117_2;
				}
				return;
			__obf_state_117_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).SubKey));
				goto IL_00f4;
			__obf_state_117_default:
				if (((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Cnt != 0)
				{
					goto __obf_state_117_4;
				}
				goto IL_0196;
			__obf_state_117_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Value));
				goto IL_0046;
			__obf_state_117_8:
				if (((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).OperateType != 0)
				{
					goto __obf_state_117_6;
				}
				goto IL_005b;
			__obf_state_117_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Vtype));
				goto IL_00e9;
			__obf_state_117_1:
				if (((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Value != 0)
				{
					goto __obf_state_117_11;
				}
				goto IL_0046;
			__obf_state_117_3:
				if (((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).SubKey != global::Cfg.Achievement.EBattleSubKey.None)
				{
					goto __obf_state_117_9;
				}
				goto IL_00f4;
			__obf_state_117_10:
				if (((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Vtype != 0)
				{
					goto __obf_state_117_0;
				}
				goto IL_00e9;
			__obf_state_117_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Cnt));
				goto IL_0196;
			__obf_state_117_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_117_6:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).OperateType));
					goto IL_005b;
				}
			IL_0196:
				goto __obf_state_117_10;
			IL_00e9:
				goto __obf_state_117_3;
			IL_00f4:
				goto __obf_state_117_1;
			IL_005b:
				goto __obf_state_117_7;
			IL_0046:
				goto __obf_state_117_8;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).OperateType != 0)
					{
						num = 9;
						continue;
					}
					goto IL_01d5;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Cnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01fe;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).SubKey));
					goto IL_0106;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Cnt))))));
					goto IL_01fe;
				case 5:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 8:
					if (((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Value != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01bf;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Vtype));
					goto IL_0185;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).OperateType));
					goto IL_01d5;
				case 0:
					if (((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).SubKey != global::Cfg.Achievement.EBattleSubKey.None)
					{
						num = 1;
						continue;
					}
					goto IL_0106;
				case 2:
					if (((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Vtype != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0185;
				case 11:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 6:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Value))))));
						goto IL_01bf;
					}
					IL_01d5:
					num = 5;
					continue;
					IL_0185:
					num = 0;
					continue;
					IL_01fe:
					num = 2;
					continue;
					IL_01bf:
					num = 7;
					continue;
					IL_0106:
					num = 8;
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
						goto __obf_state_118_default;
			__obf_state_118_1:
				if (((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(other)).OperateType != 0)
				{
					goto __obf_state_118_7;
				}
				goto IL_0137;
			__obf_state_118_6:
				if (((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(other)).Vtype != 0)
				{
					goto __obf_state_118_0;
				}
				goto IL_00a2;
			__obf_state_118_9:
				((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Value = (((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(other)).Value);
				goto IL_0051;
			__obf_state_118_default:
				if (((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(other)).Cnt != 0)
				{
					goto __obf_state_118_4;
				}
				goto IL_00ad;
			__obf_state_118_8:
				if (((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(other)).SubKey != global::Cfg.Achievement.EBattleSubKey.None)
				{
					goto __obf_state_118_10;
				}
				goto IL_0080;
			__obf_state_118_4:
				((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(other)).Cnt);
				goto IL_00ad;
			__obf_state_118_10:
				((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).SubKey = (Cfg.Achievement.EBattleSubKey)((int)((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(other)).SubKey);
				goto IL_0080;
			__obf_state_118_7:
				((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).OperateType = (((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(other)).OperateType);
				goto IL_0137;
			__obf_state_118_5:
				if (((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(other)).Value != 0)
				{
					goto __obf_state_118_9;
				}
				goto IL_0051;
			__obf_state_118_0:
				((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Vtype = (((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(other)).Vtype);
				goto IL_00a2;
			__obf_state_118_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0137:
				goto __obf_state_118_3;
			IL_00a2:
				goto __obf_state_118_8;
			IL_0080:
				goto __obf_state_118_5;
			IL_00ad:
				goto __obf_state_118_6;
			IL_0051:
				goto __obf_state_118_1;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 9;
						continue;
					default:
						num = ((num2 > (uint)16) ? 12 : 2);
						continue;
					case 12:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 0 : 4);
						continue;
					case 10:
						((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if (num2 != (uint)16)
						{
							goto IL_0110;
						}
						num = 11;
						continue;
					case 0:
						num = ((num2 != (uint)32) ? 5 : 3);
						continue;
					case 4:
						((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).SubKey = (Cfg.Achievement.EBattleSubKey)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						num = ((num2 != (uint)8) ? 1 : 10);
						continue;
					case 8:
						((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).OperateType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Vtype = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						{
							if (num2 == (uint)(40))
							{
								num = 8;
								continue;
							}
							goto IL_0110;
						}
						IL_0110:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
