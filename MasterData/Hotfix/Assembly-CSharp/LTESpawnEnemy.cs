using System.Collections.Generic;
using System.Xml;
using GF2.FixedMath;
using LogEngine;
using UnityEngine;

public class LTESpawnEnemy : LevelTriggerEventBase
{
	public enum EMBBMJJBHJO
	{
		Normal,
		Alarm
	}

	public int performanceId = 1;

	public bool bUseBornSkill;

	public bool bForcePerformance;

	public bool isWatchMonster = true;

	public List<string> refreshShowPoints = new List<string>();

	public int cameraType;

	public bool bRandomArea;

	public string refreshShowPointsStr;

	public Vector2[] mAreaPoints2D;

	private BoxCollider EFNHEIIICFF;

	public EMBBMJJBHJO mEnemyBornState;

	[SerializeField]
	private bool useWave;

	[SerializeField]
	private int waveId;

	[SerializeField]
	private string waveParam = string.Empty;

	public bool JDLLFEKBMKG
	{
		get
		{
			return useWave;
		}
		set
		{
			useWave = value;
		}
	}

	public int CJPAFMFODHK
	{
		get
		{
			return waveId;
		}
		set
		{
			waveId = value;
		}
	}

	public string BKOBGOMJOBA
	{
		get
		{
			return waveParam;
		}
		set
		{
			waveParam = value;
		}
	}

	public string COHCPFNJGJJ
	{
		get
		{
			if (!bRandomArea)
			{
				return string.Empty;
			}
			string text = string.Empty;
			AMOAOLHFPOP[] array = IALEPFBAIPI();
			if (array == null || array.Length == 0)
			{
				LoggerHelper.Error("位置触发器有效点位数为0！");
				return string.Empty;
			}
			List<uint> list = new List<uint>();
			for (int i = 0; i < array.Length; i++)
			{
				uint num = OEOECJDKKGM.OOMJHFMKNCA((ushort)Mathf.FloorToInt(fix64.EPKDOJLJKKD(OEOECJDKKGM.IBODMENCKFG, fix64.MEKONCAOKFG(array[i].HIBJHKBGELE.x)).AEGDKGKFIEC()), (ushort)Mathf.FloorToInt(fix64.EPKDOJLJKKD(OEOECJDKKGM.IBODMENCKFG, fix64.MEKONCAOKFG(array[i].HIBJHKBGELE.z)).AEGDKGKFIEC()));
				if (!list.Contains(num))
				{
					list.Add(num);
					text += num;
					text += ",";
				}
			}
			if (text.LastIndexOf(',') == text.Length - 1)
			{
				text = text.Remove(text.LastIndexOf(','));
			}
			return text;
		}
	}

	protected virtual void NPAGOCJANEN(XmlElement PBMIOFBFMIF, XmlElement PLDPOFHAAMB)
	{
	}

