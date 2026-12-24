namespace Cfg.Commoncondition
{
	public sealed class CumulativeCoreBoxActivation : IMessage<CumulativeCoreBoxActivation>, IMessage, IEquatable<CumulativeCoreBoxActivation>, IDeepCloneable<CumulativeCoreBoxActivation>, IBufferMessage
	{
		private static readonly MessageParser<CumulativeCoreBoxActivation> _parser = new MessageParser<CumulativeCoreBoxActivation>(() => new CumulativeCoreBoxActivation());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int ResonateTypeFieldNumber = 2;

		private int resonateType_;

		public const int MiniQualityTypeFieldNumber = 3;

		private int miniQualityType_;

		public const int FinishNumFieldNumber = 4;

		private int finishNum_;

		[DebuggerNonUserCode]
		public static MessageParser<CumulativeCoreBoxActivation> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-875938825), (1760768908))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.CumulativeCoreBoxActivation.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptID
		{
			get
			{
				return scriptID_;
			}
			set
			{
				scriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ResonateType
		{
			get
			{
				return resonateType_;
			}
			set
			{
				resonateType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MiniQualityType
		{
			get
			{
				return miniQualityType_;
			}
			set
			{
				miniQualityType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FinishNum
		{
			get
			{
				return finishNum_;
			}
			set
			{
				finishNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CumulativeCoreBoxActivation()
		{
		}

		[DebuggerNonUserCode]
		public CumulativeCoreBoxActivation(CumulativeCoreBoxActivation other)
			: this()
		{
			scriptID_ = other.scriptID_;
			resonateType_ = other.resonateType_;
			miniQualityType_ = other.miniQualityType_;
			finishNum_ = other.finishNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CumulativeCoreBoxActivation Clone()
		{
			return new CumulativeCoreBoxActivation(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).Equals((Cfg.Commoncondition.CumulativeCoreBoxActivation)(other as CumulativeCoreBoxActivation));
		}

		[DebuggerNonUserCode]
		public bool Equals(CumulativeCoreBoxActivation other)
		{
			int num = ((other == null) ? 4 : 10);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).ScriptID == ((Cfg.Commoncondition.CumulativeCoreBoxActivation)(other)).ScriptID) ? 2 : 9);
					break;
				case 2:
					num = ((((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).ResonateType != ((Cfg.Commoncondition.CumulativeCoreBoxActivation)(other)).ResonateType) ? 11 : 0);
					break;
				case 5:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).FinishNum != ((Cfg.Commoncondition.CumulativeCoreBoxActivation)(other)).FinishNum) ? 5 : 3);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = ((((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).MiniQualityType != ((Cfg.Commoncondition.CumulativeCoreBoxActivation)(other)).MiniQualityType) ? 8 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((other != this) ? 7 : 1);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num2 ^= ((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).ResonateType.GetHashCode();
					goto IL_011e;
				case 9:
					num2 ^= ((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).FinishNum.GetHashCode();
					goto IL_0113;
				case 6:
					if (((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).MiniQualityType != 0)
					{
						num = 4;
						continue;
					}
					goto IL_005c;
				case 7:
					num2 ^= ((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).ScriptID.GetHashCode();
					goto IL_0179;
				case 4:
					num2 ^= ((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).MiniQualityType.GetHashCode();
					goto IL_005c;
				case 0:
					if (((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).ResonateType != 0)
					{
						num = 2;
						continue;
					}
					goto IL_011e;
				case 8:
					if (((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).FinishNum != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0113;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).ScriptID != 0)
						{
							num = 7;
							continue;
						}
						goto IL_0179;
					}
					IL_011e:
					num = 6;
					continue;
					IL_0179:
					num = 0;
					continue;
					IL_005c:
					num = 8;
					continue;
					IL_0113:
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
						goto __obf_state_1213_default;
			__obf_state_1213_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).MiniQualityType));
				goto IL_0077;
			__obf_state_1213_4:
				if (_unknownFields != null)
				{
					goto __obf_state_1213_9;
				}
				return;
			__obf_state_1213_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).ResonateType));
				goto IL_01b0;
			__obf_state_1213_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1213_6:
				if (((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).MiniQualityType != 0)
				{
					goto __obf_state_1213_3;
				}
				goto IL_0077;
			__obf_state_1213_default:
				if (((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).ScriptID != 0)
				{
					goto __obf_state_1213_7;
				}
				goto IL_019a;
			__obf_state_1213_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).ScriptID));
				goto IL_019a;
			__obf_state_1213_5:
				if (((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).FinishNum != 0)
				{
					goto __obf_state_1213_1;
				}
				goto IL_00aa;
			__obf_state_1213_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).FinishNum));
				goto IL_00aa;
			__obf_state_1213_2:
				{
					if (((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).ResonateType != 0)
					{
						goto __obf_state_1213_0;
					}
					goto IL_01b0;
				}
			IL_01b0:
				goto __obf_state_1213_6;
			IL_00aa:
				goto __obf_state_1213_4;
			IL_0077:
				goto __obf_state_1213_5;
			IL_019a:
				goto __obf_state_1213_2;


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
				case 8:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).ScriptID))));
					goto IL_0180;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).MiniQualityType))));
					goto IL_01b8;
				case 4:
					if (((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).ResonateType != 0)
					{
						num = 2;
						continue;
					}
					goto IL_01ce;
				case 1:
					if (((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).FinishNum != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00be;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).FinishNum));
					goto IL_00be;
				case 6:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).ResonateType))));
					goto IL_01ce;
				case 5:
					if (((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).MiniQualityType != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01b8;
				default:
					{
						num2 = 0;
						if (((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).ScriptID != 0)
						{
							num = 8;
							continue;
						}
						goto IL_0180;
					}
					IL_01ce:
					num = 5;
					continue;
					IL_01b8:
					num = 1;
					continue;
					IL_00be:
					num = 6;
					continue;
					IL_0180:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CumulativeCoreBoxActivation other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1214_default;
			__obf_state_1214_0:
				((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).FinishNum = (((Cfg.Commoncondition.CumulativeCoreBoxActivation)(other)).FinishNum);
				goto IL_0057;
			__obf_state_1214_3:
				if (((Cfg.Commoncondition.CumulativeCoreBoxActivation)(other)).MiniQualityType != 0)
				{
					goto __obf_state_1214_8;
				}
				goto IL_00cf;
			__obf_state_1214_6:
				if (((Cfg.Commoncondition.CumulativeCoreBoxActivation)(other)).ResonateType != 0)
				{
					goto __obf_state_1214_1;
				}
				goto IL_00c4;
			__obf_state_1214_8:
				((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).MiniQualityType = (((Cfg.Commoncondition.CumulativeCoreBoxActivation)(other)).MiniQualityType);
				goto IL_00cf;
			__obf_state_1214_default:
				if (((Cfg.Commoncondition.CumulativeCoreBoxActivation)(other)).ScriptID != 0)
				{
					goto __obf_state_1214_4;
				}
				goto IL_0037;
			__obf_state_1214_4:
				((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).ScriptID = (((Cfg.Commoncondition.CumulativeCoreBoxActivation)(other)).ScriptID);
				goto IL_0037;
			__obf_state_1214_1:
				((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).ResonateType = (((Cfg.Commoncondition.CumulativeCoreBoxActivation)(other)).ResonateType);
				goto IL_00c4;
			__obf_state_1214_5:
				if (((Cfg.Commoncondition.CumulativeCoreBoxActivation)(other)).FinishNum != 0)
				{
					goto __obf_state_1214_0;
				}
				goto IL_0057;
			__obf_state_1214_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0057:
				goto __obf_state_1214_2;
			IL_00cf:
				goto __obf_state_1214_5;
			IL_0037:
				goto __obf_state_1214_6;
			IL_00c4:
				goto __obf_state_1214_3;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 8:
						((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)16) ? 4 : 5);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 10;
						continue;
					case 9:
						if (num2 != (uint)16)
						{
							goto IL_0162;
						}
						num = 2;
						continue;
					case 5:
						num = ((num2 == (uint)(24)) ? 1 : 7);
						continue;
					case 7:
						if (num2 != (uint)32)
						{
							goto IL_0162;
						}
						num = 0;
						continue;
					case 0:
						((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).FinishNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).MiniQualityType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 != (uint)8) ? 9 : 8);
						continue;
					case 2:
						{
							((Cfg.Commoncondition.CumulativeCoreBoxActivation)(this)).ResonateType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0162:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
