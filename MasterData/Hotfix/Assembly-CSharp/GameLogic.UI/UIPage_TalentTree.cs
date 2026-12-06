using System.Collections.Generic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIPage_TalentTree : MonoBehaviour
{
	private static readonly string TALENT_PATH = "Talent";

	private static readonly string TALENT_SIGN = "TalentSign";

	public UITexture uiTexture_sign;

	public UI2DSprite uiSprite_center;

	public UIComponent_talent[] tree1 = new UIComponent_talent[3];

	public UIComponent_talent[] tree2 = new UIComponent_talent[3];

	public UIComponent_talent[] tree3 = new UIComponent_talent[3];

	public void RefreshSign(int sign)
	{
		uiTexture_sign.mainTexture = GLMisc.LoadUITexture(TALENT_SIGN + sign, TALENT_PATH);
	}

	public void RefreshData(UIPanel panel, Dictionary<int, List<TalentNode>> treeData1, Dictionary<int, List<TalentNode>> treeData2, Dictionary<int, List<TalentNode>> treeData3)
	{
		if (treeData1 != null)
		{
			for (int i = 0; i < tree1.Length; i++)
			{
				int key = i + 1;
				GLMisc.SetActive(tree1[i].gameObject, in_enable: false);
				if (treeData1.ContainsKey(key))
				{
					tree1[i].RefreshData(treeData1.get_Item(key), this, 1, panel);
					UIComponent_talent treeTalent = tree1[i];
					GameTimer.CreateOnce("UIPage_TalentTree_tree1_" + i, (float)i * 0.15f, null, () =>
					{
						treeTalent?.PlayOpenAnim();
						GLMisc.SetActive(treeTalent?.gameObject, in_enable: true);
					});
				}
			}
		}
		if (treeData2 != null)
		{
			for (int num = 0; num < tree2.Length; num++)
			{
				int key2 = num + 1;
				GLMisc.SetActive(tree2[num].gameObject, in_enable: false);
				if (num < treeData2.Count)
				{
					tree2[num].RefreshData(treeData2.get_Item(key2), this, 2, panel);
					UIComponent_talent treeTalent2 = tree2[num];
					GameTimer.CreateOnce("UIPage_TalentTree_tree2_" + num, (float)num * 0.15f, null, () =>
					{
						treeTalent2?.PlayOpenAnim();
						GLMisc.SetActive(treeTalent2?.gameObject, in_enable: true);
					});
				}
			}
		}
		if (treeData3 != null)
		{
			for (int num2 = 0; num2 < tree3.Length; num2++)
			{
				int key3 = num2 + 1;
				GLMisc.SetActive(tree3[num2].gameObject, in_enable: false);
				if (num2 < treeData3.Count)
				{
					tree3[num2].RefreshData(treeData3.get_Item(key3), this, 3, panel);
					UIComponent_talent treeTalent3 = tree3[num2];
					GameTimer.CreateOnce("UIPage_TalentTree_tree3_" + num2, (float)num2 * 0.15f, null, () =>
					{
						treeTalent3?.PlayOpenAnim();
						GLMisc.SetActive(treeTalent3?.gameObject, in_enable: true);
					});
				}
			}
		}
		RefreshNodeState();
	}

	public void RefreshNodeState()
	{
		bool flag = false;
		for (int i = 0; i < tree1.Length; i++)
		{
			tree1[i].RefreshStage();
			flag |= tree1[i].RefreshState();
		}
		for (int j = 0; j < tree1.Length; j++)
		{
			tree2[j].RefreshStage();
			flag |= tree2[j].RefreshState();
		}
		for (int k = 0; k < tree1.Length; k++)
		{
			tree3[k].RefreshStage();
			flag |= tree3[k].RefreshState();
		}
	}

	public void RefreshSelect(TalentNode ori, TalentNode aft)
	{
		UIComponent_talent talentNode = GetTalentNode(ori);
		if (talentNode != null)
		{
			talentNode.RefreshSelect(enabled: false);
		}
		UIComponent_talent talentNode2 = GetTalentNode(aft);
		if (talentNode2 != null)
		{
			talentNode2.RefreshSelect(enabled: true);
		}
	}

	public UIComponent_talent GetTalentNode(TalentNode nodeData)
	{
		if (nodeData == null)
		{
			return null;
		}
		UIComponent_talent result = null;
		UIComponent_talent[] array = null;
		switch (nodeData.Data.group)
		{
		case 0:
			array = tree1;
			break;
		case 1:
			array = tree2;
			break;
		case 2:
			array = tree3;
			break;
		}
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].Contains(nodeData))
				{
					result = array[i];
				}
			}
		}
		return result;
	}
}
