namespace Cfg.Common
{
	public sealed class BSkillID : IMessage<BSkillID>, IMessage, IEquatable<BSkillID>, IDeepCloneable<BSkillID>, IBufferMessage
	{
		private static readonly MessageParser<BSkillID> _parser = new MessageParser<BSkillID>(() => new BSkillID());

		private UnknownFieldSet _unknownFields;

		public const int NameFieldNumber = 1;

		private string name_ = "";

		public const int ValueFieldNumber = 2;

		private int value_;

		[DebuggerNonUserCode]
		public static MessageParser<BSkillID> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Common.BSkillID.Descriptor;

		[DebuggerNonUserCode]
		public string Name
		{
			get
			{
				return name_;
			}
			set
			{
				name_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int Value
		{
			get
			{
				return value_;
			}
			set
			{
				value_ = value;
			}
		}

		[DebuggerNonUserCode]
		public BSkillID()
		{
		}

		[DebuggerNonUserCode]
		public BSkillID(BSkillID other)
			: this()
		{
			name_ = other.name_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BSkillID Clone()
		{
			return new BSkillID(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Common.BSkillID)(this)).Equals((Cfg.Common.BSkillID)(other as BSkillID));
		}

		[DebuggerNonUserCode]
		public bool Equals(BSkillID other)
		{
			int num = ((other != null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((((Cfg.Common.BSkillID)(this)).Value == ((Cfg.Common.BSkillID)(other)).Value) ? 6 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Common.BSkillID)(this)).Name != ((Cfg.Common.BSkillID)(other)).Name) ? 4 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 3:
					num = ((other != this) ? 1 : 5);
					break;
				case 5:
					return (byte)(1) != 0;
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
					if (((Cfg.Common.BSkillID)(this)).Value != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0045;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Common.BSkillID)(this)).Value.GetHashCode()));
					goto IL_0045;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Common.BSkillID)(this)).Name.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0055;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Common.BSkillID)(this)).Name.GetHashCode()));
						goto IL_0055;
					}
					IL_0055:
					num = 5;
					continue;
					IL_0045:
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
						goto __obf_state_1330_default;
			__obf_state_1330_default:
				if (((Cfg.Common.BSkillID)(this)).Name.Length != 0)
				{
					goto __obf_state_1330_3;
				}
				goto IL_0026;
			__obf_state_1330_5:
				if (((Cfg.Common.BSkillID)(this)).Value != 0)
				{
					goto __obf_state_1330_1;
				}
				goto IL_00c4;
			__obf_state_1330_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Common.BSkillID)(this)).Name));
				goto IL_0026;
			__obf_state_1330_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1330_2;
				}
				return;
			__obf_state_1330_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Common.BSkillID)(this)).Value));
				goto IL_00c4;
			__obf_state_1330_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0026:
				goto __obf_state_1330_5;
			IL_00c4:
				goto __obf_state_1330_0;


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
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Common.BSkillID)(this)).Name.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00f9;
				case 0:
					if (((Cfg.Common.BSkillID)(this)).Value != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00bd;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Common.BSkillID)(this)).Value))));
					goto IL_00bd;
				case 3:
					{
						num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Common.BSkillID)(this)).Name));
						goto IL_00f9;
					}
					IL_00f9:
					num = 0;
					continue;
					IL_00bd:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BSkillID other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1331_default;
			__obf_state_1331_1:
				if (((Cfg.Common.BSkillID)(other)).Value != 0)
				{
					goto __obf_state_1331_0;
				}
				goto IL_007d;
			__obf_state_1331_4:
				((Cfg.Common.BSkillID)(this)).Name = (string)(((Cfg.Common.BSkillID)(other)).Name);
				goto IL_0034;
			__obf_state_1331_default:
				if (((Cfg.Common.BSkillID)(other)).Name.Length != 0)
				{
					goto __obf_state_1331_4;
				}
				goto IL_0034;
			__obf_state_1331_0:
				((Cfg.Common.BSkillID)(this)).Value = (((Cfg.Common.BSkillID)(other)).Value);
				goto IL_007d;
			__obf_state_1331_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_007d:
				goto __obf_state_1331_3;
			IL_0034:
				goto __obf_state_1331_1;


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
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 4 : 5);
						continue;
					case 2:
						((Cfg.Common.BSkillID)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 5:
						((Cfg.Common.BSkillID)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 4:
						num = ((num2 == (uint)16) ? 2 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
