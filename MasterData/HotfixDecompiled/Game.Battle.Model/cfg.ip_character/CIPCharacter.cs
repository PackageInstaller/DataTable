namespace cfg.ip_character
{
	[Serializable]
	[Name("", 0)]
	public sealed class CIPCharacter : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private IPCharacterEnum __id;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("CharacterNature")]
		[LubanName("CharacterNature")]
		private CharacterNature __CharacterNature;

		[fsSerializeAs("Icon")]
		[LubanName("Icon")]
		private string __Icon;

		[fsSerializeAs("Illustration")]
		[LubanName("Illustration")]
		private string __Illustration;

		[fsSerializeAs("IllustrationFull")]
		[LubanName("IllustrationFull")]
		private string __IllustrationFull;

		[fsSerializeAs("AppearanceList")]
		[LubanName("AppearanceList")]
		private List<int> __AppearanceList;

		[fsSerializeAs("VTypeIDList")]
		[LubanName("VTypeIDList")]
		private List<int> __VTypeIDList;

		[fsSerializeAs("ChessID")]
		[LubanName("ChessID")]
		private int __ChessID;

		[fsSerializeAs("CharacterModuleType")]
		[LubanName("CharacterModuleType")]
		private ECharacterModuleType __CharacterModuleType;

		[fsSerializeAs("InteractionHostWeight")]
		[LubanName("InteractionHostWeight")]
		private int __InteractionHostWeight;

		[fsSerializeAs("InteractionGuestWeight")]
		[LubanName("InteractionGuestWeight")]
		private int __InteractionGuestWeight;

		[fsSerializeAs("RPTextID")]
		[LubanName("RPTextID")]
		private int __RPTextID;

		[fsSerializeAs("PhoneID")]
		[LubanName("PhoneID")]
		private int __PhoneID;

		public const int __ID__ = -365361572;

		public IPCharacterEnum Id
		{
			get
			{
				return __id;
			}
			set
			{
				__id = value;
			}
		}

		public string Name
		{
			get
			{
				return __name;
			}
			set
			{
				__name = value;
			}
		}

		public CharacterNature CharacterNature
		{
			get
			{
				return __CharacterNature;
			}
			set
			{
				__CharacterNature = value;
			}
		}

		public string Icon
		{
			get
			{
				return __Icon;
			}
			set
			{
				__Icon = value;
			}
		}

		public string Illustration
		{
			get
			{
				return __Illustration;
			}
			set
			{
				__Illustration = value;
			}
		}

		public string IllustrationFull
		{
			get
			{
				return __IllustrationFull;
			}
			set
			{
				__IllustrationFull = value;
			}
		}

		public List<int> AppearanceList
		{
			get
			{
				return __AppearanceList;
			}
			set
			{
				__AppearanceList = value;
			}
		}

		public List<int> VTypeIDList
		{
			get
			{
				return __VTypeIDList;
			}
			set
			{
				__VTypeIDList = value;
			}
		}

		public int ChessID
		{
			get
			{
				return __ChessID;
			}
			set
			{
				__ChessID = value;
			}
		}

		public ECharacterModuleType CharacterModuleType
		{
			get
			{
				return __CharacterModuleType;
			}
			set
			{
				__CharacterModuleType = value;
			}
		}

		public int InteractionHostWeight
		{
			get
			{
				return __InteractionHostWeight;
			}
			set
			{
				__InteractionHostWeight = value;
			}
		}

		public int InteractionGuestWeight
		{
			get
			{
				return __InteractionGuestWeight;
			}
			set
			{
				__InteractionGuestWeight = value;
			}
		}

		public int RPTextID
		{
			get
			{
				return __RPTextID;
			}
			set
			{
				__RPTextID = value;
			}
		}

		public int PhoneID
		{
			get
			{
				return __PhoneID;
			}
			set
			{
				__PhoneID = value;
			}
		}

		public CIPCharacter(ByteBuf _buf)
		{
			int num = 6;
			int num3 = default;
			int num2 = default;
			int num5 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num3 < num2) ? 3 : 0);
					break;
				case 1:
				{
					int item2 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.ip_character.CIPCharacter)(this)).VTypeIDList.Add(item2);
					num5 += 1;
					goto IL_01e6;
				}
				case 3:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.ip_character.CIPCharacter)(this)).AppearanceList.Add(item);
					num3 += 1;
					goto IL_01f2;
				}
				case 5:
					num = ((num5 < num4) ? 1 : 2);
					break;
				case 0:
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.ip_character.CIPCharacter)(this)).VTypeIDList = (List<int>)(new List<int>(num4));
					num5 = 0;
					goto IL_01e6;
				default:
					base..ctor();
					((cfg.ip_character.CIPCharacter)(this)).Id = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CIPCharacter)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.ip_character.CIPCharacter)(this)).CharacterNature = (cfg.ip_character.CharacterNature)(((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CIPCharacter)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.ip_character.CIPCharacter)(this)).Illustration = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.ip_character.CIPCharacter)(this)).IllustrationFull = (string)(((ByteBuf)(_buf)).ReadString());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.ip_character.CIPCharacter)(this)).AppearanceList = (List<int>)(new List<int>(num2));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01f2;
				case 2:
					{
						((cfg.ip_character.CIPCharacter)(this)).ChessID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.ip_character.CIPCharacter)(this)).CharacterModuleType = (cfg.ip_character.ECharacterModuleType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.ip_character.CIPCharacter)(this)).InteractionHostWeight = (((ByteBuf)(_buf)).ReadInt());
						((cfg.ip_character.CIPCharacter)(this)).InteractionGuestWeight = (((ByteBuf)(_buf)).ReadInt());
						((cfg.ip_character.CIPCharacter)(this)).RPTextID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.ip_character.CIPCharacter)(this)).PhoneID = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_01e6:
					num = 5;
					break;
					IL_01f2:
					num = 4;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			int num5 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num3 >= num2) ? 5 : 3);
					break;
				default:
					((cfg.ip_character.CIPCharacter)(this)).Id = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CIPCharacter)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.ip_character.CIPCharacter)(this)).CharacterNature = (cfg.ip_character.CharacterNature)(((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CIPCharacter)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.ip_character.CIPCharacter)(this)).Illustration = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.ip_character.CIPCharacter)(this)).IllustrationFull = (string)(((ByteBuf)(_buf)).ReadString());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.ip_character.CIPCharacter)(this)).AppearanceList = (List<int>)(new List<int>(num5));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0048;
				case 0:
					num = ((num4 < num5) ? 6 : 2);
					break;
				case 3:
				{
					int item2 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.ip_character.CIPCharacter)(this)).VTypeIDList.Add(item2);
					num3 += 1;
					goto IL_0035;
				}
				case 6:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.ip_character.CIPCharacter)(this)).AppearanceList.Add(item);
					num4 = ExprUtility.Add((num4), (1));
					goto IL_0048;
				}
				case 2:
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.ip_character.CIPCharacter)(this)).VTypeIDList = (List<int>)(new List<int>(num2));
					num3 = 0;
					goto IL_0035;
				case 5:
					{
						((cfg.ip_character.CIPCharacter)(this)).ChessID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.ip_character.CIPCharacter)(this)).CharacterModuleType = (cfg.ip_character.ECharacterModuleType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.ip_character.CIPCharacter)(this)).InteractionHostWeight = (((ByteBuf)(_buf)).ReadInt());
						((cfg.ip_character.CIPCharacter)(this)).InteractionGuestWeight = (((ByteBuf)(_buf)).ReadInt());
						((cfg.ip_character.CIPCharacter)(this)).RPTextID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.ip_character.CIPCharacter)(this)).PhoneID = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0035:
					num = 4;
					break;
					IL_0048:
					num = 0;
					break;
				}
			}
		}

		public static CIPCharacter DeserializeCIPCharacter(ByteBuf _buf)
		{
			return new CIPCharacter(_buf);
		}

		public override int GetTypeId()
		{
			return -365361572;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[29];
			array[0] = "{ Id:";
			array[1] = ((cfg.ip_character.CIPCharacter)(this)).Id.ToString();
			array[2] = ",Name:";
			array[3] = ((cfg.ip_character.CIPCharacter)(this)).Name;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",CharacterNature:";
			array[5] = ((cfg.ip_character.CIPCharacter)(this)).CharacterNature.ToString();
			array[6] = ",Icon:";
			array[7] = ((cfg.ip_character.CIPCharacter)(this)).Icon;
			array[8] = ",Illustration:";
			array[9] = ((cfg.ip_character.CIPCharacter)(this)).Illustration;
			array[10] = ",IllustrationFull:";
			array[11] = ((cfg.ip_character.CIPCharacter)(this)).IllustrationFull;
			array[12] = ",AppearanceList:";
			array[13] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.ip_character.CIPCharacter)(this)).AppearanceList));
			array[14] = ",VTypeIDList:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.ip_character.CIPCharacter)(this)).VTypeIDList));
			array[16] = ",ChessID:";
			array[17] = ((cfg.ip_character.CIPCharacter)(this)).ChessID.ToString();
			array[18] = ",CharacterModuleType:";
			array[19] = ((cfg.ip_character.CIPCharacter)(this)).CharacterModuleType.ToString();
			array[ExprUtility.Multiply((-875938825), (1760768908))] = ",InteractionHostWeight:";
			array[ExprUtility.Add((-225272162), (225272183))] = ((cfg.ip_character.CIPCharacter)(this)).InteractionHostWeight.ToString();
			array[22] = ",InteractionGuestWeight:";
			array[23] = ((cfg.ip_character.CIPCharacter)(this)).InteractionGuestWeight.ToString();
			array[24] = ",RPTextID:";
			array[25] = ((cfg.ip_character.CIPCharacter)(this)).RPTextID.ToString();
			array[26] = ",PhoneID:";
			array[0x663CB294 ^ 1715253903] = ((cfg.ip_character.CIPCharacter)(this)).PhoneID.ToString();
			array[28] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.ip_character.CIPCharacter)(this)).Name.ToString();
		}
	}
}
