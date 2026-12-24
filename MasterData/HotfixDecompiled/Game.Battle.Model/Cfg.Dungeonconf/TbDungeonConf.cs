namespace Cfg.Dungeonconf
{
	public sealed class TbDungeonConf : IMessage<TbDungeonConf>, IMessage, IEquatable<TbDungeonConf>, IDeepCloneable<TbDungeonConf>, IBufferMessage
	{
		private static readonly MessageParser<TbDungeonConf> _parser = new MessageParser<TbDungeonConf>(() => new TbDungeonConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CDungeonConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Dungeonconf.CDungeonConf>)(Cfg.Dungeonconf.CDungeonConf.Parser));

		private readonly RepeatedField<CDungeonConf> dataList_ = new RepeatedField<CDungeonConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbDungeonConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgDungeonconfReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Dungeonconf.TbDungeonConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CDungeonConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbDungeonConf()
		{
		}

		[DebuggerNonUserCode]
		public TbDungeonConf(TbDungeonConf other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Dungeonconf.CDungeonConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbDungeonConf Clone()
		{
			return new TbDungeonConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Dungeonconf.TbDungeonConf)(this)).Equals((Cfg.Dungeonconf.TbDungeonConf)(other as TbDungeonConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbDungeonConf other)
		{
			int num = ((other != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other != this) ? 5 : 3);
					break;
				case 5:
					num = (((RepeatedField<Cfg.Dungeonconf.CDungeonConf>)(dataList_)).Equals((RepeatedField<Cfg.Dungeonconf.CDungeonConf>)(other.dataList_)) ? 4 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				case 4:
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
				default:
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_004b;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_004b:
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
				default:
					((RepeatedField<Cfg.Dungeonconf.CDungeonConf>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Dungeonconf.CDungeonConf>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						break;
					}
					return;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 1;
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
				default:
					num2 = 0;
					num2 += ((RepeatedField<Cfg.Dungeonconf.CDungeonConf>)(dataList_)).CalculateSize((FieldCodec<Cfg.Dungeonconf.CDungeonConf>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_004c;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_004c:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbDungeonConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Dungeonconf.CDungeonConf>)(dataList_)).Add((IEnumerable<Cfg.Dungeonconf.CDungeonConf>)(other.dataList_));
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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 1);
						continue;
					case 1:
						((RepeatedField<Cfg.Dungeonconf.CDungeonConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Dungeonconf.CDungeonConf>)(_repeated_dataList_codec));
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
