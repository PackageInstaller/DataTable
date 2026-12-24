namespace Vcm.Protocol
{
	public sealed class ZoneGmCmdReq : IMessage<ZoneGmCmdReq>, IMessage, IEquatable<ZoneGmCmdReq>, IDeepCloneable<ZoneGmCmdReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGmCmdReq> _parser = new MessageParser<ZoneGmCmdReq>(() => new ZoneGmCmdReq());

		private UnknownFieldSet _unknownFields;

		public const int LuaStringFieldNumber = 1;

		private string luaString_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGmCmdReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[23];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGmCmdReq.Descriptor;

		[DebuggerNonUserCode]
		public string LuaString
		{
			get
			{
				return luaString_;
			}
			set
			{
				luaString_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ZoneGmCmdReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGmCmdReq(ZoneGmCmdReq other)
			: this()
		{
			luaString_ = other.luaString_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGmCmdReq Clone()
		{
			return new ZoneGmCmdReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGmCmdReq)(this)).Equals((ZoneGmCmdReq)(other as ZoneGmCmdReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGmCmdReq other)
		{
			int num = ((other == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((ZoneGmCmdReq)(this)).LuaString != ((ZoneGmCmdReq)(other)).LuaString) ? 3 : 2);
					break;
				case 4:
					return (byte)(1) != 0;
				case 0:
					num = ((other != this) ? 5 : 4);
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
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
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneGmCmdReq)(this)).LuaString.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0079;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneGmCmdReq)(this)).LuaString.GetHashCode()));
						goto IL_0079;
					}
					IL_0079:
					num = 1;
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
						goto __obf_state_523_default;
			__obf_state_523_default:
				if (((ZoneGmCmdReq)(this)).LuaString.Length != 0)
				{
					goto __obf_state_523_0;
				}
				goto IL_004d;
			__obf_state_523_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_523_1:
				if (_unknownFields != null)
				{
					goto __obf_state_523_2;
				}
				return;
			__obf_state_523_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneGmCmdReq)(this)).LuaString));
					goto IL_004d;
				}
			IL_004d:
				goto __obf_state_523_1;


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
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((ZoneGmCmdReq)(this)).LuaString))));
					goto IL_002e;
				default:
					num2 = 0;
					if (((ZoneGmCmdReq)(this)).LuaString.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_002e;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_002e:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGmCmdReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_524_default;
			__obf_state_524_default:
				if (((ZoneGmCmdReq)(other)).LuaString.Length != 0)
				{
					goto __obf_state_524_1;
				}
				goto IL_0056;
			__obf_state_524_1:
				((ZoneGmCmdReq)(this)).LuaString = (string)(((ZoneGmCmdReq)(other)).LuaString);
				goto IL_0056;
			__obf_state_524_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0056:
				goto __obf_state_524_0;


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
					default:
						num = ((num2 == (uint)(10)) ? 1 : 0);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 1:
						((ZoneGmCmdReq)(this)).LuaString = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					}
					break;
				}
			}
		}
	}
}
