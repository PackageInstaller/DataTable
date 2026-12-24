namespace Vcm.Protocol
{
	public sealed class UInt64KV : IMessage<UInt64KV>, IMessage, IEquatable<UInt64KV>, IDeepCloneable<UInt64KV>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<UInt64KV> _parser = new MessageParser<UInt64KV>(() => new UInt64KV());

		private UnknownFieldSet _unknownFields;

		public const int KeyFieldNumber = 1;

		private ulong key_;

		public const int ValueFieldNumber = 2;

		private ulong value_;

		[DebuggerNonUserCode]
		public static MessageParser<UInt64KV> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => UInt64KV.Descriptor;

		[DebuggerNonUserCode]
		public ulong Key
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
		public ulong Value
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
		public UInt64KV()
		{
		}

		[DebuggerNonUserCode]
		public UInt64KV(UInt64KV other)
			: this()
		{
			key_ = other.key_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public UInt64KV Clone()
		{
			return new UInt64KV(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((UInt64KV)(this)).Equals((UInt64KV)(other as UInt64KV));
		}

		[DebuggerNonUserCode]
		public bool Equals(UInt64KV other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = ((((UInt64KV)(this)).Key == ((UInt64KV)(other)).Key) ? 2 : 7);
					break;
				case 2:
					num = ((((UInt64KV)(this)).Value != ((UInt64KV)(other)).Value) ? 1 : 6);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 4 : 5);
					break;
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
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((UInt64KV)(this)).Key != 0L)
					{
						num = 4;
						continue;
					}
					goto IL_0049;
				case 5:
					if (((UInt64KV)(this)).Value != 0L)
					{
						num = 3;
						continue;
					}
					goto IL_00d4;
				case 3:
					num2 ^= ((UInt64KV)(this)).Value.GetHashCode();
					goto IL_00d4;
				case 4:
					{
						num2 = ExprUtility.Xor((num2), (((UInt64KV)(this)).Key.GetHashCode()));
						goto IL_0049;
					}
					IL_00d4:
					num = 1;
					continue;
					IL_0049:
					num = 5;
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 4:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((UInt64KV)(this)).Key));
					goto IL_00ce;
				case 2:
					if (((UInt64KV)(this)).Value != 0L)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((UInt64KV)(this)).Value));
					break;
				default:
					{
						if (((UInt64KV)(this)).Key != 0L)
						{
							num = 4;
							continue;
						}
						goto IL_00ce;
					}
					IL_00ce:
					num = 2;
					continue;
				}
				num = 1;
			}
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
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeUInt64Size((((UInt64KV)(this)).Value))));
					goto IL_00f7;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeUInt64Size((((UInt64KV)(this)).Key));
					goto IL_010d;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (((UInt64KV)(this)).Value != 0L)
					{
						num = 4;
						continue;
					}
					goto IL_00f7;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((UInt64KV)(this)).Key != 0L)
						{
							num = 1;
							continue;
						}
						goto IL_010d;
					}
					IL_010d:
					num = 2;
					continue;
					IL_00f7:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(UInt64KV other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_46_default;
			__obf_state_46_4:
				if (((UInt64KV)(other)).Value != 0L)
				{
					goto __obf_state_46_0;
				}
				goto IL_0046;
			__obf_state_46_1:
				((UInt64KV)(this)).Key = (((UInt64KV)(other)).Key);
				goto IL_002f;
			__obf_state_46_0:
				((UInt64KV)(this)).Value = (((UInt64KV)(other)).Value);
				goto IL_0046;
			__obf_state_46_default:
				if (((UInt64KV)(other)).Key != 0L)
				{
					goto __obf_state_46_1;
				}
				goto IL_002f;
			__obf_state_46_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0046:
				goto __obf_state_46_3;
			IL_002f:
				goto __obf_state_46_4;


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
					case 5:
						num = ((num2 != (uint)16) ? 4 : 1);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 == (uint)8) ? 2 : 5);
						continue;
					case 2:
						((UInt64KV)(this)).Key = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 1:
						((UInt64KV)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
