namespace Vcm.Protocol
{
	public sealed class ZoneCultivateMercenaryInfo : IMessage<ZoneCultivateMercenaryInfo>, IMessage, IEquatable<ZoneCultivateMercenaryInfo>, IDeepCloneable<ZoneCultivateMercenaryInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateMercenaryInfo> _parser = new MessageParser<ZoneCultivateMercenaryInfo>(() => new ZoneCultivateMercenaryInfo());

		private UnknownFieldSet _unknownFields;

		public const int MercenaryListFieldNumber = 1;

		private static readonly FieldCodec<ZoneCultivateMercenaryItemInfo> _repeated_mercenaryList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<ZoneCultivateMercenaryItemInfo>)(ZoneCultivateMercenaryItemInfo.Parser));

		private readonly RepeatedField<ZoneCultivateMercenaryItemInfo> mercenaryList_ = new RepeatedField<ZoneCultivateMercenaryItemInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateMercenaryInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((961009273), (-355420265))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateMercenaryInfo.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateMercenaryItemInfo> MercenaryList => mercenaryList_;

		[DebuggerNonUserCode]
		public ZoneCultivateMercenaryInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateMercenaryInfo(ZoneCultivateMercenaryInfo other)
			: this()
		{
			mercenaryList_ = ((RepeatedField<ZoneCultivateMercenaryItemInfo>)(other.mercenaryList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateMercenaryInfo Clone()
		{
			return new ZoneCultivateMercenaryInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateMercenaryInfo)(this)).Equals((ZoneCultivateMercenaryInfo)(other as ZoneCultivateMercenaryInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateMercenaryInfo other)
		{
			int num = ((other != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = (((RepeatedField<ZoneCultivateMercenaryItemInfo>)(mercenaryList_)).Equals((RepeatedField<ZoneCultivateMercenaryItemInfo>)(other.mercenaryList_)) ? 4 : 2);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = ((other == this) ? 3 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= mercenaryList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_005c;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_005c:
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
					((RepeatedField<ZoneCultivateMercenaryItemInfo>)(mercenaryList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateMercenaryItemInfo>)(_repeated_mercenaryList_codec));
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
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneCultivateMercenaryItemInfo>)(mercenaryList_)).CalculateSize((FieldCodec<ZoneCultivateMercenaryItemInfo>)(_repeated_mercenaryList_codec))));
					if (_unknownFields != null)
					{
						goto IL_0062;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0062:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateMercenaryInfo other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<ZoneCultivateMercenaryItemInfo>)(mercenaryList_)).Add((IEnumerable<ZoneCultivateMercenaryItemInfo>)(other.mercenaryList_));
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
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 0:
						((RepeatedField<ZoneCultivateMercenaryItemInfo>)(mercenaryList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateMercenaryItemInfo>)(_repeated_mercenaryList_codec));
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
