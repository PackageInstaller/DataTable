using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml;
using GF2.FixedMath;
using LogEngine;
using UnityEngine;

public class LTBSpecialCmd : LevelTriggerBase, INOIBBANPPM
{
	public static HashSet<int> s_LTBSpecialCmdIDs = new HashSet<int>();

	public Vector2[] mAreaPoints2D;

	[CompilerGenerated]
	private int HMJJCGIACJA__BackingField;

	[CompilerGenerated]
	private bool JOOIDCMBNCL__BackingField;

	[CompilerGenerated]
	private bool FBJKELOOMNC__BackingField = true;

	public int CmdType;

	public bool ShowCmdUI = true;

	public EnemyGroup EnemyGroup;

	public BoxCollider mAreaCollider;

	public OFFCPHPKDFL Dir;

	public uint FocusGridId;

	public float FocusTime;

	public int NumOfLineObj;

	public bool IsExtraBonus;

	public bool HideEffectOnTriggerDisable;

	public List<PEHOEJELMKM> triggerGridIds = new List<PEHOEJELMKM>();

	private List<GameObject> MEKEIOIDMNG = new List<GameObject>();

	public uint[] LineObjGridIds = new uint[0];

	public DMIEPILODDO[] LineObjDirs = new DMIEPILODDO[0];

	public int triggerId;

	public int HEHPCAAMINJ
	{
		[CompilerGenerated]
		get
		{
			return HMJJCGIACJA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HMJJCGIACJA__BackingField = value;
		}
	}

	public bool JBJOOJNHNKP
	{
		[CompilerGenerated]
		get
		{
			return JOOIDCMBNCL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JOOIDCMBNCL__BackingField = value;
		}
	}

	public bool DNJKLLEIAKP
	{
		[CompilerGenerated]
		get
		{
			return FBJKELOOMNC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FBJKELOOMNC__BackingField = value;
		}
	}

