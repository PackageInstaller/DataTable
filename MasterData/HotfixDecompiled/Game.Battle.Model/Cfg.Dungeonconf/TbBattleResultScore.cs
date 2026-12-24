namespace Cfg.Dungeonconf
{
	public sealed class TbBattleResultScore : IMessage<TbBattleResultScore>, IMessage, IEquatable<TbBattleResultScore>, IDeepCloneable<TbBattleResultScore>, IBufferMessage
	{
		private static readonly MessageParser<TbBattleResultScore> _parser = new MessageParser<TbBattleResultScore>(() => new TbBattleResultScore());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CBattleResultScore> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CBattleResultScore>)(CBattleResultScore.Parser));

		private readonly RepeatedField<CBattleResultScore> dataList_ = new RepeatedField<CBattleResultScore>();

		[DebuggerNonUserCode]
		public static MessageParser<TbBattleResultScore> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgDungeonconfReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbBattleResultScore.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CBattleResultScore> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbBattleResultScore()
		{
		}

		[DebuggerNonUserCode]
		public TbBattleResultScore(TbBattleResultScore other)
			: this()
		{
			dataList_ = ((RepeatedField<CBattleResultScore>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbBattleResultScore Clone()
		{
			return new TbBattleResultScore(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbBattleResultScore)(this)).Equals((TbBattleResultScore)(other as TbBattleResultScore));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbBattleResultScore other)
		{
			int num = ((other == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 2 : 3);
					break;
				case 3:
					num = (((RepeatedField<CBattleResultScore>)(dataList_)).Equals((RepeatedField<CBattleResultScore>)(other.dataList_)) ? 4 : 5);
					break;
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
					num2 ^= _unknownFields.GetHashCode();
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
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<CBattleResultScore>)(dataList_)).WriteTo(ref output, (FieldCodec<CBattleResultScore>)(_repeated_dataList_codec));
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
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<CBattleResultScore>)(dataList_)).CalculateSize((FieldCodec<CBattleResultScore>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbBattleResultScore other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CBattleResultScore>)(dataList_)).Add((IEnumerable<CBattleResultScore>)(other.dataList_));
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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 1);
						continue;
					case 1:
						((RepeatedField<CBattleResultScore>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CBattleResultScore>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
