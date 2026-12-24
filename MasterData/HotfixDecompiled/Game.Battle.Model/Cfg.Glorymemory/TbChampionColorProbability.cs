namespace Cfg.Glorymemory
{
	public sealed class TbChampionColorProbability : IMessage<TbChampionColorProbability>, IMessage, IEquatable<TbChampionColorProbability>, IDeepCloneable<TbChampionColorProbability>, IBufferMessage
	{
		private static readonly MessageParser<TbChampionColorProbability> _parser = new MessageParser<TbChampionColorProbability>(() => new TbChampionColorProbability());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CChampionColorProbability> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CChampionColorProbability>)(CChampionColorProbability.Parser));

		private readonly RepeatedField<CChampionColorProbability> dataList_ = new RepeatedField<CChampionColorProbability>();

		[DebuggerNonUserCode]
		public static MessageParser<TbChampionColorProbability> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgGlorymemoryReflection.Descriptor)).MessageTypes[11];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbChampionColorProbability.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CChampionColorProbability> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbChampionColorProbability()
		{
		}

		[DebuggerNonUserCode]
		public TbChampionColorProbability(TbChampionColorProbability other)
			: this()
		{
			dataList_ = ((RepeatedField<CChampionColorProbability>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbChampionColorProbability Clone()
		{
			return new TbChampionColorProbability(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbChampionColorProbability)(this)).Equals((TbChampionColorProbability)(other as TbChampionColorProbability));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbChampionColorProbability other)
		{
			int num = ((other != null) ? 4 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other == this) ? 0 : 1);
					break;
				case 1:
					num = ((!((RepeatedField<CChampionColorProbability>)(dataList_)).Equals((RepeatedField<CChampionColorProbability>)(other.dataList_))) ? 2 : 5);
					break;
				case 5:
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
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_005b;
					}
					break;
				}
				break;
				IL_005b:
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
					((RepeatedField<CChampionColorProbability>)(dataList_)).WriteTo(ref output, (FieldCodec<CChampionColorProbability>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<CChampionColorProbability>)(dataList_)).CalculateSize((FieldCodec<CChampionColorProbability>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_007c;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_007c:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbChampionColorProbability other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CChampionColorProbability>)(dataList_)).Add((IEnumerable<CChampionColorProbability>)(other.dataList_));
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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 == (uint)(10)) ? 3 : 2);
						continue;
					case 3:
						((RepeatedField<CChampionColorProbability>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CChampionColorProbability>)(_repeated_dataList_codec));
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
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
