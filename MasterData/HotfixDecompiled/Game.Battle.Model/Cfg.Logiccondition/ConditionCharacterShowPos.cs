namespace Cfg.Logiccondition
{
	public sealed class ConditionCharacterShowPos : IMessage<ConditionCharacterShowPos>, IMessage, IEquatable<ConditionCharacterShowPos>, IDeepCloneable<ConditionCharacterShowPos>, IBufferMessage
	{
		private static readonly MessageParser<ConditionCharacterShowPos> _parser = new MessageParser<ConditionCharacterShowPos>(() => new ConditionCharacterShowPos());

		private UnknownFieldSet _unknownFields;

		public const int IpIDFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum ipID_;

		public const int ShowOrderFieldNumber = 2;

		private int showOrder_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionCharacterShowPos> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionCharacterShowPos.Descriptor;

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
		public ConditionCharacterShowPos()
		{
		}

		[DebuggerNonUserCode]
		public ConditionCharacterShowPos(ConditionCharacterShowPos other)
			: this()
		{
			ipID_ = other.ipID_;
			showOrder_ = other.showOrder_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionCharacterShowPos Clone()
		{
			return new ConditionCharacterShowPos(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionCharacterShowPos)(this)).Equals((Cfg.Logiccondition.ConditionCharacterShowPos)(other as ConditionCharacterShowPos));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionCharacterShowPos other)
		{
			int num = ((other != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 3 : 5);
					break;
				case 5:
					num = ((((Cfg.Logiccondition.ConditionCharacterShowPos)(this)).IpID == ((Cfg.Logiccondition.ConditionCharacterShowPos)(other)).IpID) ? 4 : 6);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((Cfg.Logiccondition.ConditionCharacterShowPos)(this)).ShowOrder != ((Cfg.Logiccondition.ConditionCharacterShowPos)(other)).ShowOrder) ? 7 : 2);
					break;
				case 3:
					return (byte)(1) != 0;
				case 2:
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
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionCharacterShowPos)(this)).IpID.GetHashCode()));
					goto IL_0078;
				default:
					num2 = 1;
					if (((Cfg.Logiccondition.ConditionCharacterShowPos)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 0;
						continue;
					}
					goto IL_0078;
				case 3:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 4:
					if (((Cfg.Logiccondition.ConditionCharacterShowPos)(this)).ShowOrder != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0026;
				case 1:
					{
						num2 ^= ((Cfg.Logiccondition.ConditionCharacterShowPos)(this)).ShowOrder.GetHashCode();
						goto IL_0026;
					}
					IL_0026:
					num = 3;
					continue;
					IL_0078:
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
						goto __obf_state_738_default;
			__obf_state_738_3:
				if (_unknownFields != null)
				{
					goto __obf_state_738_5;
				}
				return;
			__obf_state_738_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionCharacterShowPos)(this)).ShowOrder));
				goto IL_0036;
			__obf_state_738_default:
				if (((Cfg.Logiccondition.ConditionCharacterShowPos)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_738_2;
				}
				goto IL_0093;
			__obf_state_738_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_738_4:
				if (((Cfg.Logiccondition.ConditionCharacterShowPos)(this)).ShowOrder != 0)
				{
					goto __obf_state_738_0;
				}
				goto IL_0036;
			__obf_state_738_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Logiccondition.ConditionCharacterShowPos)(this)).IpID));
					goto IL_0093;
				}
			IL_0036:
				goto __obf_state_738_3;
			IL_0093:
				goto __obf_state_738_4;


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
				case 5:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					if (((Cfg.Logiccondition.ConditionCharacterShowPos)(this)).ShowOrder != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0056;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Logiccondition.ConditionCharacterShowPos)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 0;
						continue;
					}
					goto IL_005e;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Logiccondition.ConditionCharacterShowPos)(this)).IpID));
					goto IL_005e;
				case 1:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 4:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionCharacterShowPos)(this)).ShowOrder))));
						goto IL_0056;
					}
					IL_0056:
					num = 1;
					continue;
					IL_005e:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionCharacterShowPos other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_739_default;
			__obf_state_739_1:
				if (((Cfg.Logiccondition.ConditionCharacterShowPos)(other)).ShowOrder != 0)
				{
					goto __obf_state_739_0;
				}
				goto IL_0033;
			__obf_state_739_default:
				if (((Cfg.Logiccondition.ConditionCharacterShowPos)(other)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_739_2;
				}
				goto IL_0078;
			__obf_state_739_0:
				((Cfg.Logiccondition.ConditionCharacterShowPos)(this)).ShowOrder = (((Cfg.Logiccondition.ConditionCharacterShowPos)(other)).ShowOrder);
				goto IL_0033;
			__obf_state_739_2:
				((Cfg.Logiccondition.ConditionCharacterShowPos)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Logiccondition.ConditionCharacterShowPos)(other)).IpID);
				goto IL_0078;
			__obf_state_739_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0033:
				goto __obf_state_739_4;
			IL_0078:
				goto __obf_state_739_1;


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
					case 0:
						((Cfg.Logiccondition.ConditionCharacterShowPos)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						num = ((num2 != (uint)16) ? 4 : 3);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 3:
						((Cfg.Logiccondition.ConditionCharacterShowPos)(this)).ShowOrder = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 0 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
