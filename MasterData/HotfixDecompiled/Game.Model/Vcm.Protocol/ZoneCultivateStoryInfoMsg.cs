namespace Vcm.Protocol
{
	public sealed class ZoneCultivateStoryInfoMsg : IMessage<ZoneCultivateStoryInfoMsg>, IMessage, IEquatable<ZoneCultivateStoryInfoMsg>, IDeepCloneable<ZoneCultivateStoryInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateStoryInfoMsg> _parser = new MessageParser<ZoneCultivateStoryInfoMsg>(() => new ZoneCultivateStoryInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int StageStoryListFieldNumber = 1;

		private static readonly FieldCodec<ZoneCultivatePlotStoryInfoMsg> _repeated_stageStoryList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<ZoneCultivatePlotStoryInfoMsg>)(ZoneCultivatePlotStoryInfoMsg.Parser));

		private readonly RepeatedField<ZoneCultivatePlotStoryInfoMsg> stageStoryList_ = new RepeatedField<ZoneCultivatePlotStoryInfoMsg>();

		public const int BubbleStoryListFieldNumber = 2;

		private static readonly FieldCodec<ZoneCultivatePlotStoryInfoMsg> _repeated_bubbleStoryList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneCultivatePlotStoryInfoMsg>)(ZoneCultivatePlotStoryInfoMsg.Parser));

		private readonly RepeatedField<ZoneCultivatePlotStoryInfoMsg> bubbleStoryList_ = new RepeatedField<ZoneCultivatePlotStoryInfoMsg>();

		public const int NightInviteStoryListFieldNumber = 3;

		private static readonly FieldCodec<ZoneCultivatePlotStoryInfoMsg> _repeated_nightInviteStoryList_codec = FieldCodec.ForMessage(((uint)(26)), (MessageParser<ZoneCultivatePlotStoryInfoMsg>)(ZoneCultivatePlotStoryInfoMsg.Parser));

		private readonly RepeatedField<ZoneCultivatePlotStoryInfoMsg> nightInviteStoryList_ = new RepeatedField<ZoneCultivatePlotStoryInfoMsg>();

		public const int UnorderInfoListFieldNumber = 4;

		private static readonly FieldCodec<ZoneCultivatePlotStoryInfoMsg> _repeated_unorderInfoList_codec = FieldCodec.ForMessage(((uint)34), (MessageParser<ZoneCultivatePlotStoryInfoMsg>)(ZoneCultivatePlotStoryInfoMsg.Parser));

		private readonly RepeatedField<ZoneCultivatePlotStoryInfoMsg> unorderInfoList_ = new RepeatedField<ZoneCultivatePlotStoryInfoMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateStoryInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-808052565), (1334960931))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateStoryInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivatePlotStoryInfoMsg> StageStoryList => stageStoryList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivatePlotStoryInfoMsg> BubbleStoryList => bubbleStoryList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivatePlotStoryInfoMsg> NightInviteStoryList => nightInviteStoryList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivatePlotStoryInfoMsg> UnorderInfoList => unorderInfoList_;

		[DebuggerNonUserCode]
		public ZoneCultivateStoryInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateStoryInfoMsg(ZoneCultivateStoryInfoMsg other)
			: this()
		{
			stageStoryList_ = ((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(other.stageStoryList_)).Clone();
			bubbleStoryList_ = ((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(other.bubbleStoryList_)).Clone();
			nightInviteStoryList_ = ((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(other.nightInviteStoryList_)).Clone();
			unorderInfoList_ = ((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(other.unorderInfoList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateStoryInfoMsg Clone()
		{
			return new ZoneCultivateStoryInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateStoryInfoMsg)(this)).Equals((ZoneCultivateStoryInfoMsg)(other as ZoneCultivateStoryInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateStoryInfoMsg other)
		{
			int num = ((other != null) ? 5 : 6);
			while (true)
			{
				switch (num)
				{
				case 10:
					num = (((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(stageStoryList_)).Equals((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(other.stageStoryList_)) ? 7 : 11);
					break;
				case 11:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 4:
					num = ((!((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(nightInviteStoryList_)).Equals((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(other.nightInviteStoryList_))) ? 9 : 1);
					break;
				case 1:
					num = ((!((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(unorderInfoList_)).Equals((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(other.unorderInfoList_))) ? 8 : 2);
					break;
				case 0:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 10 : 3);
					break;
				case 7:
					num = (((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(bubbleStoryList_)).Equals((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(other.bubbleStoryList_)) ? 4 : 0);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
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
					num2 ^= stageStoryList_.GetHashCode();
					num2 ^= bubbleStoryList_.GetHashCode();
					num2 ^= nightInviteStoryList_.GetHashCode();
					num2 ^= unorderInfoList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0085;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_0085:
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
					((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(stageStoryList_)).WriteTo(ref output, (FieldCodec<ZoneCultivatePlotStoryInfoMsg>)(_repeated_stageStoryList_codec));
					((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(bubbleStoryList_)).WriteTo(ref output, (FieldCodec<ZoneCultivatePlotStoryInfoMsg>)(_repeated_bubbleStoryList_codec));
					((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(nightInviteStoryList_)).WriteTo(ref output, (FieldCodec<ZoneCultivatePlotStoryInfoMsg>)(_repeated_nightInviteStoryList_codec));
					((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(unorderInfoList_)).WriteTo(ref output, (FieldCodec<ZoneCultivatePlotStoryInfoMsg>)(_repeated_unorderInfoList_codec));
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
					num2 = 0;
					num2 += ((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(stageStoryList_)).CalculateSize((FieldCodec<ZoneCultivatePlotStoryInfoMsg>)(_repeated_stageStoryList_codec));
					num2 += ((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(bubbleStoryList_)).CalculateSize((FieldCodec<ZoneCultivatePlotStoryInfoMsg>)(_repeated_bubbleStoryList_codec));
					num2 += ((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(nightInviteStoryList_)).CalculateSize((FieldCodec<ZoneCultivatePlotStoryInfoMsg>)(_repeated_nightInviteStoryList_codec));
					num2 += ((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(unorderInfoList_)).CalculateSize((FieldCodec<ZoneCultivatePlotStoryInfoMsg>)(_repeated_unorderInfoList_codec));
					if (_unknownFields != null)
					{
						goto IL_00ac;
					}
					break;
				}
				break;
				IL_00ac:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateStoryInfoMsg other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(stageStoryList_)).Add((IEnumerable<ZoneCultivatePlotStoryInfoMsg>)(other.stageStoryList_));
				((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(bubbleStoryList_)).Add((IEnumerable<ZoneCultivatePlotStoryInfoMsg>)(other.bubbleStoryList_));
				((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(nightInviteStoryList_)).Add((IEnumerable<ZoneCultivatePlotStoryInfoMsg>)(other.nightInviteStoryList_));
				((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(unorderInfoList_)).Add((IEnumerable<ZoneCultivatePlotStoryInfoMsg>)(other.unorderInfoList_));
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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 <= (uint)18) ? 3 : 0);
						continue;
					case 10:
						((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(bubbleStoryList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivatePlotStoryInfoMsg>)(_repeated_bubbleStoryList_codec));
						break;
					case 0:
						num = ((num2 == (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 4 : 9);
						continue;
					case 9:
						if (num2 != (uint)34)
						{
							goto IL_0083;
						}
						num = 6;
						continue;
					case 3:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 8 : 7);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(nightInviteStoryList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivatePlotStoryInfoMsg>)(_repeated_nightInviteStoryList_codec));
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 6:
						((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(unorderInfoList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivatePlotStoryInfoMsg>)(_repeated_unorderInfoList_codec));
						break;
					case 8:
						((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(stageStoryList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivatePlotStoryInfoMsg>)(_repeated_stageStoryList_codec));
						break;
					case 7:
						{
							if (num2 != (uint)18)
							{
								goto IL_0083;
							}
							num = 10;
							continue;
						}
						IL_0083:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
