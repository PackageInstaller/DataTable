namespace Cfg.Story
{
	public sealed class AfterStoryCommandBase : IMessage<AfterStoryCommandBase>, IMessage, IEquatable<AfterStoryCommandBase>, IDeepCloneable<AfterStoryCommandBase>, IBufferMessage
	{
		public enum ValueOneofCase
		{
			None = 0,
			CAfterStoryCommandOpenCultivationSchedule = 2,
			CAfterStoryCommandNone = 1
		}

		private static readonly MessageParser<AfterStoryCommandBase> _parser = new MessageParser<AfterStoryCommandBase>(() => new AfterStoryCommandBase());

		private UnknownFieldSet _unknownFields;

		public const int CAfterStoryCommandOpenCultivationScheduleFieldNumber = 2;

		public const int CAfterStoryCommandNoneFieldNumber = 1;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<AfterStoryCommandBase> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Story.AfterStoryCommandBase.Descriptor;

		[DebuggerNonUserCode]
		public CAfterStoryCommandOpenCultivationSchedule CAfterStoryCommandOpenCultivationSchedule
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)2)
						{
							return null;
						}
						break;
					case 1:
						return (CAfterStoryCommandOpenCultivationSchedule)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 1;
				AfterStoryCommandBase afterStoryCommandBase3 = default;
				AfterStoryCommandBase afterStoryCommandBase = default;
				int num2 = default;
				while (true)
				{
					AfterStoryCommandBase afterStoryCommandBase2;
					int num3;
					switch (num)
					{
					case 2:
						afterStoryCommandBase2 = afterStoryCommandBase3;
						num3 = 2;
						goto IL_005b;
					case 0:
						afterStoryCommandBase2 = afterStoryCommandBase3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							afterStoryCommandBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						afterStoryCommandBase = afterStoryCommandBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						afterStoryCommandBase3 = this;
						num = 2;
					}
					else
					{
						afterStoryCommandBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CAfterStoryCommandNone CAfterStoryCommandNone
		{
			get
			{
				int num = 0;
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
					case 1:
						return (CAfterStoryCommandNone)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 0;
				AfterStoryCommandBase afterStoryCommandBase3 = default;
				AfterStoryCommandBase afterStoryCommandBase = default;
				int num2 = default;
				while (true)
				{
					AfterStoryCommandBase afterStoryCommandBase2;
					int num3;
					switch (num)
					{
					case 1:
						afterStoryCommandBase2 = afterStoryCommandBase3;
						num3 = 1;
						goto IL_0061;
					case 3:
						afterStoryCommandBase2 = afterStoryCommandBase3;
						num3 = 0;
						goto IL_0061;
					case 2:
						{
							afterStoryCommandBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						afterStoryCommandBase = afterStoryCommandBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						afterStoryCommandBase3 = this;
						num = 1;
					}
					else
					{
						afterStoryCommandBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public AfterStoryCommandBase()
		{
		}

		[DebuggerNonUserCode]
		public AfterStoryCommandBase(AfterStoryCommandBase other)
		{
			int num = 3;
			ValueOneofCase valueOneofCase = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Cfg.Story.AfterStoryCommandBase)(this)).CAfterStoryCommandOpenCultivationSchedule = (Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(((Cfg.Story.AfterStoryCommandBase)(other)).CAfterStoryCommandOpenCultivationSchedule)).Clone());
					goto IL_004c;
				default:
					this..ctor();
					valueOneofCase = ((Cfg.Story.AfterStoryCommandBase)(other)).ValueCase;
					num = ((valueOneofCase == (ValueOneofCase)(1)) ? 2 : 4);
					break;
				case 4:
					if (valueOneofCase == (ValueOneofCase)2)
					{
						num = 0;
						break;
					}
					goto IL_004c;
				case 2:
					((Cfg.Story.AfterStoryCommandBase)(this)).CAfterStoryCommandNone = (Cfg.Story.CAfterStoryCommandNone)(((Cfg.Story.CAfterStoryCommandNone)(((Cfg.Story.AfterStoryCommandBase)(other)).CAfterStoryCommandNone)).Clone());
					goto IL_004c;
				case 1:
					{
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_004c:
					num = 1;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public AfterStoryCommandBase Clone()
		{
			return new AfterStoryCommandBase(this);
		}

		[DebuggerNonUserCode]
		public void ClearValue()
		{
			valueCase_ = (ValueOneofCase)(0);
			value_ = null;
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Story.AfterStoryCommandBase)(this)).Equals((Cfg.Story.AfterStoryCommandBase)(other as AfterStoryCommandBase));
		}

		[DebuggerNonUserCode]
		public bool Equals(AfterStoryCommandBase other)
		{
			int num = ((other == null) ? 5 : 7);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 9:
					num = (object.Equals(((Cfg.Story.AfterStoryCommandBase)(this)).CAfterStoryCommandNone, ((Cfg.Story.AfterStoryCommandBase)(other)).CAfterStoryCommandNone) ? 2 : 8);
					break;
				case 0:
					num = ((!object.Equals(((Cfg.Story.AfterStoryCommandBase)(this)).CAfterStoryCommandOpenCultivationSchedule, ((Cfg.Story.AfterStoryCommandBase)(other)).CAfterStoryCommandOpenCultivationSchedule)) ? 6 : 9);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				case 7:
					num = ((other == this) ? 1 : 0);
					break;
				case 2:
					num = ((((Cfg.Story.AfterStoryCommandBase)(this)).ValueCase == ((Cfg.Story.AfterStoryCommandBase)(other)).ValueCase) ? 3 : 4);
					break;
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
				case 0:
					num2 = ExprUtility.Xor((num2), ((int)valueCase_));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Story.AfterStoryCommandBase)(this)).CAfterStoryCommandNone.GetHashCode()));
					goto IL_0058;
				case 4:
					num2 ^= ((Cfg.Story.AfterStoryCommandBase)(this)).CAfterStoryCommandOpenCultivationSchedule.GetHashCode();
					goto IL_0031;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 4;
						continue;
					}
					goto IL_0031;
				case 2:
					{
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 5;
							continue;
						}
						goto IL_0058;
					}
					IL_0058:
					num = 0;
					continue;
					IL_0031:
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
						goto __obf_state_442_default;
			__obf_state_442_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Story.AfterStoryCommandBase)(this)).CAfterStoryCommandOpenCultivationSchedule));
				goto IL_00aa;
			__obf_state_442_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_442_default:
				if (valueCase_ == (ValueOneofCase)(1))
				{
					goto __obf_state_442_0;
				}
				goto IL_0026;
			__obf_state_442_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Story.AfterStoryCommandBase)(this)).CAfterStoryCommandNone));
				goto IL_0026;
			__obf_state_442_2:
				if (_unknownFields != null)
				{
					goto __obf_state_442_4;
				}
				return;
			__obf_state_442_1:
				{
					if (valueCase_ == (ValueOneofCase)2)
					{
						goto __obf_state_442_5;
					}
					goto IL_00aa;
				}
			IL_00aa:
				goto __obf_state_442_2;
			IL_0026:
				goto __obf_state_442_1;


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
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Story.AfterStoryCommandBase)(this)).CAfterStoryCommandOpenCultivationSchedule))))));
					goto IL_00da;
				case 1:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Story.AfterStoryCommandBase)(this)).CAfterStoryCommandNone))));
					goto IL_0121;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 0;
						continue;
					}
					goto IL_00da;
				case 4:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 1;
						continue;
					}
					goto IL_0121;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 5;
							continue;
						}
						break;
					}
					IL_0121:
					num = 2;
					continue;
					IL_00da:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AfterStoryCommandBase other)
		{
			if (other == null)
			{
				return;
			}
			int num = 0;
			ValueOneofCase valueOneofCase = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (valueOneofCase == (ValueOneofCase)2)
					{
						num = 6;
						break;
					}
					goto IL_009a;
				case 5:
					((Cfg.Story.AfterStoryCommandBase)(this)).CAfterStoryCommandNone = (Cfg.Story.CAfterStoryCommandNone)(new CAfterStoryCommandNone());
					goto IL_00ed;
				case 1:
					if (((Cfg.Story.AfterStoryCommandBase)(this)).CAfterStoryCommandNone == null)
					{
						num = 5;
						break;
					}
					goto IL_00ed;
				default:
					valueOneofCase = ((Cfg.Story.AfterStoryCommandBase)(other)).ValueCase;
					num = ((valueOneofCase != (ValueOneofCase)(1)) ? 8 : 1);
					break;
				case 7:
					((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(((Cfg.Story.AfterStoryCommandBase)(this)).CAfterStoryCommandOpenCultivationSchedule)).MergeFrom((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(((Cfg.Story.AfterStoryCommandBase)(other)).CAfterStoryCommandOpenCultivationSchedule));
					goto IL_009a;
				case 2:
					((Cfg.Story.AfterStoryCommandBase)(this)).CAfterStoryCommandOpenCultivationSchedule = (Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(new CAfterStoryCommandOpenCultivationSchedule());
					goto IL_00aa;
				case 3:
					((Cfg.Story.CAfterStoryCommandNone)(((Cfg.Story.AfterStoryCommandBase)(this)).CAfterStoryCommandNone)).MergeFrom((Cfg.Story.CAfterStoryCommandNone)(((Cfg.Story.AfterStoryCommandBase)(other)).CAfterStoryCommandNone));
					goto IL_009a;
				case 6:
					if (((Cfg.Story.AfterStoryCommandBase)(this)).CAfterStoryCommandOpenCultivationSchedule == null)
					{
						num = 2;
						break;
					}
					goto IL_00aa;
				case 4:
					{
						_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00aa:
					num = 7;
					break;
					IL_00ed:
					num = 3;
					break;
					IL_009a:
					num = 4;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			CAfterStoryCommandOpenCultivationSchedule cAfterStoryCommandOpenCultivationSchedule = default;
			CAfterStoryCommandNone cAfterStoryCommandNone = default;
			uint num2 = default;
			while (true)
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 7:
						((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(cAfterStoryCommandOpenCultivationSchedule)).MergeFrom((Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(((Cfg.Story.AfterStoryCommandBase)(this)).CAfterStoryCommandOpenCultivationSchedule));
						goto IL_0075;
					case 3:
						((Cfg.Story.CAfterStoryCommandNone)(cAfterStoryCommandNone)).MergeFrom((Cfg.Story.CAfterStoryCommandNone)(((Cfg.Story.AfterStoryCommandBase)(this)).CAfterStoryCommandNone));
						goto IL_0151;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cAfterStoryCommandOpenCultivationSchedule));
						((Cfg.Story.AfterStoryCommandBase)(this)).CAfterStoryCommandOpenCultivationSchedule = (Cfg.Story.CAfterStoryCommandOpenCultivationSchedule)(cAfterStoryCommandOpenCultivationSchedule);
						break;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 6 : 8);
						continue;
					case 9:
						cAfterStoryCommandOpenCultivationSchedule = new CAfterStoryCommandOpenCultivationSchedule();
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 7;
							continue;
						}
						goto IL_0075;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cAfterStoryCommandNone));
						((Cfg.Story.AfterStoryCommandBase)(this)).CAfterStoryCommandNone = (Cfg.Story.CAfterStoryCommandNone)(cAfterStoryCommandNone);
						break;
					case 8:
						cAfterStoryCommandNone = new CAfterStoryCommandNone();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 3;
							continue;
						}
						goto IL_0151;
					case 6:
						num = ((num2 != (uint)18) ? 2 : 9);
						continue;
					case 2:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0075:
						num = 0;
						continue;
						IL_0151:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