	public AMOAOLHFPOP[] IALEPFBAIPI()
	{
		return LLDKCAAJPLP.JKMGHABEIIJ(mAreaPoints2D).ToArray();
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = DACLEAEPDKJ();
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	protected virtual void PIGAJNHJFFN(XmlElement BCKMLOCPKMD)
	{
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		FNPCDMBDLHL fNPCDMBDLHL = (FNPCDMBDLHL)int.Parse(JJFCCPGGFEN.GetAttribute("type"));
		if (JJFCCPGGFEN.HasAttribute("performance_id"))
		{
			performanceId = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "performance_id");
		}
		if (JJFCCPGGFEN.HasAttribute("use_born_skill"))
		{
			bUseBornSkill = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "use_born_skill");
		}
		if (JJFCCPGGFEN.HasAttribute("force_performance"))
		{
			bForcePerformance = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "force_performance");
		}
		if (JJFCCPGGFEN.HasAttribute("is_watch_spawn"))
		{
			isWatchMonster = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "is_watch_spawn");
		}
		else
		{
			isWatchMonster = true;
		}
		if (JJFCCPGGFEN.HasAttribute("is_watch_spawn"))
		{
			mEnemyBornState = (EMBBMJJBHJO)BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "mEnemyBornState");
		}
		else
		{
			mEnemyBornState = EMBBMJJBHJO.Normal;
		}
		if (JJFCCPGGFEN.HasAttribute("camera_type"))
		{
			cameraType = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "camera_type");
		}
		if (JJFCCPGGFEN.HasAttribute("random_area"))
		{
			bRandomArea = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "random_area");
		}
		if (JJFCCPGGFEN.HasAttribute("use_wave"))
		{
			useWave = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "use_wave");
		}
		else
		{
			useWave = false;
		}
		waveId = (JJFCCPGGFEN.HasAttribute("wave_id") ? BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "wave_id") : 0);
		waveParam = (JJFCCPGGFEN.HasAttribute("wave_param") ? BKMHGHJGIKD.FEGBNMBHLLI(JJFCCPGGFEN, "wave_param") : string.Empty);
		numOfShowPoint = 0;
		refreshShowPoints.Clear();
		if (JJFCCPGGFEN.HasAttribute("refresh_show_pointsStr"))
		{
			refreshShowPointsStr = BKMHGHJGIKD.FEGBNMBHLLI(JJFCCPGGFEN, "refresh_show_pointsStr");
			string[] array = refreshShowPointsStr.Split(FOLNGIKNDAM.BMJKGGMKMKC);
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					string item = array[i].Split('(')[1].Split(')')[0];
					numOfShowPoint++;
					refreshShowPoints.Add(item);
				}
			}
		}
		if (JJFCCPGGFEN.GetElementsByTagName("AreaPoints").Count > 0)
		{
			XmlElement xmlElement = JJFCCPGGFEN.GetElementsByTagName("AreaPoints").get_ItemOf(0) as XmlElement;
			List<Vector3> list = new List<Vector3>();
			for (int j = 0; j < xmlElement.ChildNodes.Count; j++)
			{
				Vector2 vector = BKMHGHJGIKD.BKAKCOILECK(((XmlElement)xmlElement.ChildNodes.get_ItemOf(j)).GetAttribute("pos"));
				list.Add(new Vector3(vector.x, 0.1f, vector.y));
			}
			List<Vector2> list2 = new List<Vector2>();
			for (int k = 0; k < list.Count; k++)
			{
				Vector3 vector2 = list.get_Item(k);
				list2.Add(new Vector2(vector2.x, vector2.z));
			}
			mAreaPoints2D = list2.ToArray();
			Transform transform = base.transform.Find("随机范围");
			if (transform != null)
			{
				EFNHEIIICFF = transform.GetComponent<BoxCollider>();
				if (EFNHEIIICFF != null && list2.Count == 4)
				{
					float magnitude = (list2.get_Item(3) - list2.get_Item(0)).magnitude;
					float magnitude2 = (list2.get_Item(1) - list2.get_Item(0)).magnitude;
					Vector3 size = new Vector3(magnitude, 1f, magnitude2);
					Vector2 vector3 = (list2.get_Item(0) + list2.get_Item(1) + list2.get_Item(2) + list2.get_Item(3)) / 4f;
					EFNHEIIICFF.transform.position = new Vector3(vector3.x, 0.1f, vector3.y);
					EFNHEIIICFF.size = size;
				}
				transform.gameObject.SetActive(bRandomArea);
			}
		}
		if (fNPCDMBDLHL == GJPJBIGBCKM)
		{
			XmlElement xmlElement2 = JJFCCPGGFEN.GetElementsByTagName("SpawnRoles").get_ItemOf(0) as XmlElement;
			roleObjs = new GameObject[xmlElement2.ChildNodes.Count];
			mEventData = new ABGBPOFKNJA();
			mEventData.GJPJBIGBCKM = GJPJBIGBCKM;
			for (int l = 0; l < xmlElement2.ChildNodes.Count; l++)
			{
				XmlElement xmlElement3 = xmlElement2.ChildNodes.get_ItemOf(l) as XmlElement;
				if (xmlElement3.Name.Equals("Group"))
				{
					AGBFLNLOJIF(xmlElement3, GGCKGGGGNHO: false, l);
				}
				else
				{
					BLKMBDLNPGA(xmlElement3, GGCKGGGGNHO: false, l);
				}
				numOfRole = l + 1;
			}
			PNHMAIMCHNL(JJFCCPGGFEN);
		}
		PIGAJNHJFFN(JJFCCPGGFEN);
	}

	protected virtual KLIANLLDGJL CHHGPAADHMN()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	protected virtual void BNLLEMNFBGM(GameObject PFCCCLNHAFL, XmlElement LAOCNDJGLHF, XmlDocument JLAKIDBEJPC)
	{
		int key = (int)(LLDKCAAJPLP.OPALACLJDIA * 1000) + PFCCCLNHAFL.GetComponent<EnemyGroup>().GroupID;
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("Group");
		xmlElement.SetAttribute("group_id", key.ToString());
		xmlElement.SetAttribute("expand_wave_id", PFCCCLNHAFL.GetComponent<EnemyGroup>().ExpandWaveId.ToString());
		int num = 0;
		if (LLDKCAAJPLP.NHNBFBLHDDD.ContainsKey(key))
		{
			num = LLDKCAAJPLP.NHNBFBLHDDD.get_Item(key).get_Item(0);
		}
		else
		{
			num = LLDKCAAJPLP.DELGCJLMGAM();
			List<int> value = new List<int>();
			LLDKCAAJPLP.NHNBFBLHDDD.set_Item(key, value);
		}
		foreach (Transform item in PFCCCLNHAFL.transform)
		{
			if (item.GetComponent<EnemyGroup>() != null)
			{
				BNLLEMNFBGM(item.gameObject, xmlElement, JLAKIDBEJPC);
				continue;
			}
			OAJLFFGMKHN(item.gameObject, xmlElement, num, JLAKIDBEJPC);
			List<int> list = LLDKCAAJPLP.NHNBFBLHDDD.get_Item(key);
			if (!list.Contains(num))
			{
				list.Add(num);
			}
			num++;
		}
		LAOCNDJGLHF.AppendChild(xmlElement);
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", ((int)CHHGPAADHMN()).ToString());
		string text = LLDKCAAJPLP.MGPPPEJGOOK(PDDEOKECIMH());
		text = text + "|" + performanceId;
		text = text + "|" + (bUseBornSkill ? "1" : "0");
		text = text + "|" + (bForcePerformance ? "1" : "0");
		text = text + "|" + cameraType;
		text = text + "|" + refreshShowPoints.Count + ";";
		if (refreshShowPoints.Count > 0)
		{
			for (int i = 0; i < refreshShowPoints.Count; i++)
			{
				if (refreshShowPoints.get_Item(i) == null)
				{
					Debug.LogError("仅提示：刷怪事件 - " + gameObject.name + " 存在空配置!");
				}
				else
				{
					text = ((i != 0) ? (text + ";(" + refreshShowPoints.get_Item(i) + ")") : (text + "(" + refreshShowPoints.get_Item(i) + ")"));
				}
			}
		}
		text = text + "|" + (isWatchMonster ? 1 : 0);
		text = text + "|" + (int)mEnemyBornState;
		AGNDKJCNIFL(ref text);
		text = text + "|" + (useWave ? "1" : "0");
		text = text + "|" + waveId;
		text = text + "|" + (waveParam ?? string.Empty);
		JJFCCPGGFEN.SetAttribute("args", text);
		return true;
	}

	protected virtual void AGBFLNLOJIF(XmlElement JJFCCPGGFEN, bool GGCKGGGGNHO, int OHGNCLJIIIE)
	{
		int num = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "group_id") % (int)(LLDKCAAJPLP.OPALACLJDIA * 1000);
		for (int i = 0; i < JJFCCPGGFEN.ChildNodes.Count; i++)
		{
			XmlElement xmlElement = (XmlElement)JJFCCPGGFEN.ChildNodes.get_ItemOf(i);
			if (xmlElement.Name.Equals("Group"))
			{
				AGBFLNLOJIF(xmlElement, GGCKGGGGNHO: true, OHGNCLJIIIE);
			}
			else
			{
				BLKMBDLNPGA(xmlElement, GGCKGGGGNHO: true, OHGNCLJIIIE);
			}
		}
		BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "show_dead_camera");
		BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "modification");
		BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "is_multi");
		BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "guardradius");
		BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "expand_skill");
		uint result = 0u;
		if (JJFCCPGGFEN.HasAttribute("args"))
		{
			string[] array = JJFCCPGGFEN.GetAttribute("args").Split(FOLNGIKNDAM.BBGAPLBKDPF);
			if (array.Length != 0)
			{
				uint.TryParse(array[0], out result);
			}
		}
		if (!GGCKGGGGNHO && !Application.isPlaying)
		{
			roleObjs[OHGNCLJIIIE] = LLDKCAAJPLP.MLCEPHLBOHE(-1L, 0u, num);
			if (roleObjs[OHGNCLJIIIE] == null)
			{
				LoggerHelper.Error("(刷怪事件)group_id:" + num + "的怪物组设置为空！");
			}
		}
	}

	protected virtual void AGNDKJCNIFL(ref string FJOHFBDLKDH)
	{
	}

	protected virtual FNPCDMBDLHL DACLEAEPDKJ()
	{
		return FNPCDMBDLHL.eEnemySpawn;
	}

	protected virtual void BLKMBDLNPGA(XmlElement JJFCCPGGFEN, bool GGCKGGGGNHO, int LMOJOLOLOCJ)
	{
		int num = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "role_id");
		uint aDGAEJOCILH = BKMHGHJGIKD.ANLAFJGPLMP(JJFCCPGGFEN, "grid_id");
		int dONIJOKCEHD = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "group_id");
		_ = Vector3.zero;
		if (JJFCCPGGFEN.HasAttribute("rotation"))
		{
			BKMHGHJGIKD.KICGFNFLBHF(JJFCCPGGFEN.GetAttribute("rotation"));
		}
		BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "show_dead_camera");
		BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "modification");
		BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "is_multi");
		BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "guardradius");
		BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "expand_skill");
		uint result = 0u;
		if (JJFCCPGGFEN.HasAttribute("args"))
		{
			string[] array = JJFCCPGGFEN.GetAttribute("args").Split(FOLNGIKNDAM.BBGAPLBKDPF);
			if (array.Length != 0)
			{
				uint.TryParse(array[0], out result);
			}
		}
		if (!Application.isPlaying)
		{
			roleObjs[LMOJOLOLOCJ] = LLDKCAAJPLP.MLCEPHLBOHE(num, aDGAEJOCILH, dONIJOKCEHD);
			if (roleObjs[LMOJOLOLOCJ] == null)
			{
				LoggerHelper.Error("(刷怪事件)role_id:" + num + "的怪物设置为空！");
			}
		}
	}

	protected virtual bool OAJLFFGMKHN(GameObject BAPMMLCJDCC, XmlElement FEGENBAFJIK, int BEOJPGCJIDF, XmlDocument JLAKIDBEJPC)
	{
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("Role");
		EnemyElement enemyElement = LLDKCAAJPLP.BDCONLHDDMK(BAPMMLCJDCC);
		xmlElement.SetAttribute("born_gun_type", enemyElement.m_BornGunType.ToString());
		xmlElement.SetAttribute("id", BEOJPGCJIDF.ToString());
		xmlElement.SetAttribute("role_id", enemyElement.ID.ToString());
		xmlElement.SetAttribute("grid_id", enemyElement.gridId.ToString());
		xmlElement.SetAttribute("rotation", enemyElement.myRotation.ToString());
		if (enemyElement.GroupIDs.Count == 0)
		{
			LoggerHelper.Error("Enemy ID:" + enemyElement.ID + " MapPoint:" + enemyElement.gridId + " 没有设置Group ID");
			return false;
		}
		xmlElement.SetAttribute("group_id", enemyElement.GroupIDs.get_Item(enemyElement.GroupIDs.Count - 1).ToString());
		xmlElement.SetAttribute("show_dead_camera", enemyElement.showDeadCamera.ToString());
		xmlElement.SetAttribute("modification", enemyElement.modification.ToString());
		xmlElement.SetAttribute("element_id", enemyElement.elementId.ToString());
		xmlElement.SetAttribute("forbid_stage_balance", enemyElement.isForbidStageBalance.ToString());
		xmlElement.SetAttribute("is_bonus_monster", enemyElement.isBonusMonster.ToString());
		xmlElement.SetAttribute("is_multi", enemyElement.isMulti.ToString());
		xmlElement.SetAttribute("guardradius", enemyElement.Guardradius.ToString());
		xmlElement.SetAttribute("expand_skill", enemyElement.expandSkill.ToString());
		object arg = enemyElement.deadPerformance;
		string arg2 = enemyElement.ShowBossBloodBar.ToString();
		int mTargetTag = (int)enemyElement.mTargetTag;
		string value = $"{arg},{arg2},{mTargetTag.ToString()}";
		xmlElement.SetAttribute("args", value);
		if (bRandomArea)
		{
			xmlElement.SetAttribute("birth_point", COHCPFNJGJJ);
		}
		else
		{
			xmlElement.SetAttribute("birth_point", enemyElement.gridId.ToString());
		}
		xmlElement.SetAttribute("specify_id", enemyElement.specifyId.ToString());
		FEGENBAFJIK.AppendChild(xmlElement);
		return true;
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", ((int)DACLEAEPDKJ()).ToString());
		PLDPOFHAAMB.SetAttribute("performance_id", performanceId.ToString());
		PLDPOFHAAMB.SetAttribute("use_born_skill", bUseBornSkill.ToString());
		PLDPOFHAAMB.SetAttribute("force_performance", bForcePerformance.ToString());
		PLDPOFHAAMB.SetAttribute("is_watch_spawn", isWatchMonster.ToString());
		XmlElement pLDPOFHAAMB = PLDPOFHAAMB;
		int num = (int)mEnemyBornState;
		pLDPOFHAAMB.SetAttribute("mEnemyBornState", num.ToString());
		PLDPOFHAAMB.SetAttribute("camera_type", cameraType.ToString());
		PLDPOFHAAMB.SetAttribute("random_area", bRandomArea.ToString());
		PLDPOFHAAMB.SetAttribute("use_wave", useWave.ToString());
		PLDPOFHAAMB.SetAttribute("wave_id", waveId.ToString());
		PLDPOFHAAMB.SetAttribute("wave_param", waveParam ?? string.Empty);
		refreshShowPointsStr = "";
		if (refreshShowPoints.Count > 0)
		{
			for (int i = 0; i < refreshShowPoints.Count; i++)
			{
				if (i == 0)
				{
					refreshShowPointsStr = refreshShowPointsStr + "(" + refreshShowPoints.get_Item(i) + ")";
				}
				else
				{
					refreshShowPointsStr = refreshShowPointsStr + ";(" + refreshShowPoints.get_Item(i) + ")";
				}
			}
		}
		PLDPOFHAAMB.SetAttribute("refresh_show_pointsStr", refreshShowPointsStr.ToString());
		mAreaPoints2D = EOOFPGNPJEF("随机范围");
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("SpawnRoles");
		for (int j = 0; j < roleObjs.Length; j++)
		{
			if (!(roleObjs[j] == null))
			{
				if (roleObjs[j].GetComponent<EnemyGroup>() != null)
				{
					BNLLEMNFBGM(roleObjs[j], xmlElement, JLAKIDBEJPC);
				}
				else
				{
					OAJLFFGMKHN(roleObjs[j], xmlElement, 0, JLAKIDBEJPC);
				}
			}
		}
		PLDPOFHAAMB.AppendChild(xmlElement);
		XmlElement xmlElement2 = JLAKIDBEJPC.CreateElement("AreaPoints");
		for (int k = 0; k < mAreaPoints2D.Length; k++)
		{
			XmlElement xmlElement3 = JLAKIDBEJPC.CreateElement("Point");
			xmlElement3.SetAttribute("pos", mAreaPoints2D[k].ToString());
			xmlElement2.AppendChild(xmlElement3);
		}
		Transform transform = base.transform.Find("随机范围");
		xmlElement2.SetAttribute("angle", transform.rotation.eulerAngles.y.ToString());
		PLDPOFHAAMB.AppendChild(xmlElement2);
		NPAGOCJANEN(xmlElement2, PLDPOFHAAMB);
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}
}
