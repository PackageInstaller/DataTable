namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCellBoxSetReq : IMessage<ZoneCultivateCellBoxSetReq>, IMessage, IEquatable<ZoneCultivateCellBoxSetReq>, IDeepCloneable<ZoneCultivateCellBoxSetReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCellBoxSetReq> _parser = new MessageParser<ZoneCultivateCellBoxSetReq>(() => new ZoneCultivateCellBoxSetReq());

		private UnknownFieldSet _unknownFields;

		public const int InfoFieldNumber = 1;

		private CellBoxInfoMsg info_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCellBoxSetReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[87];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCellBoxSetReq.Descriptor;

		[DebuggerNonUserCode]
		public CellBoxInfoMsg Info
		{
			get
			{
				return info_;
			}
			set
			{
				info_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCellBoxSetReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCellBoxSetReq(ZoneCultivateCellBoxSetReq other)
		{
			int num = 2;
			ZoneCultivateCellBoxSetReq zoneCultivateCellBoxSetReq3 = default;
			ZoneCultivateCellBoxSetReq zoneCultivateCellBoxSetReq = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateCellBoxSetReq zoneCultivateCellBoxSetReq2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneCultivateCellBoxSetReq2 = zoneCultivateCellBoxSetReq3;
					obj2 = null;
					goto IL_0060;
				case 1:
					zoneCultivateCellBoxSetReq2 = zoneCultivateCellBoxSetReq3;
					obj2 = ((CellBoxInfoMsg)(other.info_)).Clone();
					goto IL_0060;
				case 0:
					{
						zoneCultivateCellBoxSetReq.info_ = (CellBoxInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCultivateCellBoxSetReq = zoneCultivateCellBoxSetReq2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.info_ == null)
				{
					zoneCultivateCellBoxSetReq3 = this;
					num = 3;
				}
				else
				{
					zoneCultivateCellBoxSetReq3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCellBoxSetReq Clone()
		{
			return new ZoneCultivateCellBoxSetReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCellBoxSetReq)(this)).Equals((ZoneCultivateCellBoxSetReq)(other as ZoneCultivateCellBoxSetReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCellBoxSetReq other)
		{
			int num = ((other == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(1) != 0;
				case 1:
					num = ((other != this) ? 3 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = (object.Equals(((ZoneCultivateCellBoxSetReq)(this)).Info, ((ZoneCultivateCellBoxSetReq)(other)).Info) ? 2 : 4);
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
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					num2 ^= ((ZoneCultivateCellBoxSetReq)(this)).Info.GetHashCode();
					goto IL_0030;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (info_ != null)
						{
							num = 0;
							continue;
						}
						goto IL_0030;
					}
					IL_0030:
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
						goto __obf_state_737_default;
			__obf_state_737_3:
				if (_unknownFields != null)
				{
					goto __obf_state_737_0;
				}
				return;
			__obf_state_737_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateCellBoxSetReq)(this)).Info));
				goto IL_0026;
			__obf_state_737_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_737_default:
				{
					if (info_ != null)
					{
						goto __obf_state_737_2;
					}
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_737_3;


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
				default:
					num2 = 0;
					if (info_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_001e;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateCellBoxSetReq)(this)).Info));
					goto IL_001e;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 0;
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
		public void MergeFrom(ZoneCultivateCellBoxSetReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_738_default;
			__obf_state_738_3:
				((CellBoxInfoMsg)(((ZoneCultivateCellBoxSetReq)(this)).Info)).MergeFrom((CellBoxInfoMsg)(((ZoneCultivateCellBoxSetReq)(other)).Info));
				goto IL_002d;
			__obf_state_738_0:
				if (info_ == null)
				{
					goto __obf_state_738_4;
				}
				goto IL_0025;
			__obf_state_738_4:
				((ZoneCultivateCellBoxSetReq)(this)).Info = (CellBoxInfoMsg)(new CellBoxInfoMsg());
				goto IL_0025;
			__obf_state_738_default:
				if (other.info_ != null)
				{
					goto __obf_state_738_0;
				}
				goto IL_002d;
			__obf_state_738_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002d:
				goto __obf_state_738_1;
			IL_0025:
				goto __obf_state_738_3;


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
						if (info_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_00c9;
					case 2:
						((ZoneCultivateCellBoxSetReq)(this)).Info = (CellBoxInfoMsg)(new CellBoxInfoMsg());
						goto IL_00c9;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 4 : 1);
						continue;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateCellBoxSetReq)(this)).Info));
						break;
					case 0:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 3;
								continue;
							}
							return;
						}
						IL_00c9:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
