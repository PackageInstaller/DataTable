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

	public void ShowView(ConfigDataTearlessGateWeeklyRewardRuleInfo _1)
	{
		m_rewardRuleInfo = _1;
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
		bool flag = GameStaticVar.gamePlayer._0024nWD() >= m_rewardRuleInfo.MinScore;
		bool flag2 = GameStaticVar.gamePlayer._0024Gyd().Contains(m_rewardRuleInfo.ID);
		bool flag3 = flag && !flag2;
		if (m_stateCtrl != null)
		{
			CommonUIStateController stateCtrl = m_stateCtrl;
			string text;
			if (flag3)
			{
				text = "CanOpen";
			}
			else
			{
				text = (flag2 ? "Open" : "Normal");
			}
			stateCtrl.SetToUIStateExtra(text);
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
