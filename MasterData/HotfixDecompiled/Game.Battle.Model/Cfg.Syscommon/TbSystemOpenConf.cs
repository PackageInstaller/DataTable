namespace Cfg.Syscommon
{
	public sealed class TbSystemOpenConf : IMessage<TbSystemOpenConf>, IMessage, IEquatable<TbSystemOpenConf>, IDeepCloneable<TbSystemOpenConf>, IBufferMessage
	{
		private static readonly MessageParser<TbSystemOpenConf> _parser = new MessageParser<TbSystemOpenConf>(() => new TbSystemOpenConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CSystemOpenConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Syscommon.CSystemOpenConf>)(Cfg.Syscommon.CSystemOpenConf.Parser));

		private readonly RepeatedField<CSystemOpenConf> dataList_ = new RepeatedField<CSystemOpenConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbSystemOpenConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSyscommonReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Syscommon.TbSystemOpenConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CSystemOpenConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbSystemOpenConf()
		{
		}

		[DebuggerNonUserCode]
		public TbSystemOpenConf(TbSystemOpenConf other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Syscommon.CSystemOpenConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbSystemOpenConf Clone()
		{
			return new TbSystemOpenConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Syscommon.TbSystemOpenConf)(this)).Equals((Cfg.Syscommon.TbSystemOpenConf)(other as TbSystemOpenConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbSystemOpenConf other)
		{
			int num = ((other == null) ? 4 : 1);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(1) != 0;
				case 1:
					num = ((other != this) ? 3 : 0);
					break;
				case 3:
					num = ((!((RepeatedField<Cfg.Syscommon.CSystemOpenConf>)(dataList_)).Equals((RepeatedField<Cfg.Syscommon.CSystemOpenConf>)(other.dataList_))) ? 5 : 2);
					break;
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
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_005b;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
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
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<Cfg.Syscommon.CSystemOpenConf>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Syscommon.CSystemOpenConf>)(_repeated_dataList_codec));
				if (_unknownFields != null)
				{
					num = 0;
					continue;
				}
				return;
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
					num2 += ((RepeatedField<Cfg.Syscommon.CSystemOpenConf>)(dataList_)).CalculateSize((FieldCodec<Cfg.Syscommon.CSystemOpenConf>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbSystemOpenConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Syscommon.CSystemOpenConf>)(dataList_)).Add((IEnumerable<Cfg.Syscommon.CSystemOpenConf>)(other.dataList_));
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
						num = ((num2 != (uint)(10)) ? 1 : 3);
						continue;
					case 3:
						((RepeatedField<Cfg.Syscommon.CSystemOpenConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Syscommon.CSystemOpenConf>)(_repeated_dataList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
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
