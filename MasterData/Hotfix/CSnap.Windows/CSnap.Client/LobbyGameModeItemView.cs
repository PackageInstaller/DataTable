using System;
using System.Collections;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LobbyGameModeItemView : AUIItemView
{
	[SerializeField]
	public UIButton button;

	[SerializeField]
	public UITextMeshPro txtGameModeNml;

	[SerializeField]
	public GameModeDownloadItemView downloadItemView;

	[SerializeField]
	public GameObject goLock;

	[SerializeField]
	public GameObject goCurSelect;

	[SerializeField]
	public GameObject goSelfFrm;

	[SerializeField]
	public GameObject goCountdown;

	[SerializeField]
	public UITextMeshPro txtCountdown;

	[SerializeField]
	public UITextMeshPro txtDesc;

	private int _lobbyGameModeId;

	private bool _isPVE;

	public bool IsSelect { get; set; }

	public void OnSelected(bool isSelect)
	{
		IsSelect = isSelect;
		button.interactable = !isSelect;
		RefreshSelect();
	}

	public void OnUpdateCell(IList dataList, int index)
	{
		if (index < 0 || index >= dataList.Count)
		{
			return;
		}
		_isPVE = false;
		if (dataList.get_Item(index) is GameModeLobby gameModeLobby)
		{
			_lobbyGameModeId = gameModeLobby.Id;
			_isPVE = gameModeLobby.CombatType == 1;
			txtGameModeNml.SetText((ulong)((!gameModeLobby.GameModeName.HasValue) ? 0 : gameModeLobby.GameModeName.Value));
			button.interactable = !IsSelect;
			goLock.SetActive(!gameModeLobby.IsOpen);
			RefreshSelect();
			downloadItemView.Refresh(gameModeLobby.Id);
			if (gameModeLobby.TimeLimit != null && gameModeLobby.TimeLimit.Count > 1)
			{
				goCountdown.SetActive(value: true);
				long num = Util.TBConvertToUnixTimestampMs(gameModeLobby.TimeLimit.get_Item(1), isLocalTime: true);
				long serverTimeStampMs = Util.GetServerTimeStampMs();
				if (serverTimeStampMs > num)
				{
					txtCountdown.SetText(12019uL);
				}
				else
				{
					TimeSpan timeSpan = new TimeSpan((num - serverTimeStampMs) * 10000);
					if (timeSpan.Days > 0)
					{
						txtCountdown.SetText(5324uL, IntToStringCache.ToStringCached(timeSpan.Days), IntToStringCache.ToStringCached(timeSpan.Hours));
					}
					else
					{
						string arg = string.Format(LocalizationManager.Instance.GetLanguage(8188uL), IntToStringCache.ToStringCached(timeSpan.Hours));
						string arg2 = string.Format(LocalizationManager.Instance.GetLanguage(8189uL), IntToStringCache.ToStringCached(timeSpan.Minutes));
						txtCountdown.SetText($"{arg}{arg2}");
					}
				}
			}
			else
			{
				goCountdown.SetActive(value: false);
			}
		}
		RefreshDesc();
	}

	private void RefreshDesc()
	{
		int num = (_isPVE ? 1301 : 0);
		bool flag = _isPVE && MonoSingleton<FunctionController>.Instance.CheckFunctionOpen(num);
		UIUtils.SetActive(txtDesc.gameObject, !flag);
		if (!flag)
		{
			FunctionOpen functionData = ModelFacade4Lobby.GetModel<ModelFunction>().GetFunctionData(num);
			if (functionData != null && functionData.Condition != null && functionData.Condition.Length != 0 && functionData.Condition[0].Length > 1)
			{
				txtDesc.SetText(7327uL, IntToStringCache.ToStringCached(functionData.Condition[0][1]));
			}
			else
			{
				txtDesc.SetText("");
			}
		}
	}

	private void RefreshSelect()
	{
		ModelConfig model = ModelFacade4All.GetModel<ModelConfig>();
		goCurSelect.SetActive(model.selectGameMode == _lobbyGameModeId);
		goSelfFrm.SetActive(IsSelect);
	}
}
