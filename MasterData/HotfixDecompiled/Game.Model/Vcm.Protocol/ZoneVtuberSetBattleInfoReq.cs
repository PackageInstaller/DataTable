namespace Vcm.Protocol
{
	public sealed class ZoneVtuberSetBattleInfoReq : IMessage<ZoneVtuberSetBattleInfoReq>, IMessage, IEquatable<ZoneVtuberSetBattleInfoReq>, IDeepCloneable<ZoneVtuberSetBattleInfoReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneVtuberSetBattleInfoReq> _parser = new MessageParser<ZoneVtuberSetBattleInfoReq>(() => new ZoneVtuberSetBattleInfoReq());

		private UnknownFieldSet _unknownFields;

		public const int VtuberIpIdFieldNumber = 1;

		private int vtuberIpId_;

		public const int BattleIdFieldNumber = 2;

		private int battleId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneVtuberSetBattleInfoReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleVtuberReflection.Descriptor)).MessageTypes[16];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneVtuberSetBattleInfoReq.Descriptor;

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
		public int BattleId
		{
			get
			{
				return battleId_;
			}
			set
			{
				battleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneVtuberSetBattleInfoReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneVtuberSetBattleInfoReq(ZoneVtuberSetBattleInfoReq other)
			: this()
		{
			vtuberIpId_ = other.vtuberIpId_;
			battleId_ = other.battleId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneVtuberSetBattleInfoReq Clone()
		{
			return new ZoneVtuberSetBattleInfoReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneVtuberSetBattleInfoReq)(this)).Equals((ZoneVtuberSetBattleInfoReq)(other as ZoneVtuberSetBattleInfoReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneVtuberSetBattleInfoReq other)
		{
			int num = ((other == null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((ZoneVtuberSetBattleInfoReq)(this)).VtuberIpId == ((ZoneVtuberSetBattleInfoReq)(other)).VtuberIpId) ? 2 : 1);
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((ZoneVtuberSetBattleInfoReq)(this)).BattleId == ((ZoneVtuberSetBattleInfoReq)(other)).BattleId) ? 6 : 3);
					break;
				case 5:
					num = ((other != this) ? 4 : 0);
					break;
				case 6:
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
				case 0:
					num2 ^= ((ZoneVtuberSetBattleInfoReq)(this)).VtuberIpId.GetHashCode();
					goto IL_003e;
				case 3:
					if (((ZoneVtuberSetBattleInfoReq)(this)).BattleId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_007f;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneVtuberSetBattleInfoReq)(this)).VtuberIpId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_003e;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					{
						num2 ^= ((ZoneVtuberSetBattleInfoReq)(this)).BattleId.GetHashCode();
						goto IL_007f;
					}
					IL_007f:
					num = 2;
					continue;
					IL_003e:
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
						goto __obf_state_1169_default;
			__obf_state_1169_3:
				if (((ZoneVtuberSetBattleInfoReq)(this)).BattleId != 0)
				{
					goto __obf_state_1169_0;
				}
				goto IL_00a8;
			__obf_state_1169_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1169_default:
				if (((ZoneVtuberSetBattleInfoReq)(this)).VtuberIpId != 0)
				{
					goto __obf_state_1169_2;
				}
				goto IL_0092;
			__obf_state_1169_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneVtuberSetBattleInfoReq)(this)).BattleId));
				goto IL_00a8;
			__obf_state_1169_4:
				if (_unknownFields != null)
				{
					goto __obf_state_1169_5;
				}
				return;
			__obf_state_1169_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneVtuberSetBattleInfoReq)(this)).VtuberIpId));
					goto IL_0092;
				}
			IL_00a8:
				goto __obf_state_1169_4;
			IL_0092:
				goto __obf_state_1169_3;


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
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					if (((ZoneVtuberSetBattleInfoReq)(this)).BattleId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0091;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneVtuberSetBattleInfoReq)(this)).BattleId));
					goto IL_0091;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneVtuberSetBattleInfoReq)(this)).VtuberIpId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0052;
				case 0:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneVtuberSetBattleInfoReq)(this)).VtuberIpId));
						goto IL_0052;
					}
					IL_0052:
					num = 3;
					continue;
					IL_0091:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneVtuberSetBattleInfoReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1170_default;
			__obf_state_1170_4:
				((ZoneVtuberSetBattleInfoReq)(this)).VtuberIpId = (((ZoneVtuberSetBattleInfoReq)(other)).VtuberIpId);
				goto IL_002c;
			__obf_state_1170_default:
				if (((ZoneVtuberSetBattleInfoReq)(other)).VtuberIpId != 0)
				{
					goto __obf_state_1170_4;
				}
				goto IL_002c;
			__obf_state_1170_3:
				if (((ZoneVtuberSetBattleInfoReq)(other)).BattleId != 0)
				{
					goto __obf_state_1170_0;
				}
				goto IL_0051;
			__obf_state_1170_0:
				((ZoneVtuberSetBattleInfoReq)(this)).BattleId = (((ZoneVtuberSetBattleInfoReq)(other)).BattleId);
				goto IL_0051;
			__obf_state_1170_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0051:
				goto __obf_state_1170_1;
			IL_002c:
				goto __obf_state_1170_3;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						((ZoneVtuberSetBattleInfoReq)(this)).VtuberIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 1);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 3:
						((ZoneVtuberSetBattleInfoReq)(this)).BattleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						num = ((num2 == (uint)16) ? 3 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
