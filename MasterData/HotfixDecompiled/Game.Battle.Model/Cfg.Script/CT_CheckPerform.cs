namespace Cfg.Script
{
	public sealed class CT_CheckPerform : IMessage<CT_CheckPerform>, IMessage, IEquatable<CT_CheckPerform>, IDeepCloneable<CT_CheckPerform>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckPerform> _parser = new MessageParser<CT_CheckPerform>(() => new CT_CheckPerform());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int PerformIDsFieldNumber = 2;

		private static readonly FieldCodec<global::Cfg.Perform.EPerformType> _repeated_performIDs_codec = FieldCodec.ForEnum(((uint)16), (Func<Cfg.Perform.EPerformType, int>)((Func<global::Cfg.Perform.EPerformType, int>)((global::Cfg.Perform.EPerformType x) => (int)x)), (Func<int, Cfg.Perform.EPerformType>)((Func<int, global::Cfg.Perform.EPerformType>)((int x) => (global::Cfg.Perform.EPerformType)x)));

		private readonly RepeatedField<global::Cfg.Perform.EPerformType> performIDs_ = new RepeatedField<global::Cfg.Perform.EPerformType>();

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckPerform> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[40];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckPerform.Descriptor;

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
		public RepeatedField<global::Cfg.Perform.EPerformType> PerformIDs => performIDs_;

		[DebuggerNonUserCode]
		public CT_CheckPerform()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckPerform(CT_CheckPerform other)
			: this()
		{
			invert_ = other.invert_;
			performIDs_ = ((RepeatedField<Cfg.Perform.EPerformType>)(other.performIDs_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckPerform Clone()
		{
			return new CT_CheckPerform(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckPerform)(this)).Equals((Cfg.Script.CT_CheckPerform)(other as CT_CheckPerform));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckPerform other)
		{
			int num = ((other == null) ? 2 : 5);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(1) != 0;
				case 5:
					num = ((other != this) ? 1 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Script.CT_CheckPerform)(this)).Invert == ((Cfg.Script.CT_CheckPerform)(other)).Invert) ? 6 : 4);
					break;
				case 6:
					num = ((!((RepeatedField<Cfg.Perform.EPerformType>)(performIDs_)).Equals((RepeatedField<Cfg.Perform.EPerformType>)(other.performIDs_))) ? 0 : 3);
					break;
				case 4:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 3:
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
					if (((Cfg.Script.CT_CheckPerform)(this)).Invert)
					{
						num = 2;
						continue;
					}
					goto IL_0081;
				case 0:
					num2 ^= performIDs_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num2 ^= ((Cfg.Script.CT_CheckPerform)(this)).Invert.GetHashCode();
					goto IL_0081;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0081:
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
						goto __obf_state_530_default;
			__obf_state_530_1:
				((RepeatedField<Cfg.Perform.EPerformType>)(performIDs_)).WriteTo(ref output, (FieldCodec<Cfg.Perform.EPerformType>)(_repeated_performIDs_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_530_2;
				}
				return;
			__obf_state_530_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckPerform)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_008d;
			__obf_state_530_default:
				if (((Cfg.Script.CT_CheckPerform)(this)).Invert)
				{
					goto __obf_state_530_0;
				}
				goto IL_008d;
			__obf_state_530_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_008d:
				goto __obf_state_530_1;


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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Script.CT_CheckPerform)(this)).Invert)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					num2 += ((RepeatedField<Cfg.Perform.EPerformType>)(performIDs_)).CalculateSize((FieldCodec<Cfg.Perform.EPerformType>)(_repeated_performIDs_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					{
						num2 += 2;
						goto IL_001e;
					}
					IL_001e:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckPerform other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_531_default;
			__obf_state_531_2:
				((Cfg.Script.CT_CheckPerform)(this)).Invert = ((((Cfg.Script.CT_CheckPerform)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0051;
			__obf_state_531_default:
				if (((Cfg.Script.CT_CheckPerform)(other)).Invert)
				{
					goto __obf_state_531_2;
				}
				goto IL_0051;
			__obf_state_531_1:
				{
					((RepeatedField<Cfg.Perform.EPerformType>)(performIDs_)).Add((IEnumerable<Cfg.Perform.EPerformType>)(other.performIDs_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0051:
				goto __obf_state_531_1;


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
					case 6:
						if (num2 != (uint)16)
						{
							num = 5;
							continue;
						}
						goto IL_0037;
					case 5:
						if (num2 != (uint)18)
						{
							num = 0;
							continue;
						}
						goto IL_0037;
					case 4:
						((Cfg.Script.CT_CheckPerform)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((RepeatedField<Cfg.Perform.EPerformType>)(performIDs_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Perform.EPerformType>)(_repeated_performIDs_codec));
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					default:
						{
							num = ((num2 == (uint)8) ? 4 : 6);
							continue;
						}
						IL_0037:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
