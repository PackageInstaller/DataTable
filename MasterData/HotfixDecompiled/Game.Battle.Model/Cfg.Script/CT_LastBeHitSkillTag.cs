namespace Cfg.Script
{
	public sealed class CT_LastBeHitSkillTag : IMessage<CT_LastBeHitSkillTag>, IMessage, IEquatable<CT_LastBeHitSkillTag>, IDeepCloneable<CT_LastBeHitSkillTag>, IBufferMessage
	{
		private static readonly MessageParser<CT_LastBeHitSkillTag> _parser = new MessageParser<CT_LastBeHitSkillTag>(() => new CT_LastBeHitSkillTag());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int SkillTagFieldNumber = 2;

		private global::Cfg.Attackcombo.EComboTag skillTag_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_LastBeHitSkillTag> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[36];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_LastBeHitSkillTag.Descriptor;

		[DebuggerNonUserCode]
		public bool Invert
		{
			get
			{
				return invert_;
			}
			set
			{
				invert_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Attackcombo.EComboTag SkillTag
		{
			get
			{
				return skillTag_;
			}
			set
			{
				skillTag_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CT_LastBeHitSkillTag()
		{
		}

		[DebuggerNonUserCode]
		public CT_LastBeHitSkillTag(CT_LastBeHitSkillTag other)
			: this()
		{
			invert_ = other.invert_;
			skillTag_ = other.skillTag_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_LastBeHitSkillTag Clone()
		{
			return new CT_LastBeHitSkillTag(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_LastBeHitSkillTag)(this)).Equals((Cfg.Script.CT_LastBeHitSkillTag)(other as CT_LastBeHitSkillTag));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_LastBeHitSkillTag other)
		{
			int num = ((other == null) ? 4 : 6);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((Cfg.Script.CT_LastBeHitSkillTag)(this)).Invert == ((Cfg.Script.CT_LastBeHitSkillTag)(other)).Invert) ? 0 : 1);
					break;
				case 0:
					num = ((((Cfg.Script.CT_LastBeHitSkillTag)(this)).SkillTag == ((Cfg.Script.CT_LastBeHitSkillTag)(other)).SkillTag) ? 2 : 7);
					break;
				case 7:
					return (byte)(0) != 0;
				case 6:
					num = ((other == this) ? 3 : 5);
					break;
				case 3:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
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
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_LastBeHitSkillTag)(this)).SkillTag.GetHashCode()));
					goto IL_0079;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_LastBeHitSkillTag)(this)).Invert.GetHashCode()));
					goto IL_008b;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					if (((Cfg.Script.CT_LastBeHitSkillTag)(this)).SkillTag != global::Cfg.Attackcombo.EComboTag.CanbeCounter)
					{
						num = 2;
						continue;
					}
					goto IL_0079;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Script.CT_LastBeHitSkillTag)(this)).Invert)
					{
						num = 5;
						continue;
					}
					goto IL_008b;
				case 0:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_008b:
					num = 4;
					continue;
					IL_0079:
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
						goto __obf_state_522_default;
			__obf_state_522_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_LastBeHitSkillTag)(this)).SkillTag));
				goto IL_007a;
			__obf_state_522_1:
				if (_unknownFields != null)
				{
					goto __obf_state_522_0;
				}
				return;
			__obf_state_522_default:
				if (((Cfg.Script.CT_LastBeHitSkillTag)(this)).Invert)
				{
					goto __obf_state_522_2;
				}
				goto IL_009c;
			__obf_state_522_3:
				if (((Cfg.Script.CT_LastBeHitSkillTag)(this)).SkillTag != global::Cfg.Attackcombo.EComboTag.CanbeCounter)
				{
					goto __obf_state_522_5;
				}
				goto IL_007a;
			__obf_state_522_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_522_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_LastBeHitSkillTag)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
					goto IL_009c;
				}
			IL_007a:
				goto __obf_state_522_1;
			IL_009c:
				goto __obf_state_522_3;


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
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_LastBeHitSkillTag)(this)).SkillTag))));
					goto IL_00b4;
				case 3:
					if (((Cfg.Script.CT_LastBeHitSkillTag)(this)).SkillTag != global::Cfg.Attackcombo.EComboTag.CanbeCounter)
					{
						num = 1;
						continue;
					}
					goto IL_00b4;
				default:
					num2 = 0;
					if (((Cfg.Script.CT_LastBeHitSkillTag)(this)).Invert)
					{
						num = 0;
						continue;
					}
					goto IL_0093;
				case 2:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 0:
					{
						num2 += 2;
						goto IL_0093;
					}
					IL_00b4:
					num = 2;
					continue;
					IL_0093:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_LastBeHitSkillTag other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_523_default;
			__obf_state_523_2:
				((Cfg.Script.CT_LastBeHitSkillTag)(this)).Invert = ((((Cfg.Script.CT_LastBeHitSkillTag)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0058;
			__obf_state_523_default:
				if (((Cfg.Script.CT_LastBeHitSkillTag)(other)).Invert)
				{
					goto __obf_state_523_2;
				}
				goto IL_0058;
			__obf_state_523_0:
				((Cfg.Script.CT_LastBeHitSkillTag)(this)).SkillTag = (Cfg.Attackcombo.EComboTag)((int)((Cfg.Script.CT_LastBeHitSkillTag)(other)).SkillTag);
				goto IL_0027;
			__obf_state_523_4:
				if (((Cfg.Script.CT_LastBeHitSkillTag)(other)).SkillTag != global::Cfg.Attackcombo.EComboTag.CanbeCounter)
				{
					goto __obf_state_523_0;
				}
				goto IL_0027;
			__obf_state_523_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0027:
				goto __obf_state_523_1;
			IL_0058:
				goto __obf_state_523_4;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 2:
						((Cfg.Script.CT_LastBeHitSkillTag)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 5:
						((Cfg.Script.CT_LastBeHitSkillTag)(this)).SkillTag = (Cfg.Attackcombo.EComboTag)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						num = ((num2 != (uint)16) ? 4 : 5);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
