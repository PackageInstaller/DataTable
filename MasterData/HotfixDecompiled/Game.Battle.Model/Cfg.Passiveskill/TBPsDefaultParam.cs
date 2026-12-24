namespace Cfg.Passiveskill
{
	public sealed class TBPsDefaultParam : IMessage<TBPsDefaultParam>, IMessage, IEquatable<TBPsDefaultParam>, IDeepCloneable<TBPsDefaultParam>, IBufferMessage
	{
		private static readonly MessageParser<TBPsDefaultParam> _parser = new MessageParser<TBPsDefaultParam>(() => new TBPsDefaultParam());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<global::Cfg.Common.BParam> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Common.BParam>)(Cfg.Common.BParam.Parser));

		private readonly RepeatedField<global::Cfg.Common.BParam> dataList_ = new RepeatedField<global::Cfg.Common.BParam>();

		[DebuggerNonUserCode]
		public static MessageParser<TBPsDefaultParam> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPassiveskillReflection.Descriptor)).MessageTypes[23];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Passiveskill.TBPsDefaultParam.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Common.BParam> DataList => dataList_;

		[DebuggerNonUserCode]
		public TBPsDefaultParam()
		{
		}

		[DebuggerNonUserCode]
		public TBPsDefaultParam(TBPsDefaultParam other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Common.BParam>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TBPsDefaultParam Clone()
		{
			return new TBPsDefaultParam(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Passiveskill.TBPsDefaultParam)(this)).Equals((Cfg.Passiveskill.TBPsDefaultParam)(other as TBPsDefaultParam));
		}

		[DebuggerNonUserCode]
		public bool Equals(TBPsDefaultParam other)
		{
			int num = ((other == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other != this) ? 4 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					num = (((RepeatedField<Cfg.Common.BParam>)(dataList_)).Equals((RepeatedField<Cfg.Common.BParam>)(other.dataList_)) ? 0 : 1);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
				default:
					((RepeatedField<Cfg.Common.BParam>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Common.BParam>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<Cfg.Common.BParam>)(dataList_)).CalculateSize((FieldCodec<Cfg.Common.BParam>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_006a;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_006a:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TBPsDefaultParam other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Common.BParam>)(dataList_)).Add((IEnumerable<Cfg.Common.BParam>)(other.dataList_));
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
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((RepeatedField<Cfg.Common.BParam>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Common.BParam>)(_repeated_dataList_codec));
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
