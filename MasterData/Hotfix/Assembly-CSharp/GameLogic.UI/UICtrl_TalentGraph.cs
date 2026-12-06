using System.Collections.Generic;
using Framework.Helper;
using Framework.Resource;
using GameLogic.GameModules.PlayerModule;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_TalentGraph : MonoBehaviour
{
	private static readonly string PREFAB_PATH = "Prefab/UI/UIPage_TalentTree";

	public UIPanel panel;

	public Transform uiTrans_addTo;

	private UIPage_TalentTree _uiPage_talentTree;

	public void LoadTalentTrees(int graphId, int sign)
	{
		GameObject gameObject = Singleton<AssetsManager>.Get().Load<GameObject>(PREFAB_PATH + graphId);
		if (!(gameObject == null))
		{
			Vector3 one = Vector3.one;
			Vector3 localPosition = gameObject.transform.localPosition;
			Quaternion localRotation = gameObject.transform.localRotation;
			GameObject gameObject2 = Object.Instantiate(gameObject, uiTrans_addTo);
			if (gameObject2 != null)
			{
				gameObject2.transform.localScale = one;
				gameObject2.transform.localRotation = localRotation;
				gameObject2.transform.localPosition = localPosition;
				Misc.SetLayer(gameObject2.gameObject, uiTrans_addTo.gameObject.layer);
			}
			_uiPage_talentTree = gameObject2.GetComponent<UIPage_TalentTree>();
			if (_uiPage_talentTree != null)
			{
				_uiPage_talentTree.RefreshSign(sign);
			}
		}
	}

	public void RefreshTreeData(Dictionary<int, List<TalentNode>> treeData1, Dictionary<int, List<TalentNode>> treeData2, Dictionary<int, List<TalentNode>> treeData3)
	{
		if (_uiPage_talentTree != null)
		{
			_uiPage_talentTree.RefreshData(panel, treeData1, treeData2, treeData3);
		}
	}

	public void ActiveNode()
	{
		if (_uiPage_talentTree != null)
		{
			_uiPage_talentTree.RefreshNodeState();
		}
	}

	public void RefreshSelect(TalentNode ori, TalentNode aft)
	{
		if (_uiPage_talentTree != null)
		{
			_uiPage_talentTree.RefreshSelect(ori, aft);
		}
	}

	public void DeactiveAllNode()
	{
		if (_uiPage_talentTree != null)
		{
			_uiPage_talentTree.RefreshNodeState();
		}
	}
}
