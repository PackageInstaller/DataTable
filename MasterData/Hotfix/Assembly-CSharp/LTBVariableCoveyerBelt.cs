using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml;
using UnityEngine;

public class LTBVariableCoveyerBelt : LTBMachine
{
	[CompilerGenerated]
	private sealed class IKOEKPBBAPM
	{
		public Dictionary<uint, int> dic;

		public IKOEKPBBAPM()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal int LOLAHEANDMD(PMELKCKBKFG a, PMELKCKBKFG b)
		{
			return dic.get_Item((uint)a.BDGGAGDOJOP).CompareTo(dic.get_Item((uint)b.BDGGAGDOJOP));
		}
	}

	private uint IAJLPGFAFLC;

	public uint ConveyerType = 1u;

	public List<PMELKCKBKFG> triggerGridIds = new List<PMELKCKBKFG>();

	private Dictionary<uint, GameObject> MEKEIOIDMNG = new Dictionary<uint, GameObject>();

	public List<List<PMELKCKBKFG>> ConveyerBeltList = new List<List<PMELKCKBKFG>>();

	public string[] DirOptions = new string[4] { "-90", "180", "90", "0" };

	public IODEOHFLFGH ConveyerBeltStyleStateType;

	public IPAFNFNMNHM ConveyerBeltTypeEnum;

	public string[] ConveyerTypeStrings = new string[2] { "自动", "开关" };

	public string[] CoveyerBeltShowStrings = new string[3] { "无", "左转", "右转" };

	public bool bExitPerformance;

	public int CurrentCBId;

