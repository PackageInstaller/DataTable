namespace Cfg.Commoncondition
{
	public sealed class CompleteBubbleLogic : IMessage<CompleteBubbleLogic>, IMessage, IEquatable<CompleteBubbleLogic>, IDeepCloneable<CompleteBubbleLogic>, IBufferMessage
	{
		private static readonly MessageParser<CompleteBubbleLogic> _parser = new MessageParser<CompleteBubbleLogic>(() => new CompleteBubbleLogic());

		private UnknownFieldSet _unknownFields;

		public const int LogicIdFieldNumber = 1;

		private int logicId_;

		[DebuggerNonUserCode]
		public static MessageParser<CompleteBubbleLogic> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[66];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.CompleteBubbleLogic.Descriptor;

		[DebuggerNonUserCode]
		public int LogicId
		{
			get
			{
				return logicId_;
			}
			set
			{
				logicId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CompleteBubbleLogic()
		{
		}

		[DebuggerNonUserCode]
		public CompleteBubbleLogic(CompleteBubbleLogic other)
			: this()
		{
			logicId_ = other.logicId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CompleteBubbleLogic Clone()
		{
			return new CompleteBubbleLogic(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.CompleteBubbleLogic)(this)).Equals((Cfg.Commoncondition.CompleteBubbleLogic)(other as CompleteBubbleLogic));
		}

		[DebuggerNonUserCode]
		public bool Equals(CompleteBubbleLogic other)
		{
			int num = ((other != null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other == this) ? 2 : 1);
					break;
				case 1:
					num = ((((Cfg.Commoncondition.CompleteBubbleLogic)(this)).LogicId != ((Cfg.Commoncondition.CompleteBubbleLogic)(other)).LogicId) ? 3 : 0);
					break;
				case 3:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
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
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CompleteBubbleLogic)(this)).LogicId.GetHashCode()));
					goto IL_0028;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.CompleteBubbleLogic)(this)).LogicId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0028;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0028:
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
						goto __obf_state_1287_default;
			__obf_state_1287_default:
				if (((Cfg.Commoncondition.CompleteBubbleLogic)(this)).LogicId != 0)
				{
					goto __obf_state_1287_2;
				}
				goto IL_0082;
			__obf_state_1287_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CompleteBubbleLogic)(this)).LogicId));
				goto IL_0082;
			__obf_state_1287_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1287_3;
				}
				return;
			__obf_state_1287_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0082:
				goto __obf_state_1287_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CompleteBubbleLogic)(this)).LogicId))));
					goto IL_007f;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((Cfg.Commoncondition.CompleteBubbleLogic)(this)).LogicId != 0)
						{
							num = 1;
							continue;
						}
						goto IL_007f;
					}
					IL_007f:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CompleteBubbleLogic other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1288_default;
			__obf_state_1288_default:
				if (((Cfg.Commoncondition.CompleteBubbleLogic)(other)).LogicId != 0)
				{
					goto __obf_state_1288_0;
				}
				goto IL_0031;
			__obf_state_1288_0:
				((Cfg.Commoncondition.CompleteBubbleLogic)(this)).LogicId = (((Cfg.Commoncondition.CompleteBubbleLogic)(other)).LogicId);
				goto IL_0031;
			__obf_state_1288_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0031:
				goto __obf_state_1288_1;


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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 3:
						((Cfg.Commoncondition.CompleteBubbleLogic)(this)).LogicId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 3 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
