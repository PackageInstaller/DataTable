namespace Cfg.Common
{
	public sealed class BListInt : IMessage<BListInt>, IMessage, IEquatable<BListInt>, IDeepCloneable<BListInt>, IBufferMessage
	{
		private static readonly MessageParser<BListInt> _parser = new MessageParser<BListInt>(() => new BListInt());

		private UnknownFieldSet _unknownFields;

		public const int NameFieldNumber = 1;

		private string name_ = "";

		public const int ValueFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_value_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> value_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<BListInt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Common.BListInt.Descriptor;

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
		public BListInt()
		{
		}

		[DebuggerNonUserCode]
		public BListInt(BListInt other)
			: this()
		{
			name_ = other.name_;
			value_ = ((RepeatedField<int>)(other.value_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BListInt Clone()
		{
			return new BListInt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Common.BListInt)(this)).Equals((Cfg.Common.BListInt)(other as BListInt));
		}

		[DebuggerNonUserCode]
		public bool Equals(BListInt other)
		{
			int num = ((other == null) ? 1 : 6);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					num = (((RepeatedField<int>)(value_)).Equals((RepeatedField<int>)(other.value_)) ? 5 : 7);
					break;
				case 6:
					num = ((other != this) ? 0 : 3);
					break;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!(((Cfg.Common.BListInt)(this)).Name != ((Cfg.Common.BListInt)(other)).Name)) ? 4 : 2);
					break;
				case 2:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Common.BListInt)(this)).Name.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_006c;
				case 2:
					num2 ^= ((Cfg.Common.BListInt)(this)).Name.GetHashCode();
					goto IL_006c;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					{
						num2 ^= value_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_006c:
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
						goto __obf_state_1328_default;
			__obf_state_1328_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1328_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Common.BListInt)(this)).Name));
				goto IL_0062;
			__obf_state_1328_default:
				if (((Cfg.Common.BListInt)(this)).Name.Length != 0)
				{
					goto __obf_state_1328_2;
				}
				goto IL_0062;
			__obf_state_1328_3:
				{
					((RepeatedField<int>)(value_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_value_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_1328_0;
					}
					return;
				}
			IL_0062:
				goto __obf_state_1328_3;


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
				case 3:
					num2 += ((RepeatedField<int>)(value_)).CalculateSize((FieldCodec<int>)(_repeated_value_codec));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Common.BListInt)(this)).Name));
					goto IL_006b;
				default:
					{
						num2 = 0;
						if (((Cfg.Common.BListInt)(this)).Name.Length != 0)
						{
							num = 2;
							continue;
						}
						goto IL_006b;
					}
					IL_006b:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BListInt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1329_default;
			__obf_state_1329_2:
				((Cfg.Common.BListInt)(this)).Name = (string)(((Cfg.Common.BListInt)(other)).Name);
				goto IL_001c;
			__obf_state_1329_default:
				if (((Cfg.Common.BListInt)(other)).Name.Length != 0)
				{
					goto __obf_state_1329_2;
				}
				goto IL_001c;
			__obf_state_1329_1:
				{
					((RepeatedField<int>)(value_)).Add((IEnumerable<int>)(other.value_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_1329_1;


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
						((Cfg.Common.BListInt)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 5:
						if (num2 != (uint)18)
						{
							num = 3;
							continue;
						}
						goto IL_00d3;
					case 4:
						((RepeatedField<int>)(value_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_value_codec));
						break;
					default:
						num = ((num2 == (uint)(10)) ? 2 : 6);
						continue;
					case 6:
						if (num2 != (uint)16)
						{
							num = 5;
							continue;
						}
						goto IL_00d3;
					case 3:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_00d3:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
