namespace Cfg.Moviesecretkey
{
	public sealed class TbStoryWithPath : IMessage<TbStoryWithPath>, IMessage, IEquatable<TbStoryWithPath>, IDeepCloneable<TbStoryWithPath>, IBufferMessage
	{
		private static readonly MessageParser<TbStoryWithPath> _parser = new MessageParser<TbStoryWithPath>(() => new TbStoryWithPath());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CStoryWithPath> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CStoryWithPath>)(CStoryWithPath.Parser));

		private readonly RepeatedField<CStoryWithPath> dataList_ = new RepeatedField<CStoryWithPath>();

		[DebuggerNonUserCode]
		public static MessageParser<TbStoryWithPath> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMoviesecretkeyReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbStoryWithPath.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CStoryWithPath> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbStoryWithPath()
		{
		}

		[DebuggerNonUserCode]
		public TbStoryWithPath(TbStoryWithPath other)
			: this()
		{
			dataList_ = ((RepeatedField<CStoryWithPath>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbStoryWithPath Clone()
		{
			return new TbStoryWithPath(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbStoryWithPath)(this)).Equals((TbStoryWithPath)(other as TbStoryWithPath));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbStoryWithPath other)
		{
			int num = ((other == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (((RepeatedField<CStoryWithPath>)(dataList_)).Equals((RepeatedField<CStoryWithPath>)(other.dataList_)) ? 5 : 4);
					break;
				case 2:
					num = ((other != this) ? 0 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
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
				default:
					((RepeatedField<CStoryWithPath>)(dataList_)).WriteTo(ref output, (FieldCodec<CStoryWithPath>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CStoryWithPath>)(dataList_)).CalculateSize((FieldCodec<CStoryWithPath>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbStoryWithPath other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CStoryWithPath>)(dataList_)).Add((IEnumerable<CStoryWithPath>)(other.dataList_));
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
					case 0:
						((RepeatedField<CStoryWithPath>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CStoryWithPath>)(_repeated_dataList_codec));
						break;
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
						num = ((num2 == (uint)(10)) ? 0 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
