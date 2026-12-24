namespace Cfg.Logiccondition
{
	public sealed class ConditionCharacterScheduleNum : IMessage<ConditionCharacterScheduleNum>, IMessage, IEquatable<ConditionCharacterScheduleNum>, IDeepCloneable<ConditionCharacterScheduleNum>, IBufferMessage
	{
		private static readonly MessageParser<ConditionCharacterScheduleNum> _parser = new MessageParser<ConditionCharacterScheduleNum>(() => new ConditionCharacterScheduleNum());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleBeginFieldNumber = 1;

		private int scheduleBegin_;

		public const int ScheduleEndFieldNumber = 2;

		private int scheduleEnd_;

		public const int IpIDFieldNumber = 3;

		private global::Cfg.IpCharacter.IPCharacterEnum ipID_;

		public const int IpIDSecondFieldNumber = 4;

		private global::Cfg.IpCharacter.IPCharacterEnum ipIDSecond_;

		public const int ScheduleTypeFieldNumber = 5;

		private int scheduleType_;

		public const int ScheduleSubTypeFieldNumber = 6;

		private int scheduleSubType_;

		public const int CompareFieldNumber = 7;

		private int compare_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionCharacterScheduleNum> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[ExprUtility.Add((-201418147), (201418157))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionCharacterScheduleNum.Descriptor;

		[DebuggerNonUserCode]
		public int ScheduleBegin
		{
			get
			{
				return scheduleBegin_;
			}
			set
			{
				scheduleBegin_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleEnd
		{
			get
			{
				return scheduleEnd_;
			}
			set
			{
				scheduleEnd_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpID
		{
			get
			{
				return ipID_;
			}
			set
			{
				ipID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpIDSecond
		{
			get
			{
				return ipIDSecond_;
			}
			set
			{
				ipIDSecond_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleType
		{
			get
			{
				return scheduleType_;
			}
			set
			{
				scheduleType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleSubType
		{
			get
			{
				return scheduleSubType_;
			}
			set
			{
				scheduleSubType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Compare
		{
			get
			{
				return compare_;
			}
			set
			{
				compare_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ConditionCharacterScheduleNum()
		{
		}

		[DebuggerNonUserCode]
		public ConditionCharacterScheduleNum(ConditionCharacterScheduleNum other)
			: this()
		{
			scheduleBegin_ = other.scheduleBegin_;
			scheduleEnd_ = other.scheduleEnd_;
			ipID_ = other.ipID_;
			ipIDSecond_ = other.ipIDSecond_;
			scheduleType_ = other.scheduleType_;
			scheduleSubType_ = other.scheduleSubType_;
			compare_ = other.compare_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionCharacterScheduleNum Clone()
		{
			return new ConditionCharacterScheduleNum(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).Equals((Cfg.Logiccondition.ConditionCharacterScheduleNum)(other as ConditionCharacterScheduleNum));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionCharacterScheduleNum other)
		{
			int num = ((other != null) ? 12 : 5);
			while (true)
			{
				switch (num)
				{
				case 16:
					num = ((((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleType == ((Cfg.Logiccondition.ConditionCharacterScheduleNum)(other)).ScheduleType) ? 14 : 7);
					break;
				case 6:
					return (byte)(0) != 0;
				case 12:
					num = ((other == this) ? 9 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 13:
					num = ((((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).IpIDSecond != ((Cfg.Logiccondition.ConditionCharacterScheduleNum)(other)).IpIDSecond) ? 1 : 16);
					break;
				case 7:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleBegin == ((Cfg.Logiccondition.ConditionCharacterScheduleNum)(other)).ScheduleBegin) ? 10 : 6);
					break;
				case 4:
					return (byte)(0) != 0;
				case 15:
					num = ((((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).IpID == ((Cfg.Logiccondition.ConditionCharacterScheduleNum)(other)).IpID) ? 13 : 11);
					break;
				case 14:
					num = ((((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleSubType == ((Cfg.Logiccondition.ConditionCharacterScheduleNum)(other)).ScheduleSubType) ? 8 : 17);
					break;
				case 2:
					return (byte)(0) != 0;
				case 10:
					num = ((((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleEnd == ((Cfg.Logiccondition.ConditionCharacterScheduleNum)(other)).ScheduleEnd) ? 15 : 4);
					break;
				case 8:
					num = ((((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).Compare != ((Cfg.Logiccondition.ConditionCharacterScheduleNum)(other)).Compare) ? 2 : 0);
					break;
				case 11:
					return (byte)(0) != 0;
				case 9:
					return (byte)(1) != 0;
				case 17:
					return (byte)(0) != 0;
				case 0:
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
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleBegin.GetHashCode()));
					goto IL_01a7;
				case 15:
					num2 ^= ((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleType.GetHashCode();
					goto IL_0115;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleEnd.GetHashCode()));
					goto IL_00bc;
				case 12:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 14:
					if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleEnd != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00bc;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).Compare.GetHashCode()));
					goto IL_00b1;
				case 7:
					num2 ^= ((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).IpID.GetHashCode();
					goto IL_0191;
				case 13:
					if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).IpIDSecond != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 4;
						continue;
					}
					goto IL_012b;
				case 5:
					num2 ^= ((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleSubType.GetHashCode();
					goto IL_01d6;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleBegin != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01a7;
				case 6:
					if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 7;
						continue;
					}
					goto IL_0191;
				case 10:
					if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).Compare != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00b1;
				case 11:
					if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleType != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0115;
				case 8:
					if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleSubType != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01d6;
				case 9:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 4:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).IpIDSecond.GetHashCode()));
						goto IL_012b;
					}
					IL_01a7:
					num = 14;
					continue;
					IL_00bc:
					num = 6;
					continue;
					IL_01d6:
					num = 10;
					continue;
					IL_0115:
					num = 8;
					continue;
					IL_012b:
					num = 11;
					continue;
					IL_0191:
					num = 13;
					continue;
					IL_00b1:
					num = 12;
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
						goto __obf_state_746_default;
			__obf_state_746_10:
				if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).Compare != 0)
				{
					goto __obf_state_746_0;
				}
				goto IL_01c5;
			__obf_state_746_default:
				if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleBegin != 0)
				{
					goto __obf_state_746_4;
				}
				goto IL_01e6;
			__obf_state_746_5:
				if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleEnd != 0)
				{
					goto __obf_state_746_12;
				}
				goto IL_022f;
			__obf_state_746_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).IpIDSecond));
				goto IL_01ba;
			__obf_state_746_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).Compare));
				goto IL_01c5;
			__obf_state_746_6:
				if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).IpIDSecond != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_746_3;
				}
				goto IL_01ba;
			__obf_state_746_13:
				if (_unknownFields != null)
				{
					goto __obf_state_746_8;
				}
				return;
			__obf_state_746_11:
				if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleType != 0)
				{
					goto __obf_state_746_15;
				}
				goto IL_0056;
			__obf_state_746_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleType));
				goto IL_0056;
			__obf_state_746_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleSubType));
				goto IL_0098;
			__obf_state_746_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleBegin));
				goto IL_01e6;
			__obf_state_746_1:
				if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_746_9;
				}
				goto IL_01d0;
			__obf_state_746_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleEnd));
				goto IL_022f;
			__obf_state_746_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).IpID));
				goto IL_01d0;
			__obf_state_746_14:
				if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleSubType != 0)
				{
					goto __obf_state_746_7;
				}
				goto IL_0098;
			__obf_state_746_8:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_022f:
				goto __obf_state_746_1;
			IL_01d0:
				goto __obf_state_746_6;
			IL_0098:
				goto __obf_state_746_10;
			IL_0056:
				goto __obf_state_746_14;
			IL_01c5:
				goto __obf_state_746_13;
			IL_01e6:
				goto __obf_state_746_5;
			IL_01ba:
				goto __obf_state_746_11;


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
				case 9:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 8:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 13:
					if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleType != 0)
					{
						num = 6;
						continue;
					}
					goto IL_009a;
				default:
					num2 = 0;
					if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleBegin != 0)
					{
						num = 7;
						continue;
					}
					goto IL_02c8;
				case 6:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleType))));
					goto IL_009a;
				case 10:
					if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleEnd != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0076;
				case 4:
					if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 15;
						continue;
					}
					goto IL_01b5;
				case 14:
					if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).Compare != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0127;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleSubType));
					goto IL_0213;
				case 3:
					if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).IpIDSecond != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 2;
						continue;
					}
					goto IL_0106;
				case 12:
					if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleSubType != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0213;
				case 15:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).IpID));
					goto IL_01b5;
				case 11:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).Compare))));
					goto IL_0127;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleEnd));
					goto IL_0076;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).IpIDSecond))))));
					goto IL_0106;
				case 7:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleBegin));
						goto IL_02c8;
					}
					IL_02c8:
					num = 10;
					continue;
					IL_0106:
					num = 13;
					continue;
					IL_0213:
					num = 14;
					continue;
					IL_0127:
					num = 8;
					continue;
					IL_01b5:
					num = 3;
					continue;
					IL_009a:
					num = 12;
					continue;
					IL_0076:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionCharacterScheduleNum other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_747_default;
			__obf_state_747_1:
				if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(other)).ScheduleSubType != 0)
				{
					goto __obf_state_747_3;
				}
				goto IL_00a7;
			__obf_state_747_2:
				if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(other)).Compare != 0)
				{
					goto __obf_state_747_8;
				}
				goto IL_0153;
			__obf_state_747_4:
				((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Logiccondition.ConditionCharacterScheduleNum)(other)).IpID);
				goto IL_0148;
			__obf_state_747_11:
				((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleBegin = (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(other)).ScheduleBegin);
				goto IL_01d4;
			__obf_state_747_5:
				if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(other)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_747_4;
				}
				goto IL_0148;
			__obf_state_747_0:
				((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).IpIDSecond = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Logiccondition.ConditionCharacterScheduleNum)(other)).IpIDSecond);
				goto IL_015e;
			__obf_state_747_14:
				((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleType = (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(other)).ScheduleType);
				goto IL_01f5;
			__obf_state_747_13:
				if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(other)).ScheduleEnd != 0)
				{
					goto __obf_state_747_9;
				}
				goto IL_0052;
			__obf_state_747_8:
				((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).Compare = (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(other)).Compare);
				goto IL_0153;
			__obf_state_747_12:
				if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(other)).ScheduleType != 0)
				{
					goto __obf_state_747_14;
				}
				goto IL_01f5;
			__obf_state_747_3:
				((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleSubType = (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(other)).ScheduleSubType);
				goto IL_00a7;
			__obf_state_747_9:
				((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleEnd = (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(other)).ScheduleEnd);
				goto IL_0052;
			__obf_state_747_default:
				if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(other)).ScheduleBegin != 0)
				{
					goto __obf_state_747_11;
				}
				goto IL_01d4;
			__obf_state_747_7:
				if (((Cfg.Logiccondition.ConditionCharacterScheduleNum)(other)).IpIDSecond != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_747_0;
				}
				goto IL_015e;
			__obf_state_747_10:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0148:
				goto __obf_state_747_7;
			IL_00a7:
				goto __obf_state_747_2;
			IL_0153:
				goto __obf_state_747_10;
			IL_0052:
				goto __obf_state_747_5;
			IL_01f5:
				goto __obf_state_747_1;
			IL_015e:
				goto __obf_state_747_12;
			IL_01d4:
				goto __obf_state_747_13;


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
					case 2:
						((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 15:
						((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 16:
						if (num2 != (uint)(40))
						{
							goto IL_00a8;
						}
						num = 2;
						continue;
					case 10:
						if (num2 == (uint)56)
						{
							num = 1;
							continue;
						}
						goto IL_00a8;
					case 17:
						if (num2 != (uint)(24))
						{
							goto IL_00a8;
						}
						num = 15;
						continue;
					case 1:
						((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).Compare = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)(24)) ? 9 : 14);
						continue;
					case 9:
						num = ((num2 <= (uint)(40)) ? 7 : 3);
						continue;
					case 4:
						((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleSubType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleEnd = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						num = ((num2 != (uint)16) ? 17 : 6);
						continue;
					case 0:
						((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).IpIDSecond = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 8:
						((Cfg.Logiccondition.ConditionCharacterScheduleNum)(this)).ScheduleBegin = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						num = ((num2 != (uint)8) ? 13 : 8);
						continue;
					case 11:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 12;
							continue;
						}
						return;
					case 7:
						num = ((num2 == (uint)32) ? 0 : 16);
						continue;
					case 3:
						{
							num = ((num2 == (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 4 : 10);
							continue;
						}
						IL_00a8:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
