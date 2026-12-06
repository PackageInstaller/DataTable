using System;
using System.Collections.Generic;
using System.Xml;
using GF2.FixedMath;
using LogEngine;
using UnityEngine;

public class LTBFragileCover : LTBMachine
{
	private const string OPGGDMDLFOE = "intact_property";

	private const string EJBOFCKAOPB = "collapsed_property";

	private const string LCBLMDJLHPG = "collapsed_number";

	private const string HJGDLDFJJDP = "release_skill";

	private const string IEICJDGBDNO = "fragile_type";

	private const string KFNENENNMAA = "fragile_direction";

	private const string IINONPOMEPN = "fragile_dir";

	private uint IAJLPGFAFLC;

	public uint GridId;

	public List<DJEELOGGGGA> triggerGridIds = new List<DJEELOGGGGA>();

	private Dictionary<uint, GameObject> MEKEIOIDMNG = new Dictionary<uint, GameObject>();

	public uint IntactPropertyId = 3u;

	public uint CollapsedPropertyId = 4u;

	public uint CollapsedGridNum = 3u;

	public uint ReleaseSkill;

	public PMMEGACFICO FragileTriggerType;

	public HLMAJGIONKJ FragileCollapsedDirection = HLMAJGIONKJ.XNegative;

	public LLGNLIMKJOB FragileStyleStateType;

	public GOIOPNCBFHB Angle;

	public Vector2[] mAreaPoints2D;

	public BoxCollider mAreaCollider;

	public string[] StyleStateName = new string[5] { "交互", "模拟战交互", "机关", "模拟战机关", "室内交互" };

	public string[] TriggerStateName = new string[2] { "交互", "机关" };

	public string[] TriggerDirName = new string[4] { "X轴正方向", "X轴负方向", "Z轴正方向", "Z轴负方向" };

	public string[] TriggerAngleName = new string[4] { "0°", "90°", "180°", "270°" };

