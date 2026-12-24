namespace Cfg.Numeric
{
	public sealed class Numeric : IMessage<Numeric>, IMessage, IEquatable<Numeric>, IDeepCloneable<Numeric>, IBufferMessage
	{
		private static readonly MessageParser<Numeric> _parser = new MessageParser<Numeric>(() => new Numeric());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private ENumericId id_;

		public const int TypeFieldNumber = 3;

		private ENumericType type_;

		public const int OwnerFieldNumber = 4;

		private ENumericOwner owner_;

		public const int DefaultFieldNumber = 5;

		private long default_;

		public const int MinFieldNumber = 6;

		private long min_;

		public const int MaxFieldNumber = 7;

		private long max_;

		public const int ValueTypeFieldNumber = 9;

		private ENumericValueType valueType_;

		[DebuggerNonUserCode]
		public static MessageParser<Numeric> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgNumericReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Numeric.Numeric.Descriptor;

		[DebuggerNonUserCode]
		public ENumericId Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ENumericType Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ENumericOwner Owner
		{
			get
			{
				return owner_;
			}
			set
			{
				owner_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long Default
		{
			get
			{
				return default_;
			}
			set
			{
				default_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long Min
		{
			get
			{
				return min_;
			}
			set
			{
				min_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long Max
		{
			get
			{
				return max_;
			}
			set
			{
				max_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ENumericValueType ValueType
		{
			get
			{
				return valueType_;
			}
			set
			{
				valueType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public Numeric()
		{
		}

		[DebuggerNonUserCode]
		public Numeric(Numeric other)
			: this()
		{
			id_ = other.id_;
			type_ = other.type_;
			owner_ = other.owner_;
			default_ = other.default_;
			min_ = other.min_;
			max_ = other.max_;
			valueType_ = other.valueType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public Numeric Clone()
		{
			return new Numeric(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Numeric.Numeric)(this)).Equals((Cfg.Numeric.Numeric)(other as Numeric));
		}

		[DebuggerNonUserCode]
		public bool Equals(Numeric other)
		{
			int num = ((other != null) ? 17 : 13);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((((Cfg.Numeric.Numeric)(this)).Owner != ((Cfg.Numeric.Numeric)(other)).Owner) ? 3 : 6);
					break;
				case 1:
					num = ((((Cfg.Numeric.Numeric)(this)).Id != ((Cfg.Numeric.Numeric)(other)).Id) ? 14 : 9);
					break;
				case 10:
					num = ((((Cfg.Numeric.Numeric)(this)).Max != ((Cfg.Numeric.Numeric)(other)).Max) ? 12 : 4);
					break;
				case 6:
					num = ((((Cfg.Numeric.Numeric)(this)).Default == ((Cfg.Numeric.Numeric)(other)).Default) ? 16 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Numeric.Numeric)(this)).Type == ((Cfg.Numeric.Numeric)(other)).Type) ? 8 : 5);
					break;
				case 16:
					num = ((((Cfg.Numeric.Numeric)(this)).Min != ((Cfg.Numeric.Numeric)(other)).Min) ? 7 : 10);
					break;
				case 2:
					return (byte)(0) != 0;
				case 17:
					num = ((other != this) ? 1 : 15);
					break;
				case 12:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					return (byte)(1) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Numeric.Numeric)(this)).ValueType != ((Cfg.Numeric.Numeric)(other)).ValueType) ? 2 : 11);
					break;
				case 11:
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
				case 13:
					if (((Cfg.Numeric.Numeric)(this)).Min != 0L)
					{
						num = 15;
						continue;
					}
					goto IL_00d2;
				case 15:
					num2 ^= ((Cfg.Numeric.Numeric)(this)).Min.GetHashCode();
					goto IL_00d2;
				case 12:
					if (((Cfg.Numeric.Numeric)(this)).ValueType != ENumericValueType.Undefined)
					{
						num = 11;
						continue;
					}
					goto IL_00ba;
				case 8:
					num2 ^= ((Cfg.Numeric.Numeric)(this)).Owner.GetHashCode();
					goto IL_0191;
				case 3:
					if (((Cfg.Numeric.Numeric)(this)).Default != 0L)
					{
						num = 4;
						continue;
					}
					goto IL_021e;
				case 0:
					num2 ^= ((Cfg.Numeric.Numeric)(this)).Type.GetHashCode();
					goto IL_007e;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Numeric.Numeric)(this)).Default.GetHashCode()));
					goto IL_021e;
				case 14:
					num2 ^= ((Cfg.Numeric.Numeric)(this)).Id.GetHashCode();
					goto IL_01b5;
				case 11:
					num2 ^= ((Cfg.Numeric.Numeric)(this)).ValueType.GetHashCode();
					goto IL_00ba;
				case 6:
					if (((Cfg.Numeric.Numeric)(this)).Type != ENumericType.Dynamic)
					{
						num = 0;
						continue;
					}
					goto IL_007e;
				default:
					num2 = 1;
					if (((Cfg.Numeric.Numeric)(this)).Id != ENumericId.None)
					{
						num = 14;
						continue;
					}
					goto IL_01b5;
				case 5:
					if (((Cfg.Numeric.Numeric)(this)).Owner != ENumericOwner.EmptyPlaceholder)
					{
						num = 8;
						continue;
					}
					goto IL_0191;
				case 7:
					num2 ^= ((Cfg.Numeric.Numeric)(this)).Max.GetHashCode();
					goto IL_01e2;
				case 10:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 1:
					if (((Cfg.Numeric.Numeric)(this)).Max != 0L)
					{
						num = 7;
						continue;
					}
					goto IL_01e2;
				case 9:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0191:
					num = 3;
					continue;
					IL_01e2:
					num = 12;
					continue;
					IL_00d2:
					num = 1;
					continue;
					IL_00ba:
					num = 10;
					continue;
					IL_01b5:
					num = 6;
					continue;
					IL_007e:
					num = 5;
					continue;
					IL_021e:
					num = 13;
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
						goto __obf_state_667_default;
			__obf_state_667_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Numeric.Numeric)(this)).Owner));
				goto IL_028e;
			__obf_state_667_5:
				if (((Cfg.Numeric.Numeric)(this)).Default != 0L)
				{
					goto __obf_state_667_4;
				}
				goto IL_00e2;
			__obf_state_667_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)57)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteSFixed64((((Cfg.Numeric.Numeric)(this)).Max));
				goto IL_008e;
			__obf_state_667_10:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_667_8:
				if (((Cfg.Numeric.Numeric)(this)).Type != ENumericType.Dynamic)
				{
					goto __obf_state_667_9;
				}
				goto IL_0138;
			__obf_state_667_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(49))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteSFixed64((((Cfg.Numeric.Numeric)(this)).Min));
				goto IL_01bb;
			__obf_state_667_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Numeric.Numeric)(this)).Id));
				goto IL_025b;
			__obf_state_667_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Numeric.Numeric)(this)).Type));
				goto IL_0138;
			__obf_state_667_default:
				if (((Cfg.Numeric.Numeric)(this)).Id != ENumericId.None)
				{
					goto __obf_state_667_1;
				}
				goto IL_025b;
			__obf_state_667_7:
				if (_unknownFields != null)
				{
					goto __obf_state_667_10;
				}
				return;
			__obf_state_667_6:
				if (((Cfg.Numeric.Numeric)(this)).Owner != ENumericOwner.EmptyPlaceholder)
				{
					goto __obf_state_667_12;
				}
				goto IL_028e;
			__obf_state_667_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Numeric.Numeric)(this)).ValueType));
				goto IL_020b;
			__obf_state_667_3:
				if (((Cfg.Numeric.Numeric)(this)).Min != 0L)
				{
					goto __obf_state_667_15;
				}
				goto IL_01bb;
			__obf_state_667_13:
				if (((Cfg.Numeric.Numeric)(this)).ValueType != ENumericValueType.Undefined)
				{
					goto __obf_state_667_14;
				}
				goto IL_020b;
			__obf_state_667_2:
				if (((Cfg.Numeric.Numeric)(this)).Max != 0L)
				{
					goto __obf_state_667_0;
				}
				goto IL_008e;
			__obf_state_667_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(41))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteSFixed64((((Cfg.Numeric.Numeric)(this)).Default));
					goto IL_00e2;
				}
			IL_008e:
				goto __obf_state_667_13;
			IL_020b:
				goto __obf_state_667_7;
			IL_028e:
				goto __obf_state_667_5;
			IL_00e2:
				goto __obf_state_667_3;
			IL_025b:
				goto __obf_state_667_8;
			IL_01bb:
				goto __obf_state_667_2;
			IL_0138:
				goto __obf_state_667_6;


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
				case 10:
					if (((Cfg.Numeric.Numeric)(this)).Min != 0L)
					{
						num = 7;
						continue;
					}
					goto IL_0257;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 += 9;
					goto IL_0088;
				case 13:
					if (((Cfg.Numeric.Numeric)(this)).Owner != ENumericOwner.EmptyPlaceholder)
					{
						num = 15;
						continue;
					}
					goto IL_01d9;
				case 9:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Numeric.Numeric)(this)).Id))));
					goto IL_01c3;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Numeric.Numeric)(this)).Id != ENumericId.None)
					{
						num = 9;
						continue;
					}
					goto IL_01c3;
				case 15:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Numeric.Numeric)(this)).Owner));
					goto IL_01d9;
				case 8:
					if (((Cfg.Numeric.Numeric)(this)).Default != 0L)
					{
						num = 6;
						continue;
					}
					goto IL_0156;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Numeric.Numeric)(this)).Type))));
					goto IL_00a9;
				case 6:
					num2 += 9;
					goto IL_0156;
				case 14:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Numeric.Numeric)(this)).ValueType));
					goto IL_028d;
				case 11:
					if (((Cfg.Numeric.Numeric)(this)).ValueType != ENumericValueType.Undefined)
					{
						num = 14;
						continue;
					}
					goto IL_028d;
				case 5:
					if (((Cfg.Numeric.Numeric)(this)).Type != ENumericType.Dynamic)
					{
						num = 4;
						continue;
					}
					goto IL_00a9;
				case 12:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					if (((Cfg.Numeric.Numeric)(this)).Max != 0L)
					{
						num = 2;
						continue;
					}
					goto IL_0088;
				case 7:
					{
						num2 += 9;
						goto IL_0257;
					}
					IL_0257:
					num = 1;
					continue;
					IL_01d9:
					num = 8;
					continue;
					IL_0088:
					num = 11;
					continue;
					IL_028d:
					num = 12;
					continue;
					IL_00a9:
					num = 13;
					continue;
					IL_0156:
					num = 10;
					continue;
					IL_01c3:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(Numeric other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_668_default;
			__obf_state_668_4:
				((Cfg.Numeric.Numeric)(this)).Min = (((Cfg.Numeric.Numeric)(other)).Min);
				goto IL_0052;
			__obf_state_668_6:
				((Cfg.Numeric.Numeric)(this)).Type = (Cfg.Numeric.ENumericType)((int)((Cfg.Numeric.Numeric)(other)).Type);
				goto IL_00dc;
			__obf_state_668_14:
				if (((Cfg.Numeric.Numeric)(other)).Min != 0L)
				{
					goto __obf_state_668_4;
				}
				goto IL_0052;
			__obf_state_668_9:
				if (((Cfg.Numeric.Numeric)(other)).Max != 0L)
				{
					goto __obf_state_668_12;
				}
				goto IL_021b;
			__obf_state_668_12:
				((Cfg.Numeric.Numeric)(this)).Max = (((Cfg.Numeric.Numeric)(other)).Max);
				goto IL_021b;
			__obf_state_668_3:
				if (((Cfg.Numeric.Numeric)(other)).ValueType != ENumericValueType.Undefined)
				{
					goto __obf_state_668_8;
				}
				goto IL_0062;
			__obf_state_668_2:
				if (((Cfg.Numeric.Numeric)(other)).Owner != ENumericOwner.EmptyPlaceholder)
				{
					goto __obf_state_668_0;
				}
				goto IL_019b;
			__obf_state_668_8:
				((Cfg.Numeric.Numeric)(this)).ValueType = (Cfg.Numeric.ENumericValueType)((int)((Cfg.Numeric.Numeric)(other)).ValueType);
				goto IL_0062;
			__obf_state_668_13:
				((Cfg.Numeric.Numeric)(this)).Id = (Cfg.Numeric.ENumericId)((int)((Cfg.Numeric.Numeric)(other)).Id);
				goto IL_01dc;
			__obf_state_668_default:
				if (((Cfg.Numeric.Numeric)(other)).Id != ENumericId.None)
				{
					goto __obf_state_668_13;
				}
				goto IL_01dc;
			__obf_state_668_10:
				if (((Cfg.Numeric.Numeric)(other)).Default != 0L)
				{
					goto __obf_state_668_5;
				}
				goto IL_00a9;
			__obf_state_668_11:
				if (((Cfg.Numeric.Numeric)(other)).Type != ENumericType.Dynamic)
				{
					goto __obf_state_668_6;
				}
				goto IL_00dc;
			__obf_state_668_0:
				((Cfg.Numeric.Numeric)(this)).Owner = (Cfg.Numeric.ENumericOwner)((int)((Cfg.Numeric.Numeric)(other)).Owner);
				goto IL_019b;
			__obf_state_668_5:
				((Cfg.Numeric.Numeric)(this)).Default = (((Cfg.Numeric.Numeric)(other)).Default);
				goto IL_00a9;
			__obf_state_668_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_021b:
				goto __obf_state_668_3;
			IL_00a9:
				goto __obf_state_668_14;
			IL_0052:
				goto __obf_state_668_9;
			IL_01dc:
				goto __obf_state_668_11;
			IL_019b:
				goto __obf_state_668_10;
			IL_00dc:
				goto __obf_state_668_2;
			IL_0062:
				goto __obf_state_668_7;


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
					case 14:
						num = ((num2 == (uint)57) ? 9 : 10);
						continue;
					default:
						num = ((num2 <= (uint)32) ? 4 : 13);
						continue;
					case 9:
						((Cfg.Numeric.Numeric)(this)).Max = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadSFixed64());
						break;
					case 10:
						if (num2 != (uint)72)
						{
							goto IL_00d7;
						}
						num = 16;
						continue;
					case 2:
						num = ((num2 == (uint)(24)) ? 3 : 1);
						continue;
					case 1:
						if (num2 == (uint)32)
						{
							num = 15;
							continue;
						}
						goto IL_00d7;
					case 3:
						((Cfg.Numeric.Numeric)(this)).Type = (Cfg.Numeric.ENumericType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						((Cfg.Numeric.Numeric)(this)).Default = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadSFixed64());
						break;
					case 11:
						((Cfg.Numeric.Numeric)(this)).Min = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadSFixed64());
						break;
					case 15:
						((Cfg.Numeric.Numeric)(this)).Owner = (Cfg.Numeric.ENumericOwner)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 6:
						if (num2 != (uint)(49))
						{
							goto IL_00d7;
						}
						num = 11;
						continue;
					case 17:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 != (uint)8) ? 2 : 7);
						continue;
					case 16:
						((Cfg.Numeric.Numeric)(this)).ValueType = (Cfg.Numeric.ENumericValueType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 13:
						num = ((num2 <= (uint)ExprUtility.Multiply((1701099547), (-457783901))) ? 8 : 14);
						continue;
					case 7:
						((Cfg.Numeric.Numeric)(this)).Id = (Cfg.Numeric.ENumericId)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 12;
							continue;
						}
						return;
					case 8:
						{
							num = ((num2 != (uint)(41)) ? 6 : 0);
							continue;
						}
						IL_00d7:
						num = 17;
						continue;
					}
					break;
				}
			}
		}
	}
}
