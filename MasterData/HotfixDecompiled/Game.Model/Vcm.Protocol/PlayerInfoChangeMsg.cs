namespace Vcm.Protocol
{
	public sealed class PlayerInfoChangeMsg : IMessage<PlayerInfoChangeMsg>, IMessage, IEquatable<PlayerInfoChangeMsg>, IDeepCloneable<PlayerInfoChangeMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerInfoChangeMsg> _parser = new MessageParser<PlayerInfoChangeMsg>(() => new PlayerInfoChangeMsg());

		private UnknownFieldSet _unknownFields;

		private int _hasBits0;

		public const int NameFieldNumber = 1;

		private string name_;

		public const int LastPhysicalTimeFieldNumber = 2;

		private long lastPhysicalTime_;

		public const int PhysicalFieldNumber = 3;

		private long physical_;

		public const int MaxPhysicalFieldNumber = 17;

		private int maxPhysical_;

		[DebuggerNonUserCode]
		public static MessageParser<PlayerInfoChangeMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerInfoChangeMsg.Descriptor;

		[DebuggerNonUserCode]
		public string Name
		{
			get
			{
				int num = 0;
				object result = default;
				while (true)
				{
					string text;
					switch (num)
					{
					case 2:
						text = "";
						goto IL_003f;
					default:
						text = name_;
						if (text == null)
						{
							result = text;
							num = 2;
							break;
						}
						goto IL_003f;
					case 1:
						{
							return (string)result;
						}
						IL_003f:
						result = text;
						num = 1;
						break;
					}
				}
			}
			set
			{
				name_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public bool HasName => name_ != null;

		[DebuggerNonUserCode]
		public long LastPhysicalTime
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return lastPhysicalTime_;
					case 1:
						return 0;
					}
					num = ((ExprUtility.And((_hasBits0), (1)) == 0) ? 1 : 2);
				}
			}
			set
			{
				_hasBits0 |= 1;
				lastPhysicalTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasLastPhysicalTime => (uint)ExprUtility.And((_hasBits0), (1)) > (uint)(0);

		[DebuggerNonUserCode]
		public long Physical
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return physical_;
					case 0:
						return 0;
					}
					num = ((ExprUtility.And((_hasBits0), (2)) == 0) ? 0 : 2);
				}
			}
			set
			{
				_hasBits0 |= 2;
				physical_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasPhysical => (uint)(_hasBits0 & 2) > (uint)(0);

		[DebuggerNonUserCode]
		public int MaxPhysical
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return maxPhysical_;
					case 2:
						return ExprUtility.Multiply((-1691519837), (0));
					}
					num = (((_hasBits0 & ExprUtility.Add((2018297415), (-2018297411))) != 0) ? 1 : 2);
				}
			}
			set
			{
				_hasBits0 |= 4;
				maxPhysical_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasMaxPhysical => (uint)(_hasBits0 & (4)) > (uint)(0);

		[DebuggerNonUserCode]
		public PlayerInfoChangeMsg()
		{
		}

		[DebuggerNonUserCode]
		public PlayerInfoChangeMsg(PlayerInfoChangeMsg other)
			: this()
		{
			_hasBits0 = other._hasBits0;
			name_ = other.name_;
			lastPhysicalTime_ = other.lastPhysicalTime_;
			physical_ = other.physical_;
			maxPhysical_ = other.maxPhysical_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PlayerInfoChangeMsg Clone()
		{
			return new PlayerInfoChangeMsg(this);
		}

		[DebuggerNonUserCode]
		public void ClearName()
		{
			name_ = null;
		}

		[DebuggerNonUserCode]
		public void ClearLastPhysicalTime()
		{
			_hasBits0 &= -2;
		}

		[DebuggerNonUserCode]
		public void ClearPhysical()
		{
			_hasBits0 &= -3;
		}

		[DebuggerNonUserCode]
		public void ClearMaxPhysical()
		{
			_hasBits0 &= 0xF4B0474 ^ -256574577;
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerInfoChangeMsg)(this)).Equals((PlayerInfoChangeMsg)(other as PlayerInfoChangeMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerInfoChangeMsg other)
		{
			int num = ((other != null) ? 1 : 11);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((PlayerInfoChangeMsg)(this)).Name != ((PlayerInfoChangeMsg)(other)).Name) ? 3 : 7);
					break;
				case 10:
					num = ((((PlayerInfoChangeMsg)(this)).Physical == ((PlayerInfoChangeMsg)(other)).Physical) ? 8 : 0);
					break;
				case 3:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
					num = ((((PlayerInfoChangeMsg)(this)).MaxPhysical != ((PlayerInfoChangeMsg)(other)).MaxPhysical) ? 6 : 9);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((PlayerInfoChangeMsg)(this)).LastPhysicalTime != ((PlayerInfoChangeMsg)(other)).LastPhysicalTime) ? 5 : 10);
					break;
				case 6:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 4 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 ^= ((PlayerInfoChangeMsg)(this)).Name.GetHashCode();
					goto IL_0039;
				case 9:
					if (((PlayerInfoChangeMsg)(this)).HasLastPhysicalTime)
					{
						num = 4;
						continue;
					}
					goto IL_00ff;
				case 7:
					if (((PlayerInfoChangeMsg)(this)).HasPhysical)
					{
						num = 5;
						continue;
					}
					goto IL_00a1;
				case 8:
					if (((PlayerInfoChangeMsg)(this)).HasMaxPhysical)
					{
						num = 2;
						continue;
					}
					goto IL_005e;
				case 2:
					num2 ^= ((PlayerInfoChangeMsg)(this)).MaxPhysical.GetHashCode();
					goto IL_005e;
				case 5:
					num2 ^= ((PlayerInfoChangeMsg)(this)).Physical.GetHashCode();
					goto IL_00a1;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((PlayerInfoChangeMsg)(this)).HasName)
					{
						num = 6;
						continue;
					}
					goto IL_0039;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					{
						num2 ^= ((PlayerInfoChangeMsg)(this)).LastPhysicalTime.GetHashCode();
						goto IL_00ff;
					}
					IL_0039:
					num = 9;
					continue;
					IL_00ff:
					num = 7;
					continue;
					IL_005e:
					num = 3;
					continue;
					IL_00a1:
					num = 8;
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
						goto __obf_state_497_default;
			__obf_state_497_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((PlayerInfoChangeMsg)(this)).Name));
				goto IL_0067;
			__obf_state_497_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((PlayerInfoChangeMsg)(this)).Physical));
				goto IL_00f7;
			__obf_state_497_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(136))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerInfoChangeMsg)(this)).MaxPhysical));
				goto IL_00ec;
			__obf_state_497_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((PlayerInfoChangeMsg)(this)).LastPhysicalTime));
				goto IL_012a;
			__obf_state_497_2:
				if (((PlayerInfoChangeMsg)(this)).HasMaxPhysical)
				{
					goto __obf_state_497_3;
				}
				goto IL_00ec;
			__obf_state_497_0:
				if (((PlayerInfoChangeMsg)(this)).HasLastPhysicalTime)
				{
					goto __obf_state_497_6;
				}
				goto IL_012a;
			__obf_state_497_default:
				if (((PlayerInfoChangeMsg)(this)).HasName)
				{
					goto __obf_state_497_5;
				}
				goto IL_0067;
			__obf_state_497_9:
				if (_unknownFields != null)
				{
					goto __obf_state_497_1;
				}
				return;
			__obf_state_497_7:
				if (((PlayerInfoChangeMsg)(this)).HasPhysical)
				{
					goto __obf_state_497_4;
				}
				goto IL_00f7;
			__obf_state_497_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00ec:
				goto __obf_state_497_9;
			IL_00f7:
				goto __obf_state_497_2;
			IL_0067:
				goto __obf_state_497_0;
			IL_012a:
				goto __obf_state_497_7;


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
					if (((PlayerInfoChangeMsg)(this)).HasName)
					{
						num = 3;
						continue;
					}
					goto IL_0137;
				case 5:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 4:
					if (((PlayerInfoChangeMsg)(this)).HasPhysical)
					{
						num = 0;
						continue;
					}
					goto IL_009c;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt64Size((((PlayerInfoChangeMsg)(this)).LastPhysicalTime))))));
					goto IL_006c;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt64Size((((PlayerInfoChangeMsg)(this)).Physical))));
					goto IL_009c;
				case 9:
					if (((PlayerInfoChangeMsg)(this)).HasLastPhysicalTime)
					{
						num = 8;
						continue;
					}
					goto IL_006c;
				case 1:
					if (((PlayerInfoChangeMsg)(this)).HasMaxPhysical)
					{
						num = 2;
						continue;
					}
					goto IL_00e8;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((PlayerInfoChangeMsg)(this)).MaxPhysical));
					goto IL_00e8;
				case 3:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((PlayerInfoChangeMsg)(this)).Name));
						goto IL_0137;
					}
					IL_00e8:
					num = 5;
					continue;
					IL_0137:
					num = 9;
					continue;
					IL_006c:
					num = 4;
					continue;
					IL_009c:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerInfoChangeMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_498_default;
			__obf_state_498_default:
				if (((PlayerInfoChangeMsg)(other)).HasName)
				{
					goto __obf_state_498_4;
				}
				goto IL_003f;
			__obf_state_498_2:
				if (((PlayerInfoChangeMsg)(other)).HasPhysical)
				{
					goto __obf_state_498_6;
				}
				goto IL_00db;
			__obf_state_498_4:
				((PlayerInfoChangeMsg)(this)).Name = (string)(((PlayerInfoChangeMsg)(other)).Name);
				goto IL_003f;
			__obf_state_498_1:
				if (((PlayerInfoChangeMsg)(other)).HasMaxPhysical)
				{
					goto __obf_state_498_8;
				}
				goto IL_00e6;
			__obf_state_498_6:
				((PlayerInfoChangeMsg)(this)).Physical = (((PlayerInfoChangeMsg)(other)).Physical);
				goto IL_00db;
			__obf_state_498_8:
				((PlayerInfoChangeMsg)(this)).MaxPhysical = (((PlayerInfoChangeMsg)(other)).MaxPhysical);
				goto IL_00e6;
			__obf_state_498_3:
				((PlayerInfoChangeMsg)(this)).LastPhysicalTime = (((PlayerInfoChangeMsg)(other)).LastPhysicalTime);
				goto IL_0037;
			__obf_state_498_7:
				if (((PlayerInfoChangeMsg)(other)).HasLastPhysicalTime)
				{
					goto __obf_state_498_3;
				}
				goto IL_0037;
			__obf_state_498_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00db:
				goto __obf_state_498_1;
			IL_0037:
				goto __obf_state_498_2;
			IL_00e6:
				goto __obf_state_498_5;
			IL_003f:
				goto __obf_state_498_7;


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
					case 3:
						((PlayerInfoChangeMsg)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 4:
						if (num2 != (uint)(136))
						{
							goto IL_015e;
						}
						num = 9;
						continue;
					case 9:
						((PlayerInfoChangeMsg)(this)).MaxPhysical = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 == (uint)(24)) ? 1 : 4);
						continue;
					case 10:
						if (num2 != (uint)16)
						{
							goto IL_015e;
						}
						num = 7;
						continue;
					case 1:
						((PlayerInfoChangeMsg)(this)).Physical = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					default:
						num = ((num2 <= (uint)16) ? 8 : 0);
						continue;
					case 7:
						((PlayerInfoChangeMsg)(this)).LastPhysicalTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 8:
						num = ((num2 == (uint)(10)) ? 3 : 10);
						continue;
					case 6:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_015e:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
