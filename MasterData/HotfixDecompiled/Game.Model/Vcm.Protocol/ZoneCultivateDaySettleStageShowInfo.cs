namespace Vcm.Protocol
{
	public sealed class ZoneCultivateDaySettleStageShowInfo : IMessage<ZoneCultivateDaySettleStageShowInfo>, IMessage, IEquatable<ZoneCultivateDaySettleStageShowInfo>, IDeepCloneable<ZoneCultivateDaySettleStageShowInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateDaySettleStageShowInfo> _parser = new MessageParser<ZoneCultivateDaySettleStageShowInfo>(() => new ZoneCultivateDaySettleStageShowInfo());

		private UnknownFieldSet _unknownFields;

		public const int StepListFieldNumber = 11;

		private static readonly FieldCodec<ZoneCultivateDaySettleStageShowStepInfo> _repeated_stepList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<ZoneCultivateDaySettleStageShowStepInfo>)(ZoneCultivateDaySettleStageShowStepInfo.Parser));

		private readonly RepeatedField<ZoneCultivateDaySettleStageShowStepInfo> stepList_ = new RepeatedField<ZoneCultivateDaySettleStageShowStepInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateDaySettleStageShowInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[37];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateDaySettleStageShowInfo.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateDaySettleStageShowStepInfo> StepList => stepList_;

		[DebuggerNonUserCode]
		public ZoneCultivateDaySettleStageShowInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateDaySettleStageShowInfo(ZoneCultivateDaySettleStageShowInfo other)
			: this()
		{
			stepList_ = ((RepeatedField<ZoneCultivateDaySettleStageShowStepInfo>)(other.stepList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateDaySettleStageShowInfo Clone()
		{
			return new ZoneCultivateDaySettleStageShowInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateDaySettleStageShowInfo)(this)).Equals((ZoneCultivateDaySettleStageShowInfo)(other as ZoneCultivateDaySettleStageShowInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateDaySettleStageShowInfo other)
		{
			int num = ((other == null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other == this) ? 2 : 4);
					break;
				case 1:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((!((RepeatedField<ZoneCultivateDaySettleStageShowStepInfo>)(stepList_)).Equals((RepeatedField<ZoneCultivateDaySettleStageShowStepInfo>)(other.stepList_))) ? 1 : 0);
					break;
				case 0:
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
					num2 ^= stepList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_004a;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_004a:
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
					((RepeatedField<ZoneCultivateDaySettleStageShowStepInfo>)(stepList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateDaySettleStageShowStepInfo>)(_repeated_stepList_codec));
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
					num2 += ((RepeatedField<ZoneCultivateDaySettleStageShowStepInfo>)(stepList_)).CalculateSize((FieldCodec<ZoneCultivateDaySettleStageShowStepInfo>)(_repeated_stepList_codec));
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
		public void MergeFrom(ZoneCultivateDaySettleStageShowInfo other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<ZoneCultivateDaySettleStageShowStepInfo>)(stepList_)).Add((IEnumerable<ZoneCultivateDaySettleStageShowStepInfo>)(other.stepList_));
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
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						((RepeatedField<ZoneCultivateDaySettleStageShowStepInfo>)(stepList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateDaySettleStageShowStepInfo>)(_repeated_stepList_codec));
						break;
					default:
						num = ((num2 != (uint)90) ? 1 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
