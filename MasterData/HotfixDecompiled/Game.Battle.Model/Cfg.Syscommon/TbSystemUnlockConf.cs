namespace Cfg.Syscommon
{
	public sealed class TbSystemUnlockConf : IMessage<TbSystemUnlockConf>, IMessage, IEquatable<TbSystemUnlockConf>, IDeepCloneable<TbSystemUnlockConf>, IBufferMessage
	{
		private static readonly MessageParser<TbSystemUnlockConf> _parser = new MessageParser<TbSystemUnlockConf>(() => new TbSystemUnlockConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CSystemUnlockConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Syscommon.CSystemUnlockConf>)(Cfg.Syscommon.CSystemUnlockConf.Parser));

		private readonly RepeatedField<CSystemUnlockConf> dataList_ = new RepeatedField<CSystemUnlockConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbSystemUnlockConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSyscommonReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Syscommon.TbSystemUnlockConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CSystemUnlockConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbSystemUnlockConf()
		{
		}

		[DebuggerNonUserCode]
		public TbSystemUnlockConf(TbSystemUnlockConf other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Syscommon.CSystemUnlockConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbSystemUnlockConf Clone()
		{
			return new TbSystemUnlockConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Syscommon.TbSystemUnlockConf)(this)).Equals((Cfg.Syscommon.TbSystemUnlockConf)(other as TbSystemUnlockConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbSystemUnlockConf other)
		{
			int num = ((other != null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = (((RepeatedField<Cfg.Syscommon.CSystemUnlockConf>)(dataList_)).Equals((RepeatedField<Cfg.Syscommon.CSystemUnlockConf>)(other.dataList_)) ? 0 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				case 4:
					num = ((other == this) ? 5 : 3);
					break;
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
				((RepeatedField<Cfg.Syscommon.CSystemUnlockConf>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Syscommon.CSystemUnlockConf>)(_repeated_dataList_codec));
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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<Cfg.Syscommon.CSystemUnlockConf>)(dataList_)).CalculateSize((FieldCodec<Cfg.Syscommon.CSystemUnlockConf>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_006a;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_006a:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbSystemUnlockConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Syscommon.CSystemUnlockConf>)(dataList_)).Add((IEnumerable<Cfg.Syscommon.CSystemUnlockConf>)(other.dataList_));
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
					case 3:
						((RepeatedField<Cfg.Syscommon.CSystemUnlockConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Syscommon.CSystemUnlockConf>)(_repeated_dataList_codec));
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 == (uint)(10)) ? 3 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
