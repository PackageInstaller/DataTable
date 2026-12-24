namespace Cfg.Script
{
	public sealed class CT_CheckTeamMemberCnt : IMessage<CT_CheckTeamMemberCnt>, IMessage, IEquatable<CT_CheckTeamMemberCnt>, IDeepCloneable<CT_CheckTeamMemberCnt>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckTeamMemberCnt> _parser = new MessageParser<CT_CheckTeamMemberCnt>(() => new CT_CheckTeamMemberCnt());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int NumFieldNumber = 2;

		private int num_;

		public const int BOnlyActiveFieldNumber = 3;

		private bool bOnlyActive_;

		public const int BEnemyFieldNumber = 4;

		private bool bEnemy_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckTeamMemberCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[ExprUtility.Add((-890109571), (890109613))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckTeamMemberCnt.Descriptor;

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
		public int Num
		{
			get
			{
				return num_;
			}
			set
			{
				num_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool BOnlyActive
		{
			get
			{
				return bOnlyActive_;
			}
			set
			{
				bOnlyActive_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool BEnemy
		{
			get
			{
				return bEnemy_;
			}
			set
			{
				bEnemy_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckTeamMemberCnt()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckTeamMemberCnt(CT_CheckTeamMemberCnt other)
			: this()
		{
			invert_ = other.invert_;
			num_ = other.num_;
			bOnlyActive_ = other.bOnlyActive_;
			bEnemy_ = other.bEnemy_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckTeamMemberCnt Clone()
		{
			return new CT_CheckTeamMemberCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckTeamMemberCnt)(this)).Equals((Cfg.Script.CT_CheckTeamMemberCnt)(other as CT_CheckTeamMemberCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckTeamMemberCnt other)
		{
			int num = ((other != null) ? 10 : 2);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((((Cfg.Script.CT_CheckTeamMemberCnt)(this)).BOnlyActive != ((Cfg.Script.CT_CheckTeamMemberCnt)(other)).BOnlyActive) ? 11 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 10:
					num = ((other != this) ? 5 : 9);
					break;
				case 4:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Script.CT_CheckTeamMemberCnt)(this)).Num != ((Cfg.Script.CT_CheckTeamMemberCnt)(other)).Num) ? 3 : 8);
					break;
				case 6:
					num = ((((Cfg.Script.CT_CheckTeamMemberCnt)(this)).BEnemy != ((Cfg.Script.CT_CheckTeamMemberCnt)(other)).BEnemy) ? 7 : 1);
					break;
				case 11:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Script.CT_CheckTeamMemberCnt)(this)).Invert == ((Cfg.Script.CT_CheckTeamMemberCnt)(other)).Invert) ? 0 : 4);
					break;
				case 7:
					return (byte)(0) != 0;
				case 9:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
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
				case 9:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					if (((Cfg.Script.CT_CheckTeamMemberCnt)(this)).BEnemy)
					{
						num = 0;
						continue;
					}
					goto IL_006b;
				case 5:
					if (((Cfg.Script.CT_CheckTeamMemberCnt)(this)).Num != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0082;
				case 4:
					num2 ^= ((Cfg.Script.CT_CheckTeamMemberCnt)(this)).Num.GetHashCode();
					goto IL_0082;
				case 7:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckTeamMemberCnt)(this)).BEnemy.GetHashCode()));
					goto IL_006b;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckTeamMemberCnt)(this)).Invert.GetHashCode()));
					goto IL_0179;
				case 8:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckTeamMemberCnt)(this)).BOnlyActive.GetHashCode()));
					goto IL_0163;
				default:
					num2 = 1;
					if (((Cfg.Script.CT_CheckTeamMemberCnt)(this)).Invert)
					{
						num = 1;
						continue;
					}
					goto IL_0179;
				case 2:
					{
						if (((Cfg.Script.CT_CheckTeamMemberCnt)(this)).BOnlyActive)
						{
							num = 8;
							continue;
						}
						goto IL_0163;
					}
					IL_0082:
					num = 2;
					continue;
					IL_0163:
					num = 6;
					continue;
					IL_0179:
					num = 5;
					continue;
					IL_006b:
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
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					return;
				case 6:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckTeamMemberCnt)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0039;
				case 8:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckTeamMemberCnt)(this)).BOnlyActive ? ((byte)1) : ((byte)0))) != 0);
					break;
				case 1:
					if (((Cfg.Script.CT_CheckTeamMemberCnt)(this)).Num != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00cc;
				case 5:
					if (((Cfg.Script.CT_CheckTeamMemberCnt)(this)).BOnlyActive)
					{
						num = 8;
						continue;
					}
					break;
				case 2:
					if (((Cfg.Script.CT_CheckTeamMemberCnt)(this)).BEnemy)
					{
						num = 0;
						continue;
					}
					goto IL_00e9;
				case 4:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.CT_CheckTeamMemberCnt)(this)).Num));
					goto IL_00cc;
				case 0:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckTeamMemberCnt)(this)).BEnemy ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00e9;
				default:
					if (((Cfg.Script.CT_CheckTeamMemberCnt)(this)).Invert)
					{
						num = 6;
						continue;
					}
					goto IL_0039;
				case 9:
					{
						((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
						return;
					}
					IL_00e9:
					num = 7;
					continue;
					IL_0039:
					num = 1;
					continue;
					IL_00cc:
					num = 5;
					continue;
				}
				num = 2;
			}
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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 9:
					num2 += 2;
					goto IL_004e;
				case 0:
					num2 += 2;
					goto IL_0134;
				case 4:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Script.CT_CheckTeamMemberCnt)(this)).Invert)
					{
						num = 7;
						continue;
					}
					goto IL_0068;
				case 8:
					if (((Cfg.Script.CT_CheckTeamMemberCnt)(this)).BEnemy)
					{
						num = 9;
						continue;
					}
					goto IL_004e;
				case 6:
					if (((Cfg.Script.CT_CheckTeamMemberCnt)(this)).BOnlyActive)
					{
						num = 0;
						continue;
					}
					goto IL_0134;
				case 7:
					num2 += 2;
					goto IL_0068;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Script.CT_CheckTeamMemberCnt)(this)).Num))));
					goto IL_014a;
				case 5:
					{
						if (((Cfg.Script.CT_CheckTeamMemberCnt)(this)).Num != 0)
						{
							num = 2;
							continue;
						}
						goto IL_014a;
					}
					IL_014a:
					num = 6;
					continue;
					IL_0134:
					num = 8;
					continue;
					IL_004e:
					num = 4;
					continue;
					IL_0068:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckTeamMemberCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_534_default;
			__obf_state_534_default:
				if (((Cfg.Script.CT_CheckTeamMemberCnt)(other)).Invert)
				{
					goto __obf_state_534_1;
				}
				goto IL_005e;
			__obf_state_534_7:
				if (((Cfg.Script.CT_CheckTeamMemberCnt)(other)).BEnemy)
				{
					goto __obf_state_534_0;
				}
				goto IL_0037;
			__obf_state_534_6:
				((Cfg.Script.CT_CheckTeamMemberCnt)(this)).BOnlyActive = ((((Cfg.Script.CT_CheckTeamMemberCnt)(other)).BOnlyActive ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0056;
			__obf_state_534_5:
				if (((Cfg.Script.CT_CheckTeamMemberCnt)(other)).Num != 0)
				{
					goto __obf_state_534_3;
				}
				goto IL_0066;
			__obf_state_534_8:
				if (((Cfg.Script.CT_CheckTeamMemberCnt)(other)).BOnlyActive)
				{
					goto __obf_state_534_6;
				}
				goto IL_0056;
			__obf_state_534_3:
				((Cfg.Script.CT_CheckTeamMemberCnt)(this)).Num = (((Cfg.Script.CT_CheckTeamMemberCnt)(other)).Num);
				goto IL_0066;
			__obf_state_534_0:
				((Cfg.Script.CT_CheckTeamMemberCnt)(this)).BEnemy = ((((Cfg.Script.CT_CheckTeamMemberCnt)(other)).BEnemy ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0037;
			__obf_state_534_1:
				((Cfg.Script.CT_CheckTeamMemberCnt)(this)).Invert = ((((Cfg.Script.CT_CheckTeamMemberCnt)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_005e;
			__obf_state_534_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0037:
				goto __obf_state_534_2;
			IL_0066:
				goto __obf_state_534_8;
			IL_0056:
				goto __obf_state_534_7;
			IL_005e:
				goto __obf_state_534_5;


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
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 9;
						continue;
					case 7:
						((Cfg.Script.CT_CheckTeamMemberCnt)(this)).BEnemy = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 3:
						((Cfg.Script.CT_CheckTeamMemberCnt)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 0:
						if (num2 == (uint)16)
						{
							num = 4;
							continue;
						}
						goto IL_0180;
					case 6:
						num = ((num2 == (uint)(24)) ? 5 : 1);
						continue;
					case 1:
						if (num2 == (uint)32)
						{
							num = 7;
							continue;
						}
						goto IL_0180;
					case 4:
						((Cfg.Script.CT_CheckTeamMemberCnt)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)16) ? 6 : 10);
						continue;
					case 5:
						((Cfg.Script.CT_CheckTeamMemberCnt)(this)).BOnlyActive = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 10:
						{
							num = ((num2 == (uint)8) ? 3 : 0);
							continue;
						}
						IL_0180:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
