namespace Cfg.Logiccondition
{
	public sealed class ConditionBattleMvpIpId : IMessage<ConditionBattleMvpIpId>, IMessage, IEquatable<ConditionBattleMvpIpId>, IDeepCloneable<ConditionBattleMvpIpId>, IBufferMessage
	{
		private static readonly MessageParser<ConditionBattleMvpIpId> _parser = new MessageParser<ConditionBattleMvpIpId>(() => new ConditionBattleMvpIpId());

		private UnknownFieldSet _unknownFields;

		public const int MvpOrSvpFieldNumber = 1;

		private int mvpOrSvp_;

		public const int BattleTypeFieldNumber = 2;

		private int battleType_;

		public const int IpIDFieldNumber = 3;

		private global::Cfg.IpCharacter.IPCharacterEnum ipID_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionBattleMvpIpId> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[33];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionBattleMvpIpId.Descriptor;

		[DebuggerNonUserCode]
		public int MvpOrSvp
		{
			get
			{
				return mvpOrSvp_;
			}
			set
			{
				mvpOrSvp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BattleType
		{
			get
			{
				return battleType_;
			}
			set
			{
				battleType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpID
		{
			get
			{
				return ipID_;
			}
			set
			{
				ipID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ConditionBattleMvpIpId()
		{
		}

		[DebuggerNonUserCode]
		public ConditionBattleMvpIpId(ConditionBattleMvpIpId other)
			: this()
		{
			mvpOrSvp_ = other.mvpOrSvp_;
			battleType_ = other.battleType_;
			ipID_ = other.ipID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionBattleMvpIpId Clone()
		{
			return new ConditionBattleMvpIpId(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).Equals((Cfg.Logiccondition.ConditionBattleMvpIpId)(other as ConditionBattleMvpIpId));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionBattleMvpIpId other)
		{
			int num = ((other == null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 9:
					num = ((((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).BattleType != ((Cfg.Logiccondition.ConditionBattleMvpIpId)(other)).BattleType) ? 6 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 5 : 0);
					break;
				case 0:
					num = ((((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).MvpOrSvp == ((Cfg.Logiccondition.ConditionBattleMvpIpId)(other)).MvpOrSvp) ? 9 : 1);
					break;
				case 5:
					return (byte)(1) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).IpID != ((Cfg.Logiccondition.ConditionBattleMvpIpId)(other)).IpID) ? 8 : 7);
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
					num2 ^= ((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).BattleType.GetHashCode();
					goto IL_00ab;
				case 5:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 2:
					num2 ^= ((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).MvpOrSvp.GetHashCode();
					goto IL_0132;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).IpID.GetHashCode()));
					goto IL_013d;
				case 7:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					if (((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 4;
						continue;
					}
					goto IL_013d;
				case 1:
					if (((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).BattleType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00ab;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).MvpOrSvp != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0132;
					}
					IL_00ab:
					num = 0;
					continue;
					IL_013d:
					num = 5;
					continue;
					IL_0132:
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
						goto __obf_state_786_default;
			__obf_state_786_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).BattleType));
				goto IL_010d;
			__obf_state_786_0:
				if (_unknownFields != null)
				{
					goto __obf_state_786_7;
				}
				return;
			__obf_state_786_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).MvpOrSvp));
				goto IL_00d2;
			__obf_state_786_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).IpID));
				goto IL_014c;
			__obf_state_786_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_786_5:
				if (((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_786_4;
				}
				goto IL_014c;
			__obf_state_786_2:
				if (((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).BattleType != 0)
				{
					goto __obf_state_786_3;
				}
				goto IL_010d;
			__obf_state_786_default:
				{
					if (((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).MvpOrSvp != 0)
					{
						goto __obf_state_786_1;
					}
					goto IL_00d2;
				}
			IL_010d:
				goto __obf_state_786_5;
			IL_014c:
				goto __obf_state_786_0;
			IL_00d2:
				goto __obf_state_786_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).BattleType));
					goto IL_0056;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).MvpOrSvp))))));
					goto IL_0046;
				case 4:
					if (((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).BattleType != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0056;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					if (((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 0;
						continue;
					}
					goto IL_013b;
				default:
					num2 = 0;
					if (((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).MvpOrSvp != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0046;
				case 0:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).IpID))));
						goto IL_013b;
					}
					IL_0056:
					num = 5;
					continue;
					IL_013b:
					num = 6;
					continue;
					IL_0046:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionBattleMvpIpId other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_787_default;
			__obf_state_787_6:
				((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Logiccondition.ConditionBattleMvpIpId)(other)).IpID);
				goto IL_00ab;
			__obf_state_787_default:
				if (((Cfg.Logiccondition.ConditionBattleMvpIpId)(other)).MvpOrSvp != 0)
				{
					goto __obf_state_787_3;
				}
				goto IL_007f;
			__obf_state_787_1:
				if (((Cfg.Logiccondition.ConditionBattleMvpIpId)(other)).BattleType != 0)
				{
					goto __obf_state_787_0;
				}
				goto IL_004c;
			__obf_state_787_0:
				((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).BattleType = (((Cfg.Logiccondition.ConditionBattleMvpIpId)(other)).BattleType);
				goto IL_004c;
			__obf_state_787_5:
				if (((Cfg.Logiccondition.ConditionBattleMvpIpId)(other)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_787_6;
				}
				goto IL_00ab;
			__obf_state_787_3:
				((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).MvpOrSvp = (((Cfg.Logiccondition.ConditionBattleMvpIpId)(other)).MvpOrSvp);
				goto IL_007f;
			__obf_state_787_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_007f:
				goto __obf_state_787_1;
			IL_004c:
				goto __obf_state_787_5;
			IL_00ab:
				goto __obf_state_787_2;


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
					case 5:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 6 : 3);
						continue;
					case 7:
						((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).BattleType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						num = ((num2 == (uint)16) ? 7 : 5);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 1);
						continue;
					case 1:
						((Cfg.Logiccondition.ConditionBattleMvpIpId)(this)).MvpOrSvp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
