namespace cfg.passiveSkill
{
	[Serializable]
	[Name("普通被动技", 0)]
	public sealed class NormalPassiveSkill : PassiveSkill
	{
		public const int __ID__ = 693444373;

		public NormalPassiveSkill(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static NormalPassiveSkill DeserializeNormalPassiveSkill(ByteBuf _buf)
		{
			return new NormalPassiveSkill(_buf);
		}

		public override int GetTypeId()
		{
			return 693444373;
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
			int num = 3;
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
					obj2 = buffGraph.ToString();
					goto IL_03fe;
				case 1:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_03fe;
				case 0:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[36] = ",}";
						return string.Concat(array);
					}
					IL_03fe:
					obj = obj2;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 0;
					continue;
				}
				string[] array8 = new string[37];
				array8[0] = "{ Id:";
				array8[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.passiveSkill.PassiveSkill)(this)).Id.ToString();
				array8[2] = ",Level:";
				array8[3] = ((cfg.passiveSkill.PassiveSkill)(this)).Level.ToString();
				array8[ExprUtility.Add((2018297415), (-2018297411))] = ",Type:";
				array8[5] = ((cfg.passiveSkill.PassiveSkill)(this)).Type.ToString();
				array8[6] = ",EffectType:";
				array8[7] = ((cfg.passiveSkill.PassiveSkill)(this)).EffectType.ToString();
				array8[8] = ",Name:";
				array8[9] = ((cfg.passiveSkill.PassiveSkill)(this)).Name;
				array8[10] = ",Icon:";
				array8[11] = ((cfg.passiveSkill.PassiveSkill)(this)).Icon;
				array8[ExprUtility.Xor((-2121671537), (-2121671549))] = ",BG:";
				array8[13] = ((cfg.passiveSkill.PassiveSkill)(this)).BG;
				array8[14] = ",Desc:";
				array8[ExprUtility.Xor((2145438344), (2145438343))] = ((cfg.passiveSkill.PassiveSkill)(this)).Desc;
				array8[16] = ",CostCharge:";
				array8[17] = ((cfg.passiveSkill.PassiveSkill)(this)).CostCharge.ToString();
				array8[18] = ",MaxCharge:";
				array8[ExprUtility.Add((-603827156), (603827175))] = ((cfg.passiveSkill.PassiveSkill)(this)).MaxCharge.ToString();
				array8[ExprUtility.Multiply((-875938825), (1760768908))] = ",ChargeType:";
				array8[21] = ((cfg.passiveSkill.PassiveSkill)(this)).ChargeType.ToString();
				array8[22] = ",ChargeNumeric:";
				array8[23] = ((cfg.passiveSkill.PassiveSkill)(this)).ChargeNumeric.ToString();
				array8[ExprUtility.Xor((-1461353317), (-1461353341))] = ",ChargePercent:";
				array8[25] = ((cfg.passiveSkill.PassiveSkill)(this)).ChargePercent.ToString();
				array8[ExprUtility.Add((2138361805), (-2138361779))] = ",ChargeSource:";
				array8[ExprUtility.Xor((1715253908), (1715253903))] = ((cfg.passiveSkill.PassiveSkill)(this)).ChargeSource.ToString();
				array8[28] = ",Priority:";
				array8[29] = ((cfg.passiveSkill.PassiveSkill)(this)).Priority.ToString();
				array8[0x23965891 ^ 597055631] = ",AttrCheckCondition:";
				array8[ExprUtility.Add((-883016648), (883016679))] = StringUtil.CollectionToString((IEnumerable<cfg.passiveSkill.PassiveSkillAttrCheckCondition>)(((cfg.passiveSkill.PassiveSkill)(this)).AttrCheckCondition));
				array8[32] = ",Tags:";
				array8[33] = StringUtil.CollectionToString((IEnumerable<cfg.passive.EPSkillTag>)(((cfg.passiveSkill.PassiveSkill)(this)).Tags));
				array8[34] = ",GraphId:";
				int num5 = 35;
				cfg.buff.BuffGraph buffGraph2 = ((cfg.passiveSkill.PassiveSkill)(this)).GraphId;
				if (buffGraph2 == null)
				{
					buffGraph = buffGraph2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 1;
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
