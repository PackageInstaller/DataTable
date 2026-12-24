namespace Cfg.Common
{
	public sealed class BSingle : IMessage<BSingle>, IMessage, IEquatable<BSingle>, IDeepCloneable<BSingle>, IBufferMessage
	{
		private static readonly MessageParser<BSingle> _parser = new MessageParser<BSingle>(() => new BSingle());

		private UnknownFieldSet _unknownFields;

		public const int NameFieldNumber = 1;

		private string name_ = "";

		public const int ValueFieldNumber = 2;

		private float value_;

		[DebuggerNonUserCode]
		public static MessageParser<BSingle> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Common.BSingle.Descriptor;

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
		public float Value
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
		public BSingle()
		{
		}

		[DebuggerNonUserCode]
		public BSingle(BSingle other)
			: this()
		{
			name_ = other.name_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BSingle Clone()
		{
			return new BSingle(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Common.BSingle)(this)).Equals((Cfg.Common.BSingle)(other as BSingle));
		}

		[DebuggerNonUserCode]
		public bool Equals(BSingle other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 0 : 7);
					break;
				case 2:
					num = (ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(((Cfg.Common.BSingle)(this)).Value, ((Cfg.Common.BSingle)(other)).Value) ? 3 : 4);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(1) != 0;
				case 7:
					num = ((((Cfg.Common.BSingle)(this)).Name != ((Cfg.Common.BSingle)(other)).Name) ? 6 : 2);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(((Cfg.Common.BSingle)(this)).Value);
					goto IL_004d;
				case 0:
					if (((Cfg.Common.BSingle)(this)).Value != 1913848805)
					{
						num = 1;
						continue;
					}
					goto IL_004d;
				default:
					num2 = 1;
					if (((Cfg.Common.BSingle)(this)).Name.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00c8;
				case 3:
					num2 ^= ((Cfg.Common.BSingle)(this)).Name.GetHashCode();
					goto IL_00c8;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_004d:
					num = 2;
					continue;
					IL_00c8:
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
						goto __obf_state_1323_default;
			__obf_state_1323_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1323_5:
				if (((Cfg.Common.BSingle)(this)).Value != 1913848805)
				{
					goto __obf_state_1323_4;
				}
				goto IL_00d1;
			__obf_state_1323_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1323_2;
				}
				return;
			__obf_state_1323_default:
				if (((Cfg.Common.BSingle)(this)).Name.Length != 0)
				{
					goto __obf_state_1323_3;
				}
				goto IL_00c6;
			__obf_state_1323_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Common.BSingle)(this)).Name));
				goto IL_00c6;
			__obf_state_1323_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(21))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteFloat((((Cfg.Common.BSingle)(this)).Value));
					goto IL_00d1;
				}
			IL_00c6:
				goto __obf_state_1323_5;
			IL_00d1:
				goto __obf_state_1323_1;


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
				case 2:
					if (((Cfg.Common.BSingle)(this)).Value != 1913848805)
					{
						num = 1;
						continue;
					}
					goto IL_00e8;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Common.BSingle)(this)).Name));
					goto IL_00f3;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Common.BSingle)(this)).Name.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00f3;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					{
						num2 += 5;
						goto IL_00e8;
					}
					IL_00e8:
					num = 3;
					continue;
					IL_00f3:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BSingle other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1324_default;
			__obf_state_1324_2:
				((Cfg.Common.BSingle)(this)).Name = (string)(((Cfg.Common.BSingle)(other)).Name);
				goto IL_0051;
			__obf_state_1324_default:
				if (((Cfg.Common.BSingle)(other)).Name.Length != 0)
				{
					goto __obf_state_1324_2;
				}
				goto IL_0051;
			__obf_state_1324_0:
				if (((Cfg.Common.BSingle)(other)).Value != 1913848805)
				{
					goto __obf_state_1324_3;
				}
				goto IL_008a;
			__obf_state_1324_3:
				((Cfg.Common.BSingle)(this)).Value = (((Cfg.Common.BSingle)(other)).Value);
				goto IL_008a;
			__obf_state_1324_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_008a:
				goto __obf_state_1324_1;
			IL_0051:
				goto __obf_state_1324_0;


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
					case 2:
						((Cfg.Common.BSingle)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadFloat());
						break;
					default:
						num = ((num2 != (uint)(10)) ? 4 : 3);
						continue;
					case 4:
						num = ((num2 != (uint)(21)) ? 1 : 2);
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 3:
						((Cfg.Common.BSingle)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					}
					break;
				}
			}
		}
	}
}
