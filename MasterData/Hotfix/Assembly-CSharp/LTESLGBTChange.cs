using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class LTESLGBTChange : LevelTriggerEventBase, INOIBBANPPM
{
	public EAAMAJPGBPM BTChangeState;

	public List<int> MonsterGroupObjs = new List<int>();

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 49.ToString());
		XmlElement pLDPOFHAAMB = PLDPOFHAAMB;
		int bTChangeState = (int)BTChangeState;
		pLDPOFHAAMB.SetAttribute("bt_change_state", bTChangeState.ToString());
		string text = string.Empty;
		if (MonsterGroupObjs.Count > 0)
		{
			for (int i = 0; i < MonsterGroupObjs.Count; i++)
			{
				text = ((i != 0) ? (text + "," + MonsterGroupObjs.get_Item(i)) : (text + MonsterGroupObjs.get_Item(i)));
			}
			PLDPOFHAAMB.SetAttribute("monster_group_ids", text);
		}
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	public void ALPGPMGMIMO(uint OGCDMPENHOI)
	{
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 41.ToString());
		string text = string.Empty;
		if (MonsterGroupObjs.Count > 0)
		{
			for (int i = 0; i < MonsterGroupObjs.Count; i++)
			{
				int num = (int)(LLDKCAAJPLP.OPALACLJDIA * 1000) + MonsterGroupObjs.get_Item(i);
				text = ((i != 0) ? (text + "," + num) : (text + num));
			}
			text = text + "|" + (int)BTChangeState;
			JJFCCPGGFEN.SetAttribute("args", text);
			return true;
		}
		Debug.LogError("事件 - " + gameObject.name + " 怪物组不能为空或者0!");
		return false;
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		numOfShowPoint = 0;
		if (JJFCCPGGFEN.HasAttribute("bt_change_state"))
		{
			BTChangeState = (EAAMAJPGBPM)BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "bt_change_state");
		}
		if (JJFCCPGGFEN.HasAttribute("monster_group_ids"))
		{
			string[] array = BKMHGHJGIKD.FEGBNMBHLLI(JJFCCPGGFEN, "monster_group_ids").Split(FOLNGIKNDAM.DLOCGCPIOLD);
			MonsterGroupObjs.Clear();
			for (int i = 0; i < array.Length; i++)
			{
				int item = array[i].BGEHJPHGIKO();
				numOfShowPoint++;
				MonsterGroupObjs.Add(item);
			}
		}
		PNHMAIMCHNL(JJFCCPGGFEN);
	}
}
