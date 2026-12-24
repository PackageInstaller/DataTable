namespace Cfg.Story
{
	public sealed class TbOptionRandomPool : IMessage<TbOptionRandomPool>, IMessage, IEquatable<TbOptionRandomPool>, IDeepCloneable<TbOptionRandomPool>, IBufferMessage
	{
		private static readonly MessageParser<TbOptionRandomPool> _parser = new MessageParser<TbOptionRandomPool>(() => new TbOptionRandomPool());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<RandomOptionData> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Story.RandomOptionData>)(Cfg.Story.RandomOptionData.Parser));

		private readonly RepeatedField<RandomOptionData> dataList_ = new RepeatedField<RandomOptionData>();

		[DebuggerNonUserCode]
		public static MessageParser<TbOptionRandomPool> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Story.TbOptionRandomPool.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<RandomOptionData> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbOptionRandomPool()
		{
		}

		[DebuggerNonUserCode]
		public TbOptionRandomPool(TbOptionRandomPool other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Story.RandomOptionData>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbOptionRandomPool Clone()
		{
			return new TbOptionRandomPool(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Story.TbOptionRandomPool)(this)).Equals((Cfg.Story.TbOptionRandomPool)(other as TbOptionRandomPool));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbOptionRandomPool other)
		{
			int num = ((other == null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!((RepeatedField<Cfg.Story.RandomOptionData>)(dataList_)).Equals((RepeatedField<Cfg.Story.RandomOptionData>)(other.dataList_))) ? 1 : 2);
					break;
				case 4:
					num = ((other != this) ? 3 : 5);
					break;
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
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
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
					((RepeatedField<Cfg.Story.RandomOptionData>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Story.RandomOptionData>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.Story.RandomOptionData>)(dataList_)).CalculateSize((FieldCodec<Cfg.Story.RandomOptionData>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0059;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0059:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbOptionRandomPool other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Story.RandomOptionData>)(dataList_)).Add((IEnumerable<Cfg.Story.RandomOptionData>)(other.dataList_));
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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)(10)) ? 2 : 1);
						continue;
					case 2:
						((RepeatedField<Cfg.Story.RandomOptionData>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Story.RandomOptionData>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
