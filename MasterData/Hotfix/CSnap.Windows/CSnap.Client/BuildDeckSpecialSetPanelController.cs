using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;

namespace CSnap.Client;

public class BuildDeckSpecialSetPanelController : APanelController
{
	private MonoBuildDeckSpecialSetPanelController monoData;

	private int newBuildDeckId;

	private uint roleEntityId;

	private uint dropEntityId;

	protected override void OnOpen()
	{
		BuildDeckSpecialSetParam buildDeckSpecialSetParam = (BuildDeckSpecialSetParam)Data;
		newBuildDeckId = buildDeckSpecialSetParam.BDId;
		roleEntityId = buildDeckSpecialSetParam.RoleEntityId;
		dropEntityId = buildDeckSpecialSetParam.DropEntityId;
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

	private void OnClickSetRole1()
	{
		InteractUtils.SelectDropItem(MonoSingleton<UIViewManager>.Instance.GetWorld(), roleEntityId, dropEntityId, new List<int> { newBuildDeckId, 0 });
	}

	private void OnClickSetRole2()
	{
		InteractUtils.SelectDropItem(MonoSingleton<UIViewManager>.Instance.GetWorld(), roleEntityId, dropEntityId, new List<int> { newBuildDeckId, 1 });
	}

	private void OnClickSetRole3()
	{
		InteractUtils.SelectDropItem(MonoSingleton<UIViewManager>.Instance.GetWorld(), roleEntityId, dropEntityId, new List<int> { newBuildDeckId, 2 });
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBuildDeckSpecialSetPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnClose.onClick.AddListener(CloseUI);
		monoData.btnSetSlot1.onClick.AddListener(OnClickSetRole1);
		monoData.btnSetSlot2.onClick.AddListener(OnClickSetRole2);
		monoData.btnSetSlot3.onClick.AddListener(OnClickSetRole3);
	}

	protected override void RemoveListeners()
	{
	}
}
