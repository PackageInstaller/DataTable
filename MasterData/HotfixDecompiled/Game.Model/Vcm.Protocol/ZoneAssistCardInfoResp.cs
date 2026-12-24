namespace Vcm.Protocol
{
	public sealed class ZoneAssistCardInfoResp : IMessage<ZoneAssistCardInfoResp>, IMessage, IEquatable<ZoneAssistCardInfoResp>, IDeepCloneable<ZoneAssistCardInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneAssistCardInfoResp> _parser = new MessageParser<ZoneAssistCardInfoResp>(() => new ZoneAssistCardInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int InfoFieldNumber = 2;

		private ZoneAssistCardInfo info_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAssistCardInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleAssistCardReflection.Descriptor)).MessageTypes[ExprUtility.Add((2018297415), (-2018297411))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAssistCardInfoResp.Descriptor;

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
		public ZoneAssistCardInfo Info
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
		public ZoneAssistCardInfoResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardInfoResp(ZoneAssistCardInfoResp other)
		{
			int num = 6;
			ZoneAssistCardInfoResp zoneAssistCardInfoResp3 = default;
			ZoneAssistCardInfoResp zoneAssistCardInfoResp5 = default;
			ZoneAssistCardInfoResp zoneAssistCardInfoResp2 = default;
			object obj2 = default;
			ZoneAssistCardInfoResp zoneAssistCardInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneAssistCardInfoResp zoneAssistCardInfoResp6;
				object obj4;
				ZoneAssistCardInfoResp zoneAssistCardInfoResp4;
				object obj3;
				switch (num)
				{
				case 3:
					zoneAssistCardInfoResp6 = zoneAssistCardInfoResp3;
					obj4 = null;
					goto IL_00c7;
				case 2:
					zoneAssistCardInfoResp4 = zoneAssistCardInfoResp5;
					obj3 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00a0;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneAssistCardInfoResp5 = this;
						num = 0;
					}
					else
					{
						zoneAssistCardInfoResp5 = this;
						num = 2;
					}
					break;
				case 4:
					zoneAssistCardInfoResp6 = zoneAssistCardInfoResp3;
					obj4 = ((ZoneAssistCardInfo)(other.info_)).Clone();
					goto IL_00c7;
				case 0:
					zoneAssistCardInfoResp4 = zoneAssistCardInfoResp5;
					obj3 = null;
					goto IL_00a0;
				case 5:
					zoneAssistCardInfoResp2.retInfo_ = (RetInfo)obj2;
					if (other.info_ == null)
					{
						zoneAssistCardInfoResp3 = this;
						num = 3;
					}
					else
					{
						zoneAssistCardInfoResp3 = this;
						num = 4;
					}
					break;
				case 1:
					{
						zoneAssistCardInfoResp.info_ = (ZoneAssistCardInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00a0:
					obj2 = obj3;
					zoneAssistCardInfoResp2 = zoneAssistCardInfoResp4;
					num = 5;
					break;
					IL_00c7:
					obj = obj4;
					zoneAssistCardInfoResp = zoneAssistCardInfoResp6;
					num = 1;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardInfoResp Clone()
		{
			return new ZoneAssistCardInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAssistCardInfoResp)(this)).Equals((ZoneAssistCardInfoResp)(other as ZoneAssistCardInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAssistCardInfoResp other)
		{
			int num = ((other != null) ? 6 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (object.Equals(((ZoneAssistCardInfoResp)(this)).RetInfo, ((ZoneAssistCardInfoResp)(other)).RetInfo) ? 5 : 1);
					break;
				case 5:
					num = ((!object.Equals(((ZoneAssistCardInfoResp)(this)).Info, ((ZoneAssistCardInfoResp)(other)).Info)) ? 7 : 2);
					break;
				case 6:
					num = ((other == this) ? 3 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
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
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_005d;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((ZoneAssistCardInfoResp)(this)).Info.GetHashCode();
					goto IL_0055;
				case 3:
					num2 ^= ((ZoneAssistCardInfoResp)(this)).RetInfo.GetHashCode();
					goto IL_005d;
				case 1:
					{
						if (info_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_0055;
					}
					IL_005d:
					num = 1;
					continue;
					IL_0055:
					num = 0;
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
						goto __obf_state_459_default;
			__obf_state_459_default:
				if (retInfo_ != null)
				{
					goto __obf_state_459_4;
				}
				goto IL_0051;
			__obf_state_459_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_459_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAssistCardInfoResp)(this)).Info));
				goto IL_0026;
			__obf_state_459_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAssistCardInfoResp)(this)).RetInfo));
				goto IL_0051;
			__obf_state_459_0:
				if (info_ != null)
				{
					goto __obf_state_459_1;
				}
				goto IL_0026;
			__obf_state_459_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_459_2;
					}
					return;
				}
			IL_0051:
				goto __obf_state_459_0;
			IL_0026:
				goto __obf_state_459_3;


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
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAssistCardInfoResp)(this)).RetInfo))));
					goto IL_007d;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_007d;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAssistCardInfoResp)(this)).Info))));
					goto IL_00e2;
				case 2:
					if (info_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_00e2;
				case 5:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_00e2:
					num = 5;
					continue;
					IL_007d:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAssistCardInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_460_default;
			__obf_state_460_3:
				((ZoneAssistCardInfoResp)(this)).Info = (ZoneAssistCardInfo)(new ZoneAssistCardInfo());
				goto IL_00fd;
			__obf_state_460_7:
				((ZoneAssistCardInfo)(((ZoneAssistCardInfoResp)(this)).Info)).MergeFrom((ZoneAssistCardInfo)(((ZoneAssistCardInfoResp)(other)).Info));
				goto IL_0097;
			__obf_state_460_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_460_0;
				}
				goto IL_0120;
			__obf_state_460_5:
				((RetInfo)(((ZoneAssistCardInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneAssistCardInfoResp)(other)).RetInfo));
				goto IL_0120;
			__obf_state_460_0:
				if (retInfo_ == null)
				{
					goto __obf_state_460_8;
				}
				goto IL_004c;
			__obf_state_460_6:
				if (other.info_ != null)
				{
					goto __obf_state_460_2;
				}
				goto IL_0097;
			__obf_state_460_8:
				((ZoneAssistCardInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_004c;
			__obf_state_460_2:
				if (info_ == null)
				{
					goto __obf_state_460_3;
				}
				goto IL_00fd;
			__obf_state_460_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0097:
				goto __obf_state_460_4;
			IL_004c:
				goto __obf_state_460_5;
			IL_00fd:
				goto __obf_state_460_7;
			IL_0120:
				goto __obf_state_460_6;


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
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 7:
						((ZoneAssistCardInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0073;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAssistCardInfoResp)(this)).Info));
						break;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAssistCardInfoResp)(this)).RetInfo));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 4 : 2);
						continue;
					case 9:
						((ZoneAssistCardInfoResp)(this)).Info = (ZoneAssistCardInfo)(new ZoneAssistCardInfo());
						goto IL_00b7;
					case 2:
						if (retInfo_ == null)
						{
							num = 7;
							continue;
						}
						goto IL_0073;
					case 4:
						num = ((num2 != (uint)18) ? 3 : 1);
						continue;
					case 1:
						{
							if (info_ == null)
							{
								num = 9;
								continue;
							}
							goto IL_00b7;
						}
						IL_00b7:
						num = 8;
						continue;
						IL_0073:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
