namespace Cfg.Memorycard
{
	public sealed class EffectValueAddItem : IMessage<EffectValueAddItem>, IMessage, IEquatable<EffectValueAddItem>, IDeepCloneable<EffectValueAddItem>, IBufferMessage
	{
		private static readonly MessageParser<EffectValueAddItem> _parser = new MessageParser<EffectValueAddItem>(() => new EffectValueAddItem());

		private UnknownFieldSet _unknownFields;

		public const int GradeFieldNumber = 1;

		private int grade_;

		public const int IncreaseEffectIdFieldNumber = 2;

		private int increaseEffectId_;

		public const int DecreaseEffectIdFieldNumber = 3;

		private int decreaseEffectId_;

		[DebuggerNonUserCode]
		public static MessageParser<EffectValueAddItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMemorycardReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => EffectValueAddItem.Descriptor;

		[DebuggerNonUserCode]
		public int Grade
		{
			get
			{
				return grade_;
			}
			set
			{
				grade_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IncreaseEffectId
		{
			get
			{
				return increaseEffectId_;
			}
			set
			{
				increaseEffectId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DecreaseEffectId
		{
			get
			{
				return decreaseEffectId_;
			}
			set
			{
				decreaseEffectId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EffectValueAddItem()
		{
		}

		[DebuggerNonUserCode]
		public EffectValueAddItem(EffectValueAddItem other)
			: this()
		{
			grade_ = other.grade_;
			increaseEffectId_ = other.increaseEffectId_;
			decreaseEffectId_ = other.decreaseEffectId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public EffectValueAddItem Clone()
		{
			return new EffectValueAddItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((EffectValueAddItem)(this)).Equals((EffectValueAddItem)(other as EffectValueAddItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(EffectValueAddItem other)
		{
			int num = ((other != null) ? 8 : 5);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((EffectValueAddItem)(this)).DecreaseEffectId == ((EffectValueAddItem)(other)).DecreaseEffectId) ? 0 : 2);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((EffectValueAddItem)(this)).Grade == ((EffectValueAddItem)(other)).Grade) ? 9 : 1);
					break;
				case 8:
					num = ((other != this) ? 7 : 6);
					break;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((((EffectValueAddItem)(this)).IncreaseEffectId != ((EffectValueAddItem)(other)).IncreaseEffectId) ? 3 : 4);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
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
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					num2 ^= ((EffectValueAddItem)(this)).Grade.GetHashCode();
					goto IL_0089;
				case 5:
					if (((EffectValueAddItem)(this)).IncreaseEffectId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0108;
				case 3:
					if (((EffectValueAddItem)(this)).DecreaseEffectId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_006c;
				case 1:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((EffectValueAddItem)(this)).IncreaseEffectId.GetHashCode()));
					goto IL_0108;
				case 7:
					num2 = ExprUtility.Xor((num2), (((EffectValueAddItem)(this)).DecreaseEffectId.GetHashCode()));
					goto IL_006c;
				default:
					{
						num2 = 1;
						if (((EffectValueAddItem)(this)).Grade != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0089;
					}
					IL_0108:
					num = 3;
					continue;
					IL_0089:
					num = 5;
					continue;
					IL_006c:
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
						goto __obf_state_712_default;
			__obf_state_712_4:
				if (_unknownFields != null)
				{
					goto __obf_state_712_0;
				}
				return;
			__obf_state_712_2:
				if (((EffectValueAddItem)(this)).DecreaseEffectId != 0)
				{
					goto __obf_state_712_7;
				}
				goto IL_009e;
			__obf_state_712_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((EffectValueAddItem)(this)).IncreaseEffectId));
				goto IL_0039;
			__obf_state_712_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_712_6:
				if (((EffectValueAddItem)(this)).IncreaseEffectId != 0)
				{
					goto __obf_state_712_1;
				}
				goto IL_0039;
			__obf_state_712_default:
				if (((EffectValueAddItem)(this)).Grade != 0)
				{
					goto __obf_state_712_3;
				}
				goto IL_0031;
			__obf_state_712_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((EffectValueAddItem)(this)).DecreaseEffectId));
				goto IL_009e;
			__obf_state_712_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((EffectValueAddItem)(this)).Grade));
					goto IL_0031;
				}
			IL_0031:
				goto __obf_state_712_6;
			IL_009e:
				goto __obf_state_712_4;
			IL_0039:
				goto __obf_state_712_2;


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
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((EffectValueAddItem)(this)).DecreaseEffectId));
					goto IL_015e;
				case 3:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 5:
					if (((EffectValueAddItem)(this)).DecreaseEffectId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_015e;
				default:
					num2 = 0;
					if (((EffectValueAddItem)(this)).Grade != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00b8;
				case 0:
					if (((EffectValueAddItem)(this)).IncreaseEffectId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0068;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((EffectValueAddItem)(this)).Grade))));
					goto IL_00b8;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((EffectValueAddItem)(this)).IncreaseEffectId));
					goto IL_0068;
				case 6:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0068:
					num = 5;
					continue;
					IL_015e:
					num = 3;
					continue;
					IL_00b8:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(EffectValueAddItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_713_default;
			__obf_state_713_5:
				if (((EffectValueAddItem)(other)).IncreaseEffectId != 0)
				{
					goto __obf_state_713_6;
				}
				goto IL_003c;
			__obf_state_713_0:
				if (((EffectValueAddItem)(other)).DecreaseEffectId != 0)
				{
					goto __obf_state_713_1;
				}
				goto IL_002c;
			__obf_state_713_6:
				((EffectValueAddItem)(this)).IncreaseEffectId = (((EffectValueAddItem)(other)).IncreaseEffectId);
				goto IL_003c;
			__obf_state_713_default:
				if (((EffectValueAddItem)(other)).Grade != 0)
				{
					goto __obf_state_713_4;
				}
				goto IL_00da;
			__obf_state_713_1:
				((EffectValueAddItem)(this)).DecreaseEffectId = (((EffectValueAddItem)(other)).DecreaseEffectId);
				goto IL_002c;
			__obf_state_713_4:
				((EffectValueAddItem)(this)).Grade = (((EffectValueAddItem)(other)).Grade);
				goto IL_00da;
			__obf_state_713_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00da:
				goto __obf_state_713_5;
			IL_003c:
				goto __obf_state_713_0;
			IL_002c:
				goto __obf_state_713_3;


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
					case 1:
						((EffectValueAddItem)(this)).IncreaseEffectId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 != (uint)(24)) ? 7 : 0);
						continue;
					case 0:
						((EffectValueAddItem)(this)).DecreaseEffectId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((EffectValueAddItem)(this)).Grade = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 3 : 5);
						continue;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						num = ((num2 != (uint)16) ? 6 : 1);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
