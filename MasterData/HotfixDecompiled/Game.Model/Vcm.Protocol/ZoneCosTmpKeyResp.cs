namespace Vcm.Protocol
{
	public sealed class ZoneCosTmpKeyResp : IMessage<ZoneCosTmpKeyResp>, IMessage, IEquatable<ZoneCosTmpKeyResp>, IDeepCloneable<ZoneCosTmpKeyResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCosTmpKeyResp> _parser = new MessageParser<ZoneCosTmpKeyResp>(() => new ZoneCosTmpKeyResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int InfoFieldNumber = 2;

		private CosTmpKeyInfo info_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCosTmpKeyResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[56];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCosTmpKeyResp.Descriptor;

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
		public CosTmpKeyInfo Info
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
		public ZoneCosTmpKeyResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCosTmpKeyResp(ZoneCosTmpKeyResp other)
		{
			int num = 6;
			ZoneCosTmpKeyResp zoneCosTmpKeyResp3 = default;
			ZoneCosTmpKeyResp zoneCosTmpKeyResp6 = default;
			ZoneCosTmpKeyResp zoneCosTmpKeyResp2 = default;
			object obj2 = default;
			ZoneCosTmpKeyResp zoneCosTmpKeyResp = default;
			object obj = default;
			while (true)
			{
				ZoneCosTmpKeyResp zoneCosTmpKeyResp4;
				object obj3;
				ZoneCosTmpKeyResp zoneCosTmpKeyResp5;
				object obj4;
				switch (num)
				{
				case 4:
					zoneCosTmpKeyResp4 = zoneCosTmpKeyResp3;
					obj3 = null;
					goto IL_00ca;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneCosTmpKeyResp6 = this;
						num = 5;
					}
					else
					{
						zoneCosTmpKeyResp6 = this;
						num = 2;
					}
					break;
				case 0:
					zoneCosTmpKeyResp4 = zoneCosTmpKeyResp3;
					obj3 = ((CosTmpKeyInfo)(other.info_)).Clone();
					goto IL_00ca;
				case 5:
					zoneCosTmpKeyResp5 = zoneCosTmpKeyResp6;
					obj4 = null;
					goto IL_00a3;
				case 2:
					zoneCosTmpKeyResp5 = zoneCosTmpKeyResp6;
					obj4 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00a3;
				case 3:
					zoneCosTmpKeyResp2.retInfo_ = (RetInfo)obj2;
					if (other.info_ == null)
					{
						zoneCosTmpKeyResp3 = this;
						num = 4;
					}
					else
					{
						zoneCosTmpKeyResp3 = this;
						num = 0;
					}
					break;
				case 1:
					{
						zoneCosTmpKeyResp.info_ = (CosTmpKeyInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00ca:
					obj = obj3;
					zoneCosTmpKeyResp = zoneCosTmpKeyResp4;
					num = 1;
					break;
					IL_00a3:
					obj2 = obj4;
					zoneCosTmpKeyResp2 = zoneCosTmpKeyResp5;
					num = 3;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCosTmpKeyResp Clone()
		{
			return new ZoneCosTmpKeyResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCosTmpKeyResp)(this)).Equals((ZoneCosTmpKeyResp)(other as ZoneCosTmpKeyResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCosTmpKeyResp other)
		{
			int num = ((other == null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (object.Equals(((ZoneCosTmpKeyResp)(this)).RetInfo, ((ZoneCosTmpKeyResp)(other)).RetInfo) ? 2 : 4);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other != this) ? 0 : 6);
					break;
				case 2:
					num = ((!object.Equals(((ZoneCosTmpKeyResp)(this)).Info, ((ZoneCosTmpKeyResp)(other)).Info)) ? 7 : 3);
					break;
				case 4:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (info_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00bc;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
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
					goto IL_007b;
				case 4:
					num2 ^= ((ZoneCosTmpKeyResp)(this)).RetInfo.GetHashCode();
					goto IL_007b;
				case 2:
					num2 ^= ((ZoneCosTmpKeyResp)(this)).Info.GetHashCode();
					goto IL_00bc;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_007b:
					num = 1;
					continue;
					IL_00bc:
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
						goto __obf_state_577_default;
			__obf_state_577_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCosTmpKeyResp)(this)).RetInfo));
				goto IL_0083;
			__obf_state_577_5:
				if (_unknownFields != null)
				{
					goto __obf_state_577_0;
				}
				return;
			__obf_state_577_default:
				if (retInfo_ != null)
				{
					goto __obf_state_577_3;
				}
				goto IL_0083;
			__obf_state_577_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCosTmpKeyResp)(this)).Info));
				goto IL_0061;
			__obf_state_577_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_577_2:
				{
					if (info_ != null)
					{
						goto __obf_state_577_1;
					}
					goto IL_0061;
				}
			IL_0083:
				goto __obf_state_577_2;
			IL_0061:
				goto __obf_state_577_5;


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
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCosTmpKeyResp)(this)).Info))));
					goto IL_0079;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					if (info_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0079;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCosTmpKeyResp)(this)).RetInfo))));
					goto IL_00f0;
				default:
					{
						num2 = 0;
						if (retInfo_ != null)
						{
							num = 4;
							continue;
						}
						goto IL_00f0;
					}
					IL_00f0:
					num = 1;
					continue;
					IL_0079:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCosTmpKeyResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_578_default;
			__obf_state_578_8:
				((ZoneCosTmpKeyResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00a8;
			__obf_state_578_6:
				((ZoneCosTmpKeyResp)(this)).Info = (CosTmpKeyInfo)(new CosTmpKeyInfo());
				goto IL_00d7;
			__obf_state_578_1:
				if (info_ == null)
				{
					goto __obf_state_578_6;
				}
				goto IL_00d7;
			__obf_state_578_5:
				((RetInfo)(((ZoneCosTmpKeyResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCosTmpKeyResp)(other)).RetInfo));
				goto IL_003a;
			__obf_state_578_0:
				if (other.info_ != null)
				{
					goto __obf_state_578_1;
				}
				goto IL_0073;
			__obf_state_578_4:
				if (retInfo_ == null)
				{
					goto __obf_state_578_8;
				}
				goto IL_00a8;
			__obf_state_578_7:
				((CosTmpKeyInfo)(((ZoneCosTmpKeyResp)(this)).Info)).MergeFrom((CosTmpKeyInfo)(((ZoneCosTmpKeyResp)(other)).Info));
				goto IL_0073;
			__obf_state_578_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_578_4;
				}
				goto IL_003a;
			__obf_state_578_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00d7:
				goto __obf_state_578_7;
			IL_0073:
				goto __obf_state_578_3;
			IL_003a:
				goto __obf_state_578_0;
			IL_00a8:
				goto __obf_state_578_5;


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
				int num = 9;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (info_ == null)
						{
							num = 8;
							continue;
						}
						goto IL_0167;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCosTmpKeyResp)(this)).Info));
						break;
					case 4:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_0141;
					case 8:
						((ZoneCosTmpKeyResp)(this)).Info = (CosTmpKeyInfo)(new CosTmpKeyInfo());
						goto IL_0167;
					case 2:
						num = ((num2 != (uint)18) ? 5 : 3);
						continue;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 7;
						continue;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 4);
						continue;
					case 1:
						((ZoneCosTmpKeyResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0141;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCosTmpKeyResp)(this)).RetInfo));
							break;
						}
						IL_0167:
						num = 0;
						continue;
						IL_0141:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
