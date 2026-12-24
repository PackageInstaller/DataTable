namespace Cfg.Passiveskill
{
	public sealed class TBNumericSkill : IMessage<TBNumericSkill>, IMessage, IEquatable<TBNumericSkill>, IDeepCloneable<TBNumericSkill>, IBufferMessage
	{
		private static readonly MessageParser<TBNumericSkill> _parser = new MessageParser<TBNumericSkill>(() => new TBNumericSkill());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CNumericSkill> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Passiveskill.CNumericSkill>)(Cfg.Passiveskill.CNumericSkill.Parser));

		private readonly RepeatedField<CNumericSkill> dataList_ = new RepeatedField<CNumericSkill>();

		[DebuggerNonUserCode]
		public static MessageParser<TBNumericSkill> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPassiveskillReflection.Descriptor)).MessageTypes[ExprUtility.Add((-225272162), (225272183))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Passiveskill.TBNumericSkill.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CNumericSkill> DataList => dataList_;

		[DebuggerNonUserCode]
		public TBNumericSkill()
		{
		}

		[DebuggerNonUserCode]
		public TBNumericSkill(TBNumericSkill other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Passiveskill.CNumericSkill>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TBNumericSkill Clone()
		{
			return new TBNumericSkill(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Passiveskill.TBNumericSkill)(this)).Equals((Cfg.Passiveskill.TBNumericSkill)(other as TBNumericSkill));
		}

		[DebuggerNonUserCode]
		public bool Equals(TBNumericSkill other)
		{
			int num = ((other != null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other != this) ? 1 : 4);
					break;
				case 4:
					return (byte)(1) != 0;
				case 1:
					num = (((RepeatedField<Cfg.Passiveskill.CNumericSkill>)(dataList_)).Equals((RepeatedField<Cfg.Passiveskill.CNumericSkill>)(other.dataList_)) ? 0 : 5);
					break;
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0037;
					}
					break;
				}
				break;
				IL_0037:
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
				((RepeatedField<Cfg.Passiveskill.CNumericSkill>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Passiveskill.CNumericSkill>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.Passiveskill.CNumericSkill>)(dataList_)).CalculateSize((FieldCodec<Cfg.Passiveskill.CNumericSkill>)(_repeated_dataList_codec));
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
		public void MergeFrom(TBNumericSkill other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Passiveskill.CNumericSkill>)(dataList_)).Add((IEnumerable<Cfg.Passiveskill.CNumericSkill>)(other.dataList_));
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
					case 2:
						((RepeatedField<Cfg.Passiveskill.CNumericSkill>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passiveskill.CNumericSkill>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 == (uint)(10)) ? 2 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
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
