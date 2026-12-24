namespace Cfg.Cultivation
{
	public sealed class TbCultivationCharacterSpecialStory : IMessage<TbCultivationCharacterSpecialStory>, IMessage, IEquatable<TbCultivationCharacterSpecialStory>, IDeepCloneable<TbCultivationCharacterSpecialStory>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationCharacterSpecialStory> _parser = new MessageParser<TbCultivationCharacterSpecialStory>(() => new TbCultivationCharacterSpecialStory());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationCharacterSpecialStory> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<CCultivationCharacterSpecialStory>)(CCultivationCharacterSpecialStory.Parser));

		private readonly RepeatedField<CCultivationCharacterSpecialStory> dataList_ = new RepeatedField<CCultivationCharacterSpecialStory>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationCharacterSpecialStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[85];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbCultivationCharacterSpecialStory.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationCharacterSpecialStory> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationCharacterSpecialStory()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationCharacterSpecialStory(TbCultivationCharacterSpecialStory other)
			: this()
		{
			dataList_ = ((RepeatedField<CCultivationCharacterSpecialStory>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationCharacterSpecialStory Clone()
		{
			return new TbCultivationCharacterSpecialStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbCultivationCharacterSpecialStory)(this)).Equals((TbCultivationCharacterSpecialStory)(other as TbCultivationCharacterSpecialStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationCharacterSpecialStory other)
		{
			int num = ((other != null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!((RepeatedField<CCultivationCharacterSpecialStory>)(dataList_)).Equals((RepeatedField<CCultivationCharacterSpecialStory>)(other.dataList_))) ? 5 : 0);
					break;
				case 2:
					return (byte)(1) != 0;
				case 3:
					num = ((other != this) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_004c;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_004c:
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
				((RepeatedField<CCultivationCharacterSpecialStory>)(dataList_)).WriteTo(ref output, (FieldCodec<CCultivationCharacterSpecialStory>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CCultivationCharacterSpecialStory>)(dataList_)).CalculateSize((FieldCodec<CCultivationCharacterSpecialStory>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0062;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_0062:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCultivationCharacterSpecialStory other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CCultivationCharacterSpecialStory>)(dataList_)).Add((IEnumerable<CCultivationCharacterSpecialStory>)(other.dataList_));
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
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 2);
						continue;
					case 1:
						((RepeatedField<CCultivationCharacterSpecialStory>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CCultivationCharacterSpecialStory>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
