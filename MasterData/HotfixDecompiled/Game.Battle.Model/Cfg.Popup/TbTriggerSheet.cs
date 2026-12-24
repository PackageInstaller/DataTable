namespace Cfg.Popup
{
	public sealed class TbTriggerSheet : IMessage<TbTriggerSheet>, IMessage, IEquatable<TbTriggerSheet>, IDeepCloneable<TbTriggerSheet>, IBufferMessage
	{
		private static readonly MessageParser<TbTriggerSheet> _parser = new MessageParser<TbTriggerSheet>(() => new TbTriggerSheet());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<TriggerSheet> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<TriggerSheet>)(TriggerSheet.Parser));

		private readonly RepeatedField<TriggerSheet> dataList_ = new RepeatedField<TriggerSheet>();

		[DebuggerNonUserCode]
		public static MessageParser<TbTriggerSheet> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPopupReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbTriggerSheet.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<TriggerSheet> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbTriggerSheet()
		{
		}

		[DebuggerNonUserCode]
		public TbTriggerSheet(TbTriggerSheet other)
			: this()
		{
			dataList_ = ((RepeatedField<TriggerSheet>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbTriggerSheet Clone()
		{
			return new TbTriggerSheet(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbTriggerSheet)(this)).Equals((TbTriggerSheet)(other as TbTriggerSheet));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbTriggerSheet other)
		{
			int num = ((other == null) ? 2 : 5);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other == this) ? 3 : 4);
					break;
				case 4:
					num = (((RepeatedField<TriggerSheet>)(dataList_)).Equals((RepeatedField<TriggerSheet>)(other.dataList_)) ? 0 : 1);
					break;
				case 3:
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				case 0:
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
						goto IL_005b;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_005b:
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
				((RepeatedField<TriggerSheet>)(dataList_)).WriteTo(ref output, (FieldCodec<TriggerSheet>)(_repeated_dataList_codec));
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
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<TriggerSheet>)(dataList_)).CalculateSize((FieldCodec<TriggerSheet>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_006a;
					}
					break;
				}
				break;
				IL_006a:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbTriggerSheet other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<TriggerSheet>)(dataList_)).Add((IEnumerable<TriggerSheet>)(other.dataList_));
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
						num = ((num2 != (uint)(10)) ? 1 : 3);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((RepeatedField<TriggerSheet>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<TriggerSheet>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
