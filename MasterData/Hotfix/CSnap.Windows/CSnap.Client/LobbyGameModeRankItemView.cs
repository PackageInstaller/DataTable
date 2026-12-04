using System.Collections;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class LobbyGameModeRankItemView : AUIItemView
{
	[SerializeField]
	public UIButton button;

	[SerializeField]
	public UITextMeshPro txtGameModeNml;

	[SerializeField]
	public UITextMeshPro txtGameModeSel;

	[SerializeField]
	public GameModeDownloadItemView downloadItemView;

	[SerializeField]
	public Image imgRankIcon;

	[SerializeField]
	public GameObject goSettle;

	[SerializeField]
	public GameObject goLock;

	[SerializeField]
	public UITextMeshPro txtTitle;

	[SerializeField]
	public GameObject goNormal;

	[SerializeField]
	public UITextMeshPro txtDesc;

	[SerializeField]
	public UITextMeshPro txtTitleSel;

	[SerializeField]
	public UITextMeshPro txtModeSel;

	[SerializeField]
	public GameObject goOpen;

	[SerializeField]
	public GameObject goCurSelect;

	[SerializeField]
	public GameObject goSelfFrm;

	private int _lobbyGameModeId;

	public bool IsSelect { get; set; }

	public void OnSelected(bool isSelect)
	{
		IsSelect = isSelect;
		button.interactable = !isSelect;
		RefreshSelect();
	}

	public void OnUpdateCell(IList dataList, int index)
	{
		if (index < 0 || index >= dataList.Count || !(dataList.get_Item(index) is GameModeLobby gameModeLobby))
		{
			return;
		}
		Tables tables = PbConfigManager.GetTables();
		ModelBattleSeason model = ModelFacade4All.GetModel<ModelBattleSeason>();
		bool flag = MonoSingleton<FunctionController>.Instance.CheckFunctionOpen(2700);
		goOpen.SetActive(flag);
		txtDesc.gameObject.SetActive(!flag);
		UIUtils.SetActive(downloadItemView.gameObject, flag);
		if (flag)
		{
			txtDesc.gameObject.SetActive(value: false);
		}
		else
		{
			FunctionOpen functionData = ModelFacade4Lobby.GetModel<ModelFunction>().GetFunctionData(2700);
			if (functionData != null && functionData.Condition != null && functionData.Condition.Length != 0 && functionData.Condition[0].Length > 1)
			{
				txtDesc.gameObject.SetActive(value: true);
				txtDesc.SetText(7327uL, IntToStringCache.ToStringCached(functionData.Condition[0][1]));
			}
		}
		goSettle.SetActive(!model.IsLadderOpen());
		TierRes tierRes = model.GetCurDanTb()?.GetTbTierRes();
		if (tierRes != null)
		{
			UIUtils.SetImageAsync(tierRes.TierIcon, imgRankIcon);
		}
		LadderTime ladderTime = tables.TbLadderTime.Get(model.CurSeasonId);
		if (ladderTime != null)
		{
			txtTitle.SetTBText(ladderTime.SeasonName);
			txtTitleSel.SetText($"S{ladderTime.YearID}");
			txtModeSel.SetTBText(ladderTime?.SeasonName);
		}
		_lobbyGameModeId = gameModeLobby.Id;
		txtGameModeNml.SetTBText(gameModeLobby.GameModeName);
		txtGameModeSel.SetTBText(gameModeLobby.GameModeName);
		button.interactable = !IsSelect;
		goLock.SetActive(!gameModeLobby.IsOpen);
		RefreshSelect();
		if (flag)
		{
			downloadItemView.Refresh(gameModeLobby.Id);
		}
	}

	private void RefreshSelect()
	{
		ModelConfig model = ModelFacade4All.GetModel<ModelConfig>();
		goCurSelect.SetActive(model.selectGameMode == _lobbyGameModeId);
		goSelfFrm.SetActive(IsSelect);
	}
}
