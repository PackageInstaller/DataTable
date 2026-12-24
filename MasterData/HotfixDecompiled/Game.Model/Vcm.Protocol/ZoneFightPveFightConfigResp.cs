namespace Vcm.Protocol
{
	public sealed class ZoneFightPveFightConfigResp : IMessage<ZoneFightPveFightConfigResp>, IMessage, IEquatable<ZoneFightPveFightConfigResp>, IDeepCloneable<ZoneFightPveFightConfigResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneFightPveFightConfigResp> _parser = new MessageParser<ZoneFightPveFightConfigResp>(() => new ZoneFightPveFightConfigResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int InfoFieldNumber = 2;

		private FightConfigInfoMsg info_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPveFightConfigResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePveReflection.Descriptor)).MessageTypes[10];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPveFightConfigResp.Descriptor;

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
		public FightConfigInfoMsg Info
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
		public ZoneFightPveFightConfigResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFightPveFightConfigResp(ZoneFightPveFightConfigResp other)
		{
			int num = 2;
			ZoneFightPveFightConfigResp zoneFightPveFightConfigResp6 = default;
			ZoneFightPveFightConfigResp zoneFightPveFightConfigResp3 = default;
			ZoneFightPveFightConfigResp zoneFightPveFightConfigResp4 = default;
			object obj3 = default;
			ZoneFightPveFightConfigResp zoneFightPveFightConfigResp = default;
			object obj = default;
			while (true)
			{
				ZoneFightPveFightConfigResp zoneFightPveFightConfigResp5;
				object obj4;
				ZoneFightPveFightConfigResp zoneFightPveFightConfigResp2;
				object obj2;
				switch (num)
				{
				case 4:
					zoneFightPveFightConfigResp5 = zoneFightPveFightConfigResp6;
					obj4 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_009d;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneFightPveFightConfigResp6 = this;
						num = 3;
					}
					else
					{
						zoneFightPveFightConfigResp6 = this;
						num = 4;
					}
					break;
				case 3:
					zoneFightPveFightConfigResp5 = zoneFightPveFightConfigResp6;
					obj4 = null;
					goto IL_009d;
				case 0:
					zoneFightPveFightConfigResp2 = zoneFightPveFightConfigResp3;
					obj2 = ((FightConfigInfoMsg)(other.info_)).Clone();
					goto IL_00c4;
				case 5:
					zoneFightPveFightConfigResp4.retInfo_ = (RetInfo)obj3;
					if (other.info_ == null)
					{
						zoneFightPveFightConfigResp3 = this;
						num = 6;
					}
					else
					{
						zoneFightPveFightConfigResp3 = this;
						num = 0;
					}
					break;
				case 6:
					zoneFightPveFightConfigResp2 = zoneFightPveFightConfigResp3;
					obj2 = null;
					goto IL_00c4;
				case 1:
					{
						zoneFightPveFightConfigResp.info_ = (FightConfigInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_009d:
					obj3 = obj4;
					zoneFightPveFightConfigResp4 = zoneFightPveFightConfigResp5;
					num = 5;
					break;
					IL_00c4:
					obj = obj2;
					zoneFightPveFightConfigResp = zoneFightPveFightConfigResp2;
					num = 1;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPveFightConfigResp Clone()
		{
			return new ZoneFightPveFightConfigResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPveFightConfigResp)(this)).Equals((ZoneFightPveFightConfigResp)(other as ZoneFightPveFightConfigResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPveFightConfigResp other)
		{
			int num = ((other == null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other != this) ? 4 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				case 4:
					num = ((!object.Equals(((ZoneFightPveFightConfigResp)(this)).RetInfo, ((ZoneFightPveFightConfigResp)(other)).RetInfo)) ? 2 : 0);
					break;
				case 0:
					num = ((!object.Equals(((ZoneFightPveFightConfigResp)(this)).Info, ((ZoneFightPveFightConfigResp)(other)).Info)) ? 6 : 3);
					break;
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
				case 1:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0070;
				case 5:
					if (info_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00c8;
				case 3:
					num2 ^= ((ZoneFightPveFightConfigResp)(this)).RetInfo.GetHashCode();
					goto IL_0070;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneFightPveFightConfigResp)(this)).Info.GetHashCode()));
						goto IL_00c8;
					}
					IL_00c8:
					num = 1;
					continue;
					IL_0070:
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
						goto __obf_state_1041_default;
			__obf_state_1041_2:
				if (_unknownFields != null)
				{
					goto __obf_state_1041_4;
				}
				return;
			__obf_state_1041_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveFightConfigResp)(this)).Info));
				goto IL_008a;
			__obf_state_1041_0:
				if (info_ != null)
				{
					goto __obf_state_1041_1;
				}
				goto IL_008a;
			__obf_state_1041_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1041_3;
				}
				goto IL_003e;
			__obf_state_1041_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveFightConfigResp)(this)).RetInfo));
				goto IL_003e;
			__obf_state_1041_4:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_008a:
				goto __obf_state_1041_2;
			IL_003e:
				goto __obf_state_1041_0;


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
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00d7;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveFightConfigResp)(this)).RetInfo))));
					goto IL_00d7;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveFightConfigResp)(this)).Info));
					goto IL_00e2;
				case 4:
					{
						if (info_ != null)
						{
							num = 1;
							continue;
						}
						goto IL_00e2;
					}
					IL_00e2:
					num = 2;
					continue;
					IL_00d7:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPveFightConfigResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1042_default;
			__obf_state_1042_7:
				if (retInfo_ == null)
				{
					goto __obf_state_1042_8;
				}
				goto IL_012b;
			__obf_state_1042_8:
				((ZoneFightPveFightConfigResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_012b;
			__obf_state_1042_6:
				((FightConfigInfoMsg)(((ZoneFightPveFightConfigResp)(this)).Info)).MergeFrom((FightConfigInfoMsg)(((ZoneFightPveFightConfigResp)(other)).Info));
				goto IL_0044;
			__obf_state_1042_4:
				if (other.info_ != null)
				{
					goto __obf_state_1042_5;
				}
				goto IL_0044;
			__obf_state_1042_5:
				if (info_ == null)
				{
					goto __obf_state_1042_0;
				}
				goto IL_0072;
			__obf_state_1042_1:
				((RetInfo)(((ZoneFightPveFightConfigResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneFightPveFightConfigResp)(other)).RetInfo));
				goto IL_009c;
			__obf_state_1042_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1042_7;
				}
				goto IL_009c;
			__obf_state_1042_0:
				((ZoneFightPveFightConfigResp)(this)).Info = (FightConfigInfoMsg)(new FightConfigInfoMsg());
				goto IL_0072;
			__obf_state_1042_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009c:
				goto __obf_state_1042_4;
			IL_0072:
				goto __obf_state_1042_6;
			IL_012b:
				goto __obf_state_1042_1;
			IL_0044:
				goto __obf_state_1042_2;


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
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if (info_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_0158;
					case 7:
						((ZoneFightPveFightConfigResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0140;
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveFightConfigResp)(this)).Info));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 4 : 0);
						continue;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					case 5:
						((ZoneFightPveFightConfigResp)(this)).Info = (FightConfigInfoMsg)(new FightConfigInfoMsg());
						goto IL_0158;
					case 0:
						if (retInfo_ == null)
						{
							num = 7;
							continue;
						}
						goto IL_0140;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveFightConfigResp)(this)).RetInfo));
						break;
					case 4:
						{
							num = ((num2 == (uint)18) ? 2 : 3);
							continue;
						}
						IL_0140:
						num = 1;
						continue;
						IL_0158:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
