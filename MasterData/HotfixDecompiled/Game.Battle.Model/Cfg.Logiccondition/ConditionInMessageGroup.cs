namespace Cfg.Logiccondition
{
	public sealed class ConditionInMessageGroup : IMessage<ConditionInMessageGroup>, IMessage, IEquatable<ConditionInMessageGroup>, IDeepCloneable<ConditionInMessageGroup>, IBufferMessage
	{
		private static readonly MessageParser<ConditionInMessageGroup> _parser = new MessageParser<ConditionInMessageGroup>(() => new ConditionInMessageGroup());

		private UnknownFieldSet _unknownFields;

		public const int IpIDFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum ipID_;

		public const int ShowOrderFieldNumber = 2;

		private int showOrder_;

		public const int GroupIdFieldNumber = 3;

		private int groupId_;

		public const int MustInFieldNumber = 4;

		private bool mustIn_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionInMessageGroup> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[34];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionInMessageGroup.Descriptor;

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
		public int ShowOrder
		{
			get
			{
				return showOrder_;
			}
			set
			{
				showOrder_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int GroupId
		{
			get
			{
				return groupId_;
			}
			set
			{
				groupId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool MustIn
		{
			get
			{
				return mustIn_;
			}
			set
			{
				mustIn_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ConditionInMessageGroup()
		{
		}

		[DebuggerNonUserCode]
		public ConditionInMessageGroup(ConditionInMessageGroup other)
			: this()
		{
			ipID_ = other.ipID_;
			showOrder_ = other.showOrder_;
			groupId_ = other.groupId_;
			mustIn_ = other.mustIn_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionInMessageGroup Clone()
		{
			return new ConditionInMessageGroup(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionInMessageGroup)(this)).Equals((Cfg.Logiccondition.ConditionInMessageGroup)(other as ConditionInMessageGroup));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionInMessageGroup other)
		{
			int num = ((other != null) ? 2 : 9);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((((Cfg.Logiccondition.ConditionInMessageGroup)(this)).MustIn == ((Cfg.Logiccondition.ConditionInMessageGroup)(other)).MustIn) ? 1 : 11);
					break;
				case 4:
					num = ((((Cfg.Logiccondition.ConditionInMessageGroup)(this)).IpID == ((Cfg.Logiccondition.ConditionInMessageGroup)(other)).IpID) ? 5 : 0);
					break;
				case 5:
					num = ((((Cfg.Logiccondition.ConditionInMessageGroup)(this)).ShowOrder != ((Cfg.Logiccondition.ConditionInMessageGroup)(other)).ShowOrder) ? 6 : 7);
					break;
				case 2:
					num = ((other != this) ? 4 : 10);
					break;
				case 11:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Logiccondition.ConditionInMessageGroup)(this)).GroupId != ((Cfg.Logiccondition.ConditionInMessageGroup)(other)).GroupId) ? 3 : 8);
					break;
				case 10:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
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
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionInMessageGroup)(this)).MustIn.GetHashCode()));
					goto IL_016f;
				case 5:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 1:
					num2 ^= ((Cfg.Logiccondition.ConditionInMessageGroup)(this)).IpID.GetHashCode();
					goto IL_0187;
				case 4:
					num2 ^= ((Cfg.Logiccondition.ConditionInMessageGroup)(this)).ShowOrder.GetHashCode();
					goto IL_0094;
				case 9:
					num2 ^= ((Cfg.Logiccondition.ConditionInMessageGroup)(this)).GroupId.GetHashCode();
					goto IL_00fd;
				default:
					num2 = 1;
					if (((Cfg.Logiccondition.ConditionInMessageGroup)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 1;
						continue;
					}
					goto IL_0187;
				case 6:
					if (((Cfg.Logiccondition.ConditionInMessageGroup)(this)).ShowOrder != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0094;
				case 8:
					if (((Cfg.Logiccondition.ConditionInMessageGroup)(this)).GroupId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00fd;
				case 2:
					{
						if (((Cfg.Logiccondition.ConditionInMessageGroup)(this)).MustIn)
						{
							num = 0;
							continue;
						}
						goto IL_016f;
					}
					IL_016f:
					num = 5;
					continue;
					IL_00fd:
					num = 2;
					continue;
					IL_0094:
					num = 8;
					continue;
					IL_0187:
					num = 6;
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
						goto __obf_state_788_default;
			__obf_state_788_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionInMessageGroup)(this)).GroupId));
				goto IL_0061;
			__obf_state_788_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionInMessageGroup)(this)).ShowOrder));
				goto IL_0049;
			__obf_state_788_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Logiccondition.ConditionInMessageGroup)(this)).MustIn ? ((byte)1) : ((byte)0))) != 0);
				goto IL_01a4;
			__obf_state_788_1:
				if (((Cfg.Logiccondition.ConditionInMessageGroup)(this)).ShowOrder != 0)
				{
					goto __obf_state_788_0;
				}
				goto IL_0049;
			__obf_state_788_default:
				if (((Cfg.Logiccondition.ConditionInMessageGroup)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_788_2;
				}
				goto IL_0041;
			__obf_state_788_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Logiccondition.ConditionInMessageGroup)(this)).IpID));
				goto IL_0041;
			__obf_state_788_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_788_5:
				if (((Cfg.Logiccondition.ConditionInMessageGroup)(this)).GroupId != 0)
				{
					goto __obf_state_788_7;
				}
				goto IL_0061;
			__obf_state_788_6:
				if (_unknownFields != null)
				{
					goto __obf_state_788_9;
				}
				return;
			__obf_state_788_8:
				{
					if (((Cfg.Logiccondition.ConditionInMessageGroup)(this)).MustIn)
					{
						goto __obf_state_788_4;
					}
					goto IL_01a4;
				}
			IL_01a4:
				goto __obf_state_788_6;
			IL_0049:
				goto __obf_state_788_5;
			IL_0041:
				goto __obf_state_788_1;
			IL_0061:
				goto __obf_state_788_8;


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
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionInMessageGroup)(this)).ShowOrder))));
					goto IL_01c1;
				case 6:
					if (((Cfg.Logiccondition.ConditionInMessageGroup)(this)).GroupId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0049;
				case 9:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Logiccondition.ConditionInMessageGroup)(this)).IpID))));
					goto IL_0039;
				case 2:
					if (((Cfg.Logiccondition.ConditionInMessageGroup)(this)).ShowOrder != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01c1;
				case 8:
					num2 += 2;
					goto IL_01ab;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionInMessageGroup)(this)).GroupId))));
					goto IL_0049;
				default:
					num2 = 0;
					if (((Cfg.Logiccondition.ConditionInMessageGroup)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 7;
						continue;
					}
					goto IL_0039;
				case 4:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 1:
					{
						if (((Cfg.Logiccondition.ConditionInMessageGroup)(this)).MustIn)
						{
							num = 8;
							continue;
						}
						goto IL_01ab;
					}
					IL_01c1:
					num = 6;
					continue;
					IL_0049:
					num = 1;
					continue;
					IL_01ab:
					num = 4;
					continue;
					IL_0039:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionInMessageGroup other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_789_default;
			__obf_state_789_3:
				((Cfg.Logiccondition.ConditionInMessageGroup)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Logiccondition.ConditionInMessageGroup)(other)).IpID);
				goto IL_00a7;
			__obf_state_789_7:
				if (((Cfg.Logiccondition.ConditionInMessageGroup)(other)).GroupId != 0)
				{
					goto __obf_state_789_6;
				}
				goto IL_0131;
			__obf_state_789_4:
				if (((Cfg.Logiccondition.ConditionInMessageGroup)(other)).MustIn)
				{
					goto __obf_state_789_2;
				}
				goto IL_004c;
			__obf_state_789_default:
				if (((Cfg.Logiccondition.ConditionInMessageGroup)(other)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_789_3;
				}
				goto IL_00a7;
			__obf_state_789_6:
				((Cfg.Logiccondition.ConditionInMessageGroup)(this)).GroupId = (((Cfg.Logiccondition.ConditionInMessageGroup)(other)).GroupId);
				goto IL_0131;
			__obf_state_789_5:
				if (((Cfg.Logiccondition.ConditionInMessageGroup)(other)).ShowOrder != 0)
				{
					goto __obf_state_789_8;
				}
				goto IL_009c;
			__obf_state_789_2:
				((Cfg.Logiccondition.ConditionInMessageGroup)(this)).MustIn = ((((Cfg.Logiccondition.ConditionInMessageGroup)(other)).MustIn ? ((byte)1) : ((byte)0))) != 0;
				goto IL_004c;
			__obf_state_789_8:
				((Cfg.Logiccondition.ConditionInMessageGroup)(this)).ShowOrder = (((Cfg.Logiccondition.ConditionInMessageGroup)(other)).ShowOrder);
				goto IL_009c;
			__obf_state_789_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00a7:
				goto __obf_state_789_5;
			IL_009c:
				goto __obf_state_789_7;
			IL_0131:
				goto __obf_state_789_4;
			IL_004c:
				goto __obf_state_789_1;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					case 2:
						if (num2 == (uint)16)
						{
							num = 1;
							continue;
						}
						goto IL_0183;
					default:
						num = ((num2 <= (uint)16) ? 4 : 5);
						continue;
					case 4:
						num = ((num2 == (uint)8) ? 3 : 2);
						continue;
					case 9:
						((Cfg.Logiccondition.ConditionInMessageGroup)(this)).GroupId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.Logiccondition.ConditionInMessageGroup)(this)).ShowOrder = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						if (num2 != (uint)32)
						{
							goto IL_0183;
						}
						num = 7;
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((Cfg.Logiccondition.ConditionInMessageGroup)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						num = ((num2 == (uint)(24)) ? 9 : 10);
						continue;
					case 7:
						{
							((Cfg.Logiccondition.ConditionInMessageGroup)(this)).MustIn = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
							break;
						}
						IL_0183:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
