namespace Vcm.Protocol
{
	public sealed class ZoneCultivateNightBattleOneInfo : IMessage<ZoneCultivateNightBattleOneInfo>, IMessage, IEquatable<ZoneCultivateNightBattleOneInfo>, IDeepCloneable<ZoneCultivateNightBattleOneInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateNightBattleOneInfo> _parser = new MessageParser<ZoneCultivateNightBattleOneInfo>(() => new ZoneCultivateNightBattleOneInfo());

		private UnknownFieldSet _unknownFields;

		public const int CellBoxTeamInfoFieldNumber = 1;

		private CellBoxTeamInfo cellBoxTeamInfo_;

		public const int NightBattleInstanceIdFieldNumber = 2;

		private int nightBattleInstanceId_;

		public const int NightBattleStateFieldNumber = 3;

		private int nightBattleState_;

		public const int DungeonIdFieldNumber = 4;

		private int dungeonId_;

		public const int DungeonLevelIdFieldNumber = 5;

		private int dungeonLevelId_;

		public const int AssistEffectCfgFieldNumber = 6;

		private NightBattle assistEffectCfg_;

		public const int ExplosionPointInfoFieldNumber = 7;

		private ZoneFightExplosionPointInfo explosionPointInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateNightBattleOneInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateNightBattleOneInfo.Descriptor;

