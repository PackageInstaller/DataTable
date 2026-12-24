namespace Vcm.Protocol
{
	public sealed class ZoneCultivateSelectScriptReq : IMessage<ZoneCultivateSelectScriptReq>, IMessage, IEquatable<ZoneCultivateSelectScriptReq>, IDeepCloneable<ZoneCultivateSelectScriptReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateSelectScriptReq> _parser = new MessageParser<ZoneCultivateSelectScriptReq>(() => new ZoneCultivateSelectScriptReq());

		private UnknownFieldSet _unknownFields;

		public const int InfoFieldNumber = 1;

		private ZoneCultivateSelectScriptMsg info_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateSelectScriptReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[130];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateSelectScriptReq.Descriptor;

		[DebuggerNonUserCode]
		public ZoneCultivateSelectScriptMsg Info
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
		public ZoneCultivateSelectScriptReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSelectScriptReq(ZoneCultivateSelectScriptReq other)
		{
			int num = 1;
			ZoneCultivateSelectScriptReq zoneCultivateSelectScriptReq3 = default;
			ZoneCultivateSelectScriptReq zoneCultivateSelectScriptReq = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateSelectScriptReq zoneCultivateSelectScriptReq2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneCultivateSelectScriptReq2 = zoneCultivateSelectScriptReq3;
					obj2 = null;
					goto IL_0060;
				case 0:
					zoneCultivateSelectScriptReq2 = zoneCultivateSelectScriptReq3;
					obj2 = ((ZoneCultivateSelectScriptMsg)(other.info_)).Clone();
					goto IL_0060;
				case 2:
					{
						zoneCultivateSelectScriptReq.info_ = (ZoneCultivateSelectScriptMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCultivateSelectScriptReq = zoneCultivateSelectScriptReq2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.info_ == null)
				{
					zoneCultivateSelectScriptReq3 = this;
					num = 3;
				}
				else
				{
					zoneCultivateSelectScriptReq3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSelectScriptReq Clone()
		{
			return new ZoneCultivateSelectScriptReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateSelectScriptReq)(this)).Equals((ZoneCultivateSelectScriptReq)(other as ZoneCultivateSelectScriptReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateSelectScriptReq other)
		{
			int num = ((other == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = (object.Equals(((ZoneCultivateSelectScriptReq)(this)).Info, ((ZoneCultivateSelectScriptReq)(other)).Info) ? 3 : 5);
					break;
				case 2:
					num = ((other == this) ? 1 : 4);
					break;
				case 1:
					return (byte)(1) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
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
				default:
					num2 = 1;
					if (info_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0071;
				case 0:
					num2 ^= ((ZoneCultivateSelectScriptReq)(this)).Info.GetHashCode();
					goto IL_0071;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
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
					IL_0071:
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
						goto __obf_state_797_default;
			__obf_state_797_default:
				if (info_ != null)
				{
					goto __obf_state_797_2;
				}
				goto IL_0066;
			__obf_state_797_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateSelectScriptReq)(this)).Info));
				goto IL_0066;
			__obf_state_797_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_797_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_797_0;
					}
					return;
				}
			IL_0066:
				goto __obf_state_797_3;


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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateSelectScriptReq)(this)).Info))))));
					goto IL_009f;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (info_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_009f;
					}
					IL_009f:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateSelectScriptReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_798_default;
			__obf_state_798_default:
				if (other.info_ != null)
				{
					goto __obf_state_798_4;
				}
				goto IL_0066;
			__obf_state_798_3:
				((ZoneCultivateSelectScriptMsg)(((ZoneCultivateSelectScriptReq)(this)).Info)).MergeFrom((ZoneCultivateSelectScriptMsg)(((ZoneCultivateSelectScriptReq)(other)).Info));
				goto IL_0066;
			__obf_state_798_4:
				if (info_ == null)
				{
					goto __obf_state_798_1;
				}
				goto IL_006e;
			__obf_state_798_1:
				((ZoneCultivateSelectScriptReq)(this)).Info = (ZoneCultivateSelectScriptMsg)(new ZoneCultivateSelectScriptMsg());
				goto IL_006e;
			__obf_state_798_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0066:
				goto __obf_state_798_0;
			IL_006e:
				goto __obf_state_798_3;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)(10)) ? 5 : 0);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((ZoneCultivateSelectScriptReq)(this)).Info = (ZoneCultivateSelectScriptMsg)(new ZoneCultivateSelectScriptMsg());
						goto IL_003b;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateSelectScriptReq)(this)).Info));
						break;
					case 5:
						{
							if (info_ == null)
							{
								num = 2;
								continue;
							}
							goto IL_003b;
						}
						IL_003b:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
