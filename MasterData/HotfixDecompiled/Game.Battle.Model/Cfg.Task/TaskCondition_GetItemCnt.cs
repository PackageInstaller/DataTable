namespace Cfg.Task
{
	public sealed class TaskCondition_GetItemCnt : IMessage<TaskCondition_GetItemCnt>, IMessage, IEquatable<TaskCondition_GetItemCnt>, IDeepCloneable<TaskCondition_GetItemCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_GetItemCnt> _parser = new MessageParser<TaskCondition_GetItemCnt>(() => new TaskCondition_GetItemCnt());

		private UnknownFieldSet _unknownFields;

		public const int ItemCntFieldNumber = 1;

		private int itemCnt_;

		public const int ItemIdFieldNumber = 2;

		private int itemId_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_GetItemCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[12];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_GetItemCnt.Descriptor;

		[DebuggerNonUserCode]
		public int ItemCnt
		{
			get
			{
				return itemCnt_;
			}
			set
			{
				itemCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ItemId
		{
			get
			{
				return itemId_;
			}
			set
			{
				itemId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_GetItemCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_GetItemCnt(TaskCondition_GetItemCnt other)
			: this()
		{
			itemCnt_ = other.itemCnt_;
			itemId_ = other.itemId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_GetItemCnt Clone()
		{
			return new TaskCondition_GetItemCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_GetItemCnt)(this)).Equals((Cfg.Task.TaskCondition_GetItemCnt)(other as TaskCondition_GetItemCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_GetItemCnt other)
		{
			int num = ((other != null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((Cfg.Task.TaskCondition_GetItemCnt)(this)).ItemCnt == ((Cfg.Task.TaskCondition_GetItemCnt)(other)).ItemCnt) ? 7 : 3);
					break;
				case 7:
					num = ((((Cfg.Task.TaskCondition_GetItemCnt)(this)).ItemId == ((Cfg.Task.TaskCondition_GetItemCnt)(other)).ItemId) ? 6 : 1);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other != this) ? 2 : 5);
					break;
				case 1:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				case 6:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Task.TaskCondition_GetItemCnt)(this)).ItemCnt != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00bc;
				case 5:
					num2 ^= ((Cfg.Task.TaskCondition_GetItemCnt)(this)).ItemCnt.GetHashCode();
					goto IL_00bc;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					num2 ^= ((Cfg.Task.TaskCondition_GetItemCnt)(this)).ItemId.GetHashCode();
					goto IL_0055;
				case 1:
					if (((Cfg.Task.TaskCondition_GetItemCnt)(this)).ItemId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0055;
				case 4:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_00bc:
					num = 1;
					continue;
					IL_0055:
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
						goto __obf_state_272_default;
			__obf_state_272_default:
				if (((Cfg.Task.TaskCondition_GetItemCnt)(this)).ItemCnt != 0)
				{
					goto __obf_state_272_0;
				}
				goto IL_0035;
			__obf_state_272_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_272_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_GetItemCnt)(this)).ItemCnt));
				goto IL_0035;
			__obf_state_272_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_GetItemCnt)(this)).ItemId));
				goto IL_008e;
			__obf_state_272_2:
				if (_unknownFields != null)
				{
					goto __obf_state_272_1;
				}
				return;
			__obf_state_272_4:
				{
					if (((Cfg.Task.TaskCondition_GetItemCnt)(this)).ItemId != 0)
					{
						goto __obf_state_272_5;
					}
					goto IL_008e;
				}
			IL_0035:
				goto __obf_state_272_4;
			IL_008e:
				goto __obf_state_272_2;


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
				case 1:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 4:
					if (((Cfg.Task.TaskCondition_GetItemCnt)(this)).ItemId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0096;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_GetItemCnt)(this)).ItemId));
					goto IL_0096;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_GetItemCnt)(this)).ItemCnt))));
					goto IL_008b;
				default:
					{
						num2 = 0;
						if (((Cfg.Task.TaskCondition_GetItemCnt)(this)).ItemCnt != 0)
						{
							num = 0;
							continue;
						}
						goto IL_008b;
					}
					IL_0096:
					num = 1;
					continue;
					IL_008b:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_GetItemCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_273_default;
			__obf_state_273_4:
				if (((Cfg.Task.TaskCondition_GetItemCnt)(other)).ItemId != 0)
				{
					goto __obf_state_273_0;
				}
				goto IL_0024;
			__obf_state_273_0:
				((Cfg.Task.TaskCondition_GetItemCnt)(this)).ItemId = (((Cfg.Task.TaskCondition_GetItemCnt)(other)).ItemId);
				goto IL_0024;
			__obf_state_273_default:
				if (((Cfg.Task.TaskCondition_GetItemCnt)(other)).ItemCnt != 0)
				{
					goto __obf_state_273_3;
				}
				goto IL_0034;
			__obf_state_273_3:
				((Cfg.Task.TaskCondition_GetItemCnt)(this)).ItemCnt = (((Cfg.Task.TaskCondition_GetItemCnt)(other)).ItemCnt);
				goto IL_0034;
			__obf_state_273_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_273_1;
			IL_0034:
				goto __obf_state_273_4;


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
					case 5:
						((Cfg.Task.TaskCondition_GetItemCnt)(this)).ItemId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.Task.TaskCondition_GetItemCnt)(this)).ItemCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)8) ? 1 : 0);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						num = ((num2 != (uint)16) ? 4 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}
