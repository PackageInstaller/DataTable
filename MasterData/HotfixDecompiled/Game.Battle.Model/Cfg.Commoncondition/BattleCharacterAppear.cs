namespace Cfg.Commoncondition
{
	public sealed class BattleCharacterAppear : IMessage<BattleCharacterAppear>, IMessage, IEquatable<BattleCharacterAppear>, IDeepCloneable<BattleCharacterAppear>, IBufferMessage
	{
		private static readonly MessageParser<BattleCharacterAppear> _parser = new MessageParser<BattleCharacterAppear>(() => new BattleCharacterAppear());

		private UnknownFieldSet _unknownFields;

		public const int DungeonIDFieldNumber = 1;

		private int dungeonID_;

		public const int IpIdFieldNumber = 2;

		private global::Cfg.IpCharacter.IPCharacterEnum ipId_;

		public const int AppearFieldNumber = 3;

		private int appear_;

		[DebuggerNonUserCode]
		public static MessageParser<BattleCharacterAppear> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[70];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.BattleCharacterAppear.Descriptor;

		[DebuggerNonUserCode]
		public int DungeonID
		{
			get
			{
				return dungeonID_;
			}
			set
			{
				dungeonID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Appear
		{
			get
			{
				return appear_;
			}
			set
			{
				appear_ = value;
			}
		}

		[DebuggerNonUserCode]
		public BattleCharacterAppear()
		{
		}

		[DebuggerNonUserCode]
		public BattleCharacterAppear(BattleCharacterAppear other)
			: this()
		{
			dungeonID_ = other.dungeonID_;
			ipId_ = other.ipId_;
			appear_ = other.appear_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BattleCharacterAppear Clone()
		{
			return new BattleCharacterAppear(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.BattleCharacterAppear)(this)).Equals((Cfg.Commoncondition.BattleCharacterAppear)(other as BattleCharacterAppear));
		}

		[DebuggerNonUserCode]
		public bool Equals(BattleCharacterAppear other)
		{
			int num = ((other == null) ? 6 : 9);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Commoncondition.BattleCharacterAppear)(this)).DungeonID != ((Cfg.Commoncondition.BattleCharacterAppear)(other)).DungeonID) ? 0 : 7);
					break;
				case 9:
					num = ((other != this) ? 4 : 5);
					break;
				case 2:
					num = ((((Cfg.Commoncondition.BattleCharacterAppear)(this)).Appear == ((Cfg.Commoncondition.BattleCharacterAppear)(other)).Appear) ? 1 : 8);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Commoncondition.BattleCharacterAppear)(this)).IpId != ((Cfg.Commoncondition.BattleCharacterAppear)(other)).IpId) ? 3 : 2);
					break;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					if (((Cfg.Commoncondition.BattleCharacterAppear)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 5;
						continue;
					}
					goto IL_0080;
				case 0:
					num2 ^= ((Cfg.Commoncondition.BattleCharacterAppear)(this)).Appear.GetHashCode();
					goto IL_0058;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.BattleCharacterAppear)(this)).DungeonID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00be;
				case 3:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 2:
					if (((Cfg.Commoncondition.BattleCharacterAppear)(this)).Appear != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0058;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.BattleCharacterAppear)(this)).DungeonID.GetHashCode()));
					goto IL_00be;
				case 5:
					{
						num2 ^= ((Cfg.Commoncondition.BattleCharacterAppear)(this)).IpId.GetHashCode();
						goto IL_0080;
					}
					IL_0080:
					num = 2;
					continue;
					IL_00be:
					num = 7;
					continue;
					IL_0058:
					num = 3;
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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 5:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.BattleCharacterAppear)(this)).DungeonID));
					goto IL_002e;
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					return;
				case 4:
					if (((Cfg.Commoncondition.BattleCharacterAppear)(this)).Appear != 0)
					{
						num = 6;
						continue;
					}
					break;
				default:
					if (((Cfg.Commoncondition.BattleCharacterAppear)(this)).DungeonID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_002e;
				case 7:
					if (((Cfg.Commoncondition.BattleCharacterAppear)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 0;
						continue;
					}
					goto IL_0066;
				case 6:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.BattleCharacterAppear)(this)).Appear));
					break;
				case 3:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 0:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoncondition.BattleCharacterAppear)(this)).IpId));
						goto IL_0066;
					}
					IL_0066:
					num = 4;
					continue;
					IL_002e:
					num = 7;
					continue;
				}
				num = 2;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoncondition.BattleCharacterAppear)(this)).DungeonID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00e8;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoncondition.BattleCharacterAppear)(this)).IpId))));
					goto IL_00f3;
				case 1:
					if (((Cfg.Commoncondition.BattleCharacterAppear)(this)).Appear != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0096;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.BattleCharacterAppear)(this)).DungeonID))));
					goto IL_00e8;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					if (((Cfg.Commoncondition.BattleCharacterAppear)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 5;
						continue;
					}
					goto IL_00f3;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.BattleCharacterAppear)(this)).Appear))))));
						goto IL_0096;
					}
					IL_00f3:
					num = 1;
					continue;
					IL_00e8:
					num = 3;
					continue;
					IL_0096:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BattleCharacterAppear other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1295_default;
			__obf_state_1295_3:
				if (((Cfg.Commoncondition.BattleCharacterAppear)(other)).Appear != 0)
				{
					goto __obf_state_1295_6;
				}
				goto IL_00b6;
			__obf_state_1295_default:
				if (((Cfg.Commoncondition.BattleCharacterAppear)(other)).DungeonID != 0)
				{
					goto __obf_state_1295_4;
				}
				goto IL_0068;
			__obf_state_1295_4:
				((Cfg.Commoncondition.BattleCharacterAppear)(this)).DungeonID = (((Cfg.Commoncondition.BattleCharacterAppear)(other)).DungeonID);
				goto IL_0068;
			__obf_state_1295_0:
				((Cfg.Commoncondition.BattleCharacterAppear)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Commoncondition.BattleCharacterAppear)(other)).IpId);
				goto IL_0053;
			__obf_state_1295_6:
				((Cfg.Commoncondition.BattleCharacterAppear)(this)).Appear = (((Cfg.Commoncondition.BattleCharacterAppear)(other)).Appear);
				goto IL_00b6;
			__obf_state_1295_5:
				if (((Cfg.Commoncondition.BattleCharacterAppear)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1295_0;
				}
				goto IL_0053;
			__obf_state_1295_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0053:
				goto __obf_state_1295_3;
			IL_00b6:
				goto __obf_state_1295_2;
			IL_0068:
				goto __obf_state_1295_5;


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
						num = 4;
						continue;
					case 6:
						((Cfg.Commoncondition.BattleCharacterAppear)(this)).Appear = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((Cfg.Commoncondition.BattleCharacterAppear)(this)).DungeonID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Commoncondition.BattleCharacterAppear)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 == (uint)8) ? 3 : 5);
						continue;
					case 7:
						num = ((num2 != (uint)(24)) ? 0 : 6);
						continue;
					case 5:
						num = ((num2 != (uint)16) ? 7 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
