namespace Vcm.Protocol
{
	public sealed class DirCSOssLogReq : IMessage<DirCSOssLogReq>, IMessage, IEquatable<DirCSOssLogReq>, IDeepCloneable<DirCSOssLogReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<DirCSOssLogReq> _parser = new MessageParser<DirCSOssLogReq>(() => new DirCSOssLogReq());

		private UnknownFieldSet _unknownFields;

		public const int ZoneIdFieldNumber = 1;

		private int zoneId_;

		public const int TypeFieldNumber = 2;

		private DirCSOssLogType type_;

		public const int LogArgsFieldNumber = 3;

		private ByteString logArgs_ = ByteString.Empty;

		public const int Param1FieldNumber = 4;

		private uint param1_;

		public const int PlatTypeFieldNumber = 5;

		private int platType_;

		[DebuggerNonUserCode]
		public static MessageParser<DirCSOssLogReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(DirCmdReflection.Descriptor)).MessageTypes[13];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => DirCSOssLogReq.Descriptor;

		[DebuggerNonUserCode]
		public int ZoneId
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
		public DirCSOssLogType Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ByteString LogArgs
		{
			get
			{
				return logArgs_;
			}
			set
			{
				logArgs_ = ProtoPreconditions.CheckNotNull((ByteString)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public uint Param1
		{
			get
			{
				return param1_;
			}
			set
			{
				param1_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PlatType
		{
			get
			{
				return platType_;
			}
			set
			{
				platType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public DirCSOssLogReq()
		{
		}

		[DebuggerNonUserCode]
		public DirCSOssLogReq(DirCSOssLogReq other)
			: this()
		{
			zoneId_ = other.zoneId_;
			type_ = other.type_;
			logArgs_ = other.logArgs_;
			param1_ = other.param1_;
			platType_ = other.platType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public DirCSOssLogReq Clone()
		{
			return new DirCSOssLogReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((DirCSOssLogReq)(this)).Equals((DirCSOssLogReq)(other as DirCSOssLogReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(DirCSOssLogReq other)
		{
			int num = ((other == null) ? 9 : 8);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 2:
					num = ((((DirCSOssLogReq)(this)).PlatType != ((DirCSOssLogReq)(other)).PlatType) ? 0 : 11);
					break;
				case 3:
					return (byte)(1) != 0;
				case 4:
					num = ((((DirCSOssLogReq)(this)).Type != ((DirCSOssLogReq)(other)).Type) ? 5 : 6);
					break;
				case 10:
					return (byte)(0) != 0;
				case 6:
					num = ((ByteString)(((DirCSOssLogReq)(this)).LogArgs) != (ByteString)(((DirCSOssLogReq)(other)).LogArgs) ? 7 : 13);
					break;
				case 12:
					return (byte)(0) != 0;
				case 8:
					num = ((other == this) ? 3 : 1);
					break;
				case 7:
					return (byte)(0) != 0;
				case 1:
					num = ((((DirCSOssLogReq)(this)).ZoneId == ((DirCSOssLogReq)(other)).ZoneId) ? 4 : 12);
					break;
				case 13:
					num = ((((DirCSOssLogReq)(this)).Param1 != ((DirCSOssLogReq)(other)).Param1) ? 10 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 11:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					if (((DirCSOssLogReq)(this)).Type != DirCSOssLogType.EDirOssTypeNone)
					{
						num = 0;
						continue;
					}
					goto IL_00d8;
				case 3:
					num2 = ExprUtility.Xor((num2), (((DirCSOssLogReq)(this)).ZoneId.GetHashCode()));
					goto IL_01c9;
				case 5:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((DirCSOssLogReq)(this)).ZoneId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01c9;
				case 8:
					if (((ByteString)(((DirCSOssLogReq)(this)).LogArgs)).Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00fd;
				case 2:
					if (((DirCSOssLogReq)(this)).Param1 != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0040;
				case 0:
					num2 = ExprUtility.Xor((num2), (((DirCSOssLogReq)(this)).Type.GetHashCode()));
					goto IL_00d8;
				case 10:
					num2 ^= ((DirCSOssLogReq)(this)).Param1.GetHashCode();
					goto IL_0040;
				case 4:
					if (((DirCSOssLogReq)(this)).PlatType != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0115;
				case 9:
					num2 ^= ((DirCSOssLogReq)(this)).PlatType.GetHashCode();
					goto IL_0115;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (((DirCSOssLogReq)(this)).LogArgs.GetHashCode()));
						goto IL_00fd;
					}
					IL_0115:
					num = 5;
					continue;
					IL_01c9:
					num = 7;
					continue;
					IL_0040:
					num = 4;
					continue;
					IL_00fd:
					num = 2;
					continue;
					IL_00d8:
					num = 8;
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
						goto __obf_state_318_default;
			__obf_state_318_7:
				if (((DirCSOssLogReq)(this)).Type != DirCSOssLogType.EDirOssTypeNone)
				{
					goto __obf_state_318_9;
				}
				goto IL_0150;
			__obf_state_318_default:
				if (((DirCSOssLogReq)(this)).ZoneId != 0)
				{
					goto __obf_state_318_3;
				}
				goto IL_018c;
			__obf_state_318_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((DirCSOssLogReq)(this)).Type));
				goto IL_0150;
			__obf_state_318_8:
				if (((DirCSOssLogReq)(this)).PlatType != 0)
				{
					goto __obf_state_318_0;
				}
				goto IL_00b8;
			__obf_state_318_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBytes((ByteString)(((DirCSOssLogReq)(this)).LogArgs));
				goto IL_00fc;
			__obf_state_318_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((DirCSOssLogReq)(this)).Param1));
				goto IL_0145;
			__obf_state_318_2:
				if (_unknownFields != null)
				{
					goto __obf_state_318_11;
				}
				return;
			__obf_state_318_11:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_318_5:
				if (((ByteString)(((DirCSOssLogReq)(this)).LogArgs)).Length != 0)
				{
					goto __obf_state_318_4;
				}
				goto IL_00fc;
			__obf_state_318_1:
				if (((DirCSOssLogReq)(this)).Param1 != 0)
				{
					goto __obf_state_318_6;
				}
				goto IL_0145;
			__obf_state_318_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DirCSOssLogReq)(this)).ZoneId));
				goto IL_018c;
			__obf_state_318_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DirCSOssLogReq)(this)).PlatType));
					goto IL_00b8;
				}
			IL_0150:
				goto __obf_state_318_5;
			IL_018c:
				goto __obf_state_318_7;
			IL_0145:
				goto __obf_state_318_8;
			IL_00fc:
				goto __obf_state_318_1;
			IL_00b8:
				goto __obf_state_318_2;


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
				default:
					num2 = 0;
					if (((DirCSOssLogReq)(this)).ZoneId != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0193;
				case 8:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((DirCSOssLogReq)(this)).ZoneId))));
					goto IL_0193;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((DirCSOssLogReq)(this)).Type));
					goto IL_00a6;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeBytesSize((ByteString)(((DirCSOssLogReq)(this)).LogArgs));
					goto IL_0046;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((DirCSOssLogReq)(this)).PlatType));
					goto IL_01f0;
				case 0:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 7:
					if (((DirCSOssLogReq)(this)).Param1 != 0)
					{
						num = 9;
						continue;
					}
					goto IL_019e;
				case 3:
					if (((DirCSOssLogReq)(this)).PlatType != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01f0;
				case 6:
					if (((DirCSOssLogReq)(this)).Type != DirCSOssLogType.EDirOssTypeNone)
					{
						num = 4;
						continue;
					}
					goto IL_00a6;
				case 2:
					if (((ByteString)(((DirCSOssLogReq)(this)).LogArgs)).Length != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0046;
				case 11:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 9:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeUInt32Size((((DirCSOssLogReq)(this)).Param1))));
						goto IL_019e;
					}
					IL_00a6:
					num = 2;
					continue;
					IL_019e:
					num = 3;
					continue;
					IL_0193:
					num = 6;
					continue;
					IL_01f0:
					num = 0;
					continue;
					IL_0046:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DirCSOssLogReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_319_default;
			__obf_state_319_9:
				((DirCSOssLogReq)(this)).Type = (DirCSOssLogType)((int)((DirCSOssLogReq)(other)).Type);
				goto IL_0134;
			__obf_state_319_8:
				((DirCSOssLogReq)(this)).PlatType = (((DirCSOssLogReq)(other)).PlatType);
				goto IL_0065;
			__obf_state_319_6:
				((DirCSOssLogReq)(this)).LogArgs = (ByteString)(((DirCSOssLogReq)(other)).LogArgs);
				goto IL_006d;
			__obf_state_319_default:
				if (((DirCSOssLogReq)(other)).ZoneId != 0)
				{
					goto __obf_state_319_1;
				}
				goto IL_0095;
			__obf_state_319_5:
				if (((ByteString)(((DirCSOssLogReq)(other)).LogArgs)).Length != 0)
				{
					goto __obf_state_319_6;
				}
				goto IL_006d;
			__obf_state_319_2:
				if (((DirCSOssLogReq)(other)).PlatType != 0)
				{
					goto __obf_state_319_8;
				}
				goto IL_0065;
			__obf_state_319_7:
				((DirCSOssLogReq)(this)).Param1 = (((DirCSOssLogReq)(other)).Param1);
				goto IL_00b8;
			__obf_state_319_4:
				if (((DirCSOssLogReq)(other)).Type != DirCSOssLogType.EDirOssTypeNone)
				{
					goto __obf_state_319_9;
				}
				goto IL_0134;
			__obf_state_319_10:
				if (((DirCSOssLogReq)(other)).Param1 != 0)
				{
					goto __obf_state_319_7;
				}
				goto IL_00b8;
			__obf_state_319_1:
				((DirCSOssLogReq)(this)).ZoneId = (((DirCSOssLogReq)(other)).ZoneId);
				goto IL_0095;
			__obf_state_319_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_006d:
				goto __obf_state_319_10;
			IL_00b8:
				goto __obf_state_319_2;
			IL_0065:
				goto __obf_state_319_3;
			IL_0134:
				goto __obf_state_319_5;
			IL_0095:
				goto __obf_state_319_4;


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
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((DirCSOssLogReq)(this)).ZoneId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((DirCSOssLogReq)(this)).PlatType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 != (uint)(26)) ? 10 : 5);
						continue;
					case 4:
						if (num2 == (uint)(40))
						{
							num = 9;
							continue;
						}
						goto IL_0128;
					case 11:
						((DirCSOssLogReq)(this)).Type = (DirCSOssLogType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 8:
						num = ((num2 == (uint)8) ? 3 : 2);
						continue;
					case 2:
						if (num2 == (uint)16)
						{
							num = 11;
							continue;
						}
						goto IL_0128;
					case 10:
						num = ((num2 == (uint)32) ? 12 : 4);
						continue;
					default:
						num = ((num2 > (uint)16) ? 7 : 8);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 12:
						((DirCSOssLogReq)(this)).Param1 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 5:
						{
							((DirCSOssLogReq)(this)).LogArgs = (ByteString)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBytes());
							break;
						}
						IL_0128:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
