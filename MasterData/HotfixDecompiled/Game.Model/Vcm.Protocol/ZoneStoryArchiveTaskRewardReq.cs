namespace Vcm.Protocol
{
	public sealed class ZoneStoryArchiveTaskRewardReq : IMessage<ZoneStoryArchiveTaskRewardReq>, IMessage, IEquatable<ZoneStoryArchiveTaskRewardReq>, IDeepCloneable<ZoneStoryArchiveTaskRewardReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneStoryArchiveTaskRewardReq> _parser = new MessageParser<ZoneStoryArchiveTaskRewardReq>(() => new ZoneStoryArchiveTaskRewardReq());

		private UnknownFieldSet _unknownFields;

		public const int TaskIdFieldNumber = 1;

		private int taskId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneStoryArchiveTaskRewardReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleStoryArchiveReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneStoryArchiveTaskRewardReq.Descriptor;

		[DebuggerNonUserCode]
		public int TaskId
		{
			get
			{
				return taskId_;
			}
			set
			{
				taskId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchiveTaskRewardReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchiveTaskRewardReq(ZoneStoryArchiveTaskRewardReq other)
			: this()
		{
			taskId_ = other.taskId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchiveTaskRewardReq Clone()
		{
			return new ZoneStoryArchiveTaskRewardReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneStoryArchiveTaskRewardReq)(this)).Equals((ZoneStoryArchiveTaskRewardReq)(other as ZoneStoryArchiveTaskRewardReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneStoryArchiveTaskRewardReq other)
		{
			int num = ((other != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 5 : 4);
					break;
				case 4:
					return (byte)(1) != 0;
				case 5:
					num = ((((ZoneStoryArchiveTaskRewardReq)(this)).TaskId == ((ZoneStoryArchiveTaskRewardReq)(other)).TaskId) ? 1 : 3);
					break;
				case 1:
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
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneStoryArchiveTaskRewardReq)(this)).TaskId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_007c;
				case 1:
					num2 ^= ((ZoneStoryArchiveTaskRewardReq)(this)).TaskId.GetHashCode();
					goto IL_007c;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_007c:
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
						goto __obf_state_1124_default;
			__obf_state_1124_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneStoryArchiveTaskRewardReq)(this)).TaskId));
				goto IL_001e;
			__obf_state_1124_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1124_3;
				}
				return;
			__obf_state_1124_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1124_default:
				{
					if (((ZoneStoryArchiveTaskRewardReq)(this)).TaskId != 0)
					{
						goto __obf_state_1124_1;
					}
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_1124_0;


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
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((ZoneStoryArchiveTaskRewardReq)(this)).TaskId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0089;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneStoryArchiveTaskRewardReq)(this)).TaskId));
					goto IL_0089;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0089:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneStoryArchiveTaskRewardReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1125_default;
			__obf_state_1125_default:
				if (((ZoneStoryArchiveTaskRewardReq)(other)).TaskId != 0)
				{
					goto __obf_state_1125_1;
				}
				goto IL_0034;
			__obf_state_1125_1:
				((ZoneStoryArchiveTaskRewardReq)(this)).TaskId = (((ZoneStoryArchiveTaskRewardReq)(other)).TaskId);
				goto IL_0034;
			__obf_state_1125_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0034:
				goto __obf_state_1125_2;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 3:
						((ZoneStoryArchiveTaskRewardReq)(this)).TaskId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 1 : 3);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
