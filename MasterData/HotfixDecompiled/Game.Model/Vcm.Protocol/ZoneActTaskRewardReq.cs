namespace Vcm.Protocol
{
	public sealed class ZoneActTaskRewardReq : IMessage<ZoneActTaskRewardReq>, IMessage, IEquatable<ZoneActTaskRewardReq>, IDeepCloneable<ZoneActTaskRewardReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneActTaskRewardReq> _parser = new MessageParser<ZoneActTaskRewardReq>(() => new ZoneActTaskRewardReq());

		private UnknownFieldSet _unknownFields;

		public const int ActIdFieldNumber = 1;

		private int actId_;

		public const int TaskIdFieldNumber = 2;

		private int taskId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneActTaskRewardReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneActTaskRewardReq.Descriptor;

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
		public ZoneActTaskRewardReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneActTaskRewardReq(ZoneActTaskRewardReq other)
			: this()
		{
			actId_ = other.actId_;
			taskId_ = other.taskId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneActTaskRewardReq Clone()
		{
			return new ZoneActTaskRewardReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneActTaskRewardReq)(this)).Equals((ZoneActTaskRewardReq)(other as ZoneActTaskRewardReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneActTaskRewardReq other)
		{
			int num = ((other == null) ? 2 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((ZoneActTaskRewardReq)(this)).TaskId == ((ZoneActTaskRewardReq)(other)).TaskId) ? 3 : 1);
					break;
				case 7:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other == this) ? 7 : 6);
					break;
				case 1:
					return (byte)(0) != 0;
				case 6:
					num = ((((ZoneActTaskRewardReq)(this)).ActId != ((ZoneActTaskRewardReq)(other)).ActId) ? 4 : 0);
					break;
				case 4:
					return (byte)(0) != 0;
				case 3:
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
					if (((ZoneActTaskRewardReq)(this)).ActId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_008a;
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 1:
					num2 ^= ((ZoneActTaskRewardReq)(this)).TaskId.GetHashCode();
					goto IL_0077;
				case 4:
					num2 ^= ((ZoneActTaskRewardReq)(this)).ActId.GetHashCode();
					goto IL_008a;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					{
						if (((ZoneActTaskRewardReq)(this)).TaskId != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0077;
					}
					IL_0077:
					num = 0;
					continue;
					IL_008a:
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
						goto __obf_state_343_default;
			__obf_state_343_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneActTaskRewardReq)(this)).ActId));
				goto IL_0041;
			__obf_state_343_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_343_2:
				if (_unknownFields != null)
				{
					goto __obf_state_343_5;
				}
				return;
			__obf_state_343_4:
				if (((ZoneActTaskRewardReq)(this)).TaskId != 0)
				{
					goto __obf_state_343_1;
				}
				goto IL_0031;
			__obf_state_343_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneActTaskRewardReq)(this)).TaskId));
				goto IL_0031;
			__obf_state_343_default:
				{
					if (((ZoneActTaskRewardReq)(this)).ActId != 0)
					{
						goto __obf_state_343_0;
					}
					goto IL_0041;
				}
			IL_0031:
				goto __obf_state_343_2;
			IL_0041:
				goto __obf_state_343_4;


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
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneActTaskRewardReq)(this)).ActId));
					goto IL_009e;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					if (((ZoneActTaskRewardReq)(this)).TaskId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0031;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneActTaskRewardReq)(this)).TaskId));
					goto IL_0031;
				default:
					{
						num2 = 0;
						if (((ZoneActTaskRewardReq)(this)).ActId != 0)
						{
							num = 0;
							continue;
						}
						goto IL_009e;
					}
					IL_0031:
					num = 3;
					continue;
					IL_009e:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneActTaskRewardReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_344_default;
			__obf_state_344_default:
				if (((ZoneActTaskRewardReq)(other)).ActId != 0)
				{
					goto __obf_state_344_1;
				}
				goto IL_0079;
			__obf_state_344_0:
				((ZoneActTaskRewardReq)(this)).TaskId = (((ZoneActTaskRewardReq)(other)).TaskId);
				goto IL_0081;
			__obf_state_344_1:
				((ZoneActTaskRewardReq)(this)).ActId = (((ZoneActTaskRewardReq)(other)).ActId);
				goto IL_0079;
			__obf_state_344_4:
				if (((ZoneActTaskRewardReq)(other)).TaskId != 0)
				{
					goto __obf_state_344_0;
				}
				goto IL_0081;
			__obf_state_344_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0079:
				goto __obf_state_344_4;
			IL_0081:
				goto __obf_state_344_2;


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
					case 1:
						((ZoneActTaskRewardReq)(this)).ActId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 != (uint)16) ? 0 : 5);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					default:
						num = ((num2 != (uint)8) ? 4 : 1);
						continue;
					case 5:
						((ZoneActTaskRewardReq)(this)).TaskId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
