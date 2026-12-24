namespace Cfg.IpCharacter
{
	public sealed class CUnlockIPCharacterInfo : IMessage<CUnlockIPCharacterInfo>, IMessage, IEquatable<CUnlockIPCharacterInfo>, IDeepCloneable<CUnlockIPCharacterInfo>, IBufferMessage
	{
		private static readonly MessageParser<CUnlockIPCharacterInfo> _parser = new MessageParser<CUnlockIPCharacterInfo>(() => new CUnlockIPCharacterInfo());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private IPCharacterEnum id_;

		public const int NameFieldNumber = 2;

		private string name_ = "";

		public const int LeaderStatusIDFieldNumber = 3;

		private int leaderStatusID_;

		public const int PlayPlotIdFieldNumber = 4;

		private int playPlotId_;

		public const int AppearanceFieldNumber = 5;

		private int appearance_;

		public const int VTypeIDFieldNumber = 6;

		private int vTypeID_;

		public const int UnlockRequirementsFieldNumber = 7;

		private static readonly FieldCodec<IPCharacterEnum> _repeated_unlockRequirements_codec = FieldCodec.ForEnum(((uint)56), (Func<Cfg.IpCharacter.IPCharacterEnum, int>)((Func<IPCharacterEnum, int>)((IPCharacterEnum x) => (int)x)), (Func<int, Cfg.IpCharacter.IPCharacterEnum>)((Func<int, IPCharacterEnum>)((int x) => (IPCharacterEnum)x)));

		private readonly RepeatedField<IPCharacterEnum> unlockRequirements_ = new RepeatedField<IPCharacterEnum>();

		[DebuggerNonUserCode]
		public static MessageParser<CUnlockIPCharacterInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[24];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CUnlockIPCharacterInfo.Descriptor;

		[DebuggerNonUserCode]
		public IPCharacterEnum Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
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
		public int LeaderStatusID
		{
			get
			{
				return leaderStatusID_;
			}
			set
			{
				leaderStatusID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PlayPlotId
		{
			get
			{
				return playPlotId_;
			}
			set
			{
				playPlotId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Appearance
		{
			get
			{
				return appearance_;
			}
			set
			{
				appearance_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int VTypeID
		{
			get
			{
				return vTypeID_;
			}
			set
			{
				vTypeID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<IPCharacterEnum> UnlockRequirements => unlockRequirements_;

		[DebuggerNonUserCode]
		public CUnlockIPCharacterInfo()
		{
		}

		[DebuggerNonUserCode]
		public CUnlockIPCharacterInfo(CUnlockIPCharacterInfo other)
			: this()
		{
			id_ = other.id_;
			name_ = other.name_;
			leaderStatusID_ = other.leaderStatusID_;
			playPlotId_ = other.playPlotId_;
			appearance_ = other.appearance_;
			vTypeID_ = other.vTypeID_;
			unlockRequirements_ = ((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(other.unlockRequirements_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CUnlockIPCharacterInfo Clone()
		{
			return new CUnlockIPCharacterInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CUnlockIPCharacterInfo)(this)).Equals((CUnlockIPCharacterInfo)(other as CUnlockIPCharacterInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(CUnlockIPCharacterInfo other)
		{
			int num = ((other != null) ? 5 : 7);
			while (true)
			{
				switch (num)
				{
				case 16:
					return (byte)(1) != 0;
				case 2:
					num = ((!(((CUnlockIPCharacterInfo)(this)).Name != ((CUnlockIPCharacterInfo)(other)).Name)) ? 6 : 4);
					break;
				case 3:
					return (byte)(0) != 0;
				case 14:
					num = ((((CUnlockIPCharacterInfo)(this)).Id != ((CUnlockIPCharacterInfo)(other)).Id) ? 0 : 2);
					break;
				case 12:
					num = ((((CUnlockIPCharacterInfo)(this)).PlayPlotId != ((CUnlockIPCharacterInfo)(other)).PlayPlotId) ? 8 : 1);
					break;
				case 1:
					num = ((((CUnlockIPCharacterInfo)(this)).Appearance == ((CUnlockIPCharacterInfo)(other)).Appearance) ? 11 : 13);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((((CUnlockIPCharacterInfo)(this)).VTypeID != ((CUnlockIPCharacterInfo)(other)).VTypeID) ? 15 : 9);
					break;
				case 9:
					num = (((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(unlockRequirements_)).Equals((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(other.unlockRequirements_)) ? 17 : 3);
					break;
				case 13:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other != this) ? 14 : 16);
					break;
				case 10:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 6:
					num = ((((CUnlockIPCharacterInfo)(this)).LeaderStatusID != ((CUnlockIPCharacterInfo)(other)).LeaderStatusID) ? 10 : 12);
					break;
				case 8:
					return (byte)(0) != 0;
				case 17:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (((CUnlockIPCharacterInfo)(this)).LeaderStatusID != 0)
					{
						num = 13;
						continue;
					}
					goto IL_022e;
				case 1:
					num2 ^= ((CUnlockIPCharacterInfo)(this)).Name.GetHashCode();
					goto IL_01eb;
				case 12:
					num2 = ExprUtility.Xor((num2), (((CUnlockIPCharacterInfo)(this)).Id.GetHashCode()));
					goto IL_0223;
				case 3:
					if (((CUnlockIPCharacterInfo)(this)).Name.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01eb;
				case 0:
					num2 ^= ((CUnlockIPCharacterInfo)(this)).VTypeID.GetHashCode();
					goto IL_0218;
				case 4:
					num2 ^= ((CUnlockIPCharacterInfo)(this)).PlayPlotId.GetHashCode();
					goto IL_00dd;
				default:
					num2 = 1;
					if (((CUnlockIPCharacterInfo)(this)).Id != IPCharacterEnum.None)
					{
						num = 12;
						continue;
					}
					goto IL_0223;
				case 2:
					if (((CUnlockIPCharacterInfo)(this)).Appearance != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0131;
				case 13:
					num2 ^= ((CUnlockIPCharacterInfo)(this)).LeaderStatusID.GetHashCode();
					goto IL_022e;
				case 7:
					num2 ^= unlockRequirements_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 6:
					if (((CUnlockIPCharacterInfo)(this)).PlayPlotId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00dd;
				case 11:
					num2 ^= ((CUnlockIPCharacterInfo)(this)).Appearance.GetHashCode();
					goto IL_0131;
				case 9:
					if (((CUnlockIPCharacterInfo)(this)).VTypeID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0218;
				case 5:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0223:
					num = 3;
					continue;
					IL_01eb:
					num = 10;
					continue;
					IL_0131:
					num = 9;
					continue;
					IL_00dd:
					num = 2;
					continue;
					IL_0218:
					num = 7;
					continue;
					IL_022e:
					num = 6;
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
						goto __obf_state_850_default;
			__obf_state_850_9:
				if (((CUnlockIPCharacterInfo)(this)).LeaderStatusID != 0)
				{
					goto __obf_state_850_13;
				}
				goto IL_006b;
			__obf_state_850_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CUnlockIPCharacterInfo)(this)).Id));
				goto IL_0049;
			__obf_state_850_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_850_4:
				((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(unlockRequirements_)).WriteTo(ref output, (FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_unlockRequirements_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_850_0;
				}
				return;
			__obf_state_850_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CUnlockIPCharacterInfo)(this)).VTypeID));
				goto IL_015e;
			__obf_state_850_default:
				if (((CUnlockIPCharacterInfo)(this)).Id != IPCharacterEnum.None)
				{
					goto __obf_state_850_10;
				}
				goto IL_0049;
			__obf_state_850_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CUnlockIPCharacterInfo)(this)).Appearance));
				goto IL_0192;
			__obf_state_850_6:
				if (((CUnlockIPCharacterInfo)(this)).Name.Length != 0)
				{
					goto __obf_state_850_2;
				}
				goto IL_027d;
			__obf_state_850_5:
				if (((CUnlockIPCharacterInfo)(this)).Appearance != 0)
				{
					goto __obf_state_850_11;
				}
				goto IL_0192;
			__obf_state_850_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CUnlockIPCharacterInfo)(this)).Name));
				goto IL_027d;
			__obf_state_850_7:
				if (((CUnlockIPCharacterInfo)(this)).VTypeID != 0)
				{
					goto __obf_state_850_12;
				}
				goto IL_015e;
			__obf_state_850_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CUnlockIPCharacterInfo)(this)).LeaderStatusID));
				goto IL_006b;
			__obf_state_850_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CUnlockIPCharacterInfo)(this)).PlayPlotId));
				goto IL_0293;
			__obf_state_850_3:
				{
					if (((CUnlockIPCharacterInfo)(this)).PlayPlotId != 0)
					{
						goto __obf_state_850_8;
					}
					goto IL_0293;
				}
			IL_006b:
				goto __obf_state_850_3;
			IL_0293:
				goto __obf_state_850_5;
			IL_0049:
				goto __obf_state_850_6;
			IL_027d:
				goto __obf_state_850_9;
			IL_0192:
				goto __obf_state_850_7;
			IL_015e:
				goto __obf_state_850_4;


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
				case 11:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CUnlockIPCharacterInfo)(this)).Appearance))));
					goto IL_0203;
				case 8:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CUnlockIPCharacterInfo)(this)).PlayPlotId));
					goto IL_0190;
				case 0:
					num2 += ((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(unlockRequirements_)).CalculateSize((FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_unlockRequirements_codec));
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((CUnlockIPCharacterInfo)(this)).Id))));
					goto IL_02bb;
				case 10:
					if (((CUnlockIPCharacterInfo)(this)).LeaderStatusID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0122;
				case 9:
					if (((CUnlockIPCharacterInfo)(this)).Name.Length != 0)
					{
						num = 12;
						continue;
					}
					goto IL_01f8;
				case 13:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CUnlockIPCharacterInfo)(this)).VTypeID))));
					goto IL_01d7;
				case 2:
					if (((CUnlockIPCharacterInfo)(this)).VTypeID != 0)
					{
						num = 13;
						continue;
					}
					goto IL_01d7;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CUnlockIPCharacterInfo)(this)).Id != IPCharacterEnum.None)
					{
						num = 4;
						continue;
					}
					goto IL_02bb;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CUnlockIPCharacterInfo)(this)).LeaderStatusID));
					goto IL_0122;
				case 5:
					if (((CUnlockIPCharacterInfo)(this)).Appearance != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0203;
				case 12:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((CUnlockIPCharacterInfo)(this)).Name))));
					goto IL_01f8;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					{
						if (((CUnlockIPCharacterInfo)(this)).PlayPlotId != 0)
						{
							num = 8;
							continue;
						}
						goto IL_0190;
					}
					IL_02bb:
					num = 9;
					continue;
					IL_0203:
					num = 2;
					continue;
					IL_01d7:
					num = 0;
					continue;
					IL_0190:
					num = 5;
					continue;
					IL_01f8:
					num = 10;
					continue;
					IL_0122:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CUnlockIPCharacterInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_851_default;
			__obf_state_851_5:
				if (((CUnlockIPCharacterInfo)(other)).Name.Length != 0)
				{
					goto __obf_state_851_7;
				}
				goto IL_005e;
			__obf_state_851_0:
				if (((CUnlockIPCharacterInfo)(other)).VTypeID != 0)
				{
					goto __obf_state_851_9;
				}
				goto IL_0148;
			__obf_state_851_11:
				if (((CUnlockIPCharacterInfo)(other)).LeaderStatusID != 0)
				{
					goto __obf_state_851_8;
				}
				goto IL_012a;
			__obf_state_851_3:
				if (((CUnlockIPCharacterInfo)(other)).Appearance != 0)
				{
					goto __obf_state_851_2;
				}
				goto IL_0081;
			__obf_state_851_default:
				if (((CUnlockIPCharacterInfo)(other)).Id != IPCharacterEnum.None)
				{
					goto __obf_state_851_6;
				}
				goto IL_00aa;
			__obf_state_851_2:
				((CUnlockIPCharacterInfo)(this)).Appearance = (((CUnlockIPCharacterInfo)(other)).Appearance);
				goto IL_0081;
			__obf_state_851_9:
				((CUnlockIPCharacterInfo)(this)).VTypeID = (((CUnlockIPCharacterInfo)(other)).VTypeID);
				goto IL_0148;
			__obf_state_851_1:
				if (((CUnlockIPCharacterInfo)(other)).PlayPlotId != 0)
				{
					goto __obf_state_851_12;
				}
				goto IL_01cf;
			__obf_state_851_8:
				((CUnlockIPCharacterInfo)(this)).LeaderStatusID = (((CUnlockIPCharacterInfo)(other)).LeaderStatusID);
				goto IL_012a;
			__obf_state_851_6:
				((CUnlockIPCharacterInfo)(this)).Id = (Cfg.IpCharacter.IPCharacterEnum)((int)((CUnlockIPCharacterInfo)(other)).Id);
				goto IL_00aa;
			__obf_state_851_7:
				((CUnlockIPCharacterInfo)(this)).Name = (string)(((CUnlockIPCharacterInfo)(other)).Name);
				goto IL_005e;
			__obf_state_851_12:
				((CUnlockIPCharacterInfo)(this)).PlayPlotId = (((CUnlockIPCharacterInfo)(other)).PlayPlotId);
				goto IL_01cf;
			__obf_state_851_4:
				{
					((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(unlockRequirements_)).Add((IEnumerable<Cfg.IpCharacter.IPCharacterEnum>)(other.unlockRequirements_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01cf:
				goto __obf_state_851_3;
			IL_005e:
				goto __obf_state_851_11;
			IL_00aa:
				goto __obf_state_851_5;
			IL_0148:
				goto __obf_state_851_4;
			IL_0081:
				goto __obf_state_851_0;
			IL_012a:
				goto __obf_state_851_1;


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
					case 1:
						((CUnlockIPCharacterInfo)(this)).LeaderStatusID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						if (num2 == (uint)ExprUtility.Xor((2107430259), (2107430211)))
						{
							num = 19;
							continue;
						}
						goto IL_0294;
					default:
						num = ((num2 <= (uint)32) ? 8 : 12);
						continue;
					case 0:
						if (num2 != (uint)18)
						{
							goto IL_0294;
						}
						num = 14;
						continue;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 10;
						continue;
					case 4:
						num = ((num2 != (uint)(24)) ? 15 : 1);
						continue;
					case 3:
						((CUnlockIPCharacterInfo)(this)).PlayPlotId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						num = ((num2 <= (uint)18) ? 9 : 4);
						continue;
					case 16:
						if (num2 == (uint)(58))
						{
							goto IL_0073;
						}
						goto IL_0294;
					case 5:
						((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(unlockRequirements_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_unlockRequirements_codec));
						break;
					case 11:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 9:
						num = ((num2 != (uint)8) ? 0 : 17);
						continue;
					case 19:
						((CUnlockIPCharacterInfo)(this)).VTypeID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if (num2 != (uint)56)
						{
							num = 16;
							continue;
						}
						goto IL_0073;
					case 17:
						((CUnlockIPCharacterInfo)(this)).Id = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 13:
						((CUnlockIPCharacterInfo)(this)).Appearance = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						if (num2 != (uint)32)
						{
							goto IL_0294;
						}
						num = 3;
						continue;
					case 7:
						num = ((num2 != (uint)(40)) ? 18 : 13);
						continue;
					case 12:
						num = ((num2 > (uint)(2107430259 ^ 0x7D9CD543)) ? 2 : 7);
						continue;
					case 14:
						{
							((CUnlockIPCharacterInfo)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
							break;
						}
						IL_0294:
						num = 11;
						continue;
						IL_0073:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
