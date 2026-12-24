namespace Vcm.Protocol
{
	public sealed class ZoneLoginResp : IMessage<ZoneLoginResp>, IMessage, IEquatable<ZoneLoginResp>, IDeepCloneable<ZoneLoginResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneLoginResp> _parser = new MessageParser<ZoneLoginResp>(() => new ZoneLoginResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int RoleInfoFieldNumber = 2;

		private ZoneLoginRoleInfo roleInfo_;

		public const int CurClientVersionFieldNumber = 3;

		private ClientVersionMsg curClientVersion_;

		public const int AppUpdateFieldNumber = 4;

		private int appUpdate_;

		public const int ResUpdateFieldNumber = 5;

		private int resUpdate_;

		public const int IsReloginFieldNumber = 6;

		private bool isRelogin_;

		public const int LoginTypeFieldNumber = 7;

		private int loginType_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneLoginResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneLoginResp.Descriptor;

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
		public ZoneLoginRoleInfo RoleInfo
		{
			get
			{
				return roleInfo_;
			}
			set
			{
				roleInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ClientVersionMsg CurClientVersion
		{
			get
			{
				return curClientVersion_;
			}
			set
			{
				curClientVersion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AppUpdate
		{
			get
			{
				return appUpdate_;
			}
			set
			{
				appUpdate_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ResUpdate
		{
			get
			{
				return resUpdate_;
			}
			set
			{
				resUpdate_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsRelogin
		{
			get
			{
				return isRelogin_;
			}
			set
			{
				isRelogin_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LoginType
		{
			get
			{
				return loginType_;
			}
			set
			{
				loginType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneLoginResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneLoginResp(ZoneLoginResp other)
		{
			int num = 6;
			ZoneLoginResp zoneLoginResp4 = default;
			object obj3 = default;
			ZoneLoginResp zoneLoginResp9 = default;
			ZoneLoginResp zoneLoginResp6 = default;
			ZoneLoginResp zoneLoginResp3 = default;
			ZoneLoginResp zoneLoginResp5 = default;
			object obj4 = default;
			ZoneLoginResp zoneLoginResp = default;
			object obj = default;
			while (true)
			{
				ZoneLoginResp zoneLoginResp8;
				object obj6;
				ZoneLoginResp zoneLoginResp7;
				object obj5;
				ZoneLoginResp zoneLoginResp2;
				object obj2;
				switch (num)
				{
				case 9:
					zoneLoginResp4.retInfo_ = (RetInfo)obj3;
					if (other.roleInfo_ == null)
					{
						zoneLoginResp9 = this;
						num = 1;
					}
					else
					{
						zoneLoginResp9 = this;
						num = 8;
					}
					break;
				case 8:
					zoneLoginResp8 = zoneLoginResp9;
					obj6 = ((ZoneLoginRoleInfo)(other.roleInfo_)).Clone();
					goto IL_010f;
				case 5:
					zoneLoginResp7 = zoneLoginResp6;
					obj5 = ((ClientVersionMsg)(other.curClientVersion_)).Clone();
					goto IL_0138;
				case 2:
					zoneLoginResp7 = zoneLoginResp6;
					obj5 = null;
					goto IL_0138;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneLoginResp3 = this;
						num = 3;
					}
					else
					{
						zoneLoginResp3 = this;
						num = 7;
					}
					break;
				case 1:
					zoneLoginResp8 = zoneLoginResp9;
					obj6 = null;
					goto IL_010f;
				case 4:
					zoneLoginResp5.roleInfo_ = (ZoneLoginRoleInfo)obj4;
					if (other.curClientVersion_ == null)
					{
						zoneLoginResp6 = this;
						num = 2;
					}
					else
					{
						zoneLoginResp6 = this;
						num = 5;
					}
					break;
				case 3:
					zoneLoginResp2 = zoneLoginResp3;
					obj2 = null;
					goto IL_00e8;
				case 7:
					zoneLoginResp2 = zoneLoginResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00e8;
				case 0:
					{
						zoneLoginResp.curClientVersion_ = (ClientVersionMsg)obj;
						appUpdate_ = other.appUpdate_;
						resUpdate_ = other.resUpdate_;
						isRelogin_ = other.isRelogin_;
						loginType_ = other.loginType_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00e8:
					obj3 = obj2;
					zoneLoginResp4 = zoneLoginResp2;
					num = 9;
					break;
					IL_0138:
					obj = obj5;
					zoneLoginResp = zoneLoginResp7;
					num = 0;
					break;
					IL_010f:
					obj4 = obj6;
					zoneLoginResp5 = zoneLoginResp8;
					num = 4;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneLoginResp Clone()
		{
			return new ZoneLoginResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneLoginResp)(this)).Equals((ZoneLoginResp)(other as ZoneLoginResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneLoginResp other)
		{
			int num = ((other != null) ? 3 : 12);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((ZoneLoginResp)(this)).LoginType != ((ZoneLoginResp)(other)).LoginType) ? 7 : 8);
					break;
				case 3:
					num = ((other == this) ? 11 : 16);
					break;
				case 1:
					return (byte)(0) != 0;
				case 16:
					num = (object.Equals(((ZoneLoginResp)(this)).RetInfo, ((ZoneLoginResp)(other)).RetInfo) ? 13 : 9);
					break;
				case 7:
					return (byte)(0) != 0;
				case 10:
					num = (object.Equals(((ZoneLoginResp)(this)).CurClientVersion, ((ZoneLoginResp)(other)).CurClientVersion) ? 5 : 6);
					break;
				case 11:
					return (byte)(1) != 0;
				case 13:
					num = (object.Equals(((ZoneLoginResp)(this)).RoleInfo, ((ZoneLoginResp)(other)).RoleInfo) ? 10 : 17);
					break;
				case 0:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 17:
					return (byte)(0) != 0;
				case 15:
					num = ((((ZoneLoginResp)(this)).IsRelogin == ((ZoneLoginResp)(other)).IsRelogin) ? 2 : 1);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					return (byte)(0) != 0;
				case 4:
					num = ((((ZoneLoginResp)(this)).ResUpdate != ((ZoneLoginResp)(other)).ResUpdate) ? 14 : 15);
					break;
				case 5:
					num = ((((ZoneLoginResp)(this)).AppUpdate != ((ZoneLoginResp)(other)).AppUpdate) ? 0 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 8:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					num2 ^= ((ZoneLoginResp)(this)).ResUpdate.GetHashCode();
					goto IL_019f;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ZoneLoginResp)(this)).RetInfo.GetHashCode()));
					goto IL_017c;
				case 15:
					if (curClientVersion_ != null)
					{
						num = 11;
						continue;
					}
					goto IL_0251;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_017c;
				case 2:
					if (_unknownFields != null)
					{
						num = 12;
						continue;
					}
					break;
				case 1:
					if (((ZoneLoginResp)(this)).AppUpdate != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0143;
				case 14:
					num2 = ExprUtility.Xor((num2), (((ZoneLoginResp)(this)).IsRelogin.GetHashCode()));
					goto IL_014e;
				case 7:
					num2 ^= ((ZoneLoginResp)(this)).LoginType.GetHashCode();
					goto IL_01fe;
				case 4:
					num2 ^= ((ZoneLoginResp)(this)).AppUpdate.GetHashCode();
					goto IL_0143;
				case 11:
					num2 ^= ((ZoneLoginResp)(this)).CurClientVersion.GetHashCode();
					goto IL_0251;
				case 6:
					if (((ZoneLoginResp)(this)).LoginType != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01fe;
				case 3:
					if (((ZoneLoginResp)(this)).ResUpdate != 0)
					{
						num = 13;
						continue;
					}
					goto IL_019f;
				case 9:
					if (((ZoneLoginResp)(this)).IsRelogin)
					{
						num = 14;
						continue;
					}
					goto IL_014e;
				case 12:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 8:
					num2 ^= ((ZoneLoginResp)(this)).RoleInfo.GetHashCode();
					goto IL_01f3;
				case 0:
					{
						if (roleInfo_ != null)
						{
							num = 8;
							continue;
						}
						goto IL_01f3;
					}
					IL_01f3:
					num = 15;
					continue;
					IL_019f:
					num = 9;
					continue;
					IL_0251:
					num = 1;
					continue;
					IL_01fe:
					num = 2;
					continue;
					IL_014e:
					num = 6;
					continue;
					IL_0143:
					num = 3;
					continue;
					IL_017c:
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
						goto __obf_state_491_default;
			__obf_state_491_7:
				if (((ZoneLoginResp)(this)).LoginType != 0)
				{
					goto __obf_state_491_11;
				}
				goto IL_02ca;
			__obf_state_491_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneLoginResp)(this)).RoleInfo));
				goto IL_01af;
			__obf_state_491_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneLoginResp)(this)).IsRelogin ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0073;
			__obf_state_491_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneLoginResp)(this)).LoginType));
				goto IL_02ca;
			__obf_state_491_8:
				if (((ZoneLoginResp)(this)).IsRelogin)
				{
					goto __obf_state_491_12;
				}
				goto IL_0073;
			__obf_state_491_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneLoginResp)(this)).AppUpdate));
				goto IL_0151;
			__obf_state_491_2:
				if (((ZoneLoginResp)(this)).ResUpdate != 0)
				{
					goto __obf_state_491_13;
				}
				goto IL_00c4;
			__obf_state_491_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneLoginResp)(this)).ResUpdate));
				goto IL_00c4;
			__obf_state_491_1:
				if (((ZoneLoginResp)(this)).AppUpdate != 0)
				{
					goto __obf_state_491_6;
				}
				goto IL_0151;
			__obf_state_491_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneLoginResp)(this)).CurClientVersion));
				goto IL_018f;
			__obf_state_491_14:
				if (roleInfo_ != null)
				{
					goto __obf_state_491_5;
				}
				goto IL_01af;
			__obf_state_491_0:
				if (_unknownFields != null)
				{
					goto __obf_state_491_3;
				}
				return;
			__obf_state_491_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_491_default:
				if (retInfo_ != null)
				{
					goto __obf_state_491_10;
				}
				goto IL_026c;
			__obf_state_491_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneLoginResp)(this)).RetInfo));
				goto IL_026c;
			__obf_state_491_15:
				{
					if (curClientVersion_ != null)
					{
						goto __obf_state_491_4;
					}
					goto IL_018f;
				}
			IL_026c:
				goto __obf_state_491_14;
			IL_0073:
				goto __obf_state_491_7;
			IL_018f:
				goto __obf_state_491_1;
			IL_01af:
				goto __obf_state_491_15;
			IL_00c4:
				goto __obf_state_491_8;
			IL_0151:
				goto __obf_state_491_2;
			IL_02ca:
				goto __obf_state_491_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 15;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (((ZoneLoginResp)(this)).AppUpdate != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0214;
				case 3:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneLoginResp)(this)).LoginType));
					goto IL_017c;
				case 1:
					if (((ZoneLoginResp)(this)).IsRelogin)
					{
						num = 12;
						continue;
					}
					goto IL_02be;
				case 12:
					num2 += 2;
					goto IL_02be;
				case 7:
					if (curClientVersion_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_012e;
				case 0:
					if (roleInfo_ != null)
					{
						num = 14;
						continue;
					}
					goto IL_00c5;
				case 5:
					if (((ZoneLoginResp)(this)).LoginType != 0)
					{
						num = 6;
						continue;
					}
					goto IL_017c;
				case 10:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 13;
						continue;
					}
					goto IL_0288;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneLoginResp)(this)).CurClientVersion))));
					goto IL_012e;
				case 14:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneLoginResp)(this)).RoleInfo))));
					goto IL_00c5;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneLoginResp)(this)).ResUpdate));
					goto IL_00d0;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneLoginResp)(this)).AppUpdate))));
					goto IL_0214;
				case 13:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneLoginResp)(this)).RetInfo))));
					goto IL_0288;
				case 9:
					{
						if (((ZoneLoginResp)(this)).ResUpdate != 0)
						{
							num = 11;
							continue;
						}
						goto IL_00d0;
					}
					IL_02be:
					num = 5;
					continue;
					IL_00d0:
					num = 1;
					continue;
					IL_0288:
					num = 0;
					continue;
					IL_017c:
					num = 3;
					continue;
					IL_00c5:
					num = 7;
					continue;
					IL_0214:
					num = 9;
					continue;
					IL_012e:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneLoginResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_492_default;
			__obf_state_492_0:
				if (other.curClientVersion_ != null)
				{
					goto __obf_state_492_1;
				}
				goto IL_018c;
			__obf_state_492_16:
				if (other.roleInfo_ != null)
				{
					goto __obf_state_492_18;
				}
				goto IL_009d;
			__obf_state_492_11:
				((ClientVersionMsg)(((ZoneLoginResp)(this)).CurClientVersion)).MergeFrom((ClientVersionMsg)(((ZoneLoginResp)(other)).CurClientVersion));
				goto IL_018c;
			__obf_state_492_8:
				((RetInfo)(((ZoneLoginResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneLoginResp)(other)).RetInfo));
				goto IL_0234;
			__obf_state_492_7:
				((ZoneLoginRoleInfo)(((ZoneLoginResp)(this)).RoleInfo)).MergeFrom((ZoneLoginRoleInfo)(((ZoneLoginResp)(other)).RoleInfo));
				goto IL_009d;
			__obf_state_492_20:
				((ZoneLoginResp)(this)).LoginType = (((ZoneLoginResp)(other)).LoginType);
				goto IL_0282;
			__obf_state_492_6:
				if (retInfo_ == null)
				{
					goto __obf_state_492_13;
				}
				goto IL_0229;
			__obf_state_492_15:
				((ZoneLoginResp)(this)).AppUpdate = (((ZoneLoginResp)(other)).AppUpdate);
				goto IL_023f;
			__obf_state_492_14:
				if (((ZoneLoginResp)(other)).ResUpdate != 0)
				{
					goto __obf_state_492_4;
				}
				goto IL_011f;
			__obf_state_492_5:
				((ZoneLoginResp)(this)).RoleInfo = (ZoneLoginRoleInfo)(new ZoneLoginRoleInfo());
				goto IL_0114;
			__obf_state_492_9:
				if (((ZoneLoginResp)(other)).IsRelogin)
				{
					goto __obf_state_492_19;
				}
				goto IL_02d7;
			__obf_state_492_4:
				((ZoneLoginResp)(this)).ResUpdate = (((ZoneLoginResp)(other)).ResUpdate);
				goto IL_011f;
			__obf_state_492_13:
				((ZoneLoginResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0229;
			__obf_state_492_2:
				if (((ZoneLoginResp)(other)).AppUpdate != 0)
				{
					goto __obf_state_492_15;
				}
				goto IL_023f;
			__obf_state_492_18:
				if (roleInfo_ == null)
				{
					goto __obf_state_492_5;
				}
				goto IL_0114;
			__obf_state_492_19:
				((ZoneLoginResp)(this)).IsRelogin = ((((ZoneLoginResp)(other)).IsRelogin ? ((byte)1) : ((byte)0))) != 0;
				goto IL_02d7;
			__obf_state_492_10:
				((ZoneLoginResp)(this)).CurClientVersion = (ClientVersionMsg)(new ClientVersionMsg());
				goto IL_012a;
			__obf_state_492_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_492_6;
				}
				goto IL_0234;
			__obf_state_492_1:
				if (curClientVersion_ == null)
				{
					goto __obf_state_492_10;
				}
				goto IL_012a;
			__obf_state_492_3:
				if (((ZoneLoginResp)(other)).LoginType != 0)
				{
					goto __obf_state_492_20;
				}
				goto IL_0282;
			__obf_state_492_12:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0234:
				goto __obf_state_492_16;
			IL_012a:
				goto __obf_state_492_11;
			IL_018c:
				goto __obf_state_492_2;
			IL_02d7:
				goto __obf_state_492_3;
			IL_0114:
				goto __obf_state_492_7;
			IL_009d:
				goto __obf_state_492_0;
			IL_011f:
				goto __obf_state_492_9;
			IL_023f:
				goto __obf_state_492_14;
			IL_0229:
				goto __obf_state_492_8;
			IL_0282:
				goto __obf_state_492_12;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneLoginResp)(this)).CurClientVersion));
						break;
					case 16:
						num = ((num2 <= (uint)ExprUtility.Add((878968331), (-878968291))) ? 7 : 8);
						continue;
					case 15:
						num = ((num2 == (uint)18) ? 11 : 21);
						continue;
					case 7:
						num = ((num2 == (uint)32) ? 17 : 2);
						continue;
					case 19:
						((ZoneLoginResp)(this)).CurClientVersion = (ClientVersionMsg)(new ClientVersionMsg());
						goto IL_00cd;
					case 21:
						if (num2 != (uint)(26))
						{
							goto IL_02a0;
						}
						num = 22;
						continue;
					case 10:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneLoginResp)(this)).RetInfo));
						break;
					case 14:
						num = ((num2 != (uint)(10)) ? 15 : 5);
						continue;
					case 13:
						if (num2 == (uint)56)
						{
							num = 3;
							continue;
						}
						goto IL_02a0;
					case 18:
						((ZoneLoginResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0159;
					case 23:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneLoginResp)(this)).RoleInfo));
						break;
					case 12:
						((ZoneLoginResp)(this)).ResUpdate = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 22:
						if (curClientVersion_ == null)
						{
							num = 19;
							continue;
						}
						goto IL_00cd;
					case 5:
						if (retInfo_ == null)
						{
							num = 18;
							continue;
						}
						goto IL_0159;
					case 11:
						if (roleInfo_ == null)
						{
							num = 20;
							continue;
						}
						goto IL_02b6;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if (num2 != (uint)(40))
						{
							goto IL_02a0;
						}
						num = 12;
						continue;
					case 3:
						((ZoneLoginResp)(this)).LoginType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						((ZoneLoginResp)(this)).AppUpdate = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)(26)) ? 14 : 16);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 9;
							continue;
						}
						return;
					case 20:
						((ZoneLoginResp)(this)).RoleInfo = (ZoneLoginRoleInfo)(new ZoneLoginRoleInfo());
						goto IL_02b6;
					case 0:
						((ZoneLoginResp)(this)).IsRelogin = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 8:
						{
							num = ((num2 == (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 0 : 13);
							continue;
						}
						IL_02a0:
						num = 4;
						continue;
						IL_02b6:
						num = 23;
						continue;
						IL_00cd:
						num = 6;
						continue;
						IL_0159:
						num = 10;
						continue;
					}
					break;
				}
			}
		}
	}
}
