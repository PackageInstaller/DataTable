namespace Cfg.Commoncondition
{
	public sealed class AttributeGrade : IMessage<AttributeGrade>, IMessage, IEquatable<AttributeGrade>, IDeepCloneable<AttributeGrade>, IBufferMessage
	{
		private static readonly MessageParser<AttributeGrade> _parser = new MessageParser<AttributeGrade>(() => new AttributeGrade());

		private UnknownFieldSet _unknownFields;

		public const int CharacterCountFieldNumber = 1;

		private int characterCount_;

		public const int AttrTypeFieldNumber = 2;

		private int attrType_;

		public const int AttrGradeFieldNumber = 3;

		private int attrGrade_;

		[DebuggerNonUserCode]
		public static MessageParser<AttributeGrade> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.AttributeGrade.Descriptor;

		[DebuggerNonUserCode]
		public int CharacterCount
		{
			get
			{
				return characterCount_;
			}
			set
			{
				characterCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AttrType
		{
			get
			{
				return attrType_;
			}
			set
			{
				attrType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AttrGrade
		{
			get
			{
				return attrGrade_;
			}
			set
			{
				attrGrade_ = value;
			}
		}

		[DebuggerNonUserCode]
		public AttributeGrade()
		{
		}

		[DebuggerNonUserCode]
		public AttributeGrade(AttributeGrade other)
			: this()
		{
			characterCount_ = other.characterCount_;
			attrType_ = other.attrType_;
			attrGrade_ = other.attrGrade_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AttributeGrade Clone()
		{
			return new AttributeGrade(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.AttributeGrade)(this)).Equals((Cfg.Commoncondition.AttributeGrade)(other as AttributeGrade));
		}

		[DebuggerNonUserCode]
		public bool Equals(AttributeGrade other)
		{
			int num = ((other != null) ? 9 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((Cfg.Commoncondition.AttributeGrade)(this)).AttrGrade != ((Cfg.Commoncondition.AttributeGrade)(other)).AttrGrade) ? 3 : 6);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((((Cfg.Commoncondition.AttributeGrade)(this)).AttrType != ((Cfg.Commoncondition.AttributeGrade)(other)).AttrType) ? 1 : 4);
					break;
				case 9:
					num = ((other == this) ? 8 : 7);
					break;
				case 1:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Commoncondition.AttributeGrade)(this)).CharacterCount == ((Cfg.Commoncondition.AttributeGrade)(other)).CharacterCount) ? 2 : 5);
					break;
				case 3:
					return (byte)(0) != 0;
				case 6:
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
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.AttributeGrade)(this)).AttrGrade.GetHashCode()));
					goto IL_00a1;
				case 6:
					if (((Cfg.Commoncondition.AttributeGrade)(this)).AttrGrade != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00a1;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.AttributeGrade)(this)).AttrType.GetHashCode()));
					goto IL_0031;
				case 5:
					if (((Cfg.Commoncondition.AttributeGrade)(this)).AttrType != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0031;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.AttributeGrade)(this)).CharacterCount != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00b7;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					{
						num2 ^= ((Cfg.Commoncondition.AttributeGrade)(this)).CharacterCount.GetHashCode();
						goto IL_00b7;
					}
					IL_00a1:
					num = 0;
					continue;
					IL_00b7:
					num = 5;
					continue;
					IL_0031:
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
						goto __obf_state_1186_default;
			__obf_state_1186_6:
				if (_unknownFields != null)
				{
					goto __obf_state_1186_2;
				}
				return;
			__obf_state_1186_default:
				if (((Cfg.Commoncondition.AttributeGrade)(this)).CharacterCount != 0)
				{
					goto __obf_state_1186_3;
				}
				goto IL_002e;
			__obf_state_1186_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.AttributeGrade)(this)).AttrType));
				goto IL_0093;
			__obf_state_1186_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.AttributeGrade)(this)).AttrGrade));
				goto IL_0036;
			__obf_state_1186_0:
				if (((Cfg.Commoncondition.AttributeGrade)(this)).AttrGrade != 0)
				{
					goto __obf_state_1186_7;
				}
				goto IL_0036;
			__obf_state_1186_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.AttributeGrade)(this)).CharacterCount));
				goto IL_002e;
			__obf_state_1186_5:
				if (((Cfg.Commoncondition.AttributeGrade)(this)).AttrType != 0)
				{
					goto __obf_state_1186_1;
				}
				goto IL_0093;
			__obf_state_1186_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_002e:
				goto __obf_state_1186_5;
			IL_0036:
				goto __obf_state_1186_6;
			IL_0093:
				goto __obf_state_1186_0;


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
				case 0:
					if (((Cfg.Commoncondition.AttributeGrade)(this)).AttrGrade != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0173;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoncondition.AttributeGrade)(this)).CharacterCount != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00b3;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.AttributeGrade)(this)).CharacterCount))));
					goto IL_00b3;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.AttributeGrade)(this)).AttrType));
					goto IL_009b;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.AttributeGrade)(this)).AttrGrade))))));
					goto IL_0173;
				case 5:
					{
						if (((Cfg.Commoncondition.AttributeGrade)(this)).AttrType != 0)
						{
							num = 2;
							continue;
						}
						goto IL_009b;
					}
					IL_009b:
					num = 0;
					continue;
					IL_0173:
					num = 1;
					continue;
					IL_00b3:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AttributeGrade other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1187_default;
			__obf_state_1187_default:
				if (((Cfg.Commoncondition.AttributeGrade)(other)).CharacterCount != 0)
				{
					goto __obf_state_1187_2;
				}
				goto IL_00b3;
			__obf_state_1187_2:
				((Cfg.Commoncondition.AttributeGrade)(this)).CharacterCount = (((Cfg.Commoncondition.AttributeGrade)(other)).CharacterCount);
				goto IL_00b3;
			__obf_state_1187_3:
				((Cfg.Commoncondition.AttributeGrade)(this)).AttrType = (((Cfg.Commoncondition.AttributeGrade)(other)).AttrType);
				goto IL_00ef;
			__obf_state_1187_4:
				((Cfg.Commoncondition.AttributeGrade)(this)).AttrGrade = (((Cfg.Commoncondition.AttributeGrade)(other)).AttrGrade);
				goto IL_00be;
			__obf_state_1187_0:
				if (((Cfg.Commoncondition.AttributeGrade)(other)).AttrType != 0)
				{
					goto __obf_state_1187_3;
				}
				goto IL_00ef;
			__obf_state_1187_6:
				if (((Cfg.Commoncondition.AttributeGrade)(other)).AttrGrade != 0)
				{
					goto __obf_state_1187_4;
				}
				goto IL_00be;
			__obf_state_1187_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00b3:
				goto __obf_state_1187_0;
			IL_00be:
				goto __obf_state_1187_1;
			IL_00ef:
				goto __obf_state_1187_6;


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
					default:
						num = ((num2 == (uint)8) ? 5 : 4);
						continue;
					case 5:
						((Cfg.Commoncondition.AttributeGrade)(this)).CharacterCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 2:
						((Cfg.Commoncondition.AttributeGrade)(this)).AttrGrade = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 != (uint)(24)) ? 7 : 2);
						continue;
					case 3:
						((Cfg.Commoncondition.AttributeGrade)(this)).AttrType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 != (uint)16) ? 6 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
