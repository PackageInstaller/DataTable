namespace Cfg.Coach
{
	public sealed class TbCoachLevel : IMessage<TbCoachLevel>, IMessage, IEquatable<TbCoachLevel>, IDeepCloneable<TbCoachLevel>, IBufferMessage
	{
		private static readonly MessageParser<TbCoachLevel> _parser = new MessageParser<TbCoachLevel>(() => new TbCoachLevel());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCoachLevel> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Coach.CCoachLevel>)(Cfg.Coach.CCoachLevel.Parser));

		private readonly RepeatedField<CCoachLevel> dataList_ = new RepeatedField<CCoachLevel>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCoachLevel> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCoachReflection.Descriptor)).MessageTypes[16];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Coach.TbCoachLevel.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCoachLevel> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCoachLevel()
		{
		}

		[DebuggerNonUserCode]
		public TbCoachLevel(TbCoachLevel other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Coach.CCoachLevel>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCoachLevel Clone()
		{
			return new TbCoachLevel(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Coach.TbCoachLevel)(this)).Equals((Cfg.Coach.TbCoachLevel)(other as TbCoachLevel));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCoachLevel other)
		{
			int num = ((other == null) ? 4 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					num = (((RepeatedField<Cfg.Coach.CCoachLevel>)(dataList_)).Equals((RepeatedField<Cfg.Coach.CCoachLevel>)(other.dataList_)) ? 2 : 5);
					break;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = ((other != this) ? 3 : 0);
					break;
				case 5:
					return (byte)(0) != 0;
				case 2:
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
				((RepeatedField<Cfg.Coach.CCoachLevel>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Coach.CCoachLevel>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<Cfg.Coach.CCoachLevel>)(dataList_)).CalculateSize((FieldCodec<Cfg.Coach.CCoachLevel>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0033;
					}
					break;
				}
				break;
				IL_0033:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCoachLevel other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Coach.CCoachLevel>)(dataList_)).Add((IEnumerable<Cfg.Coach.CCoachLevel>)(other.dataList_));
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
						num = ((num2 != (uint)(10)) ? 3 : 0);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 0:
						((RepeatedField<Cfg.Coach.CCoachLevel>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Coach.CCoachLevel>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
