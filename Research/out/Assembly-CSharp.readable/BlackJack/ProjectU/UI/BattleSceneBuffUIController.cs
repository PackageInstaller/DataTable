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
		m_mainUIState.SetActiveSafely(p2: false);
	}

	public void ShowBattleCondition(int p1, Action p2)
	{
		ConfigDataMountainAssistCampInfo configDataMountainAssistCampInfo = ConfigDataLoader.Instance.GetConfigDataMountainAssistCampInfo(p1);
		if (configDataMountainAssistCampInfo != null)
		{
			m_descText.text = ConfigDataUtils._0024Shb(configDataMountainAssistCampInfo.DescStrKey);
		}
		else
		{
			m_descText.text = "";
		}
		m_mainUIState.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			m_mainUIState.SetActiveSafely(p2: false);
			if (p2 != null)
			{
				p2();
			}
		});
	}
}
