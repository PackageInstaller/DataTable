namespace Cfg.Commoncondition
{
	public sealed class NotInStage : IMessage<NotInStage>, IMessage, IEquatable<NotInStage>, IDeepCloneable<NotInStage>, IBufferMessage
	{
		private static readonly MessageParser<NotInStage> _parser = new MessageParser<NotInStage>(() => new NotInStage());

		private UnknownFieldSet _unknownFields;

		public const int StageListFieldNumber = 1;

		private static readonly FieldCodec<global::Cfg.Cultivation.EScheduleStageType> _repeated_stageList_codec = FieldCodec.ForEnum(((uint)8), (Func<Cfg.Cultivation.EScheduleStageType, int>)((Func<global::Cfg.Cultivation.EScheduleStageType, int>)((global::Cfg.Cultivation.EScheduleStageType x) => (int)x)), (Func<int, Cfg.Cultivation.EScheduleStageType>)((Func<int, global::Cfg.Cultivation.EScheduleStageType>)((int x) => (global::Cfg.Cultivation.EScheduleStageType)x)));

		private readonly RepeatedField<global::Cfg.Cultivation.EScheduleStageType> stageList_ = new RepeatedField<global::Cfg.Cultivation.EScheduleStageType>();

		[DebuggerNonUserCode]
		public static MessageParser<NotInStage> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[78];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.NotInStage.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Cultivation.EScheduleStageType> StageList => stageList_;

		[DebuggerNonUserCode]
		public NotInStage()
		{
		}

		[DebuggerNonUserCode]
		public NotInStage(NotInStage other)
			: this()
		{
			stageList_ = ((RepeatedField<Cfg.Cultivation.EScheduleStageType>)(other.stageList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public NotInStage Clone()
		{
			return new NotInStage(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.NotInStage)(this)).Equals((Cfg.Commoncondition.NotInStage)(other as NotInStage));
		}

		[DebuggerNonUserCode]
		public bool Equals(NotInStage other)
		{
			int num = ((other == null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other == this) ? 2 : 5);
					break;
				case 5:
					num = (((RepeatedField<Cfg.Cultivation.EScheduleStageType>)(stageList_)).Equals((RepeatedField<Cfg.Cultivation.EScheduleStageType>)(other.stageList_)) ? 1 : 0);
					break;
				case 1:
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
					num2 ^= stageList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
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
				default:
					((RepeatedField<Cfg.Cultivation.EScheduleStageType>)(stageList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.EScheduleStageType>)(_repeated_stageList_codec));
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
					num2 += ((RepeatedField<Cfg.Cultivation.EScheduleStageType>)(stageList_)).CalculateSize((FieldCodec<Cfg.Cultivation.EScheduleStageType>)(_repeated_stageList_codec));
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
		public void MergeFrom(NotInStage other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Cultivation.EScheduleStageType>)(stageList_)).Add((IEnumerable<Cfg.Cultivation.EScheduleStageType>)(other.stageList_));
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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 3:
						((RepeatedField<Cfg.Cultivation.EScheduleStageType>)(stageList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.EScheduleStageType>)(_repeated_stageList_codec));
						break;
					case 0:
						if (num2 != (uint)ExprUtility.Add((-201418147), (201418157)))
						{
							num = 1;
							continue;
						}
						goto IL_00b2;
					default:
						if (num2 != (uint)8)
						{
							num = 0;
							continue;
						}
						goto IL_00b2;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 1:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_00b2:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
