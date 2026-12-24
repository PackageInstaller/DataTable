namespace Vcm.Protocol
{
	public sealed class ZoneItemClearRecentResp : IMessage<ZoneItemClearRecentResp>, IMessage, IEquatable<ZoneItemClearRecentResp>, IDeepCloneable<ZoneItemClearRecentResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneItemClearRecentResp> _parser = new MessageParser<ZoneItemClearRecentResp>(() => new ZoneItemClearRecentResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneItemClearRecentResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleItemReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneItemClearRecentResp.Descriptor;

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
		public ZoneItemClearRecentResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneItemClearRecentResp(ZoneItemClearRecentResp other)
		{
			int num = 1;
			ZoneItemClearRecentResp zoneItemClearRecentResp3 = default;
			ZoneItemClearRecentResp zoneItemClearRecentResp = default;
			object obj = default;
			while (true)
			{
				ZoneItemClearRecentResp zoneItemClearRecentResp2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneItemClearRecentResp2 = zoneItemClearRecentResp3;
					obj2 = null;
					goto IL_0060;
				case 2:
					zoneItemClearRecentResp2 = zoneItemClearRecentResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					{
						zoneItemClearRecentResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneItemClearRecentResp = zoneItemClearRecentResp2;
					num = 3;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneItemClearRecentResp3 = this;
					num = 0;
				}
				else
				{
					zoneItemClearRecentResp3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneItemClearRecentResp Clone()
		{
			return new ZoneItemClearRecentResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneItemClearRecentResp)(this)).Equals((ZoneItemClearRecentResp)(other as ZoneItemClearRecentResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneItemClearRecentResp other)
		{
			int num = ((other != null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other != this) ? 1 : 2);
					break;
				case 1:
					num = (object.Equals(((ZoneItemClearRecentResp)(this)).RetInfo, ((ZoneItemClearRecentResp)(other)).RetInfo) ? 0 : 4);
					break;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(1) != 0;
				case 0:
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
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneItemClearRecentResp)(this)).RetInfo.GetHashCode()));
					goto IL_0084;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = 1;
						if (retInfo_ != null)
						{
							num = 3;
							continue;
						}
						goto IL_0084;
					}
					IL_0084:
					num = 1;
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
			int num = 2;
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
					return;
				default:
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneItemClearRecentResp)(this)).RetInfo));
					break;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 0;
			}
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
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneItemClearRecentResp)(this)).RetInfo));
					goto IL_00a1;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00a1;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_00a1:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneItemClearRecentResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_942_default;
			__obf_state_942_3:
				if (retInfo_ == null)
				{
					goto __obf_state_942_4;
				}
				goto IL_0044;
			__obf_state_942_4:
				((ZoneItemClearRecentResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0044;
			__obf_state_942_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_942_3;
				}
				goto IL_0025;
			__obf_state_942_2:
				((RetInfo)(((ZoneItemClearRecentResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneItemClearRecentResp)(other)).RetInfo));
				goto IL_0025;
			__obf_state_942_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0044:
				goto __obf_state_942_2;
			IL_0025:
				goto __obf_state_942_0;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((ZoneItemClearRecentResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_002b;
					case 0:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_002b;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneItemClearRecentResp)(this)).RetInfo));
						break;
					default:
						{
							num = ((num2 != (uint)(10)) ? 5 : 0);
							continue;
						}
						IL_002b:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
