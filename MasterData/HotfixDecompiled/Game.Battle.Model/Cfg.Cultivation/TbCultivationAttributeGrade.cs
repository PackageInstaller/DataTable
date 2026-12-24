namespace Cfg.Cultivation
{
	public sealed class TbCultivationAttributeGrade : IMessage<TbCultivationAttributeGrade>, IMessage, IEquatable<TbCultivationAttributeGrade>, IDeepCloneable<TbCultivationAttributeGrade>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationAttributeGrade> _parser = new MessageParser<TbCultivationAttributeGrade>(() => new TbCultivationAttributeGrade());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationAttributeGrade> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Cultivation.CCultivationAttributeGrade>)(Cfg.Cultivation.CCultivationAttributeGrade.Parser));

		private readonly RepeatedField<CCultivationAttributeGrade> dataList_ = new RepeatedField<CCultivationAttributeGrade>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationAttributeGrade> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[82];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.TbCultivationAttributeGrade.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationAttributeGrade> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationAttributeGrade()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationAttributeGrade(TbCultivationAttributeGrade other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Cultivation.CCultivationAttributeGrade>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationAttributeGrade Clone()
		{
			return new TbCultivationAttributeGrade(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.TbCultivationAttributeGrade)(this)).Equals((Cfg.Cultivation.TbCultivationAttributeGrade)(other as TbCultivationAttributeGrade));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationAttributeGrade other)
		{
			int num = ((other == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((other == this) ? 5 : 4);
					break;
				case 5:
					return (byte)(1) != 0;
				case 4:
					num = ((!((RepeatedField<Cfg.Cultivation.CCultivationAttributeGrade>)(dataList_)).Equals((RepeatedField<Cfg.Cultivation.CCultivationAttributeGrade>)(other.dataList_))) ? 1 : 2);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
						goto IL_0052;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0052:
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
					((RepeatedField<Cfg.Cultivation.CCultivationAttributeGrade>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.CCultivationAttributeGrade>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.Cultivation.CCultivationAttributeGrade>)(dataList_)).CalculateSize((FieldCodec<Cfg.Cultivation.CCultivationAttributeGrade>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0061;
					}
					break;
				}
				break;
				IL_0061:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCultivationAttributeGrade other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Cultivation.CCultivationAttributeGrade>)(dataList_)).Add((IEnumerable<Cfg.Cultivation.CCultivationAttributeGrade>)(other.dataList_));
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
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 3);
						continue;
					case 3:
						((RepeatedField<Cfg.Cultivation.CCultivationAttributeGrade>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.CCultivationAttributeGrade>)(_repeated_dataList_codec));
						break;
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
