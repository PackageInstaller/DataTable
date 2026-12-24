namespace Vcm.Protocol
{
	public sealed class ZoneAssistCardLevelInfoReq : IMessage<ZoneAssistCardLevelInfoReq>, IMessage, IEquatable<ZoneAssistCardLevelInfoReq>, IDeepCloneable<ZoneAssistCardLevelInfoReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAssistCardLevelInfoReq> _parser = new MessageParser<ZoneAssistCardLevelInfoReq>(() => new ZoneAssistCardLevelInfoReq());

		private UnknownFieldSet _unknownFields;

		public const int CardIdFieldNumber = 1;

		private int cardId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAssistCardLevelInfoReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleAssistCardReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAssistCardLevelInfoReq.Descriptor;

		[DebuggerNonUserCode]
		public int CardId
		{
			get
			{
				return cardId_;
			}
			set
			{
				cardId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardLevelInfoReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardLevelInfoReq(ZoneAssistCardLevelInfoReq other)
			: this()
		{
			cardId_ = other.cardId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardLevelInfoReq Clone()
		{
			return new ZoneAssistCardLevelInfoReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAssistCardLevelInfoReq)(this)).Equals((ZoneAssistCardLevelInfoReq)(other as ZoneAssistCardLevelInfoReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAssistCardLevelInfoReq other)
		{
			int num = ((other != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other == this) ? 1 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((((ZoneAssistCardLevelInfoReq)(this)).CardId != ((ZoneAssistCardLevelInfoReq)(other)).CardId) ? 5 : 3);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((ZoneAssistCardLevelInfoReq)(this)).CardId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0069;
				case 2:
					num2 ^= ((ZoneAssistCardLevelInfoReq)(this)).CardId.GetHashCode();
					goto IL_0069;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0069:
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
						goto __obf_state_465_default;
			__obf_state_465_0:
				if (_unknownFields != null)
				{
					goto __obf_state_465_3;
				}
				return;
			__obf_state_465_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAssistCardLevelInfoReq)(this)).CardId));
				goto IL_0028;
			__obf_state_465_default:
				if (((ZoneAssistCardLevelInfoReq)(this)).CardId != 0)
				{
					goto __obf_state_465_1;
				}
				goto IL_0028;
			__obf_state_465_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0028:
				goto __obf_state_465_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneAssistCardLevelInfoReq)(this)).CardId))));
					goto IL_0097;
				default:
					num2 = 0;
					if (((ZoneAssistCardLevelInfoReq)(this)).CardId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0097;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0097:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAssistCardLevelInfoReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_466_default;
			__obf_state_466_0:
				((ZoneAssistCardLevelInfoReq)(this)).CardId = (((ZoneAssistCardLevelInfoReq)(other)).CardId);
				goto IL_0039;
			__obf_state_466_default:
				if (((ZoneAssistCardLevelInfoReq)(other)).CardId != 0)
				{
					goto __obf_state_466_0;
				}
				goto IL_0039;
			__obf_state_466_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0039:
				goto __obf_state_466_1;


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
					default:
						num = ((num2 == (uint)8) ? 3 : 2);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 3:
						((ZoneAssistCardLevelInfoReq)(this)).CardId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
