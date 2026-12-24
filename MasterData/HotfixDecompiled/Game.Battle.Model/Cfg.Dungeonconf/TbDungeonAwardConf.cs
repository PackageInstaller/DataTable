namespace Cfg.Dungeonconf
{
	public sealed class TbDungeonAwardConf : IMessage<TbDungeonAwardConf>, IMessage, IEquatable<TbDungeonAwardConf>, IDeepCloneable<TbDungeonAwardConf>, IBufferMessage
	{
		private static readonly MessageParser<TbDungeonAwardConf> _parser = new MessageParser<TbDungeonAwardConf>(() => new TbDungeonAwardConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CDungeonAwardConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CDungeonAwardConf>)(CDungeonAwardConf.Parser));

		private readonly RepeatedField<CDungeonAwardConf> dataList_ = new RepeatedField<CDungeonAwardConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbDungeonAwardConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgDungeonconfReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbDungeonAwardConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CDungeonAwardConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbDungeonAwardConf()
		{
		}

		[DebuggerNonUserCode]
		public TbDungeonAwardConf(TbDungeonAwardConf other)
			: this()
		{
			dataList_ = ((RepeatedField<CDungeonAwardConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbDungeonAwardConf Clone()
		{
			return new TbDungeonAwardConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbDungeonAwardConf)(this)).Equals((TbDungeonAwardConf)(other as TbDungeonAwardConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbDungeonAwardConf other)
		{
			int num = ((other != null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 5:
					num = ((other == this) ? 3 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((!((RepeatedField<CDungeonAwardConf>)(dataList_)).Equals((RepeatedField<CDungeonAwardConf>)(other.dataList_))) ? 2 : 0);
					break;
				case 2:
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
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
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
					((RepeatedField<CDungeonAwardConf>)(dataList_)).WriteTo(ref output, (FieldCodec<CDungeonAwardConf>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<CDungeonAwardConf>)(dataList_)).CalculateSize((FieldCodec<CDungeonAwardConf>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbDungeonAwardConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CDungeonAwardConf>)(dataList_)).Add((IEnumerable<CDungeonAwardConf>)(other.dataList_));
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
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 3:
						((RepeatedField<CDungeonAwardConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CDungeonAwardConf>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 == (uint)(10)) ? 3 : 1);
						continue;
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
