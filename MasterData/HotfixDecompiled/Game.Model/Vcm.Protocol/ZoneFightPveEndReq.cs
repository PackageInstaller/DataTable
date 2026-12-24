namespace Vcm.Protocol
{
	public sealed class ZoneFightPveEndReq : IMessage<ZoneFightPveEndReq>, IMessage, IEquatable<ZoneFightPveEndReq>, IDeepCloneable<ZoneFightPveEndReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneFightPveEndReq> _parser = new MessageParser<ZoneFightPveEndReq>(() => new ZoneFightPveEndReq());

		private UnknownFieldSet _unknownFields;

		public const int DungeonIdFieldNumber = 1;

		private int dungeonId_;

		public const int RandSeedFieldNumber = 2;

		private int randSeed_;

		public const int BattleOptFieldNumber = 5;

		private ClientPveBattleOpt battleOpt_;

		public const int FrameDataFieldNumber = 6;

		private ClientFrameData frameData_;

		public const int HashCodeFieldNumber = 8;

		private long hashCode_;

		public const int EndFrameFieldNumber = 9;

		private int endFrame_;

		public const int ExtraParamFieldNumber = 10;

		private PveEndReqExtraParam extraParam_;

		public const int DungeonBattleIdFieldNumber = 12;

		private int dungeonBattleId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPveEndReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePveReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPveEndReq.Descriptor;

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
		public int RandSeed
		{
			get
			{
				return randSeed_;
			}
			set
			{
				randSeed_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ClientPveBattleOpt BattleOpt
		{
			get
			{
				return battleOpt_;
			}
			set
			{
				battleOpt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ClientFrameData FrameData
		{
			get
			{
				return frameData_;
			}
			set
			{
				frameData_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long HashCode
		{
			get
			{
				return hashCode_;
			}
			set
			{
				hashCode_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int EndFrame
		{
			get
			{
				return endFrame_;
			}
			set
			{
				endFrame_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PveEndReqExtraParam ExtraParam
		{
			get
			{
				return extraParam_;
			}
			set
			{
				extraParam_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DungeonBattleId
		{
			get
			{
				return dungeonBattleId_;
			}
			set
			{
				dungeonBattleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPveEndReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFightPveEndReq(ZoneFightPveEndReq other)
		{
			int num = 2;
			ZoneFightPveEndReq zoneFightPveEndReq8 = default;
			ZoneFightPveEndReq zoneFightPveEndReq6 = default;
			ZoneFightPveEndReq zoneFightPveEndReq9 = default;
			object obj6 = default;
			ZoneFightPveEndReq zoneFightPveEndReq3 = default;
			ZoneFightPveEndReq zoneFightPveEndReq2 = default;
			object obj2 = default;
			ZoneFightPveEndReq zoneFightPveEndReq = default;
			object obj = default;
			while (true)
			{
				ZoneFightPveEndReq zoneFightPveEndReq5;
				object obj4;
				ZoneFightPveEndReq zoneFightPveEndReq4;
				object obj3;
				ZoneFightPveEndReq zoneFightPveEndReq7;
				object obj5;
				switch (num)
				{
				default:
					this..ctor();
					dungeonId_ = other.dungeonId_;
					randSeed_ = other.randSeed_;
					if (other.battleOpt_ == null)
					{
						zoneFightPveEndReq8 = this;
						num = 9;
					}
					else
					{
						zoneFightPveEndReq8 = this;
						num = 6;
					}
					break;
				case 0:
					zoneFightPveEndReq5 = zoneFightPveEndReq6;
					obj4 = ((PveEndReqExtraParam)(other.extraParam_)).Clone();
					goto IL_0171;
				case 9:
					zoneFightPveEndReq4 = zoneFightPveEndReq8;
					obj3 = null;
					goto IL_0121;
				case 7:
					zoneFightPveEndReq9.frameData_ = (ClientFrameData)obj6;
					hashCode_ = other.hashCode_;
					endFrame_ = other.endFrame_;
					if (other.extraParam_ == null)
					{
						zoneFightPveEndReq6 = this;
						num = 1;
					}
					else
					{
						zoneFightPveEndReq6 = this;
						num = 0;
					}
					break;
				case 3:
					zoneFightPveEndReq7 = zoneFightPveEndReq3;
					obj5 = null;
					goto IL_0148;
				case 6:
					zoneFightPveEndReq4 = zoneFightPveEndReq8;
					obj3 = ((ClientPveBattleOpt)(other.battleOpt_)).Clone();
					goto IL_0121;
				case 1:
					zoneFightPveEndReq5 = zoneFightPveEndReq6;
					obj4 = null;
					goto IL_0171;
				case 8:
					zoneFightPveEndReq7 = zoneFightPveEndReq3;
					obj5 = ((ClientFrameData)(other.frameData_)).Clone();
					goto IL_0148;
				case 5:
					zoneFightPveEndReq2.battleOpt_ = (ClientPveBattleOpt)obj2;
					if (other.frameData_ == null)
					{
						zoneFightPveEndReq3 = this;
						num = 3;
					}
					else
					{
						zoneFightPveEndReq3 = this;
						num = 8;
					}
					break;
				case 4:
					{
						zoneFightPveEndReq.extraParam_ = (PveEndReqExtraParam)obj;
						dungeonBattleId_ = other.dungeonBattleId_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0121:
					obj2 = obj3;
					zoneFightPveEndReq2 = zoneFightPveEndReq4;
					num = 5;
					break;
					IL_0148:
					obj6 = obj5;
					zoneFightPveEndReq9 = zoneFightPveEndReq7;
					num = 7;
					break;
					IL_0171:
					obj = obj4;
					zoneFightPveEndReq = zoneFightPveEndReq5;
					num = 4;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPveEndReq Clone()
		{
			return new ZoneFightPveEndReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPveEndReq)(this)).Equals((ZoneFightPveEndReq)(other as ZoneFightPveEndReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPveEndReq other)
		{
			int num = ((other != null) ? 14 : 1);
			while (true)
			{
				switch (num)
				{
				case 17:
					return (byte)(1) != 0;
				case 12:
					num = ((!object.Equals(((ZoneFightPveEndReq)(this)).BattleOpt, ((ZoneFightPveEndReq)(other)).BattleOpt)) ? 11 : 6);
					break;
				case 15:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((!object.Equals(((ZoneFightPveEndReq)(this)).ExtraParam, ((ZoneFightPveEndReq)(other)).ExtraParam)) ? 4 : 18);
					break;
				case 7:
					return (byte)(0) != 0;
				case 14:
					num = ((other != this) ? 19 : 17);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					num = ((((ZoneFightPveEndReq)(this)).DungeonBattleId == ((ZoneFightPveEndReq)(other)).DungeonBattleId) ? 13 : 3);
					break;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 9:
					num = ((((ZoneFightPveEndReq)(this)).RandSeed != ((ZoneFightPveEndReq)(other)).RandSeed) ? 10 : 12);
					break;
				case 5:
					num = ((((ZoneFightPveEndReq)(this)).EndFrame != ((ZoneFightPveEndReq)(other)).EndFrame) ? 2 : 8);
					break;
				case 0:
					num = ((((ZoneFightPveEndReq)(this)).HashCode == ((ZoneFightPveEndReq)(other)).HashCode) ? 5 : 15);
					break;
				case 6:
					num = ((!object.Equals(((ZoneFightPveEndReq)(this)).FrameData, ((ZoneFightPveEndReq)(other)).FrameData)) ? 7 : 0);
					break;
				case 16:
					return (byte)(0) != 0;
				case 19:
					num = ((((ZoneFightPveEndReq)(this)).DungeonId != ((ZoneFightPveEndReq)(other)).DungeonId) ? 16 : 9);
					break;
				case 10:
					return (byte)(0) != 0;
				case 13:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((ZoneFightPveEndReq)(this)).RandSeed != 0)
					{
						num = 8;
						continue;
					}
					goto IL_01a2;
				case 15:
					num2 = ExprUtility.Xor((num2), (((ZoneFightPveEndReq)(this)).EndFrame.GetHashCode()));
					goto IL_00bd;
				case 6:
					if (((ZoneFightPveEndReq)(this)).EndFrame != 0)
					{
						num = 15;
						continue;
					}
					goto IL_00bd;
				case 11:
					if (((ZoneFightPveEndReq)(this)).DungeonBattleId != 0)
					{
						num = 16;
						continue;
					}
					goto IL_00d7;
				case 4:
					if (frameData_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0109;
				case 16:
					num2 ^= ((ZoneFightPveEndReq)(this)).DungeonBattleId.GetHashCode();
					goto IL_00d7;
				case 12:
					if (((ZoneFightPveEndReq)(this)).HashCode != 0L)
					{
						num = 13;
						continue;
					}
					goto IL_01ad;
				default:
					num2 = 1;
					if (((ZoneFightPveEndReq)(this)).DungeonId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01c3;
				case 9:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 7:
					num2 ^= ((ZoneFightPveEndReq)(this)).BattleOpt.GetHashCode();
					goto IL_0076;
				case 8:
					num2 ^= ((ZoneFightPveEndReq)(this)).RandSeed.GetHashCode();
					goto IL_01a2;
				case 14:
					if (battleOpt_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_0076;
				case 13:
					num2 ^= ((ZoneFightPveEndReq)(this)).HashCode.GetHashCode();
					goto IL_01ad;
				case 1:
					num2 ^= ((ZoneFightPveEndReq)(this)).FrameData.GetHashCode();
					goto IL_0109;
				case 0:
					num2 ^= ((ZoneFightPveEndReq)(this)).DungeonId.GetHashCode();
					goto IL_01c3;
				case 17:
					if (extraParam_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0114;
				case 2:
					num2 ^= ((ZoneFightPveEndReq)(this)).ExtraParam.GetHashCode();
					goto IL_0114;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0114:
					num = 11;
					continue;
					IL_00d7:
					num = 9;
					continue;
					IL_0076:
					num = 4;
					continue;
					IL_01a2:
					num = 14;
					continue;
					IL_01c3:
					num = 5;
					continue;
					IL_01ad:
					num = 6;
					continue;
					IL_00bd:
					num = 17;
					continue;
					IL_0109:
					num = 12;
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
						goto __obf_state_1032_default;
			__obf_state_1032_9:
				if (battleOpt_ != null)
				{
					goto __obf_state_1032_7;
				}
				goto IL_0103;
			__obf_state_1032_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPveEndReq)(this)).DungeonId));
				goto IL_01f9;
			__obf_state_1032_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1032_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneFightPveEndReq)(this)).HashCode));
				goto IL_0204;
			__obf_state_1032_17:
				if (frameData_ != null)
				{
					goto __obf_state_1032_1;
				}
				goto IL_0246;
			__obf_state_1032_3:
				if (((ZoneFightPveEndReq)(this)).HashCode != 0L)
				{
					goto __obf_state_1032_2;
				}
				goto IL_0204;
			__obf_state_1032_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPveEndReq)(this)).EndFrame));
				goto IL_0156;
			__obf_state_1032_default:
				if (((ZoneFightPveEndReq)(this)).DungeonId != 0)
				{
					goto __obf_state_1032_10;
				}
				goto IL_01f9;
			__obf_state_1032_13:
				if (((ZoneFightPveEndReq)(this)).DungeonBattleId != 0)
				{
					goto __obf_state_1032_5;
				}
				goto IL_0251;
			__obf_state_1032_0:
				if (((ZoneFightPveEndReq)(this)).EndFrame != 0)
				{
					goto __obf_state_1032_15;
				}
				goto IL_0156;
			__obf_state_1032_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)82)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveEndReq)(this)).ExtraParam));
				goto IL_01ee;
			__obf_state_1032_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((537900291), (537900387)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPveEndReq)(this)).DungeonBattleId));
				goto IL_0251;
			__obf_state_1032_16:
				if (((ZoneFightPveEndReq)(this)).RandSeed != 0)
				{
					goto __obf_state_1032_14;
				}
				goto IL_018c;
			__obf_state_1032_12:
				if (extraParam_ != null)
				{
					goto __obf_state_1032_8;
				}
				goto IL_01ee;
			__obf_state_1032_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveEndReq)(this)).BattleOpt));
				goto IL_0103;
			__obf_state_1032_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveEndReq)(this)).FrameData));
				goto IL_0246;
			__obf_state_1032_4:
				if (_unknownFields != null)
				{
					goto __obf_state_1032_6;
				}
				return;
			__obf_state_1032_14:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPveEndReq)(this)).RandSeed));
					goto IL_018c;
				}
			IL_0246:
				goto __obf_state_1032_3;
			IL_0204:
				goto __obf_state_1032_0;
			IL_018c:
				goto __obf_state_1032_9;
			IL_01ee:
				goto __obf_state_1032_13;
			IL_0251:
				goto __obf_state_1032_4;
			IL_01f9:
				goto __obf_state_1032_16;
			IL_0156:
				goto __obf_state_1032_12;
			IL_0103:
				goto __obf_state_1032_17;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 16;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (((ZoneFightPveEndReq)(this)).DungeonBattleId != 0)
					{
						num = 13;
						continue;
					}
					goto IL_01e4;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneFightPveEndReq)(this)).DungeonId));
					goto IL_027a;
				case 10:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneFightPveEndReq)(this)).DungeonBattleId));
					goto IL_01e4;
				case 5:
					if (battleOpt_ != null)
					{
						num = 14;
						continue;
					}
					goto IL_00ec;
				case 14:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveEndReq)(this)).BattleOpt))));
					goto IL_00ec;
				case 15:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveEndReq)(this)).FrameData))));
					goto IL_02af;
				case 0:
					if (frameData_ != null)
					{
						num = 15;
						continue;
					}
					goto IL_02af;
				case 4:
					if (((ZoneFightPveEndReq)(this)).EndFrame != 0)
					{
						num = 9;
						continue;
					}
					goto IL_02a4;
				case 6:
					if (extraParam_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0146;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneFightPveEndReq)(this)).RandSeed))));
					goto IL_023d;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt64Size((((ZoneFightPveEndReq)(this)).HashCode))));
					goto IL_010c;
				case 11:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 8:
					if (((ZoneFightPveEndReq)(this)).RandSeed != 0)
					{
						num = 3;
						continue;
					}
					goto IL_023d;
				case 17:
					if (((ZoneFightPveEndReq)(this)).HashCode != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_010c;
				case 9:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneFightPveEndReq)(this)).EndFrame))));
					goto IL_02a4;
				default:
					num2 = 0;
					if (((ZoneFightPveEndReq)(this)).DungeonId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_027a;
				case 2:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveEndReq)(this)).ExtraParam));
						goto IL_0146;
					}
					IL_01e4:
					num = 11;
					continue;
					IL_00ec:
					num = 0;
					continue;
					IL_010c:
					num = 4;
					continue;
					IL_023d:
					num = 5;
					continue;
					IL_0146:
					num = 12;
					continue;
					IL_027a:
					num = 8;
					continue;
					IL_02a4:
					num = 6;
					continue;
					IL_02af:
					num = 17;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPveEndReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1033_default;
			__obf_state_1033_19:
				if (other.battleOpt_ != null)
				{
					goto __obf_state_1033_11;
				}
				goto IL_02c8;
			__obf_state_1033_3:
				if (((ZoneFightPveEndReq)(other)).RandSeed != 0)
				{
					goto __obf_state_1033_9;
				}
				goto IL_0082;
			__obf_state_1033_15:
				if (((ZoneFightPveEndReq)(other)).DungeonBattleId != 0)
				{
					goto __obf_state_1033_14;
				}
				goto IL_0287;
			__obf_state_1033_8:
				((ZoneFightPveEndReq)(this)).HashCode = (((ZoneFightPveEndReq)(other)).HashCode);
				goto IL_0095;
			__obf_state_1033_2:
				((ZoneFightPveEndReq)(this)).FrameData = (ClientFrameData)(new ClientFrameData());
				goto IL_0143;
			__obf_state_1033_9:
				((ZoneFightPveEndReq)(this)).RandSeed = (((ZoneFightPveEndReq)(other)).RandSeed);
				goto IL_0082;
			__obf_state_1033_10:
				((ZoneFightPveEndReq)(this)).BattleOpt = (ClientPveBattleOpt)(new ClientPveBattleOpt());
				goto IL_023e;
			__obf_state_1033_0:
				((ZoneFightPveEndReq)(this)).EndFrame = (((ZoneFightPveEndReq)(other)).EndFrame);
				goto IL_014e;
			__obf_state_1033_14:
				((ZoneFightPveEndReq)(this)).DungeonBattleId = (((ZoneFightPveEndReq)(other)).DungeonBattleId);
				goto IL_0287;
			__obf_state_1033_13:
				if (other.extraParam_ != null)
				{
					goto __obf_state_1033_21;
				}
				goto IL_01b9;
			__obf_state_1033_7:
				((PveEndReqExtraParam)(((ZoneFightPveEndReq)(this)).ExtraParam)).MergeFrom((PveEndReqExtraParam)(((ZoneFightPveEndReq)(other)).ExtraParam));
				goto IL_01b9;
			__obf_state_1033_20:
				if (((ZoneFightPveEndReq)(other)).HashCode != 0L)
				{
					goto __obf_state_1033_8;
				}
				goto IL_0095;
			__obf_state_1033_6:
				((ZoneFightPveEndReq)(this)).ExtraParam = (PveEndReqExtraParam)(new PveEndReqExtraParam());
				goto IL_0138;
			__obf_state_1033_4:
				((ClientFrameData)(((ZoneFightPveEndReq)(this)).FrameData)).MergeFrom((ClientFrameData)(((ZoneFightPveEndReq)(other)).FrameData));
				goto IL_0292;
			__obf_state_1033_17:
				if (frameData_ == null)
				{
					goto __obf_state_1033_2;
				}
				goto IL_0143;
			__obf_state_1033_1:
				if (other.frameData_ != null)
				{
					goto __obf_state_1033_17;
				}
				goto IL_0292;
			__obf_state_1033_22:
				((ZoneFightPveEndReq)(this)).DungeonId = (((ZoneFightPveEndReq)(other)).DungeonId);
				goto IL_0186;
			__obf_state_1033_11:
				if (battleOpt_ == null)
				{
					goto __obf_state_1033_10;
				}
				goto IL_023e;
			__obf_state_1033_default:
				if (((ZoneFightPveEndReq)(other)).DungeonId != 0)
				{
					goto __obf_state_1033_22;
				}
				goto IL_0186;
			__obf_state_1033_16:
				((ClientPveBattleOpt)(((ZoneFightPveEndReq)(this)).BattleOpt)).MergeFrom((ClientPveBattleOpt)(((ZoneFightPveEndReq)(other)).BattleOpt));
				goto IL_02c8;
			__obf_state_1033_21:
				if (extraParam_ == null)
				{
					goto __obf_state_1033_6;
				}
				goto IL_0138;
			__obf_state_1033_18:
				if (((ZoneFightPveEndReq)(other)).EndFrame != 0)
				{
					goto __obf_state_1033_0;
				}
				goto IL_014e;
			__obf_state_1033_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0095:
				goto __obf_state_1033_18;
			IL_0186:
				goto __obf_state_1033_3;
			IL_0287:
				goto __obf_state_1033_5;
			IL_0292:
				goto __obf_state_1033_20;
			IL_0138:
				goto __obf_state_1033_7;
			IL_02c8:
				goto __obf_state_1033_1;
			IL_0082:
				goto __obf_state_1033_19;
			IL_01b9:
				goto __obf_state_1033_15;
			IL_014e:
				goto __obf_state_1033_13;
			IL_023e:
				goto __obf_state_1033_16;
			IL_0143:
				goto __obf_state_1033_4;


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
				int num = 22;
				while (true)
				{
					switch (num)
					{
					case 22:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 9:
						((ZoneFightPveEndReq)(this)).BattleOpt = (ClientPveBattleOpt)(new ClientPveBattleOpt());
						goto IL_0373;
					case 6:
						num = ((num2 == (uint)8) ? 17 : 1);
						continue;
					case 15:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveEndReq)(this)).BattleOpt));
						break;
					case 2:
						((ZoneFightPveEndReq)(this)).FrameData = (ClientFrameData)(new ClientFrameData());
						goto IL_00d5;
					case 21:
						((ZoneFightPveEndReq)(this)).EndFrame = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						if (num2 != (uint)72)
						{
							goto IL_00bf;
						}
						num = 21;
						continue;
					case 1:
						if (num2 != (uint)16)
						{
							goto IL_00bf;
						}
						num = 14;
						continue;
					case 12:
						if (num2 != (uint)(50))
						{
							goto IL_00bf;
						}
						num = 10;
						continue;
					case 24:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveEndReq)(this)).FrameData));
						break;
					case 8:
						((ZoneFightPveEndReq)(this)).ExtraParam = (PveEndReqExtraParam)(new PveEndReqExtraParam());
						goto IL_0133;
					case 16:
						num = ((num2 > (uint)72) ? 19 : 20);
						continue;
					case 10:
						if (frameData_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_00d5;
					case 23:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 <= (uint)ExprUtility.Multiply((204414885), (71198922))) ? 25 : 16);
						continue;
					case 11:
						num = ((num2 != (uint)(42)) ? 12 : 4);
						continue;
					case 4:
						if (battleOpt_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_0373;
					case 19:
						num = ((num2 != (uint)82) ? 0 : 13);
						continue;
					case 26:
						((ZoneFightPveEndReq)(this)).DungeonBattleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						if (extraParam_ == null)
						{
							num = 8;
							continue;
						}
						goto IL_0133;
					case 14:
						((ZoneFightPveEndReq)(this)).RandSeed = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((ZoneFightPveEndReq)(this)).HashCode = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveEndReq)(this)).ExtraParam));
						break;
					case 20:
						num = ((num2 == (uint)64) ? 3 : 18);
						continue;
					case 25:
						num = ((num2 <= (uint)16) ? 6 : 11);
						continue;
					case 0:
						if (num2 == (uint)(537900291 ^ 0x200FB563))
						{
							num = 26;
							continue;
						}
						goto IL_00bf;
					case 17:
						{
							((ZoneFightPveEndReq)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0133:
						num = 7;
						continue;
						IL_0373:
						num = 15;
						continue;
						IL_00bf:
						num = 23;
						continue;
						IL_00d5:
						num = 24;
						continue;
					}
					break;
				}
			}
		}
	}
}
