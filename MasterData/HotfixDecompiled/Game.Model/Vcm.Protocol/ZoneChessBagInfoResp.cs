namespace Vcm.Protocol
{
	public sealed class ZoneChessBagInfoResp : IMessage<ZoneChessBagInfoResp>, IMessage, IEquatable<ZoneChessBagInfoResp>, IDeepCloneable<ZoneChessBagInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneChessBagInfoResp> _parser = new MessageParser<ZoneChessBagInfoResp>(() => new ZoneChessBagInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int InfoFieldNumber = 2;

		private ZoneChessBagInfo info_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneChessBagInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleChessReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneChessBagInfoResp.Descriptor;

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
		public ZoneChessBagInfo Info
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
		public ZoneChessBagInfoResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneChessBagInfoResp(ZoneChessBagInfoResp other)
		{
			int num = 5;
			ZoneChessBagInfoResp zoneChessBagInfoResp3 = default;
			object obj2 = default;
			ZoneChessBagInfoResp zoneChessBagInfoResp5 = default;
			ZoneChessBagInfoResp zoneChessBagInfoResp2 = default;
			ZoneChessBagInfoResp zoneChessBagInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneChessBagInfoResp zoneChessBagInfoResp4;
				object obj3;
				ZoneChessBagInfoResp zoneChessBagInfoResp6;
				object obj4;
				switch (num)
				{
				case 2:
					zoneChessBagInfoResp3.retInfo_ = (RetInfo)obj2;
					if (other.info_ == null)
					{
						zoneChessBagInfoResp5 = this;
						num = 3;
					}
					else
					{
						zoneChessBagInfoResp5 = this;
						num = 0;
					}
					break;
				case 6:
					zoneChessBagInfoResp4 = zoneChessBagInfoResp2;
					obj3 = null;
					goto IL_009d;
				case 3:
					zoneChessBagInfoResp6 = zoneChessBagInfoResp5;
					obj4 = null;
					goto IL_00c4;
				case 0:
					zoneChessBagInfoResp6 = zoneChessBagInfoResp5;
					obj4 = ((ZoneChessBagInfo)(other.info_)).Clone();
					goto IL_00c4;
				case 4:
					zoneChessBagInfoResp4 = zoneChessBagInfoResp2;
					obj3 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_009d;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneChessBagInfoResp2 = this;
						num = 6;
					}
					else
					{
						zoneChessBagInfoResp2 = this;
						num = 4;
					}
					break;
				case 1:
					{
						zoneChessBagInfoResp.info_ = (ZoneChessBagInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_009d:
					obj2 = obj3;
					zoneChessBagInfoResp3 = zoneChessBagInfoResp4;
					num = 2;
					break;
					IL_00c4:
					obj = obj4;
					zoneChessBagInfoResp = zoneChessBagInfoResp6;
					num = 1;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneChessBagInfoResp Clone()
		{
			return new ZoneChessBagInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneChessBagInfoResp)(this)).Equals((ZoneChessBagInfoResp)(other as ZoneChessBagInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneChessBagInfoResp other)
		{
			int num = ((other == null) ? 4 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other != this) ? 1 : 5);
					break;
				case 1:
					num = (object.Equals(((ZoneChessBagInfoResp)(this)).RetInfo, ((ZoneChessBagInfoResp)(other)).RetInfo) ? 7 : 0);
					break;
				case 7:
					num = ((!object.Equals(((ZoneChessBagInfoResp)(this)).Info, ((ZoneChessBagInfoResp)(other)).Info)) ? 6 : 2);
					break;
				case 6:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneChessBagInfoResp)(this)).RetInfo.GetHashCode()));
					goto IL_0060;
				case 3:
					if (info_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0044;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0060;
				case 5:
					{
						num2 ^= ((ZoneChessBagInfoResp)(this)).Info.GetHashCode();
						goto IL_0044;
					}
					IL_0044:
					num = 2;
					continue;
					IL_0060:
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
						goto __obf_state_591_default;
			__obf_state_591_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneChessBagInfoResp)(this)).RetInfo));
				goto IL_00d7;
			__obf_state_591_3:
				if (info_ != null)
				{
					goto __obf_state_591_5;
				}
				goto IL_0060;
			__obf_state_591_1:
				if (_unknownFields != null)
				{
					goto __obf_state_591_4;
				}
				return;
			__obf_state_591_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneChessBagInfoResp)(this)).Info));
				goto IL_0060;
			__obf_state_591_default:
				if (retInfo_ != null)
				{
					goto __obf_state_591_0;
				}
				goto IL_00d7;
			__obf_state_591_4:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0060:
				goto __obf_state_591_1;
			IL_00d7:
				goto __obf_state_591_3;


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
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneChessBagInfoResp)(this)).RetInfo))));
					goto IL_008f;
				case 3:
					if (info_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_009a;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_008f;
				case 5:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 4:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneChessBagInfoResp)(this)).Info));
						goto IL_009a;
					}
					IL_009a:
					num = 0;
					continue;
					IL_008f:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneChessBagInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_592_default;
			__obf_state_592_1:
				if (retInfo_ == null)
				{
					goto __obf_state_592_5;
				}
				goto IL_00c8;
			__obf_state_592_7:
				((ZoneChessBagInfoResp)(this)).Info = (ZoneChessBagInfo)(new ZoneChessBagInfo());
				goto IL_00f0;
			__obf_state_592_8:
				if (info_ == null)
				{
					goto __obf_state_592_7;
				}
				goto IL_00f0;
			__obf_state_592_3:
				((RetInfo)(((ZoneChessBagInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneChessBagInfoResp)(other)).RetInfo));
				goto IL_0059;
			__obf_state_592_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_592_1;
				}
				goto IL_0059;
			__obf_state_592_5:
				((ZoneChessBagInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00c8;
			__obf_state_592_4:
				if (other.info_ != null)
				{
					goto __obf_state_592_8;
				}
				goto IL_0086;
			__obf_state_592_6:
				((ZoneChessBagInfo)(((ZoneChessBagInfoResp)(this)).Info)).MergeFrom((ZoneChessBagInfo)(((ZoneChessBagInfoResp)(other)).Info));
				goto IL_0086;
			__obf_state_592_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00f0:
				goto __obf_state_592_6;
			IL_0086:
				goto __obf_state_592_2;
			IL_0059:
				goto __obf_state_592_4;
			IL_00c8:
				goto __obf_state_592_3;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 5:
						((ZoneChessBagInfoResp)(this)).Info = (ZoneChessBagInfo)(new ZoneChessBagInfo());
						goto IL_003e;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneChessBagInfoResp)(this)).RetInfo));
						break;
					case 9:
						((ZoneChessBagInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00a4;
					case 6:
						if (retInfo_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_00a4;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneChessBagInfoResp)(this)).Info));
						break;
					case 2:
						num = ((num2 != (uint)18) ? 0 : 3);
						continue;
					default:
						num = ((num2 != (uint)(10)) ? 2 : 6);
						continue;
					case 3:
						if (info_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_003e;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 0:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_003e:
						num = 4;
						continue;
						IL_00a4:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
