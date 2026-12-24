namespace Vcm.Protocol
{
	public sealed class ZoneAct3Input : IMessage<ZoneAct3Input>, IMessage, IEquatable<ZoneAct3Input>, IDeepCloneable<ZoneAct3Input>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAct3Input> _parser = new MessageParser<ZoneAct3Input>(() => new ZoneAct3Input());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAct3Input> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[32];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAct3Input.Descriptor;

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
		public ZoneAct3Input()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAct3Input(ZoneAct3Input other)
			: this()
		{
			ipId_ = other.ipId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneAct3Input Clone()
		{
			return new ZoneAct3Input(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAct3Input)(this)).Equals((ZoneAct3Input)(other as ZoneAct3Input));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAct3Input other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((other != this) ? 3 : 2);
					break;
				case 0:
					return (byte)(0) != 0;
				case 3:
					num = ((((ZoneAct3Input)(this)).IpId != ((ZoneAct3Input)(other)).IpId) ? 0 : 4);
					break;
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
				case 3:
					num2 ^= ((ZoneAct3Input)(this)).IpId.GetHashCode();
					goto IL_001e;
				default:
					num2 = 1;
					if (((ZoneAct3Input)(this)).IpId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_001e;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_001e:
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
						goto __obf_state_385_default;
			__obf_state_385_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct3Input)(this)).IpId));
				goto IL_001e;
			__obf_state_385_default:
				if (((ZoneAct3Input)(this)).IpId != 0)
				{
					goto __obf_state_385_3;
				}
				goto IL_001e;
			__obf_state_385_2:
				if (_unknownFields != null)
				{
					goto __obf_state_385_1;
				}
				return;
			__obf_state_385_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_001e:
				goto __obf_state_385_2;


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
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((ZoneAct3Input)(this)).IpId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0096;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneAct3Input)(this)).IpId));
					goto IL_0096;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0096:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAct3Input other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_386_default;
			__obf_state_386_default:
				if (((ZoneAct3Input)(other)).IpId != 0)
				{
					goto __obf_state_386_0;
				}
				goto IL_0030;
			__obf_state_386_0:
				((ZoneAct3Input)(this)).IpId = (((ZoneAct3Input)(other)).IpId);
				goto IL_0030;
			__obf_state_386_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0030:
				goto __obf_state_386_1;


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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 1 : 0);
						continue;
					case 0:
						((ZoneAct3Input)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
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
