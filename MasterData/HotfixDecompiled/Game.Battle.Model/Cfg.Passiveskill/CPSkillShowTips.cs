namespace Cfg.Passiveskill
{
	public sealed class CPSkillShowTips : IMessage<CPSkillShowTips>, IMessage, IEquatable<CPSkillShowTips>, IDeepCloneable<CPSkillShowTips>, IBufferMessage
	{
		private static readonly MessageParser<CPSkillShowTips> _parser = new MessageParser<CPSkillShowTips>(() => new CPSkillShowTips());

		private UnknownFieldSet _unknownFields;

		public const int NumericSkillIdFieldNumber = 1;

		private int numericSkillId_;

		public const int ShowStateFieldNumber = 2;

		private int showState_;

		public const int NextShowStateFieldNumber = 3;

		private int nextShowState_;

		[DebuggerNonUserCode]
		public static MessageParser<CPSkillShowTips> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPassiveskillReflection.Descriptor)).MessageTypes[0x7FE0CA88 ^ 2145438343];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Passiveskill.CPSkillShowTips.Descriptor;

		[DebuggerNonUserCode]
		public int NumericSkillId
		{
			get
			{
				return numericSkillId_;
			}
			set
			{
				numericSkillId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ShowState
		{
			get
			{
				return showState_;
			}
			set
			{
				showState_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NextShowState
		{
			get
			{
				return nextShowState_;
			}
			set
			{
				nextShowState_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CPSkillShowTips()
		{
		}

		[DebuggerNonUserCode]
		public CPSkillShowTips(CPSkillShowTips other)
			: this()
		{
			numericSkillId_ = other.numericSkillId_;
			showState_ = other.showState_;
			nextShowState_ = other.nextShowState_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CPSkillShowTips Clone()
		{
			return new CPSkillShowTips(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Passiveskill.CPSkillShowTips)(this)).Equals((Cfg.Passiveskill.CPSkillShowTips)(other as CPSkillShowTips));
		}

		[DebuggerNonUserCode]
		public bool Equals(CPSkillShowTips other)
		{
			int num = ((other == null) ? 5 : 9);
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Passiveskill.CPSkillShowTips)(this)).NextShowState == ((Cfg.Passiveskill.CPSkillShowTips)(other)).NextShowState) ? 7 : 8);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = ((((Cfg.Passiveskill.CPSkillShowTips)(this)).NumericSkillId != ((Cfg.Passiveskill.CPSkillShowTips)(other)).NumericSkillId) ? 1 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Passiveskill.CPSkillShowTips)(this)).ShowState != ((Cfg.Passiveskill.CPSkillShowTips)(other)).ShowState) ? 6 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				case 9:
					num = ((other == this) ? 4 : 0);
					break;
				case 7:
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
					num2 ^= ((Cfg.Passiveskill.CPSkillShowTips)(this)).NextShowState.GetHashCode();
					goto IL_0059;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					num2 ^= ((Cfg.Passiveskill.CPSkillShowTips)(this)).ShowState.GetHashCode();
					goto IL_0128;
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 5:
					if (((Cfg.Passiveskill.CPSkillShowTips)(this)).ShowState != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0128;
				case 2:
					if (((Cfg.Passiveskill.CPSkillShowTips)(this)).NextShowState != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0059;
				case 6:
					num2 ^= ((Cfg.Passiveskill.CPSkillShowTips)(this)).NumericSkillId.GetHashCode();
					goto IL_0031;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.Passiveskill.CPSkillShowTips)(this)).NumericSkillId != 0)
						{
							num = 6;
							continue;
						}
						goto IL_0031;
					}
					IL_0128:
					num = 2;
					continue;
					IL_0031:
					num = 5;
					continue;
					IL_0059:
					num = 4;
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
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.CPSkillShowTips)(this)).NumericSkillId));
					goto IL_0039;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.CPSkillShowTips)(this)).NextShowState));
					goto IL_00ef;
				case 5:
					if (((Cfg.Passiveskill.CPSkillShowTips)(this)).ShowState != 0)
					{
						num = 7;
						continue;
					}
					break;
				case 0:
					if (((Cfg.Passiveskill.CPSkillShowTips)(this)).NextShowState != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00ef;
				default:
					if (((Cfg.Passiveskill.CPSkillShowTips)(this)).NumericSkillId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0039;
				case 3:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 7:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.CPSkillShowTips)(this)).ShowState));
						break;
					}
					IL_0039:
					num = 5;
					continue;
					IL_00ef:
					num = 6;
					continue;
				}
				num = 0;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					if (((Cfg.Passiveskill.CPSkillShowTips)(this)).ShowState != 0)
					{
						num = 3;
						continue;
					}
					goto IL_007b;
				case 0:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Passiveskill.CPSkillShowTips)(this)).NumericSkillId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0161;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.CPSkillShowTips)(this)).ShowState));
					goto IL_007b;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.CPSkillShowTips)(this)).NumericSkillId))))));
					goto IL_0161;
				case 2:
					if (((Cfg.Passiveskill.CPSkillShowTips)(this)).NextShowState != 0)
					{
						num = 6;
						continue;
					}
					goto IL_016c;
				case 6:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.CPSkillShowTips)(this)).NextShowState));
						goto IL_016c;
					}
					IL_016c:
					num = 0;
					continue;
					IL_0161:
					num = 5;
					continue;
					IL_007b:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CPSkillShowTips other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_660_default;
			__obf_state_660_5:
				if (((Cfg.Passiveskill.CPSkillShowTips)(other)).ShowState != 0)
				{
					goto __obf_state_660_2;
				}
				goto IL_00e6;
			__obf_state_660_3:
				((Cfg.Passiveskill.CPSkillShowTips)(this)).NumericSkillId = (((Cfg.Passiveskill.CPSkillShowTips)(other)).NumericSkillId);
				goto IL_00ac;
			__obf_state_660_default:
				if (((Cfg.Passiveskill.CPSkillShowTips)(other)).NumericSkillId != 0)
				{
					goto __obf_state_660_3;
				}
				goto IL_00ac;
			__obf_state_660_2:
				((Cfg.Passiveskill.CPSkillShowTips)(this)).ShowState = (((Cfg.Passiveskill.CPSkillShowTips)(other)).ShowState);
				goto IL_00e6;
			__obf_state_660_6:
				if (((Cfg.Passiveskill.CPSkillShowTips)(other)).NextShowState != 0)
				{
					goto __obf_state_660_4;
				}
				goto IL_00da;
			__obf_state_660_4:
				((Cfg.Passiveskill.CPSkillShowTips)(this)).NextShowState = (((Cfg.Passiveskill.CPSkillShowTips)(other)).NextShowState);
				goto IL_00da;
			__obf_state_660_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00da:
				goto __obf_state_660_0;
			IL_00e6:
				goto __obf_state_660_6;
			IL_00ac:
				goto __obf_state_660_5;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 5:
						num = ((num2 != (uint)(24)) ? 4 : 3);
						continue;
					case 7:
						num = ((num2 == (uint)16) ? 0 : 5);
						continue;
					default:
						num = ((num2 != (uint)8) ? 7 : 6);
						continue;
					case 6:
						((Cfg.Passiveskill.CPSkillShowTips)(this)).NumericSkillId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((Cfg.Passiveskill.CPSkillShowTips)(this)).ShowState = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((Cfg.Passiveskill.CPSkillShowTips)(this)).NextShowState = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
