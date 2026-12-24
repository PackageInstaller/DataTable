namespace Vcm.Protocol
{
	public sealed class ZoneCoachTowerPrivilegeSwitchResp : IMessage<ZoneCoachTowerPrivilegeSwitchResp>, IMessage, IEquatable<ZoneCoachTowerPrivilegeSwitchResp>, IDeepCloneable<ZoneCoachTowerPrivilegeSwitchResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCoachTowerPrivilegeSwitchResp> _parser = new MessageParser<ZoneCoachTowerPrivilegeSwitchResp>(() => new ZoneCoachTowerPrivilegeSwitchResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int PrivilegeInfoFieldNumber = 2;

		private ZoneCoachTowerPrivilegeInfo privilegeInfo_;

		public const int LastSupplyTsFieldNumber = 3;

		private long lastSupplyTs_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCoachTowerPrivilegeSwitchResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCoachTowerReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCoachTowerPrivilegeSwitchResp.Descriptor;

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
		public ZoneCoachTowerPrivilegeInfo PrivilegeInfo
		{
			get
			{
				return privilegeInfo_;
			}
			set
			{
				privilegeInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long LastSupplyTs
		{
			get
			{
				return lastSupplyTs_;
			}
			set
			{
				lastSupplyTs_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCoachTowerPrivilegeSwitchResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCoachTowerPrivilegeSwitchResp(ZoneCoachTowerPrivilegeSwitchResp other)
		{
			int num = 6;
			ZoneCoachTowerPrivilegeSwitchResp zoneCoachTowerPrivilegeSwitchResp6 = default;
			ZoneCoachTowerPrivilegeSwitchResp zoneCoachTowerPrivilegeSwitchResp3 = default;
			ZoneCoachTowerPrivilegeSwitchResp zoneCoachTowerPrivilegeSwitchResp4 = default;
			object obj3 = default;
			ZoneCoachTowerPrivilegeSwitchResp zoneCoachTowerPrivilegeSwitchResp = default;
			object obj = default;
			while (true)
			{
				ZoneCoachTowerPrivilegeSwitchResp zoneCoachTowerPrivilegeSwitchResp5;
				object obj4;
				ZoneCoachTowerPrivilegeSwitchResp zoneCoachTowerPrivilegeSwitchResp2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneCoachTowerPrivilegeSwitchResp5 = zoneCoachTowerPrivilegeSwitchResp6;
					obj4 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_009d;
				case 5:
					zoneCoachTowerPrivilegeSwitchResp5 = zoneCoachTowerPrivilegeSwitchResp6;
					obj4 = null;
					goto IL_009d;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneCoachTowerPrivilegeSwitchResp6 = this;
						num = 5;
					}
					else
					{
						zoneCoachTowerPrivilegeSwitchResp6 = this;
						num = 0;
					}
					break;
				case 4:
					zoneCoachTowerPrivilegeSwitchResp2 = zoneCoachTowerPrivilegeSwitchResp3;
					obj2 = null;
					goto IL_00c4;
				case 2:
					zoneCoachTowerPrivilegeSwitchResp4.retInfo_ = (RetInfo)obj3;
					if (other.privilegeInfo_ == null)
					{
						zoneCoachTowerPrivilegeSwitchResp3 = this;
						num = 4;
					}
					else
					{
						zoneCoachTowerPrivilegeSwitchResp3 = this;
						num = 3;
					}
					break;
				case 3:
					zoneCoachTowerPrivilegeSwitchResp2 = zoneCoachTowerPrivilegeSwitchResp3;
					obj2 = ((ZoneCoachTowerPrivilegeInfo)(other.privilegeInfo_)).Clone();
					goto IL_00c4;
				case 1:
					{
						zoneCoachTowerPrivilegeSwitchResp.privilegeInfo_ = (ZoneCoachTowerPrivilegeInfo)obj;
						lastSupplyTs_ = other.lastSupplyTs_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_009d:
					obj3 = obj4;
					zoneCoachTowerPrivilegeSwitchResp4 = zoneCoachTowerPrivilegeSwitchResp5;
					num = 2;
					break;
					IL_00c4:
					obj = obj2;
					zoneCoachTowerPrivilegeSwitchResp = zoneCoachTowerPrivilegeSwitchResp2;
					num = 1;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCoachTowerPrivilegeSwitchResp Clone()
		{
			return new ZoneCoachTowerPrivilegeSwitchResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCoachTowerPrivilegeSwitchResp)(this)).Equals((ZoneCoachTowerPrivilegeSwitchResp)(other as ZoneCoachTowerPrivilegeSwitchResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCoachTowerPrivilegeSwitchResp other)
		{
			int num = ((other == null) ? 1 : 4);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((ZoneCoachTowerPrivilegeSwitchResp)(this)).LastSupplyTs == ((ZoneCoachTowerPrivilegeSwitchResp)(other)).LastSupplyTs) ? 6 : 3);
					break;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = (object.Equals(((ZoneCoachTowerPrivilegeSwitchResp)(this)).PrivilegeInfo, ((ZoneCoachTowerPrivilegeSwitchResp)(other)).PrivilegeInfo) ? 2 : 0);
					break;
				case 7:
					return (byte)(1) != 0;
				case 9:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 7 : 8);
					break;
				case 8:
					num = ((!object.Equals(((ZoneCoachTowerPrivilegeSwitchResp)(this)).RetInfo, ((ZoneCoachTowerPrivilegeSwitchResp)(other)).RetInfo)) ? 9 : 5);
					break;
				case 6:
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
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0062;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneCoachTowerPrivilegeSwitchResp)(this)).PrivilegeInfo.GetHashCode()));
					goto IL_00a9;
				case 1:
					if (((ZoneCoachTowerPrivilegeSwitchResp)(this)).LastSupplyTs != 0L)
					{
						num = 6;
						continue;
					}
					goto IL_00c9;
				case 7:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 6:
					num2 ^= ((ZoneCoachTowerPrivilegeSwitchResp)(this)).LastSupplyTs.GetHashCode();
					goto IL_00c9;
				case 3:
					if (privilegeInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00a9;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					{
						num2 ^= ((ZoneCoachTowerPrivilegeSwitchResp)(this)).RetInfo.GetHashCode();
						goto IL_0062;
					}
					IL_00a9:
					num = 1;
					continue;
					IL_0062:
					num = 3;
					continue;
					IL_00c9:
					num = 7;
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
						goto __obf_state_607_default;
			__obf_state_607_4:
				if (((ZoneCoachTowerPrivilegeSwitchResp)(this)).LastSupplyTs != 0L)
				{
					goto __obf_state_607_5;
				}
				goto IL_00cd;
			__obf_state_607_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_607_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCoachTowerPrivilegeSwitchResp)(this)).PrivilegeInfo));
				goto IL_00f0;
			__obf_state_607_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneCoachTowerPrivilegeSwitchResp)(this)).LastSupplyTs));
				goto IL_00cd;
			__obf_state_607_default:
				if (retInfo_ != null)
				{
					goto __obf_state_607_6;
				}
				goto IL_0031;
			__obf_state_607_7:
				if (_unknownFields != null)
				{
					goto __obf_state_607_0;
				}
				return;
			__obf_state_607_3:
				if (privilegeInfo_ != null)
				{
					goto __obf_state_607_1;
				}
				goto IL_00f0;
			__obf_state_607_6:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCoachTowerPrivilegeSwitchResp)(this)).RetInfo));
					goto IL_0031;
				}
			IL_00cd:
				goto __obf_state_607_7;
			IL_0031:
				goto __obf_state_607_3;
			IL_00f0:
				goto __obf_state_607_4;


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
				case 4:
					if (((ZoneCoachTowerPrivilegeSwitchResp)(this)).LastSupplyTs != 0L)
					{
						num = 5;
						continue;
					}
					goto IL_0093;
				case 7:
					if (privilegeInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_00c1;
				case 5:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt64Size((((ZoneCoachTowerPrivilegeSwitchResp)(this)).LastSupplyTs))));
					goto IL_0093;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_009e;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCoachTowerPrivilegeSwitchResp)(this)).RetInfo));
					goto IL_009e;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 0:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCoachTowerPrivilegeSwitchResp)(this)).PrivilegeInfo))));
						goto IL_00c1;
					}
					IL_00c1:
					num = 4;
					continue;
					IL_009e:
					num = 7;
					continue;
					IL_0093:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCoachTowerPrivilegeSwitchResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_608_default;
			__obf_state_608_1:
				((ZoneCoachTowerPrivilegeSwitchResp)(this)).LastSupplyTs = (((ZoneCoachTowerPrivilegeSwitchResp)(other)).LastSupplyTs);
				goto IL_0168;
			__obf_state_608_9:
				((ZoneCoachTowerPrivilegeSwitchResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_015d;
			__obf_state_608_4:
				if (retInfo_ == null)
				{
					goto __obf_state_608_9;
				}
				goto IL_015d;
			__obf_state_608_3:
				((RetInfo)(((ZoneCoachTowerPrivilegeSwitchResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCoachTowerPrivilegeSwitchResp)(other)).RetInfo));
				goto IL_00cf;
			__obf_state_608_7:
				((ZoneCoachTowerPrivilegeSwitchResp)(this)).PrivilegeInfo = (ZoneCoachTowerPrivilegeInfo)(new ZoneCoachTowerPrivilegeInfo());
				goto IL_003f;
			__obf_state_608_8:
				if (other.privilegeInfo_ != null)
				{
					goto __obf_state_608_5;
				}
				goto IL_00c3;
			__obf_state_608_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_608_4;
				}
				goto IL_00cf;
			__obf_state_608_10:
				if (((ZoneCoachTowerPrivilegeSwitchResp)(other)).LastSupplyTs != 0L)
				{
					goto __obf_state_608_1;
				}
				goto IL_0168;
			__obf_state_608_5:
				if (privilegeInfo_ == null)
				{
					goto __obf_state_608_7;
				}
				goto IL_003f;
			__obf_state_608_6:
				((ZoneCoachTowerPrivilegeInfo)(((ZoneCoachTowerPrivilegeSwitchResp)(this)).PrivilegeInfo)).MergeFrom((ZoneCoachTowerPrivilegeInfo)(((ZoneCoachTowerPrivilegeSwitchResp)(other)).PrivilegeInfo));
				goto IL_00c3;
			__obf_state_608_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0168:
				goto __obf_state_608_0;
			IL_015d:
				goto __obf_state_608_3;
			IL_00c3:
				goto __obf_state_608_10;
			IL_003f:
				goto __obf_state_608_6;
			IL_00cf:
				goto __obf_state_608_8;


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
				int num = 10;
				while (true)
				{
					switch (num)
					{
					case 10:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 7:
						if (retInfo_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_0189;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 3 : 6);
						continue;
					case 2:
						((ZoneCoachTowerPrivilegeSwitchResp)(this)).PrivilegeInfo = (ZoneCoachTowerPrivilegeInfo)(new ZoneCoachTowerPrivilegeInfo());
						goto IL_019f;
					default:
						num = ((num2 != (uint)(10)) ? 8 : 7);
						continue;
					case 6:
						((ZoneCoachTowerPrivilegeSwitchResp)(this)).LastSupplyTs = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 8:
						num = ((num2 != (uint)18) ? 1 : 11);
						continue;
					case 11:
						if (privilegeInfo_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_019f;
					case 9:
						((ZoneCoachTowerPrivilegeSwitchResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0189;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCoachTowerPrivilegeSwitchResp)(this)).PrivilegeInfo));
						break;
					case 0:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCoachTowerPrivilegeSwitchResp)(this)).RetInfo));
							break;
						}
						IL_0189:
						num = 0;
						continue;
						IL_019f:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
