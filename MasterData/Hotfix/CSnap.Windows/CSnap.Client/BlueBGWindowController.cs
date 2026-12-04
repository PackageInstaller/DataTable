using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class BlueBGWindowController : AWindowController
{
	private MonoBlueBGWindowController monoData;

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

	protected override void OnReset()
	{
	}

	private void OnButtonBackClick()
	{
		UI_Close();
	}

	private void OnButtonShardClick()
	{
		ModelBattleSettle model = ModelFacade4All.GetModel<ModelBattleSettle>();
		ShareManager.OpenSharePanel(ShareDataAnalyticsType.BattleResult, model.CurBattleData.battleId.ToString());
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBlueBGWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBack.onClick.AddListener(OnButtonBackClick);
		monoData.btnShare.onClick.AddListener(OnButtonShardClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBack.onClick.RemoveListener(OnButtonBackClick);
		monoData.btnShare.onClick.RemoveListener(OnButtonShardClick);
	}
}
