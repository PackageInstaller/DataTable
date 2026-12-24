namespace Cfg.IpCharacter
{
	public sealed class CCharacterFavorLevel : IMessage<CCharacterFavorLevel>, IMessage, IEquatable<CCharacterFavorLevel>, IDeepCloneable<CCharacterFavorLevel>, IBufferMessage
	{
		private static readonly MessageParser<CCharacterFavorLevel> _parser = new MessageParser<CCharacterFavorLevel>(() => new CCharacterFavorLevel());

		private UnknownFieldSet _unknownFields;

		public const int LevelIDFieldNumber = 1;

		private int levelID_;

		public const int ExperienceFieldNumber = 2;

		private int experience_;

		[DebuggerNonUserCode]
		public static MessageParser<CCharacterFavorLevel> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.CCharacterFavorLevel.Descriptor;

		[DebuggerNonUserCode]
		public int LevelID
		{
			get
			{
				return levelID_;
			}
			set
			{
				levelID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Experience
		{
			get
			{
				return experience_;
			}
			set
			{
				experience_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CCharacterFavorLevel()
		{
		}

		[DebuggerNonUserCode]
		public CCharacterFavorLevel(CCharacterFavorLevel other)
			: this()
		{
			levelID_ = other.levelID_;
			experience_ = other.experience_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCharacterFavorLevel Clone()
		{
			return new CCharacterFavorLevel(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.IpCharacter.CCharacterFavorLevel)(this)).Equals((Cfg.IpCharacter.CCharacterFavorLevel)(other as CCharacterFavorLevel));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCharacterFavorLevel other)
		{
			int num = ((other != null) ? 6 : 3);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((Cfg.IpCharacter.CCharacterFavorLevel)(this)).Experience != ((Cfg.IpCharacter.CCharacterFavorLevel)(other)).Experience) ? 2 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((other == this) ? 0 : 4);
					break;
				case 4:
					num = ((((Cfg.IpCharacter.CCharacterFavorLevel)(this)).LevelID == ((Cfg.IpCharacter.CCharacterFavorLevel)(other)).LevelID) ? 5 : 7);
					break;
				case 0:
					return (byte)(1) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 ^= ((Cfg.IpCharacter.CCharacterFavorLevel)(this)).LevelID.GetHashCode();
					goto IL_006d;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 4:
					if (((Cfg.IpCharacter.CCharacterFavorLevel)(this)).Experience != 0)
					{
						num = 5;
						continue;
					}
					goto IL_005d;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.IpCharacter.CCharacterFavorLevel)(this)).LevelID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_006d;
				case 5:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.CCharacterFavorLevel)(this)).Experience.GetHashCode()));
						goto IL_005d;
					}
					IL_006d:
					num = 4;
					continue;
					IL_005d:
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
						goto __obf_state_810_default;
			__obf_state_810_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CCharacterFavorLevel)(this)).LevelID));
				goto IL_00ba;
			__obf_state_810_0:
				if (_unknownFields != null)
				{
					goto __obf_state_810_2;
				}
				return;
			__obf_state_810_3:
				if (((Cfg.IpCharacter.CCharacterFavorLevel)(this)).Experience != 0)
				{
					goto __obf_state_810_4;
				}
				goto IL_009c;
			__obf_state_810_default:
				if (((Cfg.IpCharacter.CCharacterFavorLevel)(this)).LevelID != 0)
				{
					goto __obf_state_810_5;
				}
				goto IL_00ba;
			__obf_state_810_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_810_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CCharacterFavorLevel)(this)).Experience));
					goto IL_009c;
				}
			IL_00ba:
				goto __obf_state_810_3;
			IL_009c:
				goto __obf_state_810_0;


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
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.IpCharacter.CCharacterFavorLevel)(this)).LevelID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00d5;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CCharacterFavorLevel)(this)).LevelID))));
					goto IL_00d5;
				case 4:
					if (((Cfg.IpCharacter.CCharacterFavorLevel)(this)).Experience != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0056;
				case 5:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CCharacterFavorLevel)(this)).Experience))));
						goto IL_0056;
					}
					IL_0056:
					num = 3;
					continue;
					IL_00d5:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCharacterFavorLevel other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_811_default;
			__obf_state_811_2:
				((Cfg.IpCharacter.CCharacterFavorLevel)(this)).Experience = (((Cfg.IpCharacter.CCharacterFavorLevel)(other)).Experience);
				goto IL_0090;
			__obf_state_811_default:
				if (((Cfg.IpCharacter.CCharacterFavorLevel)(other)).LevelID != 0)
				{
					goto __obf_state_811_1;
				}
				goto IL_002f;
			__obf_state_811_4:
				if (((Cfg.IpCharacter.CCharacterFavorLevel)(other)).Experience != 0)
				{
					goto __obf_state_811_2;
				}
				goto IL_0090;
			__obf_state_811_1:
				((Cfg.IpCharacter.CCharacterFavorLevel)(this)).LevelID = (((Cfg.IpCharacter.CCharacterFavorLevel)(other)).LevelID);
				goto IL_002f;
			__obf_state_811_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0090:
				goto __obf_state_811_3;
			IL_002f:
				goto __obf_state_811_4;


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
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 2:
						((Cfg.IpCharacter.CCharacterFavorLevel)(this)).LevelID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.IpCharacter.CCharacterFavorLevel)(this)).Experience = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)16) ? 3 : 1);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
