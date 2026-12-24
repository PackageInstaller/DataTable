namespace Cfg.Passiveskill
{
	public sealed class TBFeature : IMessage<TBFeature>, IMessage, IEquatable<TBFeature>, IDeepCloneable<TBFeature>, IBufferMessage
	{
		private static readonly MessageParser<TBFeature> _parser = new MessageParser<TBFeature>(() => new TBFeature());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CFeature> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Passiveskill.CFeature>)(Cfg.Passiveskill.CFeature.Parser));

		private readonly RepeatedField<CFeature> dataList_ = new RepeatedField<CFeature>();

		[DebuggerNonUserCode]
		public static MessageParser<TBFeature> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPassiveskillReflection.Descriptor)).MessageTypes[18];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Passiveskill.TBFeature.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CFeature> DataList => dataList_;

		[DebuggerNonUserCode]
		public TBFeature()
		{
		}

		[DebuggerNonUserCode]
		public TBFeature(TBFeature other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Passiveskill.CFeature>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TBFeature Clone()
		{
			return new TBFeature(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Passiveskill.TBFeature)(this)).Equals((Cfg.Passiveskill.TBFeature)(other as TBFeature));
		}

		[DebuggerNonUserCode]
		public bool Equals(TBFeature other)
		{
			int num = ((other == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 3:
					num = (((RepeatedField<Cfg.Passiveskill.CFeature>)(dataList_)).Equals((RepeatedField<Cfg.Passiveskill.CFeature>)(other.dataList_)) ? 4 : 5);
					break;
				case 2:
					num = ((other == this) ? 1 : 3);
					break;
				case 4:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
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
				default:
					((RepeatedField<Cfg.Passiveskill.CFeature>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Passiveskill.CFeature>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						break;
					}
					return;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 1;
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
				default:
					num2 = 0;
					num2 += ((RepeatedField<Cfg.Passiveskill.CFeature>)(dataList_)).CalculateSize((FieldCodec<Cfg.Passiveskill.CFeature>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TBFeature other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Passiveskill.CFeature>)(dataList_)).Add((IEnumerable<Cfg.Passiveskill.CFeature>)(other.dataList_));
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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 2:
						((RepeatedField<Cfg.Passiveskill.CFeature>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passiveskill.CFeature>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 0 : 2);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
