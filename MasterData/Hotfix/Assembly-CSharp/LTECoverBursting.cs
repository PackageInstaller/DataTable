using System;
using System.Collections.Generic;
using System.Xml;
using GF2.FixedMath;
using LogEngine;
using UnityEngine;

public class LTECoverBursting : LevelTriggerEventBase
{
	private const string ICDAAKFEAKO = "speical_cmd_id";

	private const string MEINPFMIBHG = "TriggerRoot";

	public LTBSpecialCmd SpecialCmd;

	private const string PKHMLLCHPLO = "AreaPoints";

	public Vector2[] mAreaPoints2D;

	private BoxCollider OMGPFOHDEOC;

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

	private LTBSpecialCmd PKFOACDHBPC(int IHCHOJFOAAJ)
	{
		GameObject gameObject = GameObject.Find("TriggerRoot");
		if (gameObject != null)
		{
			LTBSpecialCmd[] componentsInChildren = gameObject.GetComponentsInChildren<LTBSpecialCmd>();
			foreach (LTBSpecialCmd lTBSpecialCmd in componentsInChildren)
			{
				if (lTBSpecialCmd.triggerId == IHCHOJFOAAJ)
				{
					return lTBSpecialCmd;
				}
			}
		}
		return null;
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		int iHCHOJFOAAJ = 0;
		if (JJFCCPGGFEN.HasAttribute("speical_cmd_id"))
		{
			iHCHOJFOAAJ = int.Parse(JJFCCPGGFEN.GetAttribute("speical_cmd_id"));
		}
		SpecialCmd = PKFOACDHBPC(iHCHOJFOAAJ);
		gameObject.name = "掩体爆破事件";
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		if (SpecialCmd == null)
		{
			Debug.LogError("仅提示：事件 - " + gameObject.name + " 存在空配置!");
			return false;
		}
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		mAreaPoints2D = EOOFPGNPJEF(SpecialCmd.transform);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 41.ToString());
		if (SpecialCmd != null)
		{
			PLDPOFHAAMB.SetAttribute("speical_cmd_id", SpecialCmd.triggerId.ToString());
		}
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("AreaPoints");
		for (int i = 0; i < mAreaPoints2D.Length; i++)
		{
			XmlElement xmlElement2 = JLAKIDBEJPC.CreateElement("Point");
			xmlElement2.SetAttribute("pos", mAreaPoints2D[i].ToString());
			xmlElement.AppendChild(xmlElement2);
		}
		Transform transform = SpecialCmd.transform.Find("区域");
		xmlElement.SetAttribute("angle", transform.rotation.eulerAngles.y.ToString());
		JJFCCPGGFEN.AppendChild(xmlElement);
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	public AMOAOLHFPOP[] IALEPFBAIPI()
	{
		return LLDKCAAJPLP.JKMGHABEIIJ(mAreaPoints2D).ToArray();
	}

	protected Vector2[] EOOFPGNPJEF(Transform FEEMNNNAJCK = null)
	{
		Transform transform = FEEMNNNAJCK.Find("区域");
		if (transform != null)
		{
			Vector2 vector = new Vector2(transform.position.x, transform.position.z);
			BoxCollider component = transform.GetComponent<BoxCollider>();
			Vector2[] array = new Vector2[4];
			float y = transform.rotation.eulerAngles.y;
			if (component != null)
			{
				array[0] = vector + BKMHGHJGIKD.DCLAJKEOCMC(new Vector2(-1f * component.size.x / 2f, -1f * component.size.z / 2f), y);
				array[1] = vector + BKMHGHJGIKD.DCLAJKEOCMC(new Vector2(-1f * component.size.x / 2f, component.size.z / 2f), y);
				array[2] = vector + BKMHGHJGIKD.DCLAJKEOCMC(new Vector2(component.size.x / 2f, component.size.z / 2f), y);
				array[3] = vector + BKMHGHJGIKD.DCLAJKEOCMC(new Vector2(component.size.x / 2f, -1f * component.size.z / 2f), y);
			}
			List<Vector2> list = new List<Vector2>();
			Vector2[] array2 = array;
			foreach (Vector2 item in array2)
			{
				list.Add(item);
			}
			return list.ToArray();
		}
		return null;
	}

	public unsafe override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(IntPtr*)4;
		/*Error near IL_0004: Invalid field token*/;
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 34.ToString());
		string text = SpecialCmd.triggerId.ToString();
		text = text + "|" + KNMDCDIPGLN();
		JJFCCPGGFEN.SetAttribute("args", text);
		return true;
	}
}
