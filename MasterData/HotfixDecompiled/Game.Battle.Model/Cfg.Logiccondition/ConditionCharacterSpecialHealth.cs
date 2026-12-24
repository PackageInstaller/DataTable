namespace Cfg.Logiccondition
{
	public sealed class ConditionCharacterSpecialHealth : IMessage<ConditionCharacterSpecialHealth>, IMessage, IEquatable<ConditionCharacterSpecialHealth>, IDeepCloneable<ConditionCharacterSpecialHealth>, IBufferMessage
	{
		private static readonly MessageParser<ConditionCharacterSpecialHealth> _parser = new MessageParser<ConditionCharacterSpecialHealth>(() => new ConditionCharacterSpecialHealth());

		private UnknownFieldSet _unknownFields;

		public const int IpIDFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum ipID_;

		public const int MustSpecialHealthFieldNumber = 2;

		private bool mustSpecialHealth_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionCharacterSpecialHealth> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[ExprUtility.Xor((1715253908), (1715253903))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionCharacterSpecialHealth.Descriptor;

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
		public bool MustSpecialHealth
		{
			get
			{
				return mustSpecialHealth_;
			}
			set
			{
				mustSpecialHealth_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ConditionCharacterSpecialHealth()
		{
		}

		[DebuggerNonUserCode]
		public ConditionCharacterSpecialHealth(ConditionCharacterSpecialHealth other)
			: this()
		{
			ipID_ = other.ipID_;
			mustSpecialHealth_ = other.mustSpecialHealth_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionCharacterSpecialHealth Clone()
		{
			return new ConditionCharacterSpecialHealth(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(this)).Equals((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(other as ConditionCharacterSpecialHealth));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionCharacterSpecialHealth other)
		{
			int num = ((other == null) ? 4 : 7);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				case 7:
					num = ((other == this) ? 5 : 6);
					break;
				case 6:
					num = ((((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(this)).IpID == ((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(other)).IpID) ? 2 : 0);
					break;
				case 2:
					num = ((((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(this)).MustSpecialHealth != ((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(other)).MustSpecialHealth) ? 1 : 3);
					break;
				case 0:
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
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					if (((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(this)).MustSpecialHealth)
					{
						num = 2;
						continue;
					}
					goto IL_00dc;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(this)).IpID.GetHashCode()));
					goto IL_0095;
				case 2:
					num2 ^= ((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(this)).MustSpecialHealth.GetHashCode();
					goto IL_00dc;
				default:
					num2 = 1;
					if (((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 5;
						continue;
					}
					goto IL_0095;
				case 4:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_00dc:
					num = 4;
					continue;
					IL_0095:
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
						goto __obf_state_777_default;
			__obf_state_777_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(this)).MustSpecialHealth ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0029;
			__obf_state_777_4:
				if (((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(this)).MustSpecialHealth)
				{
					goto __obf_state_777_5;
				}
				goto IL_0029;
			__obf_state_777_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(this)).IpID));
				goto IL_0098;
			__obf_state_777_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_777_2:
				if (_unknownFields != null)
				{
					goto __obf_state_777_1;
				}
				return;
			__obf_state_777_default:
				{
					if (((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						goto __obf_state_777_0;
					}
					goto IL_0098;
				}
			IL_0029:
				goto __obf_state_777_2;
			IL_0098:
				goto __obf_state_777_4;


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
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_009c;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(this)).IpID))));
					goto IL_00b2;
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 2:
					if (((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(this)).MustSpecialHealth)
					{
						num = 1;
						continue;
					}
					goto IL_009c;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
						{
							num = 4;
							continue;
						}
						goto IL_00b2;
					}
					IL_009c:
					num = 0;
					continue;
					IL_00b2:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionCharacterSpecialHealth other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_778_default;
			__obf_state_778_2:
				((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(this)).MustSpecialHealth = ((((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(other)).MustSpecialHealth ? ((byte)1) : ((byte)0))) != 0;
				goto IL_007f;
			__obf_state_778_default:
				if (((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(other)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_778_3;
				}
				goto IL_0053;
			__obf_state_778_0:
				if (((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(other)).MustSpecialHealth)
				{
					goto __obf_state_778_2;
				}
				goto IL_007f;
			__obf_state_778_3:
				((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(other)).IpID);
				goto IL_0053;
			__obf_state_778_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_007f:
				goto __obf_state_778_1;
			IL_0053:
				goto __obf_state_778_0;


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
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 4);
						continue;
					case 1:
						((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(this)).MustSpecialHealth = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 2:
						num = ((num2 == (uint)16) ? 1 : 5);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 4:
						((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					}
					break;
				}
			}
		}
	}
}
