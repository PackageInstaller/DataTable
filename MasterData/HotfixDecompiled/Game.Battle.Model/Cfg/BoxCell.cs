namespace Cfg
{
	public sealed class BoxCell : IMessage<BoxCell>, IMessage, IEquatable<BoxCell>, IDeepCloneable<BoxCell>, IBufferMessage
	{
		private static readonly MessageParser<BoxCell> _parser = new MessageParser<BoxCell>(() => new BoxCell());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private int type_;

		public const int GroupFieldNumber = 2;

		private int group_;

		public const int BuffStateFieldNumber = 3;

		private int buffState_;

		public const int BHasLockFieldNumber = 4;

		private bool bHasLock_;

		public const int UnlockCostFieldNumber = 5;

		private int unlockCost_;

		[DebuggerNonUserCode]
		public static MessageParser<BoxCell> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CellBoxReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2097817526), (-2097817525))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => BoxCell.Descriptor;

		[DebuggerNonUserCode]
		public int Type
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
		public int Group
		{
			get
			{
				return group_;
			}
			set
			{
				group_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BuffState
		{
			get
			{
				return buffState_;
			}
			set
			{
				buffState_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool BHasLock
		{
			get
			{
				return bHasLock_;
			}
			set
			{
				bHasLock_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UnlockCost
		{
			get
			{
				return unlockCost_;
			}
			set
			{
				unlockCost_ = value;
			}
		}

		[DebuggerNonUserCode]
		public BoxCell()
		{
		}

		[DebuggerNonUserCode]
		public BoxCell(BoxCell other)
			: this()
		{
			type_ = other.type_;
			group_ = other.group_;
			buffState_ = other.buffState_;
			bHasLock_ = other.bHasLock_;
			unlockCost_ = other.unlockCost_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BoxCell Clone()
		{
			return new BoxCell(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((BoxCell)(this)).Equals((BoxCell)(other as BoxCell));
		}

		[DebuggerNonUserCode]
		public bool Equals(BoxCell other)
		{
			int num = ((other == null) ? 12 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((BoxCell)(this)).Group != ((BoxCell)(other)).Group) ? 5 : 2);
					break;
				case 0:
					return (byte)(0) != 0;
				case 2:
					num = ((((BoxCell)(this)).BuffState != ((BoxCell)(other)).BuffState) ? 11 : 9);
					break;
				case 7:
					num = ((((BoxCell)(this)).UnlockCost != ((BoxCell)(other)).UnlockCost) ? 13 : 8);
					break;
				case 4:
					num = ((((BoxCell)(this)).Type != ((BoxCell)(other)).Type) ? 6 : 3);
					break;
				case 9:
					num = ((((BoxCell)(this)).BHasLock == ((BoxCell)(other)).BHasLock) ? 7 : 0);
					break;
				case 10:
					return (byte)(1) != 0;
				case 1:
					num = ((other == this) ? 10 : 4);
					break;
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 8:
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
				case 2:
					num2 ^= ((BoxCell)(this)).Type.GetHashCode();
					goto IL_009a;
				case 10:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((BoxCell)(this)).Type != 0)
					{
						num = 2;
						continue;
					}
					goto IL_009a;
				case 9:
					if (((BoxCell)(this)).UnlockCost != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01c4;
				case 1:
					if (((BoxCell)(this)).Group != 0)
					{
						num = 8;
						continue;
					}
					goto IL_01a3;
				case 6:
					num2 = ExprUtility.Xor((num2), (((BoxCell)(this)).BHasLock.GetHashCode()));
					goto IL_008f;
				case 5:
					num2 = ExprUtility.Xor((num2), (((BoxCell)(this)).BuffState.GetHashCode()));
					goto IL_015c;
				case 7:
					num2 ^= ((BoxCell)(this)).UnlockCost.GetHashCode();
					goto IL_01c4;
				case 11:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 0:
					if (((BoxCell)(this)).BuffState != 0)
					{
						num = 5;
						continue;
					}
					goto IL_015c;
				case 8:
					num2 ^= ((BoxCell)(this)).Group.GetHashCode();
					goto IL_01a3;
				case 4:
					{
						if (((BoxCell)(this)).BHasLock)
						{
							num = 6;
							continue;
						}
						goto IL_008f;
					}
					IL_01c4:
					num = 11;
					continue;
					IL_009a:
					num = 1;
					continue;
					IL_015c:
					num = 4;
					continue;
					IL_008f:
					num = 9;
					continue;
					IL_01a3:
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
						goto __obf_state_2_default;
			__obf_state_2_1:
				if (((BoxCell)(this)).BuffState != 0)
				{
					goto __obf_state_2_5;
				}
				goto IL_007d;
			__obf_state_2_11:
				if (((BoxCell)(this)).Group != 0)
				{
					goto __obf_state_2_7;
				}
				goto IL_01f5;
			__obf_state_2_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BoxCell)(this)).Group));
				goto IL_01f5;
			__obf_state_2_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BoxCell)(this)).Type));
				goto IL_020b;
			__obf_state_2_0:
				if (((BoxCell)(this)).BHasLock)
				{
					goto __obf_state_2_10;
				}
				goto IL_015c;
			__obf_state_2_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BoxCell)(this)).BuffState));
				goto IL_007d;
			__obf_state_2_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_2_6:
				if (((BoxCell)(this)).UnlockCost != 0)
				{
					goto __obf_state_2_2;
				}
				goto IL_0041;
			__obf_state_2_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BoxCell)(this)).UnlockCost));
				goto IL_0041;
			__obf_state_2_8:
				if (_unknownFields != null)
				{
					goto __obf_state_2_9;
				}
				return;
			__obf_state_2_default:
				if (((BoxCell)(this)).Type != 0)
				{
					goto __obf_state_2_4;
				}
				goto IL_020b;
			__obf_state_2_10:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((BoxCell)(this)).BHasLock ? ((byte)1) : ((byte)0))) != 0);
					goto IL_015c;
				}
			IL_007d:
				goto __obf_state_2_0;
			IL_01f5:
				goto __obf_state_2_1;
			IL_0041:
				goto __obf_state_2_8;
			IL_015c:
				goto __obf_state_2_6;
			IL_020b:
				goto __obf_state_2_11;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((BoxCell)(this)).Group));
					goto IL_0208;
				case 8:
					num2 += 2;
					goto IL_00ae;
				case 5:
					if (((BoxCell)(this)).BHasLock)
					{
						num = 8;
						continue;
					}
					goto IL_00ae;
				case 7:
					if (((BoxCell)(this)).UnlockCost != 0)
					{
						num = 10;
						continue;
					}
					goto IL_01f2;
				case 4:
					if (((BoxCell)(this)).BuffState != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01a4;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((BoxCell)(this)).BuffState))));
					goto IL_01a4;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((BoxCell)(this)).Type))));
					goto IL_01fd;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((BoxCell)(this)).UnlockCost));
					goto IL_01f2;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((BoxCell)(this)).Type != 0)
					{
						num = 2;
						continue;
					}
					goto IL_01fd;
				case 11:
					{
						if (((BoxCell)(this)).Group != 0)
						{
							num = 6;
							continue;
						}
						goto IL_0208;
					}
					IL_0208:
					num = 4;
					continue;
					IL_01fd:
					num = 11;
					continue;
					IL_00ae:
					num = 7;
					continue;
					IL_01a4:
					num = 5;
					continue;
					IL_01f2:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BoxCell other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_3_default;
			__obf_state_3_0:
				((BoxCell)(this)).BHasLock = ((((BoxCell)(other)).BHasLock ? ((byte)1) : ((byte)0))) != 0;
				goto IL_005a;
			__obf_state_3_4:
				if (((BoxCell)(other)).Group != 0)
				{
					goto __obf_state_3_6;
				}
				goto IL_0171;
			__obf_state_3_2:
				if (((BoxCell)(other)).UnlockCost != 0)
				{
					goto __obf_state_3_5;
				}
				goto IL_0062;
			__obf_state_3_6:
				((BoxCell)(this)).Group = (((BoxCell)(other)).Group);
				goto IL_0171;
			__obf_state_3_8:
				((BoxCell)(this)).BuffState = (((BoxCell)(other)).BuffState);
				goto IL_009a;
			__obf_state_3_default:
				if (((BoxCell)(other)).Type != 0)
				{
					goto __obf_state_3_3;
				}
				goto IL_017c;
			__obf_state_3_3:
				((BoxCell)(this)).Type = (((BoxCell)(other)).Type);
				goto IL_017c;
			__obf_state_3_9:
				if (((BoxCell)(other)).BHasLock)
				{
					goto __obf_state_3_0;
				}
				goto IL_005a;
			__obf_state_3_10:
				if (((BoxCell)(other)).BuffState != 0)
				{
					goto __obf_state_3_8;
				}
				goto IL_009a;
			__obf_state_3_5:
				((BoxCell)(this)).UnlockCost = (((BoxCell)(other)).UnlockCost);
				goto IL_0062;
			__obf_state_3_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005a:
				goto __obf_state_3_2;
			IL_0171:
				goto __obf_state_3_10;
			IL_017c:
				goto __obf_state_3_4;
			IL_009a:
				goto __obf_state_3_9;
			IL_0062:
				goto __obf_state_3_7;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 5:
						((BoxCell)(this)).UnlockCost = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 12;
						continue;
					case 3:
						num = ((num2 == (uint)32) ? 6 : 9);
						continue;
					case 2:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 3 : 10);
						continue;
					case 1:
						if (num2 != (uint)16)
						{
							goto IL_01ef;
						}
						num = 4;
						continue;
					default:
						num = ((num2 > (uint)16) ? 2 : 0);
						continue;
					case 6:
						((BoxCell)(this)).BHasLock = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 0:
						num = ((num2 == (uint)8) ? 11 : 1);
						continue;
					case 4:
						((BoxCell)(this)).Group = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						if (num2 == (uint)ExprUtility.Add((878968331), (-878968291)))
						{
							num = 5;
							continue;
						}
						goto IL_01ef;
					case 10:
						((BoxCell)(this)).BuffState = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 11:
						{
							((BoxCell)(this)).Type = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_01ef:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
