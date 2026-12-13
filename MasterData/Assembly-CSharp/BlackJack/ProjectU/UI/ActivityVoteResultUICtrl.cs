using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ActivityVoteResultUICtrl : UIControllerBase
{
	private ActivityVoteResultItemUICtrl[] m_itemCtrls;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_closeButton;

	[AutoBind("./BGBlackImage", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_closeBgButton;

	[AutoBind("./Detail/TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_timeText;

	[AutoBind("./Detail/ItemGroup/Item01", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_item01;

	[AutoBind("./Detail/ItemGroup/Item02", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_item02;

	[AutoBind("./Detail/ItemGroup/Item03", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_item03;

	[AutoBind("./Detail/ItemGroup/Item04", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_item04;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrls = new ActivityVoteResultItemUICtrl[4];
		m_itemCtrls[0] = m_item01.AddPrefabController<ActivityVoteResultItemUICtrl>();
		m_itemCtrls[1] = m_item02.AddPrefabController<ActivityVoteResultItemUICtrl>();
		m_itemCtrls[2] = m_item03.AddPrefabController<ActivityVoteResultItemUICtrl>();
		m_itemCtrls[3] = m_item04.AddPrefabController<ActivityVoteResultItemUICtrl>();
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(int _1, List<KeyValuePair<int, int>> _1)
	{
		ConfigDataVoteEntryInfo configDataVoteEntryInfo = ConfigDataLoader.Instance.GetConfigDataVoteEntryInfo(_1);
		DateTime dateTime = GameStaticVar.gamePlayer._0024NTd();
		StringTableId stringTableId = ((configDataVoteEntryInfo.VoteEndTimeDT > dateTime) ? StringTableId.StringTableId_VoteTimeTip1 : StringTableId.StringTableId_VoteTimeTip2);
		m_timeText.SetTextSafely(ConfigDataUtils._0024nGb(stringTableId));
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<int, int> item in _1)
		{
			num2 += item.Value;
		}
		foreach (KeyValuePair<int, int> item2 in _1)
		{
			if (num >= m_itemCtrls.Length)
			{
				break;
			}
			m_itemCtrls[num].UpdateInfo(item2.Key, item2.Value, num2);
			num++;
		}
	}
}
