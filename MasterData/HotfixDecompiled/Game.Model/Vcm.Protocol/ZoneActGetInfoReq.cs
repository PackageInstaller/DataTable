namespace Vcm.Protocol
{
	public sealed class ZoneActGetInfoReq : IMessage<ZoneActGetInfoReq>, IMessage, IEquatable<ZoneActGetInfoReq>, IDeepCloneable<ZoneActGetInfoReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneActGetInfoReq> _parser = new MessageParser<ZoneActGetInfoReq>(() => new ZoneActGetInfoReq());

		private UnknownFieldSet _unknownFields;

		public const int ActIdFieldNumber = 1;

		private int actId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneActGetInfoReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneActGetInfoReq.Descriptor;

		[DebuggerNonUserCode]
		public int ActId
		{
			get
			{
				return actId_;
			}
			set
			{
				actId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneActGetInfoReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneActGetInfoReq(ZoneActGetInfoReq other)
			: this()
		{
			actId_ = other.actId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneActGetInfoReq Clone()
		{
			return new ZoneActGetInfoReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneActGetInfoReq)(this)).Equals((ZoneActGetInfoReq)(other as ZoneActGetInfoReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneActGetInfoReq other)
		{
			int num = ((other == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other == this) ? 0 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((((ZoneActGetInfoReq)(this)).ActId == ((ZoneActGetInfoReq)(other)).ActId) ? 4 : 5);
					break;
				case 0:
					return (byte)(1) != 0;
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
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					if (((ZoneActGetInfoReq)(this)).ActId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0051;
				case 2:
					num2 ^= ((ZoneActGetInfoReq)(this)).ActId.GetHashCode();
					goto IL_0051;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0051:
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
						goto __obf_state_339_default;
			__obf_state_339_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneActGetInfoReq)(this)).ActId));
				goto IL_005d;
			__obf_state_339_default:
				if (((ZoneActGetInfoReq)(this)).ActId != 0)
				{
					goto __obf_state_339_0;
				}
				goto IL_005d;
			__obf_state_339_1:
				if (_unknownFields != null)
				{
					goto __obf_state_339_2;
				}
				return;
			__obf_state_339_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_005d:
				goto __obf_state_339_1;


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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneActGetInfoReq)(this)).ActId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0042;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneActGetInfoReq)(this)).ActId))));
						goto IL_0042;
					}
					IL_0042:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneActGetInfoReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_340_default;
			__obf_state_340_default:
				if (((ZoneActGetInfoReq)(other)).ActId != 0)
				{
					goto __obf_state_340_0;
				}
				goto IL_0038;
			__obf_state_340_0:
				((ZoneActGetInfoReq)(this)).ActId = (((ZoneActGetInfoReq)(other)).ActId);
				goto IL_0038;
			__obf_state_340_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0038:
				goto __obf_state_340_1;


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
						((ZoneActGetInfoReq)(this)).ActId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 0 : 2);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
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
