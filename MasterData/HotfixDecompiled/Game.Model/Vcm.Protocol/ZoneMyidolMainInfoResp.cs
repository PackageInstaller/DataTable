namespace Vcm.Protocol
{
	public sealed class ZoneMyidolMainInfoResp : IMessage<ZoneMyidolMainInfoResp>, IMessage, IEquatable<ZoneMyidolMainInfoResp>, IDeepCloneable<ZoneMyidolMainInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneMyidolMainInfoResp> _parser = new MessageParser<ZoneMyidolMainInfoResp>(() => new ZoneMyidolMainInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int InfoFieldNumber = 2;

		private ZoneMyidolMainInfo info_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMyidolMainInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMyidolReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMyidolMainInfoResp.Descriptor;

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
		public ZoneMyidolMainInfo Info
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
		public ZoneMyidolMainInfoResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMyidolMainInfoResp(ZoneMyidolMainInfoResp other)
		{
			int num = 5;
			ZoneMyidolMainInfoResp zoneMyidolMainInfoResp4 = default;
			ZoneMyidolMainInfoResp zoneMyidolMainInfoResp6 = default;
			object obj4 = default;
			ZoneMyidolMainInfoResp zoneMyidolMainInfoResp3 = default;
			ZoneMyidolMainInfoResp zoneMyidolMainInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneMyidolMainInfoResp zoneMyidolMainInfoResp5;
				object obj3;
				ZoneMyidolMainInfoResp zoneMyidolMainInfoResp2;
				object obj2;
				switch (num)
				{
				case 4:
					zoneMyidolMainInfoResp5 = zoneMyidolMainInfoResp4;
					obj3 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_009d;
				case 0:
					zoneMyidolMainInfoResp6.retInfo_ = (RetInfo)obj4;
					if (other.info_ == null)
					{
						zoneMyidolMainInfoResp3 = this;
						num = 6;
					}
					else
					{
						zoneMyidolMainInfoResp3 = this;
						num = 3;
					}
					break;
				case 2:
					zoneMyidolMainInfoResp5 = zoneMyidolMainInfoResp4;
					obj3 = null;
					goto IL_009d;
				case 3:
					zoneMyidolMainInfoResp2 = zoneMyidolMainInfoResp3;
					obj2 = ((ZoneMyidolMainInfo)(other.info_)).Clone();
					goto IL_00c4;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneMyidolMainInfoResp4 = this;
						num = 2;
					}
					else
					{
						zoneMyidolMainInfoResp4 = this;
						num = 4;
					}
					break;
				case 6:
					zoneMyidolMainInfoResp2 = zoneMyidolMainInfoResp3;
					obj2 = null;
					goto IL_00c4;
				case 1:
					{
						zoneMyidolMainInfoResp.info_ = (ZoneMyidolMainInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_009d:
					obj4 = obj3;
					zoneMyidolMainInfoResp6 = zoneMyidolMainInfoResp5;
					num = 0;
					break;
					IL_00c4:
					obj = obj2;
					zoneMyidolMainInfoResp = zoneMyidolMainInfoResp2;
					num = 1;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneMyidolMainInfoResp Clone()
		{
			return new ZoneMyidolMainInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMyidolMainInfoResp)(this)).Equals((ZoneMyidolMainInfoResp)(other as ZoneMyidolMainInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMyidolMainInfoResp other)
		{
			int num = ((other == null) ? 0 : 6);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((other != this) ? 7 : 5);
					break;
				case 7:
					num = (object.Equals(((ZoneMyidolMainInfoResp)(this)).RetInfo, ((ZoneMyidolMainInfoResp)(other)).RetInfo) ? 2 : 4);
					break;
				case 5:
					return (byte)(1) != 0;
				case 2:
					num = (object.Equals(((ZoneMyidolMainInfoResp)(this)).Info, ((ZoneMyidolMainInfoResp)(other)).Info) ? 3 : 1);
					break;
				case 4:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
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
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (info_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00d0;
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneMyidolMainInfoResp)(this)).Info.GetHashCode()));
					goto IL_00d0;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num2 ^= ((ZoneMyidolMainInfoResp)(this)).RetInfo.GetHashCode();
					goto IL_00ba;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00ba;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_00ba:
					num = 4;
					continue;
					IL_00d0:
					num = 5;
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneMyidolMainInfoResp)(this)).RetInfo));
					goto IL_006d;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					return;
				case 4:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneMyidolMainInfoResp)(this)).Info));
					break;
				case 2:
					if (info_ != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					{
						if (retInfo_ != null)
						{
							num = 1;
							continue;
						}
						goto IL_006d;
					}
					IL_006d:
					num = 2;
					continue;
				}
				num = 5;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0100;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneMyidolMainInfoResp)(this)).RetInfo));
					goto IL_0100;
				case 4:
					if (info_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_006a;
				case 3:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneMyidolMainInfoResp)(this)).Info))));
					goto IL_006a;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0100:
					num = 4;
					continue;
					IL_006a:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMyidolMainInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1004_default;
			__obf_state_1004_2:
				((ZoneMyidolMainInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00b5;
			__obf_state_1004_8:
				((ZoneMyidolMainInfoResp)(this)).Info = (ZoneMyidolMainInfo)(new ZoneMyidolMainInfo());
				goto IL_0066;
			__obf_state_1004_7:
				if (other.info_ != null)
				{
					goto __obf_state_1004_4;
				}
				goto IL_00f3;
			__obf_state_1004_6:
				((ZoneMyidolMainInfo)(((ZoneMyidolMainInfoResp)(this)).Info)).MergeFrom((ZoneMyidolMainInfo)(((ZoneMyidolMainInfoResp)(other)).Info));
				goto IL_00f3;
			__obf_state_1004_4:
				if (info_ == null)
				{
					goto __obf_state_1004_8;
				}
				goto IL_0066;
			__obf_state_1004_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1004_3;
				}
				goto IL_00da;
			__obf_state_1004_1:
				((RetInfo)(((ZoneMyidolMainInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneMyidolMainInfoResp)(other)).RetInfo));
				goto IL_00da;
			__obf_state_1004_3:
				if (retInfo_ == null)
				{
					goto __obf_state_1004_2;
				}
				goto IL_00b5;
			__obf_state_1004_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0066:
				goto __obf_state_1004_6;
			IL_00da:
				goto __obf_state_1004_7;
			IL_00b5:
				goto __obf_state_1004_1;
			IL_00f3:
				goto __obf_state_1004_0;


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
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 == (uint)18) ? 8 : 5);
						continue;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneMyidolMainInfoResp)(this)).Info));
						break;
					case 8:
						if (info_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_008a;
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneMyidolMainInfoResp)(this)).RetInfo));
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 9:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_0122;
					case 0:
						((ZoneMyidolMainInfoResp)(this)).Info = (ZoneMyidolMainInfo)(new ZoneMyidolMainInfo());
						goto IL_008a;
					case 1:
						((ZoneMyidolMainInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0122;
					default:
						{
							num = ((num2 != (uint)(10)) ? 4 : 9);
							continue;
						}
						IL_008a:
						num = 7;
						continue;
						IL_0122:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
