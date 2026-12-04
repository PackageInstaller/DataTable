using System.Collections.Generic;
using CSnap.UIFramework;
using Model;
using ProtoCsmsg;

namespace CSnap.Client;

public class ServerLaunchInviteAchievePanelController : APanelController
{
	private MonoServerLaunchInviteAchievePanelController monoData;

	private ModelInvite _modelInvite;

	protected override void OnOpen()
	{
		if (_modelInvite == null)
		{
			_modelInvite = ModelFacade4Lobby.GetModel<ModelInvite>();
		}
		RefreshUI();
	}

	protected override void OnClose()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void RefreshUI()
	{
		List<BinderInfo> binderInfos = _modelInvite.GetBinderInfos();
		if (binderInfos == null || binderInfos.Count == 0)
		{
			monoData.scrollInviteAchieve.gameObject.SetActive(value: false);
			monoData.goNone.SetActive(value: true);
		}
		else
		{
			monoData.scrollInviteAchieve.gameObject.SetActive(value: true);
			monoData.goNone.SetActive(value: false);
			monoData.scrollInviteAchieve.UpdateScrollView(binderInfos);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoServerLaunchInviteAchievePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
