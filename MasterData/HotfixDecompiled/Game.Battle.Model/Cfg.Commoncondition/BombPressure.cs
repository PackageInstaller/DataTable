namespace Cfg.Commoncondition
{
	public sealed class BombPressure : IMessage<BombPressure>, IMessage, IEquatable<BombPressure>, IDeepCloneable<BombPressure>, IBufferMessage
	{
		private static readonly MessageParser<BombPressure> _parser = new MessageParser<BombPressure>(() => new BombPressure());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int FinishTypeFieldNumber = 2;

		private int finishType_;

		public const int FinishNumFieldNumber = 3;

		private int finishNum_;

		[DebuggerNonUserCode]
		public static MessageParser<BombPressure> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[19];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.BombPressure.Descriptor;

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
		public int FinishType
		{
			get
			{
				return finishType_;
			}
			set
			{
				finishType_ = value;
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
		public BombPressure()
		{
		}

		[DebuggerNonUserCode]
		public BombPressure(BombPressure other)
			: this()
		{
			scriptID_ = other.scriptID_;
			finishType_ = other.finishType_;
			finishNum_ = other.finishNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BombPressure Clone()
		{
			return new BombPressure(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.BombPressure)(this)).Equals((Cfg.Commoncondition.BombPressure)(other as BombPressure));
		}

		[DebuggerNonUserCode]
		public bool Equals(BombPressure other)
		{
			int num = ((other == null) ? 5 : 4);
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Commoncondition.BombPressure)(this)).FinishType == ((Cfg.Commoncondition.BombPressure)(other)).FinishType) ? 9 : 6);
					break;
				case 4:
					num = ((other != this) ? 2 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((Cfg.Commoncondition.BombPressure)(this)).ScriptID != ((Cfg.Commoncondition.BombPressure)(other)).ScriptID) ? 8 : 7);
					break;
				case 0:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Commoncondition.BombPressure)(this)).FinishNum != ((Cfg.Commoncondition.BombPressure)(other)).FinishNum) ? 1 : 3);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.BombPressure)(this)).FinishNum.GetHashCode()));
					goto IL_012c;
				case 5:
					if (((Cfg.Commoncondition.BombPressure)(this)).FinishType != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0065;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					if (((Cfg.Commoncondition.BombPressure)(this)).FinishNum != 0)
					{
						num = 1;
						continue;
					}
					goto IL_012c;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.BombPressure)(this)).ScriptID.GetHashCode()));
					goto IL_0039;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.BombPressure)(this)).ScriptID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0039;
				case 7:
					{
						num2 ^= ((Cfg.Commoncondition.BombPressure)(this)).FinishType.GetHashCode();
						goto IL_0065;
					}
					IL_012c:
					num = 0;
					continue;
					IL_0065:
					num = 2;
					continue;
					IL_0039:
					num = 5;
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
						goto __obf_state_1211_default;
			__obf_state_1211_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1211_1:
				if (((Cfg.Commoncondition.BombPressure)(this)).FinishType != 0)
				{
					goto __obf_state_1211_7;
				}
				goto IL_0039;
			__obf_state_1211_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.BombPressure)(this)).ScriptID));
				goto IL_0031;
			__obf_state_1211_6:
				if (_unknownFields != null)
				{
					goto __obf_state_1211_3;
				}
				return;
			__obf_state_1211_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.BombPressure)(this)).FinishType));
				goto IL_0039;
			__obf_state_1211_default:
				if (((Cfg.Commoncondition.BombPressure)(this)).ScriptID != 0)
				{
					goto __obf_state_1211_2;
				}
				goto IL_0031;
			__obf_state_1211_0:
				if (((Cfg.Commoncondition.BombPressure)(this)).FinishNum != 0)
				{
					goto __obf_state_1211_4;
				}
				goto IL_00e7;
			__obf_state_1211_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.BombPressure)(this)).FinishNum));
					goto IL_00e7;
				}
			IL_00e7:
				goto __obf_state_1211_6;
			IL_0039:
				goto __obf_state_1211_0;
			IL_0031:
				goto __obf_state_1211_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.BombPressure)(this)).FinishType))))));
					goto IL_010d;
				case 7:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoncondition.BombPressure)(this)).ScriptID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0193;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.BombPressure)(this)).ScriptID))));
					goto IL_0193;
				case 5:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 1:
					if (((Cfg.Commoncondition.BombPressure)(this)).FinishType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_010d;
				case 2:
					if (((Cfg.Commoncondition.BombPressure)(this)).FinishNum != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0159;
				case 0:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.BombPressure)(this)).FinishNum));
						goto IL_0159;
					}
					IL_0193:
					num = 1;
					continue;
					IL_0159:
					num = 5;
					continue;
					IL_010d:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BombPressure other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1212_default;
			__obf_state_1212_0:
				((Cfg.Commoncondition.BombPressure)(this)).FinishNum = (((Cfg.Commoncondition.BombPressure)(other)).FinishNum);
				goto IL_00c6;
			__obf_state_1212_6:
				((Cfg.Commoncondition.BombPressure)(this)).ScriptID = (((Cfg.Commoncondition.BombPressure)(other)).ScriptID);
				goto IL_00a8;
			__obf_state_1212_2:
				((Cfg.Commoncondition.BombPressure)(this)).FinishType = (((Cfg.Commoncondition.BombPressure)(other)).FinishType);
				goto IL_00e3;
			__obf_state_1212_default:
				if (((Cfg.Commoncondition.BombPressure)(other)).ScriptID != 0)
				{
					goto __obf_state_1212_6;
				}
				goto IL_00a8;
			__obf_state_1212_1:
				if (((Cfg.Commoncondition.BombPressure)(other)).FinishNum != 0)
				{
					goto __obf_state_1212_0;
				}
				goto IL_00c6;
			__obf_state_1212_5:
				if (((Cfg.Commoncondition.BombPressure)(other)).FinishType != 0)
				{
					goto __obf_state_1212_2;
				}
				goto IL_00e3;
			__obf_state_1212_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00a8:
				goto __obf_state_1212_5;
			IL_00c6:
				goto __obf_state_1212_3;
			IL_00e3:
				goto __obf_state_1212_1;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 7:
						num = ((num2 == (uint)16) ? 0 : 5);
						continue;
					default:
						num = ((num2 == (uint)8) ? 2 : 7);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((Cfg.Commoncondition.BombPressure)(this)).FinishType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((Cfg.Commoncondition.BombPressure)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((Cfg.Commoncondition.BombPressure)(this)).FinishNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 5:
						num = ((num2 == (uint)(24)) ? 6 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
