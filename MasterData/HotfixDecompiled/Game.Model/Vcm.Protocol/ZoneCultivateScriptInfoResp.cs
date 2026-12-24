namespace Vcm.Protocol
{
	public sealed class ZoneCultivateScriptInfoResp : IMessage<ZoneCultivateScriptInfoResp>, IMessage, IEquatable<ZoneCultivateScriptInfoResp>, IDeepCloneable<ZoneCultivateScriptInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateScriptInfoResp> _parser = new MessageParser<ZoneCultivateScriptInfoResp>(() => new ZoneCultivateScriptInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int InfoFieldNumber = 2;

		private ZoneCultivateScriptInfoMsg info_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateScriptInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((1057169443), (1866974592))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateScriptInfoResp.Descriptor;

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
		public ZoneCultivateScriptInfoMsg Info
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
		public ZoneCultivateScriptInfoResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScriptInfoResp(ZoneCultivateScriptInfoResp other)
		{
			int num = 5;
			ZoneCultivateScriptInfoResp zoneCultivateScriptInfoResp5 = default;
			ZoneCultivateScriptInfoResp zoneCultivateScriptInfoResp6 = default;
			object obj4 = default;
			ZoneCultivateScriptInfoResp zoneCultivateScriptInfoResp3 = default;
			ZoneCultivateScriptInfoResp zoneCultivateScriptInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateScriptInfoResp zoneCultivateScriptInfoResp4;
				object obj3;
				ZoneCultivateScriptInfoResp zoneCultivateScriptInfoResp2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneCultivateScriptInfoResp4 = zoneCultivateScriptInfoResp5;
					obj3 = ((ZoneCultivateScriptInfoMsg)(other.info_)).Clone();
					goto IL_00c7;
				case 6:
					zoneCultivateScriptInfoResp6.retInfo_ = (RetInfo)obj4;
					if (other.info_ == null)
					{
						zoneCultivateScriptInfoResp5 = this;
						num = 1;
					}
					else
					{
						zoneCultivateScriptInfoResp5 = this;
						num = 3;
					}
					break;
				case 0:
					zoneCultivateScriptInfoResp2 = zoneCultivateScriptInfoResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00a0;
				case 1:
					zoneCultivateScriptInfoResp4 = zoneCultivateScriptInfoResp5;
					obj3 = null;
					goto IL_00c7;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneCultivateScriptInfoResp3 = this;
						num = 4;
					}
					else
					{
						zoneCultivateScriptInfoResp3 = this;
						num = 0;
					}
					break;
				case 4:
					zoneCultivateScriptInfoResp2 = zoneCultivateScriptInfoResp3;
					obj2 = null;
					goto IL_00a0;
				case 2:
					{
						zoneCultivateScriptInfoResp.info_ = (ZoneCultivateScriptInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00c7:
					obj = obj3;
					zoneCultivateScriptInfoResp = zoneCultivateScriptInfoResp4;
					num = 2;
					break;
					IL_00a0:
					obj4 = obj2;
					zoneCultivateScriptInfoResp6 = zoneCultivateScriptInfoResp2;
					num = 6;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScriptInfoResp Clone()
		{
			return new ZoneCultivateScriptInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateScriptInfoResp)(this)).Equals((ZoneCultivateScriptInfoResp)(other as ZoneCultivateScriptInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateScriptInfoResp other)
		{
			int num = ((other != null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = (object.Equals(((ZoneCultivateScriptInfoResp)(this)).RetInfo, ((ZoneCultivateScriptInfoResp)(other)).RetInfo) ? 6 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 6:
					num = (object.Equals(((ZoneCultivateScriptInfoResp)(this)).Info, ((ZoneCultivateScriptInfoResp)(other)).Info) ? 7 : 2);
					break;
				case 4:
					num = ((other == this) ? 1 : 3);
					break;
				case 7:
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
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 ^= ((ZoneCultivateScriptInfoResp)(this)).RetInfo.GetHashCode();
					goto IL_0026;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0026;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					if (info_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_007c;
				case 1:
					{
						num2 ^= ((ZoneCultivateScriptInfoResp)(this)).Info.GetHashCode();
						goto IL_007c;
					}
					IL_007c:
					num = 3;
					continue;
					IL_0026:
					num = 4;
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
						goto __obf_state_793_default;
			__obf_state_793_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateScriptInfoResp)(this)).RetInfo));
				goto IL_0054;
			__obf_state_793_4:
				if (info_ != null)
				{
					goto __obf_state_793_2;
				}
				goto IL_0066;
			__obf_state_793_default:
				if (retInfo_ != null)
				{
					goto __obf_state_793_5;
				}
				goto IL_0054;
			__obf_state_793_3:
				if (_unknownFields != null)
				{
					goto __obf_state_793_0;
				}
				return;
			__obf_state_793_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateScriptInfoResp)(this)).Info));
				goto IL_0066;
			__obf_state_793_0:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0066:
				goto __obf_state_793_3;
			IL_0054:
				goto __obf_state_793_4;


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
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0097;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateScriptInfoResp)(this)).Info));
					goto IL_00a2;
				case 3:
					if (info_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_00a2;
				case 0:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateScriptInfoResp)(this)).RetInfo));
						goto IL_0097;
					}
					IL_00a2:
					num = 4;
					continue;
					IL_0097:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateScriptInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_794_default;
			__obf_state_794_5:
				((ZoneCultivateScriptInfoMsg)(((ZoneCultivateScriptInfoResp)(this)).Info)).MergeFrom((ZoneCultivateScriptInfoMsg)(((ZoneCultivateScriptInfoResp)(other)).Info));
				goto IL_00aa;
			__obf_state_794_1:
				((ZoneCultivateScriptInfoResp)(this)).Info = (ZoneCultivateScriptInfoMsg)(new ZoneCultivateScriptInfoMsg());
				goto IL_0128;
			__obf_state_794_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_794_3;
				}
				goto IL_0061;
			__obf_state_794_6:
				((ZoneCultivateScriptInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00b5;
			__obf_state_794_2:
				((RetInfo)(((ZoneCultivateScriptInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateScriptInfoResp)(other)).RetInfo));
				goto IL_0061;
			__obf_state_794_3:
				if (retInfo_ == null)
				{
					goto __obf_state_794_6;
				}
				goto IL_00b5;
			__obf_state_794_0:
				if (info_ == null)
				{
					goto __obf_state_794_1;
				}
				goto IL_0128;
			__obf_state_794_4:
				if (other.info_ != null)
				{
					goto __obf_state_794_0;
				}
				goto IL_00aa;
			__obf_state_794_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0128:
				goto __obf_state_794_5;
			IL_00b5:
				goto __obf_state_794_2;
			IL_00aa:
				goto __obf_state_794_8;
			IL_0061:
				goto __obf_state_794_4;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 9;
						continue;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateScriptInfoResp)(this)).Info));
						break;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 3 : 7);
						continue;
					case 5:
						((ZoneCultivateScriptInfoResp)(this)).Info = (ZoneCultivateScriptInfoMsg)(new ZoneCultivateScriptInfoMsg());
						goto IL_0100;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateScriptInfoResp)(this)).RetInfo));
						break;
					case 4:
						if (info_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_0100;
					case 3:
						if (retInfo_ == null)
						{
							num = 8;
							continue;
						}
						goto IL_014b;
					case 7:
						num = ((num2 == (uint)18) ? 4 : 6);
						continue;
					case 8:
						{
							((ZoneCultivateScriptInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
							goto IL_014b;
						}
						IL_0100:
						num = 2;
						continue;
						IL_014b:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
