namespace Cfg.Cultivation
{
	public sealed class TBDiarySpecialStory : IMessage<TBDiarySpecialStory>, IMessage, IEquatable<TBDiarySpecialStory>, IDeepCloneable<TBDiarySpecialStory>, IBufferMessage
	{
		private static readonly MessageParser<TBDiarySpecialStory> _parser = new MessageParser<TBDiarySpecialStory>(() => new TBDiarySpecialStory());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CDiarySpecialStory> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CDiarySpecialStory>)(CDiarySpecialStory.Parser));

		private readonly RepeatedField<CDiarySpecialStory> dataList_ = new RepeatedField<CDiarySpecialStory>();

		[DebuggerNonUserCode]
		public static MessageParser<TBDiarySpecialStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[114];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TBDiarySpecialStory.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CDiarySpecialStory> DataList => dataList_;

		[DebuggerNonUserCode]
		public TBDiarySpecialStory()
		{
		}

		[DebuggerNonUserCode]
		public TBDiarySpecialStory(TBDiarySpecialStory other)
			: this()
		{
			dataList_ = ((RepeatedField<CDiarySpecialStory>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TBDiarySpecialStory Clone()
		{
			return new TBDiarySpecialStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TBDiarySpecialStory)(this)).Equals((TBDiarySpecialStory)(other as TBDiarySpecialStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(TBDiarySpecialStory other)
		{
			int num = ((other == null) ? 4 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 1:
					num = ((!((RepeatedField<CDiarySpecialStory>)(dataList_)).Equals((RepeatedField<CDiarySpecialStory>)(other.dataList_))) ? 0 : 2);
					break;
				case 3:
					num = ((other != this) ? 1 : 5);
					break;
				case 5:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
						goto IL_0064;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_0064:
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
					((RepeatedField<CDiarySpecialStory>)(dataList_)).WriteTo(ref output, (FieldCodec<CDiarySpecialStory>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<CDiarySpecialStory>)(dataList_)).CalculateSize((FieldCodec<CDiarySpecialStory>)(_repeated_dataList_codec))));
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
		public void MergeFrom(TBDiarySpecialStory other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CDiarySpecialStory>)(dataList_)).Add((IEnumerable<CDiarySpecialStory>)(other.dataList_));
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
					case 3:
						((RepeatedField<CDiarySpecialStory>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CDiarySpecialStory>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 3);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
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
