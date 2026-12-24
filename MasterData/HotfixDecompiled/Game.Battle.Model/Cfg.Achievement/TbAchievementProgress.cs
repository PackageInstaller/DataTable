namespace Cfg.Achievement
{
	public sealed class TbAchievementProgress : IMessage<TbAchievementProgress>, IMessage, IEquatable<TbAchievementProgress>, IDeepCloneable<TbAchievementProgress>, IBufferMessage
	{
		private static readonly MessageParser<TbAchievementProgress> _parser = new MessageParser<TbAchievementProgress>(() => new TbAchievementProgress());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CAchievementProgress> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Achievement.CAchievementProgress>)(Cfg.Achievement.CAchievementProgress.Parser));

		private readonly RepeatedField<CAchievementProgress> dataList_ = new RepeatedField<CAchievementProgress>();

		[DebuggerNonUserCode]
		public static MessageParser<TbAchievementProgress> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgAchievementReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Achievement.TbAchievementProgress.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CAchievementProgress> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbAchievementProgress()
		{
		}

		[DebuggerNonUserCode]
		public TbAchievementProgress(TbAchievementProgress other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Achievement.CAchievementProgress>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbAchievementProgress Clone()
		{
			return new TbAchievementProgress(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Achievement.TbAchievementProgress)(this)).Equals((Cfg.Achievement.TbAchievementProgress)(other as TbAchievementProgress));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbAchievementProgress other)
		{
			int num = ((other == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					num = (((RepeatedField<Cfg.Achievement.CAchievementProgress>)(dataList_)).Equals((RepeatedField<Cfg.Achievement.CAchievementProgress>)(other.dataList_)) ? 5 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 3 : 4);
					break;
				default:
					return (byte)(0) != 0;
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
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0053;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_0053:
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
				((RepeatedField<Cfg.Achievement.CAchievementProgress>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Achievement.CAchievementProgress>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Achievement.CAchievementProgress>)(dataList_)).CalculateSize((FieldCodec<Cfg.Achievement.CAchievementProgress>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_0062;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0062:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbAchievementProgress other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Achievement.CAchievementProgress>)(dataList_)).Add((IEnumerable<Cfg.Achievement.CAchievementProgress>)(other.dataList_));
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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 2);
						continue;
					case 2:
						((RepeatedField<Cfg.Achievement.CAchievementProgress>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Achievement.CAchievementProgress>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
