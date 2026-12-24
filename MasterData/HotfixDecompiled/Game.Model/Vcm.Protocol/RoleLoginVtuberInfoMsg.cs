namespace Vcm.Protocol
{
	public sealed class RoleLoginVtuberInfoMsg : IMessage<RoleLoginVtuberInfoMsg>, IMessage, IEquatable<RoleLoginVtuberInfoMsg>, IDeepCloneable<RoleLoginVtuberInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<RoleLoginVtuberInfoMsg> _parser = new MessageParser<RoleLoginVtuberInfoMsg>(() => new RoleLoginVtuberInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int ResidentCharacterInfoFieldNumber = 1;

		private PlayerCultivateResidentCharacterInfoMsg residentCharacterInfo_;

		public const int MaxCharacterUnlocksForBeginnersFieldNumber = 2;

		private int maxCharacterUnlocksForBeginners_;

		public const int UnlockCircleFieldNumber = 3;

		private static readonly FieldCodec<int> _repeated_unlockCircle_codec = FieldCodec.ForInt32(((uint)(26)));

		private readonly RepeatedField<int> unlockCircle_;

		public const int DormVtuberUpgradeRedIpListFieldNumber = 4;

		private static readonly FieldCodec<int> _repeated_dormVtuberUpgradeRedIpList_codec = FieldCodec.ForInt32(((uint)34));

		private readonly RepeatedField<int> dormVtuberUpgradeRedIpList_;

		public const int IpCharacterBriefListFieldNumber = 11;

		private static readonly FieldCodec<PlayerVtuberIpCharacterBriefInfoMsg> _repeated_ipCharacterBriefList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<PlayerVtuberIpCharacterBriefInfoMsg>)(PlayerVtuberIpCharacterBriefInfoMsg.Parser));

		private readonly RepeatedField<PlayerVtuberIpCharacterBriefInfoMsg> ipCharacterBriefList_;

		[DebuggerNonUserCode]
		public static MessageParser<RoleLoginVtuberInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((961009273), (-355420265))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => RoleLoginVtuberInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public PlayerCultivateResidentCharacterInfoMsg ResidentCharacterInfo
		{
			get
			{
				return residentCharacterInfo_;
			}
			set
			{
				residentCharacterInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxCharacterUnlocksForBeginners
		{
			get
			{
				return maxCharacterUnlocksForBeginners_;
			}
			set
			{
				maxCharacterUnlocksForBeginners_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> UnlockCircle => unlockCircle_;

		[DebuggerNonUserCode]
		public RepeatedField<int> DormVtuberUpgradeRedIpList => dormVtuberUpgradeRedIpList_;

		[DebuggerNonUserCode]
		public RepeatedField<PlayerVtuberIpCharacterBriefInfoMsg> IpCharacterBriefList => ipCharacterBriefList_;

		[DebuggerNonUserCode]
		public RoleLoginVtuberInfoMsg()
		{
			unlockCircle_ = new RepeatedField<int>();
			dormVtuberUpgradeRedIpList_ = new RepeatedField<int>();
			ipCharacterBriefList_ = new RepeatedField<PlayerVtuberIpCharacterBriefInfoMsg>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public RoleLoginVtuberInfoMsg(RoleLoginVtuberInfoMsg other)
		{
			int num = 1;
			RoleLoginVtuberInfoMsg roleLoginVtuberInfoMsg3 = default;
			RoleLoginVtuberInfoMsg roleLoginVtuberInfoMsg = default;
			object obj = default;
			while (true)
			{
				RoleLoginVtuberInfoMsg roleLoginVtuberInfoMsg2;
				object obj2;
				switch (num)
				{
				case 0:
					roleLoginVtuberInfoMsg2 = roleLoginVtuberInfoMsg3;
					obj2 = null;
					goto IL_0060;
				default:
					this..ctor();
					if (other.residentCharacterInfo_ == null)
					{
						roleLoginVtuberInfoMsg3 = this;
						num = 0;
					}
					else
					{
						roleLoginVtuberInfoMsg3 = this;
						num = 2;
					}
					break;
				case 2:
					roleLoginVtuberInfoMsg2 = roleLoginVtuberInfoMsg3;
					obj2 = ((PlayerCultivateResidentCharacterInfoMsg)(other.residentCharacterInfo_)).Clone();
					goto IL_0060;
				case 3:
					{
						roleLoginVtuberInfoMsg.residentCharacterInfo_ = (PlayerCultivateResidentCharacterInfoMsg)obj;
						maxCharacterUnlocksForBeginners_ = other.maxCharacterUnlocksForBeginners_;
						unlockCircle_ = ((RepeatedField<int>)(other.unlockCircle_)).Clone();
						dormVtuberUpgradeRedIpList_ = ((RepeatedField<int>)(other.dormVtuberUpgradeRedIpList_)).Clone();
						ipCharacterBriefList_ = ((RepeatedField<PlayerVtuberIpCharacterBriefInfoMsg>)(other.ipCharacterBriefList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					roleLoginVtuberInfoMsg = roleLoginVtuberInfoMsg2;
					num = 3;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public RoleLoginVtuberInfoMsg Clone()
		{
			return new RoleLoginVtuberInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((RoleLoginVtuberInfoMsg)(this)).Equals((RoleLoginVtuberInfoMsg)(other as RoleLoginVtuberInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(RoleLoginVtuberInfoMsg other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 5:
					return (byte)(0) != 0;
				case 4:
					num = ((((RoleLoginVtuberInfoMsg)(this)).MaxCharacterUnlocksForBeginners == ((RoleLoginVtuberInfoMsg)(other)).MaxCharacterUnlocksForBeginners) ? 10 : 6);
					break;
				case 2:
					return (byte)(0) != 0;
				case 10:
					num = (((RepeatedField<int>)(unlockCircle_)).Equals((RepeatedField<int>)(other.unlockCircle_)) ? 13 : 9);
					break;
				case 8:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 1 : 11);
					break;
				case 13:
					num = (((RepeatedField<int>)(dormVtuberUpgradeRedIpList_)).Equals((RepeatedField<int>)(other.dormVtuberUpgradeRedIpList_)) ? 7 : 5);
					break;
				case 9:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = (((RepeatedField<PlayerVtuberIpCharacterBriefInfoMsg>)(ipCharacterBriefList_)).Equals((RepeatedField<PlayerVtuberIpCharacterBriefInfoMsg>)(other.ipCharacterBriefList_)) ? 12 : 8);
					break;
				case 11:
					num = ((!object.Equals(((RoleLoginVtuberInfoMsg)(this)).ResidentCharacterInfo, ((RoleLoginVtuberInfoMsg)(other)).ResidentCharacterInfo)) ? 2 : 4);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					if (residentCharacterInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0093;
				case 5:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					num2 ^= ((RoleLoginVtuberInfoMsg)(this)).MaxCharacterUnlocksForBeginners.GetHashCode();
					goto IL_0026;
				case 2:
					if (((RoleLoginVtuberInfoMsg)(this)).MaxCharacterUnlocksForBeginners != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0026;
				case 0:
					num2 = ExprUtility.Xor((num2), (((RoleLoginVtuberInfoMsg)(this)).ResidentCharacterInfo.GetHashCode()));
					goto IL_0093;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (unlockCircle_.GetHashCode()));
						num2 ^= dormVtuberUpgradeRedIpList_.GetHashCode();
						num2 ^= ipCharacterBriefList_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 5;
							continue;
						}
						break;
					}
					IL_0093:
					num = 2;
					continue;
					IL_0026:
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
						goto __obf_state_195_default;
			__obf_state_195_0:
				if (((RoleLoginVtuberInfoMsg)(this)).MaxCharacterUnlocksForBeginners != 0)
				{
					goto __obf_state_195_5;
				}
				goto IL_005b;
			__obf_state_195_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_195_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RoleLoginVtuberInfoMsg)(this)).MaxCharacterUnlocksForBeginners));
				goto IL_005b;
			__obf_state_195_default:
				if (residentCharacterInfo_ != null)
				{
					goto __obf_state_195_2;
				}
				goto IL_0096;
			__obf_state_195_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((RoleLoginVtuberInfoMsg)(this)).ResidentCharacterInfo));
				goto IL_0096;
			__obf_state_195_1:
				{
					((RepeatedField<int>)(unlockCircle_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_unlockCircle_codec));
					((RepeatedField<int>)(dormVtuberUpgradeRedIpList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_dormVtuberUpgradeRedIpList_codec));
					((RepeatedField<PlayerVtuberIpCharacterBriefInfoMsg>)(ipCharacterBriefList_)).WriteTo(ref output, (FieldCodec<PlayerVtuberIpCharacterBriefInfoMsg>)(_repeated_ipCharacterBriefList_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_195_4;
					}
					return;
				}
			IL_005b:
				goto __obf_state_195_1;
			IL_0096:
				goto __obf_state_195_0;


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
				case 4:
					num2 += ((RepeatedField<int>)(unlockCircle_)).CalculateSize((FieldCodec<int>)(_repeated_unlockCircle_codec));
					num2 += ((RepeatedField<int>)(dormVtuberUpgradeRedIpList_)).CalculateSize((FieldCodec<int>)(_repeated_dormVtuberUpgradeRedIpList_codec));
					num2 += ((RepeatedField<PlayerVtuberIpCharacterBriefInfoMsg>)(ipCharacterBriefList_)).CalculateSize((FieldCodec<PlayerVtuberIpCharacterBriefInfoMsg>)(_repeated_ipCharacterBriefList_codec));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((RoleLoginVtuberInfoMsg)(this)).MaxCharacterUnlocksForBeginners))));
					goto IL_0119;
				default:
					num2 = 0;
					if (residentCharacterInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0029;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((RoleLoginVtuberInfoMsg)(this)).ResidentCharacterInfo))));
					goto IL_0029;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					{
						if (((RoleLoginVtuberInfoMsg)(this)).MaxCharacterUnlocksForBeginners != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0119;
					}
					IL_0119:
					num = 4;
					continue;
					IL_0029:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(RoleLoginVtuberInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_196_default;
			__obf_state_196_1:
				((RoleLoginVtuberInfoMsg)(this)).ResidentCharacterInfo = (PlayerCultivateResidentCharacterInfoMsg)(new PlayerCultivateResidentCharacterInfoMsg());
				goto IL_0032;
			__obf_state_196_0:
				if (residentCharacterInfo_ == null)
				{
					goto __obf_state_196_1;
				}
				goto IL_0032;
			__obf_state_196_6:
				((PlayerCultivateResidentCharacterInfoMsg)(((RoleLoginVtuberInfoMsg)(this)).ResidentCharacterInfo)).MergeFrom((PlayerCultivateResidentCharacterInfoMsg)(((RoleLoginVtuberInfoMsg)(other)).ResidentCharacterInfo));
				goto IL_00b5;
			__obf_state_196_4:
				((RoleLoginVtuberInfoMsg)(this)).MaxCharacterUnlocksForBeginners = (((RoleLoginVtuberInfoMsg)(other)).MaxCharacterUnlocksForBeginners);
				goto IL_00d2;
			__obf_state_196_5:
				if (((RoleLoginVtuberInfoMsg)(other)).MaxCharacterUnlocksForBeginners != 0)
				{
					goto __obf_state_196_4;
				}
				goto IL_00d2;
			__obf_state_196_default:
				if (other.residentCharacterInfo_ != null)
				{
					goto __obf_state_196_0;
				}
				goto IL_00b5;
			__obf_state_196_3:
				{
					((RepeatedField<int>)(unlockCircle_)).Add((IEnumerable<int>)(other.unlockCircle_));
					((RepeatedField<int>)(dormVtuberUpgradeRedIpList_)).Add((IEnumerable<int>)(other.dormVtuberUpgradeRedIpList_));
					((RepeatedField<PlayerVtuberIpCharacterBriefInfoMsg>)(ipCharacterBriefList_)).Add((IEnumerable<PlayerVtuberIpCharacterBriefInfoMsg>)(other.ipCharacterBriefList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0032:
				goto __obf_state_196_6;
			IL_00d2:
				goto __obf_state_196_3;
			IL_00b5:
				goto __obf_state_196_5;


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
				int num = 14;
				while (true)
				{
					switch (num)
					{
					case 11:
						((RepeatedField<PlayerVtuberIpCharacterBriefInfoMsg>)(ipCharacterBriefList_)).AddEntriesFrom(ref input, (FieldCodec<PlayerVtuberIpCharacterBriefInfoMsg>)(_repeated_ipCharacterBriefList_codec));
						break;
					case 14:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 12;
						continue;
					case 17:
						if (num2 != (uint)(26))
						{
							num = 5;
							continue;
						}
						goto IL_005b;
					case 10:
						((RoleLoginVtuberInfoMsg)(this)).MaxCharacterUnlocksForBeginners = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if (num2 == (uint)32)
						{
							goto IL_00e2;
						}
						goto IL_01e0;
					case 3:
						((RepeatedField<int>)(dormVtuberUpgradeRedIpList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_dormVtuberUpgradeRedIpList_codec));
						break;
					case 4:
						if (num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							goto IL_005b;
						}
						goto IL_01e0;
					case 7:
						if (num2 != (uint)34)
						{
							num = 2;
							continue;
						}
						goto IL_00e2;
					case 0:
						num = ((num2 > (uint)32) ? 7 : 17);
						continue;
					case 8:
						num = ((num2 == (uint)(10)) ? 1 : 9);
						continue;
					case 6:
						((RoleLoginVtuberInfoMsg)(this)).ResidentCharacterInfo = (PlayerCultivateResidentCharacterInfoMsg)(new PlayerCultivateResidentCharacterInfoMsg());
						goto IL_00ac;
					case 1:
						if (residentCharacterInfo_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_00ac;
					case 9:
						num = ((num2 != (uint)16) ? 4 : 10);
						continue;
					case 15:
						((RepeatedField<int>)(unlockCircle_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_unlockCircle_codec));
						break;
					case 13:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((RoleLoginVtuberInfoMsg)(this)).ResidentCharacterInfo));
						break;
					case 2:
						if (num2 == (uint)90)
						{
							num = 11;
							continue;
						}
						goto IL_01e0;
					case 16:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						{
							num = ((num2 <= (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 8 : 0);
							continue;
						}
						IL_01e0:
						num = 16;
						continue;
						IL_00e2:
						num = 3;
						continue;
						IL_00ac:
						num = 13;
						continue;
						IL_005b:
						num = 15;
						continue;
					}
					break;
				}
			}
		}
	}
}
