namespace Vcm.Protocol
{
	public sealed class PlayerBasicInfo : IMessage<PlayerBasicInfo>, IMessage, IEquatable<PlayerBasicInfo>, IDeepCloneable<PlayerBasicInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerBasicInfo> _parser = new MessageParser<PlayerBasicInfo>(() => new PlayerBasicInfo());

		private UnknownFieldSet _unknownFields;

		public const int GidFieldNumber = 1;

		private ulong gid_;

		public const int ZoneIdFieldNumber = 2;

		private uint zoneId_;

		public const int NameFieldNumber = 3;

		private string name_ = "";

		public const int LevelFieldNumber = 4;

		private uint level_;

		public const int IconFrameFieldNumber = 5;

		private uint iconFrame_;

		public const int ZoneNameFieldNumber = 6;

		private string zoneName_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<PlayerBasicInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerBasicInfo.Descriptor;

		[DebuggerNonUserCode]
		public ulong Gid
		{
			get
			{
				return gid_;
			}
			set
			{
				gid_ = value;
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
		public string Name
		{
			get
			{
				return name_;
			}
			set
			{
				name_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public uint Level
		{
			get
			{
				return level_;
			}
			set
			{
				level_ = value;
			}
		}

		[DebuggerNonUserCode]
		public uint IconFrame
		{
			get
			{
				return iconFrame_;
			}
			set
			{
				iconFrame_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string ZoneName
		{
			get
			{
				return zoneName_;
			}
			set
			{
				zoneName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public PlayerBasicInfo()
		{
		}

		[DebuggerNonUserCode]
		public PlayerBasicInfo(PlayerBasicInfo other)
			: this()
		{
			gid_ = other.gid_;
			zoneId_ = other.zoneId_;
			name_ = other.name_;
			level_ = other.level_;
			iconFrame_ = other.iconFrame_;
			zoneName_ = other.zoneName_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PlayerBasicInfo Clone()
		{
			return new PlayerBasicInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerBasicInfo)(this)).Equals((PlayerBasicInfo)(other as PlayerBasicInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerBasicInfo other)
		{
			int num = ((other != null) ? 15 : 13);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 10:
					num = ((!(((PlayerBasicInfo)(this)).Name != ((PlayerBasicInfo)(other)).Name)) ? 1 : 7);
					break;
				case 3:
					return (byte)(1) != 0;
				case 14:
					num = ((((PlayerBasicInfo)(this)).IconFrame != ((PlayerBasicInfo)(other)).IconFrame) ? 12 : 11);
					break;
				case 1:
					num = ((((PlayerBasicInfo)(this)).Level != ((PlayerBasicInfo)(other)).Level) ? 2 : 14);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 15:
					num = ((other != this) ? 9 : 3);
					break;
				case 11:
					num = ((!(((PlayerBasicInfo)(this)).ZoneName != ((PlayerBasicInfo)(other)).ZoneName)) ? 4 : 0);
					break;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 9:
					num = ((((PlayerBasicInfo)(this)).Gid != ((PlayerBasicInfo)(other)).Gid) ? 6 : 8);
					break;
				case 8:
					num = ((((PlayerBasicInfo)(this)).ZoneId != ((PlayerBasicInfo)(other)).ZoneId) ? 5 : 10);
					break;
				case 6:
					return (byte)(0) != 0;
				case 12:
					return (byte)(0) != 0;
				case 4:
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
				case 9:
					if (((PlayerBasicInfo)(this)).IconFrame != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0051;
				case 11:
					num2 ^= ((PlayerBasicInfo)(this)).ZoneId.GetHashCode();
					goto IL_0174;
				case 2:
					if (((PlayerBasicInfo)(this)).ZoneId != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0174;
				case 6:
					num2 ^= ((PlayerBasicInfo)(this)).Name.GetHashCode();
					goto IL_0069;
				case 4:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 1:
					if (((PlayerBasicInfo)(this)).Name.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0069;
				case 0:
					num2 ^= ((PlayerBasicInfo)(this)).IconFrame.GetHashCode();
					goto IL_0051;
				case 13:
					num2 = ExprUtility.Xor((num2), (((PlayerBasicInfo)(this)).Level.GetHashCode()));
					goto IL_0059;
				case 5:
					if (((PlayerBasicInfo)(this)).Level != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0059;
				case 3:
					if (((PlayerBasicInfo)(this)).ZoneName.Length != 0)
					{
						num = 12;
						continue;
					}
					goto IL_00a3;
				case 8:
					num2 ^= ((PlayerBasicInfo)(this)).Gid.GetHashCode();
					goto IL_01b1;
				case 12:
					num2 ^= ((PlayerBasicInfo)(this)).ZoneName.GetHashCode();
					goto IL_00a3;
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = 1;
						if (((PlayerBasicInfo)(this)).Gid != 0L)
						{
							num = 8;
							continue;
						}
						goto IL_01b1;
					}
					IL_01b1:
					num = 2;
					continue;
					IL_0051:
					num = 3;
					continue;
					IL_00a3:
					num = 4;
					continue;
					IL_0059:
					num = 9;
					continue;
					IL_0174:
					num = 1;
					continue;
					IL_0069:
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
						goto __obf_state_52_default;
			__obf_state_52_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((PlayerBasicInfo)(this)).IconFrame));
				goto IL_0109;
			__obf_state_52_11:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_52_default:
				if (((PlayerBasicInfo)(this)).Gid != 0L)
				{
					goto __obf_state_52_8;
				}
				goto IL_01e5;
			__obf_state_52_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((PlayerBasicInfo)(this)).Name));
				goto IL_0277;
			__obf_state_52_10:
				if (((PlayerBasicInfo)(this)).IconFrame != 0)
				{
					goto __obf_state_52_6;
				}
				goto IL_0109;
			__obf_state_52_9:
				if (((PlayerBasicInfo)(this)).ZoneId != 0)
				{
					goto __obf_state_52_5;
				}
				goto IL_026c;
			__obf_state_52_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((PlayerBasicInfo)(this)).Level));
				goto IL_00ef;
			__obf_state_52_0:
				if (((PlayerBasicInfo)(this)).ZoneName.Length != 0)
				{
					goto __obf_state_52_7;
				}
				goto IL_0239;
			__obf_state_52_4:
				if (((PlayerBasicInfo)(this)).Name.Length != 0)
				{
					goto __obf_state_52_2;
				}
				goto IL_0277;
			__obf_state_52_1:
				if (((PlayerBasicInfo)(this)).Level != 0)
				{
					goto __obf_state_52_13;
				}
				goto IL_00ef;
			__obf_state_52_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((PlayerBasicInfo)(this)).Gid));
				goto IL_01e5;
			__obf_state_52_12:
				if (_unknownFields != null)
				{
					goto __obf_state_52_11;
				}
				return;
			__obf_state_52_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((PlayerBasicInfo)(this)).ZoneName));
				goto IL_0239;
			__obf_state_52_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((PlayerBasicInfo)(this)).ZoneId));
					goto IL_026c;
				}
			IL_0277:
				goto __obf_state_52_1;
			IL_0109:
				goto __obf_state_52_0;
			IL_01e5:
				goto __obf_state_52_9;
			IL_0239:
				goto __obf_state_52_12;
			IL_00ef:
				goto __obf_state_52_10;
			IL_026c:
				goto __obf_state_52_4;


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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((PlayerBasicInfo)(this)).Gid != 0L)
					{
						num = 5;
						continue;
					}
					goto IL_006d;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeUInt32Size((((PlayerBasicInfo)(this)).ZoneId))));
					goto IL_00a4;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((PlayerBasicInfo)(this)).ZoneName));
					goto IL_0256;
				case 0:
					if (_unknownFields != null)
					{
						num = 13;
						continue;
					}
					break;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeUInt32Size((((PlayerBasicInfo)(this)).Level));
					goto IL_01e2;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeUInt32Size((((PlayerBasicInfo)(this)).IconFrame))));
					goto IL_018a;
				case 12:
					if (((PlayerBasicInfo)(this)).Level != 0)
					{
						num = 11;
						continue;
					}
					goto IL_01e2;
				case 8:
					if (((PlayerBasicInfo)(this)).ZoneId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00a4;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeUInt64Size((((PlayerBasicInfo)(this)).Gid));
					goto IL_006d;
				case 9:
					if (((PlayerBasicInfo)(this)).ZoneName.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0256;
				case 10:
					if (((PlayerBasicInfo)(this)).IconFrame != 0)
					{
						num = 1;
						continue;
					}
					goto IL_018a;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((PlayerBasicInfo)(this)).Name))));
					goto IL_017f;
				case 13:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					{
						if (((PlayerBasicInfo)(this)).Name.Length != 0)
						{
							num = 6;
							continue;
						}
						goto IL_017f;
					}
					IL_017f:
					num = 12;
					continue;
					IL_0256:
					num = 0;
					continue;
					IL_00a4:
					num = 2;
					continue;
					IL_018a:
					num = 9;
					continue;
					IL_01e2:
					num = 10;
					continue;
					IL_006d:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerBasicInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_53_default;
			__obf_state_53_5:
				((PlayerBasicInfo)(this)).Gid = (((PlayerBasicInfo)(other)).Gid);
				goto IL_019a;
			__obf_state_53_0:
				if (((PlayerBasicInfo)(other)).IconFrame != 0)
				{
					goto __obf_state_53_9;
				}
				goto IL_0066;
			__obf_state_53_9:
				((PlayerBasicInfo)(this)).IconFrame = (((PlayerBasicInfo)(other)).IconFrame);
				goto IL_0066;
			__obf_state_53_6:
				((PlayerBasicInfo)(this)).ZoneName = (string)(((PlayerBasicInfo)(other)).ZoneName);
				goto IL_0076;
			__obf_state_53_1:
				if (((PlayerBasicInfo)(other)).ZoneId != 0)
				{
					goto __obf_state_53_8;
				}
				goto IL_0122;
			__obf_state_53_2:
				if (((PlayerBasicInfo)(other)).Name.Length != 0)
				{
					goto __obf_state_53_3;
				}
				goto IL_013f;
			__obf_state_53_10:
				if (((PlayerBasicInfo)(other)).Level != 0)
				{
					goto __obf_state_53_11;
				}
				goto IL_008d;
			__obf_state_53_11:
				((PlayerBasicInfo)(this)).Level = (((PlayerBasicInfo)(other)).Level);
				goto IL_008d;
			__obf_state_53_default:
				if (((PlayerBasicInfo)(other)).Gid != 0L)
				{
					goto __obf_state_53_5;
				}
				goto IL_019a;
			__obf_state_53_8:
				((PlayerBasicInfo)(this)).ZoneId = (((PlayerBasicInfo)(other)).ZoneId);
				goto IL_0122;
			__obf_state_53_3:
				((PlayerBasicInfo)(this)).Name = (string)(((PlayerBasicInfo)(other)).Name);
				goto IL_013f;
			__obf_state_53_12:
				if (((PlayerBasicInfo)(other)).ZoneName.Length != 0)
				{
					goto __obf_state_53_6;
				}
				goto IL_0076;
			__obf_state_53_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_019a:
				goto __obf_state_53_1;
			IL_008d:
				goto __obf_state_53_0;
			IL_0066:
				goto __obf_state_53_12;
			IL_013f:
				goto __obf_state_53_10;
			IL_0122:
				goto __obf_state_53_2;
			IL_0076:
				goto __obf_state_53_4;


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
						num = ((num2 != (uint)8) ? 11 : 10);
						continue;
					case 0:
						((PlayerBasicInfo)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 1:
						((PlayerBasicInfo)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 8:
						num = ((num2 == (uint)(40)) ? 7 : 13);
						continue;
					case 11:
						num = ((num2 != (uint)16) ? 6 : 12);
						continue;
					case 6:
						if (num2 != (uint)(26))
						{
							goto IL_006f;
						}
						num = 0;
						continue;
					case 13:
						if (num2 != (uint)(50))
						{
							goto IL_006f;
						}
						num = 5;
						continue;
					case 5:
						((PlayerBasicInfo)(this)).ZoneName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 10:
						((PlayerBasicInfo)(this)).Gid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					default:
						num = ((num2 > (uint)(26)) ? 14 : 3);
						continue;
					case 14:
						num = ((num2 != (uint)32) ? 8 : 1);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 12:
						((PlayerBasicInfo)(this)).ZoneId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 7:
						{
							((PlayerBasicInfo)(this)).IconFrame = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
							break;
						}
						IL_006f:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
