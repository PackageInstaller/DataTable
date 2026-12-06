using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class LTBConveyerBelt : LTBMachine
{
	private uint IAJLPGFAFLC;

	public uint ConveyerType = 1u;

	public List<PMELKCKBKFG> triggerGridIds = new List<PMELKCKBKFG>();

	private Dictionary<uint, GameObject> MEKEIOIDMNG = new Dictionary<uint, GameObject>();

	public string[] DirOptions = new string[4] { "-90", "180", "90", "0" };

	public IODEOHFLFGH ConveyerBeltStyleStateType;

	public IPAFNFNMNHM ConveyerBeltTypeEnum;

	public string[] StyleStateName = new string[4] { "主线风格开关", "主线风格回合开始", "模拟战风格开关", "模拟战风格回合开始" };

	public string[] ConveyerTypeStrings = new string[2] { "自动", "开关" };

	public string[] CoveyerBeltShowStrings = new string[3] { "无", "左转", "右转" };

	public bool bExitPerformance;

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN, bool LIPMLLHIBKH = false)
	{
		triggerId = IHCHOJFOAAJ;
		JJFCCPGGFEN.SetAttribute("id", IHCHOJFOAAJ.ToString());
		JJFCCPGGFEN.SetAttribute("type", 20.ToString());
		return base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN, LIPMLLHIBKH: true);
	}

	private string IOGCHECAKAA(PMELKCKBKFG ICBHOOPGDPE)
	{
		return $"{MachineGroupID.ToString()}|{ICBHOOPGDPE.BDGGAGDOJOP.ToString()}|{ICBHOOPGDPE.ACCPPFCJFKG.ToString()}|{RelationAddMapId.ToString()}|{ConveyerType.ToString()}|{bExitPerformance.ToString()}|{(int)ICBHOOPGDPE.BIFCDOAKBNA}";
	}

	public void CPNJDNHELFA(uint ADGAEJOCILH)
	{
		if (MEKEIOIDMNG.ContainsKey(ADGAEJOCILH))
		{
			MEKEIOIDMNG.get_Item(ADGAEJOCILH).transform.localScale = Vector3.one;
		}
	}

	public void JGFMPCCCNGP()
	{
		if (triggerGridIds.Count > 0)
		{
			foreach (PMELKCKBKFG triggerGridId in triggerGridIds)
			{
				if (triggerGridId != null && triggerGridId.ADGAEJOCILH != 0 && LevelEditTool.Instance.LMIIDBEPPIF.EFNOKNLJFLE(triggerGridId.ADGAEJOCILH) != null)
				{
					GameObject gameObject = null;
					if (!MEKEIOIDMNG.ContainsKey(triggerGridId.ADGAEJOCILH))
					{
						gameObject = GNPBFBIGCJF();
						MEKEIOIDMNG.Add(triggerGridId.ADGAEJOCILH, gameObject);
					}
					else
					{
						gameObject = MEKEIOIDMNG.get_Item(triggerGridId.ADGAEJOCILH);
					}
					if (gameObject != null)
					{
						gameObject.gameObject.SetActive(value: true);
						gameObject.transform.parent = base.gameObject.transform;
						gameObject.transform.position = LevelEditTool.Instance.LMIIDBEPPIF.EFNOKNLJFLE(triggerGridId.ADGAEJOCILH).DNDDFBCEICN;
						gameObject.transform.localEulerAngles = new Vector3(0f, triggerGridId.ACCPPFCJFKG, 0f);
					}
				}
			}
			return;
		}
		foreach (KeyValuePair<uint, GameObject> item in MEKEIOIDMNG)
		{
			item.Value.SetActive(value: false);
		}
	}

	public void MPGELJMFNHP(uint ADGAEJOCILH)
	{
		if (MEKEIOIDMNG.ContainsKey(ADGAEJOCILH))
		{
			MEKEIOIDMNG.get_Item(ADGAEJOCILH).transform.localScale = new Vector3(2f, 2f, 2f);
			IAJLPGFAFLC = ADGAEJOCILH;
		}
	}

	public override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN, int IHCHOJFOAAJ = 0)
	{
		JJFCCPGGFEN.SetAttribute("func", 20.ToString());
		JJFCCPGGFEN.SetAttribute("args", JGONLABMKHB() ?? "");
		return true;
	}

	public override void ALPGPMGMIMO(uint OGCDMPENHOI)
	{
		base.ALPGPMGMIMO(OGCDMPENHOI);
		CPNJDNHELFA(IAJLPGFAFLC);
		bool flag = false;
		foreach (PMELKCKBKFG triggerGridId in triggerGridIds)
		{
			if (triggerGridId.ADGAEJOCILH == OGCDMPENHOI)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			triggerGridIds.Add(new PMELKCKBKFG
			{
				ADGAEJOCILH = OGCDMPENHOI,
				ACCPPFCJFKG = 0,
				BDGGAGDOJOP = triggerGridIds.Count,
				BIFCDOAKBNA = HDDFCIKLGMI.Normal
			});
		}
		JGFMPCCCNGP();
	}

	public uint AIHMDHKABDL()
	{
		if (triggerGridIds.Count > 0)
		{
			foreach (PMELKCKBKFG triggerGridId in triggerGridIds)
			{
				if (triggerGridId.BDGGAGDOJOP == 1)
				{
					return triggerGridId.ADGAEJOCILH;
				}
			}
		}
		return 0u;
	}

	private string JGONLABMKHB()
	{
		switch (ConveyerBeltStyleStateType)
		{
		case IODEOHFLFGH._101:
			RelationAddMapId = 101u;
			break;
		case IODEOHFLFGH._102:
			RelationAddMapId = 102u;
			break;
		case IODEOHFLFGH._111:
			RelationAddMapId = 111u;
			break;
		case IODEOHFLFGH._112:
			RelationAddMapId = 112u;
			break;
		}
		switch (ConveyerBeltTypeEnum)
		{
		case IPAFNFNMNHM._0:
			ConveyerType = 0u;
			break;
		case IPAFNFNMNHM._1:
			ConveyerType = 1u;
			break;
		}
		string text = MachineGroupID + "|" + RelationAddMapId + "|" + ConveyerType;
		if (triggerGridIds.Count > 0)
		{
			text += "|";
			foreach (PMELKCKBKFG triggerGridId in triggerGridIds)
			{
				text += $"{triggerGridId.ADGAEJOCILH},{triggerGridId.ACCPPFCJFKG},{triggerGridId.BDGGAGDOJOP},{(int)triggerGridId.BIFCDOAKBNA};";
			}
		}
		return text + $"|{bExitPerformance}";
	}

	private unsafe GameObject GNPBFBIGCJF()
	{
		//IL_0005: Invalid comparison between Unknown and F4
		if (!((float)/*Error near IL_0007: Stack underflow*/ > 0.04372523f))
		{
			_ = *(byte*)10;
			/*Error near IL_000a: Invalid field token*/;
		}
		/*Error near IL_0045: Read out of bounds.*/;
	}

	public override void FAGHHFMMNLH(BKMHGHJGIKD DMLAAAJAFLL)
	{
		base.FAGHHFMMNLH(DMLAAAJAFLL);
		triggerId = DMLAAAJAFLL.AACBFHMKGLK;
		MachineGroupID = DMLAAAJAFLL.ECKELEAOBDF;
		RelationAddMapId = DMLAAAJAFLL.NBPNBOKKECF;
		bExitPerformance = DMLAAAJAFLL.OICKGGCJJIG;
		ConveyerType = DMLAAAJAFLL.PJDHGHIJAEI;
		triggerGridIds = DMLAAAJAFLL.DLCLCCDBPFJ;
		JGFMPCCCNGP();
		switch (RelationAddMapId)
		{
		case 101u:
			ConveyerBeltStyleStateType = IODEOHFLFGH._101;
			break;
		case 102u:
			ConveyerBeltStyleStateType = IODEOHFLFGH._102;
			break;
		case 111u:
			ConveyerBeltStyleStateType = IODEOHFLFGH._111;
			break;
		case 112u:
			ConveyerBeltStyleStateType = IODEOHFLFGH._112;
			break;
		default:
			ConveyerBeltStyleStateType = IODEOHFLFGH._101;
			break;
		}
		switch (ConveyerType)
		{
		case 0u:
			ConveyerBeltTypeEnum = IPAFNFNMNHM._0;
			break;
		case 1u:
			ConveyerBeltTypeEnum = IPAFNFNMNHM._1;
			break;
		default:
			ConveyerBeltTypeEnum = IPAFNFNMNHM._0;
			break;
		}
	}

	public override bool FBAPEANECNI(int HFNCKCDIOBI, XmlDocument JLAKIDBEJPC, XmlNode IIHMKDNGOAA)
	{
		foreach (PMELKCKBKFG triggerGridId in triggerGridIds)
		{
			XmlElement xmlElement = JLAKIDBEJPC.CreateElement("AddNode");
			xmlElement.SetAttribute("id", (LLDKCAAJPLP.MHDNBNHMDIB++).ToString());
			xmlElement.SetAttribute("grid_id", triggerGridId.ADGAEJOCILH.ToString());
			xmlElement.SetAttribute("type", 1.ToString());
			xmlElement.SetAttribute("args", IOGCHECAKAA(triggerGridId));
			IIHMKDNGOAA.AppendChild(xmlElement);
		}
		return true;
	}
}
