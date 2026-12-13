using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DefenseStrategyItemUICtrl : UIControllerBase
{
	public bool m_isSelected;

	public CommonUIStateController m_mainUIState;

	public ButtonEx m_btn;

	public GameObject m_inUsedObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_strategyDesc;

	[AutoBind("./Tag1/LogText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_strategyName;

	[AutoBind("./TopLogSwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tagSwitchState;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectImage;

	[AutoBind("./LockGroup/LogText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockConditionText;

	public DefenseStrategyItemInfo StrategyInfo { get; private set; }

	public bool IsUnlock { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainUIState = GetComponent<CommonUIStateController>();
		m_btn = GetComponent<ButtonEx>();
		m_inUsedObj = transform.Find("InUseGroup").gameObject;
	}

	public void ShowItem(bool _1, DefenseStrategyItemInfo _1, bool _1, bool _1)
	{
		StrategyInfo = _1;
		m_isSelected = _1;
		IsUnlock = _1;
		if (StrategyInfo != null)
		{
			if (_1)
			{
				m_selectImage.SetActiveSafely(_1: false);
				m_itemBtn.enabled = false;
			}
			else
			{
				m_selectImage.SetActiveSafely(_1);
				m_itemBtn.enabled = true;
			}
			m_inUsedObj.SetActiveSafely(_1);
			m_mainUIState.SetToUIStateExtra(IsUnlock ? "Normal" : "Lock");
			if (!IsUnlock)
			{
				m_unlockConditionText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SBSectStrategyUnlockTip), _1.m_unlockLevel);
			}
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(StrategyInfo.m_strategyId);
			m_strategyDesc.text = configDataBattleAssistInfo?.AssistDesc;
			m_strategyName.SetTextSafely(configDataBattleAssistInfo?.AssistName);
		}
	}
}
