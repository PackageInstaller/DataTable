namespace Cfg.Pvparena
{
	public sealed class RandomAttributeItem : IMessage<RandomAttributeItem>, IMessage, IEquatable<RandomAttributeItem>, IDeepCloneable<RandomAttributeItem>, IBufferMessage
	{
		private static readonly MessageParser<RandomAttributeItem> _parser = new MessageParser<RandomAttributeItem>(() => new RandomAttributeItem());

		private UnknownFieldSet _unknownFields;

		public const int WeightFieldNumber = 1;

		private int weight_;

		public const int WillPowerFieldNumber = 2;

		private int willPower_;

		public const int LoigcFieldNumber = 3;

		private int loigc_;

		public const int PerceptionFieldNumber = 4;

		private int perception_;

		[DebuggerNonUserCode]
		public static MessageParser<RandomAttributeItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPvparenaReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => RandomAttributeItem.Descriptor;

		[DebuggerNonUserCode]
		public int Weight
		{
			get
			{
				return weight_;
			}
			set
			{
				weight_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int WillPower
		{
			get
			{
				return willPower_;
			}
			set
			{
				willPower_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Loigc
		{
			get
			{
				return loigc_;
			}
			set
			{
				loigc_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Perception
		{
			get
			{
				return perception_;
			}
			set
			{
				perception_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RandomAttributeItem()
		{
		}

		[DebuggerNonUserCode]
		public RandomAttributeItem(RandomAttributeItem other)
			: this()
		{
			weight_ = other.weight_;
			willPower_ = other.willPower_;
			loigc_ = other.loigc_;
			perception_ = other.perception_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public RandomAttributeItem Clone()
		{
			return new RandomAttributeItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((RandomAttributeItem)(this)).Equals((RandomAttributeItem)(other as RandomAttributeItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(RandomAttributeItem other)
		{
			int num = ((other != null) ? 7 : 10);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((RandomAttributeItem)(this)).Loigc == ((RandomAttributeItem)(other)).Loigc) ? 0 : 8);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)(0) != 0;
				case 0:
					num = ((((RandomAttributeItem)(this)).Perception != ((RandomAttributeItem)(other)).Perception) ? 4 : 9);
					break;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((((RandomAttributeItem)(this)).WillPower != ((RandomAttributeItem)(other)).WillPower) ? 3 : 5);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((other == this) ? 6 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((((RandomAttributeItem)(this)).Weight != ((RandomAttributeItem)(other)).Weight) ? 11 : 2);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= ((RandomAttributeItem)(this)).Perception.GetHashCode();
					goto IL_0061;
				case 0:
					num2 = ExprUtility.Xor((num2), (((RandomAttributeItem)(this)).WillPower.GetHashCode()));
					goto IL_0041;
				case 7:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 9:
					num2 ^= ((RandomAttributeItem)(this)).Weight.GetHashCode();
					goto IL_0182;
				case 3:
					num2 ^= ((RandomAttributeItem)(this)).Loigc.GetHashCode();
					goto IL_0177;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((RandomAttributeItem)(this)).Weight != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0182;
				case 4:
					if (((RandomAttributeItem)(this)).Loigc != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0177;
				case 2:
					if (((RandomAttributeItem)(this)).WillPower != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0041;
				case 8:
					if (((RandomAttributeItem)(this)).Perception != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0061;
				case 5:
					{
						if (_unknownFields != null)
						{
							num = 7;
							continue;
						}
						break;
					}
					IL_0041:
					num = 4;
					continue;
					IL_0061:
					num = 5;
					continue;
					IL_0177:
					num = 8;
					continue;
					IL_0182:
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
						goto __obf_state_598_default;
			__obf_state_598_default:
				if (((RandomAttributeItem)(this)).Weight != 0)
				{
					goto __obf_state_598_7;
				}
				goto IL_0184;
			__obf_state_598_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_598_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RandomAttributeItem)(this)).WillPower));
				goto IL_0164;
			__obf_state_598_0:
				if (((RandomAttributeItem)(this)).WillPower != 0)
				{
					goto __obf_state_598_9;
				}
				goto IL_0164;
			__obf_state_598_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RandomAttributeItem)(this)).Loigc));
				goto IL_00ac;
			__obf_state_598_1:
				if (((RandomAttributeItem)(this)).Loigc != 0)
				{
					goto __obf_state_598_6;
				}
				goto IL_00ac;
			__obf_state_598_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RandomAttributeItem)(this)).Weight));
				goto IL_0184;
			__obf_state_598_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RandomAttributeItem)(this)).Perception));
				goto IL_0069;
			__obf_state_598_3:
				if (((RandomAttributeItem)(this)).Perception != 0)
				{
					goto __obf_state_598_4;
				}
				goto IL_0069;
			__obf_state_598_5:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_598_2;
					}
					return;
				}
			IL_0164:
				goto __obf_state_598_1;
			IL_0069:
				goto __obf_state_598_5;
			IL_00ac:
				goto __obf_state_598_3;
			IL_0184:
				goto __obf_state_598_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((RandomAttributeItem)(this)).Perception != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00aa;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((RandomAttributeItem)(this)).Perception))));
					goto IL_00aa;
				case 8:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((RandomAttributeItem)(this)).Loigc));
					goto IL_01c8;
				case 5:
					if (((RandomAttributeItem)(this)).Loigc != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01c8;
				case 0:
					if (((RandomAttributeItem)(this)).WillPower != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0073;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((RandomAttributeItem)(this)).WillPower))));
					goto IL_0073;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((RandomAttributeItem)(this)).Weight));
					goto IL_00c5;
				default:
					{
						num2 = 0;
						if (((RandomAttributeItem)(this)).Weight != 0)
						{
							num = 9;
							continue;
						}
						goto IL_00c5;
					}
					IL_00c5:
					num = 0;
					continue;
					IL_0073:
					num = 5;
					continue;
					IL_01c8:
					num = 4;
					continue;
					IL_00aa:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(RandomAttributeItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_599_default;
			__obf_state_599_5:
				if (((RandomAttributeItem)(other)).WillPower != 0)
				{
					goto __obf_state_599_3;
				}
				goto IL_0037;
			__obf_state_599_2:
				((RandomAttributeItem)(this)).Loigc = (((RandomAttributeItem)(other)).Loigc);
				goto IL_008b;
			__obf_state_599_default:
				if (((RandomAttributeItem)(other)).Weight != 0)
				{
					goto __obf_state_599_4;
				}
				goto IL_00d5;
			__obf_state_599_6:
				((RandomAttributeItem)(this)).Perception = (((RandomAttributeItem)(other)).Perception);
				goto IL_0083;
			__obf_state_599_4:
				((RandomAttributeItem)(this)).Weight = (((RandomAttributeItem)(other)).Weight);
				goto IL_00d5;
			__obf_state_599_8:
				if (((RandomAttributeItem)(other)).Perception != 0)
				{
					goto __obf_state_599_6;
				}
				goto IL_0083;
			__obf_state_599_3:
				((RandomAttributeItem)(this)).WillPower = (((RandomAttributeItem)(other)).WillPower);
				goto IL_0037;
			__obf_state_599_1:
				if (((RandomAttributeItem)(other)).Loigc != 0)
				{
					goto __obf_state_599_2;
				}
				goto IL_008b;
			__obf_state_599_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_008b:
				goto __obf_state_599_8;
			IL_0083:
				goto __obf_state_599_7;
			IL_0037:
				goto __obf_state_599_1;
			IL_00d5:
				goto __obf_state_599_5;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 8:
						((RandomAttributeItem)(this)).Perception = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if (num2 != (uint)16)
						{
							goto IL_011b;
						}
						num = 10;
						continue;
					case 9:
						((RandomAttributeItem)(this)).Loigc = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						((RandomAttributeItem)(this)).WillPower = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 7 : 9);
						continue;
					case 0:
						num = ((num2 == (uint)8) ? 6 : 4);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 <= (uint)16) ? 0 : 5);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 7:
						if (num2 == (uint)32)
						{
							num = 8;
							continue;
						}
						goto IL_011b;
					case 6:
						{
							((RandomAttributeItem)(this)).Weight = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_011b:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
