namespace Cfg.Script
{
	public sealed class AT_AttackDamage : IMessage<AT_AttackDamage>, IMessage, IEquatable<AT_AttackDamage>, IDeepCloneable<AT_AttackDamage>, IBufferMessage
	{
		private static readonly MessageParser<AT_AttackDamage> _parser = new MessageParser<AT_AttackDamage>(() => new AT_AttackDamage());

		private UnknownFieldSet _unknownFields;

		public const int DmgTypeFieldNumber = 1;

		private global::Cfg.Action.EActionType dmgType_;

		[DebuggerNonUserCode]
		public static MessageParser<AT_AttackDamage> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[ExprUtility.Add((-201418147), (201418157))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.AT_AttackDamage.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Action.EActionType DmgType
		{
			get
			{
				return dmgType_;
			}
			set
			{
				dmgType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public AT_AttackDamage()
		{
		}

		[DebuggerNonUserCode]
		public AT_AttackDamage(AT_AttackDamage other)
			: this()
		{
			dmgType_ = other.dmgType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AT_AttackDamage Clone()
		{
			return new AT_AttackDamage(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.AT_AttackDamage)(this)).Equals((Cfg.Script.AT_AttackDamage)(other as AT_AttackDamage));
		}

		[DebuggerNonUserCode]
		public bool Equals(AT_AttackDamage other)
		{
			int num = ((other != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 0:
					num = ((other == this) ? 2 : 1);
					break;
				case 1:
					num = ((((Cfg.Script.AT_AttackDamage)(this)).DmgType == ((Cfg.Script.AT_AttackDamage)(other)).DmgType) ? 5 : 4);
					break;
				case 5:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Script.AT_AttackDamage)(this)).DmgType != global::Cfg.Action.EActionType.None)
					{
						num = 0;
						continue;
					}
					goto IL_009a;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.AT_AttackDamage)(this)).DmgType.GetHashCode()));
					goto IL_009a;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_009a:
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
						goto __obf_state_471_default;
			__obf_state_471_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_471_default:
				if (((Cfg.Script.AT_AttackDamage)(this)).DmgType != global::Cfg.Action.EActionType.None)
				{
					goto __obf_state_471_2;
				}
				goto IL_0039;
			__obf_state_471_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.AT_AttackDamage)(this)).DmgType));
				goto IL_0039;
			__obf_state_471_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_471_0;
					}
					return;
				}
			IL_0039:
				goto __obf_state_471_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.AT_AttackDamage)(this)).DmgType))));
					goto IL_001e;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Script.AT_AttackDamage)(this)).DmgType != global::Cfg.Action.EActionType.None)
						{
							num = 0;
							continue;
						}
						goto IL_001e;
					}
					IL_001e:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AT_AttackDamage other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_472_default;
			__obf_state_472_1:
				((Cfg.Script.AT_AttackDamage)(this)).DmgType = (Cfg.Action.EActionType)((int)((Cfg.Script.AT_AttackDamage)(other)).DmgType);
				goto IL_0024;
			__obf_state_472_default:
				if (((Cfg.Script.AT_AttackDamage)(other)).DmgType != global::Cfg.Action.EActionType.None)
				{
					goto __obf_state_472_1;
				}
				goto IL_0024;
			__obf_state_472_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_472_2;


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
					case 1:
						((Cfg.Script.AT_AttackDamage)(this)).DmgType = (Cfg.Action.EActionType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					default:
						num = ((num2 != (uint)8) ? 3 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
