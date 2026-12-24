namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemoryBackgroundStoryReq : IMessage<ZoneGloryMemoryBackgroundStoryReq>, IMessage, IEquatable<ZoneGloryMemoryBackgroundStoryReq>, IDeepCloneable<ZoneGloryMemoryBackgroundStoryReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGloryMemoryBackgroundStoryReq> _parser = new MessageParser<ZoneGloryMemoryBackgroundStoryReq>(() => new ZoneGloryMemoryBackgroundStoryReq());

		private UnknownFieldSet _unknownFields;

		public const int TeamIdFieldNumber = 1;

		private int teamId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemoryBackgroundStoryReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[17];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemoryBackgroundStoryReq.Descriptor;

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
		public ZoneGloryMemoryBackgroundStoryReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryBackgroundStoryReq(ZoneGloryMemoryBackgroundStoryReq other)
			: this()
		{
			teamId_ = other.teamId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryBackgroundStoryReq Clone()
		{
			return new ZoneGloryMemoryBackgroundStoryReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemoryBackgroundStoryReq)(this)).Equals((ZoneGloryMemoryBackgroundStoryReq)(other as ZoneGloryMemoryBackgroundStoryReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemoryBackgroundStoryReq other)
		{
			int num = ((other == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other != this) ? 2 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 2:
					num = ((((ZoneGloryMemoryBackgroundStoryReq)(this)).TeamId != ((ZoneGloryMemoryBackgroundStoryReq)(other)).TeamId) ? 3 : 5);
					break;
				case 4:
					return (byte)(1) != 0;
				case 5:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneGloryMemoryBackgroundStoryReq)(this)).TeamId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0074;
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 ^= ((ZoneGloryMemoryBackgroundStoryReq)(this)).TeamId.GetHashCode();
					goto IL_0074;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0074:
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
						goto __obf_state_917_default;
			__obf_state_917_default:
				if (((ZoneGloryMemoryBackgroundStoryReq)(this)).TeamId != 0)
				{
					goto __obf_state_917_2;
				}
				goto IL_0082;
			__obf_state_917_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_917_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryBackgroundStoryReq)(this)).TeamId));
				goto IL_0082;
			__obf_state_917_1:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_917_3;
					}
					return;
				}
			IL_0082:
				goto __obf_state_917_1;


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
				default:
					num2 = 0;
					if (((ZoneGloryMemoryBackgroundStoryReq)(this)).TeamId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0094;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryBackgroundStoryReq)(this)).TeamId));
						goto IL_0094;
					}
					IL_0094:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemoryBackgroundStoryReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_918_default;
			__obf_state_918_default:
				if (((ZoneGloryMemoryBackgroundStoryReq)(other)).TeamId != 0)
				{
					goto __obf_state_918_1;
				}
				goto IL_001c;
			__obf_state_918_1:
				((ZoneGloryMemoryBackgroundStoryReq)(this)).TeamId = (((ZoneGloryMemoryBackgroundStoryReq)(other)).TeamId);
				goto IL_001c;
			__obf_state_918_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_918_2;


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
						num = ((num2 != (uint)8) ? 1 : 3);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 3:
						((ZoneGloryMemoryBackgroundStoryReq)(this)).TeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
