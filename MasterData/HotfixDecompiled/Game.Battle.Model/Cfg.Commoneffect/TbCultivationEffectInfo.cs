namespace Cfg.Commoneffect
{
	public sealed class TbCultivationEffectInfo : IMessage<TbCultivationEffectInfo>, IMessage, IEquatable<TbCultivationEffectInfo>, IDeepCloneable<TbCultivationEffectInfo>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationEffectInfo> _parser = new MessageParser<TbCultivationEffectInfo>(() => new TbCultivationEffectInfo());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationEffectInfo> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Commoneffect.CCultivationEffectInfo>)(Cfg.Commoneffect.CCultivationEffectInfo.Parser));

		private readonly RepeatedField<CCultivationEffectInfo> dataList_ = new RepeatedField<CCultivationEffectInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationEffectInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[82];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.TbCultivationEffectInfo.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationEffectInfo> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationEffectInfo()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationEffectInfo(TbCultivationEffectInfo other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Commoneffect.CCultivationEffectInfo>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationEffectInfo Clone()
		{
			return new TbCultivationEffectInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.TbCultivationEffectInfo)(this)).Equals((Cfg.Commoneffect.TbCultivationEffectInfo)(other as TbCultivationEffectInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationEffectInfo other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((other != this) ? 1 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!((RepeatedField<Cfg.Commoneffect.CCultivationEffectInfo>)(dataList_)).Equals((RepeatedField<Cfg.Commoneffect.CCultivationEffectInfo>)(other.dataList_))) ? 4 : 5);
					break;
				case 5:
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
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_005b;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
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
				default:
					((RepeatedField<Cfg.Commoneffect.CCultivationEffectInfo>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Commoneffect.CCultivationEffectInfo>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Commoneffect.CCultivationEffectInfo>)(dataList_)).CalculateSize((FieldCodec<Cfg.Commoneffect.CCultivationEffectInfo>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_0073;
					}
					break;
				}
				break;
				IL_0073:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCultivationEffectInfo other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Commoneffect.CCultivationEffectInfo>)(dataList_)).Add((IEnumerable<Cfg.Commoneffect.CCultivationEffectInfo>)(other.dataList_));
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
						((RepeatedField<Cfg.Commoneffect.CCultivationEffectInfo>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Commoneffect.CCultivationEffectInfo>)(_repeated_dataList_codec));
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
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
