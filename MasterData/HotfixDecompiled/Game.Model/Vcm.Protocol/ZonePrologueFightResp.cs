namespace Vcm.Protocol
{
	public sealed class ZonePrologueFightResp : IMessage<ZonePrologueFightResp>, IMessage, IEquatable<ZonePrologueFightResp>, IDeepCloneable<ZonePrologueFightResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZonePrologueFightResp> _parser = new MessageParser<ZonePrologueFightResp>(() => new ZonePrologueFightResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int EnemyTeamFieldNumber = 2;

		private CellBoxTeamInfo enemyTeam_;

		public const int PlayerTeamFieldNumber = 3;

		private CellBoxTeamInfo playerTeam_;

		public const int ExplosionPointInfoFieldNumber = 4;

		private ZoneFightExplosionPointInfo explosionPointInfo_;

		public const int LevelIdFieldNumber = 5;

		private int levelId_;

		public const int DungeonIdFieldNumber = 6;

		private int dungeonId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZonePrologueFightResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[46];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZonePrologueFightResp.Descriptor;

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
		public CellBoxTeamInfo EnemyTeam
		{
			get
			{
				return enemyTeam_;
			}
			set
			{
				enemyTeam_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CellBoxTeamInfo PlayerTeam
		{
			get
			{
				return playerTeam_;
			}
			set
			{
				playerTeam_ = value;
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
		public int LevelId
		{
			get
			{
				return levelId_;
			}
			set
			{
				levelId_ = value;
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
		public ZonePrologueFightResp()
		{
		}

		[DebuggerNonUserCode]
		public ZonePrologueFightResp(ZonePrologueFightResp other)
		{
			int num = 7;
			ZonePrologueFightResp zonePrologueFightResp7 = default;
			ZonePrologueFightResp zonePrologueFightResp5 = default;
			ZonePrologueFightResp zonePrologueFightResp4 = default;
			object obj3 = default;
			ZonePrologueFightResp zonePrologueFightResp11 = default;
			ZonePrologueFightResp zonePrologueFightResp3 = default;
			ZonePrologueFightResp zonePrologueFightResp8 = default;
			object obj5 = default;
			ZonePrologueFightResp zonePrologueFightResp2 = default;
			object obj2 = default;
			ZonePrologueFightResp zonePrologueFightResp = default;
			object obj = default;
			while (true)
			{
				ZonePrologueFightResp zonePrologueFightResp6;
				object obj4;
				ZonePrologueFightResp zonePrologueFightResp9;
				object obj6;
				ZonePrologueFightResp zonePrologueFightResp12;
				object obj8;
				ZonePrologueFightResp zonePrologueFightResp10;
				object obj7;
				switch (num)
				{
				case 3:
					zonePrologueFightResp6 = zonePrologueFightResp7;
					obj4 = ((ZoneFightExplosionPointInfo)(other.explosionPointInfo_)).Clone();
					goto IL_01a6;
				case 6:
					zonePrologueFightResp6 = zonePrologueFightResp7;
					obj4 = null;
					goto IL_01a6;
				case 11:
					zonePrologueFightResp9 = zonePrologueFightResp5;
					obj6 = ((CellBoxTeamInfo)(other.enemyTeam_)).Clone();
					goto IL_0154;
				case 5:
					zonePrologueFightResp4.retInfo_ = (RetInfo)obj3;
					if (other.enemyTeam_ == null)
					{
						zonePrologueFightResp5 = this;
						num = 8;
					}
					else
					{
						zonePrologueFightResp5 = this;
						num = 11;
					}
					break;
				case 8:
					zonePrologueFightResp9 = zonePrologueFightResp5;
					obj6 = null;
					goto IL_0154;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zonePrologueFightResp11 = this;
						num = 0;
					}
					else
					{
						zonePrologueFightResp11 = this;
						num = 2;
					}
					break;
				case 10:
					zonePrologueFightResp12 = zonePrologueFightResp3;
					obj8 = ((CellBoxTeamInfo)(other.playerTeam_)).Clone();
					goto IL_017d;
				case 2:
					zonePrologueFightResp10 = zonePrologueFightResp11;
					obj7 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_012d;
				case 12:
					zonePrologueFightResp12 = zonePrologueFightResp3;
					obj8 = null;
					goto IL_017d;
				case 0:
					zonePrologueFightResp10 = zonePrologueFightResp11;
					obj7 = null;
					goto IL_012d;
				case 9:
					zonePrologueFightResp8.playerTeam_ = (CellBoxTeamInfo)obj5;
					if (other.explosionPointInfo_ == null)
					{
						zonePrologueFightResp7 = this;
						num = 6;
					}
					else
					{
						zonePrologueFightResp7 = this;
						num = 3;
					}
					break;
				case 4:
					zonePrologueFightResp2.enemyTeam_ = (CellBoxTeamInfo)obj2;
					if (other.playerTeam_ == null)
					{
						zonePrologueFightResp3 = this;
						num = 12;
					}
					else
					{
						zonePrologueFightResp3 = this;
						num = 10;
					}
					break;
				case 1:
					{
						zonePrologueFightResp.explosionPointInfo_ = (ZoneFightExplosionPointInfo)obj;
						levelId_ = other.levelId_;
						dungeonId_ = other.dungeonId_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_01a6:
					obj = obj4;
					zonePrologueFightResp = zonePrologueFightResp6;
					num = 1;
					break;
					IL_012d:
					obj3 = obj7;
					zonePrologueFightResp4 = zonePrologueFightResp10;
					num = 5;
					break;
					IL_017d:
					obj5 = obj8;
					zonePrologueFightResp8 = zonePrologueFightResp12;
					num = 9;
					break;
					IL_0154:
					obj2 = obj6;
					zonePrologueFightResp2 = zonePrologueFightResp9;
					num = 4;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZonePrologueFightResp Clone()
		{
			return new ZonePrologueFightResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZonePrologueFightResp)(this)).Equals((ZonePrologueFightResp)(other as ZonePrologueFightResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZonePrologueFightResp other)
		{
			int num = ((other == null) ? 3 : 8);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 4:
					num = (object.Equals(((ZonePrologueFightResp)(this)).EnemyTeam, ((ZonePrologueFightResp)(other)).EnemyTeam) ? 7 : 6);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 11:
					num = ((((ZonePrologueFightResp)(this)).DungeonId == ((ZonePrologueFightResp)(other)).DungeonId) ? 1 : 10);
					break;
				case 0:
					num = ((!object.Equals(((ZonePrologueFightResp)(this)).ExplosionPointInfo, ((ZonePrologueFightResp)(other)).ExplosionPointInfo)) ? 13 : 15);
					break;
				case 14:
					return (byte)(1) != 0;
				case 9:
					num = ((!object.Equals(((ZonePrologueFightResp)(this)).RetInfo, ((ZonePrologueFightResp)(other)).RetInfo)) ? 12 : 4);
					break;
				case 8:
					num = ((other == this) ? 14 : 9);
					break;
				default:
					return (byte)(0) != 0;
				case 12:
					return (byte)(0) != 0;
				case 7:
					num = (object.Equals(((ZonePrologueFightResp)(this)).PlayerTeam, ((ZonePrologueFightResp)(other)).PlayerTeam) ? 0 : 2);
					break;
				case 13:
					return (byte)(0) != 0;
				case 15:
					num = ((((ZonePrologueFightResp)(this)).LevelId != ((ZonePrologueFightResp)(other)).LevelId) ? 5 : 11);
					break;
				case 1:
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
				case 0:
					if (playerTeam_ != null)
					{
						num = 10;
						continue;
					}
					goto IL_0086;
				case 1:
					if (enemyTeam_ != null)
					{
						num = 12;
						continue;
					}
					goto IL_0153;
				case 12:
					num2 = ExprUtility.Xor((num2), (((ZonePrologueFightResp)(this)).EnemyTeam.GetHashCode()));
					goto IL_0153;
				case 10:
					num2 = ExprUtility.Xor((num2), (((ZonePrologueFightResp)(this)).PlayerTeam.GetHashCode()));
					goto IL_0086;
				case 9:
					if (explosionPointInfo_ != null)
					{
						num = 13;
						continue;
					}
					goto IL_0049;
				case 6:
					if (((ZonePrologueFightResp)(this)).LevelId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0069;
				case 13:
					num2 ^= ((ZonePrologueFightResp)(this)).ExplosionPointInfo.GetHashCode();
					goto IL_0049;
				case 2:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_0051;
				case 5:
					num2 ^= ((ZonePrologueFightResp)(this)).LevelId.GetHashCode();
					goto IL_0069;
				case 11:
					num2 ^= ((ZonePrologueFightResp)(this)).DungeonId.GetHashCode();
					goto IL_0138;
				case 4:
					if (((ZonePrologueFightResp)(this)).DungeonId != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0138;
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 8:
					{
						num2 ^= ((ZonePrologueFightResp)(this)).RetInfo.GetHashCode();
						goto IL_0051;
					}
					IL_0138:
					num = 2;
					continue;
					IL_0051:
					num = 1;
					continue;
					IL_0086:
					num = 9;
					continue;
					IL_0153:
					num = 0;
					continue;
					IL_0069:
					num = 4;
					continue;
					IL_0049:
					num = 6;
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
						goto __obf_state_559_default;
			__obf_state_559_11:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_559_9:
				if (_unknownFields != null)
				{
					goto __obf_state_559_11;
				}
				return;
			__obf_state_559_8:
				if (playerTeam_ != null)
				{
					goto __obf_state_559_6;
				}
				goto IL_0196;
			__obf_state_559_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZonePrologueFightResp)(this)).DungeonId));
				goto IL_01ed;
			__obf_state_559_12:
				if (enemyTeam_ != null)
				{
					goto __obf_state_559_10;
				}
				goto IL_0251;
			__obf_state_559_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZonePrologueFightResp)(this)).ExplosionPointInfo));
				goto IL_00d0;
			__obf_state_559_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZonePrologueFightResp)(this)).RetInfo));
				goto IL_00fe;
			__obf_state_559_default:
				if (retInfo_ != null)
				{
					goto __obf_state_559_0;
				}
				goto IL_00fe;
			__obf_state_559_5:
				if (((ZonePrologueFightResp)(this)).DungeonId != 0)
				{
					goto __obf_state_559_7;
				}
				goto IL_01ed;
			__obf_state_559_1:
				if (explosionPointInfo_ != null)
				{
					goto __obf_state_559_13;
				}
				goto IL_00d0;
			__obf_state_559_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZonePrologueFightResp)(this)).LevelId));
				goto IL_0084;
			__obf_state_559_2:
				if (((ZonePrologueFightResp)(this)).LevelId != 0)
				{
					goto __obf_state_559_4;
				}
				goto IL_0084;
			__obf_state_559_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZonePrologueFightResp)(this)).EnemyTeam));
				goto IL_0251;
			__obf_state_559_6:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZonePrologueFightResp)(this)).PlayerTeam));
					goto IL_0196;
				}
			IL_01ed:
				goto __obf_state_559_9;
			IL_0084:
				goto __obf_state_559_5;
			IL_0196:
				goto __obf_state_559_1;
			IL_00fe:
				goto __obf_state_559_12;
			IL_00d0:
				goto __obf_state_559_2;
			IL_0251:
				goto __obf_state_559_8;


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
				case 8:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZonePrologueFightResp)(this)).EnemyTeam));
					goto IL_0252;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZonePrologueFightResp)(this)).LevelId));
					goto IL_01ff;
				case 9:
					if (((ZonePrologueFightResp)(this)).DungeonId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_020a;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZonePrologueFightResp)(this)).PlayerTeam));
					goto IL_0049;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZonePrologueFightResp)(this)).DungeonId));
					goto IL_020a;
				case 1:
					if (playerTeam_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0049;
				case 13:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 13;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_01be;
				case 4:
					if (enemyTeam_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_0252;
				case 7:
					if (((ZonePrologueFightResp)(this)).LevelId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01ff;
				case 12:
					if (explosionPointInfo_ != null)
					{
						num = 11;
						continue;
					}
					goto IL_0152;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZonePrologueFightResp)(this)).ExplosionPointInfo));
					goto IL_0152;
				case 5:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZonePrologueFightResp)(this)).RetInfo))));
						goto IL_01be;
					}
					IL_0152:
					num = 7;
					continue;
					IL_0252:
					num = 1;
					continue;
					IL_020a:
					num = 2;
					continue;
					IL_01be:
					num = 4;
					continue;
					IL_01ff:
					num = 9;
					continue;
					IL_0049:
					num = 12;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZonePrologueFightResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_560_default;
			__obf_state_560_10:
				if (other.enemyTeam_ != null)
				{
					goto __obf_state_560_14;
				}
				goto IL_0229;
			__obf_state_560_17:
				((ZonePrologueFightResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_01e3;
			__obf_state_560_8:
				((CellBoxTeamInfo)(((ZonePrologueFightResp)(this)).EnemyTeam)).MergeFrom((CellBoxTeamInfo)(((ZonePrologueFightResp)(other)).EnemyTeam));
				goto IL_0229;
			__obf_state_560_14:
				if (enemyTeam_ == null)
				{
					goto __obf_state_560_12;
				}
				goto IL_0082;
			__obf_state_560_9:
				if (other.playerTeam_ != null)
				{
					goto __obf_state_560_7;
				}
				goto IL_02f4;
			__obf_state_560_5:
				((ZonePrologueFightResp)(this)).ExplosionPointInfo = (ZoneFightExplosionPointInfo)(new ZoneFightExplosionPointInfo());
				goto IL_02ff;
			__obf_state_560_6:
				if (other.explosionPointInfo_ != null)
				{
					goto __obf_state_560_15;
				}
				goto IL_0072;
			__obf_state_560_11:
				if (((ZonePrologueFightResp)(other)).DungeonId != 0)
				{
					goto __obf_state_560_13;
				}
				goto IL_021e;
			__obf_state_560_20:
				if (((ZonePrologueFightResp)(other)).LevelId != 0)
				{
					goto __obf_state_560_19;
				}
				goto IL_007a;
			__obf_state_560_15:
				if (explosionPointInfo_ == null)
				{
					goto __obf_state_560_5;
				}
				goto IL_02ff;
			__obf_state_560_19:
				((ZonePrologueFightResp)(this)).LevelId = (((ZonePrologueFightResp)(other)).LevelId);
				goto IL_007a;
			__obf_state_560_18:
				((CellBoxTeamInfo)(((ZonePrologueFightResp)(this)).PlayerTeam)).MergeFrom((CellBoxTeamInfo)(((ZonePrologueFightResp)(other)).PlayerTeam));
				goto IL_02f4;
			__obf_state_560_13:
				((ZonePrologueFightResp)(this)).DungeonId = (((ZonePrologueFightResp)(other)).DungeonId);
				goto IL_021e;
			__obf_state_560_7:
				if (playerTeam_ == null)
				{
					goto __obf_state_560_0;
				}
				goto IL_014b;
			__obf_state_560_0:
				((ZonePrologueFightResp)(this)).PlayerTeam = (CellBoxTeamInfo)(new CellBoxTeamInfo());
				goto IL_014b;
			__obf_state_560_12:
				((ZonePrologueFightResp)(this)).EnemyTeam = (CellBoxTeamInfo)(new CellBoxTeamInfo());
				goto IL_0082;
			__obf_state_560_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_560_3;
				}
				goto IL_008a;
			__obf_state_560_2:
				((ZoneFightExplosionPointInfo)(((ZonePrologueFightResp)(this)).ExplosionPointInfo)).MergeFrom((ZoneFightExplosionPointInfo)(((ZonePrologueFightResp)(other)).ExplosionPointInfo));
				goto IL_0072;
			__obf_state_560_16:
				((RetInfo)(((ZonePrologueFightResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZonePrologueFightResp)(other)).RetInfo));
				goto IL_008a;
			__obf_state_560_3:
				if (retInfo_ == null)
				{
					goto __obf_state_560_17;
				}
				goto IL_01e3;
			__obf_state_560_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_02f4:
				goto __obf_state_560_6;
			IL_008a:
				goto __obf_state_560_10;
			IL_0229:
				goto __obf_state_560_9;
			IL_014b:
				goto __obf_state_560_18;
			IL_0082:
				goto __obf_state_560_8;
			IL_007a:
				goto __obf_state_560_11;
			IL_021e:
				goto __obf_state_560_4;
			IL_01e3:
				goto __obf_state_560_16;
			IL_0072:
				goto __obf_state_560_20;
			IL_02ff:
				goto __obf_state_560_2;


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
					case 3:
						if (playerTeam_ == null)
						{
							num = 15;
							continue;
						}
						goto IL_0188;
					case 0:
						((ZonePrologueFightResp)(this)).ExplosionPointInfo = (ZoneFightExplosionPointInfo)(new ZoneFightExplosionPointInfo());
						goto IL_0100;
					case 20:
						((ZonePrologueFightResp)(this)).LevelId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						if (enemyTeam_ == null)
						{
							num = 8;
							continue;
						}
						goto IL_010b;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZonePrologueFightResp)(this)).ExplosionPointInfo));
						break;
					default:
						num = ((num2 <= (uint)(26)) ? 13 : 9);
						continue;
					case 21:
						if (retInfo_ == null)
						{
							num = 17;
							continue;
						}
						goto IL_0116;
					case 18:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if (num2 == (uint)(2107430259 ^ 0x7D9CD543))
						{
							num = 16;
							continue;
						}
						goto IL_00d4;
					case 7:
						num = ((num2 != (uint)18) ? 12 : 10);
						continue;
					case 12:
						if (num2 != (uint)(26))
						{
							goto IL_00d4;
						}
						num = 3;
						continue;
					case 9:
						num = ((num2 != (uint)34) ? 6 : 5);
						continue;
					case 6:
						num = ((num2 == (uint)(40)) ? 20 : 4);
						continue;
					case 5:
						if (explosionPointInfo_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_0100;
					case 22:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZonePrologueFightResp)(this)).PlayerTeam));
						break;
					case 8:
						((ZonePrologueFightResp)(this)).EnemyTeam = (CellBoxTeamInfo)(new CellBoxTeamInfo());
						goto IL_010b;
					case 13:
						num = ((num2 != (uint)(10)) ? 7 : 21);
						continue;
					case 15:
						((ZonePrologueFightResp)(this)).PlayerTeam = (CellBoxTeamInfo)(new CellBoxTeamInfo());
						goto IL_0188;
					case 14:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 11;
							continue;
						}
						return;
					case 17:
						((ZonePrologueFightResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0116;
					case 19:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZonePrologueFightResp)(this)).EnemyTeam));
						break;
					case 16:
						((ZonePrologueFightResp)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZonePrologueFightResp)(this)).RetInfo));
							break;
						}
						IL_0116:
						num = 2;
						continue;
						IL_0100:
						num = 1;
						continue;
						IL_0188:
						num = 22;
						continue;
						IL_010b:
						num = 19;
						continue;
						IL_00d4:
						num = 18;
						continue;
					}
					break;
				}
			}
		}
	}
}
