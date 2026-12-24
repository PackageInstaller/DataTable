namespace Cfg.Cultivation
{
	public sealed class TbCultivationStory : IMessage<TbCultivationStory>, IMessage, IEquatable<TbCultivationStory>, IDeepCloneable<TbCultivationStory>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationStory> _parser = new MessageParser<TbCultivationStory>(() => new TbCultivationStory());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationStory> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CCultivationStory>)(CCultivationStory.Parser));

		private readonly RepeatedField<CCultivationStory> dataList_ = new RepeatedField<CCultivationStory>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[109];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbCultivationStory.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationStory> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationStory()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationStory(TbCultivationStory other)
			: this()
		{
			dataList_ = ((RepeatedField<CCultivationStory>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationStory Clone()
		{
			return new TbCultivationStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbCultivationStory)(this)).Equals((TbCultivationStory)(other as TbCultivationStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationStory other)
		{
			int num = ((other == null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 5:
					num = (((RepeatedField<CCultivationStory>)(dataList_)).Equals((RepeatedField<CCultivationStory>)(other.dataList_)) ? 1 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((other != this) ? 5 : 2);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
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
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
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
					((RepeatedField<CCultivationStory>)(dataList_)).WriteTo(ref output, (FieldCodec<CCultivationStory>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<CCultivationStory>)(dataList_)).CalculateSize((FieldCodec<CCultivationStory>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_0056;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0056:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCultivationStory other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CCultivationStory>)(dataList_)).Add((IEnumerable<CCultivationStory>)(other.dataList_));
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
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 0);
						continue;
					case 0:
						((RepeatedField<CCultivationStory>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CCultivationStory>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