	public AMOAOLHFPOP[] IALEPFBAIPI()
	{
		return LLDKCAAJPLP.JKMGHABEIIJ(mAreaPoints2D).ToArray();
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN, bool LIPMLLHIBKH = false)
	{
		bool result = true;
		triggerId = IHCHOJFOAAJ;
		mAreaPoints2D = EOOFPGNPJEF();
		JJFCCPGGFEN.SetAttribute("id", IHCHOJFOAAJ.ToString());
		JJFCCPGGFEN.SetAttribute("type", 14.ToString());
		JJFCCPGGFEN.SetAttribute("friend_trigger", DNJKLLEIAKP.ToString());
		JJFCCPGGFEN.SetAttribute("enemy_trigger", JBJOOJNHNKP.ToString());
		int cmdType = CmdType;
		JJFCCPGGFEN.SetAttribute("cmd_type", cmdType.ToString());
		JJFCCPGGFEN.SetAttribute("FocusTime", FocusTime.ToString());
		JJFCCPGGFEN.SetAttribute("IsExtraBonus", IsExtraBonus.ToString());
		JJFCCPGGFEN.SetAttribute("HideEffectOnTriggerDisable", HideEffectOnTriggerDisable.ToString());
		JJFCCPGGFEN.SetAttribute("FocusGridId", FocusGridId.ToString());
		JJFCCPGGFEN.SetAttribute("show_ui", ShowCmdUI.ToString());
		JJFCCPGGFEN.SetAttribute("special_cmd_id", HEHPCAAMINJ.ToString());
		JJFCCPGGFEN.SetAttribute("bind_enemy_group_id", ((!(EnemyGroup == null)) ? EnemyGroup.GroupID : 0).ToString());
		int num = 0;
		if (Dir == OFFCPHPKDFL.Angle_90)
		{
			num = -90;
		}
		else if (Dir == OFFCPHPKDFL.Angle90)
		{
			num = 90;
		}
		else if (Dir == OFFCPHPKDFL.Angle180)
		{
			num = 180;
		}
		JJFCCPGGFEN.SetAttribute("interaction_dir", num.ToString());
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
		XmlElement xmlElement3 = JLAKIDBEJPC.CreateElement("grids_id");
		foreach (PEHOEJELMKM triggerGridId in triggerGridIds)
		{
			XmlElement xmlElement4 = JLAKIDBEJPC.CreateElement("param");
			xmlElement4.SetAttribute("id", triggerGridId.IHCHOJFOAAJ.ToString());
			xmlElement4.SetAttribute("size", $"{triggerGridId.MICLJJNHJEA.x},{triggerGridId.MICLJJNHJEA.y}");
			xmlElement3.AppendChild(xmlElement4);
		}
		JJFCCPGGFEN.AppendChild(xmlElement3);
		BACKBDEHCEM(JLAKIDBEJPC, JJFCCPGGFEN);
		if (!base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN, !JBJOOJNHNKP))
		{
			result = false;
		}
		return result;
	}

	public override void FAGHHFMMNLH(BKMHGHJGIKD DMLAAAJAFLL)
	{
		base.FAGHHFMMNLH(DMLAAAJAFLL);
		triggerId = DMLAAAJAFLL.AACBFHMKGLK;
		List<Vector2> list = new List<Vector2>();
		foreach (Vector3 item in DMLAAAJAFLL.MLIBANDIOIP)
		{
			list.Add(new Vector2(item.x, item.z));
		}
		mAreaPoints2D = list.ToArray();
		JBJOOJNHNKP = DMLAAAJAFLL.NGIAFGHGPOH;
		DNJKLLEIAKP = DMLAAAJAFLL.KHMAJECBPDP;
		FocusTime = DMLAAAJAFLL.IOPCOEKKMNN;
		IsExtraBonus = DMLAAAJAFLL.ECOJMANBIOH;
		HideEffectOnTriggerDisable = DMLAAAJAFLL.FNOHJOBMHJO;
		FocusGridId = DMLAAAJAFLL.MILFFDGLBFK;
		LineObjDirs = DMLAAAJAFLL.EIMHJCJNGDN.ToArray();
		LineObjGridIds = DMLAAAJAFLL.GGINFKPGKBK.ToArray();
		CmdType = DMLAAAJAFLL.BHIFKBFHJPJ;
		ShowCmdUI = DMLAAAJAFLL.JIKOEOHLHJP;
		if (DMLAAAJAFLL.BFCBAKICBFH == 0)
		{
			Dir = OFFCPHPKDFL.Angle0;
		}
		else if (DMLAAAJAFLL.BFCBAKICBFH == 90)
		{
			Dir = OFFCPHPKDFL.Angle90;
		}
		else if (DMLAAAJAFLL.BFCBAKICBFH == -90)
		{
			Dir = OFFCPHPKDFL.Angle_90;
		}
		else if (DMLAAAJAFLL.BFCBAKICBFH == 180)
		{
			Dir = OFFCPHPKDFL.Angle180;
		}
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
		transform.Rotate(new Vector3(0f, DMLAAAJAFLL.NIINKNEDNMP, 0f));
		HEHPCAAMINJ = (DMLAAAJAFLL.COOMKONAJKP.HasAttribute("special_cmd_id") ? int.Parse(DMLAAAJAFLL.COOMKONAJKP.GetAttribute("special_cmd_id")) : 0);
		if (HEHPCAAMINJ != 0)
		{
			s_LTBSpecialCmdIDs.Add(HEHPCAAMINJ);
		}
		else
		{
			HEHPCAAMINJ = CKOIKCJOBHO();
		}
		int num = (DMLAAAJAFLL.COOMKONAJKP.HasAttribute("bind_enemy_group_id") ? int.Parse(DMLAAAJAFLL.COOMKONAJKP.GetAttribute("bind_enemy_group_id")) : 0);
		if (num != 0)
		{
			GameObject gameObject = LLDKCAAJPLP.MLCEPHLBOHE(-1L, 0u, num);
			EnemyGroup = gameObject.GetComponent<EnemyGroup>();
		}
		triggerGridIds = DMLAAAJAFLL.CLOPBKPCOIL;
		NumOfLineObj = DMLAAAJAFLL.GGINFKPGKBK.Count;
		JGFMPCCCNGP();
	}

	public override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN, int IHCHOJFOAAJ = 0)
	{
		JJFCCPGGFEN.SetAttribute("func", 14.ToString());
		string empty = string.Empty;
		empty = ((!JBJOOJNHNKP) ? "1|1,2,3,4" : ("2|" + LLDKCAAJPLP.HADAHIHGHJG(NABCKELIEKA())));
		string text = KNMDCDIPGLN();
		if (text == null)
		{
			return false;
		}
		int num = ((!(EnemyGroup == null)) ? EnemyGroup.GroupID : 0);
		empty = $"{empty}|{text}|{CmdType}|{ShowCmdUI}|{HEHPCAAMINJ}|{num}";
		int num2 = 0;
		if (Dir == OFFCPHPKDFL.Angle_90)
		{
			num2 = -90;
		}
		else if (Dir == OFFCPHPKDFL.Angle90)
		{
			num2 = 90;
		}
		else if (Dir == OFFCPHPKDFL.Angle180)
		{
			num2 = 180;
		}
		empty += $"|{num2}";
		if (triggerGridIds.Count > 0)
		{
			empty += "|";
			foreach (PEHOEJELMKM triggerGridId in triggerGridIds)
			{
				empty += $"{triggerGridId.IHCHOJFOAAJ}:{triggerGridId.MICLJJNHJEA.x},{triggerGridId.MICLJJNHJEA.y};";
			}
		}
		else
		{
			empty += "|";
		}
		empty = empty + "|" + FocusTime + "|" + FocusGridId;
		if (LineObjGridIds.Length != 0)
		{
			empty += "|";
			for (int i = 0; i < LineObjGridIds.Length; i++)
			{
				empty = empty + LineObjGridIds[i] + ":" + (int)LineObjDirs[i] + ";";
			}
		}
		else
		{
			empty += "|";
		}
		empty += $"|{IsExtraBonus}|{HideEffectOnTriggerDisable}";
		JJFCCPGGFEN.SetAttribute("args", empty);
		return true;
	}

	public static int CKOIKCJOBHO()
	{
		for (int i = 1; i < int.MaxValue; i++)
		{
			if (!s_LTBSpecialCmdIDs.Contains(i))
			{
				s_LTBSpecialCmdIDs.Add(i);
				return i;
			}
		}
		return 0;
	}

	private void BACKBDEHCEM(XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("LineObjs");
		for (int i = 0; i < LineObjGridIds.Length; i++)
		{
			XmlElement xmlElement2 = JLAKIDBEJPC.CreateElement("LineObj");
			xmlElement2.SetAttribute("LineObjGridId", LineObjGridIds[i].ToString());
			int num = (int)LineObjDirs[i];
			xmlElement2.SetAttribute("LineObjDir", num.ToString());
			xmlElement.AppendChild(xmlElement2);
		}
		JJFCCPGGFEN.AppendChild(xmlElement);
	}

	private unsafe GameObject GNPBFBIGCJF()
	{
		//IL_0005: Invalid comparison between Unknown and F4
		if (!((float)/*Error near IL_0007: Stack underflow*/ > 0.04372523f))
		{
			_ = *(byte*)10;
			/*Error near IL_000a: Unknown opcode: 0xCD*/;
		}
		/*Error near IL_0045: Read out of bounds.*/;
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

	public void JGFMPCCCNGP()
	{
		if (triggerGridIds.Count > 0)
		{
			foreach (PEHOEJELMKM triggerGridId in triggerGridIds)
			{
				if (triggerGridId != null && triggerGridId.IHCHOJFOAAJ != 0 && LevelEditTool.Instance.LMIIDBEPPIF.EFNOKNLJFLE(triggerGridId.IHCHOJFOAAJ) != null)
				{
					GameObject gameObject = GNPBFBIGCJF();
					if (gameObject != null)
					{
						gameObject.gameObject.SetActive(value: true);
						gameObject.transform.parent = base.gameObject.transform;
						gameObject.transform.position = LevelEditTool.Instance.LMIIDBEPPIF.EFNOKNLJFLE(triggerGridId.IHCHOJFOAAJ).DNDDFBCEICN;
						MEKEIOIDMNG.Add(gameObject);
					}
				}
			}
			return;
		}
		foreach (GameObject item in MEKEIOIDMNG)
		{
			item.SetActive(value: false);
		}
	}

	public void ALPGPMGMIMO(uint OGCDMPENHOI)
	{
		bool flag = false;
		foreach (PEHOEJELMKM triggerGridId in triggerGridIds)
		{
			if (triggerGridId.IHCHOJFOAAJ == OGCDMPENHOI)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			triggerGridIds.Add(new PEHOEJELMKM
			{
				IHCHOJFOAAJ = OGCDMPENHOI,
				MICLJJNHJEA = Vector2Int.one
			});
		}
		JGFMPCCCNGP();
	}
}
