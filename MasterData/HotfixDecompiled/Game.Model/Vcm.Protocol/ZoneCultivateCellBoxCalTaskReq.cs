namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCellBoxCalTaskReq : IMessage<ZoneCultivateCellBoxCalTaskReq>, IMessage, IEquatable<ZoneCultivateCellBoxCalTaskReq>, IDeepCloneable<ZoneCultivateCellBoxCalTaskReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCellBoxCalTaskReq> _parser = new MessageParser<ZoneCultivateCellBoxCalTaskReq>(() => new ZoneCultivateCellBoxCalTaskReq());

		private UnknownFieldSet _unknownFields;

		public const int TaskDataFieldNumber = 1;

		private CellBoxBoardTaskData taskData_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCellBoxCalTaskReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[92];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCellBoxCalTaskReq.Descriptor;

		[DebuggerNonUserCode]
		public CellBoxBoardTaskData TaskData
		{
			get
			{
				return taskData_;
			}
			set
			{
				taskData_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCellBoxCalTaskReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCellBoxCalTaskReq(ZoneCultivateCellBoxCalTaskReq other)
		{
			int num = 0;
			ZoneCultivateCellBoxCalTaskReq zoneCultivateCellBoxCalTaskReq3 = default;
			ZoneCultivateCellBoxCalTaskReq zoneCultivateCellBoxCalTaskReq = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateCellBoxCalTaskReq zoneCultivateCellBoxCalTaskReq2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneCultivateCellBoxCalTaskReq2 = zoneCultivateCellBoxCalTaskReq3;
					obj2 = null;
					goto IL_0060;
				case 3:
					zoneCultivateCellBoxCalTaskReq2 = zoneCultivateCellBoxCalTaskReq3;
					obj2 = ((CellBoxBoardTaskData)(other.taskData_)).Clone();
					goto IL_0060;
				case 1:
					{
						zoneCultivateCellBoxCalTaskReq.taskData_ = (CellBoxBoardTaskData)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCultivateCellBoxCalTaskReq = zoneCultivateCellBoxCalTaskReq2;
					num = 1;
					continue;
				}
				this..ctor();
				if (other.taskData_ == null)
				{
					zoneCultivateCellBoxCalTaskReq3 = this;
					num = 2;
				}
				else
				{
					zoneCultivateCellBoxCalTaskReq3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCellBoxCalTaskReq Clone()
		{
			return new ZoneCultivateCellBoxCalTaskReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCellBoxCalTaskReq)(this)).Equals((ZoneCultivateCellBoxCalTaskReq)(other as ZoneCultivateCellBoxCalTaskReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCellBoxCalTaskReq other)
		{
			int num = ((other != null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 1:
					num = (object.Equals(((ZoneCultivateCellBoxCalTaskReq)(this)).TaskData, ((ZoneCultivateCellBoxCalTaskReq)(other)).TaskData) ? 5 : 2);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 1 : 3);
					break;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 ^= ((ZoneCultivateCellBoxCalTaskReq)(this)).TaskData.GetHashCode();
					goto IL_007b;
				default:
					num2 = 1;
					if (taskData_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_007b;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_007b:
					num = 2;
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
						goto __obf_state_744_default;
			__obf_state_744_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateCellBoxCalTaskReq)(this)).TaskData));
				goto IL_0097;
			__obf_state_744_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_744_default:
				if (taskData_ != null)
				{
					goto __obf_state_744_3;
				}
				goto IL_0097;
			__obf_state_744_1:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_744_2;
					}
					return;
				}
			IL_0097:
				goto __obf_state_744_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateCellBoxCalTaskReq)(this)).TaskData))));
					goto IL_007f;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (taskData_ != null)
						{
							num = 3;
							continue;
						}
						goto IL_007f;
					}
					IL_007f:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCellBoxCalTaskReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_745_default;
			__obf_state_745_0:
				((CellBoxBoardTaskData)(((ZoneCultivateCellBoxCalTaskReq)(this)).TaskData)).MergeFrom((CellBoxBoardTaskData)(((ZoneCultivateCellBoxCalTaskReq)(other)).TaskData));
				goto IL_0066;
			__obf_state_745_default:
				if (other.taskData_ != null)
				{
					goto __obf_state_745_2;
				}
				goto IL_0066;
			__obf_state_745_4:
				((ZoneCultivateCellBoxCalTaskReq)(this)).TaskData = (CellBoxBoardTaskData)(new CellBoxBoardTaskData());
				goto IL_008d;
			__obf_state_745_2:
				if (taskData_ == null)
				{
					goto __obf_state_745_4;
				}
				goto IL_008d;
			__obf_state_745_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_008d:
				goto __obf_state_745_0;
			IL_0066:
				goto __obf_state_745_1;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 != (uint)(10)) ? 3 : 2);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((ZoneCultivateCellBoxCalTaskReq)(this)).TaskData = (CellBoxBoardTaskData)(new CellBoxBoardTaskData());
						goto IL_0047;
					case 2:
						if (taskData_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_0047;
					case 1:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateCellBoxCalTaskReq)(this)).TaskData));
							break;
						}
						IL_0047:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
