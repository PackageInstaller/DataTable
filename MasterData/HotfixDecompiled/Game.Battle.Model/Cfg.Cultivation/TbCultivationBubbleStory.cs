namespace Cfg.Cultivation
{
	public sealed class TbCultivationBubbleStory : IMessage<TbCultivationBubbleStory>, IMessage, IEquatable<TbCultivationBubbleStory>, IDeepCloneable<TbCultivationBubbleStory>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationBubbleStory> _parser = new MessageParser<TbCultivationBubbleStory>(() => new TbCultivationBubbleStory());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationBubbleStory> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Cultivation.CCultivationBubbleStory>)(Cfg.Cultivation.CCultivationBubbleStory.Parser));

		private readonly RepeatedField<CCultivationBubbleStory> dataList_ = new RepeatedField<CCultivationBubbleStory>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationBubbleStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[83];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.TbCultivationBubbleStory.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationBubbleStory> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationBubbleStory()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationBubbleStory(TbCultivationBubbleStory other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Cultivation.CCultivationBubbleStory>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationBubbleStory Clone()
		{
			return new TbCultivationBubbleStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.TbCultivationBubbleStory)(this)).Equals((Cfg.Cultivation.TbCultivationBubbleStory)(other as TbCultivationBubbleStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationBubbleStory other)
		{
			int num = ((other != null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other == this) ? 0 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					num = (((RepeatedField<Cfg.Cultivation.CCultivationBubbleStory>)(dataList_)).Equals((RepeatedField<Cfg.Cultivation.CCultivationBubbleStory>)(other.dataList_)) ? 2 : 3);
					break;
				case 3:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_006d;
					}
					break;
				}
				break;
				IL_006d:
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
					((RepeatedField<Cfg.Cultivation.CCultivationBubbleStory>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.CCultivationBubbleStory>)(_repeated_dataList_codec));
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
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Cultivation.CCultivationBubbleStory>)(dataList_)).CalculateSize((FieldCodec<Cfg.Cultivation.CCultivationBubbleStory>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_006a;
					}
					break;
				}
				break;
				IL_006a:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCultivationBubbleStory other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Cultivation.CCultivationBubbleStory>)(dataList_)).Add((IEnumerable<Cfg.Cultivation.CCultivationBubbleStory>)(other.dataList_));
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
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 3);
						continue;
					case 3:
						((RepeatedField<Cfg.Cultivation.CCultivationBubbleStory>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.CCultivationBubbleStory>)(_repeated_dataList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
