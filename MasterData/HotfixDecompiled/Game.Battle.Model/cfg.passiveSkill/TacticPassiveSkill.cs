namespace cfg.passiveSkill
{
	[Serializable]
	[Name("策略卡被动技", 0)]
	public sealed class TacticPassiveSkill : PassiveSkill
	{
		[ExcelCellOrder(10)]
		[fsSerializeAs("tactiUIType")]
		[LubanName("tactiUIType")]
		private cfg.passive.ETacticUIType __tactiUIType;

		public const int __ID__ = 1161642470;

		public cfg.passive.ETacticUIType TactiUIType
		{
			get
			{
				return __tactiUIType;
			}
			set
			{
				__tactiUIType = value;
			}
		}

		public TacticPassiveSkill(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.passiveSkill.TacticPassiveSkill)(this)).TactiUIType = (cfg.passive.ETacticUIType)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.passiveSkill.TacticPassiveSkill)(this)).TactiUIType = (cfg.passive.ETacticUIType)(((ByteBuf)(_buf)).ReadInt());
		}

		public static TacticPassiveSkill DeserializeTacticPassiveSkill(ByteBuf _buf)
		{
			return new TacticPassiveSkill(_buf);
		}

		public override int GetTypeId()
		{
			return 1161642470;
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
			int num = 1;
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
				case 3:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_03e3;
				case 2:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = buffGraph.ToString();
					goto IL_03e3;
				case 0:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[36] = ",TactiUIType:";
						array[37] = ((cfg.passiveSkill.TacticPassiveSkill)(this)).TactiUIType.ToString();
						array[38] = ",}";
						return string.Concat(array);
					}
					IL_03e3:
					obj = obj2;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 0;
					continue;
				}
				string[] array8 = new string[39];
				array8[0] = "{ Id:";
				array8[1] = ((cfg.passiveSkill.PassiveSkill)(this)).Id.ToString();
				array8[2] = ",Level:";
				array8[3] = ((cfg.passiveSkill.PassiveSkill)(this)).Level.ToString();
				array8[ExprUtility.Add((2018297415), (-2018297411))] = ",Type:";
				array8[5] = ((cfg.passiveSkill.PassiveSkill)(this)).Type.ToString();
				array8[6] = ",EffectType:";
				array8[7] = ((cfg.passiveSkill.PassiveSkill)(this)).EffectType.ToString();
				array8[8] = ",Name:";
				array8[9] = ((cfg.passiveSkill.PassiveSkill)(this)).Name;
				array8[10] = ",Icon:";
				array8[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((cfg.passiveSkill.PassiveSkill)(this)).Icon;
				array8[12] = ",BG:";
				array8[13] = ((cfg.passiveSkill.PassiveSkill)(this)).BG;
				array8[14] = ",Desc:";
				array8[ExprUtility.Xor((2145438344), (2145438343))] = ((cfg.passiveSkill.PassiveSkill)(this)).Desc;
				array8[16] = ",CostCharge:";
				array8[17] = ((cfg.passiveSkill.PassiveSkill)(this)).CostCharge.ToString();
				array8[18] = ",MaxCharge:";
				array8[19] = ((cfg.passiveSkill.PassiveSkill)(this)).MaxCharge.ToString();
				array8[ExprUtility.Multiply((-875938825), (1760768908))] = ",ChargeType:";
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
				array8[ExprUtility.Add((-1712765078), (1712765111))] = StringUtil.CollectionToString((IEnumerable<cfg.passive.EPSkillTag>)(((cfg.passiveSkill.PassiveSkill)(this)).Tags));
				array8[34] = ",GraphId:";
				int num5 = 35;
				cfg.buff.BuffGraph buffGraph2 = ((cfg.passiveSkill.PassiveSkill)(this)).GraphId;
				if (buffGraph2 == null)
				{
					buffGraph = buffGraph2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 3;
				}
				else
				{
					buffGraph = buffGraph2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 2;
				}
			}
		}

		public new string DisplayName()
		{
			return ((cfg.passiveSkill.PassiveSkill)(this)).Name.ToString();
		}
	}
}
