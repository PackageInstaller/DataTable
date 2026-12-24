namespace Vcm.Protocol
{
	public sealed class ZoneArenaSelectStyleResp : IMessage<ZoneArenaSelectStyleResp>, IMessage, IEquatable<ZoneArenaSelectStyleResp>, IDeepCloneable<ZoneArenaSelectStyleResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneArenaSelectStyleResp> _parser = new MessageParser<ZoneArenaSelectStyleResp>(() => new ZoneArenaSelectStyleResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int MainInfoFieldNumber = 2;

		private ZoneArenaMainInfo mainInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaSelectStyleResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[14];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaSelectStyleResp.Descriptor;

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
		public ZoneArenaMainInfo MainInfo
		{
			get
			{
				return mainInfo_;
			}
			set
			{
				mainInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaSelectStyleResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneArenaSelectStyleResp(ZoneArenaSelectStyleResp other)
		{
			int num = 3;
			ZoneArenaSelectStyleResp zoneArenaSelectStyleResp4 = default;
			object obj3 = default;
			ZoneArenaSelectStyleResp zoneArenaSelectStyleResp5 = default;
			ZoneArenaSelectStyleResp zoneArenaSelectStyleResp3 = default;
			ZoneArenaSelectStyleResp zoneArenaSelectStyleResp = default;
			object obj = default;
			while (true)
			{
				ZoneArenaSelectStyleResp zoneArenaSelectStyleResp2;
				object obj2;
				ZoneArenaSelectStyleResp zoneArenaSelectStyleResp6;
				object obj4;
				switch (num)
				{
				case 6:
					zoneArenaSelectStyleResp4.retInfo_ = (RetInfo)obj3;
					if (other.mainInfo_ == null)
					{
						zoneArenaSelectStyleResp5 = this;
						num = 5;
					}
					else
					{
						zoneArenaSelectStyleResp5 = this;
						num = 4;
					}
					break;
				case 1:
					zoneArenaSelectStyleResp2 = zoneArenaSelectStyleResp3;
					obj2 = null;
					goto IL_009d;
				case 5:
					zoneArenaSelectStyleResp6 = zoneArenaSelectStyleResp5;
					obj4 = null;
					goto IL_00c4;
				case 4:
					zoneArenaSelectStyleResp6 = zoneArenaSelectStyleResp5;
					obj4 = ((ZoneArenaMainInfo)(other.mainInfo_)).Clone();
					goto IL_00c4;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneArenaSelectStyleResp3 = this;
						num = 1;
					}
					else
					{
						zoneArenaSelectStyleResp3 = this;
						num = 2;
					}
					break;
				case 2:
					zoneArenaSelectStyleResp2 = zoneArenaSelectStyleResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_009d;
				case 0:
					{
						zoneArenaSelectStyleResp.mainInfo_ = (ZoneArenaMainInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_009d:
					obj3 = obj2;
					zoneArenaSelectStyleResp4 = zoneArenaSelectStyleResp2;
					num = 6;
					break;
					IL_00c4:
					obj = obj4;
					zoneArenaSelectStyleResp = zoneArenaSelectStyleResp6;
					num = 0;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaSelectStyleResp Clone()
		{
			return new ZoneArenaSelectStyleResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaSelectStyleResp)(this)).Equals((ZoneArenaSelectStyleResp)(other as ZoneArenaSelectStyleResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaSelectStyleResp other)
		{
			int num = ((other != null) ? 4 : 6);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other == this) ? 2 : 3);
					break;
				case 3:
					num = (object.Equals(((ZoneArenaSelectStyleResp)(this)).RetInfo, ((ZoneArenaSelectStyleResp)(other)).RetInfo) ? 0 : 1);
					break;
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 0:
					num = ((!object.Equals(((ZoneArenaSelectStyleResp)(this)).MainInfo, ((ZoneArenaSelectStyleResp)(other)).MainInfo)) ? 5 : 7);
					break;
				case 7:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0096;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 ^= ((ZoneArenaSelectStyleResp)(this)).RetInfo.GetHashCode();
					goto IL_0096;
				case 1:
					if (mainInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_005b;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneArenaSelectStyleResp)(this)).MainInfo.GetHashCode()));
					goto IL_005b;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 5;
							continue;
						}
						break;
					}
					IL_0096:
					num = 1;
					continue;
					IL_005b:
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
						goto __obf_state_425_default;
			__obf_state_425_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_425_default:
				if (retInfo_ != null)
				{
					goto __obf_state_425_5;
				}
				goto IL_009f;
			__obf_state_425_3:
				if (_unknownFields != null)
				{
					goto __obf_state_425_0;
				}
				return;
			__obf_state_425_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaSelectStyleResp)(this)).RetInfo));
				goto IL_009f;
			__obf_state_425_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaSelectStyleResp)(this)).MainInfo));
				goto IL_00dd;
			__obf_state_425_1:
				{
					if (mainInfo_ != null)
					{
						goto __obf_state_425_2;
					}
					goto IL_00dd;
				}
			IL_00dd:
				goto __obf_state_425_3;
			IL_009f:
				goto __obf_state_425_1;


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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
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
					goto IL_00e4;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaSelectStyleResp)(this)).MainInfo));
					goto IL_00a8;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaSelectStyleResp)(this)).RetInfo));
					goto IL_00e4;
				case 4:
					{
						if (mainInfo_ != null)
						{
							num = 5;
							continue;
						}
						goto IL_00a8;
					}
					IL_00a8:
					num = 2;
					continue;
					IL_00e4:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaSelectStyleResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_426_default;
			__obf_state_426_1:
				((ZoneArenaSelectStyleResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0122;
			__obf_state_426_2:
				((RetInfo)(((ZoneArenaSelectStyleResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneArenaSelectStyleResp)(other)).RetInfo));
				goto IL_00ce;
			__obf_state_426_0:
				if (other.mainInfo_ != null)
				{
					goto __obf_state_426_4;
				}
				goto IL_009c;
			__obf_state_426_3:
				((ZoneArenaSelectStyleResp)(this)).MainInfo = (ZoneArenaMainInfo)(new ZoneArenaMainInfo());
				goto IL_00b1;
			__obf_state_426_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_426_6;
				}
				goto IL_00ce;
			__obf_state_426_8:
				((ZoneArenaMainInfo)(((ZoneArenaSelectStyleResp)(this)).MainInfo)).MergeFrom((ZoneArenaMainInfo)(((ZoneArenaSelectStyleResp)(other)).MainInfo));
				goto IL_009c;
			__obf_state_426_4:
				if (mainInfo_ == null)
				{
					goto __obf_state_426_3;
				}
				goto IL_00b1;
			__obf_state_426_6:
				if (retInfo_ == null)
				{
					goto __obf_state_426_1;
				}
				goto IL_0122;
			__obf_state_426_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00ce:
				goto __obf_state_426_0;
			IL_00b1:
				goto __obf_state_426_8;
			IL_0122:
				goto __obf_state_426_2;
			IL_009c:
				goto __obf_state_426_5;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaSelectStyleResp)(this)).MainInfo));
						break;
					case 7:
						if (retInfo_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_0081;
					case 9:
						((ZoneArenaSelectStyleResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0081;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 3 : 7);
						continue;
					case 3:
						num = ((num2 == (uint)18) ? 4 : 8);
						continue;
					case 4:
						if (mainInfo_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_005e;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 6:
						((ZoneArenaSelectStyleResp)(this)).MainInfo = (ZoneArenaMainInfo)(new ZoneArenaMainInfo());
						goto IL_005e;
					case 5:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaSelectStyleResp)(this)).RetInfo));
							break;
						}
						IL_0081:
						num = 5;
						continue;
						IL_005e:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
