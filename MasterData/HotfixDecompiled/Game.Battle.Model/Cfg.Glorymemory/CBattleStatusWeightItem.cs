namespace Cfg.Glorymemory
{
	public sealed class CBattleStatusWeightItem : IMessage<CBattleStatusWeightItem>, IMessage, IEquatable<CBattleStatusWeightItem>, IDeepCloneable<CBattleStatusWeightItem>, IBufferMessage
	{
		private static readonly MessageParser<CBattleStatusWeightItem> _parser = new MessageParser<CBattleStatusWeightItem>(() => new CBattleStatusWeightItem());

		private UnknownFieldSet _unknownFields;

		public const int BattleStausIDFieldNumber = 1;

		private int battleStausID_;

		public const int BattleStatusTypeFieldNumber = 2;

		private EBattleStatusType battleStatusType_;

		public const int WeightFieldNumber = 3;

		private int weight_;

		[DebuggerNonUserCode]
		public static MessageParser<CBattleStatusWeightItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgGlorymemoryReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CBattleStatusWeightItem.Descriptor;

		[DebuggerNonUserCode]
		public int BattleStausID
		{
			get
			{
				return battleStausID_;
			}
			set
			{
				battleStausID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EBattleStatusType BattleStatusType
		{
			get
			{
				return battleStatusType_;
			}
			set
			{
				battleStatusType_ = value;
			}
		}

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
		public CBattleStatusWeightItem()
		{
		}

		[DebuggerNonUserCode]
		public CBattleStatusWeightItem(CBattleStatusWeightItem other)
			: this()
		{
			battleStausID_ = other.battleStausID_;
			battleStatusType_ = other.battleStatusType_;
			weight_ = other.weight_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CBattleStatusWeightItem Clone()
		{
			return new CBattleStatusWeightItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CBattleStatusWeightItem)(this)).Equals((CBattleStatusWeightItem)(other as CBattleStatusWeightItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(CBattleStatusWeightItem other)
		{
			int num = ((other == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 9:
					num = ((((CBattleStatusWeightItem)(this)).BattleStatusType != ((CBattleStatusWeightItem)(other)).BattleStatusType) ? 1 : 4);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 8:
					num = ((((CBattleStatusWeightItem)(this)).BattleStausID == ((CBattleStatusWeightItem)(other)).BattleStausID) ? 9 : 6);
					break;
				case 2:
					num = ((other != this) ? 8 : 5);
					break;
				case 4:
					num = ((((CBattleStatusWeightItem)(this)).Weight != ((CBattleStatusWeightItem)(other)).Weight) ? 7 : 3);
					break;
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
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 ^= ((CBattleStatusWeightItem)(this)).BattleStatusType.GetHashCode();
					goto IL_00d8;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					if (((CBattleStatusWeightItem)(this)).Weight != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00cd;
				case 0:
					num2 = ExprUtility.Xor((num2), (((CBattleStatusWeightItem)(this)).BattleStausID.GetHashCode()));
					goto IL_0052;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 6:
					num2 ^= ((CBattleStatusWeightItem)(this)).Weight.GetHashCode();
					goto IL_00cd;
				default:
					num2 = 1;
					if (((CBattleStatusWeightItem)(this)).BattleStausID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0052;
				case 4:
					{
						if (((CBattleStatusWeightItem)(this)).BattleStatusType != EBattleStatusType.GloryNumeric)
						{
							num = 2;
							continue;
						}
						goto IL_00d8;
					}
					IL_00cd:
					num = 5;
					continue;
					IL_0052:
					num = 4;
					continue;
					IL_00d8:
					num = 7;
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
						goto __obf_state_869_default;
			__obf_state_869_default:
				if (((CBattleStatusWeightItem)(this)).BattleStausID != 0)
				{
					goto __obf_state_869_5;
				}
				goto IL_0118;
			__obf_state_869_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_869_3:
				if (_unknownFields != null)
				{
					goto __obf_state_869_2;
				}
				return;
			__obf_state_869_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CBattleStatusWeightItem)(this)).BattleStausID));
				goto IL_0118;
			__obf_state_869_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CBattleStatusWeightItem)(this)).Weight));
				goto IL_0123;
			__obf_state_869_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CBattleStatusWeightItem)(this)).BattleStatusType));
				goto IL_0083;
			__obf_state_869_7:
				if (((CBattleStatusWeightItem)(this)).Weight != 0)
				{
					goto __obf_state_869_4;
				}
				goto IL_0123;
			__obf_state_869_0:
				{
					if (((CBattleStatusWeightItem)(this)).BattleStatusType != EBattleStatusType.GloryNumeric)
					{
						goto __obf_state_869_1;
					}
					goto IL_0083;
				}
			IL_0083:
				goto __obf_state_869_7;
			IL_0123:
				goto __obf_state_869_3;
			IL_0118:
				goto __obf_state_869_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CBattleStatusWeightItem)(this)).Weight))));
					goto IL_0133;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CBattleStatusWeightItem)(this)).BattleStausID));
					goto IL_00c4;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((CBattleStatusWeightItem)(this)).BattleStatusType))))));
					goto IL_0128;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CBattleStatusWeightItem)(this)).BattleStausID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00c4;
				case 0:
					if (((CBattleStatusWeightItem)(this)).BattleStatusType != EBattleStatusType.GloryNumeric)
					{
						num = 6;
						continue;
					}
					goto IL_0128;
				case 4:
					{
						if (((CBattleStatusWeightItem)(this)).Weight != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0133;
					}
					IL_0133:
					num = 1;
					continue;
					IL_0128:
					num = 4;
					continue;
					IL_00c4:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CBattleStatusWeightItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_870_default;
			__obf_state_870_2:
				((CBattleStatusWeightItem)(this)).BattleStausID = (((CBattleStatusWeightItem)(other)).BattleStausID);
				goto IL_0047;
			__obf_state_870_0:
				if (((CBattleStatusWeightItem)(other)).BattleStatusType != EBattleStatusType.GloryNumeric)
				{
					goto __obf_state_870_3;
				}
				goto IL_004f;
			__obf_state_870_3:
				((CBattleStatusWeightItem)(this)).BattleStatusType = (Cfg.Glorymemory.EBattleStatusType)((int)((CBattleStatusWeightItem)(other)).BattleStatusType);
				goto IL_004f;
			__obf_state_870_default:
				if (((CBattleStatusWeightItem)(other)).BattleStausID != 0)
				{
					goto __obf_state_870_2;
				}
				goto IL_0047;
			__obf_state_870_1:
				((CBattleStatusWeightItem)(this)).Weight = (((CBattleStatusWeightItem)(other)).Weight);
				goto IL_00d1;
			__obf_state_870_4:
				if (((CBattleStatusWeightItem)(other)).Weight != 0)
				{
					goto __obf_state_870_1;
				}
				goto IL_00d1;
			__obf_state_870_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004f:
				goto __obf_state_870_4;
			IL_00d1:
				goto __obf_state_870_5;
			IL_0047:
				goto __obf_state_870_0;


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
						num = ((num2 == (uint)16) ? 5 : 6);
						continue;
					default:
						num = ((num2 == (uint)8) ? 7 : 1);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						((CBattleStatusWeightItem)(this)).BattleStausID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((CBattleStatusWeightItem)(this)).Weight = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 != (uint)(24)) ? 0 : 3);
						continue;
					case 5:
						((CBattleStatusWeightItem)(this)).BattleStatusType = (Cfg.Glorymemory.EBattleStatusType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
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
