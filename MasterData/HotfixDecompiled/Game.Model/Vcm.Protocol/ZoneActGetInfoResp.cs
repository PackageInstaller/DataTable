namespace Vcm.Protocol
{
	public sealed class ZoneActGetInfoResp : IMessage<ZoneActGetInfoResp>, IMessage, IEquatable<ZoneActGetInfoResp>, IDeepCloneable<ZoneActGetInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneActGetInfoResp> _parser = new MessageParser<ZoneActGetInfoResp>(() => new ZoneActGetInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int DetailInfoFieldNumber = 2;

		private ZoneActClientDetailInfo detailInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneActGetInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneActGetInfoResp.Descriptor;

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
		public ZoneActClientDetailInfo DetailInfo
		{
			get
			{
				return detailInfo_;
			}
			set
			{
				detailInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneActGetInfoResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneActGetInfoResp(ZoneActGetInfoResp other)
		{
			int num = 4;
			ZoneActGetInfoResp zoneActGetInfoResp4 = default;
			ZoneActGetInfoResp zoneActGetInfoResp3 = default;
			ZoneActGetInfoResp zoneActGetInfoResp6 = default;
			object obj4 = default;
			ZoneActGetInfoResp zoneActGetInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneActGetInfoResp zoneActGetInfoResp5;
				object obj3;
				ZoneActGetInfoResp zoneActGetInfoResp2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneActGetInfoResp5 = zoneActGetInfoResp4;
					obj3 = null;
					goto IL_009d;
				case 6:
					zoneActGetInfoResp5 = zoneActGetInfoResp4;
					obj3 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_009d;
				case 3:
					zoneActGetInfoResp2 = zoneActGetInfoResp3;
					obj2 = null;
					goto IL_00c4;
				case 0:
					zoneActGetInfoResp6.retInfo_ = (RetInfo)obj4;
					if (other.detailInfo_ == null)
					{
						zoneActGetInfoResp3 = this;
						num = 3;
					}
					else
					{
						zoneActGetInfoResp3 = this;
						num = 1;
					}
					break;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneActGetInfoResp4 = this;
						num = 2;
					}
					else
					{
						zoneActGetInfoResp4 = this;
						num = 6;
					}
					break;
				case 1:
					zoneActGetInfoResp2 = zoneActGetInfoResp3;
					obj2 = ((ZoneActClientDetailInfo)(other.detailInfo_)).Clone();
					goto IL_00c4;
				case 5:
					{
						zoneActGetInfoResp.detailInfo_ = (ZoneActClientDetailInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00c4:
					obj = obj2;
					zoneActGetInfoResp = zoneActGetInfoResp2;
					num = 5;
					break;
					IL_009d:
					obj4 = obj3;
					zoneActGetInfoResp6 = zoneActGetInfoResp5;
					num = 0;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneActGetInfoResp Clone()
		{
			return new ZoneActGetInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneActGetInfoResp)(this)).Equals((ZoneActGetInfoResp)(other as ZoneActGetInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneActGetInfoResp other)
		{
			int num = ((other != null) ? 1 : 4);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 6:
					num = ((!object.Equals(((ZoneActGetInfoResp)(this)).RetInfo, ((ZoneActGetInfoResp)(other)).RetInfo)) ? 5 : 0);
					break;
				case 0:
					num = (object.Equals(((ZoneActGetInfoResp)(this)).DetailInfo, ((ZoneActGetInfoResp)(other)).DetailInfo) ? 7 : 3);
					break;
				case 3:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 1:
					num = ((other == this) ? 2 : 6);
					break;
				case 7:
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
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneActGetInfoResp)(this)).RetInfo.GetHashCode()));
					goto IL_009c;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ZoneActGetInfoResp)(this)).DetailInfo.GetHashCode()));
					goto IL_0045;
				case 2:
					if (detailInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0045;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (retInfo_ != null)
						{
							num = 0;
							continue;
						}
						goto IL_009c;
					}
					IL_009c:
					num = 2;
					continue;
					IL_0045:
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
						goto __obf_state_341_default;
			__obf_state_341_default:
				if (retInfo_ != null)
				{
					goto __obf_state_341_5;
				}
				goto IL_0096;
			__obf_state_341_0:
				if (detailInfo_ != null)
				{
					goto __obf_state_341_4;
				}
				goto IL_0070;
			__obf_state_341_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActGetInfoResp)(this)).RetInfo));
				goto IL_0096;
			__obf_state_341_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActGetInfoResp)(this)).DetailInfo));
				goto IL_0070;
			__obf_state_341_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_341_1:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_341_2;
					}
					return;
				}
			IL_0096:
				goto __obf_state_341_0;
			IL_0070:
				goto __obf_state_341_1;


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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActGetInfoResp)(this)).RetInfo))));
					goto IL_00b2;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_00b2;
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActGetInfoResp)(this)).DetailInfo));
					goto IL_00f6;
				case 1:
					{
						if (detailInfo_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_00f6;
					}
					IL_00f6:
					num = 4;
					continue;
					IL_00b2:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneActGetInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_342_default;
			__obf_state_342_3:
				if (retInfo_ == null)
				{
					goto __obf_state_342_5;
				}
				goto IL_0045;
			__obf_state_342_6:
				((ZoneActGetInfoResp)(this)).DetailInfo = (ZoneActClientDetailInfo)(new ZoneActClientDetailInfo());
				goto IL_0125;
			__obf_state_342_1:
				((RetInfo)(((ZoneActGetInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneActGetInfoResp)(other)).RetInfo));
				goto IL_00c3;
			__obf_state_342_5:
				((ZoneActGetInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0045;
			__obf_state_342_2:
				if (other.detailInfo_ != null)
				{
					goto __obf_state_342_8;
				}
				goto IL_00ce;
			__obf_state_342_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_342_3;
				}
				goto IL_00c3;
			__obf_state_342_0:
				((ZoneActClientDetailInfo)(((ZoneActGetInfoResp)(this)).DetailInfo)).MergeFrom((ZoneActClientDetailInfo)(((ZoneActGetInfoResp)(other)).DetailInfo));
				goto IL_00ce;
			__obf_state_342_8:
				if (detailInfo_ == null)
				{
					goto __obf_state_342_6;
				}
				goto IL_0125;
			__obf_state_342_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0125:
				goto __obf_state_342_0;
			IL_0045:
				goto __obf_state_342_1;
			IL_00ce:
				goto __obf_state_342_4;
			IL_00c3:
				goto __obf_state_342_2;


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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						((ZoneActGetInfoResp)(this)).DetailInfo = (ZoneActClientDetailInfo)(new ZoneActClientDetailInfo());
						goto IL_013a;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneActGetInfoResp)(this)).RetInfo));
						break;
					default:
						num = ((num2 == (uint)(10)) ? 5 : 3);
						continue;
					case 9:
						if (detailInfo_ == null)
						{
							num = 7;
							continue;
						}
						goto IL_013a;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 5:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_0070;
					case 3:
						num = ((num2 != (uint)18) ? 2 : 9);
						continue;
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneActGetInfoResp)(this)).DetailInfo));
						break;
					case 1:
						{
							((ZoneActGetInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
							goto IL_0070;
						}
						IL_013a:
						num = 6;
						continue;
						IL_0070:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
