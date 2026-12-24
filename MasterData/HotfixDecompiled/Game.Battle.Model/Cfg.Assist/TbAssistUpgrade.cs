namespace Cfg.Assist
{
	public sealed class TbAssistUpgrade : IMessage<TbAssistUpgrade>, IMessage, IEquatable<TbAssistUpgrade>, IDeepCloneable<TbAssistUpgrade>, IBufferMessage
	{
		private static readonly MessageParser<TbAssistUpgrade> _parser = new MessageParser<TbAssistUpgrade>(() => new TbAssistUpgrade());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CAssistUpgrade> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Assist.CAssistUpgrade>)(Cfg.Assist.CAssistUpgrade.Parser));

		private readonly RepeatedField<CAssistUpgrade> dataList_ = new RepeatedField<CAssistUpgrade>();

		[DebuggerNonUserCode]
		public static MessageParser<TbAssistUpgrade> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgAssistReflection.Descriptor)).MessageTypes[13];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Assist.TbAssistUpgrade.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CAssistUpgrade> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbAssistUpgrade()
		{
		}

		[DebuggerNonUserCode]
		public TbAssistUpgrade(TbAssistUpgrade other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Assist.CAssistUpgrade>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbAssistUpgrade Clone()
		{
			return new TbAssistUpgrade(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Assist.TbAssistUpgrade)(this)).Equals((Cfg.Assist.TbAssistUpgrade)(other as TbAssistUpgrade));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbAssistUpgrade other)
		{
			int num = ((other != null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!((RepeatedField<Cfg.Assist.CAssistUpgrade>)(dataList_)).Equals((RepeatedField<Cfg.Assist.CAssistUpgrade>)(other.dataList_))) ? 4 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other != this) ? 2 : 3);
					break;
				case 4:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 0:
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_0037;
					}
					break;
				}
				break;
				IL_0037:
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
				((RepeatedField<Cfg.Assist.CAssistUpgrade>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Assist.CAssistUpgrade>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Assist.CAssistUpgrade>)(dataList_)).CalculateSize((FieldCodec<Cfg.Assist.CAssistUpgrade>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_0033;
					}
					break;
				}
				break;
				IL_0033:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbAssistUpgrade other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Assist.CAssistUpgrade>)(dataList_)).Add((IEnumerable<Cfg.Assist.CAssistUpgrade>)(other.dataList_));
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
					case 1:
						((RepeatedField<Cfg.Assist.CAssistUpgrade>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Assist.CAssistUpgrade>)(_repeated_dataList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)(10)) ? 1 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
