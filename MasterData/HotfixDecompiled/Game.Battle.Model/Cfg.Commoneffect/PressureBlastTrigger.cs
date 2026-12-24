namespace Cfg.Commoneffect
{
	public sealed class PressureBlastTrigger : IMessage<PressureBlastTrigger>, IMessage, IEquatable<PressureBlastTrigger>, IDeepCloneable<PressureBlastTrigger>, IBufferMessage
	{
		private static readonly MessageParser<PressureBlastTrigger> _parser = new MessageParser<PressureBlastTrigger>(() => new PressureBlastTrigger());

		private UnknownFieldSet _unknownFields;

		public const int PressureLowFieldNumber = 1;

		private int pressureLow_;

		public const int PressureHighFieldNumber = 2;

		private int pressureHigh_;

		public const int LogicIDFieldNumber = 3;

		private int logicID_;

		public const int OverPressureStatusIDFieldNumber = 4;

		private int overPressureStatusID_;

		public const int RemoveOverPressureLogicIDFieldNumber = 5;

		private int removeOverPressureLogicID_;

		[DebuggerNonUserCode]
		public static MessageParser<PressureBlastTrigger> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[65];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.PressureBlastTrigger.Descriptor;

		[DebuggerNonUserCode]
		public int PressureLow
		{
			get
			{
				return pressureLow_;
			}
			set
			{
				pressureLow_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PressureHigh
		{
			get
			{
				return pressureHigh_;
			}
			set
			{
				pressureHigh_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LogicID
		{
			get
			{
				return logicID_;
			}
			set
			{
				logicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int OverPressureStatusID
		{
			get
			{
				return overPressureStatusID_;
			}
			set
			{
				overPressureStatusID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RemoveOverPressureLogicID
		{
			get
			{
				return removeOverPressureLogicID_;
			}
			set
			{
				removeOverPressureLogicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PressureBlastTrigger()
		{
		}

		[DebuggerNonUserCode]
		public PressureBlastTrigger(PressureBlastTrigger other)
			: this()
		{
			pressureLow_ = other.pressureLow_;
			pressureHigh_ = other.pressureHigh_;
			logicID_ = other.logicID_;
			overPressureStatusID_ = other.overPressureStatusID_;
			removeOverPressureLogicID_ = other.removeOverPressureLogicID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PressureBlastTrigger Clone()
		{
			return new PressureBlastTrigger(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.PressureBlastTrigger)(this)).Equals((Cfg.Commoneffect.PressureBlastTrigger)(other as PressureBlastTrigger));
		}

		[DebuggerNonUserCode]
		public bool Equals(PressureBlastTrigger other)
		{
			int num = ((other != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((((Cfg.Commoneffect.PressureBlastTrigger)(this)).PressureHigh == ((Cfg.Commoneffect.PressureBlastTrigger)(other)).PressureHigh) ? 5 : 13);
					break;
				case 8:
					num = ((((Cfg.Commoneffect.PressureBlastTrigger)(this)).OverPressureStatusID == ((Cfg.Commoneffect.PressureBlastTrigger)(other)).OverPressureStatusID) ? 4 : 6);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other != this) ? 3 : 1);
					break;
				case 11:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Commoneffect.PressureBlastTrigger)(this)).LogicID == ((Cfg.Commoneffect.PressureBlastTrigger)(other)).LogicID) ? 8 : 11);
					break;
				case 3:
					num = ((((Cfg.Commoneffect.PressureBlastTrigger)(this)).PressureLow != ((Cfg.Commoneffect.PressureBlastTrigger)(other)).PressureLow) ? 12 : 9);
					break;
				case 12:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Commoneffect.PressureBlastTrigger)(this)).RemoveOverPressureLogicID != ((Cfg.Commoneffect.PressureBlastTrigger)(other)).RemoveOverPressureLogicID) ? 7 : 10);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 10:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.PressureBlastTrigger)(this)).RemoveOverPressureLogicID.GetHashCode()));
					goto IL_0062;
				case 11:
					if (((Cfg.Commoneffect.PressureBlastTrigger)(this)).OverPressureStatusID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01b9;
				case 10:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 6:
					num2 ^= ((Cfg.Commoneffect.PressureBlastTrigger)(this)).LogicID.GetHashCode();
					goto IL_0103;
				case 2:
					if (((Cfg.Commoneffect.PressureBlastTrigger)(this)).RemoveOverPressureLogicID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0062;
				case 0:
					num2 ^= ((Cfg.Commoneffect.PressureBlastTrigger)(this)).PressureHigh.GetHashCode();
					goto IL_01d9;
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.PressureBlastTrigger)(this)).PressureLow != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00a8;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.PressureBlastTrigger)(this)).OverPressureStatusID.GetHashCode()));
					goto IL_01b9;
				case 1:
					num2 ^= ((Cfg.Commoneffect.PressureBlastTrigger)(this)).PressureLow.GetHashCode();
					goto IL_00a8;
				case 8:
					if (((Cfg.Commoneffect.PressureBlastTrigger)(this)).PressureHigh != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01d9;
				case 4:
					{
						if (((Cfg.Commoneffect.PressureBlastTrigger)(this)).LogicID != 0)
						{
							num = 6;
							continue;
						}
						goto IL_0103;
					}
					IL_0062:
					num = 5;
					continue;
					IL_00a8:
					num = 8;
					continue;
					IL_01d9:
					num = 4;
					continue;
					IL_01b9:
					num = 2;
					continue;
					IL_0103:
					num = 11;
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
						goto __obf_state_1145_default;
			__obf_state_1145_3:
				if (((Cfg.Commoneffect.PressureBlastTrigger)(this)).RemoveOverPressureLogicID != 0)
				{
					goto __obf_state_1145_4;
				}
				goto IL_0050;
			__obf_state_1145_8:
				if (((Cfg.Commoneffect.PressureBlastTrigger)(this)).LogicID != 0)
				{
					goto __obf_state_1145_2;
				}
				goto IL_0204;
			__obf_state_1145_11:
				if (_unknownFields != null)
				{
					goto __obf_state_1145_6;
				}
				return;
			__obf_state_1145_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1145_0:
				if (((Cfg.Commoneffect.PressureBlastTrigger)(this)).OverPressureStatusID != 0)
				{
					goto __obf_state_1145_7;
				}
				goto IL_021a;
			__obf_state_1145_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.PressureBlastTrigger)(this)).OverPressureStatusID));
				goto IL_021a;
			__obf_state_1145_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.PressureBlastTrigger)(this)).LogicID));
				goto IL_0204;
			__obf_state_1145_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.PressureBlastTrigger)(this)).RemoveOverPressureLogicID));
				goto IL_0050;
			__obf_state_1145_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.PressureBlastTrigger)(this)).PressureLow));
				goto IL_01df;
			__obf_state_1145_1:
				if (((Cfg.Commoneffect.PressureBlastTrigger)(this)).PressureHigh != 0)
				{
					goto __obf_state_1145_10;
				}
				goto IL_0098;
			__obf_state_1145_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.PressureBlastTrigger)(this)).PressureHigh));
				goto IL_0098;
			__obf_state_1145_default:
				{
					if (((Cfg.Commoneffect.PressureBlastTrigger)(this)).PressureLow != 0)
					{
						goto __obf_state_1145_5;
					}
					goto IL_01df;
				}
			IL_0050:
				goto __obf_state_1145_11;
			IL_0098:
				goto __obf_state_1145_8;
			IL_01df:
				goto __obf_state_1145_1;
			IL_0204:
				goto __obf_state_1145_0;
			IL_021a:
				goto __obf_state_1145_3;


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
				case 11:
					if (((Cfg.Commoneffect.PressureBlastTrigger)(this)).PressureHigh != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01c6;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.PressureBlastTrigger)(this)).PressureLow))));
					goto IL_021b;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.PressureBlastTrigger)(this)).OverPressureStatusID))))));
					goto IL_00e8;
				case 8:
					if (((Cfg.Commoneffect.PressureBlastTrigger)(this)).OverPressureStatusID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00e8;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.PressureBlastTrigger)(this)).RemoveOverPressureLogicID))));
					goto IL_023c;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.PressureBlastTrigger)(this)).PressureHigh));
					goto IL_01c6;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoneffect.PressureBlastTrigger)(this)).PressureLow != 0)
					{
						num = 5;
						continue;
					}
					goto IL_021b;
				case 9:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					if (((Cfg.Commoneffect.PressureBlastTrigger)(this)).LogicID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00f3;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.PressureBlastTrigger)(this)).LogicID));
					goto IL_00f3;
				case 10:
					{
						if (((Cfg.Commoneffect.PressureBlastTrigger)(this)).RemoveOverPressureLogicID != 0)
						{
							num = 2;
							continue;
						}
						goto IL_023c;
					}
					IL_00f3:
					num = 8;
					continue;
					IL_021b:
					num = 11;
					continue;
					IL_023c:
					num = 9;
					continue;
					IL_01c6:
					num = 1;
					continue;
					IL_00e8:
					num = 10;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PressureBlastTrigger other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1146_default;
			__obf_state_1146_6:
				((Cfg.Commoneffect.PressureBlastTrigger)(this)).LogicID = (((Cfg.Commoneffect.PressureBlastTrigger)(other)).LogicID);
				goto IL_0168;
			__obf_state_1146_3:
				if (((Cfg.Commoneffect.PressureBlastTrigger)(other)).OverPressureStatusID != 0)
				{
					goto __obf_state_1146_2;
				}
				goto IL_00d5;
			__obf_state_1146_default:
				if (((Cfg.Commoneffect.PressureBlastTrigger)(other)).PressureLow != 0)
				{
					goto __obf_state_1146_5;
				}
				goto IL_017f;
			__obf_state_1146_1:
				if (((Cfg.Commoneffect.PressureBlastTrigger)(other)).PressureHigh != 0)
				{
					goto __obf_state_1146_8;
				}
				goto IL_006e;
			__obf_state_1146_4:
				if (((Cfg.Commoneffect.PressureBlastTrigger)(other)).RemoveOverPressureLogicID != 0)
				{
					goto __obf_state_1146_7;
				}
				goto IL_00ca;
			__obf_state_1146_5:
				((Cfg.Commoneffect.PressureBlastTrigger)(this)).PressureLow = (((Cfg.Commoneffect.PressureBlastTrigger)(other)).PressureLow);
				goto IL_017f;
			__obf_state_1146_2:
				((Cfg.Commoneffect.PressureBlastTrigger)(this)).OverPressureStatusID = (((Cfg.Commoneffect.PressureBlastTrigger)(other)).OverPressureStatusID);
				goto IL_00d5;
			__obf_state_1146_7:
				((Cfg.Commoneffect.PressureBlastTrigger)(this)).RemoveOverPressureLogicID = (((Cfg.Commoneffect.PressureBlastTrigger)(other)).RemoveOverPressureLogicID);
				goto IL_00ca;
			__obf_state_1146_0:
				if (((Cfg.Commoneffect.PressureBlastTrigger)(other)).LogicID != 0)
				{
					goto __obf_state_1146_6;
				}
				goto IL_0168;
			__obf_state_1146_8:
				((Cfg.Commoneffect.PressureBlastTrigger)(this)).PressureHigh = (((Cfg.Commoneffect.PressureBlastTrigger)(other)).PressureHigh);
				goto IL_006e;
			__obf_state_1146_10:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0168:
				goto __obf_state_1146_3;
			IL_00ca:
				goto __obf_state_1146_10;
			IL_00d5:
				goto __obf_state_1146_4;
			IL_006e:
				goto __obf_state_1146_0;
			IL_017f:
				goto __obf_state_1146_1;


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
				int num = 11;
				while (true)
				{
					switch (num)
					{
					case 1:
						((Cfg.Commoneffect.PressureBlastTrigger)(this)).RemoveOverPressureLogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						num = ((num2 != (uint)8) ? 8 : 5);
						continue;
					case 7:
						num = ((num2 != (uint)32) ? 2 : 4);
						continue;
					case 11:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 10:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						if (num2 == (uint)16)
						{
							num = 0;
							continue;
						}
						goto IL_00a9;
					case 5:
						((Cfg.Commoneffect.PressureBlastTrigger)(this)).PressureLow = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((Cfg.Commoneffect.PressureBlastTrigger)(this)).OverPressureStatusID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((Cfg.Commoneffect.PressureBlastTrigger)(this)).LogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((Cfg.Commoneffect.PressureBlastTrigger)(this)).PressureHigh = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						num = ((num2 != (uint)(24)) ? 7 : 6);
						continue;
					case 2:
						if (num2 == (uint)(40))
						{
							num = 1;
							continue;
						}
						goto IL_00a9;
					default:
						{
							num = ((num2 > (uint)16) ? 12 : 9);
							continue;
						}
						IL_00a9:
						num = 10;
						continue;
					}
					break;
				}
			}
		}
	}
}
