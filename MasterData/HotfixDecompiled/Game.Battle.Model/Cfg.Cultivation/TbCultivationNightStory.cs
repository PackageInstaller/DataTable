namespace Cfg.Cultivation
{
	public sealed class TbCultivationNightStory : IMessage<TbCultivationNightStory>, IMessage, IEquatable<TbCultivationNightStory>, IDeepCloneable<TbCultivationNightStory>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationNightStory> _parser = new MessageParser<TbCultivationNightStory>(() => new TbCultivationNightStory());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationNightStory> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<CCultivationNightStory>)(CCultivationNightStory.Parser));

		private readonly RepeatedField<CCultivationNightStory> dataList_ = new RepeatedField<CCultivationNightStory>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationNightStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[93];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbCultivationNightStory.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationNightStory> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationNightStory()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationNightStory(TbCultivationNightStory other)
			: this()
		{
			dataList_ = ((RepeatedField<CCultivationNightStory>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationNightStory Clone()
		{
			return new TbCultivationNightStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbCultivationNightStory)(this)).Equals((TbCultivationNightStory)(other as TbCultivationNightStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationNightStory other)
		{
			int num = ((other == null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 0 : 4);
					break;
				case 4:
					num = (((RepeatedField<CCultivationNightStory>)(dataList_)).Equals((RepeatedField<CCultivationNightStory>)(other.dataList_)) ? 2 : 1);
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0043;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0043:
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
				((RepeatedField<CCultivationNightStory>)(dataList_)).WriteTo(ref output, (FieldCodec<CCultivationNightStory>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<CCultivationNightStory>)(dataList_)).CalculateSize((FieldCodec<CCultivationNightStory>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_004d;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_004d:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCultivationNightStory other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CCultivationNightStory>)(dataList_)).Add((IEnumerable<CCultivationNightStory>)(other.dataList_));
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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 2);
						continue;
					case 2:
						((RepeatedField<CCultivationNightStory>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CCultivationNightStory>)(_repeated_dataList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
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
