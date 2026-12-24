namespace Vcm.Protocol
{
	public sealed class ZoneCultivateNotifyStoryInfo : IMessage<ZoneCultivateNotifyStoryInfo>, IMessage, IEquatable<ZoneCultivateNotifyStoryInfo>, IDeepCloneable<ZoneCultivateNotifyStoryInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateNotifyStoryInfo> _parser = new MessageParser<ZoneCultivateNotifyStoryInfo>(() => new ZoneCultivateNotifyStoryInfo());

		private UnknownFieldSet _unknownFields;

		public const int HasBubbleChangedFieldNumber = 1;

		private bool hasBubbleChanged_;

		public const int BubbleStoryListFieldNumber = 2;

		private static readonly FieldCodec<ZoneCultivatePlotStoryInfoMsg> _repeated_bubbleStoryList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneCultivatePlotStoryInfoMsg>)(ZoneCultivatePlotStoryInfoMsg.Parser));

		private readonly RepeatedField<ZoneCultivatePlotStoryInfoMsg> bubbleStoryList_ = new RepeatedField<ZoneCultivatePlotStoryInfoMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateNotifyStoryInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[72];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateNotifyStoryInfo.Descriptor;

		[DebuggerNonUserCode]
		public bool HasBubbleChanged
		{
			get
			{
				return hasBubbleChanged_;
			}
			set
			{
				hasBubbleChanged_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivatePlotStoryInfoMsg> BubbleStoryList => bubbleStoryList_;

		[DebuggerNonUserCode]
		public ZoneCultivateNotifyStoryInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNotifyStoryInfo(ZoneCultivateNotifyStoryInfo other)
			: this()
		{
			hasBubbleChanged_ = other.hasBubbleChanged_;
			bubbleStoryList_ = ((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(other.bubbleStoryList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNotifyStoryInfo Clone()
		{
			return new ZoneCultivateNotifyStoryInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateNotifyStoryInfo)(this)).Equals((ZoneCultivateNotifyStoryInfo)(other as ZoneCultivateNotifyStoryInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateNotifyStoryInfo other)
		{
			int num = ((other != null) ? 2 : 6);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other == this) ? 4 : 7);
					break;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(bubbleStoryList_)).Equals((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(other.bubbleStoryList_))) ? 0 : 3);
					break;
				case 4:
					return (byte)(1) != 0;
				case 7:
					num = ((((ZoneCultivateNotifyStoryInfo)(this)).HasBubbleChanged != ((ZoneCultivateNotifyStoryInfo)(other)).HasBubbleChanged) ? 5 : 1);
					break;
				case 3:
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
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateNotifyStoryInfo)(this)).HasBubbleChanged.GetHashCode()));
					goto IL_00a9;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (((ZoneCultivateNotifyStoryInfo)(this)).HasBubbleChanged)
					{
						num = 3;
						continue;
					}
					goto IL_00a9;
				case 2:
					{
						num2 ^= bubbleStoryList_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_00a9:
					num = 2;
					continue;
				}
				break;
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
						goto __obf_state_718_default;
			__obf_state_718_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_718_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneCultivateNotifyStoryInfo)(this)).HasBubbleChanged ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00a0;
			__obf_state_718_default:
				if (((ZoneCultivateNotifyStoryInfo)(this)).HasBubbleChanged)
				{
					goto __obf_state_718_3;
				}
				goto IL_00a0;
			__obf_state_718_2:
				{
					((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(bubbleStoryList_)).WriteTo(ref output, (FieldCodec<ZoneCultivatePlotStoryInfoMsg>)(_repeated_bubbleStoryList_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_718_1;
					}
					return;
				}
			IL_00a0:
				goto __obf_state_718_2;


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
					num2 += ((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(bubbleStoryList_)).CalculateSize((FieldCodec<ZoneCultivatePlotStoryInfoMsg>)(_repeated_bubbleStoryList_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((ZoneCultivateNotifyStoryInfo)(this)).HasBubbleChanged)
					{
						num = 3;
						continue;
					}
					goto IL_0089;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (2));
						goto IL_0089;
					}
					IL_0089:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateNotifyStoryInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_719_default;
			__obf_state_719_default:
				if (((ZoneCultivateNotifyStoryInfo)(other)).HasBubbleChanged)
				{
					goto __obf_state_719_2;
				}
				goto IL_0031;
			__obf_state_719_2:
				((ZoneCultivateNotifyStoryInfo)(this)).HasBubbleChanged = ((((ZoneCultivateNotifyStoryInfo)(other)).HasBubbleChanged ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0031;
			__obf_state_719_0:
				{
					((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(bubbleStoryList_)).Add((IEnumerable<ZoneCultivatePlotStoryInfoMsg>)(other.bubbleStoryList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0031:
				goto __obf_state_719_0;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 3:
						num = ((num2 == (uint)18) ? 1 : 2);
						continue;
					default:
						num = ((num2 != (uint)8) ? 3 : 5);
						continue;
					case 1:
						((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(bubbleStoryList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivatePlotStoryInfoMsg>)(_repeated_bubbleStoryList_codec));
						break;
					case 5:
						((ZoneCultivateNotifyStoryInfo)(this)).HasBubbleChanged = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
