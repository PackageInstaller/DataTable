namespace Vcm.Protocol
{
	public sealed class PveStartReqExtraParam : IMessage<PveStartReqExtraParam>, IMessage, IEquatable<PveStartReqExtraParam>, IDeepCloneable<PveStartReqExtraParam>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PveStartReqExtraParam> _parser = new MessageParser<PveStartReqExtraParam>(() => new PveStartReqExtraParam());

		private UnknownFieldSet _unknownFields;

		public const int TeamIdFieldNumber = 1;

		private int teamId_;

		public const int SlotIdFieldNumber = 2;

		private int slotId_;

		public const int NightBattleInstanceIdFieldNumber = 3;

		private int nightBattleInstanceId_;

		public const int VtuberIpIdFieldNumber = 4;

		private int vtuberIpId_;

		[DebuggerNonUserCode]
		public static MessageParser<PveStartReqExtraParam> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[52];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PveStartReqExtraParam.Descriptor;

		[DebuggerNonUserCode]
		public int TeamId
		{
			get
			{
				return teamId_;
			}
			set
			{
				teamId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SlotId
		{
			get
			{
				return slotId_;
			}
			set
			{
				slotId_ = value;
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
		public int VtuberIpId
		{
			get
			{
				return vtuberIpId_;
			}
			set
			{
				vtuberIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PveStartReqExtraParam()
		{
		}

		[DebuggerNonUserCode]
		public PveStartReqExtraParam(PveStartReqExtraParam other)
			: this()
		{
			teamId_ = other.teamId_;
			slotId_ = other.slotId_;
			nightBattleInstanceId_ = other.nightBattleInstanceId_;
			vtuberIpId_ = other.vtuberIpId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PveStartReqExtraParam Clone()
		{
			return new PveStartReqExtraParam(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PveStartReqExtraParam)(this)).Equals((PveStartReqExtraParam)(other as PveStartReqExtraParam));
		}

		[DebuggerNonUserCode]
		public bool Equals(PveStartReqExtraParam other)
		{
			int num = ((other != null) ? 0 : 6);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 1:
					num = ((((PveStartReqExtraParam)(this)).SlotId == ((PveStartReqExtraParam)(other)).SlotId) ? 9 : 4);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((other == this) ? 10 : 3);
					break;
				case 3:
					num = ((((PveStartReqExtraParam)(this)).TeamId == ((PveStartReqExtraParam)(other)).TeamId) ? 1 : 7);
					break;
				case 11:
					num = ((((PveStartReqExtraParam)(this)).VtuberIpId == ((PveStartReqExtraParam)(other)).VtuberIpId) ? 8 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 10:
					return (byte)(1) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 9:
					num = ((((PveStartReqExtraParam)(this)).NightBattleInstanceId != ((PveStartReqExtraParam)(other)).NightBattleInstanceId) ? 2 : 11);
					break;
				case 8:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= ((PveStartReqExtraParam)(this)).TeamId.GetHashCode();
					goto IL_004e;
				case 7:
					if (((PveStartReqExtraParam)(this)).NightBattleInstanceId != 0)
					{
						num = 8;
						continue;
					}
					goto IL_008b;
				default:
					num2 = 1;
					if (((PveStartReqExtraParam)(this)).TeamId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_004e;
				case 8:
					num2 ^= ((PveStartReqExtraParam)(this)).NightBattleInstanceId.GetHashCode();
					goto IL_008b;
				case 0:
					num2 = ExprUtility.Xor((num2), (((PveStartReqExtraParam)(this)).VtuberIpId.GetHashCode()));
					goto IL_00a1;
				case 1:
					if (((PveStartReqExtraParam)(this)).SlotId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0065;
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 6:
					if (((PveStartReqExtraParam)(this)).VtuberIpId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00a1;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					{
						num2 ^= ((PveStartReqExtraParam)(this)).SlotId.GetHashCode();
						goto IL_0065;
					}
					IL_004e:
					num = 1;
					continue;
					IL_008b:
					num = 6;
					continue;
					IL_0065:
					num = 7;
					continue;
					IL_00a1:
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
						goto __obf_state_124_default;
			__obf_state_124_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveStartReqExtraParam)(this)).NightBattleInstanceId));
				goto IL_0126;
			__obf_state_124_5:
				if (_unknownFields != null)
				{
					goto __obf_state_124_1;
				}
				return;
			__obf_state_124_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveStartReqExtraParam)(this)).SlotId));
				goto IL_0167;
			__obf_state_124_default:
				if (((PveStartReqExtraParam)(this)).TeamId != 0)
				{
					goto __obf_state_124_3;
				}
				goto IL_0070;
			__obf_state_124_4:
				if (((PveStartReqExtraParam)(this)).VtuberIpId != 0)
				{
					goto __obf_state_124_0;
				}
				goto IL_00cd;
			__obf_state_124_9:
				if (((PveStartReqExtraParam)(this)).SlotId != 0)
				{
					goto __obf_state_124_6;
				}
				goto IL_0167;
			__obf_state_124_7:
				if (((PveStartReqExtraParam)(this)).NightBattleInstanceId != 0)
				{
					goto __obf_state_124_8;
				}
				goto IL_0126;
			__obf_state_124_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveStartReqExtraParam)(this)).TeamId));
				goto IL_0070;
			__obf_state_124_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_124_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveStartReqExtraParam)(this)).VtuberIpId));
					goto IL_00cd;
				}
			IL_0167:
				goto __obf_state_124_7;
			IL_0126:
				goto __obf_state_124_4;
			IL_00cd:
				goto __obf_state_124_5;
			IL_0070:
				goto __obf_state_124_9;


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
				case 4:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 9:
					if (((PveStartReqExtraParam)(this)).SlotId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00c1;
				case 3:
					if (((PveStartReqExtraParam)(this)).VtuberIpId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_014d;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PveStartReqExtraParam)(this)).TeamId));
					goto IL_01b9;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PveStartReqExtraParam)(this)).NightBattleInstanceId));
					goto IL_0041;
				case 0:
					if (((PveStartReqExtraParam)(this)).NightBattleInstanceId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0041;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PveStartReqExtraParam)(this)).VtuberIpId))));
					goto IL_014d;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((PveStartReqExtraParam)(this)).TeamId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01b9;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PveStartReqExtraParam)(this)).SlotId));
					goto IL_00c1;
				case 8:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_0041:
					num = 3;
					continue;
					IL_01b9:
					num = 9;
					continue;
					IL_00c1:
					num = 0;
					continue;
					IL_014d:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PveStartReqExtraParam other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_125_default;
			__obf_state_125_6:
				if (((PveStartReqExtraParam)(other)).SlotId != 0)
				{
					goto __obf_state_125_4;
				}
				goto IL_0126;
			__obf_state_125_5:
				((PveStartReqExtraParam)(this)).NightBattleInstanceId = (((PveStartReqExtraParam)(other)).NightBattleInstanceId);
				goto IL_0091;
			__obf_state_125_default:
				if (((PveStartReqExtraParam)(other)).TeamId != 0)
				{
					goto __obf_state_125_7;
				}
				goto IL_0131;
			__obf_state_125_7:
				((PveStartReqExtraParam)(this)).TeamId = (((PveStartReqExtraParam)(other)).TeamId);
				goto IL_0131;
			__obf_state_125_0:
				if (((PveStartReqExtraParam)(other)).VtuberIpId != 0)
				{
					goto __obf_state_125_8;
				}
				goto IL_0086;
			__obf_state_125_1:
				if (((PveStartReqExtraParam)(other)).NightBattleInstanceId != 0)
				{
					goto __obf_state_125_5;
				}
				goto IL_0091;
			__obf_state_125_4:
				((PveStartReqExtraParam)(this)).SlotId = (((PveStartReqExtraParam)(other)).SlotId);
				goto IL_0126;
			__obf_state_125_8:
				((PveStartReqExtraParam)(this)).VtuberIpId = (((PveStartReqExtraParam)(other)).VtuberIpId);
				goto IL_0086;
			__obf_state_125_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0091:
				goto __obf_state_125_0;
			IL_0086:
				goto __obf_state_125_2;
			IL_0126:
				goto __obf_state_125_1;
			IL_0131:
				goto __obf_state_125_6;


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
					case 2:
						((PveStartReqExtraParam)(this)).TeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					case 0:
						if (num2 != (uint)16)
						{
							goto IL_007b;
						}
						num = 9;
						continue;
					case 6:
						num = ((num2 == (uint)(24)) ? 10 : 5);
						continue;
					case 9:
						((PveStartReqExtraParam)(this)).SlotId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)16) ? 8 : 6);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 5:
						if (num2 == (uint)32)
						{
							num = 7;
							continue;
						}
						goto IL_007b;
					case 10:
						((PveStartReqExtraParam)(this)).NightBattleInstanceId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						{
							((PveStartReqExtraParam)(this)).VtuberIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_007b:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
