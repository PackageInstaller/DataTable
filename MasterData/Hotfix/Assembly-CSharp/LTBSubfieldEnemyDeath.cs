using System.Xml;
using UnityEngine;

public class LTBSubfieldEnemyDeath : LevelTriggerBase
{
	public uint Count;

	public override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN, int IHCHOJFOAAJ = 0)
	{
		JJFCCPGGFEN.SetAttribute("func", 33.ToString());
		return true;
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN, bool LIPMLLHIBKH = false)
	{
		JJFCCPGGFEN.SetAttribute("id", IHCHOJFOAAJ.ToString());
		JJFCCPGGFEN.SetAttribute("type", 33.ToString());
		JJFCCPGGFEN.SetAttribute("count", Count.ToString());
		string text = "";
		text = text + Count + "|";
		GameObject[] array = roleObjs;
		for (int i = 0; i < array.Length; i++)
		{
			EnemyGroup component = array[i].GetComponent<EnemyGroup>();
			if (component != null)
			{
				text = text + ((int)(LLDKCAAJPLP.OPALACLJDIA * 1000) + component.GroupID) + "-";
			}
		}
		text = text.TrimEnd('-');
		JJFCCPGGFEN.SetAttribute("args", text);
		return base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
	}

	public override void FAGHHFMMNLH(BKMHGHJGIKD DMLAAAJAFLL)
	{
		base.FAGHHFMMNLH(DMLAAAJAFLL);
		Count = uint.Parse(DMLAAAJAFLL.COOMKONAJKP.GetAttribute("count"));
	}
}
