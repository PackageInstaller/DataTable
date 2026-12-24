namespace Cfg.Presetteam
{
	public sealed class TBChallengeTeamConf : IMessage<TBChallengeTeamConf>, IMessage, IEquatable<TBChallengeTeamConf>, IDeepCloneable<TBChallengeTeamConf>, IBufferMessage
	{
		private static readonly MessageParser<TBChallengeTeamConf> _parser = new MessageParser<TBChallengeTeamConf>(() => new TBChallengeTeamConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CChallengeTeamConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Presetteam.CChallengeTeamConf>)(Cfg.Presetteam.CChallengeTeamConf.Parser));

		private readonly RepeatedField<CChallengeTeamConf> dataList_ = new RepeatedField<CChallengeTeamConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TBChallengeTeamConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPresetteamReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Presetteam.TBChallengeTeamConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CChallengeTeamConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TBChallengeTeamConf()
		{
		}

		[DebuggerNonUserCode]
		public TBChallengeTeamConf(TBChallengeTeamConf other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Presetteam.CChallengeTeamConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TBChallengeTeamConf Clone()
		{
			return new TBChallengeTeamConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Presetteam.TBChallengeTeamConf)(this)).Equals((Cfg.Presetteam.TBChallengeTeamConf)(other as TBChallengeTeamConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TBChallengeTeamConf other)
		{
			int num = ((other != null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (((RepeatedField<Cfg.Presetteam.CChallengeTeamConf>)(dataList_)).Equals((RepeatedField<Cfg.Presetteam.CChallengeTeamConf>)(other.dataList_)) ? 4 : 0);
					break;
				case 3:
					num = ((other != this) ? 1 : 2);
					break;
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_004b;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_004b:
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
					((RepeatedField<Cfg.Presetteam.CChallengeTeamConf>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Presetteam.CChallengeTeamConf>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.Presetteam.CChallengeTeamConf>)(dataList_)).CalculateSize((FieldCodec<Cfg.Presetteam.CChallengeTeamConf>)(_repeated_dataList_codec));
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
		public void MergeFrom(TBChallengeTeamConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Presetteam.CChallengeTeamConf>)(dataList_)).Add((IEnumerable<Cfg.Presetteam.CChallengeTeamConf>)(other.dataList_));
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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 2);
						continue;
					case 2:
						((RepeatedField<Cfg.Presetteam.CChallengeTeamConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Presetteam.CChallengeTeamConf>)(_repeated_dataList_codec));
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
