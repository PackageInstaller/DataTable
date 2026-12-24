namespace Cfg.Cultivation
{
	public sealed class TbCultivationLocalHappening : IMessage<TbCultivationLocalHappening>, IMessage, IEquatable<TbCultivationLocalHappening>, IDeepCloneable<TbCultivationLocalHappening>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationLocalHappening> _parser = new MessageParser<TbCultivationLocalHappening>(() => new TbCultivationLocalHappening());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationLocalHappening> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<CCultivationLocalHappening>)(CCultivationLocalHappening.Parser));

		private readonly RepeatedField<CCultivationLocalHappening> dataList_ = new RepeatedField<CCultivationLocalHappening>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationLocalHappening> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[92];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbCultivationLocalHappening.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationLocalHappening> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationLocalHappening()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationLocalHappening(TbCultivationLocalHappening other)
			: this()
		{
			dataList_ = ((RepeatedField<CCultivationLocalHappening>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationLocalHappening Clone()
		{
			return new TbCultivationLocalHappening(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbCultivationLocalHappening)(this)).Equals((TbCultivationLocalHappening)(other as TbCultivationLocalHappening));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationLocalHappening other)
		{
			int num = ((other != null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other != this) ? 1 : 2);
					break;
				case 5:
					return (byte)(0) != 0;
				case 1:
					num = ((!((RepeatedField<CCultivationLocalHappening>)(dataList_)).Equals((RepeatedField<CCultivationLocalHappening>)(other.dataList_))) ? 5 : 0);
					break;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
						goto IL_004a;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_004a:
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
				((RepeatedField<CCultivationLocalHappening>)(dataList_)).WriteTo(ref output, (FieldCodec<CCultivationLocalHappening>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CCultivationLocalHappening>)(dataList_)).CalculateSize((FieldCodec<CCultivationLocalHappening>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0062;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0062:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCultivationLocalHappening other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CCultivationLocalHappening>)(dataList_)).Add((IEnumerable<CCultivationLocalHappening>)(other.dataList_));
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
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((RepeatedField<CCultivationLocalHappening>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CCultivationLocalHappening>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 2);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
