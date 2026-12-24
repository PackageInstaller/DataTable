namespace Cfg.Assist
{
	public sealed class TbAssistEffectConf : IMessage<TbAssistEffectConf>, IMessage, IEquatable<TbAssistEffectConf>, IDeepCloneable<TbAssistEffectConf>, IBufferMessage
	{
		private static readonly MessageParser<TbAssistEffectConf> _parser = new MessageParser<TbAssistEffectConf>(() => new TbAssistEffectConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CAssistEffectConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Assist.CAssistEffectConf>)(Cfg.Assist.CAssistEffectConf.Parser));

		private readonly RepeatedField<CAssistEffectConf> dataList_ = new RepeatedField<CAssistEffectConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbAssistEffectConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgAssistReflection.Descriptor)).MessageTypes[10];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Assist.TbAssistEffectConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CAssistEffectConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbAssistEffectConf()
		{
		}

		[DebuggerNonUserCode]
		public TbAssistEffectConf(TbAssistEffectConf other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Assist.CAssistEffectConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbAssistEffectConf Clone()
		{
			return new TbAssistEffectConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Assist.TbAssistEffectConf)(this)).Equals((Cfg.Assist.TbAssistEffectConf)(other as TbAssistEffectConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbAssistEffectConf other)
		{
			int num = ((other != null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((other == this) ? 0 : 1);
					break;
				case 5:
					return (byte)(0) != 0;
				case 1:
					num = (((RepeatedField<Cfg.Assist.CAssistEffectConf>)(dataList_)).Equals((RepeatedField<Cfg.Assist.CAssistEffectConf>)(other.dataList_)) ? 4 : 5);
					break;
				default:
					return (byte)(0) != 0;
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0053;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0053:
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
				((RepeatedField<Cfg.Assist.CAssistEffectConf>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Assist.CAssistEffectConf>)(_repeated_dataList_codec));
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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<Cfg.Assist.CAssistEffectConf>)(dataList_)).CalculateSize((FieldCodec<Cfg.Assist.CAssistEffectConf>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbAssistEffectConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Assist.CAssistEffectConf>)(dataList_)).Add((IEnumerable<Cfg.Assist.CAssistEffectConf>)(other.dataList_));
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
						num = 3;
						continue;
					case 1:
						((RepeatedField<Cfg.Assist.CAssistEffectConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Assist.CAssistEffectConf>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 2);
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
