namespace Cfg.Script
{
	public sealed class AT_ChangeOldMemberSlot : IMessage<AT_ChangeOldMemberSlot>, IMessage, IEquatable<AT_ChangeOldMemberSlot>, IDeepCloneable<AT_ChangeOldMemberSlot>, IBufferMessage
	{
		private static readonly MessageParser<AT_ChangeOldMemberSlot> _parser = new MessageParser<AT_ChangeOldMemberSlot>(() => new AT_ChangeOldMemberSlot());

		private UnknownFieldSet _unknownFields;

		public const int BEnemyFieldNumber = 1;

		private bool bEnemy_;

		public const int ValueFieldNumber = 2;

		private int value_;

		[DebuggerNonUserCode]
		public static MessageParser<AT_ChangeOldMemberSlot> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.AT_ChangeOldMemberSlot.Descriptor;

		[DebuggerNonUserCode]
		public bool BEnemy
		{
			get
			{
				return bEnemy_;
			}
			set
			{
				bEnemy_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Value
		{
			get
			{
				return value_;
			}
			set
			{
				value_ = value;
			}
		}

		[DebuggerNonUserCode]
		public AT_ChangeOldMemberSlot()
		{
		}

		[DebuggerNonUserCode]
		public AT_ChangeOldMemberSlot(AT_ChangeOldMemberSlot other)
			: this()
		{
			bEnemy_ = other.bEnemy_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AT_ChangeOldMemberSlot Clone()
		{
			return new AT_ChangeOldMemberSlot(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.AT_ChangeOldMemberSlot)(this)).Equals((Cfg.Script.AT_ChangeOldMemberSlot)(other as AT_ChangeOldMemberSlot));
		}

		[DebuggerNonUserCode]
		public bool Equals(AT_ChangeOldMemberSlot other)
		{
			int num = ((other == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 2:
					num = ((other != this) ? 5 : 7);
					break;
				case 0:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Script.AT_ChangeOldMemberSlot)(this)).Value != ((Cfg.Script.AT_ChangeOldMemberSlot)(other)).Value) ? 0 : 3);
					break;
				case 5:
					num = ((((Cfg.Script.AT_ChangeOldMemberSlot)(this)).BEnemy == ((Cfg.Script.AT_ChangeOldMemberSlot)(other)).BEnemy) ? 4 : 6);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(1) != 0;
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
					num2 ^= ((Cfg.Script.AT_ChangeOldMemberSlot)(this)).BEnemy.GetHashCode();
					goto IL_0046;
				default:
					num2 = 1;
					if (((Cfg.Script.AT_ChangeOldMemberSlot)(this)).BEnemy)
					{
						num = 0;
						continue;
					}
					goto IL_0046;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					if (((Cfg.Script.AT_ChangeOldMemberSlot)(this)).Value != 0)
					{
						num = 1;
						continue;
					}
					goto IL_003e;
				case 3:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 1:
					{
						num2 ^= ((Cfg.Script.AT_ChangeOldMemberSlot)(this)).Value.GetHashCode();
						goto IL_003e;
					}
					IL_0046:
					num = 4;
					continue;
					IL_003e:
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
						goto __obf_state_469_default;
			__obf_state_469_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.AT_ChangeOldMemberSlot)(this)).BEnemy ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0063;
			__obf_state_469_1:
				if (_unknownFields != null)
				{
					goto __obf_state_469_5;
				}
				return;
			__obf_state_469_default:
				if (((Cfg.Script.AT_ChangeOldMemberSlot)(this)).BEnemy)
				{
					goto __obf_state_469_0;
				}
				goto IL_0063;
			__obf_state_469_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_469_3:
				if (((Cfg.Script.AT_ChangeOldMemberSlot)(this)).Value != 0)
				{
					goto __obf_state_469_4;
				}
				goto IL_007a;
			__obf_state_469_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.AT_ChangeOldMemberSlot)(this)).Value));
					goto IL_007a;
				}
			IL_0063:
				goto __obf_state_469_3;
			IL_007a:
				goto __obf_state_469_1;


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
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Script.AT_ChangeOldMemberSlot)(this)).BEnemy)
					{
						num = 4;
						continue;
					}
					goto IL_0026;
				case 3:
					if (((Cfg.Script.AT_ChangeOldMemberSlot)(this)).Value != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0043;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.AT_ChangeOldMemberSlot)(this)).Value));
					goto IL_0043;
				case 4:
					{
						num2 = ExprUtility.Add((num2), (2));
						goto IL_0026;
					}
					IL_0043:
					num = 0;
					continue;
					IL_0026:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AT_ChangeOldMemberSlot other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_470_default;
			__obf_state_470_default:
				if (((Cfg.Script.AT_ChangeOldMemberSlot)(other)).BEnemy)
				{
					goto __obf_state_470_1;
				}
				goto IL_0080;
			__obf_state_470_2:
				if (((Cfg.Script.AT_ChangeOldMemberSlot)(other)).Value != 0)
				{
					goto __obf_state_470_4;
				}
				goto IL_0060;
			__obf_state_470_1:
				((Cfg.Script.AT_ChangeOldMemberSlot)(this)).BEnemy = ((((Cfg.Script.AT_ChangeOldMemberSlot)(other)).BEnemy ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0080;
			__obf_state_470_4:
				((Cfg.Script.AT_ChangeOldMemberSlot)(this)).Value = (((Cfg.Script.AT_ChangeOldMemberSlot)(other)).Value);
				goto IL_0060;
			__obf_state_470_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0080:
				goto __obf_state_470_2;
			IL_0060:
				goto __obf_state_470_0;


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
					case 4:
						((Cfg.Script.AT_ChangeOldMemberSlot)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						num = ((num2 == (uint)16) ? 4 : 3);
						continue;
					default:
						num = ((num2 == (uint)8) ? 0 : 2);
						continue;
					case 0:
						((Cfg.Script.AT_ChangeOldMemberSlot)(this)).BEnemy = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					}
					break;
				}
			}
		}
	}
}
