namespace Cfg.Script
{
	public sealed class AT_AddStarBySpecialSlot : IMessage<AT_AddStarBySpecialSlot>, IMessage, IEquatable<AT_AddStarBySpecialSlot>, IDeepCloneable<AT_AddStarBySpecialSlot>, IBufferMessage
	{
		private static readonly MessageParser<AT_AddStarBySpecialSlot> _parser = new MessageParser<AT_AddStarBySpecialSlot>(() => new AT_AddStarBySpecialSlot());

		private UnknownFieldSet _unknownFields;

		public const int AddStarFieldNumber = 1;

		private int addStar_;

		[DebuggerNonUserCode]
		public static MessageParser<AT_AddStarBySpecialSlot> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[13];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.AT_AddStarBySpecialSlot.Descriptor;

		[DebuggerNonUserCode]
		public int AddStar
		{
			get
			{
				return addStar_;
			}
			set
			{
				addStar_ = value;
			}
		}

		[DebuggerNonUserCode]
		public AT_AddStarBySpecialSlot()
		{
		}

		[DebuggerNonUserCode]
		public AT_AddStarBySpecialSlot(AT_AddStarBySpecialSlot other)
			: this()
		{
			addStar_ = other.addStar_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AT_AddStarBySpecialSlot Clone()
		{
			return new AT_AddStarBySpecialSlot(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.AT_AddStarBySpecialSlot)(this)).Equals((Cfg.Script.AT_AddStarBySpecialSlot)(other as AT_AddStarBySpecialSlot));
		}

		[DebuggerNonUserCode]
		public bool Equals(AT_AddStarBySpecialSlot other)
		{
			int num = ((other != null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((Cfg.Script.AT_AddStarBySpecialSlot)(this)).AddStar == ((Cfg.Script.AT_AddStarBySpecialSlot)(other)).AddStar) ? 0 : 4);
					break;
				case 4:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = ((other == this) ? 3 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Script.AT_AddStarBySpecialSlot)(this)).AddStar != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0052;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.AT_AddStarBySpecialSlot)(this)).AddStar.GetHashCode()));
					goto IL_0052;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0052:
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
						goto __obf_state_477_default;
			__obf_state_477_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.AT_AddStarBySpecialSlot)(this)).AddStar));
				goto IL_0080;
			__obf_state_477_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_477_default:
				if (((Cfg.Script.AT_AddStarBySpecialSlot)(this)).AddStar != 0)
				{
					goto __obf_state_477_0;
				}
				goto IL_0080;
			__obf_state_477_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_477_2;
					}
					return;
				}
			IL_0080:
				goto __obf_state_477_3;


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
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Script.AT_AddStarBySpecialSlot)(this)).AddStar))));
					goto IL_0040;
				default:
					{
						num2 = 0;
						if (((Cfg.Script.AT_AddStarBySpecialSlot)(this)).AddStar != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0040;
					}
					IL_0040:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AT_AddStarBySpecialSlot other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_478_default;
			__obf_state_478_2:
				((Cfg.Script.AT_AddStarBySpecialSlot)(this)).AddStar = (((Cfg.Script.AT_AddStarBySpecialSlot)(other)).AddStar);
				goto IL_0051;
			__obf_state_478_default:
				if (((Cfg.Script.AT_AddStarBySpecialSlot)(other)).AddStar != 0)
				{
					goto __obf_state_478_2;
				}
				goto IL_0051;
			__obf_state_478_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0051:
				goto __obf_state_478_1;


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
						num = ((num2 != (uint)8) ? 3 : 1);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((Cfg.Script.AT_AddStarBySpecialSlot)(this)).AddStar = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
