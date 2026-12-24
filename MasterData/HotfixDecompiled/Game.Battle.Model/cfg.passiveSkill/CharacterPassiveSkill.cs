namespace cfg.passiveSkill
{
	[Serializable]
	[Name("角色被动技", 0)]
	public sealed class CharacterPassiveSkill : PassiveSkill
	{
		[ExcelCellOrder(10)]
		[fsSerializeAs("characterUIType")]
		[LubanName("characterUIType")]
		private cfg.passive.ECharacterPassiveUIType __characterUIType;

		[ExcelCellOrder(10)]
		[fsSerializeAs("skillType")]
		[LubanName("skillType")]
		private cfg.passive.ECharacterPassiveType __skillType;

		public const int __ID__ = 979516815;

		public cfg.passive.ECharacterPassiveUIType CharacterUIType
		{
			get
			{
				return __characterUIType;
			}
			set
			{
				__characterUIType = value;
			}
		}

		public cfg.passive.ECharacterPassiveType SkillType
		{
			get
			{
				return __skillType;
			}
			set
			{
				__skillType = value;
			}
		}

		public CharacterPassiveSkill(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.passiveSkill.CharacterPassiveSkill)(this)).CharacterUIType = (cfg.passive.ECharacterPassiveUIType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.passiveSkill.CharacterPassiveSkill)(this)).SkillType = (cfg.passive.ECharacterPassiveType)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.passiveSkill.CharacterPassiveSkill)(this)).CharacterUIType = (cfg.passive.ECharacterPassiveUIType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.passiveSkill.CharacterPassiveSkill)(this)).SkillType = (cfg.passive.ECharacterPassiveType)(((ByteBuf)(_buf)).ReadInt());
		}

		public static CharacterPassiveSkill DeserializeCharacterPassiveSkill(ByteBuf _buf)
		{
			return new CharacterPassiveSkill(_buf);
		}

		public override int GetTypeId()
		{
			return 979516815;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.passiveSkill.PassiveSkill)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.passiveSkill.PassiveSkill)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			int num = 0;
			string[] array5 = default;
			string[] array7 = default;
			int num4 = default;
			cfg.buff.BuffGraph buffGraph = default;
			string[] array2 = default;
			string[] array3 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string[] array4;
				string[] array6;
				int num3;
				object obj2;
				switch (num)
				{
				case 2:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_03ce;
				case 3:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = buffGraph.ToString();
					goto IL_03ce;
				case 1:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[36] = ",CharacterUIType:";
						array[37] = ((cfg.passiveSkill.CharacterPassiveSkill)(this)).CharacterUIType.ToString();
						array[38] = ",SkillType:";
						array[39] = ((cfg.passiveSkill.CharacterPassiveSkill)(this)).SkillType.ToString();
						array[ExprUtility.Add((878968331), (-878968291))] = ",}";
						return string.Concat(array);
					}
					IL_03ce:
					obj = obj2;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 1;
					continue;
				}
				string[] array8 = new string[ExprUtility.Add((589979090), (-589979049))];
				array8[0] = "{ Id:";
				array8[1] = ((cfg.passiveSkill.PassiveSkill)(this)).Id.ToString();
				array8[2] = ",Level:";
				array8[3] = ((cfg.passiveSkill.PassiveSkill)(this)).Level.ToString();
				array8[4] = ",Type:";
				array8[5] = ((cfg.passiveSkill.PassiveSkill)(this)).Type.ToString();
				array8[6] = ",EffectType:";
				array8[7] = ((cfg.passiveSkill.PassiveSkill)(this)).EffectType.ToString();
				array8[8] = ",Name:";
				array8[9] = ((cfg.passiveSkill.PassiveSkill)(this)).Name;
				array8[ExprUtility.Add((-201418147), (201418157))] = ",Icon:";
				array8[11] = ((cfg.passiveSkill.PassiveSkill)(this)).Icon;
				array8[12] = ",BG:";
				array8[13] = ((cfg.passiveSkill.PassiveSkill)(this)).BG;
				array8[14] = ",Desc:";
				array8[0x7FE0CA88 ^ 2145438343] = ((cfg.passiveSkill.PassiveSkill)(this)).Desc;
				array8[16] = ",CostCharge:";
				array8[17] = ((cfg.passiveSkill.PassiveSkill)(this)).CostCharge.ToString();
				array8[18] = ",MaxCharge:";
				array8[19] = ((cfg.passiveSkill.PassiveSkill)(this)).MaxCharge.ToString();
				array8[20] = ",ChargeType:";
				array8[ExprUtility.Add((-225272162), (225272183))] = ((cfg.passiveSkill.PassiveSkill)(this)).ChargeType.ToString();
				array8[22] = ",ChargeNumeric:";
				array8[23] = ((cfg.passiveSkill.PassiveSkill)(this)).ChargeNumeric.ToString();
				array8[24] = ",ChargePercent:";
				array8[25] = ((cfg.passiveSkill.PassiveSkill)(this)).ChargePercent.ToString();
				array8[26] = ",ChargeSource:";
				array8[0x663CB294 ^ 1715253903] = ((cfg.passiveSkill.PassiveSkill)(this)).ChargeSource.ToString();
				array8[28] = ",Priority:";
				array8[29] = ((cfg.passiveSkill.PassiveSkill)(this)).Priority.ToString();
				array8[0x23965891 ^ 597055631] = ",AttrCheckCondition:";
				array8[31] = StringUtil.CollectionToString((IEnumerable<cfg.passiveSkill.PassiveSkillAttrCheckCondition>)(((cfg.passiveSkill.PassiveSkill)(this)).AttrCheckCondition));
				array8[32] = ",Tags:";
				array8[33] = StringUtil.CollectionToString((IEnumerable<cfg.passive.EPSkillTag>)(((cfg.passiveSkill.PassiveSkill)(this)).Tags));
				array8[34] = ",GraphId:";
				int num5 = ExprUtility.Multiply((-1468429859), (1466438143));
				cfg.buff.BuffGraph buffGraph2 = ((cfg.passiveSkill.PassiveSkill)(this)).GraphId;
				if (buffGraph2 == null)
				{
					buffGraph = buffGraph2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 2;
				}
				else
				{
					buffGraph = buffGraph2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 3;
				}
			}
		}

		public new string DisplayName()
		{
			return ((cfg.passiveSkill.PassiveSkill)(this)).Name.ToString();
		}
	}
}
