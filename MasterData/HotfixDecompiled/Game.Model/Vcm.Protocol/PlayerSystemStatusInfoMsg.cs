namespace Vcm.Protocol
{
	public sealed class PlayerSystemStatusInfoMsg : IMessage<PlayerSystemStatusInfoMsg>, IMessage, IEquatable<PlayerSystemStatusInfoMsg>, IDeepCloneable<PlayerSystemStatusInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerSystemStatusInfoMsg> _parser = new MessageParser<PlayerSystemStatusInfoMsg>(() => new PlayerSystemStatusInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int SysIdFieldNumber = 1;

		private int sysId_;

		public const int IsOpenFieldNumber = 2;

		private int isOpen_;

		public const int IsUnlockFieldNumber = 3;

		private int isUnlock_;

		public const int StatusFieldNumber = 4;

		private int status_;

		[DebuggerNonUserCode]
		public static MessageParser<PlayerSystemStatusInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-808052565), (1334960931))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerSystemStatusInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public int SysId
		{
			get
			{
				return sysId_;
			}
			set
			{
				sysId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsOpen
		{
			get
			{
				return isOpen_;
			}
			set
			{
				isOpen_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsUnlock
		{
			get
			{
				return isUnlock_;
			}
			set
			{
				isUnlock_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Status
		{
			get
			{
				return status_;
			}
			set
			{
				status_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerSystemStatusInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public PlayerSystemStatusInfoMsg(PlayerSystemStatusInfoMsg other)
			: this()
		{
			sysId_ = other.sysId_;
			isOpen_ = other.isOpen_;
			isUnlock_ = other.isUnlock_;
			status_ = other.status_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PlayerSystemStatusInfoMsg Clone()
		{
			return new PlayerSystemStatusInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerSystemStatusInfoMsg)(this)).Equals((PlayerSystemStatusInfoMsg)(other as PlayerSystemStatusInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerSystemStatusInfoMsg other)
		{
			int num = ((other != null) ? 7 : 11);
			while (true)
			{
				switch (num)
				{
				case 10:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((((PlayerSystemStatusInfoMsg)(this)).IsUnlock != ((PlayerSystemStatusInfoMsg)(other)).IsUnlock) ? 10 : 4);
					break;
				case 5:
					num = ((((PlayerSystemStatusInfoMsg)(this)).IsOpen == ((PlayerSystemStatusInfoMsg)(other)).IsOpen) ? 2 : 0);
					break;
				case 7:
					num = ((other != this) ? 8 : 9);
					break;
				case 8:
					num = ((((PlayerSystemStatusInfoMsg)(this)).SysId == ((PlayerSystemStatusInfoMsg)(other)).SysId) ? 5 : 3);
					break;
				case 4:
					num = ((((PlayerSystemStatusInfoMsg)(this)).Status != ((PlayerSystemStatusInfoMsg)(other)).Status) ? 1 : 6);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)(1) != 0;
				case 6:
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
				case 5:
					if (((PlayerSystemStatusInfoMsg)(this)).IsOpen != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0053;
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 9:
					num2 ^= ((PlayerSystemStatusInfoMsg)(this)).SysId.GetHashCode();
					goto IL_010f;
				case 6:
					num2 ^= ((PlayerSystemStatusInfoMsg)(this)).Status.GetHashCode();
					goto IL_0076;
				case 2:
					num2 = ExprUtility.Xor((num2), (((PlayerSystemStatusInfoMsg)(this)).IsOpen.GetHashCode()));
					goto IL_0053;
				case 0:
					if (((PlayerSystemStatusInfoMsg)(this)).IsUnlock != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0170;
				case 8:
					if (((PlayerSystemStatusInfoMsg)(this)).Status != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0076;
				default:
					num2 = 1;
					if (((PlayerSystemStatusInfoMsg)(this)).SysId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_010f;
				case 4:
					{
						num2 ^= ((PlayerSystemStatusInfoMsg)(this)).IsUnlock.GetHashCode();
						goto IL_0170;
					}
					IL_0053:
					num = 0;
					continue;
					IL_0170:
					num = 8;
					continue;
					IL_0076:
					num = 1;
					continue;
					IL_010f:
					num = 5;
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
						goto __obf_state_197_default;
			__obf_state_197_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerSystemStatusInfoMsg)(this)).IsUnlock));
				goto IL_00b6;
			__obf_state_197_6:
				if (_unknownFields != null)
				{
					goto __obf_state_197_3;
				}
				return;
			__obf_state_197_2:
				if (((PlayerSystemStatusInfoMsg)(this)).IsOpen != 0)
				{
					goto __obf_state_197_0;
				}
				goto IL_01a7;
			__obf_state_197_8:
				if (((PlayerSystemStatusInfoMsg)(this)).IsUnlock != 0)
				{
					goto __obf_state_197_9;
				}
				goto IL_00b6;
			__obf_state_197_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerSystemStatusInfoMsg)(this)).IsOpen));
				goto IL_01a7;
			__obf_state_197_default:
				if (((PlayerSystemStatusInfoMsg)(this)).SysId != 0)
				{
					goto __obf_state_197_7;
				}
				goto IL_0171;
			__obf_state_197_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_197_1:
				if (((PlayerSystemStatusInfoMsg)(this)).Status != 0)
				{
					goto __obf_state_197_4;
				}
				goto IL_0111;
			__obf_state_197_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerSystemStatusInfoMsg)(this)).SysId));
				goto IL_0171;
			__obf_state_197_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerSystemStatusInfoMsg)(this)).Status));
					goto IL_0111;
				}
			IL_01a7:
				goto __obf_state_197_8;
			IL_0111:
				goto __obf_state_197_6;
			IL_0171:
				goto __obf_state_197_2;
			IL_00b6:
				goto __obf_state_197_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((PlayerSystemStatusInfoMsg)(this)).IsOpen != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0039;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PlayerSystemStatusInfoMsg)(this)).Status))));
					goto IL_0153;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PlayerSystemStatusInfoMsg)(this)).IsOpen));
					goto IL_0039;
				case 5:
					if (((PlayerSystemStatusInfoMsg)(this)).IsUnlock != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01c5;
				case 8:
					if (((PlayerSystemStatusInfoMsg)(this)).Status != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0153;
				case 2:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 9:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PlayerSystemStatusInfoMsg)(this)).SysId))));
					goto IL_0063;
				default:
					num2 = 0;
					if (((PlayerSystemStatusInfoMsg)(this)).SysId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0063;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((PlayerSystemStatusInfoMsg)(this)).IsUnlock));
						goto IL_01c5;
					}
					IL_0063:
					num = 1;
					continue;
					IL_0153:
					num = 2;
					continue;
					IL_0039:
					num = 5;
					continue;
					IL_01c5:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerSystemStatusInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_198_default;
			__obf_state_198_3:
				if (((PlayerSystemStatusInfoMsg)(other)).IsUnlock != 0)
				{
					goto __obf_state_198_2;
				}
				goto IL_0049;
			__obf_state_198_2:
				((PlayerSystemStatusInfoMsg)(this)).IsUnlock = (((PlayerSystemStatusInfoMsg)(other)).IsUnlock);
				goto IL_0049;
			__obf_state_198_1:
				((PlayerSystemStatusInfoMsg)(this)).SysId = (((PlayerSystemStatusInfoMsg)(other)).SysId);
				goto IL_0059;
			__obf_state_198_8:
				if (((PlayerSystemStatusInfoMsg)(other)).Status != 0)
				{
					goto __obf_state_198_0;
				}
				goto IL_0079;
			__obf_state_198_0:
				((PlayerSystemStatusInfoMsg)(this)).Status = (((PlayerSystemStatusInfoMsg)(other)).Status);
				goto IL_0079;
			__obf_state_198_6:
				if (((PlayerSystemStatusInfoMsg)(other)).IsOpen != 0)
				{
					goto __obf_state_198_4;
				}
				goto IL_00aa;
			__obf_state_198_default:
				if (((PlayerSystemStatusInfoMsg)(other)).SysId != 0)
				{
					goto __obf_state_198_1;
				}
				goto IL_0059;
			__obf_state_198_4:
				((PlayerSystemStatusInfoMsg)(this)).IsOpen = (((PlayerSystemStatusInfoMsg)(other)).IsOpen);
				goto IL_00aa;
			__obf_state_198_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00aa:
				goto __obf_state_198_3;
			IL_0049:
				goto __obf_state_198_8;
			IL_0079:
				goto __obf_state_198_7;
			IL_0059:
				goto __obf_state_198_6;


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
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 10;
						continue;
					case 4:
						if (num2 != (uint)16)
						{
							goto IL_0111;
						}
						num = 0;
						continue;
					case 2:
						num = ((num2 != (uint)8) ? 4 : 5);
						continue;
					case 5:
						((PlayerSystemStatusInfoMsg)(this)).SysId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 7 : 9);
						continue;
					default:
						num = ((num2 <= (uint)16) ? 2 : 6);
						continue;
					case 0:
						((PlayerSystemStatusInfoMsg)(this)).IsOpen = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if (num2 != (uint)32)
						{
							goto IL_0111;
						}
						num = 8;
						continue;
					case 8:
						((PlayerSystemStatusInfoMsg)(this)).Status = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((PlayerSystemStatusInfoMsg)(this)).IsUnlock = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0111:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
