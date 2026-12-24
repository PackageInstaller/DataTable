namespace Cfg.Presetteam
{
	public sealed class TBTeamsNameConf : IMessage<TBTeamsNameConf>, IMessage, IEquatable<TBTeamsNameConf>, IDeepCloneable<TBTeamsNameConf>, IBufferMessage
	{
		private static readonly MessageParser<TBTeamsNameConf> _parser = new MessageParser<TBTeamsNameConf>(() => new TBTeamsNameConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CTeamsNameConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Presetteam.CTeamsNameConf>)(Cfg.Presetteam.CTeamsNameConf.Parser));

		private readonly RepeatedField<CTeamsNameConf> dataList_ = new RepeatedField<CTeamsNameConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TBTeamsNameConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPresetteamReflection.Descriptor)).MessageTypes[13];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Presetteam.TBTeamsNameConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CTeamsNameConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TBTeamsNameConf()
		{
		}

		[DebuggerNonUserCode]
		public TBTeamsNameConf(TBTeamsNameConf other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Presetteam.CTeamsNameConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TBTeamsNameConf Clone()
		{
			return new TBTeamsNameConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Presetteam.TBTeamsNameConf)(this)).Equals((Cfg.Presetteam.TBTeamsNameConf)(other as TBTeamsNameConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TBTeamsNameConf other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((!((RepeatedField<Cfg.Presetteam.CTeamsNameConf>)(dataList_)).Equals((RepeatedField<Cfg.Presetteam.CTeamsNameConf>)(other.dataList_))) ? 1 : 2);
					break;
				case 5:
					num = ((other != this) ? 4 : 0);
					break;
				case 0:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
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
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_004c;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_004c:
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
					((RepeatedField<Cfg.Presetteam.CTeamsNameConf>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Presetteam.CTeamsNameConf>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Presetteam.CTeamsNameConf>)(dataList_)).CalculateSize((FieldCodec<Cfg.Presetteam.CTeamsNameConf>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_004d;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_004d:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TBTeamsNameConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Presetteam.CTeamsNameConf>)(dataList_)).Add((IEnumerable<Cfg.Presetteam.CTeamsNameConf>)(other.dataList_));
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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 0);
						continue;
					case 0:
						((RepeatedField<Cfg.Presetteam.CTeamsNameConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Presetteam.CTeamsNameConf>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
