using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameBetListBadgeItemUIController : UIControllerBase
{
	private int m_modeId;

	private int m_rankParam;

	private int m_rank;

	private ConfigDataBotGameJoinModeResInfo m_resInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollItemBaseUIController m_scrollCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Frame1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_frameImage1;

	[AutoBind("./Frame2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_frameImage2;

	[AutoBind("./Image1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage1;

	[AutoBind("./Image2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage2;

	[AutoBind("./RankText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankText;

	[AutoBind("./SeasonText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_seasonText;

	[AutoBind("./TitText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	private Image FrameImage => m_resInfo.Type switch
	{
		1 => m_frameImage1, 
		2 => m_frameImage2, 
		_ => m_frameImage1, 
	};

	private Image IconImage => m_resInfo.Type switch
	{
		1 => m_iconImage1, 
		2 => m_iconImage2, 
		_ => m_iconImage1, 
	};

	public int ItemIndex => m_scrollCtrl.m_itemIndex;

	public virtual void Init()
	{
		m_scrollCtrl.Init(this, p2: false);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		ScrollItemBaseUIController scrollCtrl = m_scrollCtrl;
		scrollCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollCtrl.EventOnUIItemNeedFill, p1);
	}

	public void UpdateItem(int p1, int p2, int p3, int p4)
	{
		m_modeId = p1;
		m_rankParam = p2;
		m_rank = p3;
		m_resInfo = ConfigDataLoader.Instance.GetConfigDataBotGameJoinModeResInfo(p4);
		if (m_resInfo == null)
		{
			return;
		}
		ConfigDataBotGameJoinModeInfo configDataBotGameJoinModeInfo = ConfigDataLoader.Instance.GetConfigDataBotGameJoinModeInfo(p1);
		FrameImage.sprite = AssetUtility.GetSprite(m_resInfo.FrameResPath);
		IconImage.sprite = AssetUtility.GetSprite(m_resInfo.ImageResPath);
		m_rankText.SetTextSafely($"{p3}位");
		m_nameText.SetTextSafely(m_resInfo.Name);
		switch (m_resInfo.Type)
		{
		case 1:
			if (configDataBotGameJoinModeInfo.JoinMode == BotGameJoinModeType.BotGameJoinModeType_PeakArena)
			{
				m_stateCtrl.SetToUIStateExtra("Season");
				ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(p2);
				m_seasonText.SetTextSafely(configDataPeakArenaSeasonInfo?.PlayOffSeasonNum ?? p2);
			}
			else if (configDataBotGameJoinModeInfo.JoinMode == BotGameJoinModeType.BotGameJoinModeType_CliqueChallenge)
			{
				m_stateCtrl.SetToUIStateExtra("Level");
			}
			else
			{
				m_stateCtrl.SetToUIStateExtra("Normal");
			}
			break;
		case 2:
			m_stateCtrl.SetToUIStateExtra("Boss");
			break;
		}
	}
}
