using System;
using System.Collections;
using CSnap.Gameplay;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class TemplatePerformanceLoopCell : UISelectLoopCell
{
	public uint userId;

	[SerializeField]
	public ulong battleGuid;

	[SerializeField]
	public UITextMeshPro txtResult;

	[SerializeField]
	public GameObject goMVP;

	[SerializeField]
	public Image imgMVPBg;

	[SerializeField]
	public UITextMeshPro txtMVP;

	[SerializeField]
	public UITextMeshPro txtMapName;

	[SerializeField]
	public UITextMeshPro txtDate;

	[SerializeField]
	public UITextMeshPro txtDuration;

	[SerializeField]
	public Image imgRoleIcon;

	[SerializeField]
	public UITextMeshPro txtKillNum;

	[SerializeField]
	public UITextMeshPro txtDeathNum;

	[SerializeField]
	public UITextMeshPro txtAssistNum;

	[SerializeField]
	public UITextMeshPro txtGoldNum;

	[SerializeField]
	public UITextMeshPro txtScore;

	[SerializeField]
	public PerformanceRankItemView rankItemView;

	[SerializeField]
	public UIButton btnDetail;

	private FSettlementBaseShow _performanceData;

	protected override void OnOpen()
	{
		btnDetail.onClick.AddListener(OnButtonDetailClick);
	}

	protected override void OnClose()
	{
		btnDetail.onClick.RemoveListener(OnButtonDetailClick);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		if (index < 0 || index >= dataList.Count)
		{
			return;
		}
		_performanceData = (FSettlementBaseShow)dataList.get_Item(index);
		FSettlementBaseShow performanceData = _performanceData;
		Tables tables = PbConfigManager.GetTables();
		GameModeLobby gameModeLobby = tables.TbGameModeLobby.Get(_performanceData.gameModeLobbyId);
		bool flag = gameModeLobby != null && gameModeLobby.CombatType == 1;
		battleGuid = performanceData.settlementGuid;
		switch (performanceData.result)
		{
		case 0:
			txtResult.SetText((ulong)(flag ? 268 : 635));
			UIUtils.SetTextColor(txtResult, "00ffd9");
			UIUtils.SetImageColor(imgMVPBg, "fff97f");
			txtMVP.SetText("MVP");
			break;
		case 1:
			txtResult.SetText((ulong)(flag ? 636 : 269));
			UIUtils.SetTextColor(txtResult, "f85023");
			UIUtils.SetImageColor(imgMVPBg, "ffffff");
			txtMVP.SetText("SVP");
			break;
		case 2:
			txtResult.SetText(148uL);
			UIUtils.SetTextColor(txtResult, "808080");
			UIUtils.SetImageColor(imgMVPBg, "fff97f");
			txtMVP.SetText("MVP");
			break;
		}
		SceneGameModeConfig sceneGameModeConfig = tables.TbGameModesConfig.Get(performanceData.mapId);
		if (sceneGameModeConfig != null && sceneGameModeConfig.SceneName.HasValue)
		{
			string language = LocalizationManager.Instance.GetLanguage((ulong)gameModeLobby.GameModeName.Value);
			string language2 = LocalizationManager.Instance.GetLanguage((ulong)sceneGameModeConfig.SceneName.Value);
			string text = $"{language}-{language2}";
			txtMapName.SetText(text);
		}
		goMVP.SetActive(performanceData.mvp);
		DateTime dateTime = Util.TimeStamp2DateTimeLocal(performanceData.settleTime);
		txtDate.SetText(dateTime.ToString("g"));
		foreach (int item in performanceData.troop)
		{
			RoleBaseConfig roleBaseConfig = tables.TbRoleBase.Get(item);
			RoleAvatarConfig roleAvatarConfig = tables.TbRoleAvatar.Get((roleBaseConfig?.AvatarId).Value);
			if (roleAvatarConfig != null)
			{
				UIUtils.SetImageAsync(roleAvatarConfig.SIcon, imgRoleIcon);
			}
		}
		performanceData.data.TryGetValue(0, out var value);
		txtKillNum.SetText(LongToStringCache.ToStringCached(value));
		performanceData.data.TryGetValue(1, out var value2);
		txtDeathNum.SetText(LongToStringCache.ToStringCached(value2));
		performanceData.data.TryGetValue(2, out var value3);
		txtAssistNum.SetText(LongToStringCache.ToStringCached(value3));
		performanceData.data.TryGetValue(3, out var value4);
		performanceData.data.TryGetValue(4, out var value5);
		performanceData.data.TryGetValue(8, out var _);
		if (gameModeLobby == null)
		{
			return;
		}
		switch (gameModeLobby.CombatType)
		{
		case 1:
		{
			txtGoldNum.gameObject.SetActive(value: false);
			TowerRewardRes towerRewardRes = PbConfigManager.GetTables().TbTowerRewardRes.Get((int)value5);
			if (towerRewardRes != null)
			{
				txtScore.SetText((ulong)towerRewardRes.GName);
			}
			else
			{
				txtScore.SetText("");
			}
			break;
		}
		case 2:
		{
			txtGoldNum.gameObject.SetActive(value: true);
			txtGoldNum.SetText(LongToStringCache.ToStringCached(value4));
			float num = (float)value5 / 1000f;
			if (num == MathF.Floor(num))
			{
				txtScore.SetText(num.ToString("0"));
			}
			else
			{
				txtScore.SetText(num.ToString("0.0"));
			}
			break;
		}
		}
		if (gameModeLobby.ModeLabel.Contains(3))
		{
			rankItemView.gameObject.SetActive(value: true);
			rankItemView.Refresh(performanceData.data);
		}
		else
		{
			rankItemView.gameObject.SetActive(value: false);
		}
	}

	private void OnButtonDetailClick()
	{
		ModelPerformanceHistory model = ModelFacade4Lobby.GetModel<ModelPerformanceHistory>();
		ModelPlayer model2 = ModelFacade4All.GetModel<ModelPlayer>();
		if (model != null)
		{
			if (userId == 0)
			{
				userId = model2.UserData.userId;
			}
			model.CS_QuerySettlementDetail(userId, _performanceData.settlementGuid);
		}
	}
}
