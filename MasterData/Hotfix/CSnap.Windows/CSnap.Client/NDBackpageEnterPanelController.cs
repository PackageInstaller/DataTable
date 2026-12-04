using CSnap.Core;
using CSnap.UIFramework;

namespace CSnap.Client;

public class NDBackpageEnterPanelController : APanelController
{
	private MonoNDBackpageEnterPanelController monoData;

	protected override void OnOpen()
	{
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

	private void OnBtnBackpackClick()
	{
	}

	private void OnBtnTeamClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("TeamCollectionPanelController");
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoNDBackpageEnterPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBackpack.onClick.AddListener(OnBtnBackpackClick);
		monoData.btnTeam.onClick.AddListener(OnBtnTeamClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBackpack.onClick.RemoveListener(OnBtnBackpackClick);
		monoData.btnTeam.onClick.RemoveListener(OnBtnTeamClick);
	}
}