		[DebuggerNonUserCode]
		public CellBoxTeamInfo CellBoxTeamInfo
		{
			get
			{
				return cellBoxTeamInfo_;
			}
			set
			{
				cellBoxTeamInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NightBattleInstanceId
		{
			get
			{
				return nightBattleInstanceId_;
			}
			set
			{
				nightBattleInstanceId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NightBattleState
		{
			get
			{
				return nightBattleState_;
			}
			set
			{
				nightBattleState_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DungeonId
		{
			get
			{
				return dungeonId_;
			}
			set
			{
				dungeonId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DungeonLevelId
		{
			get
			{
				return dungeonLevelId_;
			}
			set
			{
				dungeonLevelId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public NightBattle AssistEffectCfg
		{
			get
			{
				return assistEffectCfg_;
			}
			set
			{
				assistEffectCfg_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightExplosionPointInfo ExplosionPointInfo
		{
			get
			{
				return explosionPointInfo_;
			}
			set
			{
				explosionPointInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNightBattleOneInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNightBattleOneInfo(ZoneCultivateNightBattleOneInfo other)
		{
			int num = 8;
			ZoneCultivateNightBattleOneInfo zoneCultivateNightBattleOneInfo5 = default;
			ZoneCultivateNightBattleOneInfo zoneCultivateNightBattleOneInfo6 = default;
			object obj4 = default;
			ZoneCultivateNightBattleOneInfo zoneCultivateNightBattleOneInfo7 = default;
			ZoneCultivateNightBattleOneInfo zoneCultivateNightBattleOneInfo3 = default;
			ZoneCultivateNightBattleOneInfo zoneCultivateNightBattleOneInfo8 = default;
			object obj5 = default;
			ZoneCultivateNightBattleOneInfo zoneCultivateNightBattleOneInfo = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateNightBattleOneInfo zoneCultivateNightBattleOneInfo4;
				object obj3;
				ZoneCultivateNightBattleOneInfo zoneCultivateNightBattleOneInfo9;
				object obj6;
				ZoneCultivateNightBattleOneInfo zoneCultivateNightBattleOneInfo2;
				object obj2;
				switch (num)
				{
				case 5:
					zoneCultivateNightBattleOneInfo4 = zoneCultivateNightBattleOneInfo5;
					obj3 = ((NightBattle)(other.assistEffectCfg_)).Clone();
					goto IL_0145;
				case 6:
					zoneCultivateNightBattleOneInfo6.assistEffectCfg_ = (NightBattle)obj4;
					if (other.explosionPointInfo_ == null)
					{
						zoneCultivateNightBattleOneInfo7 = this;
						num = 1;
					}
					else
					{
						zoneCultivateNightBattleOneInfo7 = this;
						num = 4;
					}
					break;
				case 7:
					zoneCultivateNightBattleOneInfo4 = zoneCultivateNightBattleOneInfo5;
					obj3 = null;
					goto IL_0145;
				case 1:
					zoneCultivateNightBattleOneInfo9 = zoneCultivateNightBattleOneInfo7;
					obj6 = null;
					goto IL_016e;
				case 4:
					zoneCultivateNightBattleOneInfo9 = zoneCultivateNightBattleOneInfo7;
					obj6 = ((ZoneFightExplosionPointInfo)(other.explosionPointInfo_)).Clone();
					goto IL_016e;
				case 0:
					zoneCultivateNightBattleOneInfo2 = zoneCultivateNightBattleOneInfo3;
					obj2 = ((CellBoxTeamInfo)(other.cellBoxTeamInfo_)).Clone();
					goto IL_011e;
				case 9:
					zoneCultivateNightBattleOneInfo8.cellBoxTeamInfo_ = (CellBoxTeamInfo)obj5;
					nightBattleInstanceId_ = other.nightBattleInstanceId_;
					nightBattleState_ = other.nightBattleState_;
					dungeonId_ = other.dungeonId_;
					dungeonLevelId_ = other.dungeonLevelId_;
					if (other.assistEffectCfg_ == null)
					{
						zoneCultivateNightBattleOneInfo5 = this;
						num = 7;
					}
					else
					{
						zoneCultivateNightBattleOneInfo5 = this;
						num = 5;
					}
					break;
				default:
					this..ctor();
					if (other.cellBoxTeamInfo_ == null)
					{
						zoneCultivateNightBattleOneInfo3 = this;
						num = 2;
					}
					else
					{
						zoneCultivateNightBattleOneInfo3 = this;
						num = 0;
					}
					break;
				case 2:
					zoneCultivateNightBattleOneInfo2 = zoneCultivateNightBattleOneInfo3;
					obj2 = null;
					goto IL_011e;
				case 3:
					{
						zoneCultivateNightBattleOneInfo.explosionPointInfo_ = (ZoneFightExplosionPointInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0145:
					obj4 = obj3;
					zoneCultivateNightBattleOneInfo6 = zoneCultivateNightBattleOneInfo4;
					num = 6;
					break;
					IL_011e:
					obj5 = obj2;
					zoneCultivateNightBattleOneInfo8 = zoneCultivateNightBattleOneInfo2;
					num = 9;
					break;
					IL_016e:
					obj = obj6;
					zoneCultivateNightBattleOneInfo = zoneCultivateNightBattleOneInfo9;
					num = 3;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNightBattleOneInfo Clone()
		{
			return new ZoneCultivateNightBattleOneInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateNightBattleOneInfo)(this)).Equals((ZoneCultivateNightBattleOneInfo)(other as ZoneCultivateNightBattleOneInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateNightBattleOneInfo other)
		{
			int num = ((other == null) ? 5 : 7);
			while (true)
			{
				switch (num)
				{
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					return (byte)(0) != 0;
				case 3:
					num = ((!object.Equals(((ZoneCultivateNightBattleOneInfo)(this)).CellBoxTeamInfo, ((ZoneCultivateNightBattleOneInfo)(other)).CellBoxTeamInfo)) ? 11 : 13);
					break;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 15:
					num = (object.Equals(((ZoneCultivateNightBattleOneInfo)(this)).ExplosionPointInfo, ((ZoneCultivateNightBattleOneInfo)(other)).ExplosionPointInfo) ? 9 : 0);
					break;
				case 1:
					num = ((!object.Equals(((ZoneCultivateNightBattleOneInfo)(this)).AssistEffectCfg, ((ZoneCultivateNightBattleOneInfo)(other)).AssistEffectCfg)) ? 12 : 15);
					break;
				case 4:
					num = ((((ZoneCultivateNightBattleOneInfo)(this)).DungeonLevelId != ((ZoneCultivateNightBattleOneInfo)(other)).DungeonLevelId) ? 14 : 1);
					break;
				case 7:
					num = ((other != this) ? 3 : 16);
					break;
				case 17:
					return (byte)(0) != 0;
				case 8:
					num = ((((ZoneCultivateNightBattleOneInfo)(this)).NightBattleState == ((ZoneCultivateNightBattleOneInfo)(other)).NightBattleState) ? 2 : 17);
					break;
				case 16:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 14:
					return (byte)(0) != 0;
				case 2:
					num = ((((ZoneCultivateNightBattleOneInfo)(this)).DungeonId != ((ZoneCultivateNightBattleOneInfo)(other)).DungeonId) ? 6 : 4);
					break;
				case 13:
					num = ((((ZoneCultivateNightBattleOneInfo)(this)).NightBattleInstanceId == ((ZoneCultivateNightBattleOneInfo)(other)).NightBattleInstanceId) ? 8 : 10);
					break;
				case 6:
					return (byte)(0) != 0;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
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
				case 7:
					if (((ZoneCultivateNightBattleOneInfo)(this)).DungeonId != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0075;
				case 5:
					if (explosionPointInfo_ != null)
					{
						num = 13;
						continue;
					}
					goto IL_00af;
				case 14:
					if (((ZoneCultivateNightBattleOneInfo)(this)).NightBattleInstanceId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00c5;
				case 0:
					num2 ^= ((ZoneCultivateNightBattleOneInfo)(this)).NightBattleInstanceId.GetHashCode();
					goto IL_00c5;
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateNightBattleOneInfo)(this)).CellBoxTeamInfo.GetHashCode()));
					goto IL_01ae;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					if (((ZoneCultivateNightBattleOneInfo)(this)).DungeonLevelId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0130;
				default:
					num2 = 1;
					if (cellBoxTeamInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_01ae;
				case 9:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 13:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateNightBattleOneInfo)(this)).ExplosionPointInfo.GetHashCode()));
					goto IL_00af;
				case 10:
					if (((ZoneCultivateNightBattleOneInfo)(this)).NightBattleState != 0)
					{
						num = 12;
						continue;
					}
					goto IL_00fc;
				case 12:
					num2 ^= ((ZoneCultivateNightBattleOneInfo)(this)).NightBattleState.GetHashCode();
					goto IL_00fc;
				case 15:
					if (assistEffectCfg_ != null)
					{
						num = 11;
						continue;
					}
					goto IL_0222;
				case 1:
					num2 ^= ((ZoneCultivateNightBattleOneInfo)(this)).DungeonLevelId.GetHashCode();
					goto IL_0130;
				case 8:
					num2 ^= ((ZoneCultivateNightBattleOneInfo)(this)).DungeonId.GetHashCode();
					goto IL_0075;
				case 11:
					{
						num2 ^= ((ZoneCultivateNightBattleOneInfo)(this)).AssistEffectCfg.GetHashCode();
						goto IL_0222;
					}
					IL_0222:
					num = 5;
					continue;
					IL_00c5:
					num = 10;
					continue;
					IL_00fc:
					num = 7;
					continue;
					IL_0075:
					num = 6;
					continue;
					IL_00af:
					num = 9;
					continue;
					IL_0130:
					num = 15;
					continue;
					IL_01ae:
					num = 14;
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
						goto __obf_state_624_default;
			__obf_state_624_7:
				if (((ZoneCultivateNightBattleOneInfo)(this)).DungeonId != 0)
				{
					goto __obf_state_624_0;
				}
				goto IL_02d4;
			__obf_state_624_9:
				if (((ZoneCultivateNightBattleOneInfo)(this)).DungeonLevelId != 0)
				{
					goto __obf_state_624_4;
				}
				goto IL_0204;
			__obf_state_624_15:
				if (assistEffectCfg_ != null)
				{
					goto __obf_state_624_6;
				}
				goto IL_0146;
			__obf_state_624_10:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_624_11:
				if (_unknownFields != null)
				{
					goto __obf_state_624_10;
				}
				return;
			__obf_state_624_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateNightBattleOneInfo)(this)).NightBattleState));
				goto IL_020f;
			__obf_state_624_default:
				if (cellBoxTeamInfo_ != null)
				{
					goto __obf_state_624_13;
				}
				goto IL_011b;
			__obf_state_624_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateNightBattleOneInfo)(this)).NightBattleInstanceId));
				goto IL_0078;
			__obf_state_624_12:
				if (((ZoneCultivateNightBattleOneInfo)(this)).NightBattleState != 0)
				{
					goto __obf_state_624_3;
				}
				goto IL_020f;
			__obf_state_624_2:
				if (((ZoneCultivateNightBattleOneInfo)(this)).NightBattleInstanceId != 0)
				{
					goto __obf_state_624_14;
				}
				goto IL_0078;
			__obf_state_624_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateNightBattleOneInfo)(this)).DungeonLevelId));
				goto IL_0204;
			__obf_state_624_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateNightBattleOneInfo)(this)).DungeonId));
				goto IL_02d4;
			__obf_state_624_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((1449687789), (-2044524574)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateNightBattleOneInfo)(this)).ExplosionPointInfo));
				goto IL_02c9;
			__obf_state_624_1:
				if (explosionPointInfo_ != null)
				{
					goto __obf_state_624_5;
				}
				goto IL_02c9;
			__obf_state_624_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateNightBattleOneInfo)(this)).CellBoxTeamInfo));
				goto IL_011b;
			__obf_state_624_6:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateNightBattleOneInfo)(this)).AssistEffectCfg));
					goto IL_0146;
				}
			IL_02c9:
				goto __obf_state_624_11;
			IL_0146:
				goto __obf_state_624_1;
			IL_0078:
				goto __obf_state_624_12;
			IL_02d4:
				goto __obf_state_624_9;
			IL_011b:
				goto __obf_state_624_2;
			IL_020f:
				goto __obf_state_624_7;
			IL_0204:
				goto __obf_state_624_15;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateNightBattleOneInfo)(this)).DungeonId));
					goto IL_023a;
				case 13:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateNightBattleOneInfo)(this)).CellBoxTeamInfo));
					goto IL_01bb;
				case 12:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateNightBattleOneInfo)(this)).DungeonLevelId))));
					goto IL_007a;
				case 7:
					if (((ZoneCultivateNightBattleOneInfo)(this)).DungeonLevelId != 0)
					{
						num = 12;
						continue;
					}
					goto IL_007a;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateNightBattleOneInfo)(this)).NightBattleInstanceId))));
					goto IL_00d5;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateNightBattleOneInfo)(this)).AssistEffectCfg));
					goto IL_0132;
				case 14:
					if (explosionPointInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0082;
				case 6:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (cellBoxTeamInfo_ != null)
					{
						num = 13;
						continue;
					}
					goto IL_01bb;
				case 15:
					if (((ZoneCultivateNightBattleOneInfo)(this)).DungeonId != 0)
					{
						num = 11;
						continue;
					}
					goto IL_023a;
				case 1:
					if (((ZoneCultivateNightBattleOneInfo)(this)).NightBattleState != 0)
					{
						num = 3;
						continue;
					}
					goto IL_016f;
				case 4:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 8:
					if (((ZoneCultivateNightBattleOneInfo)(this)).NightBattleInstanceId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00d5;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateNightBattleOneInfo)(this)).ExplosionPointInfo))));
					goto IL_0082;
				case 9:
					if (assistEffectCfg_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0132;
				case 3:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateNightBattleOneInfo)(this)).NightBattleState));
						goto IL_016f;
					}
					IL_023a:
					num = 7;
					continue;
					IL_007a:
					num = 9;
					continue;
					IL_016f:
					num = 15;
					continue;
					IL_01bb:
					num = 8;
					continue;
					IL_0082:
					num = 4;
					continue;
					IL_0132:
					num = 14;
					continue;
					IL_00d5:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateNightBattleOneInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_625_default;
			__obf_state_625_1:
				if (explosionPointInfo_ == null)
				{
					goto __obf_state_625_6;
				}
				goto IL_00c8;
			__obf_state_625_13:
				if (other.explosionPointInfo_ != null)
				{
					goto __obf_state_625_1;
				}
				goto IL_018d;
			__obf_state_625_7:
				if (cellBoxTeamInfo_ == null)
				{
					goto __obf_state_625_14;
				}
				goto IL_0224;
			__obf_state_625_10:
				if (((ZoneCultivateNightBattleOneInfo)(other)).NightBattleInstanceId != 0)
				{
					goto __obf_state_625_3;
				}
				goto IL_015a;
			__obf_state_625_11:
				((ZoneCultivateNightBattleOneInfo)(this)).DungeonId = (((ZoneCultivateNightBattleOneInfo)(other)).DungeonId);
				goto IL_02cc;
			__obf_state_625_16:
				((ZoneCultivateNightBattleOneInfo)(this)).AssistEffectCfg = (NightBattle)(new NightBattle());
				goto IL_02ab;
			__obf_state_625_18:
				((CellBoxTeamInfo)(((ZoneCultivateNightBattleOneInfo)(this)).CellBoxTeamInfo)).MergeFrom((CellBoxTeamInfo)(((ZoneCultivateNightBattleOneInfo)(other)).CellBoxTeamInfo));
				goto IL_0094;
			__obf_state_625_3:
				((ZoneCultivateNightBattleOneInfo)(this)).NightBattleInstanceId = (((ZoneCultivateNightBattleOneInfo)(other)).NightBattleInstanceId);
				goto IL_015a;
			__obf_state_625_17:
				if (other.assistEffectCfg_ != null)
				{
					goto __obf_state_625_12;
				}
				goto IL_02c1;
			__obf_state_625_14:
				((ZoneCultivateNightBattleOneInfo)(this)).CellBoxTeamInfo = (CellBoxTeamInfo)(new CellBoxTeamInfo());
				goto IL_0224;
			__obf_state_625_default:
				if (other.cellBoxTeamInfo_ != null)
				{
					goto __obf_state_625_7;
				}
				goto IL_0094;
			__obf_state_625_15:
				((ZoneFightExplosionPointInfo)(((ZoneCultivateNightBattleOneInfo)(this)).ExplosionPointInfo)).MergeFrom((ZoneFightExplosionPointInfo)(((ZoneCultivateNightBattleOneInfo)(other)).ExplosionPointInfo));
				goto IL_018d;
			__obf_state_625_5:
				if (((ZoneCultivateNightBattleOneInfo)(other)).NightBattleState != 0)
				{
					goto __obf_state_625_0;
				}
				goto IL_00d3;
			__obf_state_625_20:
				if (((ZoneCultivateNightBattleOneInfo)(other)).DungeonId != 0)
				{
					goto __obf_state_625_11;
				}
				goto IL_02cc;
			__obf_state_625_6:
				((ZoneCultivateNightBattleOneInfo)(this)).ExplosionPointInfo = (ZoneFightExplosionPointInfo)(new ZoneFightExplosionPointInfo());
				goto IL_00c8;
			__obf_state_625_2:
				((NightBattle)(((ZoneCultivateNightBattleOneInfo)(this)).AssistEffectCfg)).MergeFrom((NightBattle)(((ZoneCultivateNightBattleOneInfo)(other)).AssistEffectCfg));
				goto IL_02c1;
			__obf_state_625_0:
				((ZoneCultivateNightBattleOneInfo)(this)).NightBattleState = (((ZoneCultivateNightBattleOneInfo)(other)).NightBattleState);
				goto IL_00d3;
			__obf_state_625_12:
				if (assistEffectCfg_ == null)
				{
					goto __obf_state_625_16;
				}
				goto IL_02ab;
			__obf_state_625_8:
				if (((ZoneCultivateNightBattleOneInfo)(other)).DungeonLevelId != 0)
				{
					goto __obf_state_625_19;
				}
				goto IL_02b6;
			__obf_state_625_19:
				((ZoneCultivateNightBattleOneInfo)(this)).DungeonLevelId = (((ZoneCultivateNightBattleOneInfo)(other)).DungeonLevelId);
				goto IL_02b6;
			__obf_state_625_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_015a:
				goto __obf_state_625_5;
			IL_02b6:
				goto __obf_state_625_17;
			IL_0224:
				goto __obf_state_625_18;
			IL_00d3:
				goto __obf_state_625_20;
			IL_00c8:
				goto __obf_state_625_15;
			IL_02c1:
				goto __obf_state_625_13;
			IL_0094:
				goto __obf_state_625_10;
			IL_02ab:
				goto __obf_state_625_2;
			IL_02cc:
				goto __obf_state_625_8;
			IL_018d:
				goto __obf_state_625_4;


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
				int num = 10;
				while (true)
				{
					switch (num)
					{
					case 3:
						((ZoneCultivateNightBattleOneInfo)(this)).NightBattleState = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						if (explosionPointInfo_ == null)
						{
							num = 14;
							continue;
						}
						goto IL_01ba;
					default:
						num = ((num2 > (uint)(24)) ? 6 : 23);
						continue;
					case 1:
						((ZoneCultivateNightBattleOneInfo)(this)).DungeonLevelId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						((ZoneCultivateNightBattleOneInfo)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 22:
						num = ((num2 != (uint)ExprUtility.Multiply((204414885), (71198922))) ? 4 : 16);
						continue;
					case 11:
						if (cellBoxTeamInfo_ == null)
						{
							num = 17;
							continue;
						}
						goto IL_00cf;
					case 16:
						if (assistEffectCfg_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_01d7;
					case 4:
						if (num2 != (uint)(58))
						{
							goto IL_02f2;
						}
						num = 12;
						continue;
					case 7:
						if (num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							goto IL_02f2;
						}
						num = 3;
						continue;
					case 14:
						((ZoneCultivateNightBattleOneInfo)(this)).ExplosionPointInfo = (ZoneFightExplosionPointInfo)(new ZoneFightExplosionPointInfo());
						goto IL_01ba;
					case 6:
						num = ((num2 > (uint)(40)) ? 22 : 5);
						continue;
					case 17:
						((ZoneCultivateNightBattleOneInfo)(this)).CellBoxTeamInfo = (CellBoxTeamInfo)(new CellBoxTeamInfo());
						goto IL_00cf;
					case 8:
						((ZoneCultivateNightBattleOneInfo)(this)).NightBattleInstanceId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if (num2 != (uint)(40))
						{
							goto IL_02f2;
						}
						num = 1;
						continue;
					case 20:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateNightBattleOneInfo)(this)).AssistEffectCfg));
						break;
					case 18:
						num = ((num2 != (uint)16) ? 7 : 8);
						continue;
					case 15:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateNightBattleOneInfo)(this)).CellBoxTeamInfo));
						break;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateNightBattleOneInfo)(this)).ExplosionPointInfo));
						break;
					case 5:
						num = ((num2 == (uint)32) ? 19 : 2);
						continue;
					case 10:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 13;
							continue;
						}
						return;
					case 23:
						num = ((num2 == (uint)(10)) ? 11 : 18);
						continue;
					case 9:
						{
							((ZoneCultivateNightBattleOneInfo)(this)).AssistEffectCfg = (NightBattle)(new NightBattle());
							goto IL_01d7;
						}
						IL_01d7:
						num = 20;
						continue;
						IL_00cf:
						num = 15;
						continue;
						IL_01ba:
						num = 0;
						continue;
						IL_02f2:
						num = 21;
						continue;
					}
					break;
				}
			}
		}
	}
}
