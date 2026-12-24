namespace Cfg.Passiveskill
{
	public sealed class PassiveSkill : IMessage<PassiveSkill>, IMessage, IEquatable<PassiveSkill>, IDeepCloneable<PassiveSkill>, IBufferMessage
	{
		public enum ValueOneofCase
		{
			None = 0,
			ScenePassiveSkill = 3,
			NormalPassiveSkill = 1,
			CharacterPassiveSkill = 4,
			TacticPassiveSkill = 2
		}

		private static readonly MessageParser<PassiveSkill> _parser = new MessageParser<PassiveSkill>(() => new PassiveSkill());

		private UnknownFieldSet _unknownFields;

		public const int ScenePassiveSkillFieldNumber = 3;

		public const int NormalPassiveSkillFieldNumber = 1;

		public const int CharacterPassiveSkillFieldNumber = 4;

		public const int TacticPassiveSkillFieldNumber = 2;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<PassiveSkill> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPassiveskillReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Passiveskill.PassiveSkill.Descriptor;

		[DebuggerNonUserCode]
		public ScenePassiveSkill ScenePassiveSkill
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)3)
						{
							return null;
						}
						break;
					case 0:
						return (ScenePassiveSkill)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				PassiveSkill passiveSkill3 = default;
				PassiveSkill passiveSkill = default;
				int num2 = default;
				while (true)
				{
					PassiveSkill passiveSkill2;
					int num3;
					switch (num)
					{
					case 2:
						passiveSkill2 = passiveSkill3;
						num3 = 0;
						goto IL_005b;
					case 1:
						passiveSkill2 = passiveSkill3;
						num3 = 3;
						goto IL_005b;
					case 0:
						{
							passiveSkill.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						passiveSkill = passiveSkill2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						passiveSkill3 = this;
						num = 1;
					}
					else
					{
						passiveSkill3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public NormalPassiveSkill NormalPassiveSkill
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							return null;
						}
						break;
					case 0:
						return (NormalPassiveSkill)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				PassiveSkill passiveSkill3 = default;
				PassiveSkill passiveSkill = default;
				int num2 = default;
				while (true)
				{
					PassiveSkill passiveSkill2;
					int num3;
					switch (num)
					{
					case 0:
						passiveSkill2 = passiveSkill3;
						num3 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_006a;
					case 1:
						passiveSkill2 = passiveSkill3;
						num3 = 0;
						goto IL_006a;
					case 3:
						{
							passiveSkill.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						passiveSkill = passiveSkill2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						passiveSkill3 = this;
						num = 0;
					}
					else
					{
						passiveSkill3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CharacterPassiveSkill CharacterPassiveSkill
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(4))
						{
							return null;
						}
						break;
					case 0:
						return (CharacterPassiveSkill)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				PassiveSkill passiveSkill3 = default;
				PassiveSkill passiveSkill = default;
				int num2 = default;
				while (true)
				{
					PassiveSkill passiveSkill2;
					int num3;
					switch (num)
					{
					case 2:
						passiveSkill2 = passiveSkill3;
						num3 = 4;
						goto IL_0061;
					case 0:
						passiveSkill2 = passiveSkill3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							passiveSkill.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						passiveSkill = passiveSkill2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						passiveSkill3 = this;
						num = 2;
					}
					else
					{
						passiveSkill3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TacticPassiveSkill TacticPassiveSkill
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)2)
						{
							return null;
						}
						break;
					case 0:
						return (TacticPassiveSkill)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				PassiveSkill passiveSkill3 = default;
				PassiveSkill passiveSkill = default;
				int num2 = default;
				while (true)
				{
					PassiveSkill passiveSkill2;
					int num3;
					switch (num)
					{
					case 3:
						passiveSkill2 = passiveSkill3;
						num3 = 2;
						goto IL_005b;
					case 2:
						passiveSkill2 = passiveSkill3;
						num3 = 0;
						goto IL_005b;
					case 0:
						{
							passiveSkill.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						passiveSkill = passiveSkill2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						passiveSkill3 = this;
						num = 3;
					}
					else
					{
						passiveSkill3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public PassiveSkill()
		{
		}

		[DebuggerNonUserCode]
		public PassiveSkill(PassiveSkill other)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Cfg.Passiveskill.PassiveSkill)(this)).NormalPassiveSkill = (Cfg.Passiveskill.NormalPassiveSkill)(((Cfg.Passiveskill.NormalPassiveSkill)(((Cfg.Passiveskill.PassiveSkill)(other)).NormalPassiveSkill)).Clone());
					goto IL_0105;
				case 0:
					((Cfg.Passiveskill.PassiveSkill)(this)).ScenePassiveSkill = (Cfg.Passiveskill.ScenePassiveSkill)(((Cfg.Passiveskill.ScenePassiveSkill)(((Cfg.Passiveskill.PassiveSkill)(other)).ScenePassiveSkill)).Clone());
					goto IL_0105;
				case 4:
					((Cfg.Passiveskill.PassiveSkill)(this)).CharacterPassiveSkill = (Cfg.Passiveskill.CharacterPassiveSkill)(((Cfg.Passiveskill.CharacterPassiveSkill)(((Cfg.Passiveskill.PassiveSkill)(other)).CharacterPassiveSkill)).Clone());
					goto IL_0105;
				default:
				{
					this..ctor();
					ValueOneofCase valueOneofCase = ((Cfg.Passiveskill.PassiveSkill)(other)).ValueCase;
					switch (ExprUtility.Subtract(((int)valueOneofCase), (1)))
					{
					case 1:
						num = 2;
						goto end_IL_0007;
					case 2:
						num = 0;
						goto end_IL_0007;
					case 3:
						num = 4;
						goto end_IL_0007;
					case 0:
						num = 1;
						goto end_IL_0007;
					}
					goto IL_0105;
				}
				case 2:
					((Cfg.Passiveskill.PassiveSkill)(this)).TacticPassiveSkill = (Cfg.Passiveskill.TacticPassiveSkill)(((Cfg.Passiveskill.TacticPassiveSkill)(((Cfg.Passiveskill.PassiveSkill)(other)).TacticPassiveSkill)).Clone());
					goto IL_0105;
				case 5:
					{
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0105:
					num = 5;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public PassiveSkill Clone()
		{
			return new PassiveSkill(this);
		}

		[DebuggerNonUserCode]
		public void ClearValue()
		{
			valueCase_ = (ValueOneofCase)(0);
			value_ = null;
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Passiveskill.PassiveSkill)(this)).Equals((Cfg.Passiveskill.PassiveSkill)(other as PassiveSkill));
		}

		[DebuggerNonUserCode]
		public bool Equals(PassiveSkill other)
		{
			int num = ((other != null) ? 5 : 8);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!object.Equals(((Cfg.Passiveskill.PassiveSkill)(this)).TacticPassiveSkill, ((Cfg.Passiveskill.PassiveSkill)(other)).TacticPassiveSkill)) ? 12 : 13);
					break;
				case 2:
					num = (object.Equals(((Cfg.Passiveskill.PassiveSkill)(this)).CharacterPassiveSkill, ((Cfg.Passiveskill.PassiveSkill)(other)).CharacterPassiveSkill) ? 0 : 1);
					break;
				case 13:
					num = ((((Cfg.Passiveskill.PassiveSkill)(this)).ValueCase != ((Cfg.Passiveskill.PassiveSkill)(other)).ValueCase) ? 6 : 7);
					break;
				case 11:
					num = (object.Equals(((Cfg.Passiveskill.PassiveSkill)(this)).NormalPassiveSkill, ((Cfg.Passiveskill.PassiveSkill)(other)).NormalPassiveSkill) ? 2 : 10);
					break;
				case 12:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 3 : 4);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((!object.Equals(((Cfg.Passiveskill.PassiveSkill)(this)).ScenePassiveSkill, ((Cfg.Passiveskill.PassiveSkill)(other)).ScenePassiveSkill)) ? 9 : 11);
					break;
				case 3:
					return (byte)(1) != 0;
				case 7:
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
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.PassiveSkill)(this)).NormalPassiveSkill.GetHashCode()));
					goto IL_0055;
				case 7:
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 3;
						continue;
					}
					goto IL_0055;
				case 4:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 5;
						continue;
					}
					goto IL_00ae;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 8;
						continue;
					}
					goto IL_00b9;
				case 1:
					num2 ^= ((Cfg.Passiveskill.PassiveSkill)(this)).TacticPassiveSkill.GetHashCode();
					goto IL_0117;
				case 0:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 1;
						continue;
					}
					goto IL_0117;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.PassiveSkill)(this)).CharacterPassiveSkill.GetHashCode()));
					goto IL_00ae;
				case 8:
					num2 ^= ((Cfg.Passiveskill.PassiveSkill)(this)).ScenePassiveSkill.GetHashCode();
					goto IL_00b9;
				case 6:
					{
						num2 ^= (int)valueCase_;
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0117:
					num = 6;
					continue;
					IL_00b9:
					num = 7;
					continue;
					IL_0055:
					num = 4;
					continue;
					IL_00ae:
					num = 0;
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
						goto __obf_state_647_default;
			__obf_state_647_default:
				if (valueCase_ == (ValueOneofCase)(1))
				{
					goto __obf_state_647_6;
				}
				goto IL_0072;
			__obf_state_647_2:
				if (valueCase_ == (ValueOneofCase)3)
				{
					goto __obf_state_647_8;
				}
				goto IL_00e5;
			__obf_state_647_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Passiveskill.PassiveSkill)(this)).NormalPassiveSkill));
				goto IL_0072;
			__obf_state_647_4:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
				{
					goto __obf_state_647_0;
				}
				goto IL_00da;
			__obf_state_647_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Passiveskill.PassiveSkill)(this)).ScenePassiveSkill));
				goto IL_00e5;
			__obf_state_647_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Passiveskill.PassiveSkill)(this)).TacticPassiveSkill));
				goto IL_0036;
			__obf_state_647_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_647_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Passiveskill.PassiveSkill)(this)).CharacterPassiveSkill));
				goto IL_00da;
			__obf_state_647_9:
				if (valueCase_ == (ValueOneofCase)2)
				{
					goto __obf_state_647_5;
				}
				goto IL_0036;
			__obf_state_647_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_647_7;
					}
					return;
				}
			IL_0072:
				goto __obf_state_647_9;
			IL_00e5:
				goto __obf_state_647_4;
			IL_0036:
				goto __obf_state_647_2;
			IL_00da:
				goto __obf_state_647_3;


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
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Passiveskill.PassiveSkill)(this)).CharacterPassiveSkill))))));
					goto IL_0041;
				case 8:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 1;
						continue;
					}
					goto IL_00d9;
				case 9:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Passiveskill.PassiveSkill)(this)).NormalPassiveSkill));
					goto IL_00be;
				case 4:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 5;
						continue;
					}
					goto IL_00be;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Passiveskill.PassiveSkill)(this)).TacticPassiveSkill));
					goto IL_00d9;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Passiveskill.PassiveSkill)(this)).ScenePassiveSkill))));
					goto IL_018e;
				case 0:
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 3;
						continue;
					}
					goto IL_0041;
				default:
					{
						num2 = 0;
						if (valueCase_ == (ValueOneofCase)3)
						{
							num = 2;
							continue;
						}
						goto IL_018e;
					}
					IL_0041:
					num = 7;
					continue;
					IL_00d9:
					num = 9;
					continue;
					IL_018e:
					num = 4;
					continue;
					IL_00be:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PassiveSkill other)
		{
			if (other == null)
			{
				return;
			}
			int num = 13;
			while (true)
			{
				switch (num)
				{
				case 5:
					((Cfg.Passiveskill.PassiveSkill)(this)).NormalPassiveSkill = (Cfg.Passiveskill.NormalPassiveSkill)(new NormalPassiveSkill());
					goto IL_00d4;
				case 11:
					if (((Cfg.Passiveskill.PassiveSkill)(this)).CharacterPassiveSkill == null)
					{
						num = 10;
						break;
					}
					goto IL_010b;
				case 12:
					((Cfg.Passiveskill.CharacterPassiveSkill)(((Cfg.Passiveskill.PassiveSkill)(this)).CharacterPassiveSkill)).MergeFrom((Cfg.Passiveskill.CharacterPassiveSkill)(((Cfg.Passiveskill.PassiveSkill)(other)).CharacterPassiveSkill));
					goto IL_0242;
				case 7:
					((Cfg.Passiveskill.TacticPassiveSkill)(((Cfg.Passiveskill.PassiveSkill)(this)).TacticPassiveSkill)).MergeFrom((Cfg.Passiveskill.TacticPassiveSkill)(((Cfg.Passiveskill.PassiveSkill)(other)).TacticPassiveSkill));
					goto IL_0242;
				case 1:
					((Cfg.Passiveskill.PassiveSkill)(this)).ScenePassiveSkill = (Cfg.Passiveskill.ScenePassiveSkill)(new ScenePassiveSkill());
					goto IL_004b;
				case 8:
					if (((Cfg.Passiveskill.PassiveSkill)(this)).TacticPassiveSkill == null)
					{
						num = 3;
						break;
					}
					goto IL_015f;
				case 4:
					((Cfg.Passiveskill.ScenePassiveSkill)(((Cfg.Passiveskill.PassiveSkill)(this)).ScenePassiveSkill)).MergeFrom((Cfg.Passiveskill.ScenePassiveSkill)(((Cfg.Passiveskill.PassiveSkill)(other)).ScenePassiveSkill));
					goto IL_0242;
				case 0:
					if (((Cfg.Passiveskill.PassiveSkill)(this)).ScenePassiveSkill == null)
					{
						num = 1;
						break;
					}
					goto IL_004b;
				case 3:
					((Cfg.Passiveskill.PassiveSkill)(this)).TacticPassiveSkill = (Cfg.Passiveskill.TacticPassiveSkill)(new TacticPassiveSkill());
					goto IL_015f;
				case 10:
					((Cfg.Passiveskill.PassiveSkill)(this)).CharacterPassiveSkill = (Cfg.Passiveskill.CharacterPassiveSkill)(new CharacterPassiveSkill());
					goto IL_010b;
				case 6:
					if (((Cfg.Passiveskill.PassiveSkill)(this)).NormalPassiveSkill == null)
					{
						num = 5;
						break;
					}
					goto IL_00d4;
				case 9:
					((Cfg.Passiveskill.NormalPassiveSkill)(((Cfg.Passiveskill.PassiveSkill)(this)).NormalPassiveSkill)).MergeFrom((Cfg.Passiveskill.NormalPassiveSkill)(((Cfg.Passiveskill.PassiveSkill)(other)).NormalPassiveSkill));
					goto IL_0242;
				default:
				{
					ValueOneofCase valueOneofCase = ((Cfg.Passiveskill.PassiveSkill)(other)).ValueCase;
					switch (ExprUtility.Subtract(((int)valueOneofCase), (1)))
					{
					case 3:
						num = 11;
						goto end_IL_0009;
					case 0:
						num = 6;
						goto end_IL_0009;
					case 1:
						num = 8;
						goto end_IL_0009;
					case 2:
						num = 0;
						goto end_IL_0009;
					}
					goto IL_0242;
				}
				case 2:
					{
						_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00d4:
					num = 9;
					break;
					IL_010b:
					num = 12;
					break;
					IL_015f:
					num = 7;
					break;
					IL_004b:
					num = 4;
					break;
					IL_0242:
					num = 2;
					break;
					end_IL_0009:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			NormalPassiveSkill normalPassiveSkill = default;
			TacticPassiveSkill tacticPassiveSkill = default;
			ScenePassiveSkill scenePassiveSkill = default;
			uint num2 = default;
			CharacterPassiveSkill characterPassiveSkill = default;
			while (true)
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(normalPassiveSkill));
						((Cfg.Passiveskill.PassiveSkill)(this)).NormalPassiveSkill = (Cfg.Passiveskill.NormalPassiveSkill)(normalPassiveSkill);
						break;
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(tacticPassiveSkill));
						((Cfg.Passiveskill.PassiveSkill)(this)).TacticPassiveSkill = (Cfg.Passiveskill.TacticPassiveSkill)(tacticPassiveSkill);
						break;
					case 10:
						scenePassiveSkill = new ScenePassiveSkill();
						if (valueCase_ == (ValueOneofCase)3)
						{
							num = 13;
							continue;
						}
						goto IL_00ef;
					case 13:
						((Cfg.Passiveskill.ScenePassiveSkill)(scenePassiveSkill)).MergeFrom((Cfg.Passiveskill.ScenePassiveSkill)(((Cfg.Passiveskill.PassiveSkill)(this)).ScenePassiveSkill));
						goto IL_00ef;
					case 5:
						if (num2 == (uint)34)
						{
							num = 0;
							continue;
						}
						goto IL_01f9;
					case 16:
						((Cfg.Passiveskill.CharacterPassiveSkill)(characterPassiveSkill)).MergeFrom((Cfg.Passiveskill.CharacterPassiveSkill)(((Cfg.Passiveskill.PassiveSkill)(this)).CharacterPassiveSkill));
						goto IL_0205;
					case 9:
						((Cfg.Passiveskill.NormalPassiveSkill)(normalPassiveSkill)).MergeFrom((Cfg.Passiveskill.NormalPassiveSkill)(((Cfg.Passiveskill.PassiveSkill)(this)).NormalPassiveSkill));
						goto IL_0114;
					case 18:
						tacticPassiveSkill = new TacticPassiveSkill();
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 7;
							continue;
						}
						goto IL_0189;
					case 15:
						if (num2 != (uint)18)
						{
							goto IL_01f9;
						}
						num = 18;
						continue;
					case 12:
						normalPassiveSkill = new NormalPassiveSkill();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 9;
							continue;
						}
						goto IL_0114;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						num = ((num2 == (uint)(10)) ? 12 : 15);
						continue;
					case 0:
						characterPassiveSkill = new CharacterPassiveSkill();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
						{
							num = 16;
							continue;
						}
						goto IL_0205;
					case 14:
						num = ((num2 != (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 5 : 10);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 17;
							continue;
						}
						return;
					default:
						num = ((num2 > (uint)18) ? 14 : 2);
						continue;
					case 11:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(characterPassiveSkill));
						((Cfg.Passiveskill.PassiveSkill)(this)).CharacterPassiveSkill = (Cfg.Passiveskill.CharacterPassiveSkill)(characterPassiveSkill);
						break;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(scenePassiveSkill));
						((Cfg.Passiveskill.PassiveSkill)(this)).ScenePassiveSkill = (Cfg.Passiveskill.ScenePassiveSkill)(scenePassiveSkill);
						break;
					case 7:
						{
							((Cfg.Passiveskill.TacticPassiveSkill)(tacticPassiveSkill)).MergeFrom((Cfg.Passiveskill.TacticPassiveSkill)(((Cfg.Passiveskill.PassiveSkill)(this)).TacticPassiveSkill));
							goto IL_0189;
						}
						IL_0114:
						num = 3;
						continue;
						IL_0205:
						num = 11;
						continue;
						IL_01f9:
						num = 8;
						continue;
						IL_00ef:
						num = 1;
						continue;
						IL_0189:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
