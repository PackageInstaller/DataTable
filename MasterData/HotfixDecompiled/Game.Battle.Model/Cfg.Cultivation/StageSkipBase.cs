namespace Cfg.Cultivation
{
	public sealed class StageSkipBase : IMessage<StageSkipBase>, IMessage, IEquatable<StageSkipBase>, IDeepCloneable<StageSkipBase>, IBufferMessage
	{
		public enum ValueOneofCase
		{
			None,
			SpecifiedPlotComplete
		}

		private static readonly MessageParser<StageSkipBase> _parser = new MessageParser<StageSkipBase>(() => new StageSkipBase());

		private UnknownFieldSet _unknownFields;

		public const int SpecifiedPlotCompleteFieldNumber = 1;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<StageSkipBase> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[44];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => StageSkipBase.Descriptor;

		[DebuggerNonUserCode]
		public SpecifiedPlotComplete SpecifiedPlotComplete
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(1))
						{
							return null;
						}
						break;
					case 0:
						return (SpecifiedPlotComplete)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				StageSkipBase stageSkipBase3 = default;
				StageSkipBase stageSkipBase = default;
				int num2 = default;
				while (true)
				{
					StageSkipBase stageSkipBase2;
					int num3;
					switch (num)
					{
					case 0:
						stageSkipBase2 = stageSkipBase3;
						num3 = 1;
						goto IL_0061;
					case 2:
						stageSkipBase2 = stageSkipBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							stageSkipBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						stageSkipBase = stageSkipBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						stageSkipBase3 = this;
						num = 0;
					}
					else
					{
						stageSkipBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public StageSkipBase()
		{
		}

		[DebuggerNonUserCode]
		public StageSkipBase(StageSkipBase other)
		{
						goto __obf_state_989_default;
			__obf_state_989_0:
				((StageSkipBase)(this)).SpecifiedPlotComplete = (SpecifiedPlotComplete)(((SpecifiedPlotComplete)(((StageSkipBase)(other)).SpecifiedPlotComplete)).Clone());
				goto IL_006c;
			__obf_state_989_default:
				this..ctor();
				if (((StageSkipBase)(other)).ValueCase == (ValueOneofCase)(1))
				{
					goto __obf_state_989_0;
				}
				goto IL_006c;
			__obf_state_989_1:
				{
					_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_006c:
				goto __obf_state_989_1;


		}

		[DebuggerNonUserCode]
		public StageSkipBase Clone()
		{
			return new StageSkipBase(this);
		}

		[DebuggerNonUserCode]
		public void ClearValue()
		{
			valueCase_ = (ValueOneofCase)ExprUtility.Multiply((-1691519837), (0));
			value_ = null;
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((StageSkipBase)(this)).Equals((StageSkipBase)(other as StageSkipBase));
		}

		[DebuggerNonUserCode]
		public bool Equals(StageSkipBase other)
		{
			int num = ((other == null) ? 5 : 7);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 6:
					num = ((((StageSkipBase)(this)).ValueCase == ((StageSkipBase)(other)).ValueCase) ? 3 : 4);
					break;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					num = (object.Equals(((StageSkipBase)(this)).SpecifiedPlotComplete, ((StageSkipBase)(other)).SpecifiedPlotComplete) ? 6 : 2);
					break;
				case 7:
					num = ((other == this) ? 0 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				case 3:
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
				case 0:
					num2 ^= ((StageSkipBase)(this)).SpecifiedPlotComplete.GetHashCode();
					goto IL_001e;
				default:
					num2 = 1;
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), ((int)valueCase_));
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_001e:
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
						goto __obf_state_990_default;
			__obf_state_990_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_990_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((StageSkipBase)(this)).SpecifiedPlotComplete));
				goto IL_006f;
			__obf_state_990_default:
				if (valueCase_ == (ValueOneofCase)(1))
				{
					goto __obf_state_990_2;
				}
				goto IL_006f;
			__obf_state_990_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_990_0;
					}
					return;
				}
			IL_006f:
				goto __obf_state_990_3;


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
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((StageSkipBase)(this)).SpecifiedPlotComplete))));
					goto IL_0043;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (valueCase_ == (ValueOneofCase)(1))
						{
							num = 2;
							continue;
						}
						goto IL_0043;
					}
					IL_0043:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(StageSkipBase other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_991_default;
			__obf_state_991_4:
				((SpecifiedPlotComplete)(((StageSkipBase)(this)).SpecifiedPlotComplete)).MergeFrom((SpecifiedPlotComplete)(((StageSkipBase)(other)).SpecifiedPlotComplete));
				goto IL_0047;
			__obf_state_991_1:
				((StageSkipBase)(this)).SpecifiedPlotComplete = (SpecifiedPlotComplete)(new SpecifiedPlotComplete());
				goto IL_004f;
			__obf_state_991_default:
				if (((StageSkipBase)(other)).ValueCase == (ValueOneofCase)(1))
				{
					goto __obf_state_991_3;
				}
				goto IL_0047;
			__obf_state_991_3:
				if (((StageSkipBase)(this)).SpecifiedPlotComplete == null)
				{
					goto __obf_state_991_1;
				}
				goto IL_004f;
			__obf_state_991_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0047:
				goto __obf_state_991_0;
			IL_004f:
				goto __obf_state_991_4;


		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			SpecifiedPlotComplete specifiedPlotComplete = default;
			uint num2 = default;
			while (true)
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 4:
						specifiedPlotComplete = new SpecifiedPlotComplete();
						if (valueCase_ == (ValueOneofCase)(1))
						{
							num = 2;
							continue;
						}
						goto IL_00d3;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 4);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(specifiedPlotComplete));
						((StageSkipBase)(this)).SpecifiedPlotComplete = (SpecifiedPlotComplete)(specifiedPlotComplete);
						break;
					case 2:
						{
							((SpecifiedPlotComplete)(specifiedPlotComplete)).MergeFrom((SpecifiedPlotComplete)(((StageSkipBase)(this)).SpecifiedPlotComplete));
							goto IL_00d3;
						}
						IL_00d3:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
