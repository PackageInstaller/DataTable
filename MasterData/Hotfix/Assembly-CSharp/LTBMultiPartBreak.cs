using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class LTBMultiPartBreak : LevelTriggerBase
{
	public bool bTriggerIfPartsBreak;

	public bool bTriggerIfAppointPartsBreak;

	public EnemyGroup TargetEnemyGroup;

	public int TargetPartsNum;

	public int[] TargetPartIds = new int[0];

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN, bool LIPMLLHIBKH = false)
	{
		JJFCCPGGFEN.SetAttribute("id", IHCHOJFOAAJ.ToString());
		JJFCCPGGFEN.SetAttribute("type", 25.ToString());
		JJFCCPGGFEN.SetAttribute("triggerIfPartsBreak", bTriggerIfPartsBreak.ToString());
		JJFCCPGGFEN.SetAttribute("triggerIfAppointPartsBreak", bTriggerIfAppointPartsBreak.ToString());
		if (TargetEnemyGroup != null)
		{
			JJFCCPGGFEN.SetAttribute("enemyGroupId", ((int)(LLDKCAAJPLP.OPALACLJDIA * 1000) + TargetEnemyGroup.GroupID).ToString());
			if (TargetPartIds != null)
			{
				string text = "";
				if (TargetPartIds != null)
				{
					for (int i = 0; i < TargetPartIds.Length; i++)
					{
						text = ((i != TargetPartIds.Length - 1) ? (text + TargetPartIds[i] + ",") : (text + TargetPartIds[i]));
					}
				}
				JJFCCPGGFEN.SetAttribute("TargetPartIds", text);
			}
		}
		else
		{
			Debug.LogError("部件摧毁触发器 : 未选择目标单位");
		}
		return base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
	}

	public override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN, int IHCHOJFOAAJ = 0)
	{
		JJFCCPGGFEN.SetAttribute("func", 25.ToString());
		int num = 0;
		num = (bTriggerIfAppointPartsBreak ? 2 : (bTriggerIfPartsBreak ? 1 : 0));
		int num2 = (int)(LLDKCAAJPLP.OPALACLJDIA * 1000) + TargetEnemyGroup.GroupID;
		string text = "";
		if (bTriggerIfAppointPartsBreak)
		{
			if (TargetPartIds != null)
			{
				for (int i = 0; i < TargetPartIds.Length; i++)
				{
					text = ((i != TargetPartIds.Length - 1) ? (text + TargetPartIds[i] + ",") : (text + TargetPartIds[i]));
				}
			}
			else
			{
				Debug.LogError("部件摧毁触发器 : 勾选指定部件摧毁 未填写指定部件ID");
			}
		}
		JJFCCPGGFEN.SetAttribute("args", num + ";" + num2 + ";" + text);
		return true;
	}

	public override void FAGHHFMMNLH(BKMHGHJGIKD DMLAAAJAFLL)
	{
		base.FAGHHFMMNLH(DMLAAAJAFLL);
		bTriggerIfPartsBreak = DMLAAAJAFLL.BHNDFMLOIHA;
		bTriggerIfAppointPartsBreak = DMLAAAJAFLL.HFHOAFOHNON;
		TargetEnemyGroup = DDIAMJHJDOF((int)DMLAAAJAFLL.GKLDHOEFOLA);
		if (DMLAAAJAFLL.MPOPOAEDDDI != null && DMLAAAJAFLL.MPOPOAEDDDI.Length > 0)
		{
			string[] array = DMLAAAJAFLL.MPOPOAEDDDI.Split(',');
			List<int> list = new List<int>(array.Length);
			string[] array2 = array;
			foreach (string s in array2)
			{
				list.Add(int.Parse(s));
			}
			TargetPartsNum = list.Count;
		}
	}

	private EnemyGroup DDIAMJHJDOF(int BGCLLGAPFCA)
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
}
