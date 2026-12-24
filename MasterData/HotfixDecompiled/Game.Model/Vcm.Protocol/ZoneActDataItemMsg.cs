namespace Vcm.Protocol
{
	public sealed class ZoneActDataItemMsg : IMessage<ZoneActDataItemMsg>, IMessage, IEquatable<ZoneActDataItemMsg>, IDeepCloneable<ZoneActDataItemMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneActDataItemMsg> _parser = new MessageParser<ZoneActDataItemMsg>(() => new ZoneActDataItemMsg());

		private UnknownFieldSet _unknownFields;

		public const int ActIdFieldNumber = 1;

		private int actId_;

		public const int StatusFieldNumber = 2;

		private int status_;

		public const int TaskListFieldNumber = 11;

		private static readonly FieldCodec<ZoneActTaskDataItemMsg> _repeated_taskList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<ZoneActTaskDataItemMsg>)(ZoneActTaskDataItemMsg.Parser));

		private readonly RepeatedField<ZoneActTaskDataItemMsg> taskList_ = new RepeatedField<ZoneActTaskDataItemMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneActDataItemMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[126];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneActDataItemMsg.Descriptor;

		[DebuggerNonUserCode]
		public int ActId
		{
			get
			{
				return actId_;
			}
			set
			{
				actId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Status
		{
			get
			{
				return status_;
			}
			set
			{
				status_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneActTaskDataItemMsg> TaskList => taskList_;

		[DebuggerNonUserCode]
		public ZoneActDataItemMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneActDataItemMsg(ZoneActDataItemMsg other)
			: this()
		{
			actId_ = other.actId_;
			status_ = other.status_;
			taskList_ = ((RepeatedField<ZoneActTaskDataItemMsg>)(other.taskList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneActDataItemMsg Clone()
		{
			return new ZoneActDataItemMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneActDataItemMsg)(this)).Equals((ZoneActDataItemMsg)(other as ZoneActDataItemMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneActDataItemMsg other)
		{
			int num = ((other == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)(0) != 0;
				case 9:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = (((RepeatedField<ZoneActTaskDataItemMsg>)(taskList_)).Equals((RepeatedField<ZoneActTaskDataItemMsg>)(other.taskList_)) ? 6 : 8);
					break;
				case 5:
					num = ((((ZoneActDataItemMsg)(this)).Status != ((ZoneActDataItemMsg)(other)).Status) ? 7 : 0);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((ZoneActDataItemMsg)(this)).ActId != ((ZoneActDataItemMsg)(other)).ActId) ? 3 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 9 : 4);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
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
				case 0:
					num2 ^= ((ZoneActDataItemMsg)(this)).ActId.GetHashCode();
					goto IL_0026;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((ZoneActDataItemMsg)(this)).ActId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0026;
				case 1:
					num2 ^= taskList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 3:
					if (((ZoneActDataItemMsg)(this)).Status != 0)
					{
						num = 4;
						continue;
					}
					goto IL_002e;
				case 4:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneActDataItemMsg)(this)).Status.GetHashCode()));
						goto IL_002e;
					}
					IL_002e:
					num = 1;
					continue;
					IL_0026:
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
						goto __obf_state_249_default;
			__obf_state_249_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_249_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneActDataItemMsg)(this)).ActId));
				goto IL_00d6;
			__obf_state_249_1:
				((RepeatedField<ZoneActTaskDataItemMsg>)(taskList_)).WriteTo(ref output, (FieldCodec<ZoneActTaskDataItemMsg>)(_repeated_taskList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_249_4;
				}
				return;
			__obf_state_249_default:
				if (((ZoneActDataItemMsg)(this)).ActId != 0)
				{
					goto __obf_state_249_0;
				}
				goto IL_00d6;
			__obf_state_249_3:
				if (((ZoneActDataItemMsg)(this)).Status != 0)
				{
					goto __obf_state_249_5;
				}
				goto IL_006f;
			__obf_state_249_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneActDataItemMsg)(this)).Status));
					goto IL_006f;
				}
			IL_006f:
				goto __obf_state_249_1;
			IL_00d6:
				goto __obf_state_249_3;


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
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneActDataItemMsg)(this)).ActId));
					goto IL_009f;
				default:
					num2 = 0;
					if (((ZoneActDataItemMsg)(this)).ActId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_009f;
				case 1:
					num2 += ((RepeatedField<ZoneActTaskDataItemMsg>)(taskList_)).CalculateSize((FieldCodec<ZoneActTaskDataItemMsg>)(_repeated_taskList_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneActDataItemMsg)(this)).Status))));
					goto IL_004c;
				case 3:
					if (((ZoneActDataItemMsg)(this)).Status != 0)
					{
						num = 0;
						continue;
					}
					goto IL_004c;
				case 2:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_009f:
					num = 3;
					continue;
					IL_004c:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneActDataItemMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_250_default;
			__obf_state_250_0:
				((ZoneActDataItemMsg)(this)).Status = (((ZoneActDataItemMsg)(other)).Status);
				goto IL_0079;
			__obf_state_250_default:
				if (((ZoneActDataItemMsg)(other)).ActId != 0)
				{
					goto __obf_state_250_1;
				}
				goto IL_0090;
			__obf_state_250_1:
				((ZoneActDataItemMsg)(this)).ActId = (((ZoneActDataItemMsg)(other)).ActId);
				goto IL_0090;
			__obf_state_250_3:
				if (((ZoneActDataItemMsg)(other)).Status != 0)
				{
					goto __obf_state_250_0;
				}
				goto IL_0079;
			__obf_state_250_4:
				{
					((RepeatedField<ZoneActTaskDataItemMsg>)(taskList_)).Add((IEnumerable<ZoneActTaskDataItemMsg>)(other.taskList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0079:
				goto __obf_state_250_4;
			IL_0090:
				goto __obf_state_250_3;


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
					case 4:
						num = ((num2 == (uint)90) ? 7 : 5);
						continue;
					case 7:
						((RepeatedField<ZoneActTaskDataItemMsg>)(taskList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneActTaskDataItemMsg>)(_repeated_taskList_codec));
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						num = ((num2 != (uint)16) ? 4 : 0);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						((ZoneActDataItemMsg)(this)).ActId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((ZoneActDataItemMsg)(this)).Status = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 6);
						continue;
					}
					break;
				}
			}
		}
	}
}
