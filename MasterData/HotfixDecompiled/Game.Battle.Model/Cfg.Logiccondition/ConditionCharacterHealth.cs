namespace Cfg.Logiccondition
{
	public sealed class ConditionCharacterHealth : IMessage<ConditionCharacterHealth>, IMessage, IEquatable<ConditionCharacterHealth>, IDeepCloneable<ConditionCharacterHealth>, IBufferMessage
	{
		private static readonly MessageParser<ConditionCharacterHealth> _parser = new MessageParser<ConditionCharacterHealth>(() => new ConditionCharacterHealth());

		private UnknownFieldSet _unknownFields;

		public const int IpIDFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum ipID_;

		public const int ShowOrderFieldNumber = 2;

		private int showOrder_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionCharacterHealth> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[17];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionCharacterHealth.Descriptor;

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
		public ConditionCharacterHealth()
		{
		}

		[DebuggerNonUserCode]
		public ConditionCharacterHealth(ConditionCharacterHealth other)
			: this()
		{
			ipID_ = other.ipID_;
			showOrder_ = other.showOrder_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionCharacterHealth Clone()
		{
			return new ConditionCharacterHealth(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionCharacterHealth)(this)).Equals((Cfg.Logiccondition.ConditionCharacterHealth)(other as ConditionCharacterHealth));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionCharacterHealth other)
		{
			int num = ((other != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other != this) ? 6 : 3);
					break;
				case 1:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Logiccondition.ConditionCharacterHealth)(this)).IpID == ((Cfg.Logiccondition.ConditionCharacterHealth)(other)).IpID) ? 4 : 1);
					break;
				case 4:
					num = ((((Cfg.Logiccondition.ConditionCharacterHealth)(this)).ShowOrder == ((Cfg.Logiccondition.ConditionCharacterHealth)(other)).ShowOrder) ? 5 : 7);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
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
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					if (((Cfg.Logiccondition.ConditionCharacterHealth)(this)).ShowOrder != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00cd;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((Cfg.Logiccondition.ConditionCharacterHealth)(this)).ShowOrder.GetHashCode();
					goto IL_00cd;
				default:
					num2 = 1;
					if (((Cfg.Logiccondition.ConditionCharacterHealth)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 3;
						continue;
					}
					goto IL_00c2;
				case 3:
					{
						num2 ^= ((Cfg.Logiccondition.ConditionCharacterHealth)(this)).IpID.GetHashCode();
						goto IL_00c2;
					}
					IL_00cd:
					num = 0;
					continue;
					IL_00c2:
					num = 1;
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
						goto __obf_state_759_default;
			__obf_state_759_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionCharacterHealth)(this)).ShowOrder));
				goto IL_0063;
			__obf_state_759_4:
				if (_unknownFields != null)
				{
					goto __obf_state_759_1;
				}
				return;
			__obf_state_759_5:
				if (((Cfg.Logiccondition.ConditionCharacterHealth)(this)).ShowOrder != 0)
				{
					goto __obf_state_759_2;
				}
				goto IL_0063;
			__obf_state_759_default:
				if (((Cfg.Logiccondition.ConditionCharacterHealth)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_759_3;
				}
				goto IL_006b;
			__obf_state_759_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_759_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Logiccondition.ConditionCharacterHealth)(this)).IpID));
					goto IL_006b;
				}
			IL_0063:
				goto __obf_state_759_4;
			IL_006b:
				goto __obf_state_759_5;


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
					if (((Cfg.Logiccondition.ConditionCharacterHealth)(this)).ShowOrder != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0077;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Logiccondition.ConditionCharacterHealth)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 4;
						continue;
					}
					goto IL_00f2;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionCharacterHealth)(this)).ShowOrder));
					goto IL_0077;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Logiccondition.ConditionCharacterHealth)(this)).IpID))));
					goto IL_00f2;
				case 5:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0077:
					num = 5;
					continue;
					IL_00f2:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionCharacterHealth other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_760_default;
			__obf_state_760_0:
				((Cfg.Logiccondition.ConditionCharacterHealth)(this)).ShowOrder = (((Cfg.Logiccondition.ConditionCharacterHealth)(other)).ShowOrder);
				goto IL_0078;
			__obf_state_760_4:
				if (((Cfg.Logiccondition.ConditionCharacterHealth)(other)).ShowOrder != 0)
				{
					goto __obf_state_760_0;
				}
				goto IL_0078;
			__obf_state_760_2:
				((Cfg.Logiccondition.ConditionCharacterHealth)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Logiccondition.ConditionCharacterHealth)(other)).IpID);
				goto IL_0088;
			__obf_state_760_default:
				if (((Cfg.Logiccondition.ConditionCharacterHealth)(other)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_760_2;
				}
				goto IL_0088;
			__obf_state_760_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0088:
				goto __obf_state_760_4;
			IL_0078:
				goto __obf_state_760_1;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 == (uint)8) ? 5 : 2);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 1:
						((Cfg.Logiccondition.ConditionCharacterHealth)(this)).ShowOrder = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 != (uint)16) ? 4 : 1);
						continue;
					case 5:
						((Cfg.Logiccondition.ConditionCharacterHealth)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					}
					break;
				}
			}
		}
	}
}
