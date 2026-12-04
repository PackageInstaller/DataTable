using System.Collections;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LobbyGameModeSelectItemView : AUISelectLoopCell
{
	[SerializeField]
	public UIButton button;

	[SerializeField]
	public LobbyGameModeItemView comItemView;

	[SerializeField]
	public LobbyGameModeRankItemView rankItemView;

	public override void OnSelected(bool isSelect)
	{
		button.interactable = !isSelect;
		if (comItemView != null)
		{
			comItemView.OnSelected(isSelect);
		}
		if (rankItemView != null)
		{
			rankItemView.OnSelected(isSelect);
		}
		if (audio != null)
		{
			audio.SetButtonDisable(isSelect);
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		if (index < 0 || index >= dataList.Count)
		{
			return;
		}
		button.interactable = !IsSelect;
		if (audio != null)
		{
			audio.SetButtonDisable(IsSelect);
		}
		if (!(dataList.get_Item(index) is GameModeLobby gameModeLobby))
		{
			return;
		}
		if (gameModeLobby.ModeLabel.Contains(3))
		{
			if (comItemView != null)
			{
				comItemView.gameObject.SetActive(value: false);
			}
			if (rankItemView != null)
			{
				rankItemView.gameObject.SetActive(value: true);
				rankItemView.IsSelect = IsSelect;
				rankItemView.OnUpdateCell(dataList, index);
			}
		}
		else
		{
			if (comItemView != null)
			{
				comItemView.gameObject.SetActive(value: true);
				comItemView.IsSelect = IsSelect;
				comItemView.OnUpdateCell(dataList, index);
			}
			if (rankItemView != null)
			{
				rankItemView.gameObject.SetActive(value: false);
			}
		}
	}
}
