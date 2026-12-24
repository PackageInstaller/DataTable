namespace Vcm.Protocol
{
	public sealed class ZoneChessBagInfo : IMessage<ZoneChessBagInfo>, IMessage, IEquatable<ZoneChessBagInfo>, IDeepCloneable<ZoneChessBagInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneChessBagInfo> _parser = new MessageParser<ZoneChessBagInfo>(() => new ZoneChessBagInfo());

		private UnknownFieldSet _unknownFields;

		public const int BagListFieldNumber = 1;

		private static readonly FieldCodec<ZoneChessBagBagInfo> _repeated_bagList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<ZoneChessBagBagInfo>)(ZoneChessBagBagInfo.Parser));

		private readonly RepeatedField<ZoneChessBagBagInfo> bagList_ = new RepeatedField<ZoneChessBagBagInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneChessBagInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleChessReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneChessBagInfo.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneChessBagBagInfo> BagList => bagList_;

		[DebuggerNonUserCode]
		public ZoneChessBagInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneChessBagInfo(ZoneChessBagInfo other)
			: this()
		{
			bagList_ = ((RepeatedField<ZoneChessBagBagInfo>)(other.bagList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneChessBagInfo Clone()
		{
			return new ZoneChessBagInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneChessBagInfo)(this)).Equals((ZoneChessBagInfo)(other as ZoneChessBagInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneChessBagInfo other)
		{
			int num = ((other == null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!((RepeatedField<ZoneChessBagBagInfo>)(bagList_)).Equals((RepeatedField<ZoneChessBagBagInfo>)(other.bagList_))) ? 1 : 0);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 4 : 2);
					break;
				case 0:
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
					num2 ^= bagList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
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
				((RepeatedField<ZoneChessBagBagInfo>)(bagList_)).WriteTo(ref output, (FieldCodec<ZoneChessBagBagInfo>)(_repeated_bagList_codec));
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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneChessBagBagInfo>)(bagList_)).CalculateSize((FieldCodec<ZoneChessBagBagInfo>)(_repeated_bagList_codec))));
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
		public void MergeFrom(ZoneChessBagInfo other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<ZoneChessBagBagInfo>)(bagList_)).Add((IEnumerable<ZoneChessBagBagInfo>)(other.bagList_));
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
						num = ((num2 == (uint)(10)) ? 1 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((RepeatedField<ZoneChessBagBagInfo>)(bagList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneChessBagBagInfo>)(_repeated_bagList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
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
