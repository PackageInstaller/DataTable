namespace Cfg.Taskconf
{
	public sealed class CTaskDataCondition : IMessage<CTaskDataCondition>, IMessage, IEquatable<CTaskDataCondition>, IDeepCloneable<CTaskDataCondition>, IBufferMessage
	{
		private static readonly MessageParser<CTaskDataCondition> _parser = new MessageParser<CTaskDataCondition>(() => new CTaskDataCondition());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int TaskConditionFieldNumber = 2;

		private TaskConditionBase taskCondition_;

		[DebuggerNonUserCode]
		public static MessageParser<CTaskDataCondition> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.CTaskDataCondition.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskConditionBase TaskCondition
		{
			get
			{
				return taskCondition_;
			}
			set
			{
				taskCondition_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CTaskDataCondition()
		{
		}

		[DebuggerNonUserCode]
		public CTaskDataCondition(CTaskDataCondition other)
		{
			int num = 3;
			CTaskDataCondition cTaskDataCondition3 = default;
			CTaskDataCondition cTaskDataCondition = default;
			object obj = default;
			while (true)
			{
				CTaskDataCondition cTaskDataCondition2;
				object obj2;
				switch (num)
				{
				case 2:
					cTaskDataCondition2 = cTaskDataCondition3;
					obj2 = ((Cfg.Taskconf.TaskConditionBase)(other.taskCondition_)).Clone();
					goto IL_006c;
				case 1:
					cTaskDataCondition2 = cTaskDataCondition3;
					obj2 = null;
					goto IL_006c;
				case 0:
					{
						cTaskDataCondition.taskCondition_ = (TaskConditionBase)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_006c:
					obj = obj2;
					cTaskDataCondition = cTaskDataCondition2;
					num = 0;
					continue;
				}
				this..ctor();
				id_ = other.id_;
				if (other.taskCondition_ == null)
				{
					cTaskDataCondition3 = this;
					num = 1;
				}
				else
				{
					cTaskDataCondition3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public CTaskDataCondition Clone()
		{
			return new CTaskDataCondition(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.CTaskDataCondition)(this)).Equals((Cfg.Taskconf.CTaskDataCondition)(other as CTaskDataCondition));
		}

		[DebuggerNonUserCode]
		public bool Equals(CTaskDataCondition other)
		{
			int num = ((other != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 5:
					num = ((((Cfg.Taskconf.CTaskDataCondition)(this)).Id != ((Cfg.Taskconf.CTaskDataCondition)(other)).Id) ? 7 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((!object.Equals(((Cfg.Taskconf.CTaskDataCondition)(this)).TaskCondition, ((Cfg.Taskconf.CTaskDataCondition)(other)).TaskCondition)) ? 4 : 6);
					break;
				case 2:
					num = ((other == this) ? 0 : 5);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 6:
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					num2 ^= ((Cfg.Taskconf.CTaskDataCondition)(this)).TaskCondition.GetHashCode();
					goto IL_0039;
				default:
					num2 = 1;
					if (((Cfg.Taskconf.CTaskDataCondition)(this)).Id != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0049;
				case 3:
					if (taskCondition_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0039;
				case 0:
					{
						num2 ^= ((Cfg.Taskconf.CTaskDataCondition)(this)).Id.GetHashCode();
						goto IL_0049;
					}
					IL_0049:
					num = 3;
					continue;
					IL_0039:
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
						goto __obf_state_48_default;
			__obf_state_48_4:
				if (_unknownFields != null)
				{
					goto __obf_state_48_2;
				}
				return;
			__obf_state_48_3:
				if (taskCondition_ != null)
				{
					goto __obf_state_48_0;
				}
				goto IL_0045;
			__obf_state_48_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_48_default:
				if (((Cfg.Taskconf.CTaskDataCondition)(this)).Id != 0)
				{
					goto __obf_state_48_5;
				}
				goto IL_0026;
			__obf_state_48_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.CTaskDataCondition)(this)).TaskCondition));
				goto IL_0045;
			__obf_state_48_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.CTaskDataCondition)(this)).Id));
					goto IL_0026;
				}
			IL_0045:
				goto __obf_state_48_4;
			IL_0026:
				goto __obf_state_48_3;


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
					if (taskCondition_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_003e;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Taskconf.CTaskDataCondition)(this)).Id != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0050;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.CTaskDataCondition)(this)).TaskCondition));
					goto IL_003e;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.CTaskDataCondition)(this)).Id));
					goto IL_0050;
				case 4:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_003e:
					num = 2;
					continue;
					IL_0050:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CTaskDataCondition other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_49_default;
			__obf_state_49_4:
				((Cfg.Taskconf.CTaskDataCondition)(this)).Id = (((Cfg.Taskconf.CTaskDataCondition)(other)).Id);
				goto IL_0031;
			__obf_state_49_2:
				((Cfg.Taskconf.CTaskDataCondition)(this)).TaskCondition = (Cfg.Taskconf.TaskConditionBase)(new TaskConditionBase());
				goto IL_00c8;
			__obf_state_49_0:
				((Cfg.Taskconf.TaskConditionBase)(((Cfg.Taskconf.CTaskDataCondition)(this)).TaskCondition)).MergeFrom((Cfg.Taskconf.TaskConditionBase)(((Cfg.Taskconf.CTaskDataCondition)(other)).TaskCondition));
				goto IL_00a0;
			__obf_state_49_6:
				if (taskCondition_ == null)
				{
					goto __obf_state_49_2;
				}
				goto IL_00c8;
			__obf_state_49_default:
				if (((Cfg.Taskconf.CTaskDataCondition)(other)).Id != 0)
				{
					goto __obf_state_49_4;
				}
				goto IL_0031;
			__obf_state_49_1:
				if (other.taskCondition_ != null)
				{
					goto __obf_state_49_6;
				}
				goto IL_00a0;
			__obf_state_49_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00c8:
				goto __obf_state_49_0;
			IL_0031:
				goto __obf_state_49_1;
			IL_00a0:
				goto __obf_state_49_5;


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
						((Cfg.Taskconf.CTaskDataCondition)(this)).TaskCondition = (Cfg.Taskconf.TaskConditionBase)(new TaskConditionBase());
						goto IL_0065;
					case 6:
						((Cfg.Taskconf.CTaskDataCondition)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)8) ? 6 : 1);
						continue;
					case 4:
						if (taskCondition_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_0065;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 != (uint)18) ? 7 : 4);
						continue;
					case 5:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((Cfg.Taskconf.CTaskDataCondition)(this)).TaskCondition));
							break;
						}
						IL_0065:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
