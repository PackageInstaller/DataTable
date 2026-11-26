using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Scenario;

public class CellTrainItem : UIModule
{
	protected const string TXT_NAME = "txtName";

	protected const string TXT_LEVEL = "txtLevel";

	protected const string TXT_FAILED = "txtFailed";

	protected const string ON_CLICK = "onClick";

	protected const string GO_IS_BOND_TRAIN = "go_isBondTrain";

	protected const string IMG_ICON_NML = "img_icon_nml";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtFailed;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected GameObjectBinderWrapBool m_goIsBondTrain;

	protected LImageBinderWrap<string> m_imgIconNml;

	protected const string STATE_CTRL = "stateCtrl";

	protected LUIStateController m_stateCtrl;

	public Action<CellTrainItem> onClickCallback;

	public bool isSelection { get; private set; }

	public int trainID { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_stateCtrl = bind.GetComponent<LUIStateController>("stateCtrl");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txtName", bind);
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txtLevel", bind);
		m_txtFailed = new LTextMeshProUGUIBinderWrap<string>("txtFailed", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_goIsBondTrain = new GameObjectBinderWrapBool("go_isBondTrain", bind);
		m_imgIconNml = new LImageBinderWrap<string>("img_icon_nml", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnClick;
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVTrainReadyPreChoose, OnTrainReadyPreChoose);
	}

	public override void Destroy()
	{
		base.Destroy();
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVTrainReadyPreChoose, OnTrainReadyPreChoose);
	}

	private void OnClick()
	{
		onClickCallback?.Invoke(this);
	}

	protected virtual void OnTrainReadyPreChoose(EScenarioEvent id, VarList args)
	{
		TrainingData trainingData = args.GetObject(0) as TrainingData;
		isSelection = trainingData.TrainID == trainID;
		if (isSelection)
		{
			int value = trainingData.GetFailureResult() / 100;
			value = Math.Clamp(value, 0, 100);
			if (value > 0)
			{
				m_txtFailed.Value = TDWordsTable.Get("ui_common_parameter_04", value);
				m_stateCtrl.SetToUIState((value < 50) ? "low_failed" : "high_failed");
			}
			else
			{
				m_stateCtrl.SetToUIState("zero_failed");
			}
		}
		else
		{
			m_stateCtrl.SetToUIState("non_select");
		}
	}

	public void Reset()
	{
		isSelection = false;
		m_stateCtrl.SetToUIState("non_select");
	}

	public virtual void SetTrainOptions(int trainID, int trainLevel)
	{
		this.trainID = trainID;
		TDGameEventsCulTrain config = TDBaseTable<TDGameEventsCulTrainTable, TDGameEventsCulTrain, int>.GetInstance().GetConfig(AzurWorld.scenarioManager.RuntimeData.ActivityID, trainID, trainLevel);
		if (config != null)
		{
			m_txtName.Value = config.name.value;
			m_txtLevel.Value = trainLevel.ToString();
			if (config.icon.Length != 0)
			{
				m_imgIconNml.Value = config.icon[0];
			}
		}
		bool value = false;
		if (AzurWorld.scenarioManager.RuntimeData.trainOptionAssits.TryGetValue(trainID, out var value2))
		{
			uint[] array = value2;
			foreach (uint key in array)
			{
				if (AzurWorld.scenarioManager.RuntimeData.assistCharData.TryGetValue((int)key, out var value3) && value3.isBondTrain)
				{
					value = true;
					break;
				}
			}
		}
		m_goIsBondTrain.Value = value;
	}
}
