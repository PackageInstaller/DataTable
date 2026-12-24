namespace Cfg.Cultivation
{
	public sealed class UnlockTask : IMessage<UnlockTask>, IMessage, IEquatable<UnlockTask>, IDeepCloneable<UnlockTask>, IBufferMessage
	{
		private static readonly MessageParser<UnlockTask> _parser = new MessageParser<UnlockTask>(() => new UnlockTask());

		private UnknownFieldSet _unknownFields;

		public const int InquiryTaskTypeFieldNumber = 1;

		private int inquiryTaskType_;

		public const int TaskIDFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_taskID_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> taskID_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<UnlockTask> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[69];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.UnlockTask.Descriptor;

		[DebuggerNonUserCode]
		public int InquiryTaskType
		{
			get
			{
				return inquiryTaskType_;
			}
			set
			{
				inquiryTaskType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> TaskID => taskID_;

		[DebuggerNonUserCode]
		public UnlockTask()
		{
		}

		[DebuggerNonUserCode]
		public UnlockTask(UnlockTask other)
			: this()
		{
			inquiryTaskType_ = other.inquiryTaskType_;
			taskID_ = ((RepeatedField<int>)(other.taskID_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public UnlockTask Clone()
		{
			return new UnlockTask(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.UnlockTask)(this)).Equals((Cfg.Cultivation.UnlockTask)(other as UnlockTask));
		}

		[DebuggerNonUserCode]
		public bool Equals(UnlockTask other)
		{
			int num = ((other != null) ? 6 : 4);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					num = ((other != this) ? 0 : 3);
					break;
				case 0:
					num = ((((Cfg.Cultivation.UnlockTask)(this)).InquiryTaskType == ((Cfg.Cultivation.UnlockTask)(other)).InquiryTaskType) ? 5 : 1);
					break;
				case 5:
					num = ((!((RepeatedField<int>)(taskID_)).Equals((RepeatedField<int>)(other.taskID_))) ? 7 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 2:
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
				case 3:
					num2 ^= ((Cfg.Cultivation.UnlockTask)(this)).InquiryTaskType.GetHashCode();
					goto IL_00a3;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Cultivation.UnlockTask)(this)).InquiryTaskType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00a3;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (taskID_.GetHashCode()));
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_00a3:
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((RepeatedField<int>)(taskID_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_taskID_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.UnlockTask)(this)).InquiryTaskType));
					break;
				case 2:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				default:
					if (((Cfg.Cultivation.UnlockTask)(this)).InquiryTaskType != 0)
					{
						num = 3;
						continue;
					}
					break;
				}
				num = 1;
			}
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
				default:
					num2 = 0;
					if (((Cfg.Cultivation.UnlockTask)(this)).InquiryTaskType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.UnlockTask)(this)).InquiryTaskType));
					goto IL_0026;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					{
						num2 += ((RepeatedField<int>)(taskID_)).CalculateSize((FieldCodec<int>)(_repeated_taskID_codec));
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0026:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(UnlockTask other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1031_default;
			__obf_state_1031_default:
				if (((Cfg.Cultivation.UnlockTask)(other)).InquiryTaskType != 0)
				{
					goto __obf_state_1031_2;
				}
				goto IL_0050;
			__obf_state_1031_2:
				((Cfg.Cultivation.UnlockTask)(this)).InquiryTaskType = (((Cfg.Cultivation.UnlockTask)(other)).InquiryTaskType);
				goto IL_0050;
			__obf_state_1031_1:
				{
					((RepeatedField<int>)(taskID_)).Add((IEnumerable<int>)(other.taskID_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0050:
				goto __obf_state_1031_1;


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
					case 1:
						if (num2 != (uint)16)
						{
							num = 2;
							continue;
						}
						goto IL_0032;
					case 5:
						((RepeatedField<int>)(taskID_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_taskID_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						if (num2 != (uint)18)
						{
							num = 4;
							continue;
						}
						goto IL_0032;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						((Cfg.Cultivation.UnlockTask)(this)).InquiryTaskType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						{
							num = ((num2 == (uint)8) ? 6 : 1);
							continue;
						}
						IL_0032:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
