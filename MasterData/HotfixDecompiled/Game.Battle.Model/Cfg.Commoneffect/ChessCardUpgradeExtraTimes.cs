namespace Cfg.Commoneffect
{
	public sealed class ChessCardUpgradeExtraTimes : IMessage<ChessCardUpgradeExtraTimes>, IMessage, IEquatable<ChessCardUpgradeExtraTimes>, IDeepCloneable<ChessCardUpgradeExtraTimes>, IBufferMessage
	{
		private static readonly MessageParser<ChessCardUpgradeExtraTimes> _parser = new MessageParser<ChessCardUpgradeExtraTimes>(() => new ChessCardUpgradeExtraTimes());

		private UnknownFieldSet _unknownFields;

		public const int ExtraCountFieldNumber = 1;

		private int extraCount_;

		[DebuggerNonUserCode]
		public static MessageParser<ChessCardUpgradeExtraTimes> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[76];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.ChessCardUpgradeExtraTimes.Descriptor;

		[DebuggerNonUserCode]
		public int ExtraCount
		{
			get
			{
				return extraCount_;
			}
			set
			{
				extraCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ChessCardUpgradeExtraTimes()
		{
		}

		[DebuggerNonUserCode]
		public ChessCardUpgradeExtraTimes(ChessCardUpgradeExtraTimes other)
			: this()
		{
			extraCount_ = other.extraCount_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ChessCardUpgradeExtraTimes Clone()
		{
			return new ChessCardUpgradeExtraTimes(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.ChessCardUpgradeExtraTimes)(this)).Equals((Cfg.Commoneffect.ChessCardUpgradeExtraTimes)(other as ChessCardUpgradeExtraTimes));
		}

		[DebuggerNonUserCode]
		public bool Equals(ChessCardUpgradeExtraTimes other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(1) != 0;
				case 4:
					num = ((((Cfg.Commoneffect.ChessCardUpgradeExtraTimes)(this)).ExtraCount != ((Cfg.Commoneffect.ChessCardUpgradeExtraTimes)(other)).ExtraCount) ? 2 : 1);
					break;
				case 3:
					num = ((other == this) ? 5 : 4);
					break;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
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
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.ChessCardUpgradeExtraTimes)(this)).ExtraCount != 0)
					{
						num = 0;
						continue;
					}
					goto IL_006a;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.ChessCardUpgradeExtraTimes)(this)).ExtraCount.GetHashCode()));
					goto IL_006a;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_006a:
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
						goto __obf_state_1166_default;
			__obf_state_1166_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.ChessCardUpgradeExtraTimes)(this)).ExtraCount));
				goto IL_001e;
			__obf_state_1166_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1166_1;
				}
				return;
			__obf_state_1166_default:
				if (((Cfg.Commoneffect.ChessCardUpgradeExtraTimes)(this)).ExtraCount != 0)
				{
					goto __obf_state_1166_2;
				}
				goto IL_001e;
			__obf_state_1166_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_001e:
				goto __obf_state_1166_0;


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
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoneffect.ChessCardUpgradeExtraTimes)(this)).ExtraCount != 0)
					{
						num = 0;
						continue;
					}
					goto IL_003f;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.ChessCardUpgradeExtraTimes)(this)).ExtraCount));
						goto IL_003f;
					}
					IL_003f:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ChessCardUpgradeExtraTimes other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1167_default;
			__obf_state_1167_default:
				if (((Cfg.Commoneffect.ChessCardUpgradeExtraTimes)(other)).ExtraCount != 0)
				{
					goto __obf_state_1167_2;
				}
				goto IL_0024;
			__obf_state_1167_2:
				((Cfg.Commoneffect.ChessCardUpgradeExtraTimes)(this)).ExtraCount = (((Cfg.Commoneffect.ChessCardUpgradeExtraTimes)(other)).ExtraCount);
				goto IL_0024;
			__obf_state_1167_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_1167_0;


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
						((Cfg.Commoneffect.ChessCardUpgradeExtraTimes)(this)).ExtraCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 2);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
