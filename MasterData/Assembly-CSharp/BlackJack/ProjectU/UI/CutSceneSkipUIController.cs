using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CutSceneSkipUIController : UIControllerBase
{
	[AutoBind("./SkipButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_skipButton;

	private event Action EventOnSkipButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_skipButton", OnSkipButtonClick);
	}

	public void RegisterEvent(Action _1)
	{
		EventOnSkipButtonClick = _1;
	}

	public void UnRegisterEvent()
	{
		EventOnSkipButtonClick = null;
	}

	public void ShowOrHideSkipButton(bool _1)
	{
		m_skipButton.SetActiveSafely(_1);
	}

	private void OnSkipButtonClick(UIControllerBase _1)
	{
		if (Singleton<BattleManager>.Instance == null || Singleton<BattleManager>.Instance.curBattle == null)
		{
			FireSkipEvent();
			return;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = Singleton<BattleManager>.Instance.curBattle._0024gdd();
		if (configDataBattleSceneInfo == null)
		{
			FireSkipEvent();
			return;
		}
		string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_Skip);
		string text2 = ConfigDataUtils._0024nGb(StringTableId.StringTableId_MessageBoxCancel);
		DialogSkipBoxUITask.ShowDialogSkipBox(configDataBattleSceneInfo.SkipMessageID, text, text2, FireSkipEvent, null);
	}

	private void FireSkipEvent()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_SkipStory", false, false);
		if (EventOnSkipButtonClick == null)
		{
			return;
		}
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.curBattle != null)
		{
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = Singleton<BattleManager>.Instance.curBattle._0024gdd();
			if (configDataBattleSceneInfo != null)
			{
				if (configDataBattleSceneInfo.ID == 20200101)
				{
					Singleton<SDKProxy>.Instance.Event(45);
				}
				else if (configDataBattleSceneInfo.ID == 20200102)
				{
					Singleton<SDKProxy>.Instance.Event(50);
				}
			}
		}
		EventOnSkipButtonClick();
	}
}