	public List<bool> CoveyerBeltExitList = new List<bool>();

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN, bool LIPMLLHIBKH = false)
	{
		triggerId = IHCHOJFOAAJ;
		JJFCCPGGFEN.SetAttribute("id", IHCHOJFOAAJ.ToString());
		JJFCCPGGFEN.SetAttribute("type", 28.ToString());
		return base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN, LIPMLLHIBKH: true);
	}

	private string JGONLABMKHB()
	{
		RelationAddMapId = 141u;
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
				text += $"{triggerGridId.ADGAEJOCILH},{triggerGridId.ACCPPFCJFKG},{triggerGridId.BDGGAGDOJOP},{(int)triggerGridId.BIFCDOAKBNA},{IEEBJABMKIN(triggerGridId.DNLCNKGCGPA)},{triggerGridId.DCKLJADOBMN};";
			}
		}
		return text + $"|{bExitPerformance}";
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

	public override bool FBAPEANECNI(int HFNCKCDIOBI, XmlDocument JLAKIDBEJPC, XmlNode IIHMKDNGOAA)
	{
		foreach (PMELKCKBKFG triggerGridId in triggerGridIds)
		{
			XmlElement xmlElement = JLAKIDBEJPC.CreateElement("AddNode");
			xmlElement.SetAttribute("id", (LLDKCAAJPLP.MHDNBNHMDIB++).ToString());
			xmlElement.SetAttribute("grid_id", triggerGridId.ADGAEJOCILH.ToString());
			xmlElement.SetAttribute("type", 4.ToString());
			xmlElement.SetAttribute("args", IOGCHECAKAA(triggerGridId));
			IIHMKDNGOAA.AppendChild(xmlElement);
		}
		return true;
	}

	public void IABOLKECMPF(int JFDBEBMJNEE)
	{
		CurrentCBId = JFDBEBMJNEE;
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
		ConveyerBeltList.Clear();
		CoveyerBeltExitList.Clear();
		foreach (PMELKCKBKFG triggerGridId in triggerGridIds)
		{
			foreach (int item in triggerGridId.DNLCNKGCGPA)
			{
				if (ConveyerBeltList.Count <= item)
				{
					for (int i = ConveyerBeltList.Count; i < item + 1; i++)
					{
						ConveyerBeltList.Add(new List<PMELKCKBKFG>());
						CoveyerBeltExitList.Add(DMLAAAJAFLL.PKKNDCBIEIA.get_Item((uint)i));
					}
				}
				if (!ConveyerBeltList.get_Item(item).Contains(triggerGridId))
				{
					ConveyerBeltList.get_Item(item).Add(triggerGridId);
				}
			}
		}
		for (int j = 0; j < ConveyerBeltList.Count; j++)
		{
			if (DMLAAAJAFLL.KCHNDKFLEFN.ContainsKey((uint)j))
			{
				IKOEKPBBAPM CS_0024_003C_003E8__locals4 = new IKOEKPBBAPM();
				CS_0024_003C_003E8__locals4.dic = new Dictionary<uint, int>();
				for (int k = 0; k < DMLAAAJAFLL.KCHNDKFLEFN.get_Item((uint)j).Count; k++)
				{
					CS_0024_003C_003E8__locals4.dic.Add(DMLAAAJAFLL.KCHNDKFLEFN.get_Item((uint)j).get_Item(k), k);
				}
				ConveyerBeltList.get_Item(j).Sort((PMELKCKBKFG a, PMELKCKBKFG b) => CS_0024_003C_003E8__locals4.dic.get_Item((uint)a.BDGGAGDOJOP).CompareTo(CS_0024_003C_003E8__locals4.dic.get_Item((uint)b.BDGGAGDOJOP)));
			}
		}
		JGFMPCCCNGP();
		RelationAddMapId = 141u;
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

	public void CPNJDNHELFA(uint ADGAEJOCILH)
	{
		if (MEKEIOIDMNG.ContainsKey(ADGAEJOCILH))
		{
			MEKEIOIDMNG.get_Item(ADGAEJOCILH).transform.localScale = Vector3.one;
		}
	}

	public string IEEBJABMKIN(List<int> JPFCMHEDDEJ)
	{
		string text = "";
		for (int i = 0; i < JPFCMHEDDEJ.Count; i++)
		{
			int num = JPFCMHEDDEJ.get_Item(i);
			text = text + num + "_" + BAECHBILBJC(ConveyerBeltList.get_Item(num));
			text = ((i != JPFCMHEDDEJ.Count - 1) ? (text + $"_{CoveyerBeltExitList.get_Item(num)}:") : (text + $"_{CoveyerBeltExitList.get_Item(num)}"));
		}
		return text;
	}

	public void JGFMPCCCNGP()
	{
		foreach (KeyValuePair<uint, GameObject> item in MEKEIOIDMNG)
		{
			item.Value.SetActive(value: false);
		}
		if (triggerGridIds.Count > 0)
		{
			foreach (PMELKCKBKFG triggerGridId in triggerGridIds)
			{
				if (triggerGridId != null && triggerGridId.ADGAEJOCILH != 0 && LevelEditTool.Instance.LMIIDBEPPIF.EFNOKNLJFLE(triggerGridId.ADGAEJOCILH) != null)
				{
					GameObject gameObject = null;
					if (!MEKEIOIDMNG.ContainsKey(triggerGridId.ADGAEJOCILH))
					{
						gameObject = GNPBFBIGCJF(triggerGridId.DCKLJADOBMN);
						MEKEIOIDMNG.Add(triggerGridId.ADGAEJOCILH, gameObject);
					}
					else
					{
						GameObject obj = MEKEIOIDMNG.get_Item(triggerGridId.ADGAEJOCILH);
						MEKEIOIDMNG.Remove(triggerGridId.ADGAEJOCILH);
						Object.DestroyImmediate(obj);
						gameObject = GNPBFBIGCJF(triggerGridId.DCKLJADOBMN);
						MEKEIOIDMNG.Add(triggerGridId.ADGAEJOCILH, gameObject);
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
		foreach (KeyValuePair<uint, GameObject> item2 in MEKEIOIDMNG)
		{
			item2.Value.SetActive(value: false);
		}
	}

	public override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN, int IHCHOJFOAAJ = 0)
	{
		JJFCCPGGFEN.SetAttribute("func", 28.ToString());
		JJFCCPGGFEN.SetAttribute("args", JGONLABMKHB() ?? "");
		return true;
	}

	public void MPGELJMFNHP(uint ADGAEJOCILH)
	{
		if (MEKEIOIDMNG.ContainsKey(ADGAEJOCILH))
		{
			MEKEIOIDMNG.get_Item(ADGAEJOCILH).transform.localScale = new Vector3(2f, 2f, 2f);
			IAJLPGFAFLC = ADGAEJOCILH;
		}
	}

	public override void ALPGPMGMIMO(uint OGCDMPENHOI)
	{
		base.ALPGPMGMIMO(OGCDMPENHOI);
		CPNJDNHELFA(IAJLPGFAFLC);
		bool flag = false;
		PMELKCKBKFG pMELKCKBKFG = null;
		foreach (PMELKCKBKFG triggerGridId in triggerGridIds)
		{
			if (triggerGridId.ADGAEJOCILH == OGCDMPENHOI)
			{
				flag = true;
				pMELKCKBKFG = triggerGridId;
				break;
			}
		}
		if (!flag)
		{
			pMELKCKBKFG = new PMELKCKBKFG
			{
				ADGAEJOCILH = OGCDMPENHOI,
				ACCPPFCJFKG = 0,
				BDGGAGDOJOP = triggerGridIds.Count,
				BIFCDOAKBNA = HDDFCIKLGMI.Normal
			};
			triggerGridIds.Add(pMELKCKBKFG);
		}
		if (ConveyerBeltList.Count == 0)
		{
			ConveyerBeltList.Add(new List<PMELKCKBKFG>());
			CoveyerBeltExitList.Add(item: false);
		}
		if (CurrentCBId >= ConveyerBeltList.Count)
		{
			CurrentCBId = ConveyerBeltList.Count - 1;
		}
		if (!ConveyerBeltList.get_Item(CurrentCBId).Contains(pMELKCKBKFG))
		{
			ConveyerBeltList.get_Item(CurrentCBId).Add(pMELKCKBKFG);
			pMELKCKBKFG.DNLCNKGCGPA.Add(CurrentCBId);
			if (flag)
			{
				pMELKCKBKFG.DCKLJADOBMN = true;
			}
		}
		JGFMPCCCNGP();
	}

	public string BAECHBILBJC(List<PMELKCKBKFG> JPFCMHEDDEJ)
	{
		string text = "";
		for (int i = 0; i < JPFCMHEDDEJ.Count; i++)
		{
			PMELKCKBKFG pMELKCKBKFG = JPFCMHEDDEJ.get_Item(i);
			text = ((i != JPFCMHEDDEJ.Count - 1) ? (text + pMELKCKBKFG.BDGGAGDOJOP + "-") : (text + pMELKCKBKFG.BDGGAGDOJOP));
		}
		return text;
	}

	private string IOGCHECAKAA(PMELKCKBKFG ICBHOOPGDPE)
	{
		return $"{MachineGroupID.ToString()}|{ICBHOOPGDPE.BDGGAGDOJOP.ToString()}|{ICBHOOPGDPE.ACCPPFCJFKG.ToString()}|{RelationAddMapId.ToString()}|{ConveyerType.ToString()}|{bExitPerformance.ToString()}|{(int)ICBHOOPGDPE.BIFCDOAKBNA}|{IEEBJABMKIN(ICBHOOPGDPE.DNLCNKGCGPA)}|{ICBHOOPGDPE.DCKLJADOBMN}";
	}

	private GameObject GNPBFBIGCJF(bool MDKBANMCOCB)
	{
		GameObject gameObject = null;
		if (!Application.isPlaying)
		{
			gameObject = ((!MDKBANMCOCB) ? Object.Instantiate(Resources.Load("InnerRes/EditorRes/EnemyEditor/Armstrong/Arrow_additionalmap") as GameObject) : Object.Instantiate(Resources.Load("InnerRes/EditorRes/EnemyEditor/Armstrong/Arrow_additionalmap_yellow") as GameObject));
			gameObject.transform.parent = base.gameObject.transform;
			gameObject.transform.eulerAngles = Vector3.zero;
		}
		return gameObject;
	}

	public void IHAEFHAAACD(int JFDBEBMJNEE)
	{
	}

	public void KMKBNPKLADH(int JFDBEBMJNEE)
	{
		ConveyerBeltList.RemoveAt(JFDBEBMJNEE);
		CoveyerBeltExitList.RemoveAt(JFDBEBMJNEE);
	}

	public void FHBAKIIFOHH()
	{
		ConveyerBeltList.Add(new List<PMELKCKBKFG>());
		CoveyerBeltExitList.Add(item: false);
	}
}
