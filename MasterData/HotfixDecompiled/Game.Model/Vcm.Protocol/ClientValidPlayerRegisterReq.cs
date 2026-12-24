namespace Vcm.Protocol
{
	public sealed class ClientValidPlayerRegisterReq : IMessage<ClientValidPlayerRegisterReq>, IMessage, IEquatable<ClientValidPlayerRegisterReq>, IDeepCloneable<ClientValidPlayerRegisterReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ClientValidPlayerRegisterReq> _parser = new MessageParser<ClientValidPlayerRegisterReq>(() => new ClientValidPlayerRegisterReq());

		private UnknownFieldSet _unknownFields;

		public const int VerNameFieldNumber = 1;

		private string verName_ = "";

		public const int VerFieldNumber = 2;

		private ulong ver_;

		public const int IpFieldNumber = 3;

		private string ip_ = "";

		public const int PortFieldNumber = 4;

		private int port_;

		public const int DirFieldNumber = 5;

		private string dir_ = "";

		public const int BuildFieldNumber = 6;

		private int build_;

		[DebuggerNonUserCode]
		public static MessageParser<ClientValidPlayerRegisterReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ClientValidCmdReflection.Descriptor)).MessageTypes[13];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ClientValidPlayerRegisterReq.Descriptor;

		[DebuggerNonUserCode]
		public string VerName
		{
			get
			{
				return verName_;
			}
			set
			{
				verName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ulong Ver
		{
			get
			{
				return ver_;
			}
			set
			{
				ver_ = value;
			}
		}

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
		public string Dir
		{
			get
			{
				return dir_;
			}
			set
			{
				dir_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int Build
		{
			get
			{
				return build_;
			}
			set
			{
				build_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ClientValidPlayerRegisterReq()
		{
		}

		[DebuggerNonUserCode]
		public ClientValidPlayerRegisterReq(ClientValidPlayerRegisterReq other)
			: this()
		{
			verName_ = other.verName_;
			ver_ = other.ver_;
			ip_ = other.ip_;
			port_ = other.port_;
			dir_ = other.dir_;
			build_ = other.build_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ClientValidPlayerRegisterReq Clone()
		{
			return new ClientValidPlayerRegisterReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ClientValidPlayerRegisterReq)(this)).Equals((ClientValidPlayerRegisterReq)(other as ClientValidPlayerRegisterReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ClientValidPlayerRegisterReq other)
		{
			int num = ((other == null) ? 9 : 8);
			while (true)
			{
				switch (num)
				{
				case 15:
					return (byte)(0) != 0;
				case 4:
					num = ((((ClientValidPlayerRegisterReq)(this)).Port == ((ClientValidPlayerRegisterReq)(other)).Port) ? 10 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 0:
					num = ((((ClientValidPlayerRegisterReq)(this)).Ver != ((ClientValidPlayerRegisterReq)(other)).Ver) ? 15 : 13);
					break;
				case 8:
					num = ((other == this) ? 12 : 14);
					break;
				case 3:
					return (byte)(0) != 0;
				case 10:
					num = ((!(((ClientValidPlayerRegisterReq)(this)).Dir != ((ClientValidPlayerRegisterReq)(other)).Dir)) ? 2 : 7);
					break;
				case 1:
					return (byte)(0) != 0;
				case 13:
					num = ((!(((ClientValidPlayerRegisterReq)(this)).Ip != ((ClientValidPlayerRegisterReq)(other)).Ip)) ? 4 : 3);
					break;
				case 2:
					num = ((((ClientValidPlayerRegisterReq)(this)).Build == ((ClientValidPlayerRegisterReq)(other)).Build) ? 5 : 11);
					break;
				case 7:
					return (byte)(0) != 0;
				case 12:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 14:
					num = ((!(((ClientValidPlayerRegisterReq)(this)).VerName != ((ClientValidPlayerRegisterReq)(other)).VerName)) ? 0 : 1);
					break;
				case 6:
					return (byte)(0) != 0;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 12;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					if (((ClientValidPlayerRegisterReq)(this)).VerName.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0182;
				case 8:
					num2 ^= ((ClientValidPlayerRegisterReq)(this)).Dir.GetHashCode();
					goto IL_00d3;
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					if (((ClientValidPlayerRegisterReq)(this)).Dir.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00d3;
				case 9:
					if (((ClientValidPlayerRegisterReq)(this)).Ver != 0L)
					{
						num = 2;
						continue;
					}
					goto IL_00bd;
				case 10:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ClientValidPlayerRegisterReq)(this)).VerName.GetHashCode()));
					goto IL_0182;
				case 4:
					if (((ClientValidPlayerRegisterReq)(this)).Ip.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_012f;
				case 2:
					num2 ^= ((ClientValidPlayerRegisterReq)(this)).Ver.GetHashCode();
					goto IL_00bd;
				case 3:
					if (((ClientValidPlayerRegisterReq)(this)).Build != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0177;
				case 6:
					if (((ClientValidPlayerRegisterReq)(this)).Port != 0)
					{
						num = 11;
						continue;
					}
					goto IL_01ec;
				case 11:
					num2 ^= ((ClientValidPlayerRegisterReq)(this)).Port.GetHashCode();
					goto IL_01ec;
				case 5:
					num2 ^= ((ClientValidPlayerRegisterReq)(this)).Ip.GetHashCode();
					goto IL_012f;
				case 13:
					{
						num2 ^= ((ClientValidPlayerRegisterReq)(this)).Build.GetHashCode();
						goto IL_0177;
					}
					IL_0182:
					num = 9;
					continue;
					IL_01ec:
					num = 1;
					continue;
					IL_0177:
					num = 10;
					continue;
					IL_012f:
					num = 6;
					continue;
					IL_00d3:
					num = 3;
					continue;
					IL_00bd:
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
						goto __obf_state_34_default;
			__obf_state_34_11:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_34_9:
				if (((ClientValidPlayerRegisterReq)(this)).Port != 0)
				{
					goto __obf_state_34_7;
				}
				goto IL_01d0;
			__obf_state_34_12:
				if (((ClientValidPlayerRegisterReq)(this)).Dir.Length != 0)
				{
					goto __obf_state_34_0;
				}
				goto IL_016c;
			__obf_state_34_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ClientValidPlayerRegisterReq)(this)).Dir));
				goto IL_016c;
			__obf_state_34_2:
				if (((ClientValidPlayerRegisterReq)(this)).Build != 0)
				{
					goto __obf_state_34_13;
				}
				goto IL_024f;
			__obf_state_34_4:
				if (_unknownFields != null)
				{
					goto __obf_state_34_11;
				}
				return;
			__obf_state_34_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ClientValidPlayerRegisterReq)(this)).VerName));
				goto IL_0051;
			__obf_state_34_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ClientValidPlayerRegisterReq)(this)).Build));
				goto IL_024f;
			__obf_state_34_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ClientValidPlayerRegisterReq)(this)).Port));
				goto IL_01d0;
			__obf_state_34_6:
				if (((ClientValidPlayerRegisterReq)(this)).Ver != 0L)
				{
					goto __obf_state_34_1;
				}
				goto IL_0077;
			__obf_state_34_default:
				if (((ClientValidPlayerRegisterReq)(this)).VerName.Length != 0)
				{
					goto __obf_state_34_5;
				}
				goto IL_0051;
			__obf_state_34_3:
				if (((ClientValidPlayerRegisterReq)(this)).Ip.Length != 0)
				{
					goto __obf_state_34_10;
				}
				goto IL_0091;
			__obf_state_34_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((ClientValidPlayerRegisterReq)(this)).Ver));
				goto IL_0077;
			__obf_state_34_10:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ClientValidPlayerRegisterReq)(this)).Ip));
					goto IL_0091;
				}
			IL_0091:
				goto __obf_state_34_9;
			IL_01d0:
				goto __obf_state_34_12;
			IL_016c:
				goto __obf_state_34_2;
			IL_0077:
				goto __obf_state_34_3;
			IL_0051:
				goto __obf_state_34_6;
			IL_024f:
				goto __obf_state_34_4;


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
				case 8:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeUInt64Size((((ClientValidPlayerRegisterReq)(this)).Ver));
					goto IL_0210;
				case 11:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 9:
					if (((ClientValidPlayerRegisterReq)(this)).Ip.Length != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0198;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((ClientValidPlayerRegisterReq)(this)).Ip));
					goto IL_0198;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((ClientValidPlayerRegisterReq)(this)).VerName));
					goto IL_02a2;
				case 2:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ClientValidPlayerRegisterReq)(this)).Port))));
					goto IL_012d;
				case 4:
					if (((ClientValidPlayerRegisterReq)(this)).Port != 0)
					{
						num = 2;
						continue;
					}
					goto IL_012d;
				case 0:
					if (((ClientValidPlayerRegisterReq)(this)).Dir.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0138;
				case 3:
					if (((ClientValidPlayerRegisterReq)(this)).Build != 0)
					{
						num = 12;
						continue;
					}
					goto IL_00a2;
				case 1:
					if (((ClientValidPlayerRegisterReq)(this)).Ver != 0L)
					{
						num = 7;
						continue;
					}
					goto IL_0210;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ClientValidPlayerRegisterReq)(this)).VerName.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_02a2;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ClientValidPlayerRegisterReq)(this)).Build));
					goto IL_00a2;
				case 6:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((ClientValidPlayerRegisterReq)(this)).Dir));
						goto IL_0138;
					}
					IL_0210:
					num = 9;
					continue;
					IL_0198:
					num = 4;
					continue;
					IL_00a2:
					num = 11;
					continue;
					IL_0138:
					num = 3;
					continue;
					IL_012d:
					num = 0;
					continue;
					IL_02a2:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ClientValidPlayerRegisterReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_35_default;
			__obf_state_35_0:
				if (((ClientValidPlayerRegisterReq)(other)).Ver != 0L)
				{
					goto __obf_state_35_4;
				}
				goto IL_0180;
			__obf_state_35_4:
				((ClientValidPlayerRegisterReq)(this)).Ver = (((ClientValidPlayerRegisterReq)(other)).Ver);
				goto IL_0180;
			__obf_state_35_7:
				((ClientValidPlayerRegisterReq)(this)).Ip = (string)(((ClientValidPlayerRegisterReq)(other)).Ip);
				goto IL_00a2;
			__obf_state_35_10:
				((ClientValidPlayerRegisterReq)(this)).VerName = (string)(((ClientValidPlayerRegisterReq)(other)).VerName);
				goto IL_00c3;
			__obf_state_35_1:
				if (((ClientValidPlayerRegisterReq)(other)).Build != 0)
				{
					goto __obf_state_35_2;
				}
				goto IL_0077;
			__obf_state_35_6:
				((ClientValidPlayerRegisterReq)(this)).Port = (((ClientValidPlayerRegisterReq)(other)).Port);
				goto IL_00ad;
			__obf_state_35_5:
				if (((ClientValidPlayerRegisterReq)(other)).Ip.Length != 0)
				{
					goto __obf_state_35_7;
				}
				goto IL_00a2;
			__obf_state_35_default:
				if (((ClientValidPlayerRegisterReq)(other)).VerName.Length != 0)
				{
					goto __obf_state_35_10;
				}
				goto IL_00c3;
			__obf_state_35_3:
				((ClientValidPlayerRegisterReq)(this)).Dir = (string)(((ClientValidPlayerRegisterReq)(other)).Dir);
				goto IL_0118;
			__obf_state_35_12:
				if (((ClientValidPlayerRegisterReq)(other)).Dir.Length != 0)
				{
					goto __obf_state_35_3;
				}
				goto IL_0118;
			__obf_state_35_2:
				((ClientValidPlayerRegisterReq)(this)).Build = (((ClientValidPlayerRegisterReq)(other)).Build);
				goto IL_0077;
			__obf_state_35_11:
				if (((ClientValidPlayerRegisterReq)(other)).Port != 0)
				{
					goto __obf_state_35_6;
				}
				goto IL_00ad;
			__obf_state_35_9:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00a2:
				goto __obf_state_35_11;
			IL_0118:
				goto __obf_state_35_1;
			IL_00ad:
				goto __obf_state_35_12;
			IL_0180:
				goto __obf_state_35_5;
			IL_0077:
				goto __obf_state_35_9;
			IL_00c3:
				goto __obf_state_35_0;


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
						((ClientValidPlayerRegisterReq)(this)).VerName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 5:
						if (num2 != (uint)ExprUtility.Add((2138361805), (-2138361779)))
						{
							goto IL_011c;
						}
						num = 1;
						continue;
					case 1:
						((ClientValidPlayerRegisterReq)(this)).Ip = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					default:
						num = ((num2 > (uint)(26)) ? 7 : 14);
						continue;
					case 4:
						((ClientValidPlayerRegisterReq)(this)).Dir = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 14:
						num = ((num2 != (uint)(10)) ? 11 : 0);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 13;
						continue;
					case 2:
						((ClientValidPlayerRegisterReq)(this)).Build = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						num = ((num2 != (uint)32) ? 6 : 10);
						continue;
					case 6:
						num = ((num2 == (uint)(42)) ? 4 : 9);
						continue;
					case 11:
						num = ((num2 != (uint)16) ? 5 : 12);
						continue;
					case 12:
						((ClientValidPlayerRegisterReq)(this)).Ver = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 9:
						if (num2 == (uint)(2107430259 ^ 0x7D9CD543))
						{
							num = 2;
							continue;
						}
						goto IL_011c;
					case 10:
						{
							((ClientValidPlayerRegisterReq)(this)).Port = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_011c:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
