namespace Vcm.Protocol
{
	public sealed class ZoneRoomSetReadyReq : IMessage<ZoneRoomSetReadyReq>, IMessage, IEquatable<ZoneRoomSetReadyReq>, IDeepCloneable<ZoneRoomSetReadyReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneRoomSetReadyReq> _parser = new MessageParser<ZoneRoomSetReadyReq>(() => new ZoneRoomSetReadyReq());

		private UnknownFieldSet _unknownFields;

		public const int IsReadyFieldNumber = 1;

		private bool isReady_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneRoomSetReadyReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleRoomReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneRoomSetReadyReq.Descriptor;

		[DebuggerNonUserCode]
		public bool IsReady
		{
			get
			{
				return isReady_;
			}
			set
			{
				isReady_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneRoomSetReadyReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneRoomSetReadyReq(ZoneRoomSetReadyReq other)
			: this()
		{
			isReady_ = other.isReady_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneRoomSetReadyReq Clone()
		{
			return new ZoneRoomSetReadyReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneRoomSetReadyReq)(this)).Equals((ZoneRoomSetReadyReq)(other as ZoneRoomSetReadyReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneRoomSetReadyReq other)
		{
			int num = ((other != null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((((ZoneRoomSetReadyReq)(this)).IsReady == ((ZoneRoomSetReadyReq)(other)).IsReady) ? 0 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((other != this) ? 2 : 1);
					break;
				case 4:
					return (byte)(0) != 0;
				case 0:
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
				case 2:
					num2 ^= ((ZoneRoomSetReadyReq)(this)).IsReady.GetHashCode();
					goto IL_0073;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneRoomSetReadyReq)(this)).IsReady)
					{
						num = 2;
						continue;
					}
					goto IL_0073;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0073:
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
						goto __obf_state_1091_default;
			__obf_state_1091_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneRoomSetReadyReq)(this)).IsReady ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0058;
			__obf_state_1091_2:
				if (_unknownFields != null)
				{
					goto __obf_state_1091_1;
				}
				return;
			__obf_state_1091_default:
				if (((ZoneRoomSetReadyReq)(this)).IsReady)
				{
					goto __obf_state_1091_0;
				}
				goto IL_0058;
			__obf_state_1091_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0058:
				goto __obf_state_1091_2;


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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneRoomSetReadyReq)(this)).IsReady)
					{
						num = 0;
						continue;
					}
					goto IL_0044;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					{
						num2 += 2;
						goto IL_0044;
					}
					IL_0044:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneRoomSetReadyReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1092_default;
			__obf_state_1092_default:
				if (((ZoneRoomSetReadyReq)(other)).IsReady)
				{
					goto __obf_state_1092_2;
				}
				goto IL_0024;
			__obf_state_1092_2:
				((ZoneRoomSetReadyReq)(this)).IsReady = ((((ZoneRoomSetReadyReq)(other)).IsReady ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0024;
			__obf_state_1092_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_1092_0;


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
					case 0:
						((ZoneRoomSetReadyReq)(this)).IsReady = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
