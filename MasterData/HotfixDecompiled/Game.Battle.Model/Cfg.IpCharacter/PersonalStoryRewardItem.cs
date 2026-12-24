namespace Cfg.IpCharacter
{
	public sealed class PersonalStoryRewardItem : IMessage<PersonalStoryRewardItem>, IMessage, IEquatable<PersonalStoryRewardItem>, IDeepCloneable<PersonalStoryRewardItem>, IBufferMessage
	{
		private static readonly MessageParser<PersonalStoryRewardItem> _parser = new MessageParser<PersonalStoryRewardItem>(() => new PersonalStoryRewardItem());

		private UnknownFieldSet _unknownFields;

		public const int ItemIDFieldNumber = 1;

		private int itemID_;

		public const int ItemNumFieldNumber = 2;

		private int itemNum_;

		[DebuggerNonUserCode]
		public static MessageParser<PersonalStoryRewardItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[21];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PersonalStoryRewardItem.Descriptor;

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
		public PersonalStoryRewardItem()
		{
		}

		[DebuggerNonUserCode]
		public PersonalStoryRewardItem(PersonalStoryRewardItem other)
			: this()
		{
			itemID_ = other.itemID_;
			itemNum_ = other.itemNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PersonalStoryRewardItem Clone()
		{
			return new PersonalStoryRewardItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PersonalStoryRewardItem)(this)).Equals((PersonalStoryRewardItem)(other as PersonalStoryRewardItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(PersonalStoryRewardItem other)
		{
			int num = ((other == null) ? 7 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 6 : 2);
					break;
				case 2:
					return (byte)(1) != 0;
				case 5:
					num = ((((PersonalStoryRewardItem)(this)).ItemNum == ((PersonalStoryRewardItem)(other)).ItemNum) ? 4 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 6:
					num = ((((PersonalStoryRewardItem)(this)).ItemID == ((PersonalStoryRewardItem)(other)).ItemID) ? 5 : 3);
					break;
				case 4:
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
				case 4:
					num2 ^= ((PersonalStoryRewardItem)(this)).ItemID.GetHashCode();
					goto IL_00c8;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((PersonalStoryRewardItem)(this)).ItemID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00c8;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 5:
					if (((PersonalStoryRewardItem)(this)).ItemNum != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00a5;
				case 3:
					{
						num2 ^= ((PersonalStoryRewardItem)(this)).ItemNum.GetHashCode();
						goto IL_00a5;
					}
					IL_00a5:
					num = 1;
					continue;
					IL_00c8:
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
						goto __obf_state_844_default;
			__obf_state_844_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PersonalStoryRewardItem)(this)).ItemID));
				goto IL_007e;
			__obf_state_844_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PersonalStoryRewardItem)(this)).ItemNum));
				goto IL_0076;
			__obf_state_844_4:
				if (_unknownFields != null)
				{
					goto __obf_state_844_0;
				}
				return;
			__obf_state_844_default:
				if (((PersonalStoryRewardItem)(this)).ItemID != 0)
				{
					goto __obf_state_844_1;
				}
				goto IL_007e;
			__obf_state_844_5:
				if (((PersonalStoryRewardItem)(this)).ItemNum != 0)
				{
					goto __obf_state_844_3;
				}
				goto IL_0076;
			__obf_state_844_0:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0076:
				goto __obf_state_844_4;
			IL_007e:
				goto __obf_state_844_5;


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
				case 2:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((PersonalStoryRewardItem)(this)).ItemID))));
					goto IL_0131;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((PersonalStoryRewardItem)(this)).ItemNum))))));
					goto IL_00e2;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					if (((PersonalStoryRewardItem)(this)).ItemNum != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00e2;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((PersonalStoryRewardItem)(this)).ItemID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0131;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00e2:
					num = 3;
					continue;
					IL_0131:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PersonalStoryRewardItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_845_default;
			__obf_state_845_3:
				if (((PersonalStoryRewardItem)(other)).ItemNum != 0)
				{
					goto __obf_state_845_0;
				}
				goto IL_0088;
			__obf_state_845_default:
				if (((PersonalStoryRewardItem)(other)).ItemID != 0)
				{
					goto __obf_state_845_4;
				}
				goto IL_0093;
			__obf_state_845_4:
				((PersonalStoryRewardItem)(this)).ItemID = (((PersonalStoryRewardItem)(other)).ItemID);
				goto IL_0093;
			__obf_state_845_0:
				((PersonalStoryRewardItem)(this)).ItemNum = (((PersonalStoryRewardItem)(other)).ItemNum);
				goto IL_0088;
			__obf_state_845_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0088:
				goto __obf_state_845_1;
			IL_0093:
				goto __obf_state_845_3;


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
					case 4:
						num = ((num2 != (uint)16) ? 1 : 3);
						continue;
					default:
						num = ((num2 == (uint)8) ? 5 : 4);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 5:
						((PersonalStoryRewardItem)(this)).ItemID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((PersonalStoryRewardItem)(this)).ItemNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
