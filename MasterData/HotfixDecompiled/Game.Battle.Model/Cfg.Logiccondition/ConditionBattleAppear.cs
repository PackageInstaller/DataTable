namespace Cfg.Logiccondition
{
	public sealed class ConditionBattleAppear : IMessage<ConditionBattleAppear>, IMessage, IEquatable<ConditionBattleAppear>, IDeepCloneable<ConditionBattleAppear>, IBufferMessage
	{
		private static readonly MessageParser<ConditionBattleAppear> _parser = new MessageParser<ConditionBattleAppear>(() => new ConditionBattleAppear());

		private UnknownFieldSet _unknownFields;

		public const int DungeonIdFieldNumber = 1;

		private int dungeonId_;

		public const int IpIDFieldNumber = 2;

		private global::Cfg.IpCharacter.IPCharacterEnum ipID_;

		public const int CompareFieldNumber = 3;

		private int compare_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionBattleAppear> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionBattleAppear.Descriptor;

		[DebuggerNonUserCode]
		public int DungeonId
		{
			get
			{
				return dungeonId_;
			}
			set
			{
				dungeonId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpID
		{
			get
			{
				return ipID_;
			}
			set
			{
				ipID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Compare
		{
			get
			{
				return compare_;
			}
			set
			{
				compare_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ConditionBattleAppear()
		{
		}

		[DebuggerNonUserCode]
		public ConditionBattleAppear(ConditionBattleAppear other)
			: this()
		{
			dungeonId_ = other.dungeonId_;
			ipID_ = other.ipID_;
			compare_ = other.compare_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionBattleAppear Clone()
		{
			return new ConditionBattleAppear(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionBattleAppear)(this)).Equals((Cfg.Logiccondition.ConditionBattleAppear)(other as ConditionBattleAppear));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionBattleAppear other)
		{
			int num = ((other != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(1) != 0;
				case 7:
					num = ((((Cfg.Logiccondition.ConditionBattleAppear)(this)).DungeonId != ((Cfg.Logiccondition.ConditionBattleAppear)(other)).DungeonId) ? 5 : 1);
					break;
				case 8:
					num = ((((Cfg.Logiccondition.ConditionBattleAppear)(this)).Compare == ((Cfg.Logiccondition.ConditionBattleAppear)(other)).Compare) ? 9 : 4);
					break;
				case 1:
					num = ((((Cfg.Logiccondition.ConditionBattleAppear)(this)).IpID != ((Cfg.Logiccondition.ConditionBattleAppear)(other)).IpID) ? 3 : 8);
					break;
				case 2:
					num = ((other != this) ? 7 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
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
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((Cfg.Logiccondition.ConditionBattleAppear)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 2;
						continue;
					}
					goto IL_005b;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (((Cfg.Logiccondition.ConditionBattleAppear)(this)).Compare != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0041;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionBattleAppear)(this)).IpID.GetHashCode()));
					goto IL_005b;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Logiccondition.ConditionBattleAppear)(this)).DungeonId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0031;
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 7:
					num2 ^= ((Cfg.Logiccondition.ConditionBattleAppear)(this)).Compare.GetHashCode();
					goto IL_0041;
				case 6:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionBattleAppear)(this)).DungeonId.GetHashCode()));
						goto IL_0031;
					}
					IL_0031:
					num = 1;
					continue;
					IL_005b:
					num = 5;
					continue;
					IL_0041:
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
						goto __obf_state_734_default;
			__obf_state_734_0:
				if (((Cfg.Logiccondition.ConditionBattleAppear)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_734_6;
				}
				goto IL_0139;
			__obf_state_734_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionBattleAppear)(this)).Compare));
				goto IL_00c9;
			__obf_state_734_2:
				if (((Cfg.Logiccondition.ConditionBattleAppear)(this)).Compare != 0)
				{
					goto __obf_state_734_7;
				}
				goto IL_00c9;
			__obf_state_734_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_734_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionBattleAppear)(this)).DungeonId));
				goto IL_0144;
			__obf_state_734_default:
				if (((Cfg.Logiccondition.ConditionBattleAppear)(this)).DungeonId != 0)
				{
					goto __obf_state_734_3;
				}
				goto IL_0144;
			__obf_state_734_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Logiccondition.ConditionBattleAppear)(this)).IpID));
				goto IL_0139;
			__obf_state_734_1:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_734_4;
					}
					return;
				}
			IL_00c9:
				goto __obf_state_734_1;
			IL_0144:
				goto __obf_state_734_0;
			IL_0139:
				goto __obf_state_734_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((Cfg.Logiccondition.ConditionBattleAppear)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 2;
						continue;
					}
					goto IL_0039;
				case 5:
					if (((Cfg.Logiccondition.ConditionBattleAppear)(this)).Compare != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0092;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Logiccondition.ConditionBattleAppear)(this)).IpID));
					goto IL_0039;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionBattleAppear)(this)).DungeonId));
					goto IL_0139;
				default:
					num2 = 0;
					if (((Cfg.Logiccondition.ConditionBattleAppear)(this)).DungeonId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0139;
				case 1:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionBattleAppear)(this)).Compare));
						goto IL_0092;
					}
					IL_0092:
					num = 0;
					continue;
					IL_0139:
					num = 4;
					continue;
					IL_0039:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionBattleAppear other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_735_default;
			__obf_state_735_5:
				if (((Cfg.Logiccondition.ConditionBattleAppear)(other)).Compare != 0)
				{
					goto __obf_state_735_0;
				}
				goto IL_004e;
			__obf_state_735_0:
				((Cfg.Logiccondition.ConditionBattleAppear)(this)).Compare = (((Cfg.Logiccondition.ConditionBattleAppear)(other)).Compare);
				goto IL_004e;
			__obf_state_735_3:
				((Cfg.Logiccondition.ConditionBattleAppear)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Logiccondition.ConditionBattleAppear)(other)).IpID);
				goto IL_00aa;
			__obf_state_735_default:
				if (((Cfg.Logiccondition.ConditionBattleAppear)(other)).DungeonId != 0)
				{
					goto __obf_state_735_4;
				}
				goto IL_0037;
			__obf_state_735_6:
				if (((Cfg.Logiccondition.ConditionBattleAppear)(other)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_735_3;
				}
				goto IL_00aa;
			__obf_state_735_4:
				((Cfg.Logiccondition.ConditionBattleAppear)(this)).DungeonId = (((Cfg.Logiccondition.ConditionBattleAppear)(other)).DungeonId);
				goto IL_0037;
			__obf_state_735_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004e:
				goto __obf_state_735_2;
			IL_0037:
				goto __obf_state_735_6;
			IL_00aa:
				goto __obf_state_735_5;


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
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((Cfg.Logiccondition.ConditionBattleAppear)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					default:
						num = ((num2 != (uint)8) ? 4 : 3);
						continue;
					case 6:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 7 : 0);
						continue;
					case 3:
						((Cfg.Logiccondition.ConditionBattleAppear)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((Cfg.Logiccondition.ConditionBattleAppear)(this)).Compare = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 != (uint)16) ? 6 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
