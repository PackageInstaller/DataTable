namespace Cfg.Assist
{
	public sealed class CAssistUpgradItem : IMessage<CAssistUpgradItem>, IMessage, IEquatable<CAssistUpgradItem>, IDeepCloneable<CAssistUpgradItem>, IBufferMessage
	{
		private static readonly MessageParser<CAssistUpgradItem> _parser = new MessageParser<CAssistUpgradItem>(() => new CAssistUpgradItem());

		private UnknownFieldSet _unknownFields;

		public const int ItemIDFieldNumber = 1;

		private int itemID_;

		public const int ItemNumFieldNumber = 2;

		private int itemNum_;

		[DebuggerNonUserCode]
		public static MessageParser<CAssistUpgradItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgAssistReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CAssistUpgradItem.Descriptor;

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
		public CAssistUpgradItem()
		{
		}

		[DebuggerNonUserCode]
		public CAssistUpgradItem(CAssistUpgradItem other)
			: this()
		{
			itemID_ = other.itemID_;
			itemNum_ = other.itemNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CAssistUpgradItem Clone()
		{
			return new CAssistUpgradItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CAssistUpgradItem)(this)).Equals((CAssistUpgradItem)(other as CAssistUpgradItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(CAssistUpgradItem other)
		{
			int num = ((other == null) ? 6 : 7);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((CAssistUpgradItem)(this)).ItemID != ((CAssistUpgradItem)(other)).ItemID) ? 1 : 2);
					break;
				case 7:
					num = ((other == this) ? 0 : 4);
					break;
				case 0:
					return (byte)(1) != 0;
				case 2:
					num = ((((CAssistUpgradItem)(this)).ItemNum == ((CAssistUpgradItem)(other)).ItemNum) ? 3 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 3:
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
				case 0:
					if (((CAssistUpgradItem)(this)).ItemNum != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00c2;
				default:
					num2 = 1;
					if (((CAssistUpgradItem)(this)).ItemID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00d8;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Xor((num2), (((CAssistUpgradItem)(this)).ItemNum.GetHashCode()));
					goto IL_00c2;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					{
						num2 ^= ((CAssistUpgradItem)(this)).ItemID.GetHashCode();
						goto IL_00d8;
					}
					IL_00c2:
					num = 5;
					continue;
					IL_00d8:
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
						goto __obf_state_1434_default;
			__obf_state_1434_5:
				if (((CAssistUpgradItem)(this)).ItemNum != 0)
				{
					goto __obf_state_1434_1;
				}
				goto IL_0038;
			__obf_state_1434_default:
				if (((CAssistUpgradItem)(this)).ItemID != 0)
				{
					goto __obf_state_1434_3;
				}
				goto IL_0040;
			__obf_state_1434_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1434_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CAssistUpgradItem)(this)).ItemID));
				goto IL_0040;
			__obf_state_1434_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1434_4;
				}
				return;
			__obf_state_1434_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CAssistUpgradItem)(this)).ItemNum));
					goto IL_0038;
				}
			IL_0038:
				goto __obf_state_1434_0;
			IL_0040:
				goto __obf_state_1434_5;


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
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					if (((CAssistUpgradItem)(this)).ItemNum != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0067;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CAssistUpgradItem)(this)).ItemNum));
					goto IL_0067;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CAssistUpgradItem)(this)).ItemID));
					goto IL_0029;
				default:
					{
						num2 = 0;
						if (((CAssistUpgradItem)(this)).ItemID != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0029;
					}
					IL_0029:
					num = 1;
					continue;
					IL_0067:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CAssistUpgradItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1435_default;
			__obf_state_1435_2:
				((CAssistUpgradItem)(this)).ItemNum = (((CAssistUpgradItem)(other)).ItemNum);
				goto IL_0081;
			__obf_state_1435_3:
				((CAssistUpgradItem)(this)).ItemID = (((CAssistUpgradItem)(other)).ItemID);
				goto IL_005d;
			__obf_state_1435_4:
				if (((CAssistUpgradItem)(other)).ItemNum != 0)
				{
					goto __obf_state_1435_2;
				}
				goto IL_0081;
			__obf_state_1435_default:
				if (((CAssistUpgradItem)(other)).ItemID != 0)
				{
					goto __obf_state_1435_3;
				}
				goto IL_005d;
			__obf_state_1435_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0081:
				goto __obf_state_1435_0;
			IL_005d:
				goto __obf_state_1435_4;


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
					case 5:
						num = ((num2 == (uint)16) ? 3 : 0);
						continue;
					default:
						num = ((num2 != (uint)8) ? 5 : 4);
						continue;
					case 4:
						((CAssistUpgradItem)(this)).ItemID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((CAssistUpgradItem)(this)).ItemNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