	public override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN, int IHCHOJFOAAJ = 0)
	{
		JJFCCPGGFEN.SetAttribute("func", 29.ToString());
		JJFCCPGGFEN.SetAttribute("args", JGONLABMKHB() ?? "");
		return true;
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

	private string JGONLABMKHB()
	{
		RelationAddMapId = 401u;
		switch (FragileStyleStateType)
		{
		case LLGNLIMKJOB._401:
			RelationAddMapId = 401u;
			break;
		case LLGNLIMKJOB._402:
			RelationAddMapId = 402u;
			break;
		case LLGNLIMKJOB._403:
			RelationAddMapId = 403u;
			break;
		case LLGNLIMKJOB._404:
			RelationAddMapId = 404u;
			break;
		case LLGNLIMKJOB._405:
			RelationAddMapId = 405u;
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		string text = MachineGroupID + "|" + RelationAddMapId + "|" + IntactPropertyId + "|" + CollapsedPropertyId + "|" + $"{CollapsedGridNum.ToString()}|{ReleaseSkill.ToString()}|{(int)FragileTriggerType}|{(int)FragileCollapsedDirection}";
		if (triggerGridIds.Count > 0)
		{
			text += "|";
			foreach (DJEELOGGGGA triggerGridId in triggerGridIds)
			{
				text += $"{triggerGridId.IHCHOJFOAAJ},{triggerGridId.EEGOIKIOBLM};";
			}
		}
		return text + $"|{(int)Angle}";
	}

	public override void FAGHHFMMNLH(BKMHGHJGIKD DMLAAAJAFLL)
	{
		base.FAGHHFMMNLH(DMLAAAJAFLL);
		triggerId = DMLAAAJAFLL.AACBFHMKGLK;
		MachineGroupID = DMLAAAJAFLL.ECKELEAOBDF;
		RelationAddMapId = DMLAAAJAFLL.NBPNBOKKECF;
		IntactPropertyId = DMLAAAJAFLL.EJNAAICPIMD;
		CollapsedPropertyId = DMLAAAJAFLL.GEMNGMDENNP;
		CollapsedGridNum = DMLAAAJAFLL.PJONHKNLBOI;
		ReleaseSkill = DMLAAAJAFLL.FBGKBGMGNPJ;
		FragileTriggerType = DMLAAAJAFLL.KJDICHIDBPL;
		FragileCollapsedDirection = DMLAAAJAFLL.EKEIBCPPEJO;
		Angle = DMLAAAJAFLL.LOGNDCBAHIJ;
		triggerGridIds = DMLAAAJAFLL.GPMFKNFGFNF;
		List<Vector2> list = new List<Vector2>();
		foreach (Vector3 item in DMLAAAJAFLL.MLIBANDIOIP)
		{
			list.Add(new Vector2(item.x, item.z));
		}
		mAreaPoints2D = list.ToArray();
		Transform transform = base.transform.Find("区域");
		if (transform != null)
		{
			mAreaCollider = transform.GetComponent<BoxCollider>();
			if (mAreaCollider != null && list.Count == 4)
			{
				float magnitude = (list.get_Item(3) - list.get_Item(0)).magnitude;
				float magnitude2 = (list.get_Item(1) - list.get_Item(0)).magnitude;
				Vector3 size = new Vector3(magnitude, 1f, magnitude2);
				Vector2 vector = (list.get_Item(0) + list.get_Item(1) + list.get_Item(2) + list.get_Item(3)) / 4f;
				mAreaCollider.transform.position = new Vector3(vector.x, 0.1f, vector.y);
				mAreaCollider.size = size;
			}
		}
		JGFMPCCCNGP();
		switch (RelationAddMapId)
		{
		case 401u:
			FragileStyleStateType = LLGNLIMKJOB._401;
			break;
		case 402u:
			FragileStyleStateType = LLGNLIMKJOB._402;
			break;
		case 403u:
			FragileStyleStateType = LLGNLIMKJOB._403;
			break;
		case 404u:
			FragileStyleStateType = LLGNLIMKJOB._404;
			break;
		case 405u:
			FragileStyleStateType = LLGNLIMKJOB._405;
			break;
		}
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN, bool LIPMLLHIBKH = false)
	{
		triggerId = IHCHOJFOAAJ;
		mAreaPoints2D = EOOFPGNPJEF();
		GridId = uint.Parse(KNMDCDIPGLN());
		JJFCCPGGFEN.SetAttribute("id", IHCHOJFOAAJ.ToString());
		JJFCCPGGFEN.SetAttribute("type", 29.ToString());
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("AreaPoints");
		for (int i = 0; i < mAreaPoints2D.Length; i++)
		{
			XmlElement xmlElement2 = JLAKIDBEJPC.CreateElement("Point");
			xmlElement2.SetAttribute("pos", mAreaPoints2D[i].ToString());
			xmlElement.AppendChild(xmlElement2);
		}
		JJFCCPGGFEN.AppendChild(xmlElement);
		JJFCCPGGFEN.SetAttribute("intact_property", IntactPropertyId.ToString());
		JJFCCPGGFEN.SetAttribute("collapsed_property", CollapsedPropertyId.ToString());
		JJFCCPGGFEN.SetAttribute("collapsed_number", CollapsedGridNum.ToString());
		JJFCCPGGFEN.SetAttribute("release_skill", ReleaseSkill.ToString());
		int fragileTriggerType = (int)FragileTriggerType;
		JJFCCPGGFEN.SetAttribute("fragile_type", fragileTriggerType.ToString());
		fragileTriggerType = (int)FragileCollapsedDirection;
		JJFCCPGGFEN.SetAttribute("fragile_direction", fragileTriggerType.ToString());
		fragileTriggerType = (int)Angle;
		JJFCCPGGFEN.SetAttribute("fragile_dir", fragileTriggerType.ToString());
		return base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN, LIPMLLHIBKH: true);
	}

	public string KNMDCDIPGLN()
	{
		AMOAOLHFPOP[] array = IALEPFBAIPI();
		if (array == null || array.Length == 0)
		{
			LoggerHelper.Error("位置触发器有效点位数为0！");
			return null;
		}
		string text = string.Empty;
		List<uint> list = new List<uint>();
		for (int i = 0; i < array.Length; i++)
		{
			uint num = OEOECJDKKGM.OOMJHFMKNCA((ushort)Mathf.FloorToInt(fix64.EPKDOJLJKKD(OEOECJDKKGM.IBODMENCKFG, fix64.MEKONCAOKFG(array[i].HIBJHKBGELE.x)).AEGDKGKFIEC()), (ushort)Mathf.FloorToInt(fix64.EPKDOJLJKKD(OEOECJDKKGM.IBODMENCKFG, fix64.MEKONCAOKFG(array[i].HIBJHKBGELE.z)).AEGDKGKFIEC()));
			if (!list.Contains(num))
			{
				list.Add(num);
				text += num;
				if (i < array.Length - 1)
				{
					text += ",";
				}
			}
		}
		if (text.LastIndexOf(',') == text.Length - 1)
		{
			text = text.Remove(text.LastIndexOf(','));
		}
		return text;
	}

	public void CPNJDNHELFA(uint ADGAEJOCILH)
	{
		if (MEKEIOIDMNG.ContainsKey(ADGAEJOCILH))
		{
			MEKEIOIDMNG.get_Item(ADGAEJOCILH).transform.localScale = Vector3.one;
		}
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

	public AMOAOLHFPOP[] IALEPFBAIPI()
	{
		return LLDKCAAJPLP.JKMGHABEIIJ(mAreaPoints2D).ToArray();
	}

	public void MPGELJMFNHP(uint ADGAEJOCILH)
	{
		if (MEKEIOIDMNG.ContainsKey(ADGAEJOCILH))
		{
			MEKEIOIDMNG.get_Item(ADGAEJOCILH).transform.localScale = new Vector3(2f, 2f, 2f);
			IAJLPGFAFLC = ADGAEJOCILH;
		}
	}

	public override bool FBAPEANECNI(int HFNCKCDIOBI, XmlDocument JLAKIDBEJPC, XmlNode IIHMKDNGOAA)
	{
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("AddNode");
		xmlElement.SetAttribute("id", HFNCKCDIOBI.ToString());
		xmlElement.SetAttribute("grid_id", GridId.ToString());
		xmlElement.SetAttribute("type", 5.ToString());
		xmlElement.SetAttribute("args", JGONLABMKHB());
		IIHMKDNGOAA.AppendChild(xmlElement);
		return true;
	}
}
