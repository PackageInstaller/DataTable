namespace Cfg.Cultivation
{
	public sealed class CCultivationPvSet : IMessage<CCultivationPvSet>, IMessage, IEquatable<CCultivationPvSet>, IDeepCloneable<CCultivationPvSet>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationPvSet> _parser = new MessageParser<CCultivationPvSet>(() => new CCultivationPvSet());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int ScheduleIDFieldNumber = 2;

		private int scheduleID_;

		public const int ScheduleStageTypeFieldNumber = 3;

		private int scheduleStageType_;

		public const int PlayerAIDFieldNumber = 4;

		private int playerAID_;

		public const int PlayerBIDFieldNumber = 5;

		private int playerBID_;

		public const int PlayerCIDFieldNumber = 6;

		private int playerCID_;

		public const int PlayerDIDFieldNumber = 7;

		private int playerDID_;

		public const int FansFieldNumber = 8;

		private int fans_;

		public const int PointsFieldNumber = 9;

		private int points_;

		public const int PVPlayerAttributeListFieldNumber = 10;

		private static readonly FieldCodec<PVPlayerAttribute> _repeated_pVPlayerAttributeList_codec = FieldCodec.ForMessage(((uint)82), (MessageParser<PVPlayerAttribute>)(PVPlayerAttribute.Parser));

		private readonly RepeatedField<PVPlayerAttribute> pVPlayerAttributeList_ = new RepeatedField<PVPlayerAttribute>();

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationPvSet> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[25];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CCultivationPvSet.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleID
		{
			get
			{
				return scheduleID_;
			}
			set
			{
				scheduleID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleStageType
		{
			get
			{
				return scheduleStageType_;
			}
			set
			{
				scheduleStageType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PlayerAID
		{
			get
			{
				return playerAID_;
			}
			set
			{
				playerAID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PlayerBID
		{
			get
			{
				return playerBID_;
			}
			set
			{
				playerBID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PlayerCID
		{
			get
			{
				return playerCID_;
			}
			set
			{
				playerCID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PlayerDID
		{
			get
			{
				return playerDID_;
			}
			set
			{
				playerDID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Fans
		{
			get
			{
				return fans_;
			}
			set
			{
				fans_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Points
		{
			get
			{
				return points_;
			}
			set
			{
				points_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<PVPlayerAttribute> PVPlayerAttributeList => pVPlayerAttributeList_;

		[DebuggerNonUserCode]
		public CCultivationPvSet()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationPvSet(CCultivationPvSet other)
			: this()
		{
			iD_ = other.iD_;
			scheduleID_ = other.scheduleID_;
			scheduleStageType_ = other.scheduleStageType_;
			playerAID_ = other.playerAID_;
			playerBID_ = other.playerBID_;
			playerCID_ = other.playerCID_;
			playerDID_ = other.playerDID_;
			fans_ = other.fans_;
			points_ = other.points_;
			pVPlayerAttributeList_ = ((RepeatedField<PVPlayerAttribute>)(other.pVPlayerAttributeList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationPvSet Clone()
		{
			return new CCultivationPvSet(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CCultivationPvSet)(this)).Equals((CCultivationPvSet)(other as CCultivationPvSet));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationPvSet other)
		{
			int num = ((other == null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 20:
					num = ((((CCultivationPvSet)(this)).Points != ((CCultivationPvSet)(other)).Points) ? 1 : 12);
					break;
				case 19:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 23:
					return (byte)(0) != 0;
				case 4:
					num = ((((CCultivationPvSet)(this)).ID != ((CCultivationPvSet)(other)).ID) ? 2 : 17);
					break;
				case 21:
					num = ((((CCultivationPvSet)(this)).Fans != ((CCultivationPvSet)(other)).Fans) ? 14 : 20);
					break;
				case 8:
					num = ((((CCultivationPvSet)(this)).ScheduleStageType == ((CCultivationPvSet)(other)).ScheduleStageType) ? 6 : 13);
					break;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 16:
					num = ((((CCultivationPvSet)(this)).PlayerCID != ((CCultivationPvSet)(other)).PlayerCID) ? 22 : 9);
					break;
				case 0:
					num = ((((CCultivationPvSet)(this)).PlayerBID != ((CCultivationPvSet)(other)).PlayerBID) ? 23 : 16);
					break;
				case 15:
					return (byte)(0) != 0;
				case 22:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 6:
					num = ((((CCultivationPvSet)(this)).PlayerAID != ((CCultivationPvSet)(other)).PlayerAID) ? 3 : 0);
					break;
				case 17:
					num = ((((CCultivationPvSet)(this)).ScheduleID != ((CCultivationPvSet)(other)).ScheduleID) ? 19 : 8);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)(0) != 0;
				case 12:
					num = (((RepeatedField<PVPlayerAttribute>)(pVPlayerAttributeList_)).Equals((RepeatedField<PVPlayerAttribute>)(other.pVPlayerAttributeList_)) ? 18 : 15);
					break;
				default:
					return (byte)(0) != 0;
				case 10:
					return (byte)(1) != 0;
				case 9:
					num = ((((CCultivationPvSet)(this)).PlayerDID == ((CCultivationPvSet)(other)).PlayerDID) ? 21 : 11);
					break;
				case 5:
					num = ((other == this) ? 10 : 4);
					break;
				case 18:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 16;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num2 ^= ((CCultivationPvSet)(this)).ScheduleStageType.GetHashCode();
					goto IL_010c;
				default:
					num2 = 1;
					if (((CCultivationPvSet)(this)).ID != 0)
					{
						num = 15;
						continue;
					}
					goto IL_02e0;
				case 4:
					if (((CCultivationPvSet)(this)).PlayerAID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0066;
				case 7:
					if (((CCultivationPvSet)(this)).PlayerDID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00f6;
				case 13:
					if (((CCultivationPvSet)(this)).PlayerBID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0285;
				case 17:
					num2 ^= ((CCultivationPvSet)(this)).ScheduleID.GetHashCode();
					goto IL_0089;
				case 6:
					num2 ^= ((CCultivationPvSet)(this)).Fans.GetHashCode();
					goto IL_0132;
				case 0:
					if (((CCultivationPvSet)(this)).ScheduleID != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0089;
				case 12:
					num2 ^= ((CCultivationPvSet)(this)).Points.GetHashCode();
					goto IL_02eb;
				case 10:
					if (((CCultivationPvSet)(this)).Points != 0)
					{
						num = 12;
						continue;
					}
					goto IL_02eb;
				case 14:
					num2 ^= pVPlayerAttributeList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 18;
						continue;
					}
					break;
				case 3:
					num2 ^= ((CCultivationPvSet)(this)).PlayerDID.GetHashCode();
					goto IL_00f6;
				case 15:
					num2 = ExprUtility.Xor((num2), (((CCultivationPvSet)(this)).ID.GetHashCode()));
					goto IL_02e0;
				case 5:
					if (((CCultivationPvSet)(this)).ScheduleStageType != 0)
					{
						num = 11;
						continue;
					}
					goto IL_010c;
				case 1:
					num2 ^= ((CCultivationPvSet)(this)).PlayerCID.GetHashCode();
					goto IL_0228;
				case 9:
					if (((CCultivationPvSet)(this)).PlayerCID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0228;
				case 18:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((CCultivationPvSet)(this)).PlayerBID.GetHashCode();
					goto IL_0285;
				case 19:
					if (((CCultivationPvSet)(this)).Fans != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0132;
				case 8:
					{
						num2 ^= ((CCultivationPvSet)(this)).PlayerAID.GetHashCode();
						goto IL_0066;
					}
					IL_02e0:
					num = 0;
					continue;
					IL_00f6:
					num = 19;
					continue;
					IL_0228:
					num = 7;
					continue;
					IL_0066:
					num = 13;
					continue;
					IL_02eb:
					num = 14;
					continue;
					IL_0132:
					num = 10;
					continue;
					IL_0089:
					num = 5;
					continue;
					IL_010c:
					num = 4;
					continue;
					IL_0285:
					num = 9;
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
						goto __obf_state_951_default;
			__obf_state_951_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationPvSet)(this)).PlayerCID));
				goto IL_0061;
			__obf_state_951_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationPvSet)(this)).Points));
				goto IL_0226;
			__obf_state_951_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationPvSet)(this)).ScheduleStageType));
				goto IL_021b;
			__obf_state_951_4:
				if (((CCultivationPvSet)(this)).PlayerCID != 0)
				{
					goto __obf_state_951_17;
				}
				goto IL_0061;
			__obf_state_951_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationPvSet)(this)).Fans));
				goto IL_02e1;
			__obf_state_951_5:
				if (((CCultivationPvSet)(this)).ScheduleID != 0)
				{
					goto __obf_state_951_7;
				}
				goto IL_0110;
			__obf_state_951_2:
				if (((CCultivationPvSet)(this)).PlayerBID != 0)
				{
					goto __obf_state_951_12;
				}
				goto IL_0394;
			__obf_state_951_1:
				if (((CCultivationPvSet)(this)).Points != 0)
				{
					goto __obf_state_951_14;
				}
				goto IL_0226;
			__obf_state_951_13:
				if (((CCultivationPvSet)(this)).PlayerDID != 0)
				{
					goto __obf_state_951_16;
				}
				goto IL_030f;
			__obf_state_951_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationPvSet)(this)).ScheduleID));
				goto IL_0110;
			__obf_state_951_8:
				if (((CCultivationPvSet)(this)).PlayerAID != 0)
				{
					goto __obf_state_951_3;
				}
				goto IL_0146;
			__obf_state_951_10:
				if (((CCultivationPvSet)(this)).Fans != 0)
				{
					goto __obf_state_951_11;
				}
				goto IL_02e1;
			__obf_state_951_18:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_951_default:
				if (((CCultivationPvSet)(this)).ID != 0)
				{
					goto __obf_state_951_15;
				}
				goto IL_0389;
			__obf_state_951_9:
				if (((CCultivationPvSet)(this)).ScheduleStageType != 0)
				{
					goto __obf_state_951_0;
				}
				goto IL_021b;
			__obf_state_951_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationPvSet)(this)).ID));
				goto IL_0389;
			__obf_state_951_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationPvSet)(this)).PlayerDID));
				goto IL_030f;
			__obf_state_951_19:
				((RepeatedField<PVPlayerAttribute>)(pVPlayerAttributeList_)).WriteTo(ref output, (FieldCodec<PVPlayerAttribute>)(_repeated_pVPlayerAttributeList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_951_18;
				}
				return;
			__obf_state_951_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationPvSet)(this)).PlayerBID));
				goto IL_0394;
			__obf_state_951_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationPvSet)(this)).PlayerAID));
					goto IL_0146;
				}
			IL_02e1:
				goto __obf_state_951_1;
			IL_0389:
				goto __obf_state_951_5;
			IL_0061:
				goto __obf_state_951_13;
			IL_0146:
				goto __obf_state_951_2;
			IL_021b:
				goto __obf_state_951_8;
			IL_030f:
				goto __obf_state_951_10;
			IL_0226:
				goto __obf_state_951_19;
			IL_0394:
				goto __obf_state_951_4;
			IL_0110:
				goto __obf_state_951_9;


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
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CCultivationPvSet)(this)).PlayerCID))));
					goto IL_01e3;
				case 13:
					if (((CCultivationPvSet)(this)).PlayerBID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0231;
				case 9:
					num2 += ((RepeatedField<PVPlayerAttribute>)(pVPlayerAttributeList_)).CalculateSize((FieldCodec<PVPlayerAttribute>)(_repeated_pVPlayerAttributeList_codec));
					if (_unknownFields != null)
					{
						num = 12;
						continue;
					}
					break;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CCultivationPvSet)(this)).Fans));
					goto IL_02e2;
				case 5:
					if (((CCultivationPvSet)(this)).Fans != 0)
					{
						num = 11;
						continue;
					}
					goto IL_02e2;
				case 18:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CCultivationPvSet)(this)).PlayerDID));
					goto IL_00d8;
				case 15:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CCultivationPvSet)(this)).ScheduleStageType));
					goto IL_0093;
				case 6:
					if (((CCultivationPvSet)(this)).Points != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0122;
				case 10:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CCultivationPvSet)(this)).ID));
					goto IL_0261;
				default:
					num2 = 0;
					if (((CCultivationPvSet)(this)).ID != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0261;
				case 4:
					if (((CCultivationPvSet)(this)).PlayerCID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_01e3;
				case 19:
					if (((CCultivationPvSet)(this)).ScheduleID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0209;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CCultivationPvSet)(this)).ScheduleID));
					goto IL_0209;
				case 12:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 14:
					if (((CCultivationPvSet)(this)).ScheduleStageType != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0093;
				case 16:
					if (((CCultivationPvSet)(this)).PlayerDID != 0)
					{
						num = 18;
						continue;
					}
					goto IL_00d8;
				case 8:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CCultivationPvSet)(this)).PlayerAID));
					goto IL_00ee;
				case 17:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CCultivationPvSet)(this)).Points))));
					goto IL_0122;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CCultivationPvSet)(this)).PlayerBID));
					goto IL_0231;
				case 1:
					{
						if (((CCultivationPvSet)(this)).PlayerAID != 0)
						{
							num = 8;
							continue;
						}
						goto IL_00ee;
					}
					IL_0231:
					num = 4;
					continue;
					IL_00ee:
					num = 13;
					continue;
					IL_02e2:
					num = 6;
					continue;
					IL_0209:
					num = 14;
					continue;
					IL_0261:
					num = 19;
					continue;
					IL_01e3:
					num = 16;
					continue;
					IL_0122:
					num = 9;
					continue;
					IL_0093:
					num = 1;
					continue;
					IL_00d8:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationPvSet other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_952_default;
			__obf_state_952_0:
				((CCultivationPvSet)(this)).Fans = (((CCultivationPvSet)(other)).Fans);
				goto IL_012a;
			__obf_state_952_9:
				if (((CCultivationPvSet)(other)).PlayerDID != 0)
				{
					goto __obf_state_952_3;
				}
				goto IL_01f0;
			__obf_state_952_default:
				if (((CCultivationPvSet)(other)).ID != 0)
				{
					goto __obf_state_952_5;
				}
				goto IL_00ec;
			__obf_state_952_14:
				if (((CCultivationPvSet)(other)).ScheduleStageType != 0)
				{
					goto __obf_state_952_12;
				}
				goto IL_00e1;
			__obf_state_952_18:
				if (((CCultivationPvSet)(other)).PlayerBID != 0)
				{
					goto __obf_state_952_10;
				}
				goto IL_006f;
			__obf_state_952_2:
				if (((CCultivationPvSet)(other)).ScheduleID != 0)
				{
					goto __obf_state_952_15;
				}
				goto IL_0221;
			__obf_state_952_8:
				if (((CCultivationPvSet)(other)).Fans != 0)
				{
					goto __obf_state_952_0;
				}
				goto IL_012a;
			__obf_state_952_10:
				((CCultivationPvSet)(this)).PlayerBID = (((CCultivationPvSet)(other)).PlayerBID);
				goto IL_006f;
			__obf_state_952_11:
				if (((CCultivationPvSet)(other)).PlayerCID != 0)
				{
					goto __obf_state_952_16;
				}
				goto IL_01da;
			__obf_state_952_6:
				if (((CCultivationPvSet)(other)).Points != 0)
				{
					goto __obf_state_952_7;
				}
				goto IL_0092;
			__obf_state_952_7:
				((CCultivationPvSet)(this)).Points = (((CCultivationPvSet)(other)).Points);
				goto IL_0092;
			__obf_state_952_15:
				((CCultivationPvSet)(this)).ScheduleID = (((CCultivationPvSet)(other)).ScheduleID);
				goto IL_0221;
			__obf_state_952_5:
				((CCultivationPvSet)(this)).ID = (((CCultivationPvSet)(other)).ID);
				goto IL_00ec;
			__obf_state_952_4:
				if (((CCultivationPvSet)(other)).PlayerAID != 0)
				{
					goto __obf_state_952_13;
				}
				goto IL_01fb;
			__obf_state_952_16:
				((CCultivationPvSet)(this)).PlayerCID = (((CCultivationPvSet)(other)).PlayerCID);
				goto IL_01da;
			__obf_state_952_3:
				((CCultivationPvSet)(this)).PlayerDID = (((CCultivationPvSet)(other)).PlayerDID);
				goto IL_01f0;
			__obf_state_952_13:
				((CCultivationPvSet)(this)).PlayerAID = (((CCultivationPvSet)(other)).PlayerAID);
				goto IL_01fb;
			__obf_state_952_12:
				((CCultivationPvSet)(this)).ScheduleStageType = (((CCultivationPvSet)(other)).ScheduleStageType);
				goto IL_00e1;
			__obf_state_952_1:
				{
					((RepeatedField<PVPlayerAttribute>)(pVPlayerAttributeList_)).Add((IEnumerable<PVPlayerAttribute>)(other.pVPlayerAttributeList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00e1:
				goto __obf_state_952_4;
			IL_01fb:
				goto __obf_state_952_18;
			IL_0092:
				goto __obf_state_952_1;
			IL_01da:
				goto __obf_state_952_9;
			IL_00ec:
				goto __obf_state_952_2;
			IL_0221:
				goto __obf_state_952_14;
			IL_012a:
				goto __obf_state_952_6;
			IL_006f:
				goto __obf_state_952_11;
			IL_01f0:
				goto __obf_state_952_8;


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
				int num = 17;
				while (true)
				{
					switch (num)
					{
					case 23:
						num = ((num2 > (uint)56) ? 15 : 18);
						continue;
					case 15:
						num = ((num2 != (uint)64) ? 6 : 21);
						continue;
					case 21:
						((CCultivationPvSet)(this)).Fans = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						if (num2 != (uint)56)
						{
							goto IL_01ec;
						}
						num = 7;
						continue;
					case 14:
						((CCultivationPvSet)(this)).ScheduleID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 != (uint)32) ? 12 : 16);
						continue;
					case 10:
						num = ((num2 > (uint)16) ? 0 : 24);
						continue;
					case 1:
						((CCultivationPvSet)(this)).Points = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 19;
						continue;
					case 7:
						((CCultivationPvSet)(this)).PlayerDID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((RepeatedField<PVPlayerAttribute>)(pVPlayerAttributeList_)).AddEntriesFrom(ref input, (FieldCodec<PVPlayerAttribute>)(_repeated_pVPlayerAttributeList_codec));
						break;
					default:
						num = ((num2 <= (uint)(40)) ? 10 : 23);
						continue;
					case 18:
						num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 9 : 2);
						continue;
					case 2:
						((CCultivationPvSet)(this)).PlayerCID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 24:
						num = ((num2 != (uint)8) ? 22 : 5);
						continue;
					case 5:
						((CCultivationPvSet)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 20 : 3);
						continue;
					case 6:
						num = ((num2 != (uint)72) ? 4 : 1);
						continue;
					case 16:
						((CCultivationPvSet)(this)).PlayerAID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						if (num2 == (uint)ExprUtility.Add((878968331), (-878968291)))
						{
							num = 13;
							continue;
						}
						goto IL_01ec;
					case 20:
						((CCultivationPvSet)(this)).ScheduleStageType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if (num2 == (uint)82)
						{
							num = 11;
							continue;
						}
						goto IL_01ec;
					case 22:
						if (num2 == (uint)16)
						{
							num = 14;
							continue;
						}
						goto IL_01ec;
					case 13:
						{
							((CCultivationPvSet)(this)).PlayerBID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_01ec:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
