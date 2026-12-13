using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaRewardUIController : UIControllerBase
{
	private UIItemList<PeakArenaPRRewardItem> m_RwdItemList = new UIItemList<PeakArenaPRRewardItem>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BG", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_btnCloseBk;

	[AutoBind("./Detail/BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_btnClose;

	[AutoBind("./Detail/Panels/PointRace/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_PRRwdItemListRoot;

	[AutoBind("./Detail/Panels/Prefabs/PointRaceItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_PRRwdItemProtype;

	[AutoBind("./Detail/Panels/PointRace/NotSentText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tipText;

	public event Action EventOnReturn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_RwdItemList.Create(m_PRRwdItemListRoot, m_PRRwdItemListRoot.transform, m_PRRwdItemProtype, 12);
		m_btnCloseBk.AddClickListener(OnClose);
		m_btnClose.AddClickListener(OnClose);
	}

	public UIProcess CreateShowUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateCloseUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateContent()
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024cAD();
		if (m_RwdItemList.m_ItemList.Count == 0)
		{
			List<KeyValuePair<int, ConfigDataPeakArenaDanInfo>> list = ConfigDataLoader.Instance.GetAllConfigDataPeakArenaDanInfo().ToList();
			list.Sort((KeyValuePair<int, ConfigDataPeakArenaDanInfo> keyValuePair2, KeyValuePair<int, ConfigDataPeakArenaDanInfo> keyValuePair3) => -(keyValuePair2.Key - keyValuePair3.Key));
			for (int num = 0; num < list.Count; num++)
			{
				KeyValuePair<int, ConfigDataPeakArenaDanInfo> keyValuePair = list.get_Item(num);
				if (keyValuePair.Value.DisplayDan == keyValuePair.Key)
				{
					m_RwdItemList.CreateItem().Show(keyValuePair.Value, num);
				}
			}
		}
		if (peakArenaPlayerInfo != null)
		{
			for (int num2 = 0; num2 < m_RwdItemList.m_ItemList.Count; num2++)
			{
				m_RwdItemList.m_ItemList.get_Item(num2).UpdateState(peakArenaPlayerInfo.Grade);
			}
		}
		UpdateTipText();
	}

	public void OnClose()
	{
		EventOnReturn();
	}

	private void UpdateTipText()
	{
		m_tipText.SetActiveSafely(_1: true);
		int peakArenaCurrentSeasonId = PeakArenaDataUtils.GetPeakArenaCurrentSeasonId();
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(peakArenaCurrentSeasonId);
		if (configDataPeakArenaSeasonInfo == null || configDataPeakArenaSeasonInfo.LadderFinishDate <= PeakArenaDataUtils.GetCurrServerTime())
		{
			m_tipText.SetTextSafely(StringTableId.StringTableId_PeakArenaRewardTip2.GetString());
		}
		else
		{
			m_tipText.SetTextSafely(StringTableId.StringTableId_PeakArenaRewardTip1.GetString());
		}
	}
}
