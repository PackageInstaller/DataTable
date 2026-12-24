namespace Cfg.Commoncondition
{
	public sealed class VtuberOutSiderFavorability : IMessage<VtuberOutSiderFavorability>, IMessage, IEquatable<VtuberOutSiderFavorability>, IDeepCloneable<VtuberOutSiderFavorability>, IBufferMessage
	{
		private static readonly MessageParser<VtuberOutSiderFavorability> _parser = new MessageParser<VtuberOutSiderFavorability>(() => new VtuberOutSiderFavorability());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum ipId_;

		public const int FavorabilityLevelFieldNumber = 2;

		private int favorabilityLevel_;

		[DebuggerNonUserCode]
		public static MessageParser<VtuberOutSiderFavorability> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[26];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.VtuberOutSiderFavorability.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FavorabilityLevel
		{
			get
			{
				return favorabilityLevel_;
			}
			set
			{
				favorabilityLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public VtuberOutSiderFavorability()
		{
		}

		[DebuggerNonUserCode]
		public VtuberOutSiderFavorability(VtuberOutSiderFavorability other)
			: this()
		{
			ipId_ = other.ipId_;
			favorabilityLevel_ = other.favorabilityLevel_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public VtuberOutSiderFavorability Clone()
		{
			return new VtuberOutSiderFavorability(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.VtuberOutSiderFavorability)(this)).Equals((Cfg.Commoncondition.VtuberOutSiderFavorability)(other as VtuberOutSiderFavorability));
		}

		[DebuggerNonUserCode]
		public bool Equals(VtuberOutSiderFavorability other)
		{
			int num = ((other == null) ? 6 : 0);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(1) != 0;
				case 5:
					num = ((((Cfg.Commoncondition.VtuberOutSiderFavorability)(this)).IpId != ((Cfg.Commoncondition.VtuberOutSiderFavorability)(other)).IpId) ? 4 : 2);
					break;
				case 4:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 5 : 7);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((Cfg.Commoncondition.VtuberOutSiderFavorability)(this)).FavorabilityLevel != ((Cfg.Commoncondition.VtuberOutSiderFavorability)(other)).FavorabilityLevel) ? 1 : 3);
					break;
				case 1:
					return (byte)(0) != 0;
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
					num2 ^= ((Cfg.Commoncondition.VtuberOutSiderFavorability)(this)).IpId.GetHashCode();
					goto IL_0061;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					num2 ^= ((Cfg.Commoncondition.VtuberOutSiderFavorability)(this)).FavorabilityLevel.GetHashCode();
					goto IL_00d7;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.VtuberOutSiderFavorability)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 1;
						continue;
					}
					goto IL_0061;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					{
						if (((Cfg.Commoncondition.VtuberOutSiderFavorability)(this)).FavorabilityLevel != 0)
						{
							num = 4;
							continue;
						}
						goto IL_00d7;
					}
					IL_0061:
					num = 2;
					continue;
					IL_00d7:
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
						goto __obf_state_1225_default;
			__obf_state_1225_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoncondition.VtuberOutSiderFavorability)(this)).IpId));
				goto IL_00eb;
			__obf_state_1225_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1225_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.VtuberOutSiderFavorability)(this)).FavorabilityLevel));
				goto IL_006a;
			__obf_state_1225_4:
				if (((Cfg.Commoncondition.VtuberOutSiderFavorability)(this)).FavorabilityLevel != 0)
				{
					goto __obf_state_1225_3;
				}
				goto IL_006a;
			__obf_state_1225_default:
				if (((Cfg.Commoncondition.VtuberOutSiderFavorability)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1225_2;
				}
				goto IL_00eb;
			__obf_state_1225_1:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1225_0;
					}
					return;
				}
			IL_00eb:
				goto __obf_state_1225_4;
			IL_006a:
				goto __obf_state_1225_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoncondition.VtuberOutSiderFavorability)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 1;
						continue;
					}
					goto IL_0107;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoncondition.VtuberOutSiderFavorability)(this)).IpId))));
					goto IL_0107;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.VtuberOutSiderFavorability)(this)).FavorabilityLevel));
					goto IL_00e7;
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					if (((Cfg.Commoncondition.VtuberOutSiderFavorability)(this)).FavorabilityLevel != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00e7;
				case 0:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0107:
					num = 4;
					continue;
					IL_00e7:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(VtuberOutSiderFavorability other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1226_default;
			__obf_state_1226_1:
				((Cfg.Commoncondition.VtuberOutSiderFavorability)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Commoncondition.VtuberOutSiderFavorability)(other)).IpId);
				goto IL_0076;
			__obf_state_1226_0:
				if (((Cfg.Commoncondition.VtuberOutSiderFavorability)(other)).FavorabilityLevel != 0)
				{
					goto __obf_state_1226_4;
				}
				goto IL_0027;
			__obf_state_1226_default:
				if (((Cfg.Commoncondition.VtuberOutSiderFavorability)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1226_1;
				}
				goto IL_0076;
			__obf_state_1226_4:
				((Cfg.Commoncondition.VtuberOutSiderFavorability)(this)).FavorabilityLevel = (((Cfg.Commoncondition.VtuberOutSiderFavorability)(other)).FavorabilityLevel);
				goto IL_0027;
			__obf_state_1226_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0076:
				goto __obf_state_1226_0;
			IL_0027:
				goto __obf_state_1226_2;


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
					case 3:
						((Cfg.Commoncondition.VtuberOutSiderFavorability)(this)).FavorabilityLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 5 : 4);
						continue;
					case 4:
						num = ((num2 == (uint)16) ? 3 : 1);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((Cfg.Commoncondition.VtuberOutSiderFavorability)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					}
					break;
				}
			}
		}
	}
}
