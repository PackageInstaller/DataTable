namespace Cfg.Dungeonconf
{
	public sealed class TbBattleSuggestion : IMessage<TbBattleSuggestion>, IMessage, IEquatable<TbBattleSuggestion>, IDeepCloneable<TbBattleSuggestion>, IBufferMessage
	{
		private static readonly MessageParser<TbBattleSuggestion> _parser = new MessageParser<TbBattleSuggestion>(() => new TbBattleSuggestion());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CBattleSuggestion> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CBattleSuggestion>)(CBattleSuggestion.Parser));

		private readonly RepeatedField<CBattleSuggestion> dataList_ = new RepeatedField<CBattleSuggestion>();

		[DebuggerNonUserCode]
		public static MessageParser<TbBattleSuggestion> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgDungeonconfReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbBattleSuggestion.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CBattleSuggestion> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbBattleSuggestion()
		{
		}

		[DebuggerNonUserCode]
		public TbBattleSuggestion(TbBattleSuggestion other)
			: this()
		{
			dataList_ = ((RepeatedField<CBattleSuggestion>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbBattleSuggestion Clone()
		{
			return new TbBattleSuggestion(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbBattleSuggestion)(this)).Equals((TbBattleSuggestion)(other as TbBattleSuggestion));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbBattleSuggestion other)
		{
			int num = ((other != null) ? 4 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other == this) ? 3 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((!((RepeatedField<CBattleSuggestion>)(dataList_)).Equals((RepeatedField<CBattleSuggestion>)(other.dataList_))) ? 0 : 2);
					break;
				case 3:
					return (byte)(1) != 0;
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_002e;
					}
					break;
				}
				break;
				IL_002e:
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
				((RepeatedField<CBattleSuggestion>)(dataList_)).WriteTo(ref output, (FieldCodec<CBattleSuggestion>)(_repeated_dataList_codec));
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
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<CBattleSuggestion>)(dataList_)).CalculateSize((FieldCodec<CBattleSuggestion>)(_repeated_dataList_codec))));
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
		public void MergeFrom(TbBattleSuggestion other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CBattleSuggestion>)(dataList_)).Add((IEnumerable<CBattleSuggestion>)(other.dataList_));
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
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 == (uint)(10)) ? 0 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((RepeatedField<CBattleSuggestion>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CBattleSuggestion>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
