namespace Vcm.Protocol
{
	public sealed class ZoneCoachTowerPrivilegeInfo : IMessage<ZoneCoachTowerPrivilegeInfo>, IMessage, IEquatable<ZoneCoachTowerPrivilegeInfo>, IDeepCloneable<ZoneCoachTowerPrivilegeInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCoachTowerPrivilegeInfo> _parser = new MessageParser<ZoneCoachTowerPrivilegeInfo>(() => new ZoneCoachTowerPrivilegeInfo());

		private UnknownFieldSet _unknownFields;

		public const int PrivilegeIdFieldNumber = 1;

		private int privilegeId_;

		public const int IsEnableFieldNumber = 2;

		private bool isEnable_;

		public const int NextEnableTsFieldNumber = 3;

		private long nextEnableTs_;

		public const int NeedLvFieldNumber = 11;

		private int needLv_;

		public const int NeedPointFieldNumber = 12;

		private int needPoint_;

		public const int EffectFieldNumber = 13;

		private CoachEvaluationPrivilegeBase effect_;

		public const int NeedCountFieldNumber = 14;

		private int needCount_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCoachTowerPrivilegeInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCoachTowerReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCoachTowerPrivilegeInfo.Descriptor;

		[DebuggerNonUserCode]
		public int PrivilegeId
		{
			get
			{
				return privilegeId_;
			}
			set
			{
				privilegeId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsEnable
		{
			get
			{
				return isEnable_;
			}
			set
			{
				isEnable_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long NextEnableTs
		{
			get
			{
				return nextEnableTs_;
			}
			set
			{
				nextEnableTs_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NeedLv
		{
			get
			{
				return needLv_;
			}
			set
			{
				needLv_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NeedPoint
		{
			get
			{
				return needPoint_;
			}
			set
			{
				needPoint_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CoachEvaluationPrivilegeBase Effect
		{
			get
			{
				return effect_;
			}
			set
			{
				effect_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NeedCount
		{
			get
			{
				return needCount_;
			}
			set
			{
				needCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCoachTowerPrivilegeInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCoachTowerPrivilegeInfo(ZoneCoachTowerPrivilegeInfo other)
		{
			int num = 3;
			ZoneCoachTowerPrivilegeInfo zoneCoachTowerPrivilegeInfo3 = default;
			ZoneCoachTowerPrivilegeInfo zoneCoachTowerPrivilegeInfo = default;
			object obj = default;
			while (true)
			{
				ZoneCoachTowerPrivilegeInfo zoneCoachTowerPrivilegeInfo2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneCoachTowerPrivilegeInfo2 = zoneCoachTowerPrivilegeInfo3;
					obj2 = ((CoachEvaluationPrivilegeBase)(other.effect_)).Clone();
					goto IL_00a2;
				case 2:
					zoneCoachTowerPrivilegeInfo2 = zoneCoachTowerPrivilegeInfo3;
					obj2 = null;
					goto IL_00a2;
				case 0:
					{
						zoneCoachTowerPrivilegeInfo.effect_ = (CoachEvaluationPrivilegeBase)obj;
						needCount_ = other.needCount_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00a2:
					obj = obj2;
					zoneCoachTowerPrivilegeInfo = zoneCoachTowerPrivilegeInfo2;
					num = 0;
					continue;
				}
				this..ctor();
				privilegeId_ = other.privilegeId_;
				isEnable_ = other.isEnable_;
				nextEnableTs_ = other.nextEnableTs_;
				needLv_ = other.needLv_;
				needPoint_ = other.needPoint_;
				if (other.effect_ == null)
				{
					zoneCoachTowerPrivilegeInfo3 = this;
					num = 2;
				}
				else
				{
					zoneCoachTowerPrivilegeInfo3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCoachTowerPrivilegeInfo Clone()
		{
			return new ZoneCoachTowerPrivilegeInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCoachTowerPrivilegeInfo)(this)).Equals((ZoneCoachTowerPrivilegeInfo)(other as ZoneCoachTowerPrivilegeInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCoachTowerPrivilegeInfo other)
		{
			int num = ((other != null) ? 3 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((ZoneCoachTowerPrivilegeInfo)(this)).NextEnableTs == ((ZoneCoachTowerPrivilegeInfo)(other)).NextEnableTs) ? 4 : 9);
					break;
				case 10:
					return (byte)(0) != 0;
				case 7:
					num = ((((ZoneCoachTowerPrivilegeInfo)(this)).PrivilegeId != ((ZoneCoachTowerPrivilegeInfo)(other)).PrivilegeId) ? 8 : 13);
					break;
				case 16:
					num = ((((ZoneCoachTowerPrivilegeInfo)(this)).NeedCount != ((ZoneCoachTowerPrivilegeInfo)(other)).NeedCount) ? 6 : 12);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 17:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 14:
					num = ((((ZoneCoachTowerPrivilegeInfo)(this)).NeedPoint == ((ZoneCoachTowerPrivilegeInfo)(other)).NeedPoint) ? 15 : 11);
					break;
				default:
					return (byte)(0) != 0;
				case 15:
					num = ((!object.Equals(((ZoneCoachTowerPrivilegeInfo)(this)).Effect, ((ZoneCoachTowerPrivilegeInfo)(other)).Effect)) ? 5 : 16);
					break;
				case 13:
					num = ((((ZoneCoachTowerPrivilegeInfo)(this)).IsEnable == ((ZoneCoachTowerPrivilegeInfo)(other)).IsEnable) ? 2 : 10);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((ZoneCoachTowerPrivilegeInfo)(this)).NeedLv == ((ZoneCoachTowerPrivilegeInfo)(other)).NeedLv) ? 14 : 0);
					break;
				case 3:
					num = ((other == this) ? 17 : 7);
					break;
				case 6:
					return (byte)(0) != 0;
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
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneCoachTowerPrivilegeInfo)(this)).NeedPoint.GetHashCode()));
					goto IL_014f;
				case 6:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 8:
					if (effect_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0209;
				case 15:
					num2 = ExprUtility.Xor((num2), (((ZoneCoachTowerPrivilegeInfo)(this)).IsEnable.GetHashCode()));
					goto IL_01cd;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 9:
					num2 = ExprUtility.Xor((num2), (((ZoneCoachTowerPrivilegeInfo)(this)).PrivilegeId.GetHashCode()));
					goto IL_0284;
				case 12:
					num2 ^= ((ZoneCoachTowerPrivilegeInfo)(this)).NeedCount.GetHashCode();
					goto IL_01b5;
				case 0:
					if (((ZoneCoachTowerPrivilegeInfo)(this)).NeedLv != 0)
					{
						num = 7;
						continue;
					}
					goto IL_022d;
				case 3:
					if (((ZoneCoachTowerPrivilegeInfo)(this)).NeedPoint != 0)
					{
						num = 1;
						continue;
					}
					goto IL_014f;
				case 5:
					num2 ^= ((ZoneCoachTowerPrivilegeInfo)(this)).Effect.GetHashCode();
					goto IL_0209;
				default:
					num2 = 1;
					if (((ZoneCoachTowerPrivilegeInfo)(this)).PrivilegeId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0284;
				case 14:
					num2 = ExprUtility.Xor((num2), (((ZoneCoachTowerPrivilegeInfo)(this)).NextEnableTs.GetHashCode()));
					goto IL_0257;
				case 7:
					num2 ^= ((ZoneCoachTowerPrivilegeInfo)(this)).NeedLv.GetHashCode();
					goto IL_022d;
				case 11:
					if (((ZoneCoachTowerPrivilegeInfo)(this)).IsEnable)
					{
						num = 15;
						continue;
					}
					goto IL_01cd;
				case 10:
					if (((ZoneCoachTowerPrivilegeInfo)(this)).NeedCount != 0)
					{
						num = 12;
						continue;
					}
					goto IL_01b5;
				case 13:
					{
						if (((ZoneCoachTowerPrivilegeInfo)(this)).NextEnableTs != 0L)
						{
							num = 14;
							continue;
						}
						goto IL_0257;
					}
					IL_01cd:
					num = 13;
					continue;
					IL_0257:
					num = 0;
					continue;
					IL_0209:
					num = 10;
					continue;
					IL_014f:
					num = 8;
					continue;
					IL_022d:
					num = 3;
					continue;
					IL_01b5:
					num = 6;
					continue;
					IL_0284:
					num = 11;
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
						goto __obf_state_601_default;
			__obf_state_601_default:
				if (((ZoneCoachTowerPrivilegeInfo)(this)).PrivilegeId != 0)
				{
					goto __obf_state_601_1;
				}
				goto IL_01ec;
			__obf_state_601_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneCoachTowerPrivilegeInfo)(this)).NextEnableTs));
				goto IL_00ca;
			__obf_state_601_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(112))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCoachTowerPrivilegeInfo)(this)).NeedCount));
				goto IL_0133;
			__obf_state_601_0:
				if (((ZoneCoachTowerPrivilegeInfo)(this)).IsEnable)
				{
					goto __obf_state_601_15;
				}
				goto IL_00bf;
			__obf_state_601_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)106)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCoachTowerPrivilegeInfo)(this)).Effect));
				goto IL_0263;
			__obf_state_601_6:
				if (_unknownFields != null)
				{
					goto __obf_state_601_14;
				}
				return;
			__obf_state_601_2:
				if (((ZoneCoachTowerPrivilegeInfo)(this)).NeedLv != 0)
				{
					goto __obf_state_601_10;
				}
				goto IL_0156;
			__obf_state_601_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCoachTowerPrivilegeInfo)(this)).NeedPoint));
				goto IL_0243;
			__obf_state_601_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCoachTowerPrivilegeInfo)(this)).PrivilegeId));
				goto IL_01ec;
			__obf_state_601_11:
				if (effect_ != null)
				{
					goto __obf_state_601_8;
				}
				goto IL_0263;
			__obf_state_601_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneCoachTowerPrivilegeInfo)(this)).IsEnable ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00bf;
			__obf_state_601_12:
				if (((ZoneCoachTowerPrivilegeInfo)(this)).NextEnableTs != 0L)
				{
					goto __obf_state_601_9;
				}
				goto IL_00ca;
			__obf_state_601_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCoachTowerPrivilegeInfo)(this)).NeedLv));
				goto IL_0156;
			__obf_state_601_14:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_601_13:
				if (((ZoneCoachTowerPrivilegeInfo)(this)).NeedPoint != 0)
				{
					goto __obf_state_601_3;
				}
				goto IL_0243;
			__obf_state_601_4:
				{
					if (((ZoneCoachTowerPrivilegeInfo)(this)).NeedCount != 0)
					{
						goto __obf_state_601_7;
					}
					goto IL_0133;
				}
			IL_00bf:
				goto __obf_state_601_12;
			IL_0133:
				goto __obf_state_601_6;
			IL_0243:
				goto __obf_state_601_11;
			IL_00ca:
				goto __obf_state_601_2;
			IL_0156:
				goto __obf_state_601_13;
			IL_0263:
				goto __obf_state_601_4;
			IL_01ec:
				goto __obf_state_601_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 14;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (((ZoneCoachTowerPrivilegeInfo)(this)).NeedLv != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0163;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCoachTowerPrivilegeInfo)(this)).NeedPoint))));
					goto IL_006e;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCoachTowerPrivilegeInfo)(this)).Effect));
					goto IL_0076;
				default:
					num2 = 0;
					if (((ZoneCoachTowerPrivilegeInfo)(this)).PrivilegeId != 0)
					{
						num = 10;
						continue;
					}
					goto IL_01ab;
				case 15:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (((ZoneCoachTowerPrivilegeInfo)(this)).NeedPoint != 0)
					{
						num = 3;
						continue;
					}
					goto IL_006e;
				case 1:
					if (((ZoneCoachTowerPrivilegeInfo)(this)).NextEnableTs != 0L)
					{
						num = 9;
						continue;
					}
					goto IL_0051;
				case 4:
					if (((ZoneCoachTowerPrivilegeInfo)(this)).NeedCount != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01fe;
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt64Size((((ZoneCoachTowerPrivilegeInfo)(this)).NextEnableTs));
					goto IL_0051;
				case 8:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCoachTowerPrivilegeInfo)(this)).NeedLv))));
					goto IL_0163;
				case 12:
					if (((ZoneCoachTowerPrivilegeInfo)(this)).IsEnable)
					{
						num = 7;
						continue;
					}
					goto IL_00db;
				case 10:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCoachTowerPrivilegeInfo)(this)).PrivilegeId))))));
					goto IL_01ab;
				case 13:
					if (effect_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0076;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCoachTowerPrivilegeInfo)(this)).NeedCount));
					goto IL_01fe;
				case 7:
					num2 += 2;
					goto IL_00db;
				case 5:
					{
						if (_unknownFields != null)
						{
							num = 15;
							continue;
						}
						break;
					}
					IL_01ab:
					num = 12;
					continue;
					IL_0076:
					num = 4;
					continue;
					IL_00db:
					num = 1;
					continue;
					IL_01fe:
					num = 5;
					continue;
					IL_006e:
					num = 13;
					continue;
					IL_0051:
					num = 11;
					continue;
					IL_0163:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCoachTowerPrivilegeInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_602_default;
			__obf_state_602_2:
				((ZoneCoachTowerPrivilegeInfo)(this)).Effect = (CoachEvaluationPrivilegeBase)(new CoachEvaluationPrivilegeBase());
				goto IL_024b;
			__obf_state_602_4:
				if (effect_ == null)
				{
					goto __obf_state_602_2;
				}
				goto IL_024b;
			__obf_state_602_16:
				((ZoneCoachTowerPrivilegeInfo)(this)).NeedLv = (((ZoneCoachTowerPrivilegeInfo)(other)).NeedLv);
				goto IL_0106;
			__obf_state_602_13:
				if (((ZoneCoachTowerPrivilegeInfo)(other)).NeedPoint != 0)
				{
					goto __obf_state_602_10;
				}
				goto IL_01de;
			__obf_state_602_11:
				if (((ZoneCoachTowerPrivilegeInfo)(other)).IsEnable)
				{
					goto __obf_state_602_0;
				}
				goto IL_00af;
			__obf_state_602_5:
				((CoachEvaluationPrivilegeBase)(((ZoneCoachTowerPrivilegeInfo)(this)).Effect)).MergeFrom((CoachEvaluationPrivilegeBase)(((ZoneCoachTowerPrivilegeInfo)(other)).Effect));
				goto IL_007f;
			__obf_state_602_10:
				((ZoneCoachTowerPrivilegeInfo)(this)).NeedPoint = (((ZoneCoachTowerPrivilegeInfo)(other)).NeedPoint);
				goto IL_01de;
			__obf_state_602_9:
				((ZoneCoachTowerPrivilegeInfo)(this)).NextEnableTs = (((ZoneCoachTowerPrivilegeInfo)(other)).NextEnableTs);
				goto IL_0180;
			__obf_state_602_0:
				((ZoneCoachTowerPrivilegeInfo)(this)).IsEnable = ((((ZoneCoachTowerPrivilegeInfo)(other)).IsEnable ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00af;
			__obf_state_602_15:
				((ZoneCoachTowerPrivilegeInfo)(this)).NeedCount = (((ZoneCoachTowerPrivilegeInfo)(other)).NeedCount);
				goto IL_01d3;
			__obf_state_602_14:
				if (other.effect_ != null)
				{
					goto __obf_state_602_4;
				}
				goto IL_007f;
			__obf_state_602_3:
				if (((ZoneCoachTowerPrivilegeInfo)(other)).NeedLv != 0)
				{
					goto __obf_state_602_16;
				}
				goto IL_0106;
			__obf_state_602_12:
				if (((ZoneCoachTowerPrivilegeInfo)(other)).NeedCount != 0)
				{
					goto __obf_state_602_15;
				}
				goto IL_01d3;
			__obf_state_602_default:
				if (((ZoneCoachTowerPrivilegeInfo)(other)).PrivilegeId != 0)
				{
					goto __obf_state_602_7;
				}
				goto IL_01e9;
			__obf_state_602_8:
				if (((ZoneCoachTowerPrivilegeInfo)(other)).NextEnableTs != 0L)
				{
					goto __obf_state_602_9;
				}
				goto IL_0180;
			__obf_state_602_7:
				((ZoneCoachTowerPrivilegeInfo)(this)).PrivilegeId = (((ZoneCoachTowerPrivilegeInfo)(other)).PrivilegeId);
				goto IL_01e9;
			__obf_state_602_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01de:
				goto __obf_state_602_14;
			IL_01e9:
				goto __obf_state_602_11;
			IL_0106:
				goto __obf_state_602_13;
			IL_01d3:
				goto __obf_state_602_6;
			IL_0180:
				goto __obf_state_602_3;
			IL_007f:
				goto __obf_state_602_12;
			IL_024b:
				goto __obf_state_602_5;
			IL_00af:
				goto __obf_state_602_8;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 > (uint)(24)) ? 15 : 1);
						continue;
					case 12:
						num = ((num2 != (uint)(88)) ? 11 : 7);
						continue;
					case 18:
						((ZoneCoachTowerPrivilegeInfo)(this)).NextEnableTs = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 10:
						((ZoneCoachTowerPrivilegeInfo)(this)).NeedPoint = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 == (uint)8) ? 6 : 0);
						continue;
					case 6:
						((ZoneCoachTowerPrivilegeInfo)(this)).PrivilegeId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCoachTowerPrivilegeInfo)(this)).Effect));
						break;
					case 0:
						num = ((num2 == (uint)16) ? 17 : 3);
						continue;
					case 11:
						if (num2 != (uint)(537900291 ^ 0x200FB563))
						{
							goto IL_023e;
						}
						num = 10;
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 16;
							continue;
						}
						return;
					case 13:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 19:
						((ZoneCoachTowerPrivilegeInfo)(this)).NeedCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						if (effect_ == null)
						{
							num = 14;
							continue;
						}
						goto IL_01c9;
					case 2:
						num = ((num2 == (uint)106) ? 9 : 5);
						continue;
					case 3:
						if (num2 == (uint)(24))
						{
							num = 18;
							continue;
						}
						goto IL_023e;
					case 14:
						((ZoneCoachTowerPrivilegeInfo)(this)).Effect = (CoachEvaluationPrivilegeBase)(new CoachEvaluationPrivilegeBase());
						goto IL_01c9;
					case 17:
						((ZoneCoachTowerPrivilegeInfo)(this)).IsEnable = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 5:
						if (num2 == (uint)(112))
						{
							num = 19;
							continue;
						}
						goto IL_023e;
					case 15:
						num = ((num2 > (uint)(537900291 ^ 0x200FB563)) ? 2 : 12);
						continue;
					case 7:
						{
							((ZoneCoachTowerPrivilegeInfo)(this)).NeedLv = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_01c9:
						num = 8;
						continue;
						IL_023e:
						num = 13;
						continue;
					}
					break;
				}
			}
		}
	}
}
