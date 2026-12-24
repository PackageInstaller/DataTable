namespace Cfg.Cultivation
{
	public sealed class TbCultivationScriptDifficulty : IMessage<TbCultivationScriptDifficulty>, IMessage, IEquatable<TbCultivationScriptDifficulty>, IDeepCloneable<TbCultivationScriptDifficulty>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationScriptDifficulty> _parser = new MessageParser<TbCultivationScriptDifficulty>(() => new TbCultivationScriptDifficulty());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationScriptDifficulty> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Cultivation.CCultivationScriptDifficulty>)(Cfg.Cultivation.CCultivationScriptDifficulty.Parser));

		private readonly RepeatedField<CCultivationScriptDifficulty> dataList_ = new RepeatedField<CCultivationScriptDifficulty>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationScriptDifficulty> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[105];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.TbCultivationScriptDifficulty.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationScriptDifficulty> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationScriptDifficulty()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationScriptDifficulty(TbCultivationScriptDifficulty other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Cultivation.CCultivationScriptDifficulty>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationScriptDifficulty Clone()
		{
			return new TbCultivationScriptDifficulty(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.TbCultivationScriptDifficulty)(this)).Equals((Cfg.Cultivation.TbCultivationScriptDifficulty)(other as TbCultivationScriptDifficulty));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationScriptDifficulty other)
		{
			int num = ((other == null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other != this) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = (((RepeatedField<Cfg.Cultivation.CCultivationScriptDifficulty>)(dataList_)).Equals((RepeatedField<Cfg.Cultivation.CCultivationScriptDifficulty>)(other.dataList_)) ? 0 : 4);
					break;
				case 4:
					return (byte)(0) != 0;
				case 0:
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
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
				((RepeatedField<Cfg.Cultivation.CCultivationScriptDifficulty>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.CCultivationScriptDifficulty>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<Cfg.Cultivation.CCultivationScriptDifficulty>)(dataList_)).CalculateSize((FieldCodec<Cfg.Cultivation.CCultivationScriptDifficulty>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbCultivationScriptDifficulty other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Cultivation.CCultivationScriptDifficulty>)(dataList_)).Add((IEnumerable<Cfg.Cultivation.CCultivationScriptDifficulty>)(other.dataList_));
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
						((RepeatedField<Cfg.Cultivation.CCultivationScriptDifficulty>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.CCultivationScriptDifficulty>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 3);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
