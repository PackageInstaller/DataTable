namespace Cfg.Achievement
{
	public sealed class TbAchievement : IMessage<TbAchievement>, IMessage, IEquatable<TbAchievement>, IDeepCloneable<TbAchievement>, IBufferMessage
	{
		private static readonly MessageParser<TbAchievement> _parser = new MessageParser<TbAchievement>(() => new TbAchievement());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CAchievement> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Achievement.CAchievement>)(Cfg.Achievement.CAchievement.Parser));

		private readonly RepeatedField<CAchievement> dataList_ = new RepeatedField<CAchievement>();

		[DebuggerNonUserCode]
		public static MessageParser<TbAchievement> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgAchievementReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Achievement.TbAchievement.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CAchievement> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbAchievement()
		{
		}

		[DebuggerNonUserCode]
		public TbAchievement(TbAchievement other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Achievement.CAchievement>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbAchievement Clone()
		{
			return new TbAchievement(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Achievement.TbAchievement)(this)).Equals((Cfg.Achievement.TbAchievement)(other as TbAchievement));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbAchievement other)
		{
			int num = ((other != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((!((RepeatedField<Cfg.Achievement.CAchievement>)(dataList_)).Equals((RepeatedField<Cfg.Achievement.CAchievement>)(other.dataList_))) ? 2 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((other != this) ? 4 : 3);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 5:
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
				((RepeatedField<Cfg.Achievement.CAchievement>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Achievement.CAchievement>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.Achievement.CAchievement>)(dataList_)).CalculateSize((FieldCodec<Cfg.Achievement.CAchievement>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbAchievement other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Achievement.CAchievement>)(dataList_)).Add((IEnumerable<Cfg.Achievement.CAchievement>)(other.dataList_));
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
						num = ((num2 != (uint)(10)) ? 3 : 1);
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
					case 1:
						((RepeatedField<Cfg.Achievement.CAchievement>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Achievement.CAchievement>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
