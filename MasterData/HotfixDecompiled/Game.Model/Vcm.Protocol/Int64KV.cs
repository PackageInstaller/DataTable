namespace Vcm.Protocol
{
	public sealed class Int64KV : IMessage<Int64KV>, IMessage, IEquatable<Int64KV>, IDeepCloneable<Int64KV>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<Int64KV> _parser = new MessageParser<Int64KV>(() => new Int64KV());

		private UnknownFieldSet _unknownFields;

		public const int KeyFieldNumber = 1;

		private long key_;

		public const int ValueFieldNumber = 2;

		private long value_;

		[DebuggerNonUserCode]
		public static MessageParser<Int64KV> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Add((2018297415), (-2018297411))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Int64KV.Descriptor;

		[DebuggerNonUserCode]
		public long Key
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
		public long Value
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
		public Int64KV()
		{
		}

		[DebuggerNonUserCode]
		public Int64KV(Int64KV other)
			: this()
		{
			key_ = other.key_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public Int64KV Clone()
		{
			return new Int64KV(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Int64KV)(this)).Equals((Int64KV)(other as Int64KV));
		}

		[DebuggerNonUserCode]
		public bool Equals(Int64KV other)
		{
			int num = ((other == null) ? 5 : 7);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((Int64KV)(this)).Value == ((Int64KV)(other)).Value) ? 4 : 1);
					break;
				case 6:
					num = ((((Int64KV)(this)).Key != ((Int64KV)(other)).Key) ? 3 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 7:
					num = ((other == this) ? 2 : 6);
					break;
				case 2:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Int64KV)(this)).Key != 0L)
					{
						num = 0;
						continue;
					}
					goto IL_008f;
				case 1:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 ^= ((Int64KV)(this)).Key.GetHashCode();
					goto IL_008f;
				case 3:
					if (((Int64KV)(this)).Value != 0L)
					{
						num = 2;
						continue;
					}
					goto IL_007c;
				case 2:
					{
						num2 ^= ((Int64KV)(this)).Value.GetHashCode();
						goto IL_007c;
					}
					IL_007c:
					num = 1;
					continue;
					IL_008f:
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
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((Int64KV)(this)).Value));
					goto IL_0091;
				case 3:
					if (((Int64KV)(this)).Value != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_0091;
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					return;
				default:
					if (((Int64KV)(this)).Key != 0L)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((Int64KV)(this)).Key));
						break;
					}
					IL_0091:
					num = 2;
					continue;
				}
				num = 3;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt64Size((((Int64KV)(this)).Value))));
					goto IL_0095;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((Int64KV)(this)).Key));
					goto IL_00ab;
				case 3:
					if (((Int64KV)(this)).Value != 0L)
					{
						num = 4;
						continue;
					}
					goto IL_0095;
				default:
					num2 = 0;
					if (((Int64KV)(this)).Key != 0L)
					{
						num = 5;
						continue;
					}
					goto IL_00ab;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_00ab:
					num = 3;
					continue;
					IL_0095:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(Int64KV other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_45_default;
			__obf_state_45_2:
				((Int64KV)(this)).Value = (((Int64KV)(other)).Value);
				goto IL_009b;
			__obf_state_45_3:
				((Int64KV)(this)).Key = (((Int64KV)(other)).Key);
				goto IL_0063;
			__obf_state_45_default:
				if (((Int64KV)(other)).Key != 0L)
				{
					goto __obf_state_45_3;
				}
				goto IL_0063;
			__obf_state_45_0:
				if (((Int64KV)(other)).Value != 0L)
				{
					goto __obf_state_45_2;
				}
				goto IL_009b;
			__obf_state_45_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009b:
				goto __obf_state_45_4;
			IL_0063:
				goto __obf_state_45_0;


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
					case 5:
						((Int64KV)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 2:
						((Int64KV)(this)).Key = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 4:
						num = ((num2 != (uint)16) ? 3 : 5);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 != (uint)8) ? 4 : 2);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
