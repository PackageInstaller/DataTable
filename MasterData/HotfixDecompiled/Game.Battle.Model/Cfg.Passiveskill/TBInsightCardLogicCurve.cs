namespace Cfg.Passiveskill
{
	public sealed class TBInsightCardLogicCurve : IMessage<TBInsightCardLogicCurve>, IMessage, IEquatable<TBInsightCardLogicCurve>, IDeepCloneable<TBInsightCardLogicCurve>, IBufferMessage
	{
		private static readonly MessageParser<TBInsightCardLogicCurve> _parser = new MessageParser<TBInsightCardLogicCurve>(() => new TBInsightCardLogicCurve());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CInsightCardLogicCurve> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Passiveskill.CInsightCardLogicCurve>)(Cfg.Passiveskill.CInsightCardLogicCurve.Parser));

		private readonly RepeatedField<CInsightCardLogicCurve> dataList_ = new RepeatedField<CInsightCardLogicCurve>();

		[DebuggerNonUserCode]
		public static MessageParser<TBInsightCardLogicCurve> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPassiveskillReflection.Descriptor)).MessageTypes[20];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Passiveskill.TBInsightCardLogicCurve.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CInsightCardLogicCurve> DataList => dataList_;

		[DebuggerNonUserCode]
		public TBInsightCardLogicCurve()
		{
		}

		[DebuggerNonUserCode]
		public TBInsightCardLogicCurve(TBInsightCardLogicCurve other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Passiveskill.CInsightCardLogicCurve>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TBInsightCardLogicCurve Clone()
		{
			return new TBInsightCardLogicCurve(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Passiveskill.TBInsightCardLogicCurve)(this)).Equals((Cfg.Passiveskill.TBInsightCardLogicCurve)(other as TBInsightCardLogicCurve));
		}

		[DebuggerNonUserCode]
		public bool Equals(TBInsightCardLogicCurve other)
		{
			int num = ((other == null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 4 : 3);
					break;
				case 4:
					num = ((!((RepeatedField<Cfg.Passiveskill.CInsightCardLogicCurve>)(dataList_)).Equals((RepeatedField<Cfg.Passiveskill.CInsightCardLogicCurve>)(other.dataList_))) ? 0 : 2);
					break;
				default:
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
						goto IL_0052;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0052:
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
				((RepeatedField<Cfg.Passiveskill.CInsightCardLogicCurve>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Passiveskill.CInsightCardLogicCurve>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<Cfg.Passiveskill.CInsightCardLogicCurve>)(dataList_)).CalculateSize((FieldCodec<Cfg.Passiveskill.CInsightCardLogicCurve>)(_repeated_dataList_codec));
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
		public void MergeFrom(TBInsightCardLogicCurve other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Passiveskill.CInsightCardLogicCurve>)(dataList_)).Add((IEnumerable<Cfg.Passiveskill.CInsightCardLogicCurve>)(other.dataList_));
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
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 3:
						((RepeatedField<Cfg.Passiveskill.CInsightCardLogicCurve>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passiveskill.CInsightCardLogicCurve>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
