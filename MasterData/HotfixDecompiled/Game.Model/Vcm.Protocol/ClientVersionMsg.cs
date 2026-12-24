namespace Vcm.Protocol
{
	public sealed class ClientVersionMsg : IMessage<ClientVersionMsg>, IMessage, IEquatable<ClientVersionMsg>, IDeepCloneable<ClientVersionMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ClientVersionMsg> _parser = new MessageParser<ClientVersionMsg>(() => new ClientVersionMsg());

		private UnknownFieldSet _unknownFields;

		public const int AppVersionFieldNumber = 1;

		private int appVersion_;

		public const int ResVersionFieldNumber = 2;

		private int resVersion_;

		public const int ApkVersionFieldNumber = 3;

		private int apkVersion_;

		[DebuggerNonUserCode]
		public static MessageParser<ClientVersionMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[0x7FE0CA88 ^ 2145438343];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ClientVersionMsg.Descriptor;

		[DebuggerNonUserCode]
		public int AppVersion
		{
			get
			{
				return appVersion_;
			}
			set
			{
				appVersion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ResVersion
		{
			get
			{
				return resVersion_;
			}
			set
			{
				resVersion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ApkVersion
		{
			get
			{
				return apkVersion_;
			}
			set
			{
				apkVersion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ClientVersionMsg()
		{
		}

		[DebuggerNonUserCode]
		public ClientVersionMsg(ClientVersionMsg other)
			: this()
		{
			appVersion_ = other.appVersion_;
			resVersion_ = other.resVersion_;
			apkVersion_ = other.apkVersion_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ClientVersionMsg Clone()
		{
			return new ClientVersionMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ClientVersionMsg)(this)).Equals((ClientVersionMsg)(other as ClientVersionMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ClientVersionMsg other)
		{
			int num = ((other != null) ? 8 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((ClientVersionMsg)(this)).ApkVersion == ((ClientVersionMsg)(other)).ApkVersion) ? 5 : 9);
					break;
				case 3:
					num = ((((ClientVersionMsg)(this)).ResVersion == ((ClientVersionMsg)(other)).ResVersion) ? 0 : 6);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 8:
					num = ((other != this) ? 4 : 1);
					break;
				case 4:
					num = ((((ClientVersionMsg)(this)).AppVersion != ((ClientVersionMsg)(other)).AppVersion) ? 7 : 3);
					break;
				case 1:
					return (byte)(1) != 0;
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
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (((ClientVersionMsg)(this)).ApkVersion != 0)
					{
						num = 2;
						continue;
					}
					goto IL_005d;
				case 7:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ClientVersionMsg)(this)).AppVersion != 0)
					{
						num = 0;
						continue;
					}
					goto IL_003d;
				case 3:
					if (((ClientVersionMsg)(this)).ResVersion != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0055;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ClientVersionMsg)(this)).ResVersion.GetHashCode()));
					goto IL_0055;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ClientVersionMsg)(this)).ApkVersion.GetHashCode()));
					goto IL_005d;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					{
						num2 ^= ((ClientVersionMsg)(this)).AppVersion.GetHashCode();
						goto IL_003d;
					}
					IL_005d:
					num = 7;
					continue;
					IL_0055:
					num = 6;
					continue;
					IL_003d:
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
						goto __obf_state_64_default;
			__obf_state_64_7:
				if (_unknownFields != null)
				{
					goto __obf_state_64_5;
				}
				return;
			__obf_state_64_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ClientVersionMsg)(this)).ApkVersion));
				goto IL_0039;
			__obf_state_64_3:
				if (((ClientVersionMsg)(this)).ResVersion != 0)
				{
					goto __obf_state_64_0;
				}
				goto IL_00ae;
			__obf_state_64_default:
				if (((ClientVersionMsg)(this)).AppVersion != 0)
				{
					goto __obf_state_64_2;
				}
				goto IL_00a3;
			__obf_state_64_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_64_1:
				if (((ClientVersionMsg)(this)).ApkVersion != 0)
				{
					goto __obf_state_64_6;
				}
				goto IL_0039;
			__obf_state_64_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ClientVersionMsg)(this)).ResVersion));
				goto IL_00ae;
			__obf_state_64_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ClientVersionMsg)(this)).AppVersion));
					goto IL_00a3;
				}
			IL_0039:
				goto __obf_state_64_7;
			IL_00a3:
				goto __obf_state_64_3;
			IL_00ae:
				goto __obf_state_64_1;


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
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 7:
					if (((ClientVersionMsg)(this)).ResVersion != 0)
					{
						num = 4;
						continue;
					}
					goto IL_002e;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((ClientVersionMsg)(this)).AppVersion != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00a8;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ClientVersionMsg)(this)).AppVersion))));
					goto IL_00a8;
				case 0:
					if (((ClientVersionMsg)(this)).ApkVersion != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0043;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ClientVersionMsg)(this)).ApkVersion))));
					goto IL_0043;
				case 4:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ClientVersionMsg)(this)).ResVersion));
						goto IL_002e;
					}
					IL_0043:
					num = 6;
					continue;
					IL_002e:
					num = 0;
					continue;
					IL_00a8:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ClientVersionMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_65_default;
			__obf_state_65_default:
				if (((ClientVersionMsg)(other)).AppVersion != 0)
				{
					goto __obf_state_65_1;
				}
				goto IL_003e;
			__obf_state_65_2:
				if (((ClientVersionMsg)(other)).ApkVersion != 0)
				{
					goto __obf_state_65_6;
				}
				goto IL_0055;
			__obf_state_65_3:
				if (((ClientVersionMsg)(other)).ResVersion != 0)
				{
					goto __obf_state_65_4;
				}
				goto IL_007c;
			__obf_state_65_4:
				((ClientVersionMsg)(this)).ResVersion = (((ClientVersionMsg)(other)).ResVersion);
				goto IL_007c;
			__obf_state_65_1:
				((ClientVersionMsg)(this)).AppVersion = (((ClientVersionMsg)(other)).AppVersion);
				goto IL_003e;
			__obf_state_65_6:
				((ClientVersionMsg)(this)).ApkVersion = (((ClientVersionMsg)(other)).ApkVersion);
				goto IL_0055;
			__obf_state_65_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_007c:
				goto __obf_state_65_2;
			IL_003e:
				goto __obf_state_65_3;
			IL_0055:
				goto __obf_state_65_5;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 2:
						((ClientVersionMsg)(this)).AppVersion = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 6 : 7);
						continue;
					case 4:
						num = ((num2 == (uint)16) ? 0 : 1);
						continue;
					default:
						num = ((num2 == (uint)8) ? 2 : 4);
						continue;
					case 0:
						((ClientVersionMsg)(this)).ResVersion = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((ClientVersionMsg)(this)).ApkVersion = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
