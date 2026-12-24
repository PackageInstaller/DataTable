namespace Vcm.Protocol
{
	public sealed class ZoneFightPvpStartMatchReq : IMessage<ZoneFightPvpStartMatchReq>, IMessage, IEquatable<ZoneFightPvpStartMatchReq>, IDeepCloneable<ZoneFightPvpStartMatchReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneFightPvpStartMatchReq> _parser = new MessageParser<ZoneFightPvpStartMatchReq>(() => new ZoneFightPvpStartMatchReq());

		private UnknownFieldSet _unknownFields;

		public const int FightTypeFieldNumber = 1;

		private int fightType_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPvpStartMatchReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePvpReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPvpStartMatchReq.Descriptor;

		[DebuggerNonUserCode]
		public int FightType
		{
			get
			{
				return fightType_;
			}
			set
			{
				fightType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpStartMatchReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpStartMatchReq(ZoneFightPvpStartMatchReq other)
			: this()
		{
			fightType_ = other.fightType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpStartMatchReq Clone()
		{
			return new ZoneFightPvpStartMatchReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPvpStartMatchReq)(this)).Equals((ZoneFightPvpStartMatchReq)(other as ZoneFightPvpStartMatchReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPvpStartMatchReq other)
		{
			int num = ((other == null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((ZoneFightPvpStartMatchReq)(this)).FightType != ((ZoneFightPvpStartMatchReq)(other)).FightType) ? 2 : 4);
					break;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = ((other != this) ? 1 : 0);
					break;
				case 2:
					return (byte)(0) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= ((ZoneFightPvpStartMatchReq)(this)).FightType.GetHashCode();
					goto IL_0083;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = 1;
						if (((ZoneFightPvpStartMatchReq)(this)).FightType != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0083;
					}
					IL_0083:
					num = 0;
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPvpStartMatchReq)(this)).FightType));
					break;
				default:
					if (((ZoneFightPvpStartMatchReq)(this)).FightType != 0)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 2;
			}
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
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneFightPvpStartMatchReq)(this)).FightType))));
					goto IL_00a6;
				default:
					num2 = 0;
					if (((ZoneFightPvpStartMatchReq)(this)).FightType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00a6;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00a6:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPvpStartMatchReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1057_default;
			__obf_state_1057_default:
				if (((ZoneFightPvpStartMatchReq)(other)).FightType != 0)
				{
					goto __obf_state_1057_1;
				}
				goto IL_0051;
			__obf_state_1057_1:
				((ZoneFightPvpStartMatchReq)(this)).FightType = (((ZoneFightPvpStartMatchReq)(other)).FightType);
				goto IL_0051;
			__obf_state_1057_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0051:
				goto __obf_state_1057_2;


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
					case 0:
						((ZoneFightPvpStartMatchReq)(this)).FightType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)8) ? 0 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
