namespace Vcm.Protocol
{
	public sealed class ZoneStoryArchiveScriptUnlockInfoReq : IMessage<ZoneStoryArchiveScriptUnlockInfoReq>, IMessage, IEquatable<ZoneStoryArchiveScriptUnlockInfoReq>, IDeepCloneable<ZoneStoryArchiveScriptUnlockInfoReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneStoryArchiveScriptUnlockInfoReq> _parser = new MessageParser<ZoneStoryArchiveScriptUnlockInfoReq>(() => new ZoneStoryArchiveScriptUnlockInfoReq());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneStoryArchiveScriptUnlockInfoReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleStoryArchiveReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneStoryArchiveScriptUnlockInfoReq.Descriptor;

		[DebuggerNonUserCode]
		public int IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchiveScriptUnlockInfoReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchiveScriptUnlockInfoReq(ZoneStoryArchiveScriptUnlockInfoReq other)
			: this()
		{
			ipId_ = other.ipId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchiveScriptUnlockInfoReq Clone()
		{
			return new ZoneStoryArchiveScriptUnlockInfoReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneStoryArchiveScriptUnlockInfoReq)(this)).Equals((ZoneStoryArchiveScriptUnlockInfoReq)(other as ZoneStoryArchiveScriptUnlockInfoReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneStoryArchiveScriptUnlockInfoReq other)
		{
			int num = ((other != null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other != this) ? 1 : 5);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(1) != 0;
				case 1:
					num = ((((ZoneStoryArchiveScriptUnlockInfoReq)(this)).IpId == ((ZoneStoryArchiveScriptUnlockInfoReq)(other)).IpId) ? 2 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 ^= ((ZoneStoryArchiveScriptUnlockInfoReq)(this)).IpId.GetHashCode();
					goto IL_003e;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((ZoneStoryArchiveScriptUnlockInfoReq)(this)).IpId != 0)
						{
							num = 2;
							continue;
						}
						goto IL_003e;
					}
					IL_003e:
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
						goto __obf_state_1114_default;
			__obf_state_1114_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneStoryArchiveScriptUnlockInfoReq)(this)).IpId));
				goto IL_001e;
			__obf_state_1114_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1114_3:
				if (_unknownFields != null)
				{
					goto __obf_state_1114_2;
				}
				return;
			__obf_state_1114_default:
				{
					if (((ZoneStoryArchiveScriptUnlockInfoReq)(this)).IpId != 0)
					{
						goto __obf_state_1114_0;
					}
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_1114_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneStoryArchiveScriptUnlockInfoReq)(this)).IpId));
					goto IL_001e;
				default:
					num2 = 0;
					if (((ZoneStoryArchiveScriptUnlockInfoReq)(this)).IpId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_001e:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneStoryArchiveScriptUnlockInfoReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1115_default;
			__obf_state_1115_0:
				((ZoneStoryArchiveScriptUnlockInfoReq)(this)).IpId = (((ZoneStoryArchiveScriptUnlockInfoReq)(other)).IpId);
				goto IL_0042;
			__obf_state_1115_default:
				if (((ZoneStoryArchiveScriptUnlockInfoReq)(other)).IpId != 0)
				{
					goto __obf_state_1115_0;
				}
				goto IL_0042;
			__obf_state_1115_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0042:
				goto __obf_state_1115_1;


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
						((ZoneStoryArchiveScriptUnlockInfoReq)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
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
					default:
						num = ((num2 == (uint)8) ? 1 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
