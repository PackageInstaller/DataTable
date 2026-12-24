namespace Vcm.Protocol
{
	public sealed class ZoneAssistCardLevelInfoResp : IMessage<ZoneAssistCardLevelInfoResp>, IMessage, IEquatable<ZoneAssistCardLevelInfoResp>, IDeepCloneable<ZoneAssistCardLevelInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneAssistCardLevelInfoResp> _parser = new MessageParser<ZoneAssistCardLevelInfoResp>(() => new ZoneAssistCardLevelInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int InfoFieldNumber = 2;

		private ZoneAssistCardLevelInfo info_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAssistCardLevelInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleAssistCardReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAssistCardLevelInfoResp.Descriptor;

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
		public ZoneAssistCardLevelInfo Info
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
		public ZoneAssistCardLevelInfoResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardLevelInfoResp(ZoneAssistCardLevelInfoResp other)
		{
			int num = 5;
			ZoneAssistCardLevelInfoResp zoneAssistCardLevelInfoResp5 = default;
			ZoneAssistCardLevelInfoResp zoneAssistCardLevelInfoResp3 = default;
			ZoneAssistCardLevelInfoResp zoneAssistCardLevelInfoResp2 = default;
			object obj2 = default;
			ZoneAssistCardLevelInfoResp zoneAssistCardLevelInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneAssistCardLevelInfoResp zoneAssistCardLevelInfoResp4;
				object obj3;
				ZoneAssistCardLevelInfoResp zoneAssistCardLevelInfoResp6;
				object obj4;
				switch (num)
				{
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneAssistCardLevelInfoResp5 = this;
						num = 1;
					}
					else
					{
						zoneAssistCardLevelInfoResp5 = this;
						num = 3;
					}
					break;
				case 6:
					zoneAssistCardLevelInfoResp4 = zoneAssistCardLevelInfoResp3;
					obj3 = ((ZoneAssistCardLevelInfo)(other.info_)).Clone();
					goto IL_00c4;
				case 3:
					zoneAssistCardLevelInfoResp6 = zoneAssistCardLevelInfoResp5;
					obj4 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_009d;
				case 1:
					zoneAssistCardLevelInfoResp6 = zoneAssistCardLevelInfoResp5;
					obj4 = null;
					goto IL_009d;
				case 4:
					zoneAssistCardLevelInfoResp4 = zoneAssistCardLevelInfoResp3;
					obj3 = null;
					goto IL_00c4;
				case 2:
					zoneAssistCardLevelInfoResp2.retInfo_ = (RetInfo)obj2;
					if (other.info_ == null)
					{
						zoneAssistCardLevelInfoResp3 = this;
						num = 4;
					}
					else
					{
						zoneAssistCardLevelInfoResp3 = this;
						num = 6;
					}
					break;
				case 0:
					{
						zoneAssistCardLevelInfoResp.info_ = (ZoneAssistCardLevelInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00c4:
					obj = obj3;
					zoneAssistCardLevelInfoResp = zoneAssistCardLevelInfoResp4;
					num = 0;
					break;
					IL_009d:
					obj2 = obj4;
					zoneAssistCardLevelInfoResp2 = zoneAssistCardLevelInfoResp6;
					num = 2;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardLevelInfoResp Clone()
		{
			return new ZoneAssistCardLevelInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAssistCardLevelInfoResp)(this)).Equals((ZoneAssistCardLevelInfoResp)(other as ZoneAssistCardLevelInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAssistCardLevelInfoResp other)
		{
			int num = ((other != null) ? 7 : 0);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((!object.Equals(((ZoneAssistCardLevelInfoResp)(this)).RetInfo, ((ZoneAssistCardLevelInfoResp)(other)).RetInfo)) ? 5 : 3);
					break;
				case 5:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 7:
					num = ((other == this) ? 1 : 6);
					break;
				case 2:
					return (byte)(0) != 0;
				case 3:
					num = (object.Equals(((ZoneAssistCardLevelInfoResp)(this)).Info, ((ZoneAssistCardLevelInfoResp)(other)).Info) ? 4 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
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
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00c8;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneAssistCardLevelInfoResp)(this)).RetInfo.GetHashCode()));
					goto IL_00c8;
				case 3:
					num2 ^= ((ZoneAssistCardLevelInfoResp)(this)).Info.GetHashCode();
					goto IL_00d3;
				case 4:
					{
						if (info_ != null)
						{
							num = 3;
							continue;
						}
						goto IL_00d3;
					}
					IL_00d3:
					num = 5;
					continue;
					IL_00c8:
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
						goto __obf_state_467_default;
			__obf_state_467_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_467_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAssistCardLevelInfoResp)(this)).RetInfo));
				goto IL_00de;
			__obf_state_467_default:
				if (retInfo_ != null)
				{
					goto __obf_state_467_1;
				}
				goto IL_00de;
			__obf_state_467_0:
				if (info_ != null)
				{
					goto __obf_state_467_3;
				}
				goto IL_00c9;
			__obf_state_467_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAssistCardLevelInfoResp)(this)).Info));
				goto IL_00c9;
			__obf_state_467_5:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_467_2;
					}
					return;
				}
			IL_00de:
				goto __obf_state_467_0;
			IL_00c9:
				goto __obf_state_467_5;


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
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAssistCardLevelInfoResp)(this)).Info))));
					goto IL_00a9;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAssistCardLevelInfoResp)(this)).RetInfo))));
					goto IL_0060;
				case 5:
					if (info_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00a9;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0060;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0060:
					num = 5;
					continue;
					IL_00a9:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAssistCardLevelInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_468_default;
			__obf_state_468_8:
				((ZoneAssistCardLevelInfo)(((ZoneAssistCardLevelInfoResp)(this)).Info)).MergeFrom((ZoneAssistCardLevelInfo)(((ZoneAssistCardLevelInfoResp)(other)).Info));
				goto IL_0125;
			__obf_state_468_7:
				((ZoneAssistCardLevelInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00c4;
			__obf_state_468_3:
				((RetInfo)(((ZoneAssistCardLevelInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneAssistCardLevelInfoResp)(other)).RetInfo));
				goto IL_007a;
			__obf_state_468_2:
				if (retInfo_ == null)
				{
					goto __obf_state_468_7;
				}
				goto IL_00c4;
			__obf_state_468_6:
				if (info_ == null)
				{
					goto __obf_state_468_4;
				}
				goto IL_00a4;
			__obf_state_468_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_468_2;
				}
				goto IL_007a;
			__obf_state_468_4:
				((ZoneAssistCardLevelInfoResp)(this)).Info = (ZoneAssistCardLevelInfo)(new ZoneAssistCardLevelInfo());
				goto IL_00a4;
			__obf_state_468_5:
				if (other.info_ != null)
				{
					goto __obf_state_468_6;
				}
				goto IL_0125;
			__obf_state_468_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00c4:
				goto __obf_state_468_3;
			IL_00a4:
				goto __obf_state_468_8;
			IL_0125:
				goto __obf_state_468_1;
			IL_007a:
				goto __obf_state_468_5;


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
						num = 8;
						continue;
					case 0:
						if (info_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_00b1;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAssistCardLevelInfoResp)(this)).RetInfo));
						break;
					case 1:
						((ZoneAssistCardLevelInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00a6;
					case 4:
						num = ((num2 == (uint)18) ? 0 : 7);
						continue;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((ZoneAssistCardLevelInfoResp)(this)).Info = (ZoneAssistCardLevelInfo)(new ZoneAssistCardLevelInfo());
						goto IL_00b1;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAssistCardLevelInfoResp)(this)).Info));
						break;
					case 9:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_00a6;
					default:
						{
							num = ((num2 == (uint)(10)) ? 9 : 4);
							continue;
						}
						IL_00a6:
						num = 3;
						continue;
						IL_00b1:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
