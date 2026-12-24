namespace Cfg.Taskconf
{
	public sealed class TbTaskDataCondition : IMessage<TbTaskDataCondition>, IMessage, IEquatable<TbTaskDataCondition>, IDeepCloneable<TbTaskDataCondition>, IBufferMessage
	{
		private static readonly MessageParser<TbTaskDataCondition> _parser = new MessageParser<TbTaskDataCondition>(() => new TbTaskDataCondition());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CTaskDataCondition> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Taskconf.CTaskDataCondition>)(Cfg.Taskconf.CTaskDataCondition.Parser));

		private readonly RepeatedField<CTaskDataCondition> dataList_ = new RepeatedField<CTaskDataCondition>();

		[DebuggerNonUserCode]
		public static MessageParser<TbTaskDataCondition> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[116];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TbTaskDataCondition.Descriptor;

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
			dataList_ = ((RepeatedField<Cfg.Taskconf.CTaskDataCondition>)(other.dataList_)).Clone();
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
			return ((Cfg.Taskconf.TbTaskDataCondition)(this)).Equals((Cfg.Taskconf.TbTaskDataCondition)(other as TbTaskDataCondition));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbTaskDataCondition other)
		{
			int num = ((other != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((!((RepeatedField<Cfg.Taskconf.CTaskDataCondition>)(dataList_)).Equals((RepeatedField<Cfg.Taskconf.CTaskDataCondition>)(other.dataList_))) ? 0 : 4);
					break;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((other == this) ? 3 : 5);
					break;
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
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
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
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<Cfg.Taskconf.CTaskDataCondition>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Taskconf.CTaskDataCondition>)(_repeated_dataList_codec));
				if (_unknownFields != null)
				{
					num = 0;
					continue;
				}
				return;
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
					num2 = 0;
					num2 += ((RepeatedField<Cfg.Taskconf.CTaskDataCondition>)(dataList_)).CalculateSize((FieldCodec<Cfg.Taskconf.CTaskDataCondition>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0062;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_0062:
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
				((RepeatedField<Cfg.Taskconf.CTaskDataCondition>)(dataList_)).Add((IEnumerable<Cfg.Taskconf.CTaskDataCondition>)(other.dataList_));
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
					case 2:
						((RepeatedField<Cfg.Taskconf.CTaskDataCondition>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Taskconf.CTaskDataCondition>)(_repeated_dataList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
