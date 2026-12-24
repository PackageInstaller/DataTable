namespace Vcm.Protocol
{
	public sealed class RoleOssInfo : IMessage<RoleOssInfo>, IMessage, IEquatable<RoleOssInfo>, IDeepCloneable<RoleOssInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<RoleOssInfo> _parser = new MessageParser<RoleOssInfo>(() => new RoleOssInfo());

		private UnknownFieldSet _unknownFields;

		public const int AppIdFieldNumber = 1;

		private string appId_ = "";

		public const int OpenIdFieldNumber = 2;

		private string openId_ = "";

		public const int PlatIdFieldNumber = 3;

		private uint platId_;

		public const int ZoneIdFieldNumber = 4;

		private uint zoneId_;

		public const int SysHardwareFieldNumber = 5;

		private string sysHardware_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<RoleOssInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[12];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => RoleOssInfo.Descriptor;

		[DebuggerNonUserCode]
		public string AppId
		{
			get
			{
				return appId_;
			}
			set
			{
				appId_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string OpenId
		{
			get
			{
				return openId_;
			}
			set
			{
				openId_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public uint PlatId
		{
			get
			{
				return platId_;
			}
			set
			{
				platId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public uint ZoneId
		{
			get
			{
				return zoneId_;
			}
			set
			{
				zoneId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string SysHardware
		{
			get
			{
				return sysHardware_;
			}
			set
			{
				sysHardware_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public RoleOssInfo()
		{
		}

		[DebuggerNonUserCode]
		public RoleOssInfo(RoleOssInfo other)
			: this()
		{
			appId_ = other.appId_;
			openId_ = other.openId_;
			platId_ = other.platId_;
			zoneId_ = other.zoneId_;
			sysHardware_ = other.sysHardware_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public RoleOssInfo Clone()
		{
			return new RoleOssInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((RoleOssInfo)(this)).Equals((RoleOssInfo)(other as RoleOssInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(RoleOssInfo other)
		{
			int num = ((other != null) ? 13 : 3);
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				case 7:
					num = ((((RoleOssInfo)(this)).PlatId != ((RoleOssInfo)(other)).PlatId) ? 5 : 6);
					break;
				case 11:
					num = ((((RoleOssInfo)(this)).SysHardware != ((RoleOssInfo)(other)).SysHardware) ? 12 : 10);
					break;
				case 6:
					num = ((((RoleOssInfo)(this)).ZoneId == ((RoleOssInfo)(other)).ZoneId) ? 11 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 13:
					num = ((other != this) ? 1 : 9);
					break;
				case 12:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 8:
					num = ((((RoleOssInfo)(this)).OpenId != ((RoleOssInfo)(other)).OpenId) ? 2 : 7);
					break;
				case 2:
					return (byte)(0) != 0;
				case 1:
					num = ((((RoleOssInfo)(this)).AppId != ((RoleOssInfo)(other)).AppId) ? 0 : 8);
					break;
				case 5:
					return (byte)(0) != 0;
				case 10:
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
				case 11:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 6:
					num2 ^= ((RoleOssInfo)(this)).SysHardware.GetHashCode();
					goto IL_0173;
				case 2:
					if (((RoleOssInfo)(this)).SysHardware.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0173;
				case 7:
					num2 ^= ((RoleOssInfo)(this)).ZoneId.GetHashCode();
					goto IL_00a6;
				case 5:
					num2 ^= ((RoleOssInfo)(this)).PlatId.GetHashCode();
					goto IL_00ec;
				case 10:
					num2 ^= ((RoleOssInfo)(this)).OpenId.GetHashCode();
					goto IL_00e1;
				case 8:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 ^= ((RoleOssInfo)(this)).AppId.GetHashCode();
					goto IL_0071;
				default:
					num2 = 1;
					if (((RoleOssInfo)(this)).AppId.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0071;
				case 4:
					if (((RoleOssInfo)(this)).PlatId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00ec;
				case 9:
					if (((RoleOssInfo)(this)).OpenId.Length != 0)
					{
						num = 10;
						continue;
					}
					goto IL_00e1;
				case 0:
					{
						if (((RoleOssInfo)(this)).ZoneId != 0)
						{
							num = 7;
							continue;
						}
						goto IL_00a6;
					}
					IL_0173:
					num = 11;
					continue;
					IL_0071:
					num = 9;
					continue;
					IL_00e1:
					num = 4;
					continue;
					IL_00ec:
					num = 0;
					continue;
					IL_00a6:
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
						goto __obf_state_58_default;
			__obf_state_58_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((RoleOssInfo)(this)).PlatId));
				goto IL_00e3;
			__obf_state_58_9:
				if (((RoleOssInfo)(this)).ZoneId != 0)
				{
					goto __obf_state_58_7;
				}
				goto IL_00c2;
			__obf_state_58_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((RoleOssInfo)(this)).ZoneId));
				goto IL_00c2;
			__obf_state_58_8:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_58_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((RoleOssInfo)(this)).OpenId));
				goto IL_0078;
			__obf_state_58_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((RoleOssInfo)(this)).AppId));
				goto IL_00ee;
			__obf_state_58_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((RoleOssInfo)(this)).SysHardware));
				goto IL_0204;
			__obf_state_58_6:
				if (((RoleOssInfo)(this)).PlatId != 0)
				{
					goto __obf_state_58_0;
				}
				goto IL_00e3;
			__obf_state_58_2:
				if (((RoleOssInfo)(this)).OpenId.Length != 0)
				{
					goto __obf_state_58_5;
				}
				goto IL_0078;
			__obf_state_58_11:
				if (_unknownFields != null)
				{
					goto __obf_state_58_8;
				}
				return;
			__obf_state_58_10:
				if (((RoleOssInfo)(this)).SysHardware.Length != 0)
				{
					goto __obf_state_58_1;
				}
				goto IL_0204;
			__obf_state_58_default:
				{
					if (((RoleOssInfo)(this)).AppId.Length != 0)
					{
						goto __obf_state_58_4;
					}
					goto IL_00ee;
				}
			IL_00e3:
				goto __obf_state_58_9;
			IL_00c2:
				goto __obf_state_58_10;
			IL_0204:
				goto __obf_state_58_11;
			IL_00ee:
				goto __obf_state_58_2;
			IL_0078:
				goto __obf_state_58_6;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (((RoleOssInfo)(this)).OpenId.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_003e;
				default:
					num2 = 0;
					if (((RoleOssInfo)(this)).AppId.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0151;
				case 4:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeUInt32Size((((RoleOssInfo)(this)).ZoneId))));
					goto IL_0231;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeUInt32Size((((RoleOssInfo)(this)).PlatId))));
					goto IL_0226;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((RoleOssInfo)(this)).AppId));
					goto IL_0151;
				case 7:
					if (((RoleOssInfo)(this)).SysHardware.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_023c;
				case 9:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 8:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((RoleOssInfo)(this)).OpenId))));
					goto IL_003e;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((RoleOssInfo)(this)).SysHardware))));
					goto IL_023c;
				case 3:
					if (((RoleOssInfo)(this)).PlatId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0226;
				case 11:
					{
						if (((RoleOssInfo)(this)).ZoneId != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0231;
					}
					IL_003e:
					num = 3;
					continue;
					IL_0151:
					num = 6;
					continue;
					IL_023c:
					num = 4;
					continue;
					IL_0226:
					num = 11;
					continue;
					IL_0231:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(RoleOssInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_59_default;
			__obf_state_59_default:
				if (((RoleOssInfo)(other)).AppId.Length != 0)
				{
					goto __obf_state_59_1;
				}
				goto IL_013b;
			__obf_state_59_1:
				((RoleOssInfo)(this)).AppId = (string)(((RoleOssInfo)(other)).AppId);
				goto IL_013b;
			__obf_state_59_8:
				if (((RoleOssInfo)(other)).PlatId != 0)
				{
					goto __obf_state_59_7;
				}
				goto IL_010d;
			__obf_state_59_0:
				((RoleOssInfo)(this)).ZoneId = (((RoleOssInfo)(other)).ZoneId);
				goto IL_0061;
			__obf_state_59_5:
				if (((RoleOssInfo)(other)).OpenId.Length != 0)
				{
					goto __obf_state_59_6;
				}
				goto IL_0162;
			__obf_state_59_7:
				((RoleOssInfo)(this)).PlatId = (((RoleOssInfo)(other)).PlatId);
				goto IL_010d;
			__obf_state_59_6:
				((RoleOssInfo)(this)).OpenId = (string)(((RoleOssInfo)(other)).OpenId);
				goto IL_0162;
			__obf_state_59_9:
				((RoleOssInfo)(this)).SysHardware = (string)(((RoleOssInfo)(other)).SysHardware);
				goto IL_0069;
			__obf_state_59_2:
				if (((RoleOssInfo)(other)).ZoneId != 0)
				{
					goto __obf_state_59_0;
				}
				goto IL_0061;
			__obf_state_59_3:
				if (((RoleOssInfo)(other)).SysHardware.Length != 0)
				{
					goto __obf_state_59_9;
				}
				goto IL_0069;
			__obf_state_59_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_010d:
				goto __obf_state_59_2;
			IL_0069:
				goto __obf_state_59_4;
			IL_0162:
				goto __obf_state_59_8;
			IL_0061:
				goto __obf_state_59_3;
			IL_013b:
				goto __obf_state_59_5;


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
					case 11:
						((RoleOssInfo)(this)).SysHardware = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 4:
						((RoleOssInfo)(this)).ZoneId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 9:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 8 : 10);
						continue;
					case 8:
						if (num2 != (uint)18)
						{
							goto IL_006c;
						}
						num = 5;
						continue;
					case 0:
						if (num2 != (uint)ExprUtility.Add((-890109571), (890109613)))
						{
							goto IL_006c;
						}
						num = 11;
						continue;
					case 6:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 2 : 7);
						continue;
					case 7:
						num = ((num2 == (uint)32) ? 4 : 0);
						continue;
					case 12:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 10:
						((RoleOssInfo)(this)).AppId = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 2:
						((RoleOssInfo)(this)).PlatId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 5:
						((RoleOssInfo)(this)).OpenId = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						{
							num = ((num2 > (uint)18) ? 6 : 9);
							continue;
						}
						IL_006c:
						num = 12;
						continue;
					}
					break;
				}
			}
		}
	}
}
