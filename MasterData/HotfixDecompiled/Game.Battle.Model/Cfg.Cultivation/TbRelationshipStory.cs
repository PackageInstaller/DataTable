namespace Cfg.Cultivation
{
	public sealed class TbRelationshipStory : IMessage<TbRelationshipStory>, IMessage, IEquatable<TbRelationshipStory>, IDeepCloneable<TbRelationshipStory>, IBufferMessage
	{
		private static readonly MessageParser<TbRelationshipStory> _parser = new MessageParser<TbRelationshipStory>(() => new TbRelationshipStory());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CRelationshipStory> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CRelationshipStory>)(CRelationshipStory.Parser));

		private readonly RepeatedField<CRelationshipStory> dataList_ = new RepeatedField<CRelationshipStory>();

		[DebuggerNonUserCode]
		public static MessageParser<TbRelationshipStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[122];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbRelationshipStory.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CRelationshipStory> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbRelationshipStory()
		{
		}

		[DebuggerNonUserCode]
		public TbRelationshipStory(TbRelationshipStory other)
			: this()
		{
			dataList_ = ((RepeatedField<CRelationshipStory>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbRelationshipStory Clone()
		{
			return new TbRelationshipStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbRelationshipStory)(this)).Equals((TbRelationshipStory)(other as TbRelationshipStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbRelationshipStory other)
		{
			int num = ((other != null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((other != this) ? 3 : 0);
					break;
				case 0:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!((RepeatedField<CRelationshipStory>)(dataList_)).Equals((RepeatedField<CRelationshipStory>)(other.dataList_))) ? 2 : 4);
					break;
				case 4:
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
					((RepeatedField<CRelationshipStory>)(dataList_)).WriteTo(ref output, (FieldCodec<CRelationshipStory>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<CRelationshipStory>)(dataList_)).CalculateSize((FieldCodec<CRelationshipStory>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbRelationshipStory other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CRelationshipStory>)(dataList_)).Add((IEnumerable<CRelationshipStory>)(other.dataList_));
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
						num = ((num2 != (uint)(10)) ? 1 : 2);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						((RepeatedField<CRelationshipStory>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CRelationshipStory>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
