namespace Cfg.Cultivation
{
	public sealed class TBDiaryCultivation : IMessage<TBDiaryCultivation>, IMessage, IEquatable<TBDiaryCultivation>, IDeepCloneable<TBDiaryCultivation>, IBufferMessage
	{
		private static readonly MessageParser<TBDiaryCultivation> _parser = new MessageParser<TBDiaryCultivation>(() => new TBDiaryCultivation());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CDiaryCultivation> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CDiaryCultivation>)(CDiaryCultivation.Parser));

		private readonly RepeatedField<CDiaryCultivation> dataList_ = new RepeatedField<CDiaryCultivation>();

		[DebuggerNonUserCode]
		public static MessageParser<TBDiaryCultivation> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[112];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TBDiaryCultivation.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CDiaryCultivation> DataList => dataList_;

		[DebuggerNonUserCode]
		public TBDiaryCultivation()
		{
		}

		[DebuggerNonUserCode]
		public TBDiaryCultivation(TBDiaryCultivation other)
			: this()
		{
			dataList_ = ((RepeatedField<CDiaryCultivation>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TBDiaryCultivation Clone()
		{
			return new TBDiaryCultivation(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TBDiaryCultivation)(this)).Equals((TBDiaryCultivation)(other as TBDiaryCultivation));
		}

		[DebuggerNonUserCode]
		public bool Equals(TBDiaryCultivation other)
		{
			int num = ((other != null) ? 4 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other == this) ? 3 : 5);
					break;
				case 5:
					num = (((RepeatedField<CDiaryCultivation>)(dataList_)).Equals((RepeatedField<CDiaryCultivation>)(other.dataList_)) ? 2 : 0);
					break;
				case 3:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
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
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_004a;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_004a:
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
				((RepeatedField<CDiaryCultivation>)(dataList_)).WriteTo(ref output, (FieldCodec<CDiaryCultivation>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CDiaryCultivation>)(dataList_)).CalculateSize((FieldCodec<CDiaryCultivation>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0044;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0044:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TBDiaryCultivation other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CDiaryCultivation>)(dataList_)).Add((IEnumerable<CDiaryCultivation>)(other.dataList_));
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
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 0 : 1);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 0:
						((RepeatedField<CDiaryCultivation>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CDiaryCultivation>)(_repeated_dataList_codec));
						break;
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
