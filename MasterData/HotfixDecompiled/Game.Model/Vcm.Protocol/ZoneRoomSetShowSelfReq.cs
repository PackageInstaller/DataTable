namespace Vcm.Protocol
{
	public sealed class ZoneRoomSetShowSelfReq : IMessage<ZoneRoomSetShowSelfReq>, IMessage, IEquatable<ZoneRoomSetShowSelfReq>, IDeepCloneable<ZoneRoomSetShowSelfReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneRoomSetShowSelfReq> _parser = new MessageParser<ZoneRoomSetShowSelfReq>(() => new ZoneRoomSetShowSelfReq());

		private UnknownFieldSet _unknownFields;

		public const int IsShowFieldNumber = 1;

		private bool isShow_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneRoomSetShowSelfReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleRoomReflection.Descriptor)).MessageTypes[12];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneRoomSetShowSelfReq.Descriptor;

		[DebuggerNonUserCode]
		public bool IsShow
		{
			get
			{
				return isShow_;
			}
			set
			{
				isShow_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneRoomSetShowSelfReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneRoomSetShowSelfReq(ZoneRoomSetShowSelfReq other)
			: this()
		{
			isShow_ = other.isShow_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneRoomSetShowSelfReq Clone()
		{
			return new ZoneRoomSetShowSelfReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneRoomSetShowSelfReq)(this)).Equals((ZoneRoomSetShowSelfReq)(other as ZoneRoomSetShowSelfReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneRoomSetShowSelfReq other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((ZoneRoomSetShowSelfReq)(this)).IsShow != ((ZoneRoomSetShowSelfReq)(other)).IsShow) ? 2 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 0 : 1);
					break;
				case 0:
					return (byte)(1) != 0;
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					num2 ^= ((ZoneRoomSetShowSelfReq)(this)).IsShow.GetHashCode();
					goto IL_0040;
				default:
					{
						num2 = 1;
						if (((ZoneRoomSetShowSelfReq)(this)).IsShow)
						{
							num = 0;
							continue;
						}
						goto IL_0040;
					}
					IL_0040:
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
						goto __obf_state_1099_default;
			__obf_state_1099_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1099_3:
				if (_unknownFields != null)
				{
					goto __obf_state_1099_2;
				}
				return;
			__obf_state_1099_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneRoomSetShowSelfReq)(this)).IsShow ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0039;
			__obf_state_1099_default:
				{
					if (((ZoneRoomSetShowSelfReq)(this)).IsShow)
					{
						goto __obf_state_1099_0;
					}
					goto IL_0039;
				}
			IL_0039:
				goto __obf_state_1099_3;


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
					num2 += 2;
					goto IL_0079;
				default:
					num2 = 0;
					if (((ZoneRoomSetShowSelfReq)(this)).IsShow)
					{
						num = 2;
						continue;
					}
					goto IL_0079;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0079:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneRoomSetShowSelfReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1100_default;
			__obf_state_1100_default:
				if (((ZoneRoomSetShowSelfReq)(other)).IsShow)
				{
					goto __obf_state_1100_2;
				}
				goto IL_0059;
			__obf_state_1100_2:
				((ZoneRoomSetShowSelfReq)(this)).IsShow = ((((ZoneRoomSetShowSelfReq)(other)).IsShow ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0059;
			__obf_state_1100_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_1100_1;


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
					default:
						num = ((num2 == (uint)8) ? 0 : 3);
						continue;
					case 0:
						((ZoneRoomSetShowSelfReq)(this)).IsShow = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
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
