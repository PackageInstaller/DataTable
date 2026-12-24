namespace Cfg.Vtuberchallenge
{
	public sealed class TbEntryAndBuff : IMessage<TbEntryAndBuff>, IMessage, IEquatable<TbEntryAndBuff>, IDeepCloneable<TbEntryAndBuff>, IBufferMessage
	{
		private static readonly MessageParser<TbEntryAndBuff> _parser = new MessageParser<TbEntryAndBuff>(() => new TbEntryAndBuff());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CEntryAndBuff> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Vtuberchallenge.CEntryAndBuff>)(Cfg.Vtuberchallenge.CEntryAndBuff.Parser));

		private readonly RepeatedField<CEntryAndBuff> dataList_ = new RepeatedField<CEntryAndBuff>();

		[DebuggerNonUserCode]
		public static MessageParser<TbEntryAndBuff> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgVtuberchallengeReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1698596379), (-1555418321))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Vtuberchallenge.TbEntryAndBuff.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CEntryAndBuff> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbEntryAndBuff()
		{
		}

		[DebuggerNonUserCode]
		public TbEntryAndBuff(TbEntryAndBuff other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Vtuberchallenge.CEntryAndBuff>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbEntryAndBuff Clone()
		{
			return new TbEntryAndBuff(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Vtuberchallenge.TbEntryAndBuff)(this)).Equals((Cfg.Vtuberchallenge.TbEntryAndBuff)(other as TbEntryAndBuff));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbEntryAndBuff other)
		{
			int num = ((other != null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = (((RepeatedField<Cfg.Vtuberchallenge.CEntryAndBuff>)(dataList_)).Equals((RepeatedField<Cfg.Vtuberchallenge.CEntryAndBuff>)(other.dataList_)) ? 0 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other != this) ? 5 : 3);
					break;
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
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<Cfg.Vtuberchallenge.CEntryAndBuff>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Vtuberchallenge.CEntryAndBuff>)(_repeated_dataList_codec));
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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Vtuberchallenge.CEntryAndBuff>)(dataList_)).CalculateSize((FieldCodec<Cfg.Vtuberchallenge.CEntryAndBuff>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_0073;
					}
					break;
				}
				break;
				IL_0073:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbEntryAndBuff other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Vtuberchallenge.CEntryAndBuff>)(dataList_)).Add((IEnumerable<Cfg.Vtuberchallenge.CEntryAndBuff>)(other.dataList_));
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
						((RepeatedField<Cfg.Vtuberchallenge.CEntryAndBuff>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Vtuberchallenge.CEntryAndBuff>)(_repeated_dataList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
