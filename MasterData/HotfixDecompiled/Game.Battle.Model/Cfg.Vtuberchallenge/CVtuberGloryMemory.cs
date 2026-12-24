namespace Cfg.Vtuberchallenge
{
	public sealed class CVtuberGloryMemory : IMessage<CVtuberGloryMemory>, IMessage, IEquatable<CVtuberGloryMemory>, IDeepCloneable<CVtuberGloryMemory>, IBufferMessage
	{
		private static readonly MessageParser<CVtuberGloryMemory> _parser = new MessageParser<CVtuberGloryMemory>(() => new CVtuberGloryMemory());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int NameFieldNumber = 2;

		private string name_ = "";

		public const int PresetTeamIdFieldNumber = 3;

		private int presetTeamId_;

		public const int BattleIDFieldNumber = 4;

		private int battleID_;

		[DebuggerNonUserCode]
		public static MessageParser<CVtuberGloryMemory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgVtuberchallengeReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CVtuberGloryMemory.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Name
		{
			get
			{
				return name_;
			}
			set
			{
				name_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int PresetTeamId
		{
			get
			{
				return presetTeamId_;
			}
			set
			{
				presetTeamId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BattleID
		{
			get
			{
				return battleID_;
			}
			set
			{
				battleID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CVtuberGloryMemory()
		{
		}

		[DebuggerNonUserCode]
		public CVtuberGloryMemory(CVtuberGloryMemory other)
			: this()
		{
			iD_ = other.iD_;
			name_ = other.name_;
			presetTeamId_ = other.presetTeamId_;
			battleID_ = other.battleID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CVtuberGloryMemory Clone()
		{
			return new CVtuberGloryMemory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CVtuberGloryMemory)(this)).Equals((CVtuberGloryMemory)(other as CVtuberGloryMemory));
		}

		[DebuggerNonUserCode]
		public bool Equals(CVtuberGloryMemory other)
		{
			int num = ((other != null) ? 7 : 11);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!(((CVtuberGloryMemory)(this)).Name != ((CVtuberGloryMemory)(other)).Name)) ? 5 : 9);
					break;
				case 7:
					num = ((other == this) ? 4 : 8);
					break;
				case 5:
					num = ((((CVtuberGloryMemory)(this)).PresetTeamId == ((CVtuberGloryMemory)(other)).PresetTeamId) ? 6 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((((CVtuberGloryMemory)(this)).BattleID != ((CVtuberGloryMemory)(other)).BattleID) ? 2 : 10);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 8:
					num = ((((CVtuberGloryMemory)(this)).ID != ((CVtuberGloryMemory)(other)).ID) ? 3 : 1);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 9:
					return (byte)(0) != 0;
				case 10:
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
					if (((CVtuberGloryMemory)(this)).Name.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00ca;
				case 0:
					num2 = ExprUtility.Xor((num2), (((CVtuberGloryMemory)(this)).ID.GetHashCode()));
					goto IL_011c;
				case 8:
					num2 ^= ((CVtuberGloryMemory)(this)).PresetTeamId.GetHashCode();
					goto IL_0127;
				case 9:
					if (((CVtuberGloryMemory)(this)).PresetTeamId != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0127;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 7:
					if (((CVtuberGloryMemory)(this)).BattleID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00bf;
				case 4:
					num2 ^= ((CVtuberGloryMemory)(this)).BattleID.GetHashCode();
					goto IL_00bf;
				case 6:
					num2 ^= ((CVtuberGloryMemory)(this)).Name.GetHashCode();
					goto IL_00ca;
				default:
					{
						num2 = 1;
						if (((CVtuberGloryMemory)(this)).ID != 0)
						{
							num = 0;
							continue;
						}
						goto IL_011c;
					}
					IL_011c:
					num = 1;
					continue;
					IL_00bf:
					num = 5;
					continue;
					IL_00ca:
					num = 9;
					continue;
					IL_0127:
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
						goto __obf_state_32_default;
			__obf_state_32_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_32_default:
				if (((CVtuberGloryMemory)(this)).ID != 0)
				{
					goto __obf_state_32_5;
				}
				goto IL_007d;
			__obf_state_32_8:
				if (((CVtuberGloryMemory)(this)).BattleID != 0)
				{
					goto __obf_state_32_0;
				}
				goto IL_004c;
			__obf_state_32_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CVtuberGloryMemory)(this)).BattleID));
				goto IL_004c;
			__obf_state_32_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CVtuberGloryMemory)(this)).PresetTeamId));
				goto IL_013a;
			__obf_state_32_2:
				if (((CVtuberGloryMemory)(this)).Name.Length != 0)
				{
					goto __obf_state_32_4;
				}
				goto IL_00b8;
			__obf_state_32_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CVtuberGloryMemory)(this)).ID));
				goto IL_007d;
			__obf_state_32_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CVtuberGloryMemory)(this)).Name));
				goto IL_00b8;
			__obf_state_32_9:
				if (_unknownFields != null)
				{
					goto __obf_state_32_7;
				}
				return;
			__obf_state_32_3:
				{
					if (((CVtuberGloryMemory)(this)).PresetTeamId != 0)
					{
						goto __obf_state_32_6;
					}
					goto IL_013a;
				}
			IL_004c:
				goto __obf_state_32_9;
			IL_00b8:
				goto __obf_state_32_3;
			IL_013a:
				goto __obf_state_32_8;
			IL_007d:
				goto __obf_state_32_2;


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
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CVtuberGloryMemory)(this)).ID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0036;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((CVtuberGloryMemory)(this)).Name));
					goto IL_00d8;
				case 9:
					if (((CVtuberGloryMemory)(this)).BattleID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00b3;
				case 8:
					if (((CVtuberGloryMemory)(this)).PresetTeamId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0141;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CVtuberGloryMemory)(this)).ID))));
					goto IL_0036;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CVtuberGloryMemory)(this)).BattleID))));
					goto IL_00b3;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CVtuberGloryMemory)(this)).PresetTeamId))));
					goto IL_0141;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 7:
					{
						if (((CVtuberGloryMemory)(this)).Name.Length != 0)
						{
							num = 4;
							continue;
						}
						goto IL_00d8;
					}
					IL_0141:
					num = 9;
					continue;
					IL_0036:
					num = 7;
					continue;
					IL_00b3:
					num = 3;
					continue;
					IL_00d8:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CVtuberGloryMemory other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_33_default;
			__obf_state_33_7:
				if (((CVtuberGloryMemory)(other)).BattleID != 0)
				{
					goto __obf_state_33_6;
				}
				goto IL_0042;
			__obf_state_33_3:
				((CVtuberGloryMemory)(this)).Name = (string)(((CVtuberGloryMemory)(other)).Name);
				goto IL_00d5;
			__obf_state_33_6:
				((CVtuberGloryMemory)(this)).BattleID = (((CVtuberGloryMemory)(other)).BattleID);
				goto IL_0042;
			__obf_state_33_8:
				((CVtuberGloryMemory)(this)).PresetTeamId = (((CVtuberGloryMemory)(other)).PresetTeamId);
				goto IL_0136;
			__obf_state_33_5:
				if (((CVtuberGloryMemory)(other)).Name.Length != 0)
				{
					goto __obf_state_33_3;
				}
				goto IL_00d5;
			__obf_state_33_default:
				if (((CVtuberGloryMemory)(other)).ID != 0)
				{
					goto __obf_state_33_2;
				}
				goto IL_0061;
			__obf_state_33_2:
				((CVtuberGloryMemory)(this)).ID = (((CVtuberGloryMemory)(other)).ID);
				goto IL_0061;
			__obf_state_33_1:
				if (((CVtuberGloryMemory)(other)).PresetTeamId != 0)
				{
					goto __obf_state_33_8;
				}
				goto IL_0136;
			__obf_state_33_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00d5:
				goto __obf_state_33_1;
			IL_0061:
				goto __obf_state_33_5;
			IL_0042:
				goto __obf_state_33_4;
			IL_0136:
				goto __obf_state_33_7;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 10:
						if (num2 != (uint)32)
						{
							goto IL_00b7;
						}
						num = 7;
						continue;
					case 6:
						num = ((num2 != (uint)(24)) ? 10 : 2);
						continue;
					case 7:
						((CVtuberGloryMemory)(this)).BattleID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((CVtuberGloryMemory)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 4:
						((CVtuberGloryMemory)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 != (uint)8) ? 5 : 4);
						continue;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if (num2 == (uint)18)
						{
							num = 3;
							continue;
						}
						goto IL_00b7;
					default:
						num = ((num2 > (uint)18) ? 6 : 1);
						continue;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 2:
						{
							((CVtuberGloryMemory)(this)).PresetTeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_00b7:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
