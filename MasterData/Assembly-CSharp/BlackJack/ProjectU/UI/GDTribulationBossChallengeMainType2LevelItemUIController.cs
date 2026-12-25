using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationBossChallengeMainType2LevelItemUIController : UIControllerBase
{
	private int m_levelId;

	private int m_entryId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./Tag", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tipStateCtrl;

	[AutoBind("./ValueGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./TitleGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	public event Action<int> EventOnButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void UpdateItem(int p1, int p2)
	{
		m_levelId = p2;
		m_entryId = p1;
		ConfigDataGDTribulationBossBattleInfo configDataGDTribulationBossBattleInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationBossBattleInfo(p2);
		GDTribulationLevelInfo gDTribulationLevelInfo = GDTribulationMainUtil.GetGDTribulationLevelInfo(p2);
		if (gDTribulationLevelInfo != null && configDataGDTribulationBossBattleInfo != null)
		{
			int num = Mathf.Clamp((gDTribulationLevelInfo.BattleRecordInfos != null) ? gDTribulationLevelInfo.BattleRecordInfos.Count : 0, 0, 3);
			m_tipStateCtrl.SetToUIStateExtra(num.ToString());
			m_scoreText.SetTextSafely(gDTribulationLevelInfo._0024fjb());
			m_nameText.SetTextSafely(configDataGDTribulationBossBattleInfo.Name);
		}
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_levelId);
		}
	}
}
