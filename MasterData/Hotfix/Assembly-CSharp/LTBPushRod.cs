using System;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class LTBPushRod : LTBMachine
{
	private uint IAJLPGFAFLC;

	public uint PushPower = 1u;

	public int Dir;

	public uint PushRodType = 1u;

	public List<DJEELOGGGGA> triggerGridIds = new List<DJEELOGGGGA>();

	private Dictionary<uint, GameObject> MEKEIOIDMNG = new Dictionary<uint, GameObject>();

	public string[] DirOptions = new string[4] { "-90", "180", "90", "0" };

	public HBMKLCPDDGL PushRodStyleStateType;

	public CDHNAILDNMG PushRodTypeEnum;

	public string[] StyleStateName = new string[2] { "自动", "开关" };

	public override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN, int IHCHOJFOAAJ = 0)
	{
		JJFCCPGGFEN.SetAttribute("func", 19.ToString());
		JJFCCPGGFEN.SetAttribute("args", JGONLABMKHB());
		return true;
	}

	public override void ALPGPMGMIMO(uint OGCDMPENHOI)
	{
		base.ALPGPMGMIMO(OGCDMPENHOI);
		CPNJDNHELFA(IAJLPGFAFLC);
		bool flag = false;
		foreach (DJEELOGGGGA triggerGridId in triggerGridIds)
		{
			if (triggerGridId.IHCHOJFOAAJ == OGCDMPENHOI)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			triggerGridIds.Add(new DJEELOGGGGA
			{
				IHCHOJFOAAJ = OGCDMPENHOI,
				MICLJJNHJEA = Vector2Int.one,
				EEGOIKIOBLM = 0
			});
		}
		JGFMPCCCNGP();
	}

	public void MPGELJMFNHP(uint ADGAEJOCILH)
	{
		if (MEKEIOIDMNG.ContainsKey(ADGAEJOCILH))
		{
			MEKEIOIDMNG.get_Item(ADGAEJOCILH).transform.localScale = new Vector3(2f, 2f, 2f);
			IAJLPGFAFLC = ADGAEJOCILH;
		}
	}

	public uint AIHMDHKABDL()
	{
		if (triggerGridIds.Count > 0)
		{
			foreach (DJEELOGGGGA triggerGridId in triggerGridIds)
			{
				if (triggerGridId.EEGOIKIOBLM == 0)
				{
					return triggerGridId.IHCHOJFOAAJ;
				}
			}
		}
		return 0u;
	}

	public void JGFMPCCCNGP()
	{
		if (triggerGridIds.Count > 0)
		{
			foreach (DJEELOGGGGA triggerGridId in triggerGridIds)
			{
				if (triggerGridId != null && triggerGridId.IHCHOJFOAAJ != 0 && LevelEditTool.Instance.LMIIDBEPPIF.EFNOKNLJFLE(triggerGridId.IHCHOJFOAAJ) != null)
				{
					GameObject gameObject = null;
					if (!MEKEIOIDMNG.ContainsKey(triggerGridId.IHCHOJFOAAJ))
					{
						gameObject = GNPBFBIGCJF();
						MEKEIOIDMNG.Add(triggerGridId.IHCHOJFOAAJ, gameObject);
					}
					else
					{
						gameObject = MEKEIOIDMNG.get_Item(triggerGridId.IHCHOJFOAAJ);
					}
					if (gameObject != null)
					{
						gameObject.gameObject.SetActive(value: true);
						gameObject.transform.parent = base.gameObject.transform;
						gameObject.transform.position = LevelEditTool.Instance.LMIIDBEPPIF.EFNOKNLJFLE(triggerGridId.IHCHOJFOAAJ).DNDDFBCEICN;
						gameObject.transform.localEulerAngles = new Vector3(0f, Dir, 0f);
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

	public void CPNJDNHELFA(uint ADGAEJOCILH)
	{
		if (MEKEIOIDMNG.ContainsKey(ADGAEJOCILH))
		{
			MEKEIOIDMNG.get_Item(ADGAEJOCILH).transform.localScale = Vector3.one;
		}
	}

	public override void FAGHHFMMNLH(BKMHGHJGIKD DMLAAAJAFLL)
	{
		base.FAGHHFMMNLH(DMLAAAJAFLL);
		triggerId = DMLAAAJAFLL.AACBFHMKGLK;
		MachineGroupID = DMLAAAJAFLL.ECKELEAOBDF;
		RelationAddMapId = DMLAAAJAFLL.NBPNBOKKECF;
		PushPower = DMLAAAJAFLL.DMJFOJIHMFE;
		Dir = DMLAAAJAFLL.BFCBAKICBFH;
		PushRodType = DMLAAAJAFLL.CAIIJNNJFCM;
		triggerGridIds = DMLAAAJAFLL.GPMFKNFGFNF;
		switch (RelationAddMapId)
		{
		case 301u:
			PushRodStyleStateType = HBMKLCPDDGL._301;
			break;
		case 302u:
			PushRodStyleStateType = HBMKLCPDDGL._302;
			break;
		default:
			PushRodStyleStateType = HBMKLCPDDGL._301;
			break;
		}
		switch (PushRodType)
		{
		case 0u:
			PushRodTypeEnum = CDHNAILDNMG._0;
			break;
		case 1u:
			PushRodTypeEnum = CDHNAILDNMG._1;
			break;
		default:
			PushRodTypeEnum = CDHNAILDNMG._0;
			break;
		}
		JGFMPCCCNGP();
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

	public override bool FBAPEANECNI(int HFNCKCDIOBI, XmlDocument JLAKIDBEJPC, XmlNode IIHMKDNGOAA)
	{
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("AddNode");
		xmlElement.SetAttribute("id", HFNCKCDIOBI.ToString());
		xmlElement.SetAttribute("grid_id", AIHMDHKABDL().ToString());
		xmlElement.SetAttribute("type", 3.ToString());
		xmlElement.SetAttribute("args", JGONLABMKHB());
		IIHMKDNGOAA.AppendChild(xmlElement);
		return true;
	}

	private string JGONLABMKHB()
	{
		switch (PushRodStyleStateType)
		{
		case HBMKLCPDDGL._301:
			RelationAddMapId = 301u;
			break;
		case HBMKLCPDDGL._302:
			RelationAddMapId = 302u;
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		switch (PushRodTypeEnum)
		{
		case CDHNAILDNMG._0:
			PushRodType = 0u;
			break;
		case CDHNAILDNMG._1:
			PushRodType = 1u;
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		string text = MachineGroupID + "|" + RelationAddMapId + "|" + PushPower + "|" + Dir + "|" + PushRodType;
		if (triggerGridIds.Count > 0)
		{
			text += "|";
			foreach (DJEELOGGGGA triggerGridId in triggerGridIds)
			{
				text += $"{triggerGridId.IHCHOJFOAAJ},{triggerGridId.EEGOIKIOBLM};";
			}
		}
		return text;
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN, bool LIPMLLHIBKH = false)
	{
		triggerId = IHCHOJFOAAJ;
		JJFCCPGGFEN.SetAttribute("id", IHCHOJFOAAJ.ToString());
		JJFCCPGGFEN.SetAttribute("type", 19.ToString());
		return base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN, LIPMLLHIBKH: true);
	}
}
