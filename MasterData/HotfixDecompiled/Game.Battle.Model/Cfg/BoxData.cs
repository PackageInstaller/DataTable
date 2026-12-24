namespace Cfg
{
	public sealed class BoxData : IMessage<BoxData>, IMessage, IEquatable<BoxData>, IDeepCloneable<BoxData>, IBufferMessage
	{
		private static readonly MessageParser<BoxData> _parser = new MessageParser<BoxData>(() => new BoxData());

		private UnknownFieldSet _unknownFields;

		public const int SizeFieldNumber = 1;

		private Vector2int size_;

		public const int DataFieldNumber = 2;

		private static readonly FieldCodec<BoxRow> _repeated_data_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<BoxRow>)(BoxRow.Parser));

		private readonly RepeatedField<BoxRow> data_;

		public const int LockTypeFieldNumber = 3;

		private CellUnlockType lockType_;

		public const int UnlockFormulaAFieldNumber = 4;

		private int unlockFormulaA_;

		public const int UnlockFormulaBFieldNumber = 5;

		private int unlockFormulaB_;

		public const int UnlockFormulaCFieldNumber = 6;

		private int unlockFormulaC_;

		[DebuggerNonUserCode]
		public static MessageParser<BoxData> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CellBoxReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => BoxData.Descriptor;

		[DebuggerNonUserCode]
		public Vector2int Size
		{
			get
			{
				return size_;
			}
			set
			{
				size_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<BoxRow> Data => data_;

		[DebuggerNonUserCode]
		public CellUnlockType LockType
		{
			get
			{
				return lockType_;
			}
			set
			{
				lockType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UnlockFormulaA
		{
			get
			{
				return unlockFormulaA_;
			}
			set
			{
				unlockFormulaA_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UnlockFormulaB
		{
			get
			{
				return unlockFormulaB_;
			}
			set
			{
				unlockFormulaB_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UnlockFormulaC
		{
			get
			{
				return unlockFormulaC_;
			}
			set
			{
				unlockFormulaC_ = value;
			}
		}

		[DebuggerNonUserCode]
		public BoxData()
		{
			data_ = new RepeatedField<BoxRow>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public BoxData(BoxData other)
		{
			int num = 1;
			BoxData boxData3 = default;
			BoxData boxData = default;
			object obj = default;
			while (true)
			{
				BoxData boxData2;
				object obj2;
				switch (num)
				{
				case 0:
					boxData2 = boxData3;
					obj2 = null;
					goto IL_0060;
				default:
					this..ctor();
					if (other.size_ == null)
					{
						boxData3 = this;
						num = 0;
					}
					else
					{
						boxData3 = this;
						num = 2;
					}
					break;
				case 2:
					boxData2 = boxData3;
					obj2 = ((Vector2int)(other.size_)).Clone();
					goto IL_0060;
				case 3:
					{
						boxData.size_ = (Vector2int)obj;
						data_ = ((RepeatedField<BoxRow>)(other.data_)).Clone();
						lockType_ = other.lockType_;
						unlockFormulaA_ = other.unlockFormulaA_;
						unlockFormulaB_ = other.unlockFormulaB_;
						unlockFormulaC_ = other.unlockFormulaC_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					boxData = boxData2;
					num = 3;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public BoxData Clone()
		{
			return new BoxData(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((BoxData)(this)).Equals((BoxData)(other as BoxData));
		}

		[DebuggerNonUserCode]
		public bool Equals(BoxData other)
		{
			int num = ((other == null) ? 6 : 13);
			while (true)
			{
				switch (num)
				{
				case 12:
					num = ((((BoxData)(this)).LockType == ((BoxData)(other)).LockType) ? 14 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					num = ((((BoxData)(this)).UnlockFormulaA != ((BoxData)(other)).UnlockFormulaA) ? 5 : 0);
					break;
				case 13:
					num = ((other == this) ? 7 : 11);
					break;
				case 5:
					return (byte)(0) != 0;
				case 10:
					num = (((RepeatedField<BoxRow>)(data_)).Equals((RepeatedField<BoxRow>)(other.data_)) ? 12 : 15);
					break;
				case 3:
					num = ((((BoxData)(this)).UnlockFormulaC != ((BoxData)(other)).UnlockFormulaC) ? 2 : 8);
					break;
				case 0:
					num = ((((BoxData)(this)).UnlockFormulaB == ((BoxData)(other)).UnlockFormulaB) ? 3 : 4);
					break;
				case 11:
					num = (object.Equals(((BoxData)(this)).Size, ((BoxData)(other)).Size) ? 10 : 9);
					break;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 7:
					return (byte)(1) != 0;
				case 8:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 11;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					num2 ^= data_.GetHashCode();
					if (((BoxData)(this)).LockType != CellUnlockType.Formula)
					{
						num = 6;
						continue;
					}
					goto IL_005e;
				case 1:
					num2 = ExprUtility.Xor((num2), (((BoxData)(this)).UnlockFormulaB.GetHashCode()));
					goto IL_00ff;
				case 4:
					if (((BoxData)(this)).UnlockFormulaA != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00d0;
				case 8:
					if (((BoxData)(this)).UnlockFormulaC != 0)
					{
						num = 5;
						continue;
					}
					goto IL_004e;
				default:
					num2 = 1;
					if (size_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0120;
				case 2:
					num2 ^= ((BoxData)(this)).Size.GetHashCode();
					goto IL_0120;
				case 5:
					num2 = ExprUtility.Xor((num2), (((BoxData)(this)).UnlockFormulaC.GetHashCode()));
					goto IL_004e;
				case 9:
					if (((BoxData)(this)).UnlockFormulaB != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00ff;
				case 6:
					num2 ^= ((BoxData)(this)).LockType.GetHashCode();
					goto IL_005e;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					{
						num2 = ExprUtility.Xor((num2), (((BoxData)(this)).UnlockFormulaA.GetHashCode()));
						goto IL_00d0;
					}
					IL_00ff:
					num = 8;
					continue;
					IL_0120:
					num = 3;
					continue;
					IL_004e:
					num = 10;
					continue;
					IL_005e:
					num = 4;
					continue;
					IL_00d0:
					num = 9;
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
						goto __obf_state_4_default;
			__obf_state_4_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((BoxData)(this)).LockType));
				goto IL_00c3;
			__obf_state_4_1:
				if (((BoxData)(this)).UnlockFormulaB != 0)
				{
					goto __obf_state_4_4;
				}
				goto IL_0123;
			__obf_state_4_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_4_default:
				if (size_ != null)
				{
					goto __obf_state_4_5;
				}
				goto IL_017e;
			__obf_state_4_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BoxData)(this)).UnlockFormulaC));
				goto IL_006f;
			__obf_state_4_0:
				if (((BoxData)(this)).UnlockFormulaC != 0)
				{
					goto __obf_state_4_3;
				}
				goto IL_006f;
			__obf_state_4_9:
				((RepeatedField<BoxRow>)(data_)).WriteTo(ref output, (FieldCodec<BoxRow>)(_repeated_data_codec));
				if (((BoxData)(this)).LockType != CellUnlockType.Formula)
				{
					goto __obf_state_4_6;
				}
				goto IL_00c3;
			__obf_state_4_10:
				if (_unknownFields != null)
				{
					goto __obf_state_4_2;
				}
				return;
			__obf_state_4_11:
				if (((BoxData)(this)).UnlockFormulaA != 0)
				{
					goto __obf_state_4_7;
				}
				goto IL_00b8;
			__obf_state_4_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((BoxData)(this)).Size));
				goto IL_017e;
			__obf_state_4_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BoxData)(this)).UnlockFormulaB));
				goto IL_0123;
			__obf_state_4_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BoxData)(this)).UnlockFormulaA));
					goto IL_00b8;
				}
			IL_00b8:
				goto __obf_state_4_1;
			IL_00c3:
				goto __obf_state_4_11;
			IL_0123:
				goto __obf_state_4_0;
			IL_006f:
				goto __obf_state_4_10;
			IL_017e:
				goto __obf_state_4_9;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 11;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((BoxData)(this)).LockType))))));
					goto IL_026b;
				case 10:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((BoxData)(this)).UnlockFormulaC))));
					goto IL_0260;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((BoxData)(this)).UnlockFormulaA))));
					goto IL_00a1;
				case 3:
					num2 = ExprUtility.Add((num2), (((RepeatedField<BoxRow>)(data_)).CalculateSize((FieldCodec<BoxRow>)(_repeated_data_codec))));
					if (((BoxData)(this)).LockType != CellUnlockType.Formula)
					{
						num = 6;
						continue;
					}
					goto IL_026b;
				case 5:
					if (((BoxData)(this)).UnlockFormulaC != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0260;
				default:
					num2 = 0;
					if (size_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_00f2;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((BoxData)(this)).Size))));
					goto IL_00f2;
				case 0:
					if (((BoxData)(this)).UnlockFormulaB != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0198;
				case 8:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((BoxData)(this)).UnlockFormulaB))));
					goto IL_0198;
				case 9:
					{
						if (((BoxData)(this)).UnlockFormulaA != 0)
						{
							num = 1;
							continue;
						}
						goto IL_00a1;
					}
					IL_0260:
					num = 2;
					continue;
					IL_0198:
					num = 5;
					continue;
					IL_026b:
					num = 9;
					continue;
					IL_00f2:
					num = 3;
					continue;
					IL_00a1:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BoxData other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_5_default;
			__obf_state_5_0:
				((Vector2int)(((BoxData)(this)).Size)).MergeFrom((Vector2int)(((BoxData)(other)).Size));
				goto IL_0069;
			__obf_state_5_7:
				((BoxData)(this)).LockType = (CellUnlockType)((int)((BoxData)(other)).LockType);
				goto IL_015a;
			__obf_state_5_default:
				if (other.size_ != null)
				{
					goto __obf_state_5_10;
				}
				goto IL_0069;
			__obf_state_5_2:
				((BoxData)(this)).Size = (Vector2int)(new Vector2int());
				goto IL_0170;
			__obf_state_5_6:
				((BoxData)(this)).UnlockFormulaB = (((BoxData)(other)).UnlockFormulaB);
				goto IL_0071;
			__obf_state_5_5:
				if (((BoxData)(other)).UnlockFormulaA != 0)
				{
					goto __obf_state_5_4;
				}
				goto IL_01a0;
			__obf_state_5_1:
				((BoxData)(this)).UnlockFormulaC = (((BoxData)(other)).UnlockFormulaC);
				goto IL_0165;
			__obf_state_5_11:
				if (((BoxData)(other)).UnlockFormulaC != 0)
				{
					goto __obf_state_5_1;
				}
				goto IL_0165;
			__obf_state_5_4:
				((BoxData)(this)).UnlockFormulaA = (((BoxData)(other)).UnlockFormulaA);
				goto IL_01a0;
			__obf_state_5_9:
				((RepeatedField<BoxRow>)(data_)).Add((IEnumerable<BoxRow>)(other.data_));
				if (((BoxData)(other)).LockType != CellUnlockType.Formula)
				{
					goto __obf_state_5_7;
				}
				goto IL_015a;
			__obf_state_5_8:
				if (((BoxData)(other)).UnlockFormulaB != 0)
				{
					goto __obf_state_5_6;
				}
				goto IL_0071;
			__obf_state_5_10:
				if (size_ == null)
				{
					goto __obf_state_5_2;
				}
				goto IL_0170;
			__obf_state_5_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0069:
				goto __obf_state_5_9;
			IL_015a:
				goto __obf_state_5_5;
			IL_0165:
				goto __obf_state_5_3;
			IL_01a0:
				goto __obf_state_5_8;
			IL_0071:
				goto __obf_state_5_11;
			IL_0170:
				goto __obf_state_5_0;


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
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 12;
						continue;
					case 13:
						((BoxData)(this)).UnlockFormulaC = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						num = ((num2 == (uint)ExprUtility.Add((878968331), (-878968291))) ? 8 : 15);
						continue;
					case 8:
						((BoxData)(this)).UnlockFormulaB = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if (size_ == null)
						{
							num = 10;
							continue;
						}
						goto IL_020d;
					case 7:
						num = ((num2 != (uint)18) ? 14 : 4);
						continue;
					case 6:
						((BoxData)(this)).LockType = (CellUnlockType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 16:
						num = ((num2 != (uint)32) ? 9 : 3);
						continue;
					case 10:
						((BoxData)(this)).Size = (Vector2int)(new Vector2int());
						goto IL_020d;
					default:
						num = ((num2 > (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 16 : 11);
						continue;
					case 15:
						if (num2 == (uint)ExprUtility.Xor((2107430259), (2107430211)))
						{
							num = 13;
							continue;
						}
						goto IL_015f;
					case 3:
						((BoxData)(this)).UnlockFormulaA = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((BoxData)(this)).Size));
						break;
					case 4:
						((RepeatedField<BoxRow>)(data_)).AddEntriesFrom(ref input, (FieldCodec<BoxRow>)(_repeated_data_codec));
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 11:
						num = ((num2 == (uint)(10)) ? 5 : 7);
						continue;
					case 14:
						{
							if (num2 == (uint)(24))
							{
								num = 6;
								continue;
							}
							goto IL_015f;
						}
						IL_015f:
						num = 2;
						continue;
						IL_020d:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
