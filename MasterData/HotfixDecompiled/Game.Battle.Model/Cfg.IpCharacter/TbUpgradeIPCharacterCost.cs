namespace Cfg.IpCharacter
{
	public sealed class TbUpgradeIPCharacterCost : IMessage<TbUpgradeIPCharacterCost>, IMessage, IEquatable<TbUpgradeIPCharacterCost>, IDeepCloneable<TbUpgradeIPCharacterCost>, IBufferMessage
	{
		private static readonly MessageParser<TbUpgradeIPCharacterCost> _parser = new MessageParser<TbUpgradeIPCharacterCost>(() => new TbUpgradeIPCharacterCost());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CUpgradeIPCharacterCost> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<CUpgradeIPCharacterCost>)(CUpgradeIPCharacterCost.Parser));

		private readonly RepeatedField<CUpgradeIPCharacterCost> dataList_ = new RepeatedField<CUpgradeIPCharacterCost>();

		[DebuggerNonUserCode]
		public static MessageParser<TbUpgradeIPCharacterCost> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[47];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbUpgradeIPCharacterCost.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CUpgradeIPCharacterCost> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbUpgradeIPCharacterCost()
		{
		}

		[DebuggerNonUserCode]
		public TbUpgradeIPCharacterCost(TbUpgradeIPCharacterCost other)
			: this()
		{
			dataList_ = ((RepeatedField<CUpgradeIPCharacterCost>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbUpgradeIPCharacterCost Clone()
		{
			return new TbUpgradeIPCharacterCost(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbUpgradeIPCharacterCost)(this)).Equals((TbUpgradeIPCharacterCost)(other as TbUpgradeIPCharacterCost));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbUpgradeIPCharacterCost other)
		{
			int num = ((other == null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((other != this) ? 1 : 3);
					break;
				case 1:
					num = (((RepeatedField<CUpgradeIPCharacterCost>)(dataList_)).Equals((RepeatedField<CUpgradeIPCharacterCost>)(other.dataList_)) ? 5 : 2);
					break;
				case 3:
					return (byte)(1) != 0;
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
						goto IL_0043;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_0043:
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
					((RepeatedField<CUpgradeIPCharacterCost>)(dataList_)).WriteTo(ref output, (FieldCodec<CUpgradeIPCharacterCost>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<CUpgradeIPCharacterCost>)(dataList_)).CalculateSize((FieldCodec<CUpgradeIPCharacterCost>)(_repeated_dataList_codec))));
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
		public void MergeFrom(TbUpgradeIPCharacterCost other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CUpgradeIPCharacterCost>)(dataList_)).Add((IEnumerable<CUpgradeIPCharacterCost>)(other.dataList_));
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
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 1:
						((RepeatedField<CUpgradeIPCharacterCost>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CUpgradeIPCharacterCost>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 == (uint)(10)) ? 1 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
