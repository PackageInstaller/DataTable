namespace Vcm.Protocol
{
	public sealed class ZoneNewbieGuideSetReq : IMessage<ZoneNewbieGuideSetReq>, IMessage, IEquatable<ZoneNewbieGuideSetReq>, IDeepCloneable<ZoneNewbieGuideSetReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneNewbieGuideSetReq> _parser = new MessageParser<ZoneNewbieGuideSetReq>(() => new ZoneNewbieGuideSetReq());

		private UnknownFieldSet _unknownFields;

		public const int NewbieGuideListFieldNumber = 1;

		private static readonly FieldCodec<NewbieGuideMsg> _repeated_newbieGuideList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<NewbieGuideMsg>)(NewbieGuideMsg.Parser));

		private readonly RepeatedField<NewbieGuideMsg> newbieGuideList_ = new RepeatedField<NewbieGuideMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneNewbieGuideSetReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[28];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneNewbieGuideSetReq.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<NewbieGuideMsg> NewbieGuideList => newbieGuideList_;

		[DebuggerNonUserCode]
		public ZoneNewbieGuideSetReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneNewbieGuideSetReq(ZoneNewbieGuideSetReq other)
			: this()
		{
			newbieGuideList_ = ((RepeatedField<NewbieGuideMsg>)(other.newbieGuideList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneNewbieGuideSetReq Clone()
		{
			return new ZoneNewbieGuideSetReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneNewbieGuideSetReq)(this)).Equals((ZoneNewbieGuideSetReq)(other as ZoneNewbieGuideSetReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneNewbieGuideSetReq other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = (((RepeatedField<NewbieGuideMsg>)(newbieGuideList_)).Equals((RepeatedField<NewbieGuideMsg>)(other.newbieGuideList_)) ? 1 : 4);
					break;
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((other != this) ? 5 : 2);
					break;
				case 4:
					return (byte)(0) != 0;
				case 1:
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 = ExprUtility.Xor((num2), (newbieGuideList_.GetHashCode()));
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
				((RepeatedField<NewbieGuideMsg>)(newbieGuideList_)).WriteTo(ref output, (FieldCodec<NewbieGuideMsg>)(_repeated_newbieGuideList_codec));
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
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<NewbieGuideMsg>)(newbieGuideList_)).CalculateSize((FieldCodec<NewbieGuideMsg>)(_repeated_newbieGuideList_codec))));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneNewbieGuideSetReq other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<NewbieGuideMsg>)(newbieGuideList_)).Add((IEnumerable<NewbieGuideMsg>)(other.newbieGuideList_));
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
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 3);
						continue;
					case 1:
						((RepeatedField<NewbieGuideMsg>)(newbieGuideList_)).AddEntriesFrom(ref input, (FieldCodec<NewbieGuideMsg>)(_repeated_newbieGuideList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
