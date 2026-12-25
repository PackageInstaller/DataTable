using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class LeveItemUIController : UIControllerBase
{
	private ConfigDataBattleLevelInfo m_battleLevelInfo;

	[AutoBind("", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_levelItemToggle;

	[AutoBind("./LevelName", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_levelName;

	public event Action<int> EventOnToggleClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_levelItemToggle", OnToggleClick);
	}

	public void Initialize(ConfigDataBattleSceneInfo p1)
	{
	}

	public void Initialize(ConfigDataBattleLevelInfo p1)
	{
		m_battleLevelInfo = p1;
		UpdateInfo();
	}

	private void UpdateInfo()
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(m_battleLevelInfo.BattleSceneID);
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_InvalidLevel);
		m_levelName.text = ((configDataBattleSceneInfo == null) ? text : ConfigDataUtils._0024Shb(configDataBattleSceneInfo.SceneNameStrKey));
	}

	private void OnToggleClick(UIControllerBase p1)
	{
		if (m_battleLevelInfo != null)
		{
			Singleton<EventManager>.Instance._0024BOb(EventID.LevelUI_OnItemClick, m_battleLevelInfo);
		}
	}
}
