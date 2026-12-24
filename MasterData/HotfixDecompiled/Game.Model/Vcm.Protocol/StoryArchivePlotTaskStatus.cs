namespace Vcm.Protocol
{
	public sealed class StoryArchivePlotTaskStatus : IMessage<StoryArchivePlotTaskStatus>, IMessage, IEquatable<StoryArchivePlotTaskStatus>, IDeepCloneable<StoryArchivePlotTaskStatus>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<StoryArchivePlotTaskStatus> _parser = new MessageParser<StoryArchivePlotTaskStatus>(() => new StoryArchivePlotTaskStatus());

		private UnknownFieldSet _unknownFields;

		public const int TaskIdFieldNumber = 1;

		private int taskId_;

		public const int StatusFieldNumber = 2;

		private int status_;

		[DebuggerNonUserCode]
		public static MessageParser<StoryArchivePlotTaskStatus> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[90];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => StoryArchivePlotTaskStatus.Descriptor;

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
		public StoryArchivePlotTaskStatus()
		{
		}

		[DebuggerNonUserCode]
		public StoryArchivePlotTaskStatus(StoryArchivePlotTaskStatus other)
			: this()
		{
			taskId_ = other.taskId_;
			status_ = other.status_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public StoryArchivePlotTaskStatus Clone()
		{
			return new StoryArchivePlotTaskStatus(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((StoryArchivePlotTaskStatus)(this)).Equals((StoryArchivePlotTaskStatus)(other as StoryArchivePlotTaskStatus));
		}

		[DebuggerNonUserCode]
		public bool Equals(StoryArchivePlotTaskStatus other)
		{
			int num = ((other == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other == this) ? 7 : 0);
					break;
				case 5:
					num = ((((StoryArchivePlotTaskStatus)(this)).Status == ((StoryArchivePlotTaskStatus)(other)).Status) ? 6 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((((StoryArchivePlotTaskStatus)(this)).TaskId == ((StoryArchivePlotTaskStatus)(other)).TaskId) ? 5 : 3);
					break;
				case 3:
					return (byte)(0) != 0;
				case 7:
					return (byte)(1) != 0;
				case 6:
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
				case 1:
					num2 = ExprUtility.Xor((num2), (((StoryArchivePlotTaskStatus)(this)).Status.GetHashCode()));
					goto IL_00c0;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (((StoryArchivePlotTaskStatus)(this)).Status != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00c0;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((StoryArchivePlotTaskStatus)(this)).TaskId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0069;
				case 3:
					num2 ^= ((StoryArchivePlotTaskStatus)(this)).TaskId.GetHashCode();
					goto IL_0069;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_0069:
					num = 5;
					continue;
					IL_00c0:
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
						goto __obf_state_185_default;
			__obf_state_185_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_185_4:
				if (((StoryArchivePlotTaskStatus)(this)).Status != 0)
				{
					goto __obf_state_185_2;
				}
				goto IL_0063;
			__obf_state_185_5:
				if (_unknownFields != null)
				{
					goto __obf_state_185_1;
				}
				return;
			__obf_state_185_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StoryArchivePlotTaskStatus)(this)).TaskId));
				goto IL_00ac;
			__obf_state_185_default:
				if (((StoryArchivePlotTaskStatus)(this)).TaskId != 0)
				{
					goto __obf_state_185_3;
				}
				goto IL_00ac;
			__obf_state_185_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StoryArchivePlotTaskStatus)(this)).Status));
					goto IL_0063;
				}
			IL_00ac:
				goto __obf_state_185_4;
			IL_0063:
				goto __obf_state_185_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					if (((StoryArchivePlotTaskStatus)(this)).Status != 0)
					{
						num = 1;
						continue;
					}
					goto IL_004a;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((StoryArchivePlotTaskStatus)(this)).TaskId));
					goto IL_0064;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((StoryArchivePlotTaskStatus)(this)).Status))));
					goto IL_004a;
				default:
					{
						num2 = 0;
						if (((StoryArchivePlotTaskStatus)(this)).TaskId != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0064;
					}
					IL_004a:
					num = 2;
					continue;
					IL_0064:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(StoryArchivePlotTaskStatus other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_186_default;
			__obf_state_186_2:
				if (((StoryArchivePlotTaskStatus)(other)).Status != 0)
				{
					goto __obf_state_186_0;
				}
				goto IL_0071;
			__obf_state_186_0:
				((StoryArchivePlotTaskStatus)(this)).Status = (((StoryArchivePlotTaskStatus)(other)).Status);
				goto IL_0071;
			__obf_state_186_1:
				((StoryArchivePlotTaskStatus)(this)).TaskId = (((StoryArchivePlotTaskStatus)(other)).TaskId);
				goto IL_0079;
			__obf_state_186_default:
				if (((StoryArchivePlotTaskStatus)(other)).TaskId != 0)
				{
					goto __obf_state_186_1;
				}
				goto IL_0079;
			__obf_state_186_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0071:
				goto __obf_state_186_4;
			IL_0079:
				goto __obf_state_186_2;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 != (uint)8) ? 2 : 3);
						continue;
					case 1:
						((StoryArchivePlotTaskStatus)(this)).Status = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 2:
						num = ((num2 != (uint)16) ? 4 : 1);
						continue;
					case 3:
						((StoryArchivePlotTaskStatus)(this)).TaskId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
