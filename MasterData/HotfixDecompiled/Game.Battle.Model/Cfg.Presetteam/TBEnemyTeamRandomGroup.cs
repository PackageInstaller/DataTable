namespace Cfg.Presetteam
{
	public sealed class TBEnemyTeamRandomGroup : IMessage<TBEnemyTeamRandomGroup>, IMessage, IEquatable<TBEnemyTeamRandomGroup>, IDeepCloneable<TBEnemyTeamRandomGroup>, IBufferMessage
	{
		private static readonly MessageParser<TBEnemyTeamRandomGroup> _parser = new MessageParser<TBEnemyTeamRandomGroup>(() => new TBEnemyTeamRandomGroup());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CEnemyTeamRandomGroup> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CEnemyTeamRandomGroup>)(CEnemyTeamRandomGroup.Parser));

		private readonly RepeatedField<CEnemyTeamRandomGroup> dataList_ = new RepeatedField<CEnemyTeamRandomGroup>();

		[DebuggerNonUserCode]
		public static MessageParser<TBEnemyTeamRandomGroup> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPresetteamReflection.Descriptor)).MessageTypes[10];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TBEnemyTeamRandomGroup.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CEnemyTeamRandomGroup> DataList => dataList_;

		[DebuggerNonUserCode]
		public TBEnemyTeamRandomGroup()
		{
		}

		[DebuggerNonUserCode]
		public TBEnemyTeamRandomGroup(TBEnemyTeamRandomGroup other)
			: this()
		{
			dataList_ = ((RepeatedField<CEnemyTeamRandomGroup>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TBEnemyTeamRandomGroup Clone()
		{
			return new TBEnemyTeamRandomGroup(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TBEnemyTeamRandomGroup)(this)).Equals((TBEnemyTeamRandomGroup)(other as TBEnemyTeamRandomGroup));
		}

		[DebuggerNonUserCode]
		public bool Equals(TBEnemyTeamRandomGroup other)
		{
			int num = ((other == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other == this) ? 5 : 3);
					break;
				case 5:
					return (byte)(1) != 0;
				case 3:
					num = (((RepeatedField<CEnemyTeamRandomGroup>)(dataList_)).Equals((RepeatedField<CEnemyTeamRandomGroup>)(other.dataList_)) ? 2 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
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
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_005b;
					}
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
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<CEnemyTeamRandomGroup>)(dataList_)).WriteTo(ref output, (FieldCodec<CEnemyTeamRandomGroup>)(_repeated_dataList_codec));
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
					num2 = 0;
					num2 += ((RepeatedField<CEnemyTeamRandomGroup>)(dataList_)).CalculateSize((FieldCodec<CEnemyTeamRandomGroup>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0061;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0061:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TBEnemyTeamRandomGroup other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CEnemyTeamRandomGroup>)(dataList_)).Add((IEnumerable<CEnemyTeamRandomGroup>)(other.dataList_));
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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 2 : 3);
						continue;
					case 3:
						((RepeatedField<CEnemyTeamRandomGroup>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CEnemyTeamRandomGroup>)(_repeated_dataList_codec));
						break;
					case 1:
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
