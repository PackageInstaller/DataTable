namespace Cfg.Cultivation
{
	public sealed class TbCultivationRelationGrade : IMessage<TbCultivationRelationGrade>, IMessage, IEquatable<TbCultivationRelationGrade>, IDeepCloneable<TbCultivationRelationGrade>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationRelationGrade> _parser = new MessageParser<TbCultivationRelationGrade>(() => new TbCultivationRelationGrade());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationRelationGrade> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Cultivation.CCultivationRelationGrade>)(Cfg.Cultivation.CCultivationRelationGrade.Parser));

		private readonly RepeatedField<CCultivationRelationGrade> dataList_ = new RepeatedField<CCultivationRelationGrade>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationRelationGrade> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[ExprUtility.Add((-2060908889), (2060908989))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.TbCultivationRelationGrade.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationRelationGrade> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationRelationGrade()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationRelationGrade(TbCultivationRelationGrade other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Cultivation.CCultivationRelationGrade>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationRelationGrade Clone()
		{
			return new TbCultivationRelationGrade(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.TbCultivationRelationGrade)(this)).Equals((Cfg.Cultivation.TbCultivationRelationGrade)(other as TbCultivationRelationGrade));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationRelationGrade other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = (((RepeatedField<Cfg.Cultivation.CCultivationRelationGrade>)(dataList_)).Equals((RepeatedField<Cfg.Cultivation.CCultivationRelationGrade>)(other.dataList_)) ? 4 : 5);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other != this) ? 1 : 2);
					break;
				case 2:
					return (byte)(1) != 0;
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
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_003a;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_003a:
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
					((RepeatedField<Cfg.Cultivation.CCultivationRelationGrade>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.CCultivationRelationGrade>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.Cultivation.CCultivationRelationGrade>)(dataList_)).CalculateSize((FieldCodec<Cfg.Cultivation.CCultivationRelationGrade>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbCultivationRelationGrade other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Cultivation.CCultivationRelationGrade>)(dataList_)).Add((IEnumerable<Cfg.Cultivation.CCultivationRelationGrade>)(other.dataList_));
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
					default:
						num = ((num2 != (uint)(10)) ? 1 : 0);
						continue;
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
					case 0:
						((RepeatedField<Cfg.Cultivation.CCultivationRelationGrade>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.CCultivationRelationGrade>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
