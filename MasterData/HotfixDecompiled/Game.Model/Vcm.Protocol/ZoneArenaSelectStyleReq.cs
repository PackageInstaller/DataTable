namespace Vcm.Protocol
{
	public sealed class ZoneArenaSelectStyleReq : IMessage<ZoneArenaSelectStyleReq>, IMessage, IEquatable<ZoneArenaSelectStyleReq>, IDeepCloneable<ZoneArenaSelectStyleReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneArenaSelectStyleReq> _parser = new MessageParser<ZoneArenaSelectStyleReq>(() => new ZoneArenaSelectStyleReq());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		public const int VtypeIdFieldNumber = 2;

		private int vtypeId_;

		public const int StyleIdFieldNumber = 3;

		private int styleId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaSelectStyleReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[13];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaSelectStyleReq.Descriptor;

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
		public int VtypeId
		{
			get
			{
				return vtypeId_;
			}
			set
			{
				vtypeId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StyleId
		{
			get
			{
				return styleId_;
			}
			set
			{
				styleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaSelectStyleReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneArenaSelectStyleReq(ZoneArenaSelectStyleReq other)
			: this()
		{
			ipId_ = other.ipId_;
			vtypeId_ = other.vtypeId_;
			styleId_ = other.styleId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneArenaSelectStyleReq Clone()
		{
			return new ZoneArenaSelectStyleReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaSelectStyleReq)(this)).Equals((ZoneArenaSelectStyleReq)(other as ZoneArenaSelectStyleReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaSelectStyleReq other)
		{
			int num = ((other != null) ? 5 : 9);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((ZoneArenaSelectStyleReq)(this)).StyleId == ((ZoneArenaSelectStyleReq)(other)).StyleId) ? 2 : 8);
					break;
				case 3:
					num = ((((ZoneArenaSelectStyleReq)(this)).VtypeId == ((ZoneArenaSelectStyleReq)(other)).VtypeId) ? 1 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 6:
					num = ((((ZoneArenaSelectStyleReq)(this)).IpId == ((ZoneArenaSelectStyleReq)(other)).IpId) ? 3 : 7);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = ((other != this) ? 6 : 4);
					break;
				case 2:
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
					if (((ZoneArenaSelectStyleReq)(this)).StyleId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_008c;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneArenaSelectStyleReq)(this)).IpId.GetHashCode()));
					goto IL_011b;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneArenaSelectStyleReq)(this)).IpId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_011b;
				case 5:
					num2 ^= ((ZoneArenaSelectStyleReq)(this)).StyleId.GetHashCode();
					goto IL_008c;
				case 4:
					num2 ^= ((ZoneArenaSelectStyleReq)(this)).VtypeId.GetHashCode();
					goto IL_0081;
				case 7:
					if (((ZoneArenaSelectStyleReq)(this)).VtypeId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0081;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_011b:
					num = 7;
					continue;
					IL_0081:
					num = 1;
					continue;
					IL_008c:
					num = 6;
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
						goto __obf_state_423_default;
			__obf_state_423_6:
				if (_unknownFields != null)
				{
					goto __obf_state_423_4;
				}
				return;
			__obf_state_423_7:
				if (((ZoneArenaSelectStyleReq)(this)).VtypeId != 0)
				{
					goto __obf_state_423_1;
				}
				goto IL_0058;
			__obf_state_423_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneArenaSelectStyleReq)(this)).IpId));
				goto IL_0139;
			__obf_state_423_3:
				if (((ZoneArenaSelectStyleReq)(this)).StyleId != 0)
				{
					goto __obf_state_423_0;
				}
				goto IL_009a;
			__obf_state_423_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneArenaSelectStyleReq)(this)).StyleId));
				goto IL_009a;
			__obf_state_423_default:
				if (((ZoneArenaSelectStyleReq)(this)).IpId != 0)
				{
					goto __obf_state_423_5;
				}
				goto IL_0139;
			__obf_state_423_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneArenaSelectStyleReq)(this)).VtypeId));
				goto IL_0058;
			__obf_state_423_4:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0058:
				goto __obf_state_423_3;
			IL_009a:
				goto __obf_state_423_6;
			IL_0139:
				goto __obf_state_423_7;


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
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneArenaSelectStyleReq)(this)).StyleId));
					goto IL_0031;
				case 3:
					if (((ZoneArenaSelectStyleReq)(this)).VtypeId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0039;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneArenaSelectStyleReq)(this)).VtypeId));
					goto IL_0039;
				default:
					num2 = 0;
					if (((ZoneArenaSelectStyleReq)(this)).IpId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00ae;
				case 2:
					if (((ZoneArenaSelectStyleReq)(this)).StyleId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0031;
				case 0:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneArenaSelectStyleReq)(this)).IpId));
						goto IL_00ae;
					}
					IL_0031:
					num = 7;
					continue;
					IL_00ae:
					num = 3;
					continue;
					IL_0039:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaSelectStyleReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_424_default;
			__obf_state_424_5:
				((ZoneArenaSelectStyleReq)(this)).IpId = (((ZoneArenaSelectStyleReq)(other)).IpId);
				goto IL_00e6;
			__obf_state_424_3:
				if (((ZoneArenaSelectStyleReq)(other)).VtypeId != 0)
				{
					goto __obf_state_424_0;
				}
				goto IL_00db;
			__obf_state_424_1:
				((ZoneArenaSelectStyleReq)(this)).StyleId = (((ZoneArenaSelectStyleReq)(other)).StyleId);
				goto IL_005a;
			__obf_state_424_4:
				if (((ZoneArenaSelectStyleReq)(other)).StyleId != 0)
				{
					goto __obf_state_424_1;
				}
				goto IL_005a;
			__obf_state_424_0:
				((ZoneArenaSelectStyleReq)(this)).VtypeId = (((ZoneArenaSelectStyleReq)(other)).VtypeId);
				goto IL_00db;
			__obf_state_424_default:
				if (((ZoneArenaSelectStyleReq)(other)).IpId != 0)
				{
					goto __obf_state_424_5;
				}
				goto IL_00e6;
			__obf_state_424_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00db:
				goto __obf_state_424_4;
			IL_005a:
				goto __obf_state_424_6;
			IL_00e6:
				goto __obf_state_424_3;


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
						((ZoneArenaSelectStyleReq)(this)).VtypeId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((ZoneArenaSelectStyleReq)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						((ZoneArenaSelectStyleReq)(this)).StyleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 != (uint)(24)) ? 2 : 6);
						continue;
					case 5:
						num = ((num2 != (uint)16) ? 7 : 1);
						continue;
					default:
						num = ((num2 != (uint)8) ? 5 : 4);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
