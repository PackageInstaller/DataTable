namespace Cfg.Constant
{
	public sealed class TbConstant : IMessage<TbConstant>, IMessage, IEquatable<TbConstant>, IDeepCloneable<TbConstant>, IBufferMessage
	{
		private static readonly MessageParser<TbConstant> _parser = new MessageParser<TbConstant>(() => new TbConstant());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CConstant> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Constant.CConstant>)(Cfg.Constant.CConstant.Parser));

		private readonly RepeatedField<CConstant> dataList_ = new RepeatedField<CConstant>();

		[DebuggerNonUserCode]
		public static MessageParser<TbConstant> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgConstantReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Constant.TbConstant.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CConstant> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbConstant()
		{
		}

		[DebuggerNonUserCode]
		public TbConstant(TbConstant other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Constant.CConstant>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbConstant Clone()
		{
			return new TbConstant(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Constant.TbConstant)(this)).Equals((Cfg.Constant.TbConstant)(other as TbConstant));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbConstant other)
		{
			int num = ((other == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = (((RepeatedField<Cfg.Constant.CConstant>)(dataList_)).Equals((RepeatedField<Cfg.Constant.CConstant>)(other.dataList_)) ? 5 : 3);
					break;
				case 4:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 1 : 4);
					break;
				case 5:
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
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0016:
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
					((RepeatedField<Cfg.Constant.CConstant>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Constant.CConstant>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Constant.CConstant>)(dataList_)).CalculateSize((FieldCodec<Cfg.Constant.CConstant>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_0016:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbConstant other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Constant.CConstant>)(dataList_)).Add((IEnumerable<Cfg.Constant.CConstant>)(other.dataList_));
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
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((RepeatedField<Cfg.Constant.CConstant>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Constant.CConstant>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 2);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
