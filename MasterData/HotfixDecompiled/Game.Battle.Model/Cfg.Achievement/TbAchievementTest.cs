namespace Cfg.Achievement
{
	public sealed class TbAchievementTest : IMessage<TbAchievementTest>, IMessage, IEquatable<TbAchievementTest>, IDeepCloneable<TbAchievementTest>, IBufferMessage
	{
		private static readonly MessageParser<TbAchievementTest> _parser = new MessageParser<TbAchievementTest>(() => new TbAchievementTest());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CAchievement> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Achievement.CAchievement>)(Cfg.Achievement.CAchievement.Parser));

		private readonly RepeatedField<CAchievement> dataList_ = new RepeatedField<CAchievement>();

		[DebuggerNonUserCode]
		public static MessageParser<TbAchievementTest> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgAchievementReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Achievement.TbAchievementTest.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CAchievement> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbAchievementTest()
		{
		}

		[DebuggerNonUserCode]
		public TbAchievementTest(TbAchievementTest other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Achievement.CAchievement>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbAchievementTest Clone()
		{
			return new TbAchievementTest(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Achievement.TbAchievementTest)(this)).Equals((Cfg.Achievement.TbAchievementTest)(other as TbAchievementTest));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbAchievementTest other)
		{
			int num = ((other != null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 3 : 4);
					break;
				case 3:
					return (byte)(1) != 0;
				case 4:
					num = (((RepeatedField<Cfg.Achievement.CAchievement>)(dataList_)).Equals((RepeatedField<Cfg.Achievement.CAchievement>)(other.dataList_)) ? 2 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_004b;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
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
					((RepeatedField<Cfg.Achievement.CAchievement>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Achievement.CAchievement>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.Achievement.CAchievement>)(dataList_)).CalculateSize((FieldCodec<Cfg.Achievement.CAchievement>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbAchievementTest other)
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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 2);
						continue;
					case 2:
						((RepeatedField<Cfg.Achievement.CAchievement>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Achievement.CAchievement>)(_repeated_dataList_codec));
						break;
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
