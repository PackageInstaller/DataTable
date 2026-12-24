namespace Vcm.Protocol
{
	public sealed class ZoneLadderSetGloryMemoryReq : IMessage<ZoneLadderSetGloryMemoryReq>, IMessage, IEquatable<ZoneLadderSetGloryMemoryReq>, IDeepCloneable<ZoneLadderSetGloryMemoryReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneLadderSetGloryMemoryReq> _parser = new MessageParser<ZoneLadderSetGloryMemoryReq>(() => new ZoneLadderSetGloryMemoryReq());

		private UnknownFieldSet _unknownFields;

		public const int TeamIdFieldNumber = 1;

		private int teamId_;

		public const int SlotIdFieldNumber = 2;

		private int slotId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneLadderSetGloryMemoryReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleLadderReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneLadderSetGloryMemoryReq.Descriptor;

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
		public ZoneLadderSetGloryMemoryReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneLadderSetGloryMemoryReq(ZoneLadderSetGloryMemoryReq other)
			: this()
		{
			teamId_ = other.teamId_;
			slotId_ = other.slotId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneLadderSetGloryMemoryReq Clone()
		{
			return new ZoneLadderSetGloryMemoryReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneLadderSetGloryMemoryReq)(this)).Equals((ZoneLadderSetGloryMemoryReq)(other as ZoneLadderSetGloryMemoryReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneLadderSetGloryMemoryReq other)
		{
			int num = ((other != null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((ZoneLadderSetGloryMemoryReq)(this)).SlotId != ((ZoneLadderSetGloryMemoryReq)(other)).SlotId) ? 3 : 6);
					break;
				case 4:
					num = ((((ZoneLadderSetGloryMemoryReq)(this)).TeamId == ((ZoneLadderSetGloryMemoryReq)(other)).TeamId) ? 0 : 2);
					break;
				case 1:
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((other == this) ? 1 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
				case 0:
					num2 ^= ((ZoneLadderSetGloryMemoryReq)(this)).TeamId.GetHashCode();
					goto IL_0029;
				case 1:
					if (((ZoneLadderSetGloryMemoryReq)(this)).SlotId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0031;
				case 2:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 4:
					num2 ^= ((ZoneLadderSetGloryMemoryReq)(this)).SlotId.GetHashCode();
					goto IL_0031;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = 1;
						if (((ZoneLadderSetGloryMemoryReq)(this)).TeamId != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0029;
					}
					IL_0031:
					num = 2;
					continue;
					IL_0029:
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
						goto __obf_state_950_default;
			__obf_state_950_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneLadderSetGloryMemoryReq)(this)).TeamId));
				goto IL_0081;
			__obf_state_950_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_950_default:
				if (((ZoneLadderSetGloryMemoryReq)(this)).TeamId != 0)
				{
					goto __obf_state_950_2;
				}
				goto IL_0081;
			__obf_state_950_0:
				if (((ZoneLadderSetGloryMemoryReq)(this)).SlotId != 0)
				{
					goto __obf_state_950_5;
				}
				goto IL_0036;
			__obf_state_950_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneLadderSetGloryMemoryReq)(this)).SlotId));
				goto IL_0036;
			__obf_state_950_1:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_950_4;
					}
					return;
				}
			IL_0036:
				goto __obf_state_950_1;
			IL_0081:
				goto __obf_state_950_0;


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
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneLadderSetGloryMemoryReq)(this)).SlotId));
					goto IL_00b8;
				case 4:
					if (((ZoneLadderSetGloryMemoryReq)(this)).SlotId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00b8;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneLadderSetGloryMemoryReq)(this)).TeamId));
					goto IL_00c3;
				case 5:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneLadderSetGloryMemoryReq)(this)).TeamId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00c3;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 5;
							continue;
						}
						break;
					}
					IL_00b8:
					num = 1;
					continue;
					IL_00c3:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneLadderSetGloryMemoryReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_951_default;
			__obf_state_951_default:
				if (((ZoneLadderSetGloryMemoryReq)(other)).TeamId != 0)
				{
					goto __obf_state_951_3;
				}
				goto IL_0025;
			__obf_state_951_3:
				((ZoneLadderSetGloryMemoryReq)(this)).TeamId = (((ZoneLadderSetGloryMemoryReq)(other)).TeamId);
				goto IL_0025;
			__obf_state_951_2:
				if (((ZoneLadderSetGloryMemoryReq)(other)).SlotId != 0)
				{
					goto __obf_state_951_4;
				}
				goto IL_0080;
			__obf_state_951_4:
				((ZoneLadderSetGloryMemoryReq)(this)).SlotId = (((ZoneLadderSetGloryMemoryReq)(other)).SlotId);
				goto IL_0080;
			__obf_state_951_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0025:
				goto __obf_state_951_2;
			IL_0080:
				goto __obf_state_951_0;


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
						((ZoneLadderSetGloryMemoryReq)(this)).TeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 1);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 0:
						num = ((num2 == (uint)16) ? 5 : 2);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((ZoneLadderSetGloryMemoryReq)(this)).SlotId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
