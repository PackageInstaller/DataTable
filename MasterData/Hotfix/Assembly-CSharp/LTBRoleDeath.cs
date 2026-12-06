using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class LTBRoleDeath : LevelTriggerBase
{
	public bool bImmediateTriggerIfDead;

	public EnemyElement[] SpecificEnemyElement;

	public bool bUseEndLessSpawnFail;

	public bool ExcludeBetray;

	[SerializeField]
	private bool checkWave;

	[SerializeField]
	private int waveId;

	[SerializeField]
	private string waveParam = string.Empty;

	public bool NAIMNOPIAAI
	{
		get
		{
			return checkWave;
		}
		set
		{
			checkWave = value;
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

	private bool BJLMLDLKBAP(EnemyElement DBPADOPIKDO, out int DONIJOKCEHD, out int MHNEDBJJAJC)
	{
		DONIJOKCEHD = 0;
		MHNEDBJJAJC = 0;
		if (DBPADOPIKDO == null)
		{
			return false;
		}
		EnemyGroup componentInParent = DBPADOPIKDO.GetComponentInParent<EnemyGroup>();
		if (componentInParent == null)
		{
			Debug.LogError(gameObject.name + " 的 SpecificEnemyElement 存在未挂在 EnemyGroup 下的对象: " + DBPADOPIKDO.name);
			return false;
		}
		DONIJOKCEHD = componentInParent.GroupID;
		MHNEDBJJAJC = DBPADOPIKDO.ID;
		return true;
	}

	private EnemyElement[] EININCCAGCI(XmlElement EFKHJNOCLPP)
	{
		List<EnemyElement> list = new List<EnemyElement>();
		if (EFKHJNOCLPP == null || !EFKHJNOCLPP.HasAttribute("args"))
		{
			return list.ToArray();
		}
		string attribute = EFKHJNOCLPP.GetAttribute("args");
		if (string.IsNullOrEmpty(attribute))
		{
			return list.ToArray();
		}
		string[] array = attribute.Split('%');
		if (array.Length < 2 || string.IsNullOrEmpty(array[1]))
		{
			return list.ToArray();
		}
		string[] array2 = array[1].Split(';');
		foreach (string text in array2)
		{
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			string[] array3 = text.Split(',');
			if (array3.Length < 2 || !int.TryParse(array3[0], out var result) || !int.TryParse(array3[1], out var result2))
			{
				continue;
			}
			GameObject gameObject = LLDKCAAJPLP.MLCEPHLBOHE(-1L, 0u, result);
			if (gameObject == null)
			{
				continue;
			}
			EnemyGroup component = gameObject.GetComponent<EnemyGroup>();
			if (component == null)
			{
				continue;
			}
			EnemyElement[] componentsInChildren = component.GetComponentsInChildren<EnemyElement>();
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				if (componentsInChildren[j] != null && componentsInChildren[j].ID == result2)
				{
					list.Add(componentsInChildren[j]);
					break;
				}
			}
		}
		return list.ToArray();
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN, bool LIPMLLHIBKH = false)
	{
		JJFCCPGGFEN.SetAttribute("id", IHCHOJFOAAJ.ToString());
		JJFCCPGGFEN.SetAttribute("type", 2.ToString());
		JJFCCPGGFEN.SetAttribute("immediate", bImmediateTriggerIfDead.ToString());
		JJFCCPGGFEN.SetAttribute("end_less_spawn_fail", bUseEndLessSpawnFail.ToString());
		JJFCCPGGFEN.SetAttribute("exclude_betray", ExcludeBetray.ToString());
		JJFCCPGGFEN.SetAttribute("check_wave", checkWave.ToString());
		JJFCCPGGFEN.SetAttribute("wave_id", waveId.ToString());
		JJFCCPGGFEN.SetAttribute("wave_param", waveParam ?? string.Empty);
		HCDKNCAKJGH(JLAKIDBEJPC, JJFCCPGGFEN);
		return base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN, LIPMLLHIBKH);
	}

	private void HCDKNCAKJGH(XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		if (SpecificEnemyElement == null || SpecificEnemyElement.Length == 0)
		{
			return;
		}
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("SpecificEnemyElements");
		bool flag = false;
		for (int i = 0; i < SpecificEnemyElement.Length; i++)
		{
			if (BJLMLDLKBAP(SpecificEnemyElement[i], out var DONIJOKCEHD, out var MHNEDBJJAJC))
			{
				XmlElement xmlElement2 = JLAKIDBEJPC.CreateElement("SpecificEnemyElement");
				xmlElement2.SetAttribute("enemy_group_id", DONIJOKCEHD.ToString());
				xmlElement2.SetAttribute("enemy_stc_id", MHNEDBJJAJC.ToString());
				xmlElement.AppendChild(xmlElement2);
				flag = true;
			}
		}
		if (flag)
		{
			JJFCCPGGFEN.AppendChild(xmlElement);
		}
	}

	public override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN, int IHCHOJFOAAJ = 0)
	{
		JJFCCPGGFEN.SetAttribute("func", (bImmediateTriggerIfDead ? 3 : 2).ToString());
		string text = LLDKCAAJPLP.MGPPPEJGOOK(NABCKELIEKA());
		string text2 = ODIONOPGMKE();
		if (!string.IsNullOrEmpty(text2))
		{
			text += text2;
		}
		int num = (bUseEndLessSpawnFail ? 1 : 0);
		JJFCCPGGFEN.SetAttribute("args", $"{text}|{num}|{ExcludeBetray}|{(checkWave ? 1 : 0)}|{waveId}|{waveParam ?? string.Empty}");
		return true;
	}

	private string ODIONOPGMKE()
	{
		if (SpecificEnemyElement == null || SpecificEnemyElement.Length == 0)
		{
			return string.Empty;
		}
		List<string> list = new List<string>();
		for (int i = 0; i < SpecificEnemyElement.Length; i++)
		{
			if (BJLMLDLKBAP(SpecificEnemyElement[i], out var DONIJOKCEHD, out var MHNEDBJJAJC))
			{
				list.Add((int)(LLDKCAAJPLP.OPALACLJDIA * 1000) + DONIJOKCEHD + "," + MHNEDBJJAJC);
			}
		}
		return "%" + string.Join(";", list.ToArray());
	}

	public override void FAGHHFMMNLH(BKMHGHJGIKD DMLAAAJAFLL)
	{
		base.FAGHHFMMNLH(DMLAAAJAFLL);
		bImmediateTriggerIfDead = DMLAAAJAFLL.DGKOOMLKBJA;
		bUseEndLessSpawnFail = DMLAAAJAFLL.MHHKNMGBCLJ;
		SpecificEnemyElement = EININCCAGCI(DMLAAAJAFLL.COOMKONAJKP);
		if (DMLAAAJAFLL.COOMKONAJKP.HasAttribute("exclude_betray"))
		{
			ExcludeBetray = BKMHGHJGIKD.FHFMMCHILHP(DMLAAAJAFLL.COOMKONAJKP, "exclude_betray");
		}
		if (DMLAAAJAFLL.COOMKONAJKP.HasAttribute("check_wave"))
		{
			checkWave = BKMHGHJGIKD.FHFMMCHILHP(DMLAAAJAFLL.COOMKONAJKP, "check_wave");
		}
		else
		{
			checkWave = false;
		}
		waveId = (DMLAAAJAFLL.COOMKONAJKP.HasAttribute("wave_id") ? BKMHGHJGIKD.MPLIAOHHMHE(DMLAAAJAFLL.COOMKONAJKP, "wave_id") : 0);
		waveParam = (DMLAAAJAFLL.COOMKONAJKP.HasAttribute("wave_param") ? BKMHGHJGIKD.FEGBNMBHLLI(DMLAAAJAFLL.COOMKONAJKP, "wave_param") : string.Empty);
	}
}
