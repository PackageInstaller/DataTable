namespace Vcm.Protocol
{
	public sealed class ZoneChangeNameReq : IMessage<ZoneChangeNameReq>, IMessage, IEquatable<ZoneChangeNameReq>, IDeepCloneable<ZoneChangeNameReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneChangeNameReq> _parser = new MessageParser<ZoneChangeNameReq>(() => new ZoneChangeNameReq());

		private UnknownFieldSet _unknownFields;

		public const int RegNameFieldNumber = 1;

		private string regName_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<ZoneChangeNameReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[ExprUtility.Add((2138361805), (-2138361779))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneChangeNameReq.Descriptor;

		[DebuggerNonUserCode]
		public string RegName
		{
			get
			{
				return regName_;
			}
			set
			{
				regName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ZoneChangeNameReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneChangeNameReq(ZoneChangeNameReq other)
			: this()
		{
			regName_ = other.regName_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneChangeNameReq Clone()
		{
			return new ZoneChangeNameReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneChangeNameReq)(this)).Equals((ZoneChangeNameReq)(other as ZoneChangeNameReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneChangeNameReq other)
		{
			int num = ((other != null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 4:
					num = ((((ZoneChangeNameReq)(this)).RegName != ((ZoneChangeNameReq)(other)).RegName) ? 0 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 4 : 3);
					break;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 ^= ((ZoneChangeNameReq)(this)).RegName.GetHashCode();
					goto IL_0065;
				default:
					num2 = 1;
					if (((ZoneChangeNameReq)(this)).RegName.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0065;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0065:
					num = 0;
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
						goto __obf_state_527_default;
			__obf_state_527_2:
				if (_unknownFields != null)
				{
					goto __obf_state_527_1;
				}
				return;
			__obf_state_527_default:
				if (((ZoneChangeNameReq)(this)).RegName.Length != 0)
				{
					goto __obf_state_527_3;
				}
				goto IL_0030;
			__obf_state_527_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_527_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneChangeNameReq)(this)).RegName));
					goto IL_0030;
				}
			IL_0030:
				goto __obf_state_527_2;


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
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((ZoneChangeNameReq)(this)).RegName));
					goto IL_00b0;
				default:
					num2 = 0;
					if (((ZoneChangeNameReq)(this)).RegName.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00b0;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_00b0:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneChangeNameReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_528_default;
			__obf_state_528_default:
				if (((ZoneChangeNameReq)(other)).RegName.Length != 0)
				{
					goto __obf_state_528_1;
				}
				goto IL_005e;
			__obf_state_528_1:
				((ZoneChangeNameReq)(this)).RegName = (string)(((ZoneChangeNameReq)(other)).RegName);
				goto IL_005e;
			__obf_state_528_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005e:
				goto __obf_state_528_0;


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
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 1);
						continue;
					case 1:
						((ZoneChangeNameReq)(this)).RegName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					}
					break;
				}
			}
		}
	}
}
