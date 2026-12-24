namespace Cfg.Achievement
{
	public sealed class TbFightSubKeyClassify : IMessage<TbFightSubKeyClassify>, IMessage, IEquatable<TbFightSubKeyClassify>, IDeepCloneable<TbFightSubKeyClassify>, IBufferMessage
	{
		private static readonly MessageParser<TbFightSubKeyClassify> _parser = new MessageParser<TbFightSubKeyClassify>(() => new TbFightSubKeyClassify());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CFightSubKeyClassify> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CFightSubKeyClassify>)(CFightSubKeyClassify.Parser));

		private readonly RepeatedField<CFightSubKeyClassify> dataList_ = new RepeatedField<CFightSubKeyClassify>();

		[DebuggerNonUserCode]
		public static MessageParser<TbFightSubKeyClassify> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgAchievementReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbFightSubKeyClassify.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CFightSubKeyClassify> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbFightSubKeyClassify()
		{
		}

		[DebuggerNonUserCode]
		public TbFightSubKeyClassify(TbFightSubKeyClassify other)
			: this()
		{
			dataList_ = ((RepeatedField<CFightSubKeyClassify>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbFightSubKeyClassify Clone()
		{
			return new TbFightSubKeyClassify(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbFightSubKeyClassify)(this)).Equals((TbFightSubKeyClassify)(other as TbFightSubKeyClassify));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbFightSubKeyClassify other)
		{
			int num = ((other == null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (((RepeatedField<CFightSubKeyClassify>)(dataList_)).Equals((RepeatedField<CFightSubKeyClassify>)(other.dataList_)) ? 2 : 3);
					break;
				case 4:
					num = ((other != this) ? 1 : 5);
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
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
				((RepeatedField<CFightSubKeyClassify>)(dataList_)).WriteTo(ref output, (FieldCodec<CFightSubKeyClassify>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<CFightSubKeyClassify>)(dataList_)).CalculateSize((FieldCodec<CFightSubKeyClassify>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_003c;
					}
					break;
				}
				break;
				IL_003c:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbFightSubKeyClassify other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CFightSubKeyClassify>)(dataList_)).Add((IEnumerable<CFightSubKeyClassify>)(other.dataList_));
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
						num = 1;
						continue;
					default:
						num = ((num2 == (uint)(10)) ? 2 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((RepeatedField<CFightSubKeyClassify>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CFightSubKeyClassify>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
