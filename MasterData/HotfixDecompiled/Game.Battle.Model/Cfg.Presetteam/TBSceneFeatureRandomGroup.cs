namespace Cfg.Presetteam
{
	public sealed class TBSceneFeatureRandomGroup : IMessage<TBSceneFeatureRandomGroup>, IMessage, IEquatable<TBSceneFeatureRandomGroup>, IDeepCloneable<TBSceneFeatureRandomGroup>, IBufferMessage
	{
		private static readonly MessageParser<TBSceneFeatureRandomGroup> _parser = new MessageParser<TBSceneFeatureRandomGroup>(() => new TBSceneFeatureRandomGroup());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CSceneFeatureRandomGroup> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Presetteam.CSceneFeatureRandomGroup>)(Cfg.Presetteam.CSceneFeatureRandomGroup.Parser));

		private readonly RepeatedField<CSceneFeatureRandomGroup> dataList_ = new RepeatedField<CSceneFeatureRandomGroup>();

		[DebuggerNonUserCode]
		public static MessageParser<TBSceneFeatureRandomGroup> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPresetteamReflection.Descriptor)).MessageTypes[12];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Presetteam.TBSceneFeatureRandomGroup.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CSceneFeatureRandomGroup> DataList => dataList_;

		[DebuggerNonUserCode]
		public TBSceneFeatureRandomGroup()
		{
		}

		[DebuggerNonUserCode]
		public TBSceneFeatureRandomGroup(TBSceneFeatureRandomGroup other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Presetteam.CSceneFeatureRandomGroup>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TBSceneFeatureRandomGroup Clone()
		{
			return new TBSceneFeatureRandomGroup(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Presetteam.TBSceneFeatureRandomGroup)(this)).Equals((Cfg.Presetteam.TBSceneFeatureRandomGroup)(other as TBSceneFeatureRandomGroup));
		}

		[DebuggerNonUserCode]
		public bool Equals(TBSceneFeatureRandomGroup other)
		{
			int num = ((other == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = (((RepeatedField<Cfg.Presetteam.CSceneFeatureRandomGroup>)(dataList_)).Equals((RepeatedField<Cfg.Presetteam.CSceneFeatureRandomGroup>)(other.dataList_)) ? 2 : 5);
					break;
				case 1:
					num = ((other != this) ? 3 : 4);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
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
				((RepeatedField<Cfg.Presetteam.CSceneFeatureRandomGroup>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Presetteam.CSceneFeatureRandomGroup>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Presetteam.CSceneFeatureRandomGroup>)(dataList_)).CalculateSize((FieldCodec<Cfg.Presetteam.CSceneFeatureRandomGroup>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TBSceneFeatureRandomGroup other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Presetteam.CSceneFeatureRandomGroup>)(dataList_)).Add((IEnumerable<Cfg.Presetteam.CSceneFeatureRandomGroup>)(other.dataList_));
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
					default:
						num = ((num2 == (uint)(10)) ? 1 : 3);
						continue;
					case 1:
						((RepeatedField<Cfg.Presetteam.CSceneFeatureRandomGroup>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Presetteam.CSceneFeatureRandomGroup>)(_repeated_dataList_codec));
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
					}
					break;
				}
			}
		}
	}
}
