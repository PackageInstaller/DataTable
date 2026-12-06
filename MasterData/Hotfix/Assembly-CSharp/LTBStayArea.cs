using System.Collections.Generic;
using System.Xml;
using GF2.FixedMath;
using LogEngine;
using UnityEngine;

public class LTBStayArea : LevelTriggerBase
{
	private const string FHPGEIDMODJ = "EnemyRoot";

	public Vector2[] mAreaPoints2D;

	private bool ANIAFIBEOKO;

	public int TriggerCount = 1;

	public bool IsRoleRoundCheck;

	private bool PEOJPKIFEDO = true;

	private BoxCollider EFNHEIIICFF;

	public StageSide TriggerStageSide = StageSide.Player1;

	public bool TriggerWithoutOperationDone;

	public bool IsCheckEnemyGroup;

	public EnemyGroup[] EnemyGroups;

	public int triggerId;

	public bool JBJOOJNHNKP
	{
		get
		{
			return ANIAFIBEOKO;
		}
		set
		{
			ANIAFIBEOKO = value;
		}
	}

	public bool DNJKLLEIAKP
	{
		get
		{
			return PEOJPKIFEDO;
		}
		set
		{
			PEOJPKIFEDO = value;
		}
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

	public override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN, int IHCHOJFOAAJ = 0)
	{
		JJFCCPGGFEN.SetAttribute("func", 11.ToString());
		string empty = string.Empty;
		empty = ((!JBJOOJNHNKP) ? "1|1,2,3,4" : ("2|" + LLDKCAAJPLP.HADAHIHGHJG(NABCKELIEKA())));
		string text = KNMDCDIPGLN();
		if (text == null)
		{
			return false;
		}
		empty += "|";
		empty += text;
		empty += "|";
		string text2 = empty;
		int triggerStageSide = (int)TriggerStageSide;
		empty = text2 + triggerStageSide;
		empty += "|";
		empty += TriggerWithoutOperationDone;
		empty += "|";
		empty += TriggerCount;
		empty += "|";
		empty += IsRoleRoundCheck;
		empty += "|";
		empty += IsCheckEnemyGroup;
		empty += "|";
		empty += FKNMCKGCBDP();
		JJFCCPGGFEN.SetAttribute("args", empty);
		return true;
	}

