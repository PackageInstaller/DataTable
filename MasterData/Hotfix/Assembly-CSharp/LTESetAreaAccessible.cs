using System.Collections.Generic;
using System.Globalization;
using System.Xml;

public class LTESetAreaAccessible : LevelTriggerEventBase
{
	public bool Accessible = true;

	public AreaAccessibleShapeType ShapeType = AreaAccessibleShapeType.Square;

	public int CenterX;

	public int CenterZ;

	public List<int> ShapeParams = new List<int>();

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eSetAreaAccessible;
		mEventData.GJPJBIGBCKM = FNPCDMBDLHL.eSetAreaAccessible;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 75.ToString());
		PLDPOFHAAMB.SetAttribute("accessible", Accessible.ToString());
		XmlElement pLDPOFHAAMB = PLDPOFHAAMB;
		int shapeType = (int)ShapeType;
		pLDPOFHAAMB.SetAttribute("shape_type", shapeType.ToString());
		PLDPOFHAAMB.SetAttribute("center_x", CenterX.ToString(CultureInfo.InvariantCulture));
		PLDPOFHAAMB.SetAttribute("center_z", CenterZ.ToString(CultureInfo.InvariantCulture));
		PLDPOFHAAMB.SetAttribute("shape_params", string.Join(",", ShapeParams));
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		GJPJBIGBCKM = FNPCDMBDLHL.eSetAreaAccessible;
		mEventData.GJPJBIGBCKM = FNPCDMBDLHL.eSetAreaAccessible;
		Accessible = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "accessible");
		ShapeType = (AreaAccessibleShapeType)BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "shape_type");
		CenterX = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "center_x");
		CenterZ = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "center_z");
		ShapeParams = new List<int>();
		string attribute = JJFCCPGGFEN.GetAttribute("shape_params");
		if (!string.IsNullOrEmpty(attribute))
		{
			string[] array = attribute.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result))
				{
					ShapeParams.Add(result);
				}
			}
		}
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 72.ToString());
		string text = string.Join(",", ShapeParams);
		string value = $"{(Accessible ? 1 : 0)}|{(int)ShapeType}" + "|" + CenterX.ToString(CultureInfo.InvariantCulture) + "|" + CenterZ.ToString(CultureInfo.InvariantCulture) + "|" + text;
		JJFCCPGGFEN.SetAttribute("args", value);
		return true;
	}
}
