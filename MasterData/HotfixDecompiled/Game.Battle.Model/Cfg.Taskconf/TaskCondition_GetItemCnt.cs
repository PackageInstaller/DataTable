namespace Cfg.Taskconf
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2121671537), (-2121671549))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_GetItemCnt.Descriptor;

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
			return ((Cfg.Taskconf.TaskCondition_GetItemCnt)(this)).Equals((Cfg.Taskconf.TaskCondition_GetItemCnt)(other as TaskCondition_GetItemCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_GetItemCnt other)
		{
			int num = ((other != null) ? 6 : 0);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				case 6:
					num = ((other == this) ? 5 : 3);
					break;
				case 3:
					num = ((((Cfg.Taskconf.TaskCondition_GetItemCnt)(this)).ItemCnt == ((Cfg.Taskconf.TaskCondition_GetItemCnt)(other)).ItemCnt) ? 2 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((Cfg.Taskconf.TaskCondition_GetItemCnt)(this)).ItemId != ((Cfg.Taskconf.TaskCondition_GetItemCnt)(other)).ItemId) ? 4 : 7);
					break;
				case 7:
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
				case 1:
					num2 ^= ((Cfg.Taskconf.TaskCondition_GetItemCnt)(this)).ItemId.GetHashCode();
					goto IL_0059;
				case 4:
					num2 ^= ((Cfg.Taskconf.TaskCondition_GetItemCnt)(this)).ItemCnt.GetHashCode();
					goto IL_0061;
				case 2:
					if (((Cfg.Taskconf.TaskCondition_GetItemCnt)(this)).ItemId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0059;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				default:
					{
						num2 = 1;
						if (((Cfg.Taskconf.TaskCondition_GetItemCnt)(this)).ItemCnt != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0061;
					}
					IL_0061:
					num = 2;
					continue;
					IL_0059:
					num = 0;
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
						goto __obf_state_63_default;
			__obf_state_63_0:
				if (_unknownFields != null)
				{
					goto __obf_state_63_5;
				}
				return;
			__obf_state_63_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_63_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_GetItemCnt)(this)).ItemId));
				goto IL_00c2;
			__obf_state_63_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_GetItemCnt)(this)).ItemCnt));
				goto IL_0084;
			__obf_state_63_default:
				if (((Cfg.Taskconf.TaskCondition_GetItemCnt)(this)).ItemCnt != 0)
				{
					goto __obf_state_63_4;
				}
				goto IL_0084;
			__obf_state_63_1:
				{
					if (((Cfg.Taskconf.TaskCondition_GetItemCnt)(this)).ItemId != 0)
					{
						goto __obf_state_63_2;
					}
					goto IL_00c2;
				}
			IL_0084:
				goto __obf_state_63_1;
			IL_00c2:
				goto __obf_state_63_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_GetItemCnt)(this)).ItemCnt));
					goto IL_0094;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Taskconf.TaskCondition_GetItemCnt)(this)).ItemCnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0094;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_GetItemCnt)(this)).ItemId));
					goto IL_009f;
				case 2:
					{
						if (((Cfg.Taskconf.TaskCondition_GetItemCnt)(this)).ItemId != 0)
						{
							num = 5;
							continue;
						}
						goto IL_009f;
					}
					IL_009f:
					num = 3;
					continue;
					IL_0094:
					num = 2;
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
						goto __obf_state_64_default;
			__obf_state_64_4:
				if (((Cfg.Taskconf.TaskCondition_GetItemCnt)(other)).ItemId != 0)
				{
					goto __obf_state_64_3;
				}
				goto IL_0058;
			__obf_state_64_2:
				((Cfg.Taskconf.TaskCondition_GetItemCnt)(this)).ItemCnt = (((Cfg.Taskconf.TaskCondition_GetItemCnt)(other)).ItemCnt);
				goto IL_0031;
			__obf_state_64_3:
				((Cfg.Taskconf.TaskCondition_GetItemCnt)(this)).ItemId = (((Cfg.Taskconf.TaskCondition_GetItemCnt)(other)).ItemId);
				goto IL_0058;
			__obf_state_64_default:
				if (((Cfg.Taskconf.TaskCondition_GetItemCnt)(other)).ItemCnt != 0)
				{
					goto __obf_state_64_2;
				}
				goto IL_0031;
			__obf_state_64_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0058:
				goto __obf_state_64_0;
			IL_0031:
				goto __obf_state_64_4;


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
					case 4:
						((Cfg.Taskconf.TaskCondition_GetItemCnt)(this)).ItemCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					default:
						num = ((num2 != (uint)8) ? 0 : 4);
						continue;
					case 0:
						num = ((num2 == (uint)16) ? 1 : 2);
						continue;
					case 1:
						((Cfg.Taskconf.TaskCondition_GetItemCnt)(this)).ItemId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
