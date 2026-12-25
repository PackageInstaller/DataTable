using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XianJianChallengeLevelItemUIController : UIControllerBase
{
	private ConfigDataBossChallengeLevelInfo m_challengeLevelConf;

	[AutoBind("./ShowState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_showState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./AttackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_attackButton;

	[AutoBind("./LevelGroup/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textNum;

	[AutoBind("./HeroStrengthGroup/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_heroStrengthNum;

	public ConfigDataBossChallengeLevelInfo BossChallengeLevelInfo => m_challengeLevelConf;

	public event Action<ConfigDataBossChallengeLevelInfo> EventOnEnter;

	public void ShowItem(ConfigDataBossChallengeLevelInfo p1)
	{
		m_challengeLevelConf = p1;
		m_showState.SetToUIStateExtra("Show");
		ShowInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_attackButton.onClick.AddListener(OnLevelEnterCb);
	}

	private void ShowInternal()
	{
		BossChallengeLevelType levelType = m_challengeLevelConf.LevelType;
		string text = "Easy";
		m_panelState.SetToUIStateExtra(levelType switch
		{
			BossChallengeLevelType.BossChallengeLevelType_Easy => "Easy", 
			BossChallengeLevelType.BossChallengeLevelType_Normal => "Normal", 
			BossChallengeLevelType.BossChallengeLevelType_Hard => "Hard", 
			BossChallengeLevelType.BossChallengeLevelType_VeryHard => "VeryHard", 
			_ => "Easy", 
		});
		m_textNum.text = m_challengeLevelConf.Level.ToString();
		m_heroStrengthNum.text = m_challengeLevelConf.RecommandPower.ToString();
	}

	private void OnLevelEnterCb()
	{
		if (EventOnEnter != null)
		{
			EventOnEnter(BossChallengeLevelInfo);
		}
	}
}
