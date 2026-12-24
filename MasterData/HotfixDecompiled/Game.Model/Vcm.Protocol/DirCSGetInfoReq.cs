namespace Vcm.Protocol
{
	public sealed class DirCSGetInfoReq : IMessage<DirCSGetInfoReq>, IMessage, IEquatable<DirCSGetInfoReq>, IDeepCloneable<DirCSGetInfoReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<DirCSGetInfoReq> _parser = new MessageParser<DirCSGetInfoReq>(() => new DirCSGetInfoReq());

		private UnknownFieldSet _unknownFields;

		public const int ClientVersionFieldNumber = 1;

		private uint clientVersion_;

		[DebuggerNonUserCode]
		public static MessageParser<DirCSGetInfoReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(DirCmdReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => DirCSGetInfoReq.Descriptor;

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
		public DirCSGetInfoReq()
		{
		}

		[DebuggerNonUserCode]
		public DirCSGetInfoReq(DirCSGetInfoReq other)
			: this()
		{
			clientVersion_ = other.clientVersion_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public DirCSGetInfoReq Clone()
		{
			return new DirCSGetInfoReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((DirCSGetInfoReq)(this)).Equals((DirCSGetInfoReq)(other as DirCSGetInfoReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(DirCSGetInfoReq other)
		{
			int num = ((other != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((other != this) ? 3 : 2);
					break;
				case 2:
					return (byte)(1) != 0;
				case 3:
					num = ((((DirCSGetInfoReq)(this)).ClientVersion == ((DirCSGetInfoReq)(other)).ClientVersion) ? 4 : 5);
					break;
				case 4:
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
				case 3:
					num2 ^= ((DirCSGetInfoReq)(this)).ClientVersion.GetHashCode();
					goto IL_0083;
				default:
					num2 = 1;
					if (((DirCSGetInfoReq)(this)).ClientVersion != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0083;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0083:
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
						goto __obf_state_299_default;
			__obf_state_299_default:
				if (((DirCSGetInfoReq)(this)).ClientVersion != 0)
				{
					goto __obf_state_299_3;
				}
				goto IL_008a;
			__obf_state_299_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((DirCSGetInfoReq)(this)).ClientVersion));
				goto IL_008a;
			__obf_state_299_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_299_1:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_299_2;
					}
					return;
				}
			IL_008a:
				goto __obf_state_299_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeUInt32Size((((DirCSGetInfoReq)(this)).ClientVersion))));
					goto IL_0081;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (((DirCSGetInfoReq)(this)).ClientVersion != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0081;
					}
					IL_0081:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DirCSGetInfoReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_300_default;
			__obf_state_300_0:
				((DirCSGetInfoReq)(this)).ClientVersion = (((DirCSGetInfoReq)(other)).ClientVersion);
				goto IL_001c;
			__obf_state_300_default:
				if (((DirCSGetInfoReq)(other)).ClientVersion != 0)
				{
					goto __obf_state_300_0;
				}
				goto IL_001c;
			__obf_state_300_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_300_2;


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
						((DirCSGetInfoReq)(this)).ClientVersion = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)8) ? 2 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
