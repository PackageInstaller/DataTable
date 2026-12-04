using System.Collections;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LobbyMapModeTabItemView : AUISelectLoopCell
{
	[SerializeField]
	public UIButton button;

	[SerializeField]
	public GameObject goNormal;

	[SerializeField]
	public GameObject goSelect;

	[SerializeField]
	public UITextMeshPro txtNormal;

	[SerializeField]
	public UITextMeshPro txtSelect;

	[SerializeField]
	public GameObject goReddot;

	public override void OnSelected(bool isSelect)
	{
		button.interactable = !isSelect;
		RefreshSelect();
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		if (index >= 0 && index < dataList.Count)
		{
			button.interactable = !IsSelect;
			if (dataList.get_Item(index) is GameModeRules gameModeRules)
			{
				txtNormal.SetTBText(gameModeRules.ModeLabel);
				txtSelect.SetTBText(gameModeRules.ModeLabel);
			}
			RefreshSelect();
		}
	}

	private void RefreshSelect()
	{
		goNormal.SetActive(!IsSelect);
		goSelect.SetActive(IsSelect);
	}
}
