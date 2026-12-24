namespace Cfg.Passiveskill
{
	public sealed class PassiveSkillAttrCheckCondition : IMessage<PassiveSkillAttrCheckCondition>, IMessage, IEquatable<PassiveSkillAttrCheckCondition>, IDeepCloneable<PassiveSkillAttrCheckCondition>, IBufferMessage
	{
		private static readonly MessageParser<PassiveSkillAttrCheckCondition> _parser = new MessageParser<PassiveSkillAttrCheckCondition>(() => new PassiveSkillAttrCheckCondition());

		private UnknownFieldSet _unknownFields;

		public const int MineAttrFieldNumber = 1;

		private global::Cfg.Passive.EPSkillAttrCheckSource mineAttr_;

		public const int OpFieldNumber = 2;

		private global::Cfg.Passive.EPSkillAttrCheckOp op_;

		public const int EnemyAttrFieldNumber = 3;

		private global::Cfg.Passive.EPSkillAttrCheckSource enemyAttr_;

		public const int TargetFieldNumber = 4;

		private global::Cfg.Passive.EPSkillAttrCheckTarget target_;

		[DebuggerNonUserCode]
		public static MessageParser<PassiveSkillAttrCheckCondition> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPassiveskillReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Passiveskill.PassiveSkillAttrCheckCondition.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Passive.EPSkillAttrCheckSource MineAttr
		{
			get
			{
				return mineAttr_;
			}
			set
			{
				mineAttr_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Passive.EPSkillAttrCheckOp Op
		{
			get
			{
				return op_;
			}
			set
			{
				op_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Passive.EPSkillAttrCheckSource EnemyAttr
		{
			get
			{
				return enemyAttr_;
			}
			set
			{
				enemyAttr_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Passive.EPSkillAttrCheckTarget Target
		{
			get
			{
				return target_;
			}
			set
			{
				target_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PassiveSkillAttrCheckCondition()
		{
		}

		[DebuggerNonUserCode]
		public PassiveSkillAttrCheckCondition(PassiveSkillAttrCheckCondition other)
			: this()
		{
			mineAttr_ = other.mineAttr_;
			op_ = other.op_;
			enemyAttr_ = other.enemyAttr_;
			target_ = other.target_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PassiveSkillAttrCheckCondition Clone()
		{
			return new PassiveSkillAttrCheckCondition(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).Equals((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(other as PassiveSkillAttrCheckCondition));
		}

		[DebuggerNonUserCode]
		public bool Equals(PassiveSkillAttrCheckCondition other)
		{
			int num = ((other == null) ? 8 : 3);
			while (true)
			{
				switch (num)
				{
				case 9:
					num = ((((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).Target == ((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(other)).Target) ? 1 : 2);
					break;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((other != this) ? 6 : 7);
					break;
				case 11:
					num = ((((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).EnemyAttr == ((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(other)).EnemyAttr) ? 9 : 4);
					break;
				case 6:
					num = ((((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).MineAttr != ((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(other)).MineAttr) ? 5 : 10);
					break;
				case 4:
					return (byte)(0) != 0;
				case 10:
					num = ((((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).Op != ((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(other)).Op) ? 0 : 11);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).Target != global::Cfg.Passive.EPSkillAttrCheckTarget.EnemyMain)
					{
						num = 3;
						continue;
					}
					goto IL_017e;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					if (((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).Op != global::Cfg.Passive.EPSkillAttrCheckOp.Eq)
					{
						num = 0;
						continue;
					}
					goto IL_0059;
				case 7:
					if (((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).EnemyAttr != global::Cfg.Passive.EPSkillAttrCheckSource.Dodge)
					{
						num = 5;
						continue;
					}
					goto IL_0050;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).MineAttr.GetHashCode()));
					goto IL_0151;
				case 3:
					num2 ^= ((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).Target.GetHashCode();
					goto IL_017e;
				default:
					num2 = 1;
					if (((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).MineAttr != global::Cfg.Passive.EPSkillAttrCheckSource.Dodge)
					{
						num = 6;
						continue;
					}
					goto IL_0151;
				case 4:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					num2 ^= ((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).EnemyAttr.GetHashCode();
					goto IL_0050;
				case 0:
					{
						num2 ^= ((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).Op.GetHashCode();
						goto IL_0059;
					}
					IL_0059:
					num = 7;
					continue;
					IL_0151:
					num = 2;
					continue;
					IL_0050:
					num = 8;
					continue;
					IL_017e:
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
						goto __obf_state_648_default;
			__obf_state_648_0:
				if (((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).Op != global::Cfg.Passive.EPSkillAttrCheckOp.Eq)
				{
					goto __obf_state_648_4;
				}
				goto IL_0166;
			__obf_state_648_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).EnemyAttr));
				goto IL_0081;
			__obf_state_648_default:
				if (((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).MineAttr != global::Cfg.Passive.EPSkillAttrCheckSource.Dodge)
				{
					goto __obf_state_648_5;
				}
				goto IL_0108;
			__obf_state_648_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).Target));
				goto IL_0171;
			__obf_state_648_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).MineAttr));
				goto IL_0108;
			__obf_state_648_3:
				if (((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).Target != global::Cfg.Passive.EPSkillAttrCheckTarget.EnemyMain)
				{
					goto __obf_state_648_2;
				}
				goto IL_0171;
			__obf_state_648_9:
				if (((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).EnemyAttr != global::Cfg.Passive.EPSkillAttrCheckSource.Dodge)
				{
					goto __obf_state_648_6;
				}
				goto IL_0081;
			__obf_state_648_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).Op));
				goto IL_0166;
			__obf_state_648_7:
				if (_unknownFields != null)
				{
					goto __obf_state_648_8;
				}
				return;
			__obf_state_648_8:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0081:
				goto __obf_state_648_3;
			IL_0171:
				goto __obf_state_648_7;
			IL_0166:
				goto __obf_state_648_9;
			IL_0108:
				goto __obf_state_648_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).MineAttr != global::Cfg.Passive.EPSkillAttrCheckSource.Dodge)
					{
						num = 4;
						continue;
					}
					goto IL_00d3;
				case 1:
					if (((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).Target != global::Cfg.Passive.EPSkillAttrCheckTarget.EnemyMain)
					{
						num = 6;
						continue;
					}
					goto IL_0130;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).Op))));
					goto IL_005c;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).Target));
					goto IL_0130;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).Op != global::Cfg.Passive.EPSkillAttrCheckOp.Eq)
					{
						num = 5;
						continue;
					}
					goto IL_005c;
				case 3:
					if (((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).EnemyAttr != global::Cfg.Passive.EPSkillAttrCheckSource.Dodge)
					{
						num = 2;
						continue;
					}
					goto IL_0064;
				case 9:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).EnemyAttr));
					goto IL_0064;
				case 4:
					{
						num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).MineAttr));
						goto IL_00d3;
					}
					IL_00d3:
					num = 0;
					continue;
					IL_0130:
					num = 9;
					continue;
					IL_0064:
					num = 1;
					continue;
					IL_005c:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PassiveSkillAttrCheckCondition other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_649_default;
			__obf_state_649_8:
				((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).Op = (Cfg.Passive.EPSkillAttrCheckOp)((int)((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(other)).Op);
				goto IL_012f;
			__obf_state_649_1:
				if (((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(other)).EnemyAttr != global::Cfg.Passive.EPSkillAttrCheckSource.Dodge)
				{
					goto __obf_state_649_0;
				}
				goto IL_008f;
			__obf_state_649_5:
				((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).MineAttr = (Cfg.Passive.EPSkillAttrCheckSource)((int)((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(other)).MineAttr);
				goto IL_0055;
			__obf_state_649_3:
				if (((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(other)).Op != global::Cfg.Passive.EPSkillAttrCheckOp.Eq)
				{
					goto __obf_state_649_8;
				}
				goto IL_012f;
			__obf_state_649_default:
				if (((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(other)).MineAttr != global::Cfg.Passive.EPSkillAttrCheckSource.Dodge)
				{
					goto __obf_state_649_5;
				}
				goto IL_0055;
			__obf_state_649_2:
				if (((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(other)).Target != global::Cfg.Passive.EPSkillAttrCheckTarget.EnemyMain)
				{
					goto __obf_state_649_7;
				}
				goto IL_0065;
			__obf_state_649_7:
				((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).Target = (Cfg.Passive.EPSkillAttrCheckTarget)((int)((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(other)).Target);
				goto IL_0065;
			__obf_state_649_0:
				((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).EnemyAttr = (Cfg.Passive.EPSkillAttrCheckSource)((int)((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(other)).EnemyAttr);
				goto IL_008f;
			__obf_state_649_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_012f:
				goto __obf_state_649_1;
			IL_0065:
				goto __obf_state_649_4;
			IL_008f:
				goto __obf_state_649_2;
			IL_0055:
				goto __obf_state_649_3;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 4:
						((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).MineAttr = (Cfg.Passive.EPSkillAttrCheckSource)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 <= (uint)16) ? 9 : 6);
						continue;
					case 10:
						if (num2 != (uint)32)
						{
							goto IL_013a;
						}
						num = 1;
						continue;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).Op = (Cfg.Passive.EPSkillAttrCheckOp)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).EnemyAttr = (Cfg.Passive.EPSkillAttrCheckSource)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						if (num2 == (uint)16)
						{
							num = 7;
							continue;
						}
						goto IL_013a;
					case 9:
						num = ((num2 == (uint)8) ? 4 : 2);
						continue;
					case 6:
						num = ((num2 != (uint)(24)) ? 10 : 5);
						continue;
					case 1:
						{
							((Cfg.Passiveskill.PassiveSkillAttrCheckCondition)(this)).Target = (Cfg.Passive.EPSkillAttrCheckTarget)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
							break;
						}
						IL_013a:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
