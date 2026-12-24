namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCharacterScheduleHistoryInfo : IMessage<ZoneCultivateCharacterScheduleHistoryInfo>, IMessage, IEquatable<ZoneCultivateCharacterScheduleHistoryInfo>, IDeepCloneable<ZoneCultivateCharacterScheduleHistoryInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCharacterScheduleHistoryInfo> _parser = new MessageParser<ZoneCultivateCharacterScheduleHistoryInfo>(() => new ZoneCultivateCharacterScheduleHistoryInfo());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		public const int StoryCharacterIdFieldNumber = 2;

		private int storyCharacterId_;

		public const int IsLiveHostFieldNumber = 3;

		private int isLiveHost_;

		public const int ArrangeHistoryListFieldNumber = 11;

		private static readonly FieldCodec<ZoneCultivateCharacterArrangeHistoryInfo> _repeated_arrangeHistoryList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<ZoneCultivateCharacterArrangeHistoryInfo>)(ZoneCultivateCharacterArrangeHistoryInfo.Parser));

		private readonly RepeatedField<ZoneCultivateCharacterArrangeHistoryInfo> arrangeHistoryList_ = new RepeatedField<ZoneCultivateCharacterArrangeHistoryInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCharacterScheduleHistoryInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[23];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCharacterScheduleHistoryInfo.Descriptor;

		[DebuggerNonUserCode]
		public int IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StoryCharacterId
		{
			get
			{
				return storyCharacterId_;
			}
			set
			{
				storyCharacterId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsLiveHost
		{
			get
			{
				return isLiveHost_;
			}
			set
			{
				isLiveHost_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateCharacterArrangeHistoryInfo> ArrangeHistoryList => arrangeHistoryList_;

		[DebuggerNonUserCode]
		public ZoneCultivateCharacterScheduleHistoryInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCharacterScheduleHistoryInfo(ZoneCultivateCharacterScheduleHistoryInfo other)
			: this()
		{
			ipId_ = other.ipId_;
			storyCharacterId_ = other.storyCharacterId_;
			isLiveHost_ = other.isLiveHost_;
			arrangeHistoryList_ = ((RepeatedField<ZoneCultivateCharacterArrangeHistoryInfo>)(other.arrangeHistoryList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCharacterScheduleHistoryInfo Clone()
		{
			return new ZoneCultivateCharacterScheduleHistoryInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCharacterScheduleHistoryInfo)(this)).Equals((ZoneCultivateCharacterScheduleHistoryInfo)(other as ZoneCultivateCharacterScheduleHistoryInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCharacterScheduleHistoryInfo other)
		{
			int num = ((other != null) ? 11 : 7);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((ZoneCultivateCharacterScheduleHistoryInfo)(this)).IpId == ((ZoneCultivateCharacterScheduleHistoryInfo)(other)).IpId) ? 4 : 1);
					break;
				case 9:
					num = ((!((RepeatedField<ZoneCultivateCharacterArrangeHistoryInfo>)(arrangeHistoryList_)).Equals((RepeatedField<ZoneCultivateCharacterArrangeHistoryInfo>)(other.arrangeHistoryList_))) ? 8 : 2);
					break;
				case 11:
					num = ((other != this) ? 3 : 10);
					break;
				case 5:
					num = ((((ZoneCultivateCharacterScheduleHistoryInfo)(this)).IsLiveHost != ((ZoneCultivateCharacterScheduleHistoryInfo)(other)).IsLiveHost) ? 6 : 9);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((ZoneCultivateCharacterScheduleHistoryInfo)(this)).StoryCharacterId != ((ZoneCultivateCharacterScheduleHistoryInfo)(other)).StoryCharacterId) ? 0 : 5);
					break;
				case 10:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateCharacterScheduleHistoryInfo)(this)).IpId.GetHashCode()));
					goto IL_0132;
				case 2:
					if (((ZoneCultivateCharacterScheduleHistoryInfo)(this)).IsLiveHost != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0065;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					if (((ZoneCultivateCharacterScheduleHistoryInfo)(this)).StoryCharacterId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_008a;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateCharacterScheduleHistoryInfo)(this)).IsLiveHost.GetHashCode()));
					goto IL_0065;
				case 3:
					num2 = ExprUtility.Xor((num2), (arrangeHistoryList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 4:
					num2 ^= ((ZoneCultivateCharacterScheduleHistoryInfo)(this)).StoryCharacterId.GetHashCode();
					goto IL_008a;
				default:
					{
						num2 = 1;
						if (((ZoneCultivateCharacterScheduleHistoryInfo)(this)).IpId != 0)
						{
							num = 7;
							continue;
						}
						goto IL_0132;
					}
					IL_0132:
					num = 1;
					continue;
					IL_0065:
					num = 3;
					continue;
					IL_008a:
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
						goto __obf_state_647_default;
			__obf_state_647_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_647_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterScheduleHistoryInfo)(this)).IpId));
				goto IL_00f2;
			__obf_state_647_0:
				if (((ZoneCultivateCharacterScheduleHistoryInfo)(this)).StoryCharacterId != 0)
				{
					goto __obf_state_647_1;
				}
				goto IL_0113;
			__obf_state_647_3:
				((RepeatedField<ZoneCultivateCharacterArrangeHistoryInfo>)(arrangeHistoryList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateCharacterArrangeHistoryInfo>)(_repeated_arrangeHistoryList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_647_4;
				}
				return;
			__obf_state_647_default:
				if (((ZoneCultivateCharacterScheduleHistoryInfo)(this)).IpId != 0)
				{
					goto __obf_state_647_7;
				}
				goto IL_00f2;
			__obf_state_647_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterScheduleHistoryInfo)(this)).IsLiveHost));
				goto IL_0108;
			__obf_state_647_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterScheduleHistoryInfo)(this)).StoryCharacterId));
				goto IL_0113;
			__obf_state_647_6:
				{
					if (((ZoneCultivateCharacterScheduleHistoryInfo)(this)).IsLiveHost != 0)
					{
						goto __obf_state_647_2;
					}
					goto IL_0108;
				}
			IL_0113:
				goto __obf_state_647_6;
			IL_0108:
				goto __obf_state_647_3;
			IL_00f2:
				goto __obf_state_647_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneCultivateCharacterArrangeHistoryInfo>)(arrangeHistoryList_)).CalculateSize((FieldCodec<ZoneCultivateCharacterArrangeHistoryInfo>)(_repeated_arrangeHistoryList_codec))));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					if (((ZoneCultivateCharacterScheduleHistoryInfo)(this)).StoryCharacterId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_007c;
				case 4:
					if (((ZoneCultivateCharacterScheduleHistoryInfo)(this)).IsLiveHost != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0173;
				case 7:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterScheduleHistoryInfo)(this)).IsLiveHost))));
					goto IL_0173;
				default:
					num2 = 0;
					if (((ZoneCultivateCharacterScheduleHistoryInfo)(this)).IpId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0074;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterScheduleHistoryInfo)(this)).StoryCharacterId));
					goto IL_007c;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterScheduleHistoryInfo)(this)).IpId))));
					goto IL_0074;
				case 2:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0074:
					num = 0;
					continue;
					IL_007c:
					num = 4;
					continue;
					IL_0173:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCharacterScheduleHistoryInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_648_default;
			__obf_state_648_4:
				if (((ZoneCultivateCharacterScheduleHistoryInfo)(other)).StoryCharacterId != 0)
				{
					goto __obf_state_648_5;
				}
				goto IL_003a;
			__obf_state_648_1:
				((ZoneCultivateCharacterScheduleHistoryInfo)(this)).IpId = (((ZoneCultivateCharacterScheduleHistoryInfo)(other)).IpId);
				goto IL_00e5;
			__obf_state_648_5:
				((ZoneCultivateCharacterScheduleHistoryInfo)(this)).StoryCharacterId = (((ZoneCultivateCharacterScheduleHistoryInfo)(other)).StoryCharacterId);
				goto IL_003a;
			__obf_state_648_0:
				if (((ZoneCultivateCharacterScheduleHistoryInfo)(other)).IsLiveHost != 0)
				{
					goto __obf_state_648_6;
				}
				goto IL_0079;
			__obf_state_648_6:
				((ZoneCultivateCharacterScheduleHistoryInfo)(this)).IsLiveHost = (((ZoneCultivateCharacterScheduleHistoryInfo)(other)).IsLiveHost);
				goto IL_0079;
			__obf_state_648_default:
				if (((ZoneCultivateCharacterScheduleHistoryInfo)(other)).IpId != 0)
				{
					goto __obf_state_648_1;
				}
				goto IL_00e5;
			__obf_state_648_2:
				{
					((RepeatedField<ZoneCultivateCharacterArrangeHistoryInfo>)(arrangeHistoryList_)).Add((IEnumerable<ZoneCultivateCharacterArrangeHistoryInfo>)(other.arrangeHistoryList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003a:
				goto __obf_state_648_0;
			IL_0079:
				goto __obf_state_648_2;
			IL_00e5:
				goto __obf_state_648_4;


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
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 10:
						if (num2 != (uint)16)
						{
							goto IL_019a;
						}
						num = 1;
						continue;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 9;
						continue;
					case 0:
						if (num2 != (uint)90)
						{
							goto IL_019a;
						}
						num = 2;
						continue;
					case 2:
						((RepeatedField<ZoneCultivateCharacterArrangeHistoryInfo>)(arrangeHistoryList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateCharacterArrangeHistoryInfo>)(_repeated_arrangeHistoryList_codec));
						break;
					case 8:
						((ZoneCultivateCharacterScheduleHistoryInfo)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 0 : 7);
						continue;
					case 1:
						((ZoneCultivateCharacterScheduleHistoryInfo)(this)).StoryCharacterId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((ZoneCultivateCharacterScheduleHistoryInfo)(this)).IsLiveHost = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 == (uint)8) ? 8 : 10);
						continue;
					default:
						{
							num = ((num2 <= (uint)16) ? 5 : 4);
							continue;
						}
						IL_019a:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
