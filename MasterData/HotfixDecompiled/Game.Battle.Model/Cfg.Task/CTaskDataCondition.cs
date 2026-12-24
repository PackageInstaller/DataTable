namespace Cfg.Task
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.CTaskDataCondition.Descriptor;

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
			int num = 2;
			CTaskDataCondition cTaskDataCondition3 = default;
			CTaskDataCondition cTaskDataCondition = default;
			object obj = default;
			while (true)
			{
				CTaskDataCondition cTaskDataCondition2;
				object obj2;
				switch (num)
				{
				case 0:
					cTaskDataCondition2 = cTaskDataCondition3;
					obj2 = null;
					goto IL_006c;
				case 1:
					cTaskDataCondition2 = cTaskDataCondition3;
					obj2 = ((Cfg.Task.TaskConditionBase)(other.taskCondition_)).Clone();
					goto IL_006c;
				case 3:
					{
						cTaskDataCondition.taskCondition_ = (TaskConditionBase)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_006c:
					obj = obj2;
					cTaskDataCondition = cTaskDataCondition2;
					num = 3;
					continue;
				}
				this..ctor();
				id_ = other.id_;
				if (other.taskCondition_ == null)
				{
					cTaskDataCondition3 = this;
					num = 0;
				}
				else
				{
					cTaskDataCondition3 = this;
					num = 1;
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
			return ((Cfg.Task.CTaskDataCondition)(this)).Equals((Cfg.Task.CTaskDataCondition)(other as CTaskDataCondition));
		}

		[DebuggerNonUserCode]
		public bool Equals(CTaskDataCondition other)
		{
			int num = ((other != null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((Cfg.Task.CTaskDataCondition)(this)).Id != ((Cfg.Task.CTaskDataCondition)(other)).Id) ? 3 : 2);
					break;
				case 0:
					return (byte)(1) != 0;
				case 7:
					num = ((other != this) ? 6 : 0);
					break;
				case 2:
					num = (object.Equals(((Cfg.Task.CTaskDataCondition)(this)).TaskCondition, ((Cfg.Task.CTaskDataCondition)(other)).TaskCondition) ? 4 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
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
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					num2 ^= ((Cfg.Task.CTaskDataCondition)(this)).TaskCondition.GetHashCode();
					goto IL_0069;
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					if (taskCondition_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0069;
				default:
					num2 = 1;
					if (((Cfg.Task.CTaskDataCondition)(this)).Id != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0071;
				case 5:
					{
						num2 ^= ((Cfg.Task.CTaskDataCondition)(this)).Id.GetHashCode();
						goto IL_0071;
					}
					IL_0071:
					num = 3;
					continue;
					IL_0069:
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
						goto __obf_state_258_default;
			__obf_state_258_3:
				if (taskCondition_ != null)
				{
					goto __obf_state_258_1;
				}
				goto IL_0065;
			__obf_state_258_default:
				if (((Cfg.Task.CTaskDataCondition)(this)).Id != 0)
				{
					goto __obf_state_258_5;
				}
				goto IL_0026;
			__obf_state_258_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_258_2:
				if (_unknownFields != null)
				{
					goto __obf_state_258_0;
				}
				return;
			__obf_state_258_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.CTaskDataCondition)(this)).TaskCondition));
				goto IL_0065;
			__obf_state_258_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.CTaskDataCondition)(this)).Id));
					goto IL_0026;
				}
			IL_0065:
				goto __obf_state_258_2;
			IL_0026:
				goto __obf_state_258_3;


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
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.CTaskDataCondition)(this)).TaskCondition))));
					goto IL_00f6;
				default:
					num2 = 0;
					if (((Cfg.Task.CTaskDataCondition)(this)).Id != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0061;
				case 4:
					if (taskCondition_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00f6;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.CTaskDataCondition)(this)).Id))));
					goto IL_0061;
				case 3:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0061:
					num = 4;
					continue;
					IL_00f6:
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
						goto __obf_state_259_default;
			__obf_state_259_default:
				if (((Cfg.Task.CTaskDataCondition)(other)).Id != 0)
				{
					goto __obf_state_259_0;
				}
				goto IL_006b;
			__obf_state_259_0:
				((Cfg.Task.CTaskDataCondition)(this)).Id = (((Cfg.Task.CTaskDataCondition)(other)).Id);
				goto IL_006b;
			__obf_state_259_3:
				if (taskCondition_ == null)
				{
					goto __obf_state_259_4;
				}
				goto IL_0073;
			__obf_state_259_2:
				((Cfg.Task.TaskConditionBase)(((Cfg.Task.CTaskDataCondition)(this)).TaskCondition)).MergeFrom((Cfg.Task.TaskConditionBase)(((Cfg.Task.CTaskDataCondition)(other)).TaskCondition));
				goto IL_004b;
			__obf_state_259_4:
				((Cfg.Task.CTaskDataCondition)(this)).TaskCondition = (Cfg.Task.TaskConditionBase)(new TaskConditionBase());
				goto IL_0073;
			__obf_state_259_5:
				if (other.taskCondition_ != null)
				{
					goto __obf_state_259_3;
				}
				goto IL_004b;
			__obf_state_259_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004b:
				goto __obf_state_259_1;
			IL_006b:
				goto __obf_state_259_5;
			IL_0073:
				goto __obf_state_259_2;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 5:
						((Cfg.Task.CTaskDataCondition)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((Cfg.Task.CTaskDataCondition)(this)).TaskCondition = (Cfg.Task.TaskConditionBase)(new TaskConditionBase());
						goto IL_0088;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((Cfg.Task.CTaskDataCondition)(this)).TaskCondition));
						break;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 != (uint)18) ? 7 : 4);
						continue;
					default:
						num = ((num2 == (uint)8) ? 5 : 1);
						continue;
					case 4:
						{
							if (taskCondition_ == null)
							{
								num = 0;
								continue;
							}
							goto IL_0088;
						}
						IL_0088:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
