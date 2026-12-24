namespace Vcm.Protocol
{
	public sealed class ZoneArenaGetRoundRewardResp : IMessage<ZoneArenaGetRoundRewardResp>, IMessage, IEquatable<ZoneArenaGetRoundRewardResp>, IDeepCloneable<ZoneArenaGetRoundRewardResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneArenaGetRoundRewardResp> _parser = new MessageParser<ZoneArenaGetRoundRewardResp>(() => new ZoneArenaGetRoundRewardResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int RoundRewardListFieldNumber = 2;

		private static readonly FieldCodec<ZoneArenaRoundRewardInfo> _repeated_roundRewardList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneArenaRoundRewardInfo>)(ZoneArenaRoundRewardInfo.Parser));

		private readonly RepeatedField<ZoneArenaRoundRewardInfo> roundRewardList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaGetRoundRewardResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[32];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaGetRoundRewardResp.Descriptor;

		[DebuggerNonUserCode]
		public RetInfo RetInfo
		{
			get
			{
				return retInfo_;
			}
			set
			{
				retInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneArenaRoundRewardInfo> RoundRewardList => roundRewardList_;

		[DebuggerNonUserCode]
		public ZoneArenaGetRoundRewardResp()
		{
			roundRewardList_ = new RepeatedField<ZoneArenaRoundRewardInfo>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneArenaGetRoundRewardResp(ZoneArenaGetRoundRewardResp other)
		{
			int num = 2;
			ZoneArenaGetRoundRewardResp zoneArenaGetRoundRewardResp3 = default;
			ZoneArenaGetRoundRewardResp zoneArenaGetRoundRewardResp = default;
			object obj = default;
			while (true)
			{
				ZoneArenaGetRoundRewardResp zoneArenaGetRoundRewardResp2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneArenaGetRoundRewardResp2 = zoneArenaGetRoundRewardResp3;
					obj2 = null;
					goto IL_0060;
				case 1:
					zoneArenaGetRoundRewardResp2 = zoneArenaGetRoundRewardResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					{
						zoneArenaGetRoundRewardResp.retInfo_ = (RetInfo)obj;
						roundRewardList_ = ((RepeatedField<ZoneArenaRoundRewardInfo>)(other.roundRewardList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneArenaGetRoundRewardResp = zoneArenaGetRoundRewardResp2;
					num = 3;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneArenaGetRoundRewardResp3 = this;
					num = 0;
				}
				else
				{
					zoneArenaGetRoundRewardResp3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaGetRoundRewardResp Clone()
		{
			return new ZoneArenaGetRoundRewardResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaGetRoundRewardResp)(this)).Equals((ZoneArenaGetRoundRewardResp)(other as ZoneArenaGetRoundRewardResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaGetRoundRewardResp other)
		{
			int num = ((other != null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 7:
					num = ((other == this) ? 0 : 1);
					break;
				case 3:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!object.Equals(((ZoneArenaGetRoundRewardResp)(this)).RetInfo, ((ZoneArenaGetRoundRewardResp)(other)).RetInfo)) ? 6 : 2);
					break;
				case 2:
					num = (((RepeatedField<ZoneArenaRoundRewardInfo>)(roundRewardList_)).Equals((RepeatedField<ZoneArenaRoundRewardInfo>)(other.roundRewardList_)) ? 4 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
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
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneArenaGetRoundRewardResp)(this)).RetInfo.GetHashCode()));
					goto IL_007c;
				case 3:
					num2 ^= roundRewardList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					{
						num2 = 1;
						if (retInfo_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_007c;
					}
					IL_007c:
					num = 3;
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
						goto __obf_state_450_default;
			__obf_state_450_3:
				((RepeatedField<ZoneArenaRoundRewardInfo>)(roundRewardList_)).WriteTo(ref output, (FieldCodec<ZoneArenaRoundRewardInfo>)(_repeated_roundRewardList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_450_0;
				}
				return;
			__obf_state_450_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaGetRoundRewardResp)(this)).RetInfo));
				goto IL_0059;
			__obf_state_450_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_450_default:
				{
					if (retInfo_ != null)
					{
						goto __obf_state_450_2;
					}
					goto IL_0059;
				}
			IL_0059:
				goto __obf_state_450_3;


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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_004d;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaGetRoundRewardResp)(this)).RetInfo));
					goto IL_004d;
				case 3:
					{
						num2 += ((RepeatedField<ZoneArenaRoundRewardInfo>)(roundRewardList_)).CalculateSize((FieldCodec<ZoneArenaRoundRewardInfo>)(_repeated_roundRewardList_codec));
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_004d:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaGetRoundRewardResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_451_default;
			__obf_state_451_2:
				((RetInfo)(((ZoneArenaGetRoundRewardResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneArenaGetRoundRewardResp)(other)).RetInfo));
				goto IL_002c;
			__obf_state_451_4:
				((ZoneArenaGetRoundRewardResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0045;
			__obf_state_451_3:
				if (retInfo_ == null)
				{
					goto __obf_state_451_4;
				}
				goto IL_0045;
			__obf_state_451_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_451_3;
				}
				goto IL_002c;
			__obf_state_451_0:
				{
					((RepeatedField<ZoneArenaRoundRewardInfo>)(roundRewardList_)).Add((IEnumerable<ZoneArenaRoundRewardInfo>)(other.roundRewardList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002c:
				goto __obf_state_451_0;
			IL_0045:
				goto __obf_state_451_2;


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
					case 1:
						num = ((num2 == (uint)18) ? 4 : 6);
						continue;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaGetRoundRewardResp)(this)).RetInfo));
						break;
					case 3:
						((ZoneArenaGetRoundRewardResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00a5;
					case 4:
						((RepeatedField<ZoneArenaRoundRewardInfo>)(roundRewardList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneArenaRoundRewardInfo>)(_repeated_roundRewardList_codec));
						break;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if (retInfo_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_00a5;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 5 : 1);
						continue;
					case 2:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 7;
								continue;
							}
							return;
						}
						IL_00a5:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
