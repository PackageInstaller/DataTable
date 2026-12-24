namespace Cfg.Taskconf
{
	public sealed class TbTaskData : IMessage<TbTaskData>, IMessage, IEquatable<TbTaskData>, IDeepCloneable<TbTaskData>, IBufferMessage
	{
		private static readonly MessageParser<TbTaskData> _parser = new MessageParser<TbTaskData>(() => new TbTaskData());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CTaskData> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Taskconf.CTaskData>)(Cfg.Taskconf.CTaskData.Parser));

		private readonly RepeatedField<CTaskData> dataList_ = new RepeatedField<CTaskData>();

		[DebuggerNonUserCode]
		public static MessageParser<TbTaskData> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[115];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TbTaskData.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CTaskData> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbTaskData()
		{
		}

		[DebuggerNonUserCode]
		public TbTaskData(TbTaskData other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Taskconf.CTaskData>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbTaskData Clone()
		{
			return new TbTaskData(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.TbTaskData)(this)).Equals((Cfg.Taskconf.TbTaskData)(other as TbTaskData));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbTaskData other)
		{
			int num = ((other != null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((other != this) ? 1 : 4);
					break;
				case 1:
					num = ((!((RepeatedField<Cfg.Taskconf.CTaskData>)(dataList_)).Equals((RepeatedField<Cfg.Taskconf.CTaskData>)(other.dataList_))) ? 0 : 2);
					break;
				case 4:
					return (byte)(1) != 0;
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_002e;
					}
					break;
				}
				break;
				IL_002e:
				num = 1;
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
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<Cfg.Taskconf.CTaskData>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Taskconf.CTaskData>)(_repeated_dataList_codec));
				if (_unknownFields != null)
				{
					num = 1;
					continue;
				}
				return;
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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<Cfg.Taskconf.CTaskData>)(dataList_)).CalculateSize((FieldCodec<Cfg.Taskconf.CTaskData>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0033;
					}
					break;
				}
				break;
				IL_0033:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbTaskData other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Taskconf.CTaskData>)(dataList_)).Add((IEnumerable<Cfg.Taskconf.CTaskData>)(other.dataList_));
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
					default:
						num = ((num2 != (uint)(10)) ? 3 : 1);
						continue;
					case 1:
						((RepeatedField<Cfg.Taskconf.CTaskData>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Taskconf.CTaskData>)(_repeated_dataList_codec));
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
