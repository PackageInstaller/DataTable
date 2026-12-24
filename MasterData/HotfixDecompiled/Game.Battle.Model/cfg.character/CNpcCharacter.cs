namespace cfg.character
{
	[Serializable]
	[Name("Npc角色", 0)]
	public sealed class CNpcCharacter : CBaseCharacter
	{
		[fsSerializeAs("ip_id")]
		[LubanName("ip_id")]
		private cfg.ip_character.NpcCharacterEnum __ip_id;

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

		public const int __ID__ = -1876648154;

		public cfg.ip_character.NpcCharacterEnum IpId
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

		public CNpcCharacter(ByteBuf _buf)
		{
			int num = 4;
			int num4 = default;
			int num2 = default;
			int num3 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.character.CNpcCharacter)(this)).AgainstPropertyList.Add(item);
					num4 += 1;
					goto IL_0246;
				}
				case 0:
				{
					ECharacterTag eCharacterTag = (ECharacterTag)((ByteBuf)(_buf)).ReadInt();
					((cfg.character.CNpcCharacter)(this)).CharacterTags[num2] = eCharacterTag;
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_027a;
				}
				default:
					base..ctor(_buf);
					((cfg.character.CNpcCharacter)(this)).IpId = (cfg.ip_character.NpcCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.character.CNpcCharacter)(this)).CharacterTags = (new ECharacterTag[num3]);
					num2 = 0;
					goto IL_027a;
				case 6:
					((cfg.character.CNpcCharacter)(this)).Camera = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.character.CNpcCharacter)(this)).PrebattleLookAt = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.character.CNpcCharacter)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.character.CNpcCharacter)(this)).Illustration = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.character.CNpcCharacter)(this)).Diagram = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.character.CNpcCharacter)(this)).DefaultHurtOffsetX = (((ByteBuf)(_buf)).ReadFP64());
					((cfg.character.CNpcCharacter)(this)).DefaultHurtOffsetY = (((ByteBuf)(_buf)).ReadFP64());
					((cfg.character.CNpcCharacter)(this)).DefaultHurtOffsetZ = (((ByteBuf)(_buf)).ReadFP64());
					((cfg.character.CNpcCharacter)(this)).Height = (((ByteBuf)(_buf)).ReadFP64());
					((cfg.character.CNpcCharacter)(this)).NumericTemplate = (((ByteBuf)(_buf)).ReadInt());
					((cfg.character.CNpcCharacter)(this)).EffectTemplate = (((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.character.CNpcCharacter)(this)).AgainstPropertyList = (List<int>)(new List<int>(num5));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0246;
				case 3:
					num = ((num4 >= num5) ? 5 : 1);
					break;
				case 2:
					num = ((num2 < num3) ? 0 : 6);
					break;
				case 5:
					{
						((cfg.character.CNpcCharacter)(this)).PuppetId = (((ByteBuf)(_buf)).ReadInt());
						((cfg.character.CNpcCharacter)(this)).AvatarType = (cfg.dialogue.AvatarType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.character.CNpcCharacter)(this)).BodyType = (cfg.character.EBodyType)(((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_027a:
					num = 2;
					break;
					IL_0246:
					num = 3;
					break;
				}
			}
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num5 = default;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.character.CNpcCharacter)(this)).AgainstPropertyList.Add(item);
					num5 += 1;
					goto IL_002f;
				}
				case 3:
					((cfg.character.CNpcCharacter)(this)).Camera = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.character.CNpcCharacter)(this)).PrebattleLookAt = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.character.CNpcCharacter)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.character.CNpcCharacter)(this)).Illustration = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.character.CNpcCharacter)(this)).Diagram = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.character.CNpcCharacter)(this)).DefaultHurtOffsetX = (((ByteBuf)(_buf)).ReadFP64());
					((cfg.character.CNpcCharacter)(this)).DefaultHurtOffsetY = (((ByteBuf)(_buf)).ReadFP64());
					((cfg.character.CNpcCharacter)(this)).DefaultHurtOffsetZ = (((ByteBuf)(_buf)).ReadFP64());
					((cfg.character.CNpcCharacter)(this)).Height = (((ByteBuf)(_buf)).ReadFP64());
					((cfg.character.CNpcCharacter)(this)).NumericTemplate = (((ByteBuf)(_buf)).ReadInt());
					((cfg.character.CNpcCharacter)(this)).EffectTemplate = (((ByteBuf)(_buf)).ReadInt());
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.character.CNpcCharacter)(this)).AgainstPropertyList = (List<int>)(new List<int>(num4));
					num5 = 0;
					goto IL_002f;
				default:
					((cfg.character.CNpcCharacter)(this)).IpId = (cfg.ip_character.NpcCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.character.CNpcCharacter)(this)).CharacterTags = (new ECharacterTag[num3]);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0243;
				case 2:
					num = ((num5 >= num4) ? 4 : 6);
					break;
				case 0:
					num = ((num2 < num3) ? 5 : 3);
					break;
				case 5:
				{
					ECharacterTag eCharacterTag = (ECharacterTag)((ByteBuf)(_buf)).ReadInt();
					((cfg.character.CNpcCharacter)(this)).CharacterTags[num2] = eCharacterTag;
					num2 += 1;
					goto IL_0243;
				}
				case 4:
					{
						((cfg.character.CNpcCharacter)(this)).PuppetId = (((ByteBuf)(_buf)).ReadInt());
						((cfg.character.CNpcCharacter)(this)).AvatarType = (cfg.dialogue.AvatarType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.character.CNpcCharacter)(this)).BodyType = (cfg.character.EBodyType)(((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0243:
					num = 0;
					break;
					IL_002f:
					num = 2;
					break;
				}
			}
		}

		public static CNpcCharacter DeserializeCNpcCharacter(ByteBuf _buf)
		{
			return new CNpcCharacter(_buf);
		}

		public override int GetTypeId()
		{
			return -1876648154;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.character.CBaseCharacter)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.character.CNpcCharacter)(this)).PuppetId_Ref = (cfg.character.CPuppet)(((TbPuppet)(_tables["character.TbPuppet"] as TbPuppet)).GetOrDefault((((cfg.character.CNpcCharacter)(this)).PuppetId)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.character.CBaseCharacter)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[51];
			array[0] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.unit.CUnit)(this)).Id.ToString();
			array[2] = ",Tags:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.tag.ETagId>)(((cfg.unit.CUnit)(this)).Tags));
			array[4] = ",EditorName:";
			array[5] = ((cfg.unit.CUnit)(this)).EditorName;
			array[6] = ",Prefab:";
			array[7] = ((cfg.unit.CUnit)(this)).Prefab;
			array[8] = ",Fsm:";
			array[9] = ((cfg.unit.CUnit)(this)).Fsm.ToString();
			array[10] = ",Name:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((cfg.unit.CUnit)(this)).Name;
			array[12] = ",Effect:";
			array[13] = ((cfg.character.CBaseCharacter)(this)).Effect;
			array[14] = ",ActionMap:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = StringUtil.CollectionToString((IDictionary<cfg.action.EActionType, int>)(((cfg.character.CBaseCharacter)(this)).ActionMap));
			array[16] = ",IpId:";
			array[17] = ((cfg.character.CNpcCharacter)(this)).IpId.ToString();
			array[18] = ",CharacterTags:";
			array[19] = StringUtil.CollectionToString((IEnumerable<cfg.character.ECharacterTag>)(((cfg.character.CNpcCharacter)(this)).CharacterTags));
			array[20] = ",Camera:";
			array[21] = ((cfg.character.CNpcCharacter)(this)).Camera;
			array[22] = ",PrebattleLookAt:";
			array[23] = ((cfg.character.CNpcCharacter)(this)).PrebattleLookAt;
			array[24] = ",Icon:";
			array[ExprUtility.Xor((1470916642), (1470916667))] = ((cfg.character.CNpcCharacter)(this)).Icon;
			array[26] = ",Illustration:";
			array[ExprUtility.Xor((1715253908), (1715253903))] = ((cfg.character.CNpcCharacter)(this)).Illustration;
			array[28] = ",Diagram:";
			array[29] = ((cfg.character.CNpcCharacter)(this)).Diagram;
			array[0x23965891 ^ 597055631] = ",DefaultHurtOffsetX:";
			array[31] = ((cfg.character.CNpcCharacter)(this)).DefaultHurtOffsetX.ToString();
			array[32] = ",DefaultHurtOffsetY:";
			array[33] = ((cfg.character.CNpcCharacter)(this)).DefaultHurtOffsetY.ToString();
			array[34] = ",DefaultHurtOffsetZ:";
			array[35] = ((cfg.character.CNpcCharacter)(this)).DefaultHurtOffsetZ.ToString();
			array[36] = ",Height:";
			array[37] = ((cfg.character.CNpcCharacter)(this)).Height.ToString();
			array[38] = ",NumericTemplate:";
			array[39] = ((cfg.character.CNpcCharacter)(this)).NumericTemplate.ToString();
			array[40] = ",EffectTemplate:";
			array[41] = ((cfg.character.CNpcCharacter)(this)).EffectTemplate.ToString();
			array[42] = ",AgainstPropertyList:";
			array[43] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.character.CNpcCharacter)(this)).AgainstPropertyList));
			array[44] = ",PuppetId:";
			array[45] = ((cfg.character.CNpcCharacter)(this)).PuppetId.ToString();
			array[46] = ",AvatarType:";
			array[47] = ((cfg.character.CNpcCharacter)(this)).AvatarType.ToString();
			array[ExprUtility.Xor((2107430259), (2107430211))] = ",BodyType:";
			array[ExprUtility.Multiply((1701099547), (-457783901))] = ((cfg.character.CNpcCharacter)(this)).BodyType.ToString();
			array[50] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ((cfg.unit.CUnit)(this)).EditorName.ToString();
		}
	}
}
