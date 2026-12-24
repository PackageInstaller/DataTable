namespace Cfg.Common
{
	public sealed class BListSkillID : IMessage<BListSkillID>, IMessage, IEquatable<BListSkillID>, IDeepCloneable<BListSkillID>, IBufferMessage
	{
		private static readonly MessageParser<BListSkillID> _parser = new MessageParser<BListSkillID>(() => new BListSkillID());

		private UnknownFieldSet _unknownFields;

		public const int NameFieldNumber = 1;

		private string name_ = "";

		public const int ValueFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_value_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> value_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<BListSkillID> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Common.BListSkillID.Descriptor;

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
		public RepeatedField<int> Value => value_;

		[DebuggerNonUserCode]
		public BListSkillID()
		{
		}

		[DebuggerNonUserCode]
		public BListSkillID(BListSkillID other)
			: this()
		{
			name_ = other.name_;
			value_ = ((RepeatedField<int>)(other.value_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BListSkillID Clone()
		{
			return new BListSkillID(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Common.BListSkillID)(this)).Equals((Cfg.Common.BListSkillID)(other as BListSkillID));
		}

		[DebuggerNonUserCode]
		public bool Equals(BListSkillID other)
		{
			int num = ((other == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((other == this) ? 6 : 7);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = (((RepeatedField<int>)(value_)).Equals((RepeatedField<int>)(other.value_)) ? 4 : 0);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((!(((Cfg.Common.BListSkillID)(this)).Name != ((Cfg.Common.BListSkillID)(other)).Name)) ? 3 : 5);
					break;
				case 4:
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
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (value_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Common.BListSkillID)(this)).Name.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0088;
				case 1:
					{
						num2 ^= ((Cfg.Common.BListSkillID)(this)).Name.GetHashCode();
						goto IL_0088;
					}
					IL_0088:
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
						goto __obf_state_1332_default;
			__obf_state_1332_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1332_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Common.BListSkillID)(this)).Name));
				goto IL_0092;
			__obf_state_1332_2:
				((RepeatedField<int>)(value_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_value_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1332_3;
				}
				return;
			__obf_state_1332_default:
				{
					if (((Cfg.Common.BListSkillID)(this)).Name.Length != 0)
					{
						goto __obf_state_1332_1;
					}
					goto IL_0092;
				}
			IL_0092:
				goto __obf_state_1332_2;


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
				case 1:
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(value_)).CalculateSize((FieldCodec<int>)(_repeated_value_codec))));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Common.BListSkillID)(this)).Name.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00c5;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Common.BListSkillID)(this)).Name))));
						goto IL_00c5;
					}
					IL_00c5:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BListSkillID other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1333_default;
			__obf_state_1333_2:
				((Cfg.Common.BListSkillID)(this)).Name = (string)(((Cfg.Common.BListSkillID)(other)).Name);
				goto IL_0024;
			__obf_state_1333_default:
				if (((Cfg.Common.BListSkillID)(other)).Name.Length != 0)
				{
					goto __obf_state_1333_2;
				}
				goto IL_0024;
			__obf_state_1333_0:
				{
					((RepeatedField<int>)(value_)).Add((IEnumerable<int>)(other.value_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_1333_0;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if (num2 != (uint)16)
						{
							num = 4;
							continue;
						}
						goto IL_003a;
					case 3:
						((Cfg.Common.BListSkillID)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 6:
						((RepeatedField<int>)(value_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_value_codec));
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 3 : 1);
						continue;
					case 4:
						{
							if (num2 != (uint)18)
							{
								num = 5;
								continue;
							}
							goto IL_003a;
						}
						IL_003a:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
