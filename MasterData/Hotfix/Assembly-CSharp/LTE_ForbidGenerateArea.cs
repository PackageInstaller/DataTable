using System.Collections.Generic;
using System.Xml;

public class LTE_ForbidGenerateArea : LevelTriggerEventBase
{
	public List<uint> gridIds = new List<uint>();

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 73.ToString());
		JJFCCPGGFEN.SetAttribute("args", string.Join(",", gridIds));
		return true;
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 76.ToString());
		PLDPOFHAAMB.SetAttribute("grid_ids", string.Join(",", gridIds));
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eForbidGenerateArea;
		mEventData.GJPJBIGBCKM = FNPCDMBDLHL.eForbidGenerateArea;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		GJPJBIGBCKM = FNPCDMBDLHL.eForbidGenerateArea;
		mEventData.GJPJBIGBCKM = FNPCDMBDLHL.eForbidGenerateArea;
		gridIds = new List<uint>();
		string attribute = JJFCCPGGFEN.GetAttribute("grid_ids");
		if (!string.IsNullOrEmpty(attribute))
		{
			string[] array = attribute.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				if (uint.TryParse(array[i], out var result))
				{
					gridIds.Add(result);
				}
			}
		}
		PNHMAIMCHNL(JJFCCPGGFEN);
	}
}
