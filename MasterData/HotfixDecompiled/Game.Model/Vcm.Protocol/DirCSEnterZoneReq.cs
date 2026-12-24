namespace Vcm.Protocol
{
	public sealed class DirCSEnterZoneReq : IMessage<DirCSEnterZoneReq>, IMessage, IEquatable<DirCSEnterZoneReq>, IDeepCloneable<DirCSEnterZoneReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<DirCSEnterZoneReq> _parser = new MessageParser<DirCSEnterZoneReq>(() => new DirCSEnterZoneReq());

		private UnknownFieldSet _unknownFields;

		public const int ZoneIdFieldNumber = 1;

		private int zoneId_;

		public const int ClientResVersionFieldNumber = 2;

		private uint clientResVersion_;

		public const int ClientVersionFieldNumber = 3;

		private uint clientVersion_;

		[DebuggerNonUserCode]
		public static MessageParser<DirCSEnterZoneReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(DirCmdReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => DirCSEnterZoneReq.Descriptor;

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
		public uint ClientResVersion
		{
			get
			{
				return clientResVersion_;
			}
			set
			{
				clientResVersion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public uint ClientVersion
		{
			get
			{
				return clientVersion_;
			}
			set
			{
				clientVersion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public DirCSEnterZoneReq()
		{
		}

		[DebuggerNonUserCode]
		public DirCSEnterZoneReq(DirCSEnterZoneReq other)
			: this()
		{
			zoneId_ = other.zoneId_;
			clientResVersion_ = other.clientResVersion_;
			clientVersion_ = other.clientVersion_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public DirCSEnterZoneReq Clone()
		{
			return new DirCSEnterZoneReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((DirCSEnterZoneReq)(this)).Equals((DirCSEnterZoneReq)(other as DirCSEnterZoneReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(DirCSEnterZoneReq other)
		{
			int num = ((other == null) ? 4 : 1);
			while (true)
			{
				switch (num)
				{
				case 9:
					num = ((((DirCSEnterZoneReq)(this)).ClientResVersion != ((DirCSEnterZoneReq)(other)).ClientResVersion) ? 6 : 3);
					break;
				case 5:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((((DirCSEnterZoneReq)(this)).ZoneId != ((DirCSEnterZoneReq)(other)).ZoneId) ? 5 : 9);
					break;
				case 8:
					return (byte)(1) != 0;
				case 1:
					num = ((other == this) ? 8 : 0);
					break;
				case 3:
					num = ((((DirCSEnterZoneReq)(this)).ClientVersion != ((DirCSEnterZoneReq)(other)).ClientVersion) ? 2 : 7);
					break;
				case 7:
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
				case 6:
					if (((DirCSEnterZoneReq)(this)).ClientVersion != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00cb;
				case 5:
					if (((DirCSEnterZoneReq)(this)).ClientResVersion != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00a8;
				default:
					num2 = 1;
					if (((DirCSEnterZoneReq)(this)).ZoneId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0106;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					num2 ^= ((DirCSEnterZoneReq)(this)).ClientResVersion.GetHashCode();
					goto IL_00a8;
				case 7:
					num2 ^= ((DirCSEnterZoneReq)(this)).ZoneId.GetHashCode();
					goto IL_0106;
				case 2:
					{
						num2 ^= ((DirCSEnterZoneReq)(this)).ClientVersion.GetHashCode();
						goto IL_00cb;
					}
					IL_00a8:
					num = 6;
					continue;
					IL_0106:
					num = 5;
					continue;
					IL_00cb:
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
						goto __obf_state_307_default;
			__obf_state_307_2:
				if (_unknownFields != null)
				{
					goto __obf_state_307_4;
				}
				return;
			__obf_state_307_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DirCSEnterZoneReq)(this)).ZoneId));
				goto IL_009f;
			__obf_state_307_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_307_default:
				if (((DirCSEnterZoneReq)(this)).ZoneId != 0)
				{
					goto __obf_state_307_7;
				}
				goto IL_009f;
			__obf_state_307_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((DirCSEnterZoneReq)(this)).ClientVersion));
				goto IL_012f;
			__obf_state_307_0:
				if (((DirCSEnterZoneReq)(this)).ClientResVersion != 0)
				{
					goto __obf_state_307_1;
				}
				goto IL_0089;
			__obf_state_307_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((DirCSEnterZoneReq)(this)).ClientResVersion));
				goto IL_0089;
			__obf_state_307_5:
				{
					if (((DirCSEnterZoneReq)(this)).ClientVersion != 0)
					{
						goto __obf_state_307_3;
					}
					goto IL_012f;
				}
			IL_009f:
				goto __obf_state_307_0;
			IL_0089:
				goto __obf_state_307_5;
			IL_012f:
				goto __obf_state_307_2;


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
				case 6:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 4:
					if (((DirCSEnterZoneReq)(this)).ClientVersion != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0031;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeUInt32Size((((DirCSEnterZoneReq)(this)).ClientVersion))));
					goto IL_0031;
				default:
					num2 = 0;
					if (((DirCSEnterZoneReq)(this)).ZoneId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0039;
				case 2:
					if (((DirCSEnterZoneReq)(this)).ClientResVersion != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0062;
				case 3:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((DirCSEnterZoneReq)(this)).ZoneId))));
					goto IL_0039;
				case 0:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 1:
					{
						num2 += (1) + CodedOutputStream.ComputeUInt32Size((((DirCSEnterZoneReq)(this)).ClientResVersion));
						goto IL_0062;
					}
					IL_0062:
					num = 4;
					continue;
					IL_0031:
					num = 0;
					continue;
					IL_0039:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DirCSEnterZoneReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_308_default;
			__obf_state_308_1:
				if (((DirCSEnterZoneReq)(other)).ClientResVersion != 0)
				{
					goto __obf_state_308_0;
				}
				goto IL_00bc;
			__obf_state_308_2:
				((DirCSEnterZoneReq)(this)).ClientVersion = (((DirCSEnterZoneReq)(other)).ClientVersion);
				goto IL_005f;
			__obf_state_308_5:
				if (((DirCSEnterZoneReq)(other)).ClientVersion != 0)
				{
					goto __obf_state_308_2;
				}
				goto IL_005f;
			__obf_state_308_0:
				((DirCSEnterZoneReq)(this)).ClientResVersion = (((DirCSEnterZoneReq)(other)).ClientResVersion);
				goto IL_00bc;
			__obf_state_308_default:
				if (((DirCSEnterZoneReq)(other)).ZoneId != 0)
				{
					goto __obf_state_308_6;
				}
				goto IL_008e;
			__obf_state_308_6:
				((DirCSEnterZoneReq)(this)).ZoneId = (((DirCSEnterZoneReq)(other)).ZoneId);
				goto IL_008e;
			__obf_state_308_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_008e:
				goto __obf_state_308_1;
			IL_00bc:
				goto __obf_state_308_5;
			IL_005f:
				goto __obf_state_308_3;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 6:
						num = ((num2 == (uint)(24)) ? 4 : 0);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((DirCSEnterZoneReq)(this)).ClientVersion = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 2:
						((DirCSEnterZoneReq)(this)).ClientResVersion = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 5 : 3);
						continue;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 3:
						num = ((num2 != (uint)16) ? 6 : 2);
						continue;
					case 5:
						((DirCSEnterZoneReq)(this)).ZoneId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
