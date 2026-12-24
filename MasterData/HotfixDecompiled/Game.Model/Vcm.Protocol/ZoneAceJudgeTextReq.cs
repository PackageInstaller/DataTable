namespace Vcm.Protocol
{
	public sealed class ZoneAceJudgeTextReq : IMessage<ZoneAceJudgeTextReq>, IMessage, IEquatable<ZoneAceJudgeTextReq>, IDeepCloneable<ZoneAceJudgeTextReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAceJudgeTextReq> _parser = new MessageParser<ZoneAceJudgeTextReq>(() => new ZoneAceJudgeTextReq());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private int type_;

		public const int TextFieldNumber = 2;

		private string text_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAceJudgeTextReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[47];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAceJudgeTextReq.Descriptor;

		[DebuggerNonUserCode]
		public int Type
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
		public string Text
		{
			get
			{
				return text_;
			}
			set
			{
				text_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ZoneAceJudgeTextReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAceJudgeTextReq(ZoneAceJudgeTextReq other)
			: this()
		{
			type_ = other.type_;
			text_ = other.text_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneAceJudgeTextReq Clone()
		{
			return new ZoneAceJudgeTextReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAceJudgeTextReq)(this)).Equals((ZoneAceJudgeTextReq)(other as ZoneAceJudgeTextReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAceJudgeTextReq other)
		{
			int num = ((other == null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((ZoneAceJudgeTextReq)(this)).Text != ((ZoneAceJudgeTextReq)(other)).Text) ? 3 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 1 : 2);
					break;
				case 2:
					num = ((((ZoneAceJudgeTextReq)(this)).Type == ((ZoneAceJudgeTextReq)(other)).Type) ? 5 : 7);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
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
				case 5:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneAceJudgeTextReq)(this)).Text.GetHashCode()));
					goto IL_0056;
				case 3:
					num2 ^= ((ZoneAceJudgeTextReq)(this)).Type.GetHashCode();
					goto IL_003e;
				case 1:
					if (((ZoneAceJudgeTextReq)(this)).Text.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0056;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = 1;
						if (((ZoneAceJudgeTextReq)(this)).Type != 0)
						{
							num = 3;
							continue;
						}
						goto IL_003e;
					}
					IL_0056:
					num = 5;
					continue;
					IL_003e:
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
						goto __obf_state_561_default;
			__obf_state_561_2:
				if (_unknownFields != null)
				{
					goto __obf_state_561_0;
				}
				return;
			__obf_state_561_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_561_default:
				if (((ZoneAceJudgeTextReq)(this)).Type != 0)
				{
					goto __obf_state_561_3;
				}
				goto IL_002e;
			__obf_state_561_1:
				if (((ZoneAceJudgeTextReq)(this)).Text.Length != 0)
				{
					goto __obf_state_561_4;
				}
				goto IL_00d4;
			__obf_state_561_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAceJudgeTextReq)(this)).Type));
				goto IL_002e;
			__obf_state_561_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneAceJudgeTextReq)(this)).Text));
					goto IL_00d4;
				}
			IL_00d4:
				goto __obf_state_561_2;
			IL_002e:
				goto __obf_state_561_1;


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
				case 4:
					if (((ZoneAceJudgeTextReq)(this)).Text.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0105;
				case 5:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneAceJudgeTextReq)(this)).Type));
					goto IL_0069;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((ZoneAceJudgeTextReq)(this)).Text))));
					goto IL_0105;
				default:
					{
						num2 = 0;
						if (((ZoneAceJudgeTextReq)(this)).Type != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0069;
					}
					IL_0069:
					num = 4;
					continue;
					IL_0105:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAceJudgeTextReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_562_default;
			__obf_state_562_3:
				if (((ZoneAceJudgeTextReq)(other)).Text.Length != 0)
				{
					goto __obf_state_562_0;
				}
				goto IL_007b;
			__obf_state_562_default:
				if (((ZoneAceJudgeTextReq)(other)).Type != 0)
				{
					goto __obf_state_562_1;
				}
				goto IL_002f;
			__obf_state_562_1:
				((ZoneAceJudgeTextReq)(this)).Type = (((ZoneAceJudgeTextReq)(other)).Type);
				goto IL_002f;
			__obf_state_562_0:
				((ZoneAceJudgeTextReq)(this)).Text = (string)(((ZoneAceJudgeTextReq)(other)).Text);
				goto IL_007b;
			__obf_state_562_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_007b:
				goto __obf_state_562_4;
			IL_002f:
				goto __obf_state_562_3;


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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 4 : 2);
						continue;
					case 3:
						((ZoneAceJudgeTextReq)(this)).Text = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 4:
						((ZoneAceJudgeTextReq)(this)).Type = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 == (uint)18) ? 3 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
