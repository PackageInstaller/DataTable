namespace Cfg.Task
{
	public sealed class TbTaskDataCondition : IMessage<TbTaskDataCondition>, IMessage, IEquatable<TbTaskDataCondition>, IDeepCloneable<TbTaskDataCondition>, IBufferMessage
	{
		private static readonly MessageParser<TbTaskDataCondition> _parser = new MessageParser<TbTaskDataCondition>(() => new TbTaskDataCondition());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CTaskDataCondition> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Task.CTaskDataCondition>)(Cfg.Task.CTaskDataCondition.Parser));

		private readonly RepeatedField<CTaskDataCondition> dataList_ = new RepeatedField<CTaskDataCondition>();

		[DebuggerNonUserCode]
		public static MessageParser<TbTaskDataCondition> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[62];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TbTaskDataCondition.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CTaskDataCondition> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbTaskDataCondition()
		{
		}

		[DebuggerNonUserCode]
		public TbTaskDataCondition(TbTaskDataCondition other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Task.CTaskDataCondition>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbTaskDataCondition Clone()
		{
			return new TbTaskDataCondition(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TbTaskDataCondition)(this)).Equals((Cfg.Task.TbTaskDataCondition)(other as TbTaskDataCondition));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbTaskDataCondition other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 4 : 5);
					break;
				case 5:
					num = ((!((RepeatedField<Cfg.Task.CTaskDataCondition>)(dataList_)).Equals((RepeatedField<Cfg.Task.CTaskDataCondition>)(other.dataList_))) ? 1 : 2);
					break;
				case 2:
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
				default:
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_0053;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0053:
				num = 0;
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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((RepeatedField<Cfg.Task.CTaskDataCondition>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Task.CTaskDataCondition>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						break;
					}
					return;
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 0;
			}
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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<Cfg.Task.CTaskDataCondition>)(dataList_)).CalculateSize((FieldCodec<Cfg.Task.CTaskDataCondition>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_006b;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_006b:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbTaskDataCondition other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Task.CTaskDataCondition>)(dataList_)).Add((IEnumerable<Cfg.Task.CTaskDataCondition>)(other.dataList_));
				_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
			}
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
						num = 3;
						continue;
					case 2:
						((RepeatedField<Cfg.Task.CTaskDataCondition>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Task.CTaskDataCondition>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 == (uint)(10)) ? 2 : 1);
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
