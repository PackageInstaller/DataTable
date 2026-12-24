namespace Cfg.Cultivation
{
	public sealed class TbCultivationPlayer : IMessage<TbCultivationPlayer>, IMessage, IEquatable<TbCultivationPlayer>, IDeepCloneable<TbCultivationPlayer>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationPlayer> _parser = new MessageParser<TbCultivationPlayer>(() => new TbCultivationPlayer());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationPlayer> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CCultivationPlayer>)(CCultivationPlayer.Parser));

		private readonly RepeatedField<CCultivationPlayer> dataList_ = new RepeatedField<CCultivationPlayer>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationPlayer> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[95];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbCultivationPlayer.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationPlayer> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationPlayer()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationPlayer(TbCultivationPlayer other)
			: this()
		{
			dataList_ = ((RepeatedField<CCultivationPlayer>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationPlayer Clone()
		{
			return new TbCultivationPlayer(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbCultivationPlayer)(this)).Equals((TbCultivationPlayer)(other as TbCultivationPlayer));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationPlayer other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = (((RepeatedField<CCultivationPlayer>)(dataList_)).Equals((RepeatedField<CCultivationPlayer>)(other.dataList_)) ? 1 : 4);
					break;
				case 0:
					num = ((other != this) ? 5 : 2);
					break;
				default:
					return (byte)(0) != 0;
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0043;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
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
					((RepeatedField<CCultivationPlayer>)(dataList_)).WriteTo(ref output, (FieldCodec<CCultivationPlayer>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CCultivationPlayer>)(dataList_)).CalculateSize((FieldCodec<CCultivationPlayer>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0044;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_0044:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCultivationPlayer other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CCultivationPlayer>)(dataList_)).Add((IEnumerable<CCultivationPlayer>)(other.dataList_));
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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 2:
						((RepeatedField<CCultivationPlayer>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CCultivationPlayer>)(_repeated_dataList_codec));
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
