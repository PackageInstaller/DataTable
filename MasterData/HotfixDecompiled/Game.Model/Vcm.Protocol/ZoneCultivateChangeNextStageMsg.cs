namespace Vcm.Protocol
{
	public sealed class ZoneCultivateChangeNextStageMsg : IMessage<ZoneCultivateChangeNextStageMsg>, IMessage, IEquatable<ZoneCultivateChangeNextStageMsg>, IDeepCloneable<ZoneCultivateChangeNextStageMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateChangeNextStageMsg> _parser = new MessageParser<ZoneCultivateChangeNextStageMsg>(() => new ZoneCultivateChangeNextStageMsg());

		private UnknownFieldSet _unknownFields;

		public const int BattleGiveUpFieldNumber = 1;

		private int battleGiveUp_;

		public const int NightArrangeBattleInstanceIdFieldNumber = 2;

		private int nightArrangeBattleInstanceId_;

		public const int NightArrangeHealthIpidFieldNumber = 3;

		private int nightArrangeHealthIpid_;

		public const int NightMeetingFlagFieldNumber = 4;

		private int nightMeetingFlag_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateChangeNextStageMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-1719841873), (-1719841917))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateChangeNextStageMsg.Descriptor;

		[DebuggerNonUserCode]
		public int BattleGiveUp
		{
			get
			{
				return battleGiveUp_;
			}
			set
			{
				battleGiveUp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NightArrangeBattleInstanceId
		{
			get
			{
				return nightArrangeBattleInstanceId_;
			}
			set
			{
				nightArrangeBattleInstanceId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NightArrangeHealthIpid
		{
			get
			{
				return nightArrangeHealthIpid_;
			}
			set
			{
				nightArrangeHealthIpid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NightMeetingFlag
		{
			get
			{
				return nightMeetingFlag_;
			}
			set
			{
				nightMeetingFlag_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateChangeNextStageMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateChangeNextStageMsg(ZoneCultivateChangeNextStageMsg other)
			: this()
		{
			battleGiveUp_ = other.battleGiveUp_;
			nightArrangeBattleInstanceId_ = other.nightArrangeBattleInstanceId_;
			nightArrangeHealthIpid_ = other.nightArrangeHealthIpid_;
			nightMeetingFlag_ = other.nightMeetingFlag_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateChangeNextStageMsg Clone()
		{
			return new ZoneCultivateChangeNextStageMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateChangeNextStageMsg)(this)).Equals((ZoneCultivateChangeNextStageMsg)(other as ZoneCultivateChangeNextStageMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateChangeNextStageMsg other)
		{
			int num = ((other == null) ? 10 : 5);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other == this) ? 4 : 7);
					break;
				case 8:
					num = ((((ZoneCultivateChangeNextStageMsg)(this)).NightArrangeBattleInstanceId != ((ZoneCultivateChangeNextStageMsg)(other)).NightArrangeBattleInstanceId) ? 9 : 0);
					break;
				case 0:
					num = ((((ZoneCultivateChangeNextStageMsg)(this)).NightArrangeHealthIpid == ((ZoneCultivateChangeNextStageMsg)(other)).NightArrangeHealthIpid) ? 1 : 6);
					break;
				case 7:
					num = ((((ZoneCultivateChangeNextStageMsg)(this)).BattleGiveUp == ((ZoneCultivateChangeNextStageMsg)(other)).BattleGiveUp) ? 8 : 2);
					break;
				case 9:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((((ZoneCultivateChangeNextStageMsg)(this)).NightMeetingFlag != ((ZoneCultivateChangeNextStageMsg)(other)).NightMeetingFlag) ? 11 : 3);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 ^= ((ZoneCultivateChangeNextStageMsg)(this)).NightArrangeHealthIpid.GetHashCode();
					goto IL_008c;
				case 7:
					num2 ^= ((ZoneCultivateChangeNextStageMsg)(this)).NightArrangeBattleInstanceId.GetHashCode();
					goto IL_0159;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 6:
					if (((ZoneCultivateChangeNextStageMsg)(this)).NightArrangeBattleInstanceId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0159;
				case 8:
					num2 ^= ((ZoneCultivateChangeNextStageMsg)(this)).NightMeetingFlag.GetHashCode();
					goto IL_00c8;
				case 5:
					if (((ZoneCultivateChangeNextStageMsg)(this)).NightMeetingFlag != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00c8;
				case 0:
					if (((ZoneCultivateChangeNextStageMsg)(this)).NightArrangeHealthIpid != 0)
					{
						num = 3;
						continue;
					}
					goto IL_008c;
				case 9:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateChangeNextStageMsg)(this)).BattleGiveUp.GetHashCode()));
					goto IL_00f6;
				default:
					{
						num2 = 1;
						if (((ZoneCultivateChangeNextStageMsg)(this)).BattleGiveUp != 0)
						{
							num = 9;
							continue;
						}
						goto IL_00f6;
					}
					IL_0159:
					num = 0;
					continue;
					IL_00f6:
					num = 6;
					continue;
					IL_008c:
					num = 5;
					continue;
					IL_00c8:
					num = 4;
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
						goto __obf_state_680_default;
			__obf_state_680_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateChangeNextStageMsg)(this)).NightArrangeHealthIpid));
				goto IL_0099;
			__obf_state_680_3:
				if (_unknownFields != null)
				{
					goto __obf_state_680_1;
				}
				return;
			__obf_state_680_5:
				if (((ZoneCultivateChangeNextStageMsg)(this)).NightArrangeHealthIpid != 0)
				{
					goto __obf_state_680_8;
				}
				goto IL_0099;
			__obf_state_680_4:
				if (((ZoneCultivateChangeNextStageMsg)(this)).NightMeetingFlag != 0)
				{
					goto __obf_state_680_2;
				}
				goto IL_018f;
			__obf_state_680_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_680_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateChangeNextStageMsg)(this)).NightArrangeBattleInstanceId));
				goto IL_01a5;
			__obf_state_680_default:
				if (((ZoneCultivateChangeNextStageMsg)(this)).BattleGiveUp != 0)
				{
					goto __obf_state_680_9;
				}
				goto IL_0110;
			__obf_state_680_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateChangeNextStageMsg)(this)).NightMeetingFlag));
				goto IL_018f;
			__obf_state_680_6:
				if (((ZoneCultivateChangeNextStageMsg)(this)).NightArrangeBattleInstanceId != 0)
				{
					goto __obf_state_680_7;
				}
				goto IL_01a5;
			__obf_state_680_9:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateChangeNextStageMsg)(this)).BattleGiveUp));
					goto IL_0110;
				}
			IL_0110:
				goto __obf_state_680_6;
			IL_01a5:
				goto __obf_state_680_5;
			IL_0099:
				goto __obf_state_680_4;
			IL_018f:
				goto __obf_state_680_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateChangeNextStageMsg)(this)).BattleGiveUp));
					goto IL_0191;
				case 7:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					if (((ZoneCultivateChangeNextStageMsg)(this)).NightArrangeBattleInstanceId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0140;
				case 2:
					if (((ZoneCultivateChangeNextStageMsg)(this)).NightMeetingFlag != 0)
					{
						num = 8;
						continue;
					}
					goto IL_019c;
				case 5:
					if (((ZoneCultivateChangeNextStageMsg)(this)).NightArrangeHealthIpid != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0072;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((ZoneCultivateChangeNextStageMsg)(this)).BattleGiveUp != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0191;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateChangeNextStageMsg)(this)).NightMeetingFlag))))));
					goto IL_019c;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateChangeNextStageMsg)(this)).NightArrangeHealthIpid))))));
					goto IL_0072;
				case 6:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateChangeNextStageMsg)(this)).NightArrangeBattleInstanceId));
						goto IL_0140;
					}
					IL_0140:
					num = 5;
					continue;
					IL_0072:
					num = 2;
					continue;
					IL_0191:
					num = 3;
					continue;
					IL_019c:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateChangeNextStageMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_681_default;
			__obf_state_681_1:
				((ZoneCultivateChangeNextStageMsg)(this)).NightArrangeBattleInstanceId = (((ZoneCultivateChangeNextStageMsg)(other)).NightArrangeBattleInstanceId);
				goto IL_00d7;
			__obf_state_681_4:
				if (((ZoneCultivateChangeNextStageMsg)(other)).NightArrangeHealthIpid != 0)
				{
					goto __obf_state_681_8;
				}
				goto IL_0105;
			__obf_state_681_5:
				if (((ZoneCultivateChangeNextStageMsg)(other)).NightArrangeBattleInstanceId != 0)
				{
					goto __obf_state_681_1;
				}
				goto IL_00d7;
			__obf_state_681_default:
				if (((ZoneCultivateChangeNextStageMsg)(other)).BattleGiveUp != 0)
				{
					goto __obf_state_681_3;
				}
				goto IL_0037;
			__obf_state_681_8:
				((ZoneCultivateChangeNextStageMsg)(this)).NightArrangeHealthIpid = (((ZoneCultivateChangeNextStageMsg)(other)).NightArrangeHealthIpid);
				goto IL_0105;
			__obf_state_681_6:
				if (((ZoneCultivateChangeNextStageMsg)(other)).NightMeetingFlag != 0)
				{
					goto __obf_state_681_0;
				}
				goto IL_012b;
			__obf_state_681_0:
				((ZoneCultivateChangeNextStageMsg)(this)).NightMeetingFlag = (((ZoneCultivateChangeNextStageMsg)(other)).NightMeetingFlag);
				goto IL_012b;
			__obf_state_681_3:
				((ZoneCultivateChangeNextStageMsg)(this)).BattleGiveUp = (((ZoneCultivateChangeNextStageMsg)(other)).BattleGiveUp);
				goto IL_0037;
			__obf_state_681_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00d7:
				goto __obf_state_681_4;
			IL_012b:
				goto __obf_state_681_2;
			IL_0105:
				goto __obf_state_681_6;
			IL_0037:
				goto __obf_state_681_5;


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
				int num = 9;
				while (true)
				{
					switch (num)
					{
					case 4:
						((ZoneCultivateChangeNextStageMsg)(this)).NightArrangeBattleInstanceId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						((ZoneCultivateChangeNextStageMsg)(this)).NightMeetingFlag = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((ZoneCultivateChangeNextStageMsg)(this)).BattleGiveUp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						if (num2 == (uint)32)
						{
							num = 8;
							continue;
						}
						goto IL_0062;
					case 7:
						if (num2 != (uint)16)
						{
							goto IL_0062;
						}
						num = 4;
						continue;
					case 0:
						((ZoneCultivateChangeNextStageMsg)(this)).NightArrangeHealthIpid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)16) ? 6 : 2);
						continue;
					case 2:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 10 : 0);
						continue;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 6:
						{
							num = ((num2 == (uint)8) ? 5 : 7);
							continue;
						}
						IL_0062:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
