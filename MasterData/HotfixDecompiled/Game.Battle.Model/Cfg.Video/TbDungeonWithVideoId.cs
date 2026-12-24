namespace Cfg.Video
{
	public sealed class TbDungeonWithVideoId : IMessage<TbDungeonWithVideoId>, IMessage, IEquatable<TbDungeonWithVideoId>, IDeepCloneable<TbDungeonWithVideoId>, IBufferMessage
	{
		private static readonly MessageParser<TbDungeonWithVideoId> _parser = new MessageParser<TbDungeonWithVideoId>(() => new TbDungeonWithVideoId());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CDungeonWithVideoId> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CDungeonWithVideoId>)(CDungeonWithVideoId.Parser));

		private readonly RepeatedField<CDungeonWithVideoId> dataList_ = new RepeatedField<CDungeonWithVideoId>();

		[DebuggerNonUserCode]
		public static MessageParser<TbDungeonWithVideoId> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgVideoReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbDungeonWithVideoId.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CDungeonWithVideoId> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbDungeonWithVideoId()
		{
		}

		[DebuggerNonUserCode]
		public TbDungeonWithVideoId(TbDungeonWithVideoId other)
			: this()
		{
			dataList_ = ((RepeatedField<CDungeonWithVideoId>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbDungeonWithVideoId Clone()
		{
			return new TbDungeonWithVideoId(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbDungeonWithVideoId)(this)).Equals((TbDungeonWithVideoId)(other as TbDungeonWithVideoId));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbDungeonWithVideoId other)
		{
			int num = ((other != null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other != this) ? 1 : 3);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = (((RepeatedField<CDungeonWithVideoId>)(dataList_)).Equals((RepeatedField<CDungeonWithVideoId>)(other.dataList_)) ? 5 : 2);
					break;
				default:
					return (byte)(0) != 0;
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
						goto IL_0064;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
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
					((RepeatedField<CDungeonWithVideoId>)(dataList_)).WriteTo(ref output, (FieldCodec<CDungeonWithVideoId>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<CDungeonWithVideoId>)(dataList_)).CalculateSize((FieldCodec<CDungeonWithVideoId>)(_repeated_dataList_codec))));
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
		public void MergeFrom(TbDungeonWithVideoId other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CDungeonWithVideoId>)(dataList_)).Add((IEnumerable<CDungeonWithVideoId>)(other.dataList_));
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
					default:
						num = ((num2 != (uint)(10)) ? 2 : 3);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((RepeatedField<CDungeonWithVideoId>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CDungeonWithVideoId>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
