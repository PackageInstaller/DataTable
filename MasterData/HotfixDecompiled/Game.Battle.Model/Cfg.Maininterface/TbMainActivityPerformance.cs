namespace Cfg.Maininterface
{
	public sealed class TbMainActivityPerformance : IMessage<TbMainActivityPerformance>, IMessage, IEquatable<TbMainActivityPerformance>, IDeepCloneable<TbMainActivityPerformance>, IBufferMessage
	{
		private static readonly MessageParser<TbMainActivityPerformance> _parser = new MessageParser<TbMainActivityPerformance>(() => new TbMainActivityPerformance());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CMainActivityPerformance> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Maininterface.CMainActivityPerformance>)(Cfg.Maininterface.CMainActivityPerformance.Parser));

		private readonly RepeatedField<CMainActivityPerformance> dataList_ = new RepeatedField<CMainActivityPerformance>();

		[DebuggerNonUserCode]
		public static MessageParser<TbMainActivityPerformance> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMaininterfaceReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Maininterface.TbMainActivityPerformance.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CMainActivityPerformance> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbMainActivityPerformance()
		{
		}

		[DebuggerNonUserCode]
		public TbMainActivityPerformance(TbMainActivityPerformance other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Maininterface.CMainActivityPerformance>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbMainActivityPerformance Clone()
		{
			return new TbMainActivityPerformance(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Maininterface.TbMainActivityPerformance)(this)).Equals((Cfg.Maininterface.TbMainActivityPerformance)(other as TbMainActivityPerformance));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbMainActivityPerformance other)
		{
			int num = ((other != null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (((RepeatedField<Cfg.Maininterface.CMainActivityPerformance>)(dataList_)).Equals((RepeatedField<Cfg.Maininterface.CMainActivityPerformance>)(other.dataList_)) ? 5 : 1);
					break;
				case 3:
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other != this) ? 0 : 3);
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				}
				break;
				IL_001e:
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
				((RepeatedField<Cfg.Maininterface.CMainActivityPerformance>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Maininterface.CMainActivityPerformance>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<Cfg.Maininterface.CMainActivityPerformance>)(dataList_)).CalculateSize((FieldCodec<Cfg.Maininterface.CMainActivityPerformance>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbMainActivityPerformance other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Maininterface.CMainActivityPerformance>)(dataList_)).Add((IEnumerable<Cfg.Maininterface.CMainActivityPerformance>)(other.dataList_));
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
						((RepeatedField<Cfg.Maininterface.CMainActivityPerformance>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Maininterface.CMainActivityPerformance>)(_repeated_dataList_codec));
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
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
