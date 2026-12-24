namespace Cfg.Script
{
	public sealed class AT_AddTeamHpByBoardStar : IMessage<AT_AddTeamHpByBoardStar>, IMessage, IEquatable<AT_AddTeamHpByBoardStar>, IDeepCloneable<AT_AddTeamHpByBoardStar>, IBufferMessage
	{
		private static readonly MessageParser<AT_AddTeamHpByBoardStar> _parser = new MessageParser<AT_AddTeamHpByBoardStar>(() => new AT_AddTeamHpByBoardStar());

		private UnknownFieldSet _unknownFields;

		public const int TeamHpPerStarFieldNumber = 1;

		private int teamHpPerStar_;

		public const int StarIntervalFieldNumber = 2;

		private int starInterval_;

		public const int StartStarFieldNumber = 3;

		private int startStar_;

		[DebuggerNonUserCode]
		public static MessageParser<AT_AddTeamHpByBoardStar> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[0x7FE0CA88 ^ 2145438343];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.AT_AddTeamHpByBoardStar.Descriptor;

		[DebuggerNonUserCode]
		public int TeamHpPerStar
		{
			get
			{
				return teamHpPerStar_;
			}
			set
			{
				teamHpPerStar_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StarInterval
		{
			get
			{
				return starInterval_;
			}
			set
			{
				starInterval_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StartStar
		{
			get
			{
				return startStar_;
			}
			set
			{
				startStar_ = value;
			}
		}

		[DebuggerNonUserCode]
		public AT_AddTeamHpByBoardStar()
		{
		}

		[DebuggerNonUserCode]
		public AT_AddTeamHpByBoardStar(AT_AddTeamHpByBoardStar other)
			: this()
		{
			teamHpPerStar_ = other.teamHpPerStar_;
			starInterval_ = other.starInterval_;
			startStar_ = other.startStar_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AT_AddTeamHpByBoardStar Clone()
		{
			return new AT_AddTeamHpByBoardStar(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).Equals((Cfg.Script.AT_AddTeamHpByBoardStar)(other as AT_AddTeamHpByBoardStar));
		}

		[DebuggerNonUserCode]
		public bool Equals(AT_AddTeamHpByBoardStar other)
		{
			int num = ((other == null) ? 9 : 8);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).TeamHpPerStar != ((Cfg.Script.AT_AddTeamHpByBoardStar)(other)).TeamHpPerStar) ? 0 : 3);
					break;
				case 8:
					num = ((other == this) ? 1 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).StartStar == ((Cfg.Script.AT_AddTeamHpByBoardStar)(other)).StartStar) ? 2 : 4);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).StarInterval != ((Cfg.Script.AT_AddTeamHpByBoardStar)(other)).StarInterval) ? 7 : 5);
					break;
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
				case 5:
					num2 ^= ((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).TeamHpPerStar.GetHashCode();
					goto IL_002e;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 7:
					if (((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).StarInterval != 0)
					{
						num = 4;
						continue;
					}
					goto IL_006a;
				case 6:
					if (((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).StartStar != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0113;
				default:
					num2 = 1;
					if (((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).TeamHpPerStar != 0)
					{
						num = 5;
						continue;
					}
					goto IL_002e;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).StartStar.GetHashCode()));
					goto IL_0113;
				case 4:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).StarInterval.GetHashCode()));
						goto IL_006a;
					}
					IL_006a:
					num = 6;
					continue;
					IL_0113:
					num = 1;
					continue;
					IL_002e:
					num = 7;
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
						goto __obf_state_481_default;
			__obf_state_481_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).TeamHpPerStar));
				goto IL_00fe;
			__obf_state_481_4:
				if (_unknownFields != null)
				{
					goto __obf_state_481_3;
				}
				return;
			__obf_state_481_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_481_default:
				if (((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).TeamHpPerStar != 0)
				{
					goto __obf_state_481_5;
				}
				goto IL_00fe;
			__obf_state_481_7:
				if (((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).StarInterval != 0)
				{
					goto __obf_state_481_0;
				}
				goto IL_00e8;
			__obf_state_481_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).StartStar));
				goto IL_007e;
			__obf_state_481_6:
				if (((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).StartStar != 0)
				{
					goto __obf_state_481_2;
				}
				goto IL_007e;
			__obf_state_481_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).StarInterval));
					goto IL_00e8;
				}
			IL_007e:
				goto __obf_state_481_4;
			IL_00fe:
				goto __obf_state_481_7;
			IL_00e8:
				goto __obf_state_481_6;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).StarInterval));
					goto IL_0031;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).TeamHpPerStar))));
					goto IL_0041;
				case 7:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).TeamHpPerStar != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0041;
				case 0:
					if (((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).StartStar != 0)
					{
						num = 6;
						continue;
					}
					goto IL_006f;
				case 3:
					if (((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).StarInterval != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0031;
				case 6:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).StartStar));
						goto IL_006f;
					}
					IL_0041:
					num = 3;
					continue;
					IL_006f:
					num = 7;
					continue;
					IL_0031:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AT_AddTeamHpByBoardStar other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_482_default;
			__obf_state_482_2:
				if (((Cfg.Script.AT_AddTeamHpByBoardStar)(other)).StartStar != 0)
				{
					goto __obf_state_482_0;
				}
				goto IL_00cf;
			__obf_state_482_1:
				((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).TeamHpPerStar = (((Cfg.Script.AT_AddTeamHpByBoardStar)(other)).TeamHpPerStar);
				goto IL_005f;
			__obf_state_482_5:
				((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).StarInterval = (((Cfg.Script.AT_AddTeamHpByBoardStar)(other)).StarInterval);
				goto IL_004f;
			__obf_state_482_6:
				if (((Cfg.Script.AT_AddTeamHpByBoardStar)(other)).StarInterval != 0)
				{
					goto __obf_state_482_5;
				}
				goto IL_004f;
			__obf_state_482_0:
				((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).StartStar = (((Cfg.Script.AT_AddTeamHpByBoardStar)(other)).StartStar);
				goto IL_00cf;
			__obf_state_482_default:
				if (((Cfg.Script.AT_AddTeamHpByBoardStar)(other)).TeamHpPerStar != 0)
				{
					goto __obf_state_482_1;
				}
				goto IL_005f;
			__obf_state_482_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00cf:
				goto __obf_state_482_4;
			IL_004f:
				goto __obf_state_482_2;
			IL_005f:
				goto __obf_state_482_6;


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
					default:
						num = ((num2 != (uint)8) ? 2 : 1);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					case 2:
						num = ((num2 != (uint)16) ? 7 : 0);
						continue;
					case 0:
						((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).StarInterval = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 != (uint)(24)) ? 5 : 3);
						continue;
					case 1:
						((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).TeamHpPerStar = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((Cfg.Script.AT_AddTeamHpByBoardStar)(this)).StartStar = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
