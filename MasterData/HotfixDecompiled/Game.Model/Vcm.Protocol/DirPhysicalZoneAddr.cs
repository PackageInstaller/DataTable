namespace Vcm.Protocol
{
	public sealed class DirPhysicalZoneAddr : IMessage<DirPhysicalZoneAddr>, IMessage, IEquatable<DirPhysicalZoneAddr>, IDeepCloneable<DirPhysicalZoneAddr>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<DirPhysicalZoneAddr> _parser = new MessageParser<DirPhysicalZoneAddr>(() => new DirPhysicalZoneAddr());

		private UnknownFieldSet _unknownFields;

		public const int IpFieldNumber = 1;

		private string ip_ = "";

		public const int PortFieldNumber = 2;

		private int port_;

		[DebuggerNonUserCode]
		public static MessageParser<DirPhysicalZoneAddr> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(DirCmdReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => DirPhysicalZoneAddr.Descriptor;

		[DebuggerNonUserCode]
		public string Ip
		{
			get
			{
				return ip_;
			}
			set
			{
				ip_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int Port
		{
			get
			{
				return port_;
			}
			set
			{
				port_ = value;
			}
		}

		[DebuggerNonUserCode]
		public DirPhysicalZoneAddr()
		{
		}

		[DebuggerNonUserCode]
		public DirPhysicalZoneAddr(DirPhysicalZoneAddr other)
			: this()
		{
			ip_ = other.ip_;
			port_ = other.port_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public DirPhysicalZoneAddr Clone()
		{
			return new DirPhysicalZoneAddr(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((DirPhysicalZoneAddr)(this)).Equals((DirPhysicalZoneAddr)(other as DirPhysicalZoneAddr));
		}

		[DebuggerNonUserCode]
		public bool Equals(DirPhysicalZoneAddr other)
		{
			int num = ((other != null) ? 1 : 6);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((DirPhysicalZoneAddr)(this)).Port != ((DirPhysicalZoneAddr)(other)).Port) ? 2 : 7);
					break;
				case 3:
					num = ((!(((DirPhysicalZoneAddr)(this)).Ip != ((DirPhysicalZoneAddr)(other)).Ip)) ? 4 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = ((other == this) ? 5 : 3);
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
				case 1:
					num2 ^= ((DirPhysicalZoneAddr)(this)).Port.GetHashCode();
					goto IL_006e;
				default:
					num2 = 1;
					if (((DirPhysicalZoneAddr)(this)).Ip.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0066;
				case 5:
					if (((DirPhysicalZoneAddr)(this)).Port != 0)
					{
						num = 1;
						continue;
					}
					goto IL_006e;
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((DirPhysicalZoneAddr)(this)).Ip.GetHashCode()));
					goto IL_0066;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0066:
					num = 5;
					continue;
					IL_006e:
					num = 4;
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
						goto __obf_state_295_default;
			__obf_state_295_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_295_default:
				if (((DirPhysicalZoneAddr)(this)).Ip.Length != 0)
				{
					goto __obf_state_295_4;
				}
				goto IL_00ba;
			__obf_state_295_5:
				if (((DirPhysicalZoneAddr)(this)).Port != 0)
				{
					goto __obf_state_295_1;
				}
				goto IL_0072;
			__obf_state_295_3:
				if (_unknownFields != null)
				{
					goto __obf_state_295_2;
				}
				return;
			__obf_state_295_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DirPhysicalZoneAddr)(this)).Port));
				goto IL_0072;
			__obf_state_295_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((DirPhysicalZoneAddr)(this)).Ip));
					goto IL_00ba;
				}
			IL_00ba:
				goto __obf_state_295_5;
			IL_0072:
				goto __obf_state_295_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((DirPhysicalZoneAddr)(this)).Port != 0)
					{
						num = 4;
						continue;
					}
					goto IL_009d;
				case 3:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((DirPhysicalZoneAddr)(this)).Ip))));
					goto IL_0029;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((DirPhysicalZoneAddr)(this)).Port))));
					goto IL_009d;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((DirPhysicalZoneAddr)(this)).Ip.Length != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0029;
					}
					IL_009d:
					num = 5;
					continue;
					IL_0029:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DirPhysicalZoneAddr other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_296_default;
			__obf_state_296_default:
				if (((DirPhysicalZoneAddr)(other)).Ip.Length != 0)
				{
					goto __obf_state_296_4;
				}
				goto IL_007a;
			__obf_state_296_3:
				((DirPhysicalZoneAddr)(this)).Port = (((DirPhysicalZoneAddr)(other)).Port);
				goto IL_009a;
			__obf_state_296_2:
				if (((DirPhysicalZoneAddr)(other)).Port != 0)
				{
					goto __obf_state_296_3;
				}
				goto IL_009a;
			__obf_state_296_4:
				((DirPhysicalZoneAddr)(this)).Ip = (string)(((DirPhysicalZoneAddr)(other)).Ip);
				goto IL_007a;
			__obf_state_296_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_007a:
				goto __obf_state_296_2;
			IL_009a:
				goto __obf_state_296_0;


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
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((DirPhysicalZoneAddr)(this)).Ip = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 1:
						((DirPhysicalZoneAddr)(this)).Port = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)(10)) ? 5 : 4);
						continue;
					case 4:
						num = ((num2 == (uint)16) ? 1 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
