namespace Cfg.Cultivation
{
	public sealed class TbCultivationPvSet : IMessage<TbCultivationPvSet>, IMessage, IEquatable<TbCultivationPvSet>, IDeepCloneable<TbCultivationPvSet>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationPvSet> _parser = new MessageParser<TbCultivationPvSet>(() => new TbCultivationPvSet());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationPvSet> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CCultivationPvSet>)(CCultivationPvSet.Parser));

		private readonly RepeatedField<CCultivationPvSet> dataList_ = new RepeatedField<CCultivationPvSet>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationPvSet> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[97];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbCultivationPvSet.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationPvSet> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationPvSet()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationPvSet(TbCultivationPvSet other)
			: this()
		{
			dataList_ = ((RepeatedField<CCultivationPvSet>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationPvSet Clone()
		{
			return new TbCultivationPvSet(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbCultivationPvSet)(this)).Equals((TbCultivationPvSet)(other as TbCultivationPvSet));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationPvSet other)
		{
			int num = ((other != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 5:
					num = ((!((RepeatedField<CCultivationPvSet>)(dataList_)).Equals((RepeatedField<CCultivationPvSet>)(other.dataList_))) ? 0 : 1);
					break;
				case 0:
					return (byte)(0) != 0;
				case 2:
					num = ((other != this) ? 5 : 4);
					break;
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
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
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
				((RepeatedField<CCultivationPvSet>)(dataList_)).WriteTo(ref output, (FieldCodec<CCultivationPvSet>)(_repeated_dataList_codec));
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
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<CCultivationPvSet>)(dataList_)).CalculateSize((FieldCodec<CCultivationPvSet>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_003c;
					}
					break;
				}
				break;
				IL_003c:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCultivationPvSet other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CCultivationPvSet>)(dataList_)).Add((IEnumerable<CCultivationPvSet>)(other.dataList_));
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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((RepeatedField<CCultivationPvSet>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CCultivationPvSet>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
