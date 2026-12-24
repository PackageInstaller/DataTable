namespace Vcm.Protocol
{
	public sealed class ZoneArenaSetCellBoxResp : IMessage<ZoneArenaSetCellBoxResp>, IMessage, IEquatable<ZoneArenaSetCellBoxResp>, IDeepCloneable<ZoneArenaSetCellBoxResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneArenaSetCellBoxResp> _parser = new MessageParser<ZoneArenaSetCellBoxResp>(() => new ZoneArenaSetCellBoxResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaSetCellBoxResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[18];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaSetCellBoxResp.Descriptor;

		[DebuggerNonUserCode]
		public RetInfo RetInfo
		{
			get
			{
				return retInfo_;
			}
			set
			{
				retInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaSetCellBoxResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneArenaSetCellBoxResp(ZoneArenaSetCellBoxResp other)
		{
			int num = 0;
			ZoneArenaSetCellBoxResp zoneArenaSetCellBoxResp3 = default;
			ZoneArenaSetCellBoxResp zoneArenaSetCellBoxResp = default;
			object obj = default;
			while (true)
			{
				ZoneArenaSetCellBoxResp zoneArenaSetCellBoxResp2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneArenaSetCellBoxResp2 = zoneArenaSetCellBoxResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 2:
					zoneArenaSetCellBoxResp2 = zoneArenaSetCellBoxResp3;
					obj2 = null;
					goto IL_0060;
				case 1:
					{
						zoneArenaSetCellBoxResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneArenaSetCellBoxResp = zoneArenaSetCellBoxResp2;
					num = 1;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneArenaSetCellBoxResp3 = this;
					num = 2;
				}
				else
				{
					zoneArenaSetCellBoxResp3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaSetCellBoxResp Clone()
		{
			return new ZoneArenaSetCellBoxResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaSetCellBoxResp)(this)).Equals((ZoneArenaSetCellBoxResp)(other as ZoneArenaSetCellBoxResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaSetCellBoxResp other)
		{
			int num = ((other == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = (object.Equals(((ZoneArenaSetCellBoxResp)(this)).RetInfo, ((ZoneArenaSetCellBoxResp)(other)).RetInfo) ? 5 : 4);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(1) != 0;
				case 0:
					num = ((other != this) ? 1 : 3);
					break;
				case 5:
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
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 0:
					{
						num2 ^= ((ZoneArenaSetCellBoxResp)(this)).RetInfo.GetHashCode();
						goto IL_001e;
					}
					IL_001e:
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
						goto __obf_state_433_default;
			__obf_state_433_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_433_default:
				if (retInfo_ != null)
				{
					goto __obf_state_433_0;
				}
				goto IL_0031;
			__obf_state_433_1:
				if (_unknownFields != null)
				{
					goto __obf_state_433_2;
				}
				return;
			__obf_state_433_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaSetCellBoxResp)(this)).RetInfo));
					goto IL_0031;
				}
			IL_0031:
				goto __obf_state_433_1;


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
				case 0:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaSetCellBoxResp)(this)).RetInfo));
					goto IL_006a;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_006a;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_006a:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaSetCellBoxResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_434_default;
			__obf_state_434_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_434_1;
				}
				goto IL_0027;
			__obf_state_434_0:
				((RetInfo)(((ZoneArenaSetCellBoxResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneArenaSetCellBoxResp)(other)).RetInfo));
				goto IL_0027;
			__obf_state_434_4:
				((ZoneArenaSetCellBoxResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0088;
			__obf_state_434_1:
				if (retInfo_ == null)
				{
					goto __obf_state_434_4;
				}
				goto IL_0088;
			__obf_state_434_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0027:
				goto __obf_state_434_2;
			IL_0088:
				goto __obf_state_434_0;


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
					case 3:
						if (retInfo_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_0042;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((ZoneArenaSetCellBoxResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0042;
					default:
						num = ((num2 != (uint)(10)) ? 2 : 3);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 5:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaSetCellBoxResp)(this)).RetInfo));
							break;
						}
						IL_0042:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
