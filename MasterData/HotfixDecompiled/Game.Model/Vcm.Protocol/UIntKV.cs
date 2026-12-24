namespace Vcm.Protocol
{
	public sealed class UIntKV : IMessage<UIntKV>, IMessage, IEquatable<UIntKV>, IDeepCloneable<UIntKV>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<UIntKV> _parser = new MessageParser<UIntKV>(() => new UIntKV());

		private UnknownFieldSet _unknownFields;

		public const int KeyFieldNumber = 1;

		private uint key_;

		public const int ValueFieldNumber = 2;

		private uint value_;

		[DebuggerNonUserCode]
		public static MessageParser<UIntKV> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => UIntKV.Descriptor;

		[DebuggerNonUserCode]
		public uint Key
		{
			get
			{
				return key_;
			}
			set
			{
				key_ = value;
			}
		}

		[DebuggerNonUserCode]
		public uint Value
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
		public UIntKV()
		{
		}

		[DebuggerNonUserCode]
		public UIntKV(UIntKV other)
			: this()
		{
			key_ = other.key_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public UIntKV Clone()
		{
			return new UIntKV(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((UIntKV)(this)).Equals((UIntKV)(other as UIntKV));
		}

		[DebuggerNonUserCode]
		public bool Equals(UIntKV other)
		{
			int num = ((other == null) ? 6 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 3:
					num = ((other != this) ? 2 : 1);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 7:
					num = ((((UIntKV)(this)).Value == ((UIntKV)(other)).Value) ? 4 : 0);
					break;
				case 2:
					num = ((((UIntKV)(this)).Key != ((UIntKV)(other)).Key) ? 5 : 7);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((UIntKV)(this)).Key.GetHashCode()));
					goto IL_00c7;
				default:
					num2 = 1;
					if (((UIntKV)(this)).Key != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00c7;
				case 5:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					num2 ^= ((UIntKV)(this)).Value.GetHashCode();
					goto IL_0073;
				case 2:
					{
						if (((UIntKV)(this)).Value != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0073;
					}
					IL_0073:
					num = 5;
					continue;
					IL_00c7:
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
						goto __obf_state_43_default;
			__obf_state_43_5:
				if (((UIntKV)(this)).Value != 0)
				{
					goto __obf_state_43_1;
				}
				goto IL_0055;
			__obf_state_43_0:
				if (_unknownFields != null)
				{
					goto __obf_state_43_4;
				}
				return;
			__obf_state_43_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((UIntKV)(this)).Key));
				goto IL_00d7;
			__obf_state_43_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((UIntKV)(this)).Value));
				goto IL_0055;
			__obf_state_43_default:
				if (((UIntKV)(this)).Key != 0)
				{
					goto __obf_state_43_3;
				}
				goto IL_00d7;
			__obf_state_43_4:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00d7:
				goto __obf_state_43_5;
			IL_0055:
				goto __obf_state_43_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((UIntKV)(this)).Value != 0)
					{
						num = 1;
						continue;
					}
					goto IL_010b;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeUInt32Size((((UIntKV)(this)).Value))))));
					goto IL_010b;
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((UIntKV)(this)).Key != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0086;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeUInt32Size((((UIntKV)(this)).Key))));
					goto IL_0086;
				case 0:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0086:
					num = 5;
					continue;
					IL_010b:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(UIntKV other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_44_default;
			__obf_state_44_4:
				if (((UIntKV)(other)).Value != 0)
				{
					goto __obf_state_44_2;
				}
				goto IL_0059;
			__obf_state_44_3:
				((UIntKV)(this)).Key = (((UIntKV)(other)).Key);
				goto IL_003b;
			__obf_state_44_2:
				((UIntKV)(this)).Value = (((UIntKV)(other)).Value);
				goto IL_0059;
			__obf_state_44_default:
				if (((UIntKV)(other)).Key != 0)
				{
					goto __obf_state_44_3;
				}
				goto IL_003b;
			__obf_state_44_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_44_0;
			IL_003b:
				goto __obf_state_44_4;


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
						num = 0;
						continue;
					case 3:
						((UIntKV)(this)).Key = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 4:
						((UIntKV)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 != (uint)16) ? 2 : 4);
						continue;
					default:
						num = ((num2 == (uint)8) ? 3 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
