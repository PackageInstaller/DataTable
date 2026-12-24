namespace Cfg.Storyarchive
{
	public sealed class TBPlotProgress : IMessage<TBPlotProgress>, IMessage, IEquatable<TBPlotProgress>, IDeepCloneable<TBPlotProgress>, IBufferMessage
	{
		private static readonly MessageParser<TBPlotProgress> _parser = new MessageParser<TBPlotProgress>(() => new TBPlotProgress());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CPlotProgress> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Storyarchive.CPlotProgress>)(Cfg.Storyarchive.CPlotProgress.Parser));

		private readonly RepeatedField<CPlotProgress> dataList_ = new RepeatedField<CPlotProgress>();

		[DebuggerNonUserCode]
		public static MessageParser<TBPlotProgress> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryarchiveReflection.Descriptor)).MessageTypes[10];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Storyarchive.TBPlotProgress.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CPlotProgress> DataList => dataList_;

		[DebuggerNonUserCode]
		public TBPlotProgress()
		{
		}

		[DebuggerNonUserCode]
		public TBPlotProgress(TBPlotProgress other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Storyarchive.CPlotProgress>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TBPlotProgress Clone()
		{
			return new TBPlotProgress(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Storyarchive.TBPlotProgress)(this)).Equals((Cfg.Storyarchive.TBPlotProgress)(other as TBPlotProgress));
		}

		[DebuggerNonUserCode]
		public bool Equals(TBPlotProgress other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (((RepeatedField<Cfg.Storyarchive.CPlotProgress>)(dataList_)).Equals((RepeatedField<Cfg.Storyarchive.CPlotProgress>)(other.dataList_)) ? 1 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((other == this) ? 4 : 2);
					break;
				case 5:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 1:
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
					((RepeatedField<Cfg.Storyarchive.CPlotProgress>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Storyarchive.CPlotProgress>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.Storyarchive.CPlotProgress>)(dataList_)).CalculateSize((FieldCodec<Cfg.Storyarchive.CPlotProgress>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_006a;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_006a:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TBPlotProgress other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Storyarchive.CPlotProgress>)(dataList_)).Add((IEnumerable<Cfg.Storyarchive.CPlotProgress>)(other.dataList_));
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
						((RepeatedField<Cfg.Storyarchive.CPlotProgress>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Storyarchive.CPlotProgress>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 == (uint)(10)) ? 3 : 1);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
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
