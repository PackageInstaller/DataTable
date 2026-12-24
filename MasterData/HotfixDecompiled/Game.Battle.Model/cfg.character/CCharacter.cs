namespace cfg.character
{
	[Serializable]
	[Name("角色", 0)]
	public sealed class CCharacter : CBaseCharacter
	{
		[fsSerializeAs("ip_id")]
		[LubanName("ip_id")]
		private cfg.ip_character.IPCharacterEnum __ip_id;

		[fsSerializeAs("characterTags")]
		[LubanName("characterTags")]
		private ECharacterTag[] __characterTags;

		[fsSerializeAs("camera")]
		[LubanName("camera")]
		private string __camera;

		[fsSerializeAs("prebattleLookAt")]
		[LubanName("prebattleLookAt")]
		private string __prebattleLookAt;

		[fsSerializeAs("icon")]
		[LubanName("icon")]
		private string __icon;

		[fsSerializeAs("illustration")]
		[LubanName("illustration")]
		private string __illustration;

		[fsSerializeAs("illustrationFull")]
		[LubanName("illustrationFull")]
		private string __illustrationFull;

		[fsSerializeAs("diagram")]
		[LubanName("diagram")]
		private string __diagram;

		[fsSerializeAs("default_hurt_offset_x")]
		[LubanName("default_hurt_offset_x")]
		private FP __default_hurt_offset_x;

		[fsSerializeAs("default_hurt_offset_y")]
		[LubanName("default_hurt_offset_y")]
		private FP __default_hurt_offset_y;

		[fsSerializeAs("default_hurt_offset_z")]
		[LubanName("default_hurt_offset_z")]
		private FP __default_hurt_offset_z;

		[fsSerializeAs("height")]
		[LubanName("height")]
		private FP __height;

		[fsSerializeAs("numeric_template")]
		[LubanName("numeric_template")]
		private int __numeric_template;

		[fsSerializeAs("effect_template")]
		[LubanName("effect_template")]
		private int __effect_template;

		[fsSerializeAs("againstProperty_list")]
		[LubanName("againstProperty_list")]
		private List<int> __againstProperty_list;

		[fsSerializeAs("puppet_id")]
		[LubanName("puppet_id")]
		private int __puppet_id;

		[fsSerializeAs("AvatarType")]
		[LubanName("AvatarType")]
		private cfg.dialogue.AvatarType __AvatarType;

		[fsSerializeAs("BodyType")]
		[LubanName("BodyType")]
		private EBodyType __BodyType;

		[fsSerializeAs("BattleBodyType")]
		[LubanName("BattleBodyType")]
		private EBattleBodyType __BattleBodyType;

		public const int __ID__ = 606303755;

		public cfg.ip_character.IPCharacterEnum IpId
		{
			get
			{
				return __ip_id;
			}
			set
			{
				__ip_id = value;
			}
		}

		public cfg.ip_character.CIPCharacter IpId_Ref { get; private set; }

		public ECharacterTag[] CharacterTags
		{
			get
			{
				return __characterTags;
			}
			set
			{
				__characterTags = value;
			}
		}

		public string Camera
		{
			get
			{
				return __camera;
			}
			set
			{
				__camera = value;
			}
		}

		public string PrebattleLookAt
		{
			get
			{
				return __prebattleLookAt;
			}
			set
			{
				__prebattleLookAt = value;
			}
		}

		public string Icon
		{
			get
			{
				return __icon;
			}
			set
			{
				__icon = value;
			}
		}

		public string Illustration
		{
			get
			{
				return __illustration;
			}
			set
			{
				__illustration = value;
			}
		}

		public string IllustrationFull
		{
			get
			{
				return __illustrationFull;
			}
			set
			{
				__illustrationFull = value;
			}
		}

		public string Diagram
		{
			get
			{
				return __diagram;
			}
			set
			{
				__diagram = value;
			}
		}

		public FP DefaultHurtOffsetX
		{
			get
			{
				return __default_hurt_offset_x;
			}
			set
			{
				__default_hurt_offset_x = value;
			}
		}

		public FP DefaultHurtOffsetY
		{
			get
			{
				return __default_hurt_offset_y;
			}
			set
			{
				__default_hurt_offset_y = value;
			}
		}

		public FP DefaultHurtOffsetZ
		{
			get
			{
				return __default_hurt_offset_z;
			}
			set
			{
				__default_hurt_offset_z = value;
			}
		}

		public FP Height
		{
			get
			{
				return __height;
			}
			set
			{
				__height = value;
			}
		}

		public int NumericTemplate
		{
			get
			{
				return __numeric_template;
			}
			set
			{
				__numeric_template = value;
			}
		}

		public int EffectTemplate
		{
			get
			{
				return __effect_template;
			}
			set
			{
				__effect_template = value;
			}
		}

		public List<int> AgainstPropertyList
		{
			get
			{
				return __againstProperty_list;
			}
			set
			{
				__againstProperty_list = value;
			}
		}

		public int PuppetId
		{
			get
			{
				return __puppet_id;
			}
			set
			{
				__puppet_id = value;
			}
		}

		public CPuppet PuppetId_Ref { get; private set; }

		public cfg.dialogue.AvatarType AvatarType
		{
			get
			{
				return __AvatarType;
			}
			set
			{
				__AvatarType = value;
			}
		}

		public EBodyType BodyType
		{
			get
			{
				return __BodyType;
			}
			set
			{
				__BodyType = value;
			}
		}

		public EBattleBodyType BattleBodyType
		{
			get
			{
				return __BattleBodyType;
			}
			set
			{
				__BattleBodyType = value;
			}
		}

		public CCharacter(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num4 = default;
			int num5 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					ECharacterTag eCharacterTag = (ECharacterTag)((ByteBuf)(_buf)).ReadInt();
					((cfg.character.CCharacter)(this)).CharacterTags[num2] = eCharacterTag;
					num2 = ExprUtility.Add((num2), (1));
					goto IL_01bf;
				}
				case 6:
					((cfg.character.CCharacter)(this)).Camera = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.character.CCharacter)(this)).PrebattleLookAt = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.character.CCharacter)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.character.CCharacter)(this)).Illustration = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.character.CCharacter)(this)).IllustrationFull = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.character.CCharacter)(this)).Diagram = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.character.CCharacter)(this)).DefaultHurtOffsetX = (((ByteBuf)(_buf)).ReadFP64());
					((cfg.character.CCharacter)(this)).DefaultHurtOffsetY = (((ByteBuf)(_buf)).ReadFP64());
					((cfg.character.CCharacter)(this)).DefaultHurtOffsetZ = (((ByteBuf)(_buf)).ReadFP64());
					((cfg.character.CCharacter)(this)).Height = (((ByteBuf)(_buf)).ReadFP64());
					((cfg.character.CCharacter)(this)).NumericTemplate = (((ByteBuf)(_buf)).ReadInt());
					((cfg.character.CCharacter)(this)).EffectTemplate = (((ByteBuf)(_buf)).ReadInt());
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.character.CCharacter)(this)).AgainstPropertyList = (List<int>)(new List<int>(num4));
					num5 = 0;
					goto IL_0244;
				case 3:
					num = ((num5 >= num4) ? 1 : 4);
					break;
				default:
					base..ctor(_buf);
					((cfg.character.CCharacter)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.character.CCharacter)(this)).CharacterTags = (new ECharacterTag[num3]);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01bf;
				case 4:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.character.CCharacter)(this)).AgainstPropertyList.Add(item);
					num5 += 1;
					goto IL_0244;
				}
				case 5:
					num = ((num2 < num3) ? 2 : 6);
					break;
				case 1:
					{
						((cfg.character.CCharacter)(this)).PuppetId = (((ByteBuf)(_buf)).ReadInt());
						((cfg.character.CCharacter)(this)).AvatarType = (cfg.dialogue.AvatarType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.character.CCharacter)(this)).BodyType = (cfg.character.EBodyType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.character.CCharacter)(this)).BattleBodyType = (cfg.character.EBattleBodyType)(((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0244:
					num = 3;
					break;
					IL_01bf:
					num = 5;
					break;
				}
			}
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num = 5;
			int num5 = default;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num5 >= num4) ? 1 : 3);
					break;
				case 3:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.character.CCharacter)(this)).AgainstPropertyList.Add(item);
					num5 += 1;
					goto IL_027a;
				}
				case 4:
					num = ((num3 < num2) ? 6 : 0);
					break;
				case 0:
					((cfg.character.CCharacter)(this)).Camera = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.character.CCharacter)(this)).PrebattleLookAt = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.character.CCharacter)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.character.CCharacter)(this)).Illustration = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.character.CCharacter)(this)).IllustrationFull = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.character.CCharacter)(this)).Diagram = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.character.CCharacter)(this)).DefaultHurtOffsetX = (((ByteBuf)(_buf)).ReadFP64());
					((cfg.character.CCharacter)(this)).DefaultHurtOffsetY = (((ByteBuf)(_buf)).ReadFP64());
					((cfg.character.CCharacter)(this)).DefaultHurtOffsetZ = (((ByteBuf)(_buf)).ReadFP64());
					((cfg.character.CCharacter)(this)).Height = (((ByteBuf)(_buf)).ReadFP64());
					((cfg.character.CCharacter)(this)).NumericTemplate = (((ByteBuf)(_buf)).ReadInt());
					((cfg.character.CCharacter)(this)).EffectTemplate = (((ByteBuf)(_buf)).ReadInt());
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.character.CCharacter)(this)).AgainstPropertyList = (List<int>)(new List<int>(num4));
					num5 = 0;
					goto IL_027a;
				case 6:
				{
					ECharacterTag eCharacterTag = (ECharacterTag)((ByteBuf)(_buf)).ReadInt();
					((cfg.character.CCharacter)(this)).CharacterTags[num3] = eCharacterTag;
					num3 += 1;
					goto IL_0088;
				}
				default:
					((cfg.character.CCharacter)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.character.CCharacter)(this)).CharacterTags = (new ECharacterTag[num2]);
					num3 = 0;
					goto IL_0088;
				case 1:
					{
						((cfg.character.CCharacter)(this)).PuppetId = (((ByteBuf)(_buf)).ReadInt());
						((cfg.character.CCharacter)(this)).AvatarType = (cfg.dialogue.AvatarType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.character.CCharacter)(this)).BodyType = (cfg.character.EBodyType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.character.CCharacter)(this)).BattleBodyType = (cfg.character.EBattleBodyType)(((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0088:
					num = 4;
					break;
					IL_027a:
					num = 2;
					break;
				}
			}
		}

		public static CCharacter DeserializeCCharacter(ByteBuf _buf)
		{
			return new CCharacter(_buf);
		}

		public override int GetTypeId()
		{
			return 606303755;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.character.CBaseCharacter)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.character.CCharacter)(this)).IpId_Ref = (cfg.ip_character.CIPCharacter)(((cfg.ip_character.TbIPCharacter)(_tables["ip_character.TbIPCharacter"] as cfg.ip_character.TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)((cfg.character.CCharacter)(this)).IpId)));
			((cfg.character.CCharacter)(this)).PuppetId_Ref = (cfg.character.CPuppet)(((TbPuppet)(_tables["character.TbPuppet"] as TbPuppet)).GetOrDefault((((cfg.character.CCharacter)(this)).PuppetId)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.character.CBaseCharacter)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[55];
			array[0] = "{ Id:";
			array[1] = ((cfg.unit.CUnit)(this)).Id.ToString();
			array[2] = ",Tags:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.tag.ETagId>)(((cfg.unit.CUnit)(this)).Tags));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",EditorName:";
			array[5] = ((cfg.unit.CUnit)(this)).EditorName;
			array[6] = ",Prefab:";
			array[7] = ((cfg.unit.CUnit)(this)).Prefab;
			array[8] = ",Fsm:";
			array[9] = ((cfg.unit.CUnit)(this)).Fsm.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",Name:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((cfg.unit.CUnit)(this)).Name;
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",Effect:";
			array[13] = ((cfg.character.CBaseCharacter)(this)).Effect;
			array[14] = ",ActionMap:";
			array[0x7FE0CA88 ^ 2145438343] = StringUtil.CollectionToString((IDictionary<cfg.action.EActionType, int>)(((cfg.character.CBaseCharacter)(this)).ActionMap));
			array[16] = ",IpId:";
			array[17] = ((cfg.character.CCharacter)(this)).IpId.ToString();
			array[18] = ",CharacterTags:";
			array[19] = StringUtil.CollectionToString((IEnumerable<cfg.character.ECharacterTag>)(((cfg.character.CCharacter)(this)).CharacterTags));
			array[ExprUtility.Multiply((-875938825), (1760768908))] = ",Camera:";
			array[ExprUtility.Add((-225272162), (225272183))] = ((cfg.character.CCharacter)(this)).Camera;
			array[22] = ",PrebattleLookAt:";
			array[23] = ((cfg.character.CCharacter)(this)).PrebattleLookAt;
			array[ExprUtility.Xor((-1461353317), (-1461353341))] = ",Icon:";
			array[ExprUtility.Xor((1470916642), (1470916667))] = ((cfg.character.CCharacter)(this)).Icon;
			array[26] = ",Illustration:";
			array[0x663CB294 ^ 1715253903] = ((cfg.character.CCharacter)(this)).Illustration;
			array[28] = ",IllustrationFull:";
			array[29] = ((cfg.character.CCharacter)(this)).IllustrationFull;
			array[0x23965891 ^ 597055631] = ",Diagram:";
			array[31] = ((cfg.character.CCharacter)(this)).Diagram;
			array[32] = ",DefaultHurtOffsetX:";
			array[33] = ((cfg.character.CCharacter)(this)).DefaultHurtOffsetX.ToString();
			array[34] = ",DefaultHurtOffsetY:";
			array[ExprUtility.Multiply((-1468429859), (1466438143))] = ((cfg.character.CCharacter)(this)).DefaultHurtOffsetY.ToString();
			array[36] = ",DefaultHurtOffsetZ:";
			array[37] = ((cfg.character.CCharacter)(this)).DefaultHurtOffsetZ.ToString();
			array[38] = ",Height:";
			array[39] = ((cfg.character.CCharacter)(this)).Height.ToString();
			array[ExprUtility.Add((878968331), (-878968291))] = ",NumericTemplate:";
			array[ExprUtility.Add((589979090), (-589979049))] = ((cfg.character.CCharacter)(this)).NumericTemplate.ToString();
			array[42] = ",EffectTemplate:";
			array[ExprUtility.Xor((-239410172), (-239410129))] = ((cfg.character.CCharacter)(this)).EffectTemplate.ToString();
			array[ExprUtility.Xor((-1719841873), (-1719841917))] = ",AgainstPropertyList:";
			array[45] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.character.CCharacter)(this)).AgainstPropertyList));
			array[46] = ",PuppetId:";
			array[47] = ((cfg.character.CCharacter)(this)).PuppetId.ToString();
			array[2107430259 ^ 0x7D9CD543] = ",AvatarType:";
			array[49] = ((cfg.character.CCharacter)(this)).AvatarType.ToString();
			array[ExprUtility.Multiply((204414885), (71198922))] = ",BodyType:";
			array[51] = ((cfg.character.CCharacter)(this)).BodyType.ToString();
			array[ExprUtility.Add((582985239), (-582985187))] = ",BattleBodyType:";
			array[53] = ((cfg.character.CCharacter)(this)).BattleBodyType.ToString();
			array[ExprUtility.Xor((-246486711), (-246486657))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ((cfg.unit.CUnit)(this)).EditorName.ToString();
		}
	}
}
