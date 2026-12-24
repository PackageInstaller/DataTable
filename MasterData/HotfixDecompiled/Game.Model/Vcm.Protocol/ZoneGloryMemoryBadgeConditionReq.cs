namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemoryBadgeConditionReq : IMessage<ZoneGloryMemoryBadgeConditionReq>, IMessage, IEquatable<ZoneGloryMemoryBadgeConditionReq>, IDeepCloneable<ZoneGloryMemoryBadgeConditionReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGloryMemoryBadgeConditionReq> _parser = new MessageParser<ZoneGloryMemoryBadgeConditionReq>(() => new ZoneGloryMemoryBadgeConditionReq());

		private UnknownFieldSet _unknownFields;

		public const int BadgeIdFieldNumber = 1;

		private int badgeId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemoryBadgeConditionReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[0x7FE0CA88 ^ 2145438343];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemoryBadgeConditionReq.Descriptor;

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
		public ZoneGloryMemoryBadgeConditionReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryBadgeConditionReq(ZoneGloryMemoryBadgeConditionReq other)
			: this()
		{
			badgeId_ = other.badgeId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryBadgeConditionReq Clone()
		{
			return new ZoneGloryMemoryBadgeConditionReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemoryBadgeConditionReq)(this)).Equals((ZoneGloryMemoryBadgeConditionReq)(other as ZoneGloryMemoryBadgeConditionReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemoryBadgeConditionReq other)
		{
			int num = ((other == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other == this) ? 2 : 3);
					break;
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((((ZoneGloryMemoryBadgeConditionReq)(this)).BadgeId != ((ZoneGloryMemoryBadgeConditionReq)(other)).BadgeId) ? 5 : 4);
					break;
				case 5:
					return (byte)(0) != 0;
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
				case 0:
					num2 ^= ((ZoneGloryMemoryBadgeConditionReq)(this)).BadgeId.GetHashCode();
					goto IL_004e;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = 1;
						if (((ZoneGloryMemoryBadgeConditionReq)(this)).BadgeId != 0)
						{
							num = 0;
							continue;
						}
						goto IL_004e;
					}
					IL_004e:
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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryBadgeConditionReq)(this)).BadgeId));
					break;
				default:
					if (((ZoneGloryMemoryBadgeConditionReq)(this)).BadgeId != 0)
					{
						num = 2;
						continue;
					}
					break;
				}
				num = 3;
			}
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
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryBadgeConditionReq)(this)).BadgeId))));
					goto IL_003f;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneGloryMemoryBadgeConditionReq)(this)).BadgeId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_003f;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_003f:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemoryBadgeConditionReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_914_default;
			__obf_state_914_default:
				if (((ZoneGloryMemoryBadgeConditionReq)(other)).BadgeId != 0)
				{
					goto __obf_state_914_2;
				}
				goto IL_0041;
			__obf_state_914_2:
				((ZoneGloryMemoryBadgeConditionReq)(this)).BadgeId = (((ZoneGloryMemoryBadgeConditionReq)(other)).BadgeId);
				goto IL_0041;
			__obf_state_914_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0041:
				goto __obf_state_914_0;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						((ZoneGloryMemoryBadgeConditionReq)(this)).BadgeId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
