namespace Vcm.Protocol
{
	public sealed class ZoneArenaMainInfoResp : IMessage<ZoneArenaMainInfoResp>, IMessage, IEquatable<ZoneArenaMainInfoResp>, IDeepCloneable<ZoneArenaMainInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneArenaMainInfoResp> _parser = new MessageParser<ZoneArenaMainInfoResp>(() => new ZoneArenaMainInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int MainInfoFieldNumber = 2;

		private ZoneArenaMainInfo mainInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaMainInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaMainInfoResp.Descriptor;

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
		public ZoneArenaMainInfoResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneArenaMainInfoResp(ZoneArenaMainInfoResp other)
		{
			int num = 5;
			ZoneArenaMainInfoResp zoneArenaMainInfoResp6 = default;
			ZoneArenaMainInfoResp zoneArenaMainInfoResp3 = default;
			ZoneArenaMainInfoResp zoneArenaMainInfoResp2 = default;
			object obj2 = default;
			ZoneArenaMainInfoResp zoneArenaMainInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneArenaMainInfoResp zoneArenaMainInfoResp5;
				object obj4;
				ZoneArenaMainInfoResp zoneArenaMainInfoResp4;
				object obj3;
				switch (num)
				{
				case 4:
					zoneArenaMainInfoResp5 = zoneArenaMainInfoResp6;
					obj4 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_009d;
				case 6:
					zoneArenaMainInfoResp5 = zoneArenaMainInfoResp6;
					obj4 = null;
					goto IL_009d;
				case 2:
					zoneArenaMainInfoResp4 = zoneArenaMainInfoResp3;
					obj3 = null;
					goto IL_00c4;
				case 3:
					zoneArenaMainInfoResp4 = zoneArenaMainInfoResp3;
					obj3 = ((ZoneArenaMainInfo)(other.mainInfo_)).Clone();
					goto IL_00c4;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneArenaMainInfoResp6 = this;
						num = 6;
					}
					else
					{
						zoneArenaMainInfoResp6 = this;
						num = 4;
					}
					break;
				case 0:
					zoneArenaMainInfoResp2.retInfo_ = (RetInfo)obj2;
					if (other.mainInfo_ == null)
					{
						zoneArenaMainInfoResp3 = this;
						num = 2;
					}
					else
					{
						zoneArenaMainInfoResp3 = this;
						num = 3;
					}
					break;
				case 1:
					{
						zoneArenaMainInfoResp.mainInfo_ = (ZoneArenaMainInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00c4:
					obj = obj3;
					zoneArenaMainInfoResp = zoneArenaMainInfoResp4;
					num = 1;
					break;
					IL_009d:
					obj2 = obj4;
					zoneArenaMainInfoResp2 = zoneArenaMainInfoResp5;
					num = 0;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaMainInfoResp Clone()
		{
			return new ZoneArenaMainInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaMainInfoResp)(this)).Equals((ZoneArenaMainInfoResp)(other as ZoneArenaMainInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaMainInfoResp other)
		{
			int num = ((other != null) ? 1 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((!object.Equals(((ZoneArenaMainInfoResp)(this)).RetInfo, ((ZoneArenaMainInfoResp)(other)).RetInfo)) ? 5 : 2);
					break;
				case 2:
					num = ((!object.Equals(((ZoneArenaMainInfoResp)(this)).MainInfo, ((ZoneArenaMainInfoResp)(other)).MainInfo)) ? 0 : 7);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = ((other == this) ? 6 : 3);
					break;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneArenaMainInfoResp)(this)).MainInfo.GetHashCode()));
					goto IL_008a;
				case 3:
					if (mainInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_008a;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00a0;
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 4:
					num2 ^= ((ZoneArenaMainInfoResp)(this)).RetInfo.GetHashCode();
					goto IL_00a0;
				case 5:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_008a:
					num = 0;
					continue;
					IL_00a0:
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
						goto __obf_state_415_default;
			__obf_state_415_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaMainInfoResp)(this)).RetInfo));
				goto IL_00a3;
			__obf_state_415_3:
				if (mainInfo_ != null)
				{
					goto __obf_state_415_4;
				}
				goto IL_00ae;
			__obf_state_415_default:
				if (retInfo_ != null)
				{
					goto __obf_state_415_5;
				}
				goto IL_00a3;
			__obf_state_415_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaMainInfoResp)(this)).MainInfo));
				goto IL_00ae;
			__obf_state_415_1:
				if (_unknownFields != null)
				{
					goto __obf_state_415_0;
				}
				return;
			__obf_state_415_0:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00ae:
				goto __obf_state_415_1;
			IL_00a3:
				goto __obf_state_415_3;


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
				case 3:
					if (mainInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00c2;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaMainInfoResp)(this)).RetInfo))));
					goto IL_00ac;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_00ac;
				case 5:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 4:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaMainInfoResp)(this)).MainInfo));
						goto IL_00c2;
					}
					IL_00c2:
					num = 2;
					continue;
					IL_00ac:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaMainInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_416_default;
			__obf_state_416_5:
				((ZoneArenaMainInfo)(((ZoneArenaMainInfoResp)(this)).MainInfo)).MergeFrom((ZoneArenaMainInfo)(((ZoneArenaMainInfoResp)(other)).MainInfo));
				goto IL_00f8;
			__obf_state_416_2:
				((RetInfo)(((ZoneArenaMainInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneArenaMainInfoResp)(other)).RetInfo));
				goto IL_00b5;
			__obf_state_416_3:
				if (other.mainInfo_ != null)
				{
					goto __obf_state_416_6;
				}
				goto IL_00f8;
			__obf_state_416_8:
				((ZoneArenaMainInfoResp)(this)).MainInfo = (ZoneArenaMainInfo)(new ZoneArenaMainInfo());
				goto IL_00aa;
			__obf_state_416_6:
				if (mainInfo_ == null)
				{
					goto __obf_state_416_8;
				}
				goto IL_00aa;
			__obf_state_416_1:
				((ZoneArenaMainInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0082;
			__obf_state_416_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_416_4;
				}
				goto IL_00b5;
			__obf_state_416_4:
				if (retInfo_ == null)
				{
					goto __obf_state_416_1;
				}
				goto IL_0082;
			__obf_state_416_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00b5:
				goto __obf_state_416_3;
			IL_0082:
				goto __obf_state_416_2;
			IL_00aa:
				goto __obf_state_416_5;
			IL_00f8:
				goto __obf_state_416_0;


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
					default:
						num = ((num2 == (uint)(10)) ? 5 : 6);
						continue;
					case 5:
						if (retInfo_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_00cb;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 4:
						((ZoneArenaMainInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00cb;
					case 6:
						num = ((num2 == (uint)18) ? 0 : 2);
						continue;
					case 9:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaMainInfoResp)(this)).MainInfo));
						break;
					case 0:
						if (mainInfo_ == null)
						{
							num = 8;
							continue;
						}
						goto IL_0142;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaMainInfoResp)(this)).RetInfo));
						break;
					case 8:
						((ZoneArenaMainInfoResp)(this)).MainInfo = (ZoneArenaMainInfo)(new ZoneArenaMainInfo());
						goto IL_0142;
					case 2:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_00cb:
						num = 7;
						continue;
						IL_0142:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
