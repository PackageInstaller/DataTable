using System.Collections;
using CSnap.Core;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class LobbyMainActionItemView : AUILoopCell
{
	[SerializeField]
	public UIButton button;

	[SerializeField]
	public Image imgIcon;

	private int _decirationId;

	private int _animId;

	public override void UpdateCell(IList dataList, int index, bool playUpdateAnim)
	{
		if (dataList != null && index >= 0 && index < dataList.Count)
		{
			int key = (int)dataList.get_Item(index);
			DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(key);
			if (decorationConfig != null)
			{
				_decirationId = decorationConfig.Id;
				_animId = decorationConfig.RelevanceId;
				button.onClick.RemoveAllListeners();
				button.onClick.AddListener(OnButtonActionClick);
				UIUtils.SetImageAsync(decorationConfig.Icon, imgIcon);
			}
		}
	}

	private void OnButtonActionClick()
	{
		if (!RoleDetailsGoController.Instance.HasRoleGObj())
		{
			return;
		}
		if (RoleDetailsGoController.Instance.GObjInfo.bPlayGesture)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(166711uL);
			return;
		}
		if (ModelFacade4Lobby.GetModel<ModelRoom>().IsInBattleTeam())
		{
			ModelFacade4All.GetModel<ModelPlayer>().CS_PlayDecoration(_decirationId);
		}
		RoleDetailsGoController.Instance.PlayGesture(_animId);
	}
}
