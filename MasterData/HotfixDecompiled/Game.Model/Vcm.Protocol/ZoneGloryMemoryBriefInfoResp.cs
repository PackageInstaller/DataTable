namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemoryBriefInfoResp : IMessage<ZoneGloryMemoryBriefInfoResp>, IMessage, IEquatable<ZoneGloryMemoryBriefInfoResp>, IDeepCloneable<ZoneGloryMemoryBriefInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneGloryMemoryBriefInfoResp> _parser = new MessageParser<ZoneGloryMemoryBriefInfoResp>(() => new ZoneGloryMemoryBriefInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int TeamInfoListFieldNumber = 2;

		private static readonly FieldCodec<ZoneGloryMemoryTeamBriefMsg> _repeated_teamInfoList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneGloryMemoryTeamBriefMsg>)(ZoneGloryMemoryTeamBriefMsg.Parser));

		private readonly RepeatedField<ZoneGloryMemoryTeamBriefMsg> teamInfoList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemoryBriefInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemoryBriefInfoResp.Descriptor;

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
		public RepeatedField<ZoneGloryMemoryTeamBriefMsg> TeamInfoList => teamInfoList_;

		[DebuggerNonUserCode]
		public ZoneGloryMemoryBriefInfoResp()
		{
			teamInfoList_ = new RepeatedField<ZoneGloryMemoryTeamBriefMsg>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryBriefInfoResp(ZoneGloryMemoryBriefInfoResp other)
		{
			int num = 0;
			ZoneGloryMemoryBriefInfoResp zoneGloryMemoryBriefInfoResp3 = default;
			ZoneGloryMemoryBriefInfoResp zoneGloryMemoryBriefInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneGloryMemoryBriefInfoResp zoneGloryMemoryBriefInfoResp2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneGloryMemoryBriefInfoResp2 = zoneGloryMemoryBriefInfoResp3;
					obj2 = null;
					goto IL_0060;
				case 3:
					zoneGloryMemoryBriefInfoResp2 = zoneGloryMemoryBriefInfoResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 2:
					{
						zoneGloryMemoryBriefInfoResp.retInfo_ = (RetInfo)obj;
						teamInfoList_ = ((RepeatedField<ZoneGloryMemoryTeamBriefMsg>)(other.teamInfoList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneGloryMemoryBriefInfoResp = zoneGloryMemoryBriefInfoResp2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneGloryMemoryBriefInfoResp3 = this;
					num = 1;
				}
				else
				{
					zoneGloryMemoryBriefInfoResp3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryBriefInfoResp Clone()
		{
			return new ZoneGloryMemoryBriefInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemoryBriefInfoResp)(this)).Equals((ZoneGloryMemoryBriefInfoResp)(other as ZoneGloryMemoryBriefInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemoryBriefInfoResp other)
		{
			int num = ((other == null) ? 2 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = (((RepeatedField<ZoneGloryMemoryTeamBriefMsg>)(teamInfoList_)).Equals((RepeatedField<ZoneGloryMemoryTeamBriefMsg>)(other.teamInfoList_)) ? 3 : 6);
					break;
				case 7:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					num = (object.Equals(((ZoneGloryMemoryBriefInfoResp)(this)).RetInfo, ((ZoneGloryMemoryBriefInfoResp)(other)).RetInfo) ? 0 : 1);
					break;
				case 5:
					num = ((other == this) ? 7 : 4);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Xor((num2), (teamInfoList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0047;
				case 0:
					num2 ^= ((ZoneGloryMemoryBriefInfoResp)(this)).RetInfo.GetHashCode();
					goto IL_0047;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0047:
					num = 1;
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
						goto __obf_state_900_default;
			__obf_state_900_1:
				((RepeatedField<ZoneGloryMemoryTeamBriefMsg>)(teamInfoList_)).WriteTo(ref output, (FieldCodec<ZoneGloryMemoryTeamBriefMsg>)(_repeated_teamInfoList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_900_2;
				}
				return;
			__obf_state_900_default:
				if (retInfo_ != null)
				{
					goto __obf_state_900_0;
				}
				goto IL_0097;
			__obf_state_900_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneGloryMemoryBriefInfoResp)(this)).RetInfo));
				goto IL_0097;
			__obf_state_900_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0097:
				goto __obf_state_900_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					num2 += ((RepeatedField<ZoneGloryMemoryTeamBriefMsg>)(teamInfoList_)).CalculateSize((FieldCodec<ZoneGloryMemoryTeamBriefMsg>)(_repeated_teamInfoList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0071;
				case 2:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneGloryMemoryBriefInfoResp)(this)).RetInfo))));
						goto IL_0071;
					}
					IL_0071:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemoryBriefInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_901_default;
			__obf_state_901_1:
				((ZoneGloryMemoryBriefInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0027;
			__obf_state_901_4:
				if (retInfo_ == null)
				{
					goto __obf_state_901_1;
				}
				goto IL_0027;
			__obf_state_901_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_901_4;
				}
				goto IL_0053;
			__obf_state_901_0:
				((RetInfo)(((ZoneGloryMemoryBriefInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneGloryMemoryBriefInfoResp)(other)).RetInfo));
				goto IL_0053;
			__obf_state_901_2:
				{
					((RepeatedField<ZoneGloryMemoryTeamBriefMsg>)(teamInfoList_)).Add((IEnumerable<ZoneGloryMemoryTeamBriefMsg>)(other.teamInfoList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0053:
				goto __obf_state_901_2;
			IL_0027:
				goto __obf_state_901_0;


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
						((RepeatedField<ZoneGloryMemoryTeamBriefMsg>)(teamInfoList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneGloryMemoryTeamBriefMsg>)(_repeated_teamInfoList_codec));
						break;
					case 5:
						num = ((num2 != (uint)18) ? 7 : 3);
						continue;
					case 0:
						if (retInfo_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_0069;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneGloryMemoryBriefInfoResp)(this)).RetInfo));
						break;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						((ZoneGloryMemoryBriefInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0069;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					default:
						{
							num = ((num2 != (uint)(10)) ? 5 : 0);
							continue;
						}
						IL_0069:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
