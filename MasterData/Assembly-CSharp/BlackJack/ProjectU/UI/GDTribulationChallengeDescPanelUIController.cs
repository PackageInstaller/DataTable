using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationChallengeDescPanelUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/TopPart/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./Detail/LevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Detail/TimeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_limitRewardRoot;

	[AutoBind("./Detail/TimeGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_limitRewardTimeText;

	[AutoBind("./Detail/ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	public event Action EventOnButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.OnClick.RemoveListener(OnButtonClick);
		m_button.OnClick.AddListener(OnButtonClick);
	}

	public void ShowOrHidePanel(bool p1, bool p2)
	{
		gameObject.SetActiveSafely(p1);
		if (p1)
		{
			m_stateCtrl.SetToUIStateExtra("Show", p2, p3: false);
		}
	}

	public void UpdatePanel(int p1, int p2)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		ConfigDataGDTribulationChallengeBattleInfo configDataGDTribulationChallengeBattleInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationChallengeBattleInfo(p2);
		if (configDataGDTribulationChallengeBattleInfo == null)
		{
			return;
		}
		GDTribulationLevelInfo gDTribulationLevelInfo = GameStaticVar.gamePlayer._0024Ayd(p1, p2);
		int index = ((gDTribulationLevelInfo != null) ? ((gDTribulationLevelInfo.BattleRecordInfos.Count < configDataGDTribulationChallengeBattleInfo.BattleSceneIDS.Count) ? gDTribulationLevelInfo.BattleRecordInfos.Count : (configDataGDTribulationChallengeBattleInfo.BattleSceneIDS.Count - 1)) : 0);
		GDChallengeLevelInfo gDChallengeLevelInfo = configDataGDTribulationChallengeBattleInfo.BattleSceneIDS.get_Item(index);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(gDChallengeLevelInfo.BattleSceneId);
		m_levelText.SetTextSafely(configDataBattleSceneInfo.DefaultNpcLevel);
		DateTime dateTime = DateTime.MinValue;
		foreach (LimitTreasureInfo item in configDataGDTribulationChallengeBattleInfo.LimitTreasureInfo)
		{
			if (item.EndWeeks > 0)
			{
				DateTime challengeTreasureEndTime = GDTribulationMainUtil.GetChallengeTreasureEndTime(p1, item);
				if (dateTime < challengeTreasureEndTime)
				{
					dateTime = challengeTreasureEndTime;
				}
			}
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		bool flag = !configDataGDTribulationEntryInfo.IsResident && dateTime != DateTime.MinValue && dateTime > currServerTime;
		m_limitRewardRoot.SetActiveSafely(flag);
		if (flag)
		{
			m_limitRewardTimeText.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_InvalidTip), UIUtility.TimeSpanToString(dateTime - currServerTime)));
		}
		m_image.sprite = AssetUtility.GetSprite(configDataGDTribulationChallengeBattleInfo.MapDescResPath);
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick();
		}
	}
}
