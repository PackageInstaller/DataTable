namespace Cfg.Logiccondition
{
	public sealed class ConditionCultivateDifficulty : IMessage<ConditionCultivateDifficulty>, IMessage, IEquatable<ConditionCultivateDifficulty>, IDeepCloneable<ConditionCultivateDifficulty>, IBufferMessage
	{
		private static readonly MessageParser<ConditionCultivateDifficulty> _parser = new MessageParser<ConditionCultivateDifficulty>(() => new ConditionCultivateDifficulty());

		private UnknownFieldSet _unknownFields;

		public const int MinDifficultyFieldNumber = 1;

		private int minDifficulty_;

		public const int MaxDifficultyFieldNumber = 2;

		private int maxDifficulty_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionCultivateDifficulty> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[21];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionCultivateDifficulty.Descriptor;

		[DebuggerNonUserCode]
		public int MinDifficulty
		{
			get
			{
				return minDifficulty_;
			}
			set
			{
				minDifficulty_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxDifficulty
		{
			get
			{
				return maxDifficulty_;
			}
			set
			{
				maxDifficulty_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ConditionCultivateDifficulty()
		{
		}

		[DebuggerNonUserCode]
		public ConditionCultivateDifficulty(ConditionCultivateDifficulty other)
			: this()
		{
			minDifficulty_ = other.minDifficulty_;
			maxDifficulty_ = other.maxDifficulty_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionCultivateDifficulty Clone()
		{
			return new ConditionCultivateDifficulty(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionCultivateDifficulty)(this)).Equals((Cfg.Logiccondition.ConditionCultivateDifficulty)(other as ConditionCultivateDifficulty));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionCultivateDifficulty other)
		{
			int num = ((other != null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 3:
					num = ((other == this) ? 0 : 1);
					break;
				case 1:
					num = ((((Cfg.Logiccondition.ConditionCultivateDifficulty)(this)).MinDifficulty == ((Cfg.Logiccondition.ConditionCultivateDifficulty)(other)).MinDifficulty) ? 7 : 6);
					break;
				case 2:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Logiccondition.ConditionCultivateDifficulty)(this)).MaxDifficulty != ((Cfg.Logiccondition.ConditionCultivateDifficulty)(other)).MaxDifficulty) ? 2 : 4);
					break;
				case 0:
					return (byte)(1) != 0;
				case 4:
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
				case 1:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Logiccondition.ConditionCultivateDifficulty)(this)).MinDifficulty != 0)
					{
						num = 0;
						continue;
					}
					goto IL_009a;
				case 5:
					num2 ^= ((Cfg.Logiccondition.ConditionCultivateDifficulty)(this)).MaxDifficulty.GetHashCode();
					goto IL_006f;
				case 3:
					if (((Cfg.Logiccondition.ConditionCultivateDifficulty)(this)).MaxDifficulty != 0)
					{
						num = 5;
						continue;
					}
					goto IL_006f;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					{
						num2 ^= ((Cfg.Logiccondition.ConditionCultivateDifficulty)(this)).MinDifficulty.GetHashCode();
						goto IL_009a;
					}
					IL_009a:
					num = 3;
					continue;
					IL_006f:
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
						goto __obf_state_767_default;
			__obf_state_767_4:
				if (((Cfg.Logiccondition.ConditionCultivateDifficulty)(this)).MaxDifficulty != 0)
				{
					goto __obf_state_767_0;
				}
				goto IL_008b;
			__obf_state_767_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionCultivateDifficulty)(this)).MaxDifficulty));
				goto IL_008b;
			__obf_state_767_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_767_default:
				if (((Cfg.Logiccondition.ConditionCultivateDifficulty)(this)).MinDifficulty != 0)
				{
					goto __obf_state_767_5;
				}
				goto IL_0080;
			__obf_state_767_3:
				if (_unknownFields != null)
				{
					goto __obf_state_767_2;
				}
				return;
			__obf_state_767_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionCultivateDifficulty)(this)).MinDifficulty));
					goto IL_0080;
				}
			IL_008b:
				goto __obf_state_767_3;
			IL_0080:
				goto __obf_state_767_4;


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
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionCultivateDifficulty)(this)).MaxDifficulty));
					goto IL_0026;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Logiccondition.ConditionCultivateDifficulty)(this)).MinDifficulty != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0090;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionCultivateDifficulty)(this)).MinDifficulty));
					goto IL_0090;
				case 3:
					if (((Cfg.Logiccondition.ConditionCultivateDifficulty)(this)).MaxDifficulty != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0026;
				case 2:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0026:
					num = 1;
					continue;
					IL_0090:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionCultivateDifficulty other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_768_default;
			__obf_state_768_default:
				if (((Cfg.Logiccondition.ConditionCultivateDifficulty)(other)).MinDifficulty != 0)
				{
					goto __obf_state_768_4;
				}
				goto IL_004a;
			__obf_state_768_2:
				((Cfg.Logiccondition.ConditionCultivateDifficulty)(this)).MaxDifficulty = (((Cfg.Logiccondition.ConditionCultivateDifficulty)(other)).MaxDifficulty);
				goto IL_003d;
			__obf_state_768_4:
				((Cfg.Logiccondition.ConditionCultivateDifficulty)(this)).MinDifficulty = (((Cfg.Logiccondition.ConditionCultivateDifficulty)(other)).MinDifficulty);
				goto IL_004a;
			__obf_state_768_0:
				if (((Cfg.Logiccondition.ConditionCultivateDifficulty)(other)).MaxDifficulty != 0)
				{
					goto __obf_state_768_2;
				}
				goto IL_003d;
			__obf_state_768_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004a:
				goto __obf_state_768_0;
			IL_003d:
				goto __obf_state_768_3;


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
					case 2:
						((Cfg.Logiccondition.ConditionCultivateDifficulty)(this)).MaxDifficulty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((Cfg.Logiccondition.ConditionCultivateDifficulty)(this)).MinDifficulty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 == (uint)8) ? 0 : 4);
						continue;
					case 4:
						num = ((num2 != (uint)16) ? 5 : 2);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
