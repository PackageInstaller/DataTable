using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameEntryRwdBoxUIController : UIControllerBase
{
	public ConfigDataTearlessGateWeeklyRewardRuleInfo m_rewardRuleInfo;

	public Action<ConfigDataTearlessGateWeeklyRewardRuleInfo> OnClickReward;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	public void ShowView(ConfigDataTearlessGateWeeklyRewardRuleInfo p1)
	{
		m_rewardRuleInfo = p1;
		ShowInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		m_btn.onClick.AddListener(OnItemClick);
		base.OnBindFiledsCompleted();
	}

	private void ShowInternal()
	{
		m_numText.text = m_rewardRuleInfo.MinScore.ToString();
		bool flag = GameStaticVar.gamePlayer._0024Gde() >= m_rewardRuleInfo.MinScore;
		bool flag2 = GameStaticVar.gamePlayer._0024SDD().Contains(m_rewardRuleInfo.ID);
		bool flag3 = flag && !flag2;
		if (m_stateCtrl != null)
		{
			CommonUIStateController stateCtrl = m_stateCtrl;
			string p;
			if (flag3)
			{
				p = "CanOpen";
			}
			else
			{
				p = (flag2 ? "Open" : "Normal");
			}
			stateCtrl.SetToUIStateExtra(p);
		}
	}

	private void OnItemClick()
	{
		if (OnClickReward != null)
		{
			OnClickReward(m_rewardRuleInfo);
		}
	}
}
