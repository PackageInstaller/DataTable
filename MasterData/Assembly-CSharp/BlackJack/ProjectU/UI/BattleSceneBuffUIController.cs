using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleSceneBuffUIController : UIControllerBase
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./DetailGroup/ConditionListGroup/ConditionItem1/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_descText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainUIState.SetActiveSafely(_1: false);
	}

	public void ShowBattleCondition(int _1, Action _1)
	{
		ConfigDataMountainAssistCampInfo configDataMountainAssistCampInfo = ConfigDataLoader.Instance.GetConfigDataMountainAssistCampInfo(_1);
		if (configDataMountainAssistCampInfo != null)
		{
			m_descText.text = ConfigDataUtils._0024kGb(configDataMountainAssistCampInfo.DescStrKey);
		}
		else
		{
			m_descText.text = "";
		}
		m_mainUIState.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			m_mainUIState.SetActiveSafely(_1: false);
			if (_1 != null)
			{
				_1();
			}
		});
	}
}
