namespace Vcm.Protocol
{
	public sealed class PlayerCoachTowerEnablePrivilegeInfo : IMessage<PlayerCoachTowerEnablePrivilegeInfo>, IMessage, IEquatable<PlayerCoachTowerEnablePrivilegeInfo>, IDeepCloneable<PlayerCoachTowerEnablePrivilegeInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerCoachTowerEnablePrivilegeInfo> _parser = new MessageParser<PlayerCoachTowerEnablePrivilegeInfo>(() => new PlayerCoachTowerEnablePrivilegeInfo());

		private UnknownFieldSet _unknownFields;

		public const int PrivilegeIdFieldNumber = 1;

		private int privilegeId_;

		public const int EffectFieldNumber = 2;

		private CoachEvaluationPrivilegeBase effect_;

		public const int NextEnableTsFieldNumber = 3;

		private long nextEnableTs_;

		[DebuggerNonUserCode]
		public static MessageParser<PlayerCoachTowerEnablePrivilegeInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Add((-474565112), (474565255))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerCoachTowerEnablePrivilegeInfo.Descriptor;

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
		public PlayerCoachTowerEnablePrivilegeInfo()
		{
		}

		[DebuggerNonUserCode]
		public PlayerCoachTowerEnablePrivilegeInfo(PlayerCoachTowerEnablePrivilegeInfo other)
		{
			int num = 1;
			PlayerCoachTowerEnablePrivilegeInfo playerCoachTowerEnablePrivilegeInfo3 = default;
			PlayerCoachTowerEnablePrivilegeInfo playerCoachTowerEnablePrivilegeInfo = default;
			object obj = default;
			while (true)
			{
				PlayerCoachTowerEnablePrivilegeInfo playerCoachTowerEnablePrivilegeInfo2;
				object obj2;
				switch (num)
				{
				case 0:
					playerCoachTowerEnablePrivilegeInfo2 = playerCoachTowerEnablePrivilegeInfo3;
					obj2 = ((CoachEvaluationPrivilegeBase)(other.effect_)).Clone();
					goto IL_006c;
				case 3:
					playerCoachTowerEnablePrivilegeInfo2 = playerCoachTowerEnablePrivilegeInfo3;
					obj2 = null;
					goto IL_006c;
				case 2:
					{
						playerCoachTowerEnablePrivilegeInfo.effect_ = (CoachEvaluationPrivilegeBase)obj;
						nextEnableTs_ = other.nextEnableTs_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_006c:
					obj = obj2;
					playerCoachTowerEnablePrivilegeInfo = playerCoachTowerEnablePrivilegeInfo2;
					num = 2;
					continue;
				}
				this..ctor();
				privilegeId_ = other.privilegeId_;
				if (other.effect_ == null)
				{
					playerCoachTowerEnablePrivilegeInfo3 = this;
					num = 3;
				}
				else
				{
					playerCoachTowerEnablePrivilegeInfo3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public PlayerCoachTowerEnablePrivilegeInfo Clone()
		{
			return new PlayerCoachTowerEnablePrivilegeInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerCoachTowerEnablePrivilegeInfo)(this)).Equals((PlayerCoachTowerEnablePrivilegeInfo)(other as PlayerCoachTowerEnablePrivilegeInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerCoachTowerEnablePrivilegeInfo other)
		{
			int num = ((other == null) ? 3 : 6);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((other != this) ? 2 : 4);
					break;
				case 1:
					return (byte)(0) != 0;
				case 9:
					num = ((!object.Equals(((PlayerCoachTowerEnablePrivilegeInfo)(this)).Effect, ((PlayerCoachTowerEnablePrivilegeInfo)(other)).Effect)) ? 8 : 0);
					break;
				case 4:
					return (byte)(1) != 0;
				case 5:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((PlayerCoachTowerEnablePrivilegeInfo)(this)).PrivilegeId != ((PlayerCoachTowerEnablePrivilegeInfo)(other)).PrivilegeId) ? 5 : 9);
					break;
				case 0:
					num = ((((PlayerCoachTowerEnablePrivilegeInfo)(this)).NextEnableTs == ((PlayerCoachTowerEnablePrivilegeInfo)(other)).NextEnableTs) ? 7 : 1);
					break;
				case 7:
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
				case 3:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 7:
					if (((PlayerCoachTowerEnablePrivilegeInfo)(this)).NextEnableTs != 0L)
					{
						num = 2;
						continue;
					}
					goto IL_004e;
				case 5:
					num2 ^= ((PlayerCoachTowerEnablePrivilegeInfo)(this)).Effect.GetHashCode();
					goto IL_0046;
				case 0:
					num2 = ExprUtility.Xor((num2), (((PlayerCoachTowerEnablePrivilegeInfo)(this)).PrivilegeId.GetHashCode()));
					goto IL_00ca;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((PlayerCoachTowerEnablePrivilegeInfo)(this)).PrivilegeId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00ca;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((PlayerCoachTowerEnablePrivilegeInfo)(this)).NextEnableTs.GetHashCode()));
					goto IL_004e;
				case 1:
					{
						if (effect_ != null)
						{
							num = 5;
							continue;
						}
						goto IL_0046;
					}
					IL_004e:
					num = 3;
					continue;
					IL_00ca:
					num = 1;
					continue;
					IL_0046:
					num = 7;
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
						goto __obf_state_277_default;
			__obf_state_277_7:
				if (((PlayerCoachTowerEnablePrivilegeInfo)(this)).NextEnableTs != 0L)
				{
					goto __obf_state_277_0;
				}
				goto IL_005f;
			__obf_state_277_5:
				if (_unknownFields != null)
				{
					goto __obf_state_277_2;
				}
				return;
			__obf_state_277_default:
				if (((PlayerCoachTowerEnablePrivilegeInfo)(this)).PrivilegeId != 0)
				{
					goto __obf_state_277_6;
				}
				goto IL_0117;
			__obf_state_277_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((PlayerCoachTowerEnablePrivilegeInfo)(this)).Effect));
				goto IL_0122;
			__obf_state_277_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCoachTowerEnablePrivilegeInfo)(this)).PrivilegeId));
				goto IL_0117;
			__obf_state_277_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((PlayerCoachTowerEnablePrivilegeInfo)(this)).NextEnableTs));
				goto IL_005f;
			__obf_state_277_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_277_1:
				{
					if (effect_ != null)
					{
						goto __obf_state_277_4;
					}
					goto IL_0122;
				}
			IL_005f:
				goto __obf_state_277_5;
			IL_0122:
				goto __obf_state_277_7;
			IL_0117:
				goto __obf_state_277_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (((PlayerCoachTowerEnablePrivilegeInfo)(this)).PrivilegeId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00fa;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PlayerCoachTowerEnablePrivilegeInfo)(this)).PrivilegeId))));
					goto IL_00fa;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((PlayerCoachTowerEnablePrivilegeInfo)(this)).NextEnableTs));
					goto IL_00da;
				case 3:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 4:
					if (effect_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0086;
				case 6:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((PlayerCoachTowerEnablePrivilegeInfo)(this)).Effect));
					goto IL_0086;
				case 2:
					{
						if (((PlayerCoachTowerEnablePrivilegeInfo)(this)).NextEnableTs != 0L)
						{
							num = 5;
							continue;
						}
						goto IL_00da;
					}
					IL_0086:
					num = 2;
					continue;
					IL_00fa:
					num = 4;
					continue;
					IL_00da:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerCoachTowerEnablePrivilegeInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_278_default;
			__obf_state_278_4:
				((PlayerCoachTowerEnablePrivilegeInfo)(this)).Effect = (CoachEvaluationPrivilegeBase)(new CoachEvaluationPrivilegeBase());
				goto IL_009a;
			__obf_state_278_1:
				((CoachEvaluationPrivilegeBase)(((PlayerCoachTowerEnablePrivilegeInfo)(this)).Effect)).MergeFrom((CoachEvaluationPrivilegeBase)(((PlayerCoachTowerEnablePrivilegeInfo)(other)).Effect));
				goto IL_00d4;
			__obf_state_278_0:
				if (((PlayerCoachTowerEnablePrivilegeInfo)(other)).NextEnableTs != 0L)
				{
					goto __obf_state_278_6;
				}
				goto IL_00b4;
			__obf_state_278_default:
				if (((PlayerCoachTowerEnablePrivilegeInfo)(other)).PrivilegeId != 0)
				{
					goto __obf_state_278_8;
				}
				goto IL_00bf;
			__obf_state_278_2:
				if (effect_ == null)
				{
					goto __obf_state_278_4;
				}
				goto IL_009a;
			__obf_state_278_5:
				if (other.effect_ != null)
				{
					goto __obf_state_278_2;
				}
				goto IL_00d4;
			__obf_state_278_6:
				((PlayerCoachTowerEnablePrivilegeInfo)(this)).NextEnableTs = (((PlayerCoachTowerEnablePrivilegeInfo)(other)).NextEnableTs);
				goto IL_00b4;
			__obf_state_278_8:
				((PlayerCoachTowerEnablePrivilegeInfo)(this)).PrivilegeId = (((PlayerCoachTowerEnablePrivilegeInfo)(other)).PrivilegeId);
				goto IL_00bf;
			__obf_state_278_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00d4:
				goto __obf_state_278_0;
			IL_00bf:
				goto __obf_state_278_5;
			IL_009a:
				goto __obf_state_278_1;
			IL_00b4:
				goto __obf_state_278_3;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 3:
						((PlayerCoachTowerEnablePrivilegeInfo)(this)).PrivilegeId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((PlayerCoachTowerEnablePrivilegeInfo)(this)).NextEnableTs = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 4:
						((PlayerCoachTowerEnablePrivilegeInfo)(this)).Effect = (CoachEvaluationPrivilegeBase)(new CoachEvaluationPrivilegeBase());
						goto IL_007e;
					case 0:
						num = ((num2 != (uint)(24)) ? 2 : 6);
						continue;
					case 8:
						if (effect_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_007e;
					default:
						num = ((num2 == (uint)8) ? 3 : 5);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 9;
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((PlayerCoachTowerEnablePrivilegeInfo)(this)).Effect));
						break;
					case 5:
						{
							num = ((num2 == (uint)18) ? 8 : 0);
							continue;
						}
						IL_007e:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
