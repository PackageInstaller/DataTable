namespace Vcm.Protocol
{
	public sealed class ZoneCultivateRedPointClearReq : IMessage<ZoneCultivateRedPointClearReq>, IMessage, IEquatable<ZoneCultivateRedPointClearReq>, IDeepCloneable<ZoneCultivateRedPointClearReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateRedPointClearReq> _parser = new MessageParser<ZoneCultivateRedPointClearReq>(() => new ZoneCultivateRedPointClearReq());

		private UnknownFieldSet _unknownFields;

		public const int RedPointClearListFieldNumber = 1;

		private static readonly FieldCodec<ZoneCultivateRedPointClearItem> _repeated_redPointClearList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<ZoneCultivateRedPointClearItem>)(ZoneCultivateRedPointClearItem.Parser));

		private readonly RepeatedField<ZoneCultivateRedPointClearItem> redPointClearList_ = new RepeatedField<ZoneCultivateRedPointClearItem>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateRedPointClearReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[2107430259 ^ 0x7D9CD543];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateRedPointClearReq.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateRedPointClearItem> RedPointClearList => redPointClearList_;

		[DebuggerNonUserCode]
		public ZoneCultivateRedPointClearReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateRedPointClearReq(ZoneCultivateRedPointClearReq other)
			: this()
		{
			redPointClearList_ = ((RepeatedField<ZoneCultivateRedPointClearItem>)(other.redPointClearList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateRedPointClearReq Clone()
		{
			return new ZoneCultivateRedPointClearReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateRedPointClearReq)(this)).Equals((ZoneCultivateRedPointClearReq)(other as ZoneCultivateRedPointClearReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateRedPointClearReq other)
		{
			int num = ((other != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((other == this) ? 3 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = (((RepeatedField<ZoneCultivateRedPointClearItem>)(redPointClearList_)).Equals((RepeatedField<ZoneCultivateRedPointClearItem>)(other.redPointClearList_)) ? 5 : 4);
					break;
				case 5:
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
					num2 = ExprUtility.Xor((num2), (redPointClearList_.GetHashCode()));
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
				((RepeatedField<ZoneCultivateRedPointClearItem>)(redPointClearList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateRedPointClearItem>)(_repeated_redPointClearList_codec));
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
					num2 += ((RepeatedField<ZoneCultivateRedPointClearItem>)(redPointClearList_)).CalculateSize((FieldCodec<ZoneCultivateRedPointClearItem>)(_repeated_redPointClearList_codec));
					if (_unknownFields != null)
					{
						goto IL_006a;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_006a:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateRedPointClearReq other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<ZoneCultivateRedPointClearItem>)(redPointClearList_)).Add((IEnumerable<ZoneCultivateRedPointClearItem>)(other.redPointClearList_));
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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((RepeatedField<ZoneCultivateRedPointClearItem>)(redPointClearList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateRedPointClearItem>)(_repeated_redPointClearList_codec));
						break;
					default:
						num = ((num2 == (uint)(10)) ? 3 : 1);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
