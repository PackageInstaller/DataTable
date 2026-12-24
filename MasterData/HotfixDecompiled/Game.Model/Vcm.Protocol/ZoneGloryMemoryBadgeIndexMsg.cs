namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemoryBadgeIndexMsg : IMessage<ZoneGloryMemoryBadgeIndexMsg>, IMessage, IEquatable<ZoneGloryMemoryBadgeIndexMsg>, IDeepCloneable<ZoneGloryMemoryBadgeIndexMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGloryMemoryBadgeIndexMsg> _parser = new MessageParser<ZoneGloryMemoryBadgeIndexMsg>(() => new ZoneGloryMemoryBadgeIndexMsg());

		private UnknownFieldSet _unknownFields;

		public const int BadgeIdFieldNumber = 1;

		private int badgeId_;

		public const int UnlockTimeFieldNumber = 2;

		private long unlockTime_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemoryBadgeIndexMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemoryBadgeIndexMsg.Descriptor;

		[DebuggerNonUserCode]
		public int BadgeId
		{
			get
			{
				return badgeId_;
			}
			set
			{
				badgeId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long UnlockTime
		{
			get
			{
				return unlockTime_;
			}
			set
			{
				unlockTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryBadgeIndexMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryBadgeIndexMsg(ZoneGloryMemoryBadgeIndexMsg other)
			: this()
		{
			badgeId_ = other.badgeId_;
			unlockTime_ = other.unlockTime_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryBadgeIndexMsg Clone()
		{
			return new ZoneGloryMemoryBadgeIndexMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemoryBadgeIndexMsg)(this)).Equals((ZoneGloryMemoryBadgeIndexMsg)(other as ZoneGloryMemoryBadgeIndexMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemoryBadgeIndexMsg other)
		{
			int num = ((other == null) ? 6 : 5);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other == this) ? 3 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((((ZoneGloryMemoryBadgeIndexMsg)(this)).UnlockTime != ((ZoneGloryMemoryBadgeIndexMsg)(other)).UnlockTime) ? 7 : 4);
					break;
				case 0:
					num = ((((ZoneGloryMemoryBadgeIndexMsg)(this)).BadgeId == ((ZoneGloryMemoryBadgeIndexMsg)(other)).BadgeId) ? 2 : 1);
					break;
				case 4:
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
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					if (((ZoneGloryMemoryBadgeIndexMsg)(this)).UnlockTime != 0L)
					{
						num = 0;
						continue;
					}
					goto IL_0071;
				case 0:
					num2 ^= ((ZoneGloryMemoryBadgeIndexMsg)(this)).UnlockTime.GetHashCode();
					goto IL_0071;
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneGloryMemoryBadgeIndexMsg)(this)).BadgeId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0079;
				case 5:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneGloryMemoryBadgeIndexMsg)(this)).BadgeId.GetHashCode()));
						goto IL_0079;
					}
					IL_0079:
					num = 3;
					continue;
					IL_0071:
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
						goto __obf_state_890_default;
			__obf_state_890_4:
				if (((ZoneGloryMemoryBadgeIndexMsg)(this)).UnlockTime != 0L)
				{
					goto __obf_state_890_5;
				}
				goto IL_0035;
			__obf_state_890_default:
				if (((ZoneGloryMemoryBadgeIndexMsg)(this)).BadgeId != 0)
				{
					goto __obf_state_890_2;
				}
				goto IL_003d;
			__obf_state_890_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryBadgeIndexMsg)(this)).BadgeId));
				goto IL_003d;
			__obf_state_890_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneGloryMemoryBadgeIndexMsg)(this)).UnlockTime));
				goto IL_0035;
			__obf_state_890_3:
				if (_unknownFields != null)
				{
					goto __obf_state_890_0;
				}
				return;
			__obf_state_890_0:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0035:
				goto __obf_state_890_3;
			IL_003d:
				goto __obf_state_890_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (((ZoneGloryMemoryBadgeIndexMsg)(this)).BadgeId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_002e;
				case 4:
					if (((ZoneGloryMemoryBadgeIndexMsg)(this)).UnlockTime != 0L)
					{
						num = 5;
						continue;
					}
					goto IL_0036;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryBadgeIndexMsg)(this)).BadgeId))));
					goto IL_002e;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt64Size((((ZoneGloryMemoryBadgeIndexMsg)(this)).UnlockTime))))));
						goto IL_0036;
					}
					IL_002e:
					num = 4;
					continue;
					IL_0036:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemoryBadgeIndexMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_891_default;
			__obf_state_891_4:
				if (((ZoneGloryMemoryBadgeIndexMsg)(other)).UnlockTime != 0L)
				{
					goto __obf_state_891_0;
				}
				goto IL_0038;
			__obf_state_891_0:
				((ZoneGloryMemoryBadgeIndexMsg)(this)).UnlockTime = (((ZoneGloryMemoryBadgeIndexMsg)(other)).UnlockTime);
				goto IL_0038;
			__obf_state_891_1:
				((ZoneGloryMemoryBadgeIndexMsg)(this)).BadgeId = (((ZoneGloryMemoryBadgeIndexMsg)(other)).BadgeId);
				goto IL_0089;
			__obf_state_891_default:
				if (((ZoneGloryMemoryBadgeIndexMsg)(other)).BadgeId != 0)
				{
					goto __obf_state_891_1;
				}
				goto IL_0089;
			__obf_state_891_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0038:
				goto __obf_state_891_2;
			IL_0089:
				goto __obf_state_891_4;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 1:
						((ZoneGloryMemoryBadgeIndexMsg)(this)).UnlockTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 0:
						((ZoneGloryMemoryBadgeIndexMsg)(this)).BadgeId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 != (uint)16) ? 5 : 1);
						continue;
					default:
						num = ((num2 == (uint)8) ? 0 : 2);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
