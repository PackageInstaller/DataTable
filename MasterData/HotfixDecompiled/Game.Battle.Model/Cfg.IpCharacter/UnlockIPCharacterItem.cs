namespace Cfg.IpCharacter
{
	public sealed class UnlockIPCharacterItem : IMessage<UnlockIPCharacterItem>, IMessage, IEquatable<UnlockIPCharacterItem>, IDeepCloneable<UnlockIPCharacterItem>, IBufferMessage
	{
		private static readonly MessageParser<UnlockIPCharacterItem> _parser = new MessageParser<UnlockIPCharacterItem>(() => new UnlockIPCharacterItem());

		private UnknownFieldSet _unknownFields;

		public const int ItemIDFieldNumber = 1;

		private int itemID_;

		public const int ItemNumsFieldNumber = 2;

		private int itemNums_;

		[DebuggerNonUserCode]
		public static MessageParser<UnlockIPCharacterItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[23];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => UnlockIPCharacterItem.Descriptor;

		[DebuggerNonUserCode]
		public int ItemID
		{
			get
			{
				return itemID_;
			}
			set
			{
				itemID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ItemNums
		{
			get
			{
				return itemNums_;
			}
			set
			{
				itemNums_ = value;
			}
		}

		[DebuggerNonUserCode]
		public UnlockIPCharacterItem()
		{
		}

		[DebuggerNonUserCode]
		public UnlockIPCharacterItem(UnlockIPCharacterItem other)
			: this()
		{
			itemID_ = other.itemID_;
			itemNums_ = other.itemNums_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public UnlockIPCharacterItem Clone()
		{
			return new UnlockIPCharacterItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((UnlockIPCharacterItem)(this)).Equals((UnlockIPCharacterItem)(other as UnlockIPCharacterItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(UnlockIPCharacterItem other)
		{
			int num = ((other != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((other == this) ? 5 : 7);
					break;
				case 4:
					num = ((((UnlockIPCharacterItem)(this)).ItemNums != ((UnlockIPCharacterItem)(other)).ItemNums) ? 6 : 3);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 7:
					num = ((((UnlockIPCharacterItem)(this)).ItemID == ((UnlockIPCharacterItem)(other)).ItemID) ? 4 : 0);
					break;
				case 3:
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
				case 3:
					num2 = ExprUtility.Xor((num2), (((UnlockIPCharacterItem)(this)).ItemNums.GetHashCode()));
					goto IL_0095;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 4:
					num2 ^= ((UnlockIPCharacterItem)(this)).ItemID.GetHashCode();
					goto IL_00d5;
				default:
					num2 = 1;
					if (((UnlockIPCharacterItem)(this)).ItemID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00d5;
				case 5:
					{
						if (((UnlockIPCharacterItem)(this)).ItemNums != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0095;
					}
					IL_0095:
					num = 2;
					continue;
					IL_00d5:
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
						goto __obf_state_848_default;
			__obf_state_848_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((UnlockIPCharacterItem)(this)).ItemID));
				goto IL_00e0;
			__obf_state_848_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_848_1:
				if (_unknownFields != null)
				{
					goto __obf_state_848_0;
				}
				return;
			__obf_state_848_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((UnlockIPCharacterItem)(this)).ItemNums));
				goto IL_00eb;
			__obf_state_848_default:
				if (((UnlockIPCharacterItem)(this)).ItemID != 0)
				{
					goto __obf_state_848_2;
				}
				goto IL_00e0;
			__obf_state_848_4:
				{
					if (((UnlockIPCharacterItem)(this)).ItemNums != 0)
					{
						goto __obf_state_848_3;
					}
					goto IL_00eb;
				}
			IL_00eb:
				goto __obf_state_848_1;
			IL_00e0:
				goto __obf_state_848_4;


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
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((UnlockIPCharacterItem)(this)).ItemID))));
					goto IL_0061;
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((UnlockIPCharacterItem)(this)).ItemNums))));
					goto IL_010d;
				default:
					num2 = 0;
					if (((UnlockIPCharacterItem)(this)).ItemID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0061;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					{
						if (((UnlockIPCharacterItem)(this)).ItemNums != 0)
						{
							num = 3;
							continue;
						}
						goto IL_010d;
					}
					IL_0061:
					num = 1;
					continue;
					IL_010d:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(UnlockIPCharacterItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_849_default;
			__obf_state_849_3:
				((UnlockIPCharacterItem)(this)).ItemNums = (((UnlockIPCharacterItem)(other)).ItemNums);
				goto IL_0071;
			__obf_state_849_4:
				((UnlockIPCharacterItem)(this)).ItemID = (((UnlockIPCharacterItem)(other)).ItemID);
				goto IL_007a;
			__obf_state_849_1:
				if (((UnlockIPCharacterItem)(other)).ItemNums != 0)
				{
					goto __obf_state_849_3;
				}
				goto IL_0071;
			__obf_state_849_default:
				if (((UnlockIPCharacterItem)(other)).ItemID != 0)
				{
					goto __obf_state_849_4;
				}
				goto IL_007a;
			__obf_state_849_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0071:
				goto __obf_state_849_0;
			IL_007a:
				goto __obf_state_849_1;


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
					case 3:
						((UnlockIPCharacterItem)(this)).ItemNums = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 1:
						((UnlockIPCharacterItem)(this)).ItemID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 4 : 1);
						continue;
					case 4:
						num = ((num2 != (uint)16) ? 2 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
