namespace Vcm.Protocol
{
	public sealed class ZoneChangeNameResp : IMessage<ZoneChangeNameResp>, IMessage, IEquatable<ZoneChangeNameResp>, IDeepCloneable<ZoneChangeNameResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneChangeNameResp> _parser = new MessageParser<ZoneChangeNameResp>(() => new ZoneChangeNameResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int RegNameFieldNumber = 2;

		private string regName_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneChangeNameResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[0x663CB294 ^ 1715253903];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneChangeNameResp.Descriptor;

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
		public string RegName
		{
			get
			{
				return regName_;
			}
			set
			{
				regName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ZoneChangeNameResp()
		{
			regName_ = "";
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneChangeNameResp(ZoneChangeNameResp other)
		{
			int num = 0;
			ZoneChangeNameResp zoneChangeNameResp3 = default;
			ZoneChangeNameResp zoneChangeNameResp = default;
			object obj = default;
			while (true)
			{
				ZoneChangeNameResp zoneChangeNameResp2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneChangeNameResp2 = zoneChangeNameResp3;
					obj2 = null;
					goto IL_0060;
				case 3:
					zoneChangeNameResp2 = zoneChangeNameResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 1:
					{
						zoneChangeNameResp.retInfo_ = (RetInfo)obj;
						regName_ = other.regName_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneChangeNameResp = zoneChangeNameResp2;
					num = 1;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneChangeNameResp3 = this;
					num = 2;
				}
				else
				{
					zoneChangeNameResp3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneChangeNameResp Clone()
		{
			return new ZoneChangeNameResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneChangeNameResp)(this)).Equals((ZoneChangeNameResp)(other as ZoneChangeNameResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneChangeNameResp other)
		{
			int num = ((other == null) ? 6 : 2);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other != this) ? 5 : 7);
					break;
				case 5:
					num = ((!object.Equals(((ZoneChangeNameResp)(this)).RetInfo, ((ZoneChangeNameResp)(other)).RetInfo)) ? 1 : 0);
					break;
				case 0:
					num = ((!(((ZoneChangeNameResp)(this)).RegName != ((ZoneChangeNameResp)(other)).RegName)) ? 3 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 7:
					return (byte)(1) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((ZoneChangeNameResp)(this)).RegName.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0072;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00b4;
				case 4:
					num2 ^= ((ZoneChangeNameResp)(this)).RetInfo.GetHashCode();
					goto IL_00b4;
				case 1:
					num2 ^= ((ZoneChangeNameResp)(this)).RegName.GetHashCode();
					goto IL_0072;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_00b4:
					num = 0;
					continue;
					IL_0072:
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
						goto __obf_state_529_default;
			__obf_state_529_1:
				if (_unknownFields != null)
				{
					goto __obf_state_529_4;
				}
				return;
			__obf_state_529_5:
				if (((ZoneChangeNameResp)(this)).RegName.Length != 0)
				{
					goto __obf_state_529_2;
				}
				goto IL_007a;
			__obf_state_529_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneChangeNameResp)(this)).RegName));
				goto IL_007a;
			__obf_state_529_default:
				if (retInfo_ != null)
				{
					goto __obf_state_529_3;
				}
				goto IL_00ec;
			__obf_state_529_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_529_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneChangeNameResp)(this)).RetInfo));
					goto IL_00ec;
				}
			IL_007a:
				goto __obf_state_529_1;
			IL_00ec:
				goto __obf_state_529_5;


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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					if (((ZoneChangeNameResp)(this)).RegName.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0031;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((ZoneChangeNameResp)(this)).RegName))));
					goto IL_0031;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_007d;
				case 4:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneChangeNameResp)(this)).RetInfo));
						goto IL_007d;
					}
					IL_007d:
					num = 5;
					continue;
					IL_0031:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneChangeNameResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_530_default;
			__obf_state_530_3:
				((ZoneChangeNameResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0087;
			__obf_state_530_1:
				((ZoneChangeNameResp)(this)).RegName = (string)(((ZoneChangeNameResp)(other)).RegName);
				goto IL_00c4;
			__obf_state_530_4:
				if (((ZoneChangeNameResp)(other)).RegName.Length != 0)
				{
					goto __obf_state_530_1;
				}
				goto IL_00c4;
			__obf_state_530_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_530_2;
				}
				goto IL_006d;
			__obf_state_530_2:
				if (retInfo_ == null)
				{
					goto __obf_state_530_3;
				}
				goto IL_0087;
			__obf_state_530_5:
				((RetInfo)(((ZoneChangeNameResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneChangeNameResp)(other)).RetInfo));
				goto IL_006d;
			__obf_state_530_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00c4:
				goto __obf_state_530_6;
			IL_006d:
				goto __obf_state_530_4;
			IL_0087:
				goto __obf_state_530_5;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 4:
						((ZoneChangeNameResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00b0;
					case 3:
						num = ((num2 == (uint)18) ? 0 : 2);
						continue;
					default:
						num = ((num2 == (uint)(10)) ? 7 : 3);
						continue;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 7:
						if (retInfo_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_00b0;
					case 0:
						((ZoneChangeNameResp)(this)).RegName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneChangeNameResp)(this)).RetInfo));
						break;
					case 2:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_00b0:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
