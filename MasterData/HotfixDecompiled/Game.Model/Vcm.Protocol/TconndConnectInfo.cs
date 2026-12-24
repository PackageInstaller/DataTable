namespace Vcm.Protocol
{
	public sealed class TconndConnectInfo : IMessage<TconndConnectInfo>, IMessage, IEquatable<TconndConnectInfo>, IDeepCloneable<TconndConnectInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<TconndConnectInfo> _parser = new MessageParser<TconndConnectInfo>(() => new TconndConnectInfo());

		private UnknownFieldSet _unknownFields;

		public const int BusidFieldNumber = 1;

		private int busid_;

		public const int PortFieldNumber = 2;

		private int port_;

		public const int ConnectNumFieldNumber = 3;

		private int connectNum_;

		[DebuggerNonUserCode]
		public static MessageParser<TconndConnectInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[67];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TconndConnectInfo.Descriptor;

		[DebuggerNonUserCode]
		public int Busid
		{
			get
			{
				return busid_;
			}
			set
			{
				busid_ = value;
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
		public int ConnectNum
		{
			get
			{
				return connectNum_;
			}
			set
			{
				connectNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TconndConnectInfo()
		{
		}

		[DebuggerNonUserCode]
		public TconndConnectInfo(TconndConnectInfo other)
			: this()
		{
			busid_ = other.busid_;
			port_ = other.port_;
			connectNum_ = other.connectNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TconndConnectInfo Clone()
		{
			return new TconndConnectInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TconndConnectInfo)(this)).Equals((TconndConnectInfo)(other as TconndConnectInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(TconndConnectInfo other)
		{
			int num = ((other != null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((((TconndConnectInfo)(this)).Busid != ((TconndConnectInfo)(other)).Busid) ? 6 : 2);
					break;
				case 6:
					return (byte)(0) != 0;
				case 2:
					num = ((((TconndConnectInfo)(this)).Port == ((TconndConnectInfo)(other)).Port) ? 7 : 5);
					break;
				case 7:
					num = ((((TconndConnectInfo)(this)).ConnectNum == ((TconndConnectInfo)(other)).ConnectNum) ? 1 : 8);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((other != this) ? 9 : 3);
					break;
				case 8:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					if (((TconndConnectInfo)(this)).ConnectNum != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00ca;
				case 5:
					num2 ^= ((TconndConnectInfo)(this)).Port.GetHashCode();
					goto IL_0044;
				case 1:
					if (((TconndConnectInfo)(this)).Port != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0044;
				case 0:
					num2 ^= ((TconndConnectInfo)(this)).Busid.GetHashCode();
					goto IL_00f8;
				case 6:
					num2 ^= ((TconndConnectInfo)(this)).ConnectNum.GetHashCode();
					goto IL_00ca;
				default:
					{
						num2 = 1;
						if (((TconndConnectInfo)(this)).Busid != 0)
						{
							num = 0;
							continue;
						}
						goto IL_00f8;
					}
					IL_00ca:
					num = 2;
					continue;
					IL_00f8:
					num = 1;
					continue;
					IL_0044:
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
						goto __obf_state_148_default;
			__obf_state_148_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_148_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TconndConnectInfo)(this)).ConnectNum));
				goto IL_00c7;
			__obf_state_148_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TconndConnectInfo)(this)).Busid));
				goto IL_011f;
			__obf_state_148_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TconndConnectInfo)(this)).Port));
				goto IL_00b1;
			__obf_state_148_4:
				if (((TconndConnectInfo)(this)).Port != 0)
				{
					goto __obf_state_148_5;
				}
				goto IL_00b1;
			__obf_state_148_6:
				if (_unknownFields != null)
				{
					goto __obf_state_148_3;
				}
				return;
			__obf_state_148_2:
				if (((TconndConnectInfo)(this)).ConnectNum != 0)
				{
					goto __obf_state_148_1;
				}
				goto IL_00c7;
			__obf_state_148_default:
				{
					if (((TconndConnectInfo)(this)).Busid != 0)
					{
						goto __obf_state_148_0;
					}
					goto IL_011f;
				}
			IL_011f:
				goto __obf_state_148_4;
			IL_00c7:
				goto __obf_state_148_6;
			IL_00b1:
				goto __obf_state_148_2;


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
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 7:
					if (((TconndConnectInfo)(this)).ConnectNum != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00cb;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((TconndConnectInfo)(this)).ConnectNum));
					goto IL_00cb;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((TconndConnectInfo)(this)).Busid != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00c0;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((TconndConnectInfo)(this)).Busid))));
					goto IL_00c0;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((TconndConnectInfo)(this)).Port))));
					goto IL_0071;
				case 6:
					{
						if (((TconndConnectInfo)(this)).Port != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0071;
					}
					IL_0071:
					num = 7;
					continue;
					IL_00c0:
					num = 6;
					continue;
					IL_00cb:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TconndConnectInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_149_default;
			__obf_state_149_2:
				((TconndConnectInfo)(this)).Busid = (((TconndConnectInfo)(other)).Busid);
				goto IL_0056;
			__obf_state_149_0:
				if (((TconndConnectInfo)(other)).Port != 0)
				{
					goto __obf_state_149_3;
				}
				goto IL_00bf;
			__obf_state_149_6:
				((TconndConnectInfo)(this)).ConnectNum = (((TconndConnectInfo)(other)).ConnectNum);
				goto IL_0093;
			__obf_state_149_3:
				((TconndConnectInfo)(this)).Port = (((TconndConnectInfo)(other)).Port);
				goto IL_00bf;
			__obf_state_149_default:
				if (((TconndConnectInfo)(other)).Busid != 0)
				{
					goto __obf_state_149_2;
				}
				goto IL_0056;
			__obf_state_149_5:
				if (((TconndConnectInfo)(other)).ConnectNum != 0)
				{
					goto __obf_state_149_6;
				}
				goto IL_0093;
			__obf_state_149_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00bf:
				goto __obf_state_149_5;
			IL_0093:
				goto __obf_state_149_1;
			IL_0056:
				goto __obf_state_149_0;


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
						num = ((num2 != (uint)16) ? 3 : 6);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 7;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)8) ? 2 : 1);
						continue;
					case 3:
						num = ((num2 == (uint)(24)) ? 4 : 5);
						continue;
					case 4:
						((TconndConnectInfo)(this)).ConnectNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((TconndConnectInfo)(this)).Busid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((TconndConnectInfo)(this)).Port = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
