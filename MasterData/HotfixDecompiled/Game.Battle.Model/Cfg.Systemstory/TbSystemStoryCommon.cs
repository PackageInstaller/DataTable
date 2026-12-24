namespace Cfg.Systemstory
{
	public sealed class TbSystemStoryCommon : IMessage<TbSystemStoryCommon>, IMessage, IEquatable<TbSystemStoryCommon>, IDeepCloneable<TbSystemStoryCommon>, IBufferMessage
	{
		private static readonly MessageParser<TbSystemStoryCommon> _parser = new MessageParser<TbSystemStoryCommon>(() => new TbSystemStoryCommon());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CSystemStoryCommon> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CSystemStoryCommon>)(CSystemStoryCommon.Parser));

		private readonly RepeatedField<CSystemStoryCommon> dataList_ = new RepeatedField<CSystemStoryCommon>();

		[DebuggerNonUserCode]
		public static MessageParser<TbSystemStoryCommon> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSystemstoryReflection.Descriptor)).MessageTypes[ExprUtility.Add((2018297415), (-2018297411))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbSystemStoryCommon.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CSystemStoryCommon> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbSystemStoryCommon()
		{
		}

		[DebuggerNonUserCode]
		public TbSystemStoryCommon(TbSystemStoryCommon other)
			: this()
		{
			dataList_ = ((RepeatedField<CSystemStoryCommon>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbSystemStoryCommon Clone()
		{
			return new TbSystemStoryCommon(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbSystemStoryCommon)(this)).Equals((TbSystemStoryCommon)(other as TbSystemStoryCommon));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbSystemStoryCommon other)
		{
			int num = ((other != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 5:
					num = ((!((RepeatedField<CSystemStoryCommon>)(dataList_)).Equals((RepeatedField<CSystemStoryCommon>)(other.dataList_))) ? 4 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 0:
					num = ((other != this) ? 5 : 3);
					break;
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_005b;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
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
					((RepeatedField<CSystemStoryCommon>)(dataList_)).WriteTo(ref output, (FieldCodec<CSystemStoryCommon>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CSystemStoryCommon>)(dataList_)).CalculateSize((FieldCodec<CSystemStoryCommon>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0061;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0061:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbSystemStoryCommon other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CSystemStoryCommon>)(dataList_)).Add((IEnumerable<CSystemStoryCommon>)(other.dataList_));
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
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 3:
						((RepeatedField<CSystemStoryCommon>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CSystemStoryCommon>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 == (uint)(10)) ? 3 : 2);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
