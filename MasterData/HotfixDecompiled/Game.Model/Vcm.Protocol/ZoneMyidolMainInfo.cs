namespace Vcm.Protocol
{
	public sealed class ZoneMyidolMainInfo : IMessage<ZoneMyidolMainInfo>, IMessage, IEquatable<ZoneMyidolMainInfo>, IDeepCloneable<ZoneMyidolMainInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneMyidolMainInfo> _parser = new MessageParser<ZoneMyidolMainInfo>(() => new ZoneMyidolMainInfo());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		public const int PlayerInfoFieldNumber = 2;

		private ZoneMyidolPlayerInfo playerInfo_;

		public const int StreamerInfoFieldNumber = 3;

		private ZoneMyidolStreamerInfo streamerInfo_;

		public const int CanFollowListFieldNumber = 4;

		private static readonly FieldCodec<int> _repeated_canFollowList_codec = FieldCodec.ForInt32(((uint)34));

		private readonly RepeatedField<int> canFollowList_;

		public const int StreamerGetCdSecFieldNumber = 20;

		private int streamerGetCdSec_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMyidolMainInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMyidolReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMyidolMainInfo.Descriptor;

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
		public ZoneMyidolPlayerInfo PlayerInfo
		{
			get
			{
				return playerInfo_;
			}
			set
			{
				playerInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneMyidolStreamerInfo StreamerInfo
		{
			get
			{
				return streamerInfo_;
			}
			set
			{
				streamerInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> CanFollowList => canFollowList_;

		[DebuggerNonUserCode]
		public int StreamerGetCdSec
		{
			get
			{
				return streamerGetCdSec_;
			}
			set
			{
				streamerGetCdSec_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneMyidolMainInfo()
		{
			canFollowList_ = new RepeatedField<int>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneMyidolMainInfo(ZoneMyidolMainInfo other)
		{
			int num = 2;
			ZoneMyidolMainInfo zoneMyidolMainInfo5 = default;
			ZoneMyidolMainInfo zoneMyidolMainInfo3 = default;
			ZoneMyidolMainInfo zoneMyidolMainInfo6 = default;
			object obj4 = default;
			ZoneMyidolMainInfo zoneMyidolMainInfo = default;
			object obj = default;
			while (true)
			{
				ZoneMyidolMainInfo zoneMyidolMainInfo4;
				object obj3;
				ZoneMyidolMainInfo zoneMyidolMainInfo2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneMyidolMainInfo4 = zoneMyidolMainInfo5;
					obj3 = ((ZoneMyidolPlayerInfo)(other.playerInfo_)).Clone();
					goto IL_00a9;
				case 5:
					zoneMyidolMainInfo2 = zoneMyidolMainInfo3;
					obj2 = ((ZoneMyidolStreamerInfo)(other.streamerInfo_)).Clone();
					goto IL_00d0;
				case 3:
					zoneMyidolMainInfo6.playerInfo_ = (ZoneMyidolPlayerInfo)obj4;
					if (other.streamerInfo_ == null)
					{
						zoneMyidolMainInfo3 = this;
						num = 4;
					}
					else
					{
						zoneMyidolMainInfo3 = this;
						num = 5;
					}
					continue;
				case 0:
					zoneMyidolMainInfo4 = zoneMyidolMainInfo5;
					obj3 = null;
					goto IL_00a9;
				case 4:
					zoneMyidolMainInfo2 = zoneMyidolMainInfo3;
					obj2 = null;
					goto IL_00d0;
				case 6:
					{
						zoneMyidolMainInfo.streamerInfo_ = (ZoneMyidolStreamerInfo)obj;
						canFollowList_ = ((RepeatedField<int>)(other.canFollowList_)).Clone();
						streamerGetCdSec_ = other.streamerGetCdSec_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00a9:
					obj4 = obj3;
					zoneMyidolMainInfo6 = zoneMyidolMainInfo4;
					num = 3;
					continue;
					IL_00d0:
					obj = obj2;
					zoneMyidolMainInfo = zoneMyidolMainInfo2;
					num = 6;
					continue;
				}
				this..ctor();
				ipId_ = other.ipId_;
				if (other.playerInfo_ == null)
				{
					zoneMyidolMainInfo5 = this;
					num = 0;
				}
				else
				{
					zoneMyidolMainInfo5 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneMyidolMainInfo Clone()
		{
			return new ZoneMyidolMainInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMyidolMainInfo)(this)).Equals((ZoneMyidolMainInfo)(other as ZoneMyidolMainInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMyidolMainInfo other)
		{
			int num = ((other != null) ? 4 : 12);
			while (true)
			{
				switch (num)
				{
				case 10:
					num = ((!object.Equals(((ZoneMyidolMainInfo)(this)).StreamerInfo, ((ZoneMyidolMainInfo)(other)).StreamerInfo)) ? 13 : 9);
					break;
				case 3:
					return (byte)(0) != 0;
				case 8:
					num = ((((ZoneMyidolMainInfo)(this)).StreamerGetCdSec == ((ZoneMyidolMainInfo)(other)).StreamerGetCdSec) ? 5 : 7);
					break;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = (((RepeatedField<int>)(canFollowList_)).Equals((RepeatedField<int>)(other.canFollowList_)) ? 8 : 0);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((((ZoneMyidolMainInfo)(this)).IpId != ((ZoneMyidolMainInfo)(other)).IpId) ? 11 : 1);
					break;
				case 1:
					num = ((!object.Equals(((ZoneMyidolMainInfo)(this)).PlayerInfo, ((ZoneMyidolMainInfo)(other)).PlayerInfo)) ? 3 : 10);
					break;
				case 11:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other != this) ? 6 : 2);
					break;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 = ExprUtility.Xor((num2), (canFollowList_.GetHashCode()));
					if (((ZoneMyidolMainInfo)(this)).StreamerGetCdSec != 0)
					{
						num = 9;
						continue;
					}
					goto IL_015c;
				case 7:
					num2 ^= ((ZoneMyidolMainInfo)(this)).StreamerInfo.GetHashCode();
					goto IL_00f4;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneMyidolMainInfo)(this)).IpId.GetHashCode()));
					goto IL_00ff;
				default:
					num2 = 1;
					if (((ZoneMyidolMainInfo)(this)).IpId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00ff;
				case 0:
					num2 ^= ((ZoneMyidolMainInfo)(this)).PlayerInfo.GetHashCode();
					goto IL_0180;
				case 9:
					num2 ^= ((ZoneMyidolMainInfo)(this)).StreamerGetCdSec.GetHashCode();
					goto IL_015c;
				case 2:
					if (playerInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0180;
				case 3:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 8:
					if (streamerInfo_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_00f4;
				case 4:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_00f4:
					num = 5;
					continue;
					IL_0180:
					num = 8;
					continue;
					IL_015c:
					num = 3;
					continue;
					IL_00ff:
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
						goto __obf_state_1002_default;
			__obf_state_1002_default:
				if (((ZoneMyidolMainInfo)(this)).IpId != 0)
				{
					goto __obf_state_1002_1;
				}
				goto IL_0107;
			__obf_state_1002_2:
				if (playerInfo_ != null)
				{
					goto __obf_state_1002_4;
				}
				goto IL_01d0;
			__obf_state_1002_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1002_3;
				}
				return;
			__obf_state_1002_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMyidolMainInfo)(this)).IpId));
				goto IL_0107;
			__obf_state_1002_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1002_8:
				((RepeatedField<int>)(canFollowList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_canFollowList_codec));
				if (((ZoneMyidolMainInfo)(this)).StreamerGetCdSec != 0)
				{
					goto __obf_state_1002_9;
				}
				goto IL_00cc;
			__obf_state_1002_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneMyidolMainInfo)(this)).StreamerInfo));
				goto IL_005b;
			__obf_state_1002_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneMyidolMainInfo)(this)).PlayerInfo));
				goto IL_01d0;
			__obf_state_1002_6:
				if (streamerInfo_ != null)
				{
					goto __obf_state_1002_7;
				}
				goto IL_005b;
			__obf_state_1002_9:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)160)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMyidolMainInfo)(this)).StreamerGetCdSec));
					goto IL_00cc;
				}
			IL_0107:
				goto __obf_state_1002_2;
			IL_005b:
				goto __obf_state_1002_8;
			IL_01d0:
				goto __obf_state_1002_6;
			IL_00cc:
				goto __obf_state_1002_0;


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
				case 6:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((ZoneMyidolMainInfo)(this)).IpId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_007c;
				case 5:
					if (playerInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_01df;
				case 4:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((ZoneMyidolMainInfo)(this)).StreamerGetCdSec))));
					goto IL_0179;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneMyidolMainInfo)(this)).StreamerInfo));
					goto IL_0108;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneMyidolMainInfo)(this)).IpId))));
					goto IL_007c;
				case 1:
					if (streamerInfo_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_0108;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneMyidolMainInfo)(this)).PlayerInfo))))));
					goto IL_01df;
				case 8:
					num2 += ((RepeatedField<int>)(canFollowList_)).CalculateSize((FieldCodec<int>)(_repeated_canFollowList_codec));
					if (((ZoneMyidolMainInfo)(this)).StreamerGetCdSec != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0179;
				case 0:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_0108:
					num = 8;
					continue;
					IL_0179:
					num = 6;
					continue;
					IL_007c:
					num = 5;
					continue;
					IL_01df:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMyidolMainInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1003_default;
			__obf_state_1003_11:
				if (playerInfo_ == null)
				{
					goto __obf_state_1003_1;
				}
				goto IL_0125;
			__obf_state_1003_2:
				if (streamerInfo_ == null)
				{
					goto __obf_state_1003_5;
				}
				goto IL_013b;
			__obf_state_1003_0:
				((ZoneMyidolMainInfo)(this)).StreamerGetCdSec = (((ZoneMyidolMainInfo)(other)).StreamerGetCdSec);
				goto IL_005a;
			__obf_state_1003_4:
				if (other.streamerInfo_ != null)
				{
					goto __obf_state_1003_2;
				}
				goto IL_0130;
			__obf_state_1003_5:
				((ZoneMyidolMainInfo)(this)).StreamerInfo = (ZoneMyidolStreamerInfo)(new ZoneMyidolStreamerInfo());
				goto IL_013b;
			__obf_state_1003_9:
				((ZoneMyidolPlayerInfo)(((ZoneMyidolMainInfo)(this)).PlayerInfo)).MergeFrom((ZoneMyidolPlayerInfo)(((ZoneMyidolMainInfo)(other)).PlayerInfo));
				goto IL_01ab;
			__obf_state_1003_6:
				if (other.playerInfo_ != null)
				{
					goto __obf_state_1003_11;
				}
				goto IL_01ab;
			__obf_state_1003_default:
				if (((ZoneMyidolMainInfo)(other)).IpId != 0)
				{
					goto __obf_state_1003_12;
				}
				goto IL_009a;
			__obf_state_1003_12:
				((ZoneMyidolMainInfo)(this)).IpId = (((ZoneMyidolMainInfo)(other)).IpId);
				goto IL_009a;
			__obf_state_1003_1:
				((ZoneMyidolMainInfo)(this)).PlayerInfo = (ZoneMyidolPlayerInfo)(new ZoneMyidolPlayerInfo());
				goto IL_0125;
			__obf_state_1003_8:
				((ZoneMyidolStreamerInfo)(((ZoneMyidolMainInfo)(this)).StreamerInfo)).MergeFrom((ZoneMyidolStreamerInfo)(((ZoneMyidolMainInfo)(other)).StreamerInfo));
				goto IL_0130;
			__obf_state_1003_3:
				((RepeatedField<int>)(canFollowList_)).Add((IEnumerable<int>)(other.canFollowList_));
				if (((ZoneMyidolMainInfo)(other)).StreamerGetCdSec != 0)
				{
					goto __obf_state_1003_0;
				}
				goto IL_005a;
			__obf_state_1003_10:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0125:
				goto __obf_state_1003_9;
			IL_009a:
				goto __obf_state_1003_6;
			IL_013b:
				goto __obf_state_1003_8;
			IL_01ab:
				goto __obf_state_1003_4;
			IL_0130:
				goto __obf_state_1003_3;
			IL_005a:
				goto __obf_state_1003_10;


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
					case 8:
						if (playerInfo_ == null)
						{
							num = 7;
							continue;
						}
						goto IL_0066;
					case 10:
						num = ((num2 == (uint)8) ? 17 : 16);
						continue;
					case 3:
						if (num2 != (uint)32)
						{
							num = 11;
							continue;
						}
						goto IL_00df;
					case 12:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneMyidolMainInfo)(this)).StreamerInfo));
						break;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 14;
						continue;
					default:
						num = ((num2 <= (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 10 : 3);
						continue;
					case 16:
						num = ((num2 == (uint)18) ? 8 : 4);
						continue;
					case 0:
						((ZoneMyidolMainInfo)(this)).StreamerInfo = (ZoneMyidolStreamerInfo)(new ZoneMyidolStreamerInfo());
						goto IL_025e;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneMyidolMainInfo)(this)).PlayerInfo));
						break;
					case 6:
						if (streamerInfo_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_025e;
					case 15:
						((ZoneMyidolMainInfo)(this)).StreamerGetCdSec = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if (num2 != (uint)(26))
						{
							goto IL_00ea;
						}
						num = 6;
						continue;
					case 17:
						((ZoneMyidolMainInfo)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						((ZoneMyidolMainInfo)(this)).PlayerInfo = (ZoneMyidolPlayerInfo)(new ZoneMyidolPlayerInfo());
						goto IL_0066;
					case 5:
						((RepeatedField<int>)(canFollowList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_canFollowList_codec));
						break;
					case 11:
						if (num2 != (uint)34)
						{
							num = 1;
							continue;
						}
						goto IL_00df;
					case 1:
						{
							if (num2 == (uint)160)
							{
								num = 15;
								continue;
							}
							goto IL_00ea;
						}
						IL_00ea:
						num = 13;
						continue;
						IL_025e:
						num = 12;
						continue;
						IL_0066:
						num = 2;
						continue;
						IL_00df:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
