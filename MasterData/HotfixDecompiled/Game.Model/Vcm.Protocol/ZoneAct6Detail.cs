namespace Vcm.Protocol
{
	public sealed class ZoneAct6Detail : IMessage<ZoneAct6Detail>, IMessage, IEquatable<ZoneAct6Detail>, IDeepCloneable<ZoneAct6Detail>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAct6Detail> _parser = new MessageParser<ZoneAct6Detail>(() => new ZoneAct6Detail());

		private UnknownFieldSet _unknownFields;

		public const int StoryBitFlagFieldNumber = 1;

		private ByteString storyBitFlag_ = ByteString.Empty;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAct6Detail> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[38];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAct6Detail.Descriptor;

		[DebuggerNonUserCode]
		public ByteString StoryBitFlag
		{
			get
			{
				return storyBitFlag_;
			}
			set
			{
				storyBitFlag_ = ProtoPreconditions.CheckNotNull((ByteString)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct6Detail()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAct6Detail(ZoneAct6Detail other)
			: this()
		{
			storyBitFlag_ = other.storyBitFlag_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneAct6Detail Clone()
		{
			return new ZoneAct6Detail(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAct6Detail)(this)).Equals((ZoneAct6Detail)(other as ZoneAct6Detail));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAct6Detail other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((ByteString)(((ZoneAct6Detail)(this)).StoryBitFlag) != (ByteString)(((ZoneAct6Detail)(other)).StoryBitFlag) ? 2 : 4);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 5 : 1);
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
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ByteString)(((ZoneAct6Detail)(this)).StoryBitFlag)).Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0055;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					{
						num2 ^= ((ZoneAct6Detail)(this)).StoryBitFlag.GetHashCode();
						goto IL_0055;
					}
					IL_0055:
					num = 2;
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
						goto __obf_state_396_default;
			__obf_state_396_default:
				if (((ByteString)(((ZoneAct6Detail)(this)).StoryBitFlag)).Length != 0)
				{
					goto __obf_state_396_2;
				}
				goto IL_0049;
			__obf_state_396_1:
				if (_unknownFields != null)
				{
					goto __obf_state_396_3;
				}
				return;
			__obf_state_396_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBytes((ByteString)(((ZoneAct6Detail)(this)).StoryBitFlag));
				goto IL_0049;
			__obf_state_396_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0049:
				goto __obf_state_396_1;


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
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeBytesSize((ByteString)(((ZoneAct6Detail)(this)).StoryBitFlag));
					goto IL_0048;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((ByteString)(((ZoneAct6Detail)(this)).StoryBitFlag)).Length != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0048;
					}
					IL_0048:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAct6Detail other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_397_default;
			__obf_state_397_default:
				if (((ByteString)(((ZoneAct6Detail)(other)).StoryBitFlag)).Length != 0)
				{
					goto __obf_state_397_2;
				}
				goto IL_001c;
			__obf_state_397_2:
				((ZoneAct6Detail)(this)).StoryBitFlag = (ByteString)(((ZoneAct6Detail)(other)).StoryBitFlag);
				goto IL_001c;
			__obf_state_397_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_397_1;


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
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)(10)) ? 3 : 1);
						continue;
					case 3:
						((ZoneAct6Detail)(this)).StoryBitFlag = (ByteString)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBytes());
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
