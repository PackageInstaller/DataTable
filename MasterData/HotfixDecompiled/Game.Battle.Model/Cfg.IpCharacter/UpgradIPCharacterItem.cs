namespace Cfg.IpCharacter
{
	public sealed class UpgradIPCharacterItem : IMessage<UpgradIPCharacterItem>, IMessage, IEquatable<UpgradIPCharacterItem>, IDeepCloneable<UpgradIPCharacterItem>, IBufferMessage
	{
		private static readonly MessageParser<UpgradIPCharacterItem> _parser = new MessageParser<UpgradIPCharacterItem>(() => new UpgradIPCharacterItem());

		private UnknownFieldSet _unknownFields;

		public const int ItemIDFieldNumber = 1;

		private int itemID_;

		public const int ItemNumFieldNumber = 2;

		private int itemNum_;

		[DebuggerNonUserCode]
		public static MessageParser<UpgradIPCharacterItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[ExprUtility.Xor((597055633), (597055631))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => UpgradIPCharacterItem.Descriptor;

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
		public int ItemNum
		{
			get
			{
				return itemNum_;
			}
			set
			{
				itemNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public UpgradIPCharacterItem()
		{
		}

		[DebuggerNonUserCode]
		public UpgradIPCharacterItem(UpgradIPCharacterItem other)
			: this()
		{
			itemID_ = other.itemID_;
			itemNum_ = other.itemNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public UpgradIPCharacterItem Clone()
		{
			return new UpgradIPCharacterItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((UpgradIPCharacterItem)(this)).Equals((UpgradIPCharacterItem)(other as UpgradIPCharacterItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(UpgradIPCharacterItem other)
		{
			int num = ((other == null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other != this) ? 3 : 0);
					break;
				case 3:
					num = ((((UpgradIPCharacterItem)(this)).ItemID != ((UpgradIPCharacterItem)(other)).ItemID) ? 5 : 1);
					break;
				case 0:
					return (byte)(1) != 0;
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((UpgradIPCharacterItem)(this)).ItemNum == ((UpgradIPCharacterItem)(other)).ItemNum) ? 7 : 6);
					break;
				case 7:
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
				case 4:
					if (((UpgradIPCharacterItem)(this)).ItemNum != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0038;
				default:
					num2 = 1;
					if (((UpgradIPCharacterItem)(this)).ItemID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_007b;
				case 5:
					num2 ^= ((UpgradIPCharacterItem)(this)).ItemID.GetHashCode();
					goto IL_007b;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					num2 ^= ((UpgradIPCharacterItem)(this)).ItemNum.GetHashCode();
					goto IL_0038;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0038:
					num = 0;
					continue;
					IL_007b:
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
						goto __obf_state_860_default;
			__obf_state_860_default:
				if (((UpgradIPCharacterItem)(this)).ItemID != 0)
				{
					goto __obf_state_860_0;
				}
				goto IL_003d;
			__obf_state_860_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((UpgradIPCharacterItem)(this)).ItemID));
				goto IL_003d;
			__obf_state_860_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_860_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((UpgradIPCharacterItem)(this)).ItemNum));
				goto IL_0035;
			__obf_state_860_1:
				if (((UpgradIPCharacterItem)(this)).ItemNum != 0)
				{
					goto __obf_state_860_4;
				}
				goto IL_0035;
			__obf_state_860_2:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_860_5;
					}
					return;
				}
			IL_003d:
				goto __obf_state_860_1;
			IL_0035:
				goto __obf_state_860_2;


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
				case 0:
					if (((UpgradIPCharacterItem)(this)).ItemNum != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00d3;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((UpgradIPCharacterItem)(this)).ItemNum));
					goto IL_00d3;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((UpgradIPCharacterItem)(this)).ItemID))));
					goto IL_00c8;
				case 4:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = 0;
						if (((UpgradIPCharacterItem)(this)).ItemID != 0)
						{
							num = 2;
							continue;
						}
						goto IL_00c8;
					}
					IL_00d3:
					num = 4;
					continue;
					IL_00c8:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(UpgradIPCharacterItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_861_default;
			__obf_state_861_3:
				((UpgradIPCharacterItem)(this)).ItemNum = (((UpgradIPCharacterItem)(other)).ItemNum);
				goto IL_0049;
			__obf_state_861_default:
				if (((UpgradIPCharacterItem)(other)).ItemID != 0)
				{
					goto __obf_state_861_0;
				}
				goto IL_0041;
			__obf_state_861_0:
				((UpgradIPCharacterItem)(this)).ItemID = (((UpgradIPCharacterItem)(other)).ItemID);
				goto IL_0041;
			__obf_state_861_1:
				if (((UpgradIPCharacterItem)(other)).ItemNum != 0)
				{
					goto __obf_state_861_3;
				}
				goto IL_0049;
			__obf_state_861_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0049:
				goto __obf_state_861_2;
			IL_0041:
				goto __obf_state_861_1;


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
					case 0:
						num = ((num2 == (uint)16) ? 2 : 5);
						continue;
					case 2:
						((UpgradIPCharacterItem)(this)).ItemNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((UpgradIPCharacterItem)(this)).ItemID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 0);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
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
