using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;

namespace Lens.Gameplay.UI.Scenario;

public class CellTrainItem_Qiandai : CellTrainItem
{
	protected const string TXT_CURRENCY_COST = "txt_currencyCost";

	protected const string IMG_ICON_ON = "img_icon_on";

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurrencyCost;

	protected LImageBinderWrap<string> m_imgIconOn;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtCurrencyCost = new LTextMeshProUGUIBinderWrap<string>("txt_currencyCost", bind);
		m_imgIconOn = new LImageBinderWrap<string>("img_icon_on", bind);
	}

	public override void Created()
	{
		base.Created();
	}

	protected override void OnTrainReadyPreChoose(EScenarioEvent id, VarList args)
	{
		base.OnTrainReadyPreChoose(id, args);
		TrainingData trainingData = args.GetObject(0) as TrainingData;
		m_txtCurrencyCost.Value = trainingData.GetCurrencyCost().ToString();
	}

	public override void SetTrainOptions(int trainID, int trainLevel)
	{
		base.SetTrainOptions(trainID, trainLevel);
		TDGameEventsCulTrain config = TDBaseTable<TDGameEventsCulTrainTable, TDGameEventsCulTrain, int>.GetInstance().GetConfig(AzurWorld.scenarioManager.RuntimeData.ActivityID, trainID, trainLevel);
		if (!(config == null) && config.icon.Length > 2)
		{
			m_imgIconNml.Value = config.icon[2];
			m_imgIconOn.Value = config.icon[0];
		}
	}
}
