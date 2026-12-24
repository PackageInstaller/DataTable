namespace Cfg.Presetteam
{
	public sealed class TBPlayerTeamConf : IMessage<TBPlayerTeamConf>, IMessage, IEquatable<TBPlayerTeamConf>, IDeepCloneable<TBPlayerTeamConf>, IBufferMessage
	{
		private static readonly MessageParser<TBPlayerTeamConf> _parser = new MessageParser<TBPlayerTeamConf>(() => new TBPlayerTeamConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CPlayerTeamConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Presetteam.CPlayerTeamConf>)(Cfg.Presetteam.CPlayerTeamConf.Parser));

		private readonly RepeatedField<CPlayerTeamConf> dataList_ = new RepeatedField<CPlayerTeamConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TBPlayerTeamConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPresetteamReflection.Descriptor)).MessageTypes[11];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Presetteam.TBPlayerTeamConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CPlayerTeamConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TBPlayerTeamConf()
		{
		}

		[DebuggerNonUserCode]
		public TBPlayerTeamConf(TBPlayerTeamConf other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Presetteam.CPlayerTeamConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TBPlayerTeamConf Clone()
		{
			return new TBPlayerTeamConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Presetteam.TBPlayerTeamConf)(this)).Equals((Cfg.Presetteam.TBPlayerTeamConf)(other as TBPlayerTeamConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TBPlayerTeamConf other)
		{
			int num = ((other == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((!((RepeatedField<Cfg.Presetteam.CPlayerTeamConf>)(dataList_)).Equals((RepeatedField<Cfg.Presetteam.CPlayerTeamConf>)(other.dataList_))) ? 0 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				case 1:
					num = ((other == this) ? 5 : 3);
					break;
				case 4:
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
						goto IL_0042;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_0042:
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
					((RepeatedField<Cfg.Presetteam.CPlayerTeamConf>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Presetteam.CPlayerTeamConf>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<Cfg.Presetteam.CPlayerTeamConf>)(dataList_)).CalculateSize((FieldCodec<Cfg.Presetteam.CPlayerTeamConf>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TBPlayerTeamConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Presetteam.CPlayerTeamConf>)(dataList_)).Add((IEnumerable<Cfg.Presetteam.CPlayerTeamConf>)(other.dataList_));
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
						((RepeatedField<Cfg.Presetteam.CPlayerTeamConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Presetteam.CPlayerTeamConf>)(_repeated_dataList_codec));
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)(10)) ? 0 : 2);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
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
