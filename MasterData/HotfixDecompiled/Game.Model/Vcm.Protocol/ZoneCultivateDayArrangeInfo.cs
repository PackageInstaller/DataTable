namespace Vcm.Protocol
{
	public sealed class ZoneCultivateDayArrangeInfo : IMessage<ZoneCultivateDayArrangeInfo>, IMessage, IEquatable<ZoneCultivateDayArrangeInfo>, IDeepCloneable<ZoneCultivateDayArrangeInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateDayArrangeInfo> _parser = new MessageParser<ZoneCultivateDayArrangeInfo>(() => new ZoneCultivateDayArrangeInfo());

		private UnknownFieldSet _unknownFields;

		public const int LiveInfoListFieldNumber = 1;

		private static readonly FieldCodec<ZoneCultivateLiveInfo> _repeated_liveInfoList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<ZoneCultivateLiveInfo>)(ZoneCultivateLiveInfo.Parser));

		private readonly RepeatedField<ZoneCultivateLiveInfo> liveInfoList_ = new RepeatedField<ZoneCultivateLiveInfo>();

		public const int TrainInfoListFieldNumber = 2;

		private static readonly FieldCodec<ZoneCultivateTrainInfo> _repeated_trainInfoList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneCultivateTrainInfo>)(ZoneCultivateTrainInfo.Parser));

		private readonly RepeatedField<ZoneCultivateTrainInfo> trainInfoList_ = new RepeatedField<ZoneCultivateTrainInfo>();

		public const int RestInfoListFieldNumber = 3;

		private static readonly FieldCodec<ZoneCultivateRestInfo> _repeated_restInfoList_codec = FieldCodec.ForMessage(((uint)(26)), (MessageParser<ZoneCultivateRestInfo>)(ZoneCultivateRestInfo.Parser));

		private readonly RepeatedField<ZoneCultivateRestInfo> restInfoList_ = new RepeatedField<ZoneCultivateRestInfo>();

		public const int DateArrangeListFieldNumber = 4;

		private static readonly FieldCodec<ZoneCultivateDateArrangeInfo> _repeated_dateArrangeList_codec = FieldCodec.ForMessage(((uint)34), (MessageParser<ZoneCultivateDateArrangeInfo>)(ZoneCultivateDateArrangeInfo.Parser));

		private readonly RepeatedField<ZoneCultivateDateArrangeInfo> dateArrangeList_ = new RepeatedField<ZoneCultivateDateArrangeInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateDayArrangeInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[11];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateDayArrangeInfo.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateLiveInfo> LiveInfoList => liveInfoList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateTrainInfo> TrainInfoList => trainInfoList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateRestInfo> RestInfoList => restInfoList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateDateArrangeInfo> DateArrangeList => dateArrangeList_;

		[DebuggerNonUserCode]
		public ZoneCultivateDayArrangeInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateDayArrangeInfo(ZoneCultivateDayArrangeInfo other)
			: this()
		{
			liveInfoList_ = ((RepeatedField<ZoneCultivateLiveInfo>)(other.liveInfoList_)).Clone();
			trainInfoList_ = ((RepeatedField<ZoneCultivateTrainInfo>)(other.trainInfoList_)).Clone();
			restInfoList_ = ((RepeatedField<ZoneCultivateRestInfo>)(other.restInfoList_)).Clone();
			dateArrangeList_ = ((RepeatedField<ZoneCultivateDateArrangeInfo>)(other.dateArrangeList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateDayArrangeInfo Clone()
		{
			return new ZoneCultivateDayArrangeInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateDayArrangeInfo)(this)).Equals((ZoneCultivateDayArrangeInfo)(other as ZoneCultivateDayArrangeInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateDayArrangeInfo other)
		{
			int num = ((other != null) ? 11 : 10);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((!((RepeatedField<ZoneCultivateRestInfo>)(restInfoList_)).Equals((RepeatedField<ZoneCultivateRestInfo>)(other.restInfoList_))) ? 2 : 9);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 11:
					num = ((other != this) ? 3 : 4);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = (((RepeatedField<ZoneCultivateDateArrangeInfo>)(dateArrangeList_)).Equals((RepeatedField<ZoneCultivateDateArrangeInfo>)(other.dateArrangeList_)) ? 8 : 1);
					break;
				case 3:
					num = ((!((RepeatedField<ZoneCultivateLiveInfo>)(liveInfoList_)).Equals((RepeatedField<ZoneCultivateLiveInfo>)(other.liveInfoList_))) ? 7 : 6);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((!((RepeatedField<ZoneCultivateTrainInfo>)(trainInfoList_)).Equals((RepeatedField<ZoneCultivateTrainInfo>)(other.trainInfoList_))) ? 0 : 5);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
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
					num2 ^= liveInfoList_.GetHashCode();
					num2 ^= trainInfoList_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (restInfoList_.GetHashCode()));
					num2 ^= dateArrangeList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0086;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0086:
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
					((RepeatedField<ZoneCultivateLiveInfo>)(liveInfoList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateLiveInfo>)(_repeated_liveInfoList_codec));
					((RepeatedField<ZoneCultivateTrainInfo>)(trainInfoList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateTrainInfo>)(_repeated_trainInfoList_codec));
					((RepeatedField<ZoneCultivateRestInfo>)(restInfoList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateRestInfo>)(_repeated_restInfoList_codec));
					((RepeatedField<ZoneCultivateDateArrangeInfo>)(dateArrangeList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateDateArrangeInfo>)(_repeated_dateArrangeList_codec));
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
					num2 += ((RepeatedField<ZoneCultivateLiveInfo>)(liveInfoList_)).CalculateSize((FieldCodec<ZoneCultivateLiveInfo>)(_repeated_liveInfoList_codec));
					num2 += ((RepeatedField<ZoneCultivateTrainInfo>)(trainInfoList_)).CalculateSize((FieldCodec<ZoneCultivateTrainInfo>)(_repeated_trainInfoList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneCultivateRestInfo>)(restInfoList_)).CalculateSize((FieldCodec<ZoneCultivateRestInfo>)(_repeated_restInfoList_codec))));
					num2 += ((RepeatedField<ZoneCultivateDateArrangeInfo>)(dateArrangeList_)).CalculateSize((FieldCodec<ZoneCultivateDateArrangeInfo>)(_repeated_dateArrangeList_codec));
					if (_unknownFields != null)
					{
						goto IL_0095;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0095:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateDayArrangeInfo other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<ZoneCultivateLiveInfo>)(liveInfoList_)).Add((IEnumerable<ZoneCultivateLiveInfo>)(other.liveInfoList_));
				((RepeatedField<ZoneCultivateTrainInfo>)(trainInfoList_)).Add((IEnumerable<ZoneCultivateTrainInfo>)(other.trainInfoList_));
				((RepeatedField<ZoneCultivateRestInfo>)(restInfoList_)).Add((IEnumerable<ZoneCultivateRestInfo>)(other.restInfoList_));
				((RepeatedField<ZoneCultivateDateArrangeInfo>)(dateArrangeList_)).Add((IEnumerable<ZoneCultivateDateArrangeInfo>)(other.dateArrangeList_));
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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 1:
						((RepeatedField<ZoneCultivateDateArrangeInfo>)(dateArrangeList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateDateArrangeInfo>)(_repeated_dateArrangeList_codec));
						break;
					default:
						num = ((num2 <= (uint)18) ? 4 : 8);
						continue;
					case 0:
						if (num2 == (uint)18)
						{
							num = 2;
							continue;
						}
						goto IL_0072;
					case 8:
						num = ((num2 == (uint)(26)) ? 3 : 7);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 10;
							continue;
						}
						return;
					case 3:
						((RepeatedField<ZoneCultivateRestInfo>)(restInfoList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateRestInfo>)(_repeated_restInfoList_codec));
						break;
					case 7:
						if (num2 == (uint)34)
						{
							num = 1;
							continue;
						}
						goto IL_0072;
					case 2:
						((RepeatedField<ZoneCultivateTrainInfo>)(trainInfoList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateTrainInfo>)(_repeated_trainInfoList_codec));
						break;
					case 9:
						((RepeatedField<ZoneCultivateLiveInfo>)(liveInfoList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateLiveInfo>)(_repeated_liveInfoList_codec));
						break;
					case 4:
						{
							num = ((num2 == (uint)(10)) ? 9 : 0);
							continue;
						}
						IL_0072:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
