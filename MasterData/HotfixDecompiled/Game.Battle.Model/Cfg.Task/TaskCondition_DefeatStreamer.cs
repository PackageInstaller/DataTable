namespace Cfg.Task
{
	public sealed class TaskCondition_DefeatStreamer : IMessage<TaskCondition_DefeatStreamer>, IMessage, IEquatable<TaskCondition_DefeatStreamer>, IDeepCloneable<TaskCondition_DefeatStreamer>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_DefeatStreamer> _parser = new MessageParser<TaskCondition_DefeatStreamer>(() => new TaskCondition_DefeatStreamer());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int IpidFieldNumber = 2;

		private int ipid_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_DefeatStreamer> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((204414885), (71198922))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_DefeatStreamer.Descriptor;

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
		public int Ipid
		{
			get
			{
				return ipid_;
			}
			set
			{
				ipid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_DefeatStreamer()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_DefeatStreamer(TaskCondition_DefeatStreamer other)
			: this()
		{
			cnt_ = other.cnt_;
			ipid_ = other.ipid_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_DefeatStreamer Clone()
		{
			return new TaskCondition_DefeatStreamer(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_DefeatStreamer)(this)).Equals((Cfg.Task.TaskCondition_DefeatStreamer)(other as TaskCondition_DefeatStreamer));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_DefeatStreamer other)
		{
			int num = ((other != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other == this) ? 4 : 2);
					break;
				case 2:
					num = ((((Cfg.Task.TaskCondition_DefeatStreamer)(this)).Cnt == ((Cfg.Task.TaskCondition_DefeatStreamer)(other)).Cnt) ? 6 : 7);
					break;
				case 4:
					return (byte)(1) != 0;
				case 6:
					num = ((((Cfg.Task.TaskCondition_DefeatStreamer)(this)).Ipid != ((Cfg.Task.TaskCondition_DefeatStreamer)(other)).Ipid) ? 5 : 1);
					break;
				case 5:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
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
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_DefeatStreamer)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_009c;
				case 0:
					num2 ^= ((Cfg.Task.TaskCondition_DefeatStreamer)(this)).Cnt.GetHashCode();
					goto IL_009c;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					if (((Cfg.Task.TaskCondition_DefeatStreamer)(this)).Ipid != 0)
					{
						num = 2;
						continue;
					}
					goto IL_003b;
				case 2:
					{
						num2 ^= ((Cfg.Task.TaskCondition_DefeatStreamer)(this)).Ipid.GetHashCode();
						goto IL_003b;
					}
					IL_009c:
					num = 4;
					continue;
					IL_003b:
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
						goto __obf_state_340_default;
			__obf_state_340_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_340_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_DefeatStreamer)(this)).Ipid));
				goto IL_00b7;
			__obf_state_340_default:
				if (((Cfg.Task.TaskCondition_DefeatStreamer)(this)).Cnt != 0)
				{
					goto __obf_state_340_0;
				}
				goto IL_007c;
			__obf_state_340_3:
				if (((Cfg.Task.TaskCondition_DefeatStreamer)(this)).Ipid != 0)
				{
					goto __obf_state_340_1;
				}
				goto IL_00b7;
			__obf_state_340_4:
				if (_unknownFields != null)
				{
					goto __obf_state_340_5;
				}
				return;
			__obf_state_340_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_DefeatStreamer)(this)).Cnt));
					goto IL_007c;
				}
			IL_00b7:
				goto __obf_state_340_4;
			IL_007c:
				goto __obf_state_340_3;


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
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_DefeatStreamer)(this)).Cnt));
					goto IL_006e;
				case 4:
					if (((Cfg.Task.TaskCondition_DefeatStreamer)(this)).Ipid != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0066;
				case 3:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_DefeatStreamer)(this)).Ipid))));
					goto IL_0066;
				default:
					num2 = 0;
					if (((Cfg.Task.TaskCondition_DefeatStreamer)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_006e;
				case 5:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0066:
					num = 3;
					continue;
					IL_006e:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_DefeatStreamer other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_341_default;
			__obf_state_341_1:
				((Cfg.Task.TaskCondition_DefeatStreamer)(this)).Ipid = (((Cfg.Task.TaskCondition_DefeatStreamer)(other)).Ipid);
				goto IL_0085;
			__obf_state_341_3:
				if (((Cfg.Task.TaskCondition_DefeatStreamer)(other)).Ipid != 0)
				{
					goto __obf_state_341_1;
				}
				goto IL_0085;
			__obf_state_341_default:
				if (((Cfg.Task.TaskCondition_DefeatStreamer)(other)).Cnt != 0)
				{
					goto __obf_state_341_2;
				}
				goto IL_00a0;
			__obf_state_341_2:
				((Cfg.Task.TaskCondition_DefeatStreamer)(this)).Cnt = (((Cfg.Task.TaskCondition_DefeatStreamer)(other)).Cnt);
				goto IL_00a0;
			__obf_state_341_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00a0:
				goto __obf_state_341_3;
			IL_0085:
				goto __obf_state_341_4;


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
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 1:
						((Cfg.Task.TaskCondition_DefeatStreamer)(this)).Ipid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((Cfg.Task.TaskCondition_DefeatStreamer)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 4);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						num = ((num2 == (uint)16) ? 1 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
