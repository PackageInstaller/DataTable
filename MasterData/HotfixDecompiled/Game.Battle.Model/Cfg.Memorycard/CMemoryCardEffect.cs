namespace Cfg.Memorycard
{
	public sealed class CMemoryCardEffect : IMessage<CMemoryCardEffect>, IMessage, IEquatable<CMemoryCardEffect>, IDeepCloneable<CMemoryCardEffect>, IBufferMessage
	{
		private static readonly MessageParser<CMemoryCardEffect> _parser = new MessageParser<CMemoryCardEffect>(() => new CMemoryCardEffect());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int IncreaseStateFieldNumber = 2;

		private StateEffectType increaseState_;

		public const int DecreaseStateFieldNumber = 3;

		private StateEffectType decreaseState_;

		public const int IconFieldNumber = 4;

		private string icon_ = "";

		public const int NameTextIDFieldNumber = 5;

		private int nameTextID_;

		[DebuggerNonUserCode]
		public static MessageParser<CMemoryCardEffect> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMemorycardReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Memorycard.CMemoryCardEffect.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public StateEffectType IncreaseState
		{
			get
			{
				return increaseState_;
			}
			set
			{
				increaseState_ = value;
			}
		}

		[DebuggerNonUserCode]
		public StateEffectType DecreaseState
		{
			get
			{
				return decreaseState_;
			}
			set
			{
				decreaseState_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Icon
		{
			get
			{
				return icon_;
			}
			set
			{
				icon_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int NameTextID
		{
			get
			{
				return nameTextID_;
			}
			set
			{
				nameTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CMemoryCardEffect()
		{
		}

		[DebuggerNonUserCode]
		public CMemoryCardEffect(CMemoryCardEffect other)
			: this()
		{
			iD_ = other.iD_;
			increaseState_ = other.increaseState_;
			decreaseState_ = other.decreaseState_;
			icon_ = other.icon_;
			nameTextID_ = other.nameTextID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CMemoryCardEffect Clone()
		{
			return new CMemoryCardEffect(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Memorycard.CMemoryCardEffect)(this)).Equals((Cfg.Memorycard.CMemoryCardEffect)(other as CMemoryCardEffect));
		}

		[DebuggerNonUserCode]
		public bool Equals(CMemoryCardEffect other)
		{
			int num = ((other == null) ? 13 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 10:
					num = ((((Cfg.Memorycard.CMemoryCardEffect)(this)).Icon != ((Cfg.Memorycard.CMemoryCardEffect)(other)).Icon) ? 11 : 6);
					break;
				case 0:
					num = ((((Cfg.Memorycard.CMemoryCardEffect)(this)).IncreaseState != ((Cfg.Memorycard.CMemoryCardEffect)(other)).IncreaseState) ? 4 : 8);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other == this) ? 7 : 9);
					break;
				case 5:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 7:
					return (byte)(1) != 0;
				case 9:
					num = ((((Cfg.Memorycard.CMemoryCardEffect)(this)).ID != ((Cfg.Memorycard.CMemoryCardEffect)(other)).ID) ? 1 : 0);
					break;
				case 6:
					num = ((((Cfg.Memorycard.CMemoryCardEffect)(this)).NameTextID != ((Cfg.Memorycard.CMemoryCardEffect)(other)).NameTextID) ? 5 : 12);
					break;
				case 8:
					num = ((((Cfg.Memorycard.CMemoryCardEffect)(this)).DecreaseState != ((Cfg.Memorycard.CMemoryCardEffect)(other)).DecreaseState) ? 2 : 10);
					break;
				case 2:
					return (byte)(0) != 0;
				case 12:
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
				case 8:
					num2 ^= ((Cfg.Memorycard.CMemoryCardEffect)(this)).Icon.GetHashCode();
					goto IL_0116;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 11:
					num2 ^= ((Cfg.Memorycard.CMemoryCardEffect)(this)).IncreaseState.GetHashCode();
					goto IL_0121;
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					if (((Cfg.Memorycard.CMemoryCardEffect)(this)).NameTextID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00d6;
				case 10:
					if (((Cfg.Memorycard.CMemoryCardEffect)(this)).DecreaseState != StateEffectType.None)
					{
						num = 2;
						continue;
					}
					goto IL_0140;
				case 6:
					num2 ^= ((Cfg.Memorycard.CMemoryCardEffect)(this)).NameTextID.GetHashCode();
					goto IL_00d6;
				case 7:
					if (((Cfg.Memorycard.CMemoryCardEffect)(this)).IncreaseState != StateEffectType.None)
					{
						num = 11;
						continue;
					}
					goto IL_0121;
				case 3:
					if (((Cfg.Memorycard.CMemoryCardEffect)(this)).Icon.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0116;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Memorycard.CMemoryCardEffect)(this)).DecreaseState.GetHashCode()));
					goto IL_0140;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Memorycard.CMemoryCardEffect)(this)).ID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00e1;
				case 9:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Memorycard.CMemoryCardEffect)(this)).ID.GetHashCode()));
						goto IL_00e1;
					}
					IL_0116:
					num = 1;
					continue;
					IL_00e1:
					num = 7;
					continue;
					IL_0121:
					num = 10;
					continue;
					IL_0140:
					num = 3;
					continue;
					IL_00d6:
					num = 4;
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
						goto __obf_state_706_default;
			__obf_state_706_11:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_706_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Memorycard.CMemoryCardEffect)(this)).DecreaseState));
				goto IL_011d;
			__obf_state_706_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Memorycard.CMemoryCardEffect)(this)).ID));
				goto IL_0163;
			__obf_state_706_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Memorycard.CMemoryCardEffect)(this)).Icon));
				goto IL_013e;
			__obf_state_706_5:
				if (((Cfg.Memorycard.CMemoryCardEffect)(this)).NameTextID != 0)
				{
					goto __obf_state_706_9;
				}
				goto IL_0128;
			__obf_state_706_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Memorycard.CMemoryCardEffect)(this)).IncreaseState));
				goto IL_0149;
			__obf_state_706_6:
				if (((Cfg.Memorycard.CMemoryCardEffect)(this)).DecreaseState != StateEffectType.None)
				{
					goto __obf_state_706_10;
				}
				goto IL_011d;
			__obf_state_706_1:
				if (((Cfg.Memorycard.CMemoryCardEffect)(this)).Icon.Length != 0)
				{
					goto __obf_state_706_8;
				}
				goto IL_013e;
			__obf_state_706_7:
				if (((Cfg.Memorycard.CMemoryCardEffect)(this)).IncreaseState != StateEffectType.None)
				{
					goto __obf_state_706_0;
				}
				goto IL_0149;
			__obf_state_706_2:
				if (_unknownFields != null)
				{
					goto __obf_state_706_11;
				}
				return;
			__obf_state_706_default:
				if (((Cfg.Memorycard.CMemoryCardEffect)(this)).ID != 0)
				{
					goto __obf_state_706_3;
				}
				goto IL_0163;
			__obf_state_706_9:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Memorycard.CMemoryCardEffect)(this)).NameTextID));
					goto IL_0128;
				}
			IL_013e:
				goto __obf_state_706_5;
			IL_0163:
				goto __obf_state_706_7;
			IL_011d:
				goto __obf_state_706_1;
			IL_0149:
				goto __obf_state_706_6;
			IL_0128:
				goto __obf_state_706_2;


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
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Memorycard.CMemoryCardEffect)(this)).ID))));
					goto IL_0160;
				case 7:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 11:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 10:
					if (((Cfg.Memorycard.CMemoryCardEffect)(this)).Icon.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01d2;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Memorycard.CMemoryCardEffect)(this)).Icon))));
					goto IL_01d2;
				case 8:
					if (((Cfg.Memorycard.CMemoryCardEffect)(this)).NameTextID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00d4;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Memorycard.CMemoryCardEffect)(this)).NameTextID))));
					goto IL_00d4;
				case 9:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Memorycard.CMemoryCardEffect)(this)).DecreaseState))));
					goto IL_00af;
				case 6:
					if (((Cfg.Memorycard.CMemoryCardEffect)(this)).DecreaseState != StateEffectType.None)
					{
						num = 9;
						continue;
					}
					goto IL_00af;
				case 1:
					if (((Cfg.Memorycard.CMemoryCardEffect)(this)).IncreaseState != StateEffectType.None)
					{
						num = 0;
						continue;
					}
					goto IL_0111;
				default:
					num2 = 0;
					if (((Cfg.Memorycard.CMemoryCardEffect)(this)).ID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0160;
				case 0:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Memorycard.CMemoryCardEffect)(this)).IncreaseState))));
						goto IL_0111;
					}
					IL_01d2:
					num = 8;
					continue;
					IL_0111:
					num = 6;
					continue;
					IL_00af:
					num = 10;
					continue;
					IL_0160:
					num = 1;
					continue;
					IL_00d4:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CMemoryCardEffect other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_707_default;
			__obf_state_707_2:
				if (((Cfg.Memorycard.CMemoryCardEffect)(other)).NameTextID != 0)
				{
					goto __obf_state_707_7;
				}
				goto IL_00a4;
			__obf_state_707_6:
				if (((Cfg.Memorycard.CMemoryCardEffect)(other)).IncreaseState != StateEffectType.None)
				{
					goto __obf_state_707_4;
				}
				goto IL_00db;
			__obf_state_707_1:
				((Cfg.Memorycard.CMemoryCardEffect)(this)).Icon = (string)(((Cfg.Memorycard.CMemoryCardEffect)(other)).Icon);
				goto IL_016d;
			__obf_state_707_9:
				if (((Cfg.Memorycard.CMemoryCardEffect)(other)).Icon.Length != 0)
				{
					goto __obf_state_707_1;
				}
				goto IL_016d;
			__obf_state_707_default:
				if (((Cfg.Memorycard.CMemoryCardEffect)(other)).ID != 0)
				{
					goto __obf_state_707_0;
				}
				goto IL_0157;
			__obf_state_707_7:
				((Cfg.Memorycard.CMemoryCardEffect)(this)).NameTextID = (((Cfg.Memorycard.CMemoryCardEffect)(other)).NameTextID);
				goto IL_00a4;
			__obf_state_707_3:
				if (((Cfg.Memorycard.CMemoryCardEffect)(other)).DecreaseState != StateEffectType.None)
				{
					goto __obf_state_707_5;
				}
				goto IL_0099;
			__obf_state_707_5:
				((Cfg.Memorycard.CMemoryCardEffect)(this)).DecreaseState = (Cfg.Memorycard.StateEffectType)((int)((Cfg.Memorycard.CMemoryCardEffect)(other)).DecreaseState);
				goto IL_0099;
			__obf_state_707_4:
				((Cfg.Memorycard.CMemoryCardEffect)(this)).IncreaseState = (Cfg.Memorycard.StateEffectType)((int)((Cfg.Memorycard.CMemoryCardEffect)(other)).IncreaseState);
				goto IL_00db;
			__obf_state_707_0:
				((Cfg.Memorycard.CMemoryCardEffect)(this)).ID = (((Cfg.Memorycard.CMemoryCardEffect)(other)).ID);
				goto IL_0157;
			__obf_state_707_10:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00a4:
				goto __obf_state_707_10;
			IL_0099:
				goto __obf_state_707_9;
			IL_00db:
				goto __obf_state_707_3;
			IL_0157:
				goto __obf_state_707_6;
			IL_016d:
				goto __obf_state_707_2;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (num2 != (uint)(40))
						{
							goto IL_0142;
						}
						num = 5;
						continue;
					case 8:
						((Cfg.Memorycard.CMemoryCardEffect)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 == (uint)8) ? 8 : 1);
						continue;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 10;
						continue;
					case 7:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 12 : 2);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((Cfg.Memorycard.CMemoryCardEffect)(this)).NameTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((Cfg.Memorycard.CMemoryCardEffect)(this)).IncreaseState = (Cfg.Memorycard.StateEffectType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 9:
						((Cfg.Memorycard.CMemoryCardEffect)(this)).Icon = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 1:
						if (num2 != (uint)16)
						{
							goto IL_0142;
						}
						num = 11;
						continue;
					case 2:
						num = ((num2 == (uint)34) ? 9 : 3);
						continue;
					default:
						num = ((num2 > (uint)16) ? 7 : 4);
						continue;
					case 12:
						{
							((Cfg.Memorycard.CMemoryCardEffect)(this)).DecreaseState = (Cfg.Memorycard.StateEffectType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
							break;
						}
						IL_0142:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
