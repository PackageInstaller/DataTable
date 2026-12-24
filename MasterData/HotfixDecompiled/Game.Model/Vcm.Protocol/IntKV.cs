namespace Vcm.Protocol
{
	public sealed class IntKV : IMessage<IntKV>, IMessage, IEquatable<IntKV>, IDeepCloneable<IntKV>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<IntKV> _parser = new MessageParser<IntKV>(() => new IntKV());

		private UnknownFieldSet _unknownFields;

		public const int KeyFieldNumber = 1;

		private int key_;

		public const int ValueFieldNumber = 2;

		private int value_;

		[DebuggerNonUserCode]
		public static MessageParser<IntKV> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => IntKV.Descriptor;

		[DebuggerNonUserCode]
		public int Key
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
		public IntKV()
		{
		}

		[DebuggerNonUserCode]
		public IntKV(IntKV other)
			: this()
		{
			key_ = other.key_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public IntKV Clone()
		{
			return new IntKV(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((IntKV)(this)).Equals((IntKV)(other as IntKV));
		}

		[DebuggerNonUserCode]
		public bool Equals(IntKV other)
		{
			int num = ((other == null) ? 7 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other == this) ? 1 : 6);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((IntKV)(this)).Value != ((IntKV)(other)).Value) ? 2 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 6:
					num = ((((IntKV)(this)).Key != ((IntKV)(other)).Key) ? 4 : 5);
					break;
				case 3:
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((IntKV)(this)).Key.GetHashCode()));
					goto IL_00d4;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((IntKV)(this)).Key != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00d4;
				case 5:
					num2 ^= ((IntKV)(this)).Value.GetHashCode();
					goto IL_007b;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					{
						if (((IntKV)(this)).Value != 0)
						{
							num = 5;
							continue;
						}
						goto IL_007b;
					}
					IL_00d4:
					num = 4;
					continue;
					IL_007b:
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
						goto __obf_state_41_default;
			__obf_state_41_default:
				if (((IntKV)(this)).Key != 0)
				{
					goto __obf_state_41_5;
				}
				goto IL_008a;
			__obf_state_41_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_41_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((IntKV)(this)).Key));
				goto IL_008a;
			__obf_state_41_2:
				if (((IntKV)(this)).Value != 0)
				{
					goto __obf_state_41_1;
				}
				goto IL_00de;
			__obf_state_41_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((IntKV)(this)).Value));
				goto IL_00de;
			__obf_state_41_0:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_41_4;
					}
					return;
				}
			IL_008a:
				goto __obf_state_41_2;
			IL_00de:
				goto __obf_state_41_0;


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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((IntKV)(this)).Value));
					goto IL_0031;
				case 0:
					if (((IntKV)(this)).Value != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0031;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((IntKV)(this)).Key))));
					goto IL_008f;
				default:
					num2 = 0;
					if (((IntKV)(this)).Key != 0)
					{
						num = 2;
						continue;
					}
					goto IL_008f;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0031:
					num = 3;
					continue;
					IL_008f:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(IntKV other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_42_default;
			__obf_state_42_3:
				if (((IntKV)(other)).Value != 0)
				{
					goto __obf_state_42_2;
				}
				goto IL_009b;
			__obf_state_42_1:
				((IntKV)(this)).Key = (((IntKV)(other)).Key);
				goto IL_005f;
			__obf_state_42_default:
				if (((IntKV)(other)).Key != 0)
				{
					goto __obf_state_42_1;
				}
				goto IL_005f;
			__obf_state_42_2:
				((IntKV)(this)).Value = (((IntKV)(other)).Value);
				goto IL_009b;
			__obf_state_42_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009b:
				goto __obf_state_42_4;
			IL_005f:
				goto __obf_state_42_3;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 2:
						((IntKV)(this)).Key = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)16) ? 1 : 5);
						continue;
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((IntKV)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
