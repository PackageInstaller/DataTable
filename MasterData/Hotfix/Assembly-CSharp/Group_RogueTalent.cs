using System.Collections.Generic;
using GameLogic.Helper;
using UnityEngine;

public class Group_RogueTalent : MonoBehaviour
{
	public Buttom_RogueTalent[] buttom_RogueTalents;

	public void Refresh(List<int> talentIds, int selectedId)
	{
		for (int i = 0; i < talentIds.Count; i++)
		{
			if (buttom_RogueTalents.Length > i && buttom_RogueTalents[i] != null)
			{
				buttom_RogueTalents[i].Refresh(talentIds.get_Item(i), selectedId);
			}
		}
	}

	public void ShowLine(bool show)
	{
		for (int i = 1; i < buttom_RogueTalents.Length; i++)
		{
			GLMisc.SetActive(buttom_RogueTalents[i].transform, "line_ctrl", show);
		}
	}
}
