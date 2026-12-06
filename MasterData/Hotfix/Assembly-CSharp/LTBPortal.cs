using System;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class LTBPortal : LTBMachine
{
	private uint IAJLPGFAFLC;

	public List<LFINKPJDFDF> triggerGridIds = new List<LFINKPJDFDF>();

	private Dictionary<uint, GameObject> MEKEIOIDMNG = new Dictionary<uint, GameObject>();

	public static string[] DirOptions = new string[4] { "-90", "180", "90", "0" };

	public static string[] PortalStyleNames = new string[4] { "模拟风格交互", "模拟风格回合开始", "主线风格交互", "主线风格回合开始" };

	public static uint[] PortalStyleValues = new uint[4] { 601u, 602u, 611u, 612u };

	public int PortalStyleIndex;

	public static string[] PortalTypeNames = new string[2] { "自动", "交互" };

	public static uint[] PortalTypeValues = new uint[2] { 0u, 1u };

	public int PortalTypeIndex;

	public uint PortalType = 1u;

	public bool PortalDirection;

	public static string[] PortalColorNames = new string[6] { "1白色", "2橙色", "3黄色", "4绿色", "5蓝色", "6紫色" };

	public static uint[] PortalColorValues = new uint[6] { 0u, 1u, 2u, 3u, 4u, 5u };

	public int PortalColorIndex;

	public override void ALPGPMGMIMO(uint OGCDMPENHOI)
	{
		base.ALPGPMGMIMO(OGCDMPENHOI);
		CPNJDNHELFA(IAJLPGFAFLC);
		bool flag = false;
		foreach (LFINKPJDFDF triggerGridId in triggerGridIds)
		{
			if (triggerGridId.ADGAEJOCILH == OGCDMPENHOI)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			triggerGridIds.Add(new LFINKPJDFDF
			{
				ADGAEJOCILH = OGCDMPENHOI,
				ACCPPFCJFKG = 0,
				BDGGAGDOJOP = triggerGridIds.Count,
				DINOKJPFEGE = false,
				ELBPBCONPNO = 0
			});
		}
		JGFMPCCCNGP();
	}

	public void FEGKGEBHIKL(uint ADGAEJOCILH)
	{
		if (MEKEIOIDMNG.TryGetValue(ADGAEJOCILH, out var value))
		{
			UnityEngine.Object.DestroyImmediate(value);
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

	public void CPNJDNHELFA(uint ADGAEJOCILH)
	{
		if (MEKEIOIDMNG.ContainsKey(ADGAEJOCILH))
		{
			MEKEIOIDMNG.get_Item(ADGAEJOCILH).transform.localScale = Vector3.one;
		}
	}

	private string IOGCHECAKAA(LFINKPJDFDF AAHBOFGLODG)
	{
		return $"{MachineGroupID}|{AAHBOFGLODG.BDGGAGDOJOP}|{AAHBOFGLODG.ACCPPFCJFKG}|{RelationAddMapId}|{PortalType}|{PortalDirection}|{AAHBOFGLODG.DINOKJPFEGE}|{AAHBOFGLODG.ELBPBCONPNO}|{PortalColorIndex}";
	}

	public override bool FBAPEANECNI(int HFNCKCDIOBI, XmlDocument JLAKIDBEJPC, XmlNode IIHMKDNGOAA)
	{
		foreach (LFINKPJDFDF triggerGridId in triggerGridIds)
		{
			XmlElement xmlElement = JLAKIDBEJPC.CreateElement("AddNode");
			xmlElement.SetAttribute("id", (LLDKCAAJPLP.MHDNBNHMDIB++).ToString());
			xmlElement.SetAttribute("grid_id", triggerGridId.ADGAEJOCILH.ToString());
			xmlElement.SetAttribute("type", 6.ToString());
			xmlElement.SetAttribute("args", IOGCHECAKAA(triggerGridId));
			IIHMKDNGOAA.AppendChild(xmlElement);
		}
		return true;
	}

	public override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN, int IHCHOJFOAAJ = 0)
	{
		JJFCCPGGFEN.SetAttribute("func", 30.ToString());
		JJFCCPGGFEN.SetAttribute("args", JGONLABMKHB() ?? "");
		return true;
	}

	public uint AIHMDHKABDL()
	{
		if (triggerGridIds.Count > 0)
		{
			foreach (LFINKPJDFDF triggerGridId in triggerGridIds)
			{
				if (triggerGridId.BDGGAGDOJOP == 1)
				{
					return triggerGridId.ADGAEJOCILH;
				}
			}
		}
		return 0u;
	}

	public void JGFMPCCCNGP()
	{
		if (triggerGridIds.Count > 0)
		{
			foreach (LFINKPJDFDF triggerGridId in triggerGridIds)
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

	public override void FAGHHFMMNLH(BKMHGHJGIKD DMLAAAJAFLL)
	{
		base.FAGHHFMMNLH(DMLAAAJAFLL);
		triggerId = DMLAAAJAFLL.AACBFHMKGLK;
		MachineGroupID = DMLAAAJAFLL.ECKELEAOBDF;
		RelationAddMapId = DMLAAAJAFLL.NBPNBOKKECF;
		triggerGridIds = DMLAAAJAFLL.KAOLOIFIPEB;
		PortalDirection = DMLAAAJAFLL.CLOMGOOOLHD;
		JGFMPCCCNGP();
		PortalStyleIndex = Mathf.Max(0, Array.IndexOf(PortalStyleValues, RelationAddMapId));
		PortalTypeIndex = Mathf.Max(0, Array.IndexOf(PortalTypeValues, DMLAAAJAFLL.DABABBDDNLB));
		PortalColorIndex = Mathf.Max(0, Array.IndexOf(PortalColorValues, DMLAAAJAFLL.POHEGBNDFGL));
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

	private string JGONLABMKHB()
	{
		RelationAddMapId = PortalStyleValues[PortalStyleIndex];
		PortalType = PortalTypeValues[PortalTypeIndex];
		string text = $"{MachineGroupID}|{RelationAddMapId}|{PortalType}|{PortalDirection}|";
		if (triggerGridIds.Count > 0)
		{
			foreach (LFINKPJDFDF triggerGridId in triggerGridIds)
			{
				text += $"{triggerGridId.ADGAEJOCILH},{triggerGridId.ACCPPFCJFKG},{triggerGridId.BDGGAGDOJOP},{triggerGridId.DINOKJPFEGE},{triggerGridId.ELBPBCONPNO};";
			}
		}
		return text + $"|{PortalColorIndex}";
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN, bool LIPMLLHIBKH = false)
	{
		triggerId = IHCHOJFOAAJ;
		JJFCCPGGFEN.SetAttribute("id", IHCHOJFOAAJ.ToString());
		JJFCCPGGFEN.SetAttribute("type", 30.ToString());
		return base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN, LIPMLLHIBKH: true);
	}
}
