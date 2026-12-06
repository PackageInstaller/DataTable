using System.Collections.Generic;
using UnityEngine;

public class ReShaDecisionPanelCtrl : HotBehaviour
{
	public Transform LoadHeadImgAnthor;

	public GameObject DescPanel;

	public GameObject HideClickArea;

	private int _nowSelectDecisionId = -1;

	private IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> _decisionConfig;

	private ReshaBuffItemCtrl _nativebuffItemCtrl;

	private ReshaBuffItemCtrl _debuffItemCtrl;

	public static ReShaDecisionPanelCtrl Show()
	{
		ReShaDecisionPanelCtrl hotComponent = LogicUtils.AddGameObjectChild(BattleUI.inst.transform, "ScenePrefabs/Battle/BattleUI/ReShaDecisionPanel", -1, string.Empty).GetHotComponent<ReShaDecisionPanelCtrl>();
		Common.InitFullRect(hotComponent.transform);
		hotComponent.transform.SetAsLastSibling();
		return hotComponent;
	}

	public void Init()
	{
		int activityIdByTypeChapter = LogicCache.GetActivityIdByTypeChapter((int)MapCtrl.inst.mapData.type, int.Parse(MapCtrl.inst.mapData.chapterId));
		_decisionConfig = LogicCache.GetDecisionByActivity(activityIdByTypeChapter);
		List<int> list = new List<int>();
		if (LocalPlayer.inst.model.ReshaDecisionList.ContainsKey(activityIdByTypeChapter))
		{
			foreach (int item in LocalPlayer.inst.model.ReshaDecisionList.get_Item(activityIdByTypeChapter))
			{
				list.Add(item);
			}
		}
		list.Sort();
		foreach (int decisionId in list)
		{
			string headPath = _decisionConfig.get_Item(decisionId).get_Item("head_path");
			ReShaHeadItemCtrl reShaHeadItemCtrl = ReShaHeadItemCtrl.Show(LoadHeadImgAnthor);
			reShaHeadItemCtrl.Init(headPath, () =>
			{
				LoadDescPanel(decisionId);
			});
		}
		if (_nativebuffItemCtrl == null)
		{
			_nativebuffItemCtrl = ReshaBuffItemCtrl.ShowBattleUI(DescPanel.transform);
		}
		if (_debuffItemCtrl == null)
		{
			_debuffItemCtrl = ReshaBuffItemCtrl.ShowBattleUI(DescPanel.transform);
		}
		DescPanel.SetActive(value: false);
	}

	private void LoadDescPanel(int decisionId)
	{
		if (_nowSelectDecisionId == decisionId)
		{
			OnClickHideDescPanel();
			return;
		}
		DescPanel.SetActive(value: true);
		HideClickArea.SetActive(value: true);
		_nowSelectDecisionId = decisionId;
		string descStr = _decisionConfig.get_Item(decisionId).get_Item("buff_str");
		float num = LoadBuffItem(descStr, isNative: true);
		string descStr2 = _decisionConfig.get_Item(decisionId).get_Item("debuff_str");
		float num2 = LoadBuffItem(descStr2, isNative: false);
		RectTransform component = DescPanel.GetComponent<RectTransform>();
		float y = 104f + num + num2;
		component.sizeDelta = new Vector2(component.sizeDelta.x, y);
	}

	private float LoadBuffItem(string descStr, bool isNative)
	{
		if (string.IsNullOrEmpty(descStr))
		{
			if (isNative)
			{
				_nativebuffItemCtrl.gameObject.SetActive(value: false);
			}
			else
			{
				_debuffItemCtrl.gameObject.SetActive(value: false);
			}
			return 0f;
		}
		if (isNative)
		{
			_nativebuffItemCtrl.gameObject.SetActive(value: true);
			return _nativebuffItemCtrl.Init(descStr, isNative);
		}
		_debuffItemCtrl.gameObject.SetActive(value: true);
		return _debuffItemCtrl.Init(descStr, isNative);
	}

	public void OnClickHideDescPanel()
	{
		DescPanel.SetActive(value: false);
		HideClickArea.SetActive(value: false);
		_nowSelectDecisionId = -1;
	}
}
