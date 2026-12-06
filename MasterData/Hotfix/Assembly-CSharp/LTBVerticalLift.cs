using System;
using System.Collections.Generic;
using System.Xml;
using GF2.FixedMath;
using LogEngine;
using UnityEngine;

public class LTBVerticalLift : LTBMachine
{
	public uint VerticalLiftGridId;

	public KBAKBGAAHML VerticalStateType;

	public POIGNCJJIGF VerticalStyleStateType;

	public string[] VerticalStateName = new string[2] { "平地", "高地" };

	public string[] StyleStateName = new string[6] { "模拟战风格", "开关限定升降梯", "交互限定升降梯", "通用升降梯", "主线镂空风格", "模拟战镂空风格" };

	public bool VerticalCanControlBySelf;

	public bool GridIsHollow;

	public Vector2[] mAreaPoints2D;

	public BoxCollider mAreaCollider;

	public new void ALPGPMGMIMO(uint OGCDMPENHOI)
	{
	}

	public AMOAOLHFPOP[] IALEPFBAIPI()
	{
		return LLDKCAAJPLP.JKMGHABEIIJ(mAreaPoints2D).ToArray();
	}

	public override bool FBAPEANECNI(int HFNCKCDIOBI, XmlDocument JLAKIDBEJPC, XmlNode IIHMKDNGOAA)
	{
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("AddNode");
		xmlElement.SetAttribute("id", HFNCKCDIOBI.ToString());
		xmlElement.SetAttribute("grid_id", VerticalLiftGridId.ToString());
		xmlElement.SetAttribute("type", 2.ToString());
		xmlElement.SetAttribute("args", JGONLABMKHB());
		IIHMKDNGOAA.AppendChild(xmlElement);
		return true;
	}

	public override void FAGHHFMMNLH(BKMHGHJGIKD DMLAAAJAFLL)
	{
		base.FAGHHFMMNLH(DMLAAAJAFLL);
		triggerId = DMLAAAJAFLL.AACBFHMKGLK;
		MachineGroupID = DMLAAAJAFLL.ECKELEAOBDF;
		RelationAddMapId = DMLAAAJAFLL.NBPNBOKKECF;
		VerticalStateType = DMLAAAJAFLL.PHEEIPNFAIC;
		VerticalLiftGridId = DMLAAAJAFLL.DBIIIANNGJH;
		VerticalCanControlBySelf = DMLAAAJAFLL.KLEJLLCLCJA;
		GridIsHollow = DMLAAAJAFLL.NEBKAAPBAIO;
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
		switch (RelationAddMapId)
		{
		case 201u:
			VerticalStyleStateType = POIGNCJJIGF._201;
			break;
		case 202u:
			VerticalStyleStateType = POIGNCJJIGF._202;
			break;
		case 203u:
			VerticalStyleStateType = POIGNCJJIGF._203;
			break;
		case 204u:
			VerticalStyleStateType = POIGNCJJIGF._204;
			break;
		case 205u:
			VerticalStyleStateType = POIGNCJJIGF._205;
			break;
		case 206u:
			VerticalStyleStateType = POIGNCJJIGF._206;
			break;
		default:
			VerticalStyleStateType = POIGNCJJIGF._201;
			break;
		}
	}

	public override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN, int IHCHOJFOAAJ = 0)
	{
		JJFCCPGGFEN.SetAttribute("func", 21.ToString());
		JJFCCPGGFEN.SetAttribute("args", JGONLABMKHB());
		return true;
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

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN, bool LIPMLLHIBKH = false)
	{
		triggerId = IHCHOJFOAAJ;
		mAreaPoints2D = EOOFPGNPJEF();
		VerticalLiftGridId = uint.Parse(KNMDCDIPGLN());
		JJFCCPGGFEN.SetAttribute("id", IHCHOJFOAAJ.ToString());
		JJFCCPGGFEN.SetAttribute("type", 21.ToString());
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("AreaPoints");
		for (int i = 0; i < mAreaPoints2D.Length; i++)
		{
			XmlElement xmlElement2 = JLAKIDBEJPC.CreateElement("Point");
			xmlElement2.SetAttribute("pos", mAreaPoints2D[i].ToString());
			xmlElement.AppendChild(xmlElement2);
		}
		JJFCCPGGFEN.AppendChild(xmlElement);
		JJFCCPGGFEN.SetAttribute("is_interactive", VerticalCanControlBySelf.ToString());
		return base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN, LIPMLLHIBKH: true);
	}

	private string JGONLABMKHB()
	{
		switch (VerticalStyleStateType)
		{
		case POIGNCJJIGF._201:
			RelationAddMapId = 201u;
			break;
		case POIGNCJJIGF._202:
			RelationAddMapId = 202u;
			break;
		case POIGNCJJIGF._203:
			RelationAddMapId = 203u;
			break;
		case POIGNCJJIGF._204:
			RelationAddMapId = 204u;
			break;
		case POIGNCJJIGF._205:
			RelationAddMapId = 205u;
			break;
		case POIGNCJJIGF._206:
			RelationAddMapId = 206u;
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		int num = (VerticalCanControlBySelf ? 1 : 0);
		int num2 = (GridIsHollow ? 1 : 0);
		return $"{MachineGroupID.ToString()}|{RelationAddMapId.ToString()}|{(int)VerticalStateType}|" + $"{(int)VerticalLiftGridId}|{num}|{num2}";
	}
}
