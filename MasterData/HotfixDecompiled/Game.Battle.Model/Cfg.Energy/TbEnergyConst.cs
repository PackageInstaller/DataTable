namespace Cfg.Energy
{
	public sealed class TbEnergyConst : IMessage<TbEnergyConst>, IMessage, IEquatable<TbEnergyConst>, IDeepCloneable<TbEnergyConst>, IBufferMessage
	{
		private static readonly MessageParser<TbEnergyConst> _parser = new MessageParser<TbEnergyConst>(() => new TbEnergyConst());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CEnergyConst> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Energy.CEnergyConst>)(Cfg.Energy.CEnergyConst.Parser));

		private readonly RepeatedField<CEnergyConst> dataList_ = new RepeatedField<CEnergyConst>();

		[DebuggerNonUserCode]
		public static MessageParser<TbEnergyConst> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgEnergyReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Energy.TbEnergyConst.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CEnergyConst> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbEnergyConst()
		{
		}

		[DebuggerNonUserCode]
		public TbEnergyConst(TbEnergyConst other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Energy.CEnergyConst>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbEnergyConst Clone()
		{
			return new TbEnergyConst(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Energy.TbEnergyConst)(this)).Equals((Cfg.Energy.TbEnergyConst)(other as TbEnergyConst));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbEnergyConst other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((other != this) ? 5 : 4);
					break;
				case 5:
					num = ((!((RepeatedField<Cfg.Energy.CEnergyConst>)(dataList_)).Equals((RepeatedField<Cfg.Energy.CEnergyConst>)(other.dataList_))) ? 1 : 2);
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0043;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0043:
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
					((RepeatedField<Cfg.Energy.CEnergyConst>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Energy.CEnergyConst>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.Energy.CEnergyConst>)(dataList_)).CalculateSize((FieldCodec<Cfg.Energy.CEnergyConst>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0044;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_0044:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbEnergyConst other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Energy.CEnergyConst>)(dataList_)).Add((IEnumerable<Cfg.Energy.CEnergyConst>)(other.dataList_));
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
							num = 3;
							continue;
						}
						return;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 0);
						continue;
					case 0:
						((RepeatedField<Cfg.Energy.CEnergyConst>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Energy.CEnergyConst>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