	public override void FAGHHFMMNLH(BKMHGHJGIKD DMLAAAJAFLL)
	{
		base.FAGHHFMMNLH(DMLAAAJAFLL);
		triggerId = DMLAAAJAFLL.AACBFHMKGLK;
		List<Vector2> list = new List<Vector2>();
		for (int i = 0; i < DMLAAAJAFLL.MLIBANDIOIP.Count; i++)
		{
			Vector3 vector = DMLAAAJAFLL.MLIBANDIOIP.get_Item(i);
			list.Add(new Vector2(vector.x, vector.z));
		}
		mAreaPoints2D = list.ToArray();
		JBJOOJNHNKP = DMLAAAJAFLL.NGIAFGHGPOH;
		DNJKLLEIAKP = DMLAAAJAFLL.KHMAJECBPDP;
		TriggerStageSide = DMLAAAJAFLL.OJKILEINDEM;
		TriggerWithoutOperationDone = DMLAAAJAFLL.MEMHBNFKMKB;
		TriggerCount = DMLAAAJAFLL.EILNPPEJHOH;
		IsRoleRoundCheck = DMLAAAJAFLL.BMIEFBIGCKD;
		IsCheckEnemyGroup = DMLAAAJAFLL.IDPJAKJKABB;
		List<int> list2 = new List<int>();
		string[] array = DMLAAAJAFLL.CNGDJIOIHJO.Split(',');
		for (int j = 0; j < array.Length; j++)
		{
			if (int.TryParse(array[j], out var result) && result > 0)
			{
				list2.Add(result);
			}
		}
		EnemyGroups = new EnemyGroup[list2.Count];
		for (int k = 0; k < list2.Count; k++)
		{
			EnemyGroups[k] = FOIMPGGHHAB(list2.get_Item(k));
		}
		Transform transform = base.transform.Find("区域");
		if (transform != null)
		{
			EFNHEIIICFF = transform.GetComponent<BoxCollider>();
			if (EFNHEIIICFF != null && list.Count == 4)
			{
				float magnitude = (list.get_Item(3) - list.get_Item(0)).magnitude;
				float magnitude2 = (list.get_Item(1) - list.get_Item(0)).magnitude;
				Vector3 size = new Vector3(magnitude, 1f, magnitude2);
				Vector2 vector2 = (list.get_Item(0) + list.get_Item(1) + list.get_Item(2) + list.get_Item(3)) / 4f;
				EFNHEIIICFF.transform.position = new Vector3(vector2.x, 0.1f, vector2.y);
				EFNHEIIICFF.size = size;
			}
		}
		transform.Rotate(new Vector3(0f, DMLAAAJAFLL.NIINKNEDNMP, 0f));
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN, bool LIPMLLHIBKH = false)
	{
		bool result = true;
		triggerId = IHCHOJFOAAJ;
		mAreaPoints2D = EOOFPGNPJEF();
		JJFCCPGGFEN.SetAttribute("id", IHCHOJFOAAJ.ToString());
		JJFCCPGGFEN.SetAttribute("type", 8.ToString());
		JJFCCPGGFEN.SetAttribute("friend_trigger", DNJKLLEIAKP.ToString());
		JJFCCPGGFEN.SetAttribute("enemy_trigger", JBJOOJNHNKP.ToString());
		int triggerStageSide = (int)TriggerStageSide;
		JJFCCPGGFEN.SetAttribute("can_trigger_side", triggerStageSide.ToString());
		JJFCCPGGFEN.SetAttribute("trigger_without_operation_done", TriggerWithoutOperationDone.ToString());
		JJFCCPGGFEN.SetAttribute("TriggerCount", TriggerCount.ToString());
		JJFCCPGGFEN.SetAttribute("IsRoleRoundCheck", IsRoleRoundCheck.ToString());
		JJFCCPGGFEN.SetAttribute("IsCheckEnemyGroup", IsCheckEnemyGroup.ToString());
		JJFCCPGGFEN.SetAttribute("EnemyGroups", FKNMCKGCBDP());
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("AreaPoints");
		for (int i = 0; i < mAreaPoints2D.Length; i++)
		{
			XmlElement xmlElement2 = JLAKIDBEJPC.CreateElement("Point");
			xmlElement2.SetAttribute("pos", mAreaPoints2D[i].ToString());
			xmlElement.AppendChild(xmlElement2);
		}
		Transform transform = base.transform.Find("区域");
		xmlElement.SetAttribute("angle", transform.rotation.eulerAngles.y.ToString());
		JJFCCPGGFEN.AppendChild(xmlElement);
		if (JBJOOJNHNKP)
		{
			if (!base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN))
			{
				result = false;
			}
		}
		else if (!base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN, LIPMLLHIBKH: true))
		{
			result = false;
		}
		return result;
	}

	private EnemyGroup FOIMPGGHHAB(int IHCHOJFOAAJ)
	{
		//IL_0008: Invalid comparison between I4 and Unknown
		//IL_0031: Invalid comparison between Unknown and I4
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (8 < (int)/*Error near IL_0006: ldloca 48 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000e: Stack underflow*/ != 0)
		{
			/*Error near IL_000e: Unknown opcode: 0xCC*/;
		}
		if (/*Error near IL_0029: Stack underflow*/ > /*Error near IL_0029: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_002e: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0030: Stack underflow*/ > /*Error near IL_0030: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0033: Stack underflow*/ >= (int)(uint)/*Error near IL_0031: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0038: Stack underflow*/ < /*Error near IL_0038: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_003a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public string FKNMCKGCBDP()
	{
		string text = "";
		if (IsCheckEnemyGroup && EnemyGroups.Length != 0)
		{
			for (int i = 0; i < EnemyGroups.Length; i++)
			{
				if (EnemyGroups[i] == null)
				{
					Debug.LogError("仅提示：区域触发器 - " + gameObject.name + " 存在空怪物组!");
				}
				else
				{
					text = ((i != 0) ? (text + $",{EnemyGroups[i].GroupID}") : (text + $"{EnemyGroups[i].GroupID}"));
				}
			}
		}
		return text;
	}

	public AMOAOLHFPOP[] IALEPFBAIPI()
	{
		return LLDKCAAJPLP.JKMGHABEIIJ(mAreaPoints2D).ToArray();
	}
}
