namespace Cfg.Buff
{
	public sealed class BuffGraph : IMessage<BuffGraph>, IMessage, IEquatable<BuffGraph>, IDeepCloneable<BuffGraph>, IBufferMessage
	{
		private static readonly MessageParser<BuffGraph> _parser = new MessageParser<BuffGraph>(() => new BuffGraph());

		private UnknownFieldSet _unknownFields;

		public const int GraphIdFieldNumber = 1;

		private int graphId_;

		public const int ArgsFieldNumber = 2;

		private static readonly FieldCodec<global::Cfg.Common.BParam> _repeated_args_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<Cfg.Common.BParam>)(Cfg.Common.BParam.Parser));

		private readonly RepeatedField<global::Cfg.Common.BParam> args_ = new RepeatedField<global::Cfg.Common.BParam>();

		[DebuggerNonUserCode]
		public static MessageParser<BuffGraph> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgBuffReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Buff.BuffGraph.Descriptor;

		[DebuggerNonUserCode]
		public int GraphId
		{
			get
			{
				return graphId_;
			}
			set
			{
				graphId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Common.BParam> Args => args_;

		[DebuggerNonUserCode]
		public BuffGraph()
		{
		}

		[DebuggerNonUserCode]
		public BuffGraph(BuffGraph other)
			: this()
		{
			graphId_ = other.graphId_;
			args_ = ((RepeatedField<Cfg.Common.BParam>)(other.args_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BuffGraph Clone()
		{
			return new BuffGraph(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Buff.BuffGraph)(this)).Equals((Cfg.Buff.BuffGraph)(other as BuffGraph));
		}

		[DebuggerNonUserCode]
		public bool Equals(BuffGraph other)
		{
			int num = ((other == null) ? 7 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((Cfg.Buff.BuffGraph)(this)).GraphId == ((Cfg.Buff.BuffGraph)(other)).GraphId) ? 5 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				case 5:
					num = (((RepeatedField<Cfg.Common.BParam>)(args_)).Equals((RepeatedField<Cfg.Common.BParam>)(other.args_)) ? 6 : 4);
					break;
				case 0:
					num = ((other != this) ? 2 : 1);
					break;
				case 6:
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((Cfg.Buff.BuffGraph)(this)).GraphId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0036;
				case 2:
					num2 = ExprUtility.Xor((num2), (args_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					{
						num2 ^= ((Cfg.Buff.BuffGraph)(this)).GraphId.GetHashCode();
						goto IL_0036;
					}
					IL_0036:
					num = 2;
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
						goto __obf_state_1389_default;
			__obf_state_1389_default:
				if (((Cfg.Buff.BuffGraph)(this)).GraphId != 0)
				{
					goto __obf_state_1389_0;
				}
				goto IL_0048;
			__obf_state_1389_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1389_2:
				((RepeatedField<Cfg.Common.BParam>)(args_)).WriteTo(ref output, (FieldCodec<Cfg.Common.BParam>)(_repeated_args_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1389_1;
				}
				return;
			__obf_state_1389_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Buff.BuffGraph)(this)).GraphId));
					goto IL_0048;
				}
			IL_0048:
				goto __obf_state_1389_2;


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
				case 1:
					num2 += ((RepeatedField<Cfg.Common.BParam>)(args_)).CalculateSize((FieldCodec<Cfg.Common.BParam>)(_repeated_args_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Buff.BuffGraph)(this)).GraphId));
					goto IL_007a;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Buff.BuffGraph)(this)).GraphId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_007a;
				case 2:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_007a:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BuffGraph other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1390_default;
			__obf_state_1390_default:
				if (((Cfg.Buff.BuffGraph)(other)).GraphId != 0)
				{
					goto __obf_state_1390_1;
				}
				goto IL_002b;
			__obf_state_1390_1:
				((Cfg.Buff.BuffGraph)(this)).GraphId = (((Cfg.Buff.BuffGraph)(other)).GraphId);
				goto IL_002b;
			__obf_state_1390_0:
				{
					((RepeatedField<Cfg.Common.BParam>)(args_)).Add((IEnumerable<Cfg.Common.BParam>)(other.args_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002b:
				goto __obf_state_1390_0;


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
					case 0:
						((Cfg.Buff.BuffGraph)(this)).GraphId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						num = ((num2 == (uint)18) ? 1 : 5);
						continue;
					default:
						num = ((num2 != (uint)8) ? 2 : 0);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 1:
						((RepeatedField<Cfg.Common.BParam>)(args_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Common.BParam>)(_repeated_args_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
