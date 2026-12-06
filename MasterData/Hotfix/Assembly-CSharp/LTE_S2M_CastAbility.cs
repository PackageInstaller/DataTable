using System.Xml;

public class LTE_S2M_CastAbility : LevelTriggerEventBase
{
	public int SelectMethod;

	public StageSide CasterGodSide;

	public int[] Skills;

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 73.ToString());
		PLDPOFHAAMB.SetAttribute("select_method", SelectMethod.ToString());
		XmlElement pLDPOFHAAMB = PLDPOFHAAMB;
		int casterGodSide = (int)CasterGodSide;
		pLDPOFHAAMB.SetAttribute("caster_god_side", casterGodSide.ToString());
		if (Skills != null && Skills.Length != 0)
		{
			string value = string.Join("|", Skills);
			PLDPOFHAAMB.SetAttribute("skills", value);
		}
		else
		{
			PLDPOFHAAMB.SetAttribute("skills", "");
		}
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		SelectMethod = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "select_method");
		CasterGodSide = (StageSide)BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "caster_god_side");
		string text = BKMHGHJGIKD.FEGBNMBHLLI(JJFCCPGGFEN, "skills");
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split('|');
			Skills = new int[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result))
				{
					Skills[i] = result;
				}
			}
		}
		else
		{
			Skills = new int[0];
		}
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 70.ToString());
		string text = SelectMethod.ToString();
		string text2 = text;
		int casterGodSide = (int)CasterGodSide;
		text = text2 + "|" + casterGodSide;
		text = ((Skills == null || Skills.Length == 0) ? (text + "|") : (text + "|" + string.Join(",", Skills)));
		JJFCCPGGFEN.SetAttribute("args", text);
		return true;
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eTriggerBattleSkillGuildwar;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}
}
