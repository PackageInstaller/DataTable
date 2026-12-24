namespace Cfg.Commoncondition
{
	public sealed class CellBoxActivation : IMessage<CellBoxActivation>, IMessage, IEquatable<CellBoxActivation>, IDeepCloneable<CellBoxActivation>, IBufferMessage
	{
		private static readonly MessageParser<CellBoxActivation> _parser = new MessageParser<CellBoxActivation>(() => new CellBoxActivation());

		private UnknownFieldSet _unknownFields;

		public const int NumFieldNumber = 1;

		private int num_;

		[DebuggerNonUserCode]
		public static MessageParser<CellBoxActivation> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[ExprUtility.Add((-201418147), (201418157))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.CellBoxActivation.Descriptor;

		[DebuggerNonUserCode]
		public int Num
		{
			get
			{
				return num_;
			}
			set
			{
				num_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CellBoxActivation()
		{
		}

		[DebuggerNonUserCode]
		public CellBoxActivation(CellBoxActivation other)
			: this()
		{
			num_ = other.num_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CellBoxActivation Clone()
		{
			return new CellBoxActivation(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.CellBoxActivation)(this)).Equals((Cfg.Commoncondition.CellBoxActivation)(other as CellBoxActivation));
		}

		[DebuggerNonUserCode]
		public bool Equals(CellBoxActivation other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((other == this) ? 4 : 5);
					break;
				case 5:
					num = ((((Cfg.Commoncondition.CellBoxActivation)(this)).Num != ((Cfg.Commoncondition.CellBoxActivation)(other)).Num) ? 1 : 2);
					break;
				case 4:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CellBoxActivation)(this)).Num.GetHashCode()));
					goto IL_0057;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.CellBoxActivation)(this)).Num != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0057;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0057:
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
						goto __obf_state_1195_default;
			__obf_state_1195_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CellBoxActivation)(this)).Num));
				goto IL_0078;
			__obf_state_1195_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1195_default:
				if (((Cfg.Commoncondition.CellBoxActivation)(this)).Num != 0)
				{
					goto __obf_state_1195_3;
				}
				goto IL_0078;
			__obf_state_1195_0:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1195_1;
					}
					return;
				}
			IL_0078:
				goto __obf_state_1195_0;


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
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CellBoxActivation)(this)).Num))));
					goto IL_00ae;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.CellBoxActivation)(this)).Num != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00ae;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00ae:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CellBoxActivation other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1196_default;
			__obf_state_1196_2:
				((Cfg.Commoncondition.CellBoxActivation)(this)).Num = (((Cfg.Commoncondition.CellBoxActivation)(other)).Num);
				goto IL_0025;
			__obf_state_1196_default:
				if (((Cfg.Commoncondition.CellBoxActivation)(other)).Num != 0)
				{
					goto __obf_state_1196_2;
				}
				goto IL_0025;
			__obf_state_1196_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0025:
				goto __obf_state_1196_1;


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
						num = ((num2 != (uint)8) ? 1 : 2);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						((Cfg.Commoncondition.CellBoxActivation)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
