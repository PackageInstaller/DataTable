using System.Globalization;
using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI.Scenario;

[CSPage("PageScenarioSettlementEndInfo_Qiandai")]
public class PageScenarioSettlementEndInfo_Qiandai : PageScenarioSettlementEndInfo
{
	protected const string IMG_CURRENCY = "img_currency";

	protected const string TXT_CURRENCY = "txt_currency";

	protected LImageBinderWrap<string> m_imgCurrency;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurrency;

	protected const string GO_CURRENCY = "go_currency";

	protected GameObjectBinderWrapBool m_goCurrency;

	private const float CURRENCY_SHOW_DELAY = 11f / 30f;

	private const float TRIAL_INFO_SHOW_INTERVAL = 0.033f;

	private const string CURRENCY_SHOW_TIMER_NAME = "TrialInfoCurrencyAnim";

	private TimerComponent m_trialInfoTimer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgCurrency = new LImageBinderWrap<string>("img_currency", bind);
		m_txtCurrency = new LTextMeshProUGUIBinderWrap<string>("txt_currency", bind);
		m_goCurrency = new GameObjectBinderWrapBool("go_currency", bind);
	}

	public override void Created()
	{
		base.Created();
		m_trialInfoTimer = AddComponent<TimerComponent>();
		PrepareTrialInfoAnimations();
		int activityId = ((_endId > 0) ? AzurWorld.scenarioManager.GlobalData.CurSelectionID : AzurWorld.scenarioManager.RuntimeData.ActivityID);
		int num = ((_endId > 0) ? AzurWorld.scenarioManager.GlobalData.GetEndBookData(activityId, _endId).Currency : AzurWorld.scenarioManager.RuntimeData.Currency);
		m_txtCurrency.Value = num.ToString("#,0", CultureInfo.InvariantCulture);
	}

	public override void OnShow()
	{
		base.OnShow();
		PlayTrialInfoAnimations();
	}

	private void PrepareTrialInfoAnimations()
	{
		m_goCurrency.Value = false;
		foreach (CellScenarioTrialSettlementScore value in m_listTrialInfo.ModuleTable.GetCells().Values)
		{
			value.PrepareEntranceAnimation();
		}
	}

	private void PlayTrialInfoAnimations()
	{
		m_trialInfoTimer.AddTimerOnce("TrialInfoCurrencyAnim", OnShowCurrency, 11f / 30f);
		int count = m_listTrialInfo.ModuleTable.GetCells().Count;
		for (int i = 0; i < count; i++)
		{
			int cellIndex = i;
			m_trialInfoTimer.AddTimerOnce($"TrialInfoCellAnim_{cellIndex}", (float _) =>
			{
				if (m_listTrialInfo.ModuleTable.TryGetCell(cellIndex, out var cell))
				{
					cell.PlayEntranceAnimation();
				}
			}, 11f / 30f + (float)(cellIndex + 1) * 0.033f);
		}
	}

	private void OnShowCurrency(float _)
	{
		m_goCurrency.Value = true;
	}
}
