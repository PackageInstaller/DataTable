using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ChasmBossInfoUIController : ChasmNodeBaseUIController
{
	private float m_tickTime;

	public CommonUIStateController m_ctrlState;

	public Image m_rewardIcon;

	public Text m_rewardNumTxt;

	public Text m_timeText;

	public void Awake()
	{
		m_ctrlState = GetComponent<CommonUIStateController>();
		m_rewardIcon = transform.Find("GetCoinGroup/IconImage").GetComponent<Image>();
		m_rewardNumTxt = transform.Find("GetCoinGroup/NumText ").GetComponent<Text>();
		m_timeText = transform.Find("TimeText").GetComponent<Text>();
	}

	public void Update()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		m_tickTime += Time.deltaTime;
		if (projectUPlayerContext == null || m_tickTime < 1f)
		{
			return;
		}
		IChasmNodeBase nodeInfo = ChasmUIUtil.GetNodeInfo((m_nodeConfig != null) ? m_nodeConfig.ID : 0);
		if (nodeInfo == null || !nodeInfo._0024Uid())
		{
			m_tickTime = -3600f;
			return;
		}
		DateTime dateTime = ChasmUIUtil.OldRegionOpenTime();
		DateTime dateTime2 = projectUPlayerContext?.GetCurrServerTime() ?? DateTime.Now;
		if (dateTime2 > dateTime && (dateTime2 - dateTime).TotalSeconds >= 5.0)
		{
			m_tickTime = float.MinValue;
			return;
		}
		TimeSpan timeSpan = dateTime - dateTime2;
		if (dateTime > dateTime2 && timeSpan.TotalHours >= 2.0)
		{
			m_tickTime = -3600f;
			return;
		}
		if (dateTime > dateTime2 && timeSpan.TotalHours > 1.0)
		{
			m_tickTime = ((timeSpan.Minutes > 0) ? (-30) : 0);
			return;
		}
		m_tickTime = 0f;
		UpdateNode();
	}

	public override void UpdateNode()
	{
		m_tickTime = 0f;
		IChasmNodeBase nodeInfo = ChasmUIUtil.GetNodeInfo((m_nodeConfig != null) ? m_nodeConfig.ID : 0);
		bool flag = nodeInfo?._0024Uid() ?? false;
		bool flag2 = ChasmUIUtil.IsOldRegionOpen();
		string text;
		if (flag2)
		{
			text = "Open";
		}
		else
		{
			text = (flag ? "OpenWithTime" : "NotOpen");
		}
		DateTime dateTime = ChasmUIUtil.OldRegionOpenTime();
		m_ctrlState.SetToUIStateExtra(text);
		if (nodeInfo == null)
		{
			return;
		}
		DateTime dateTime2 = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext) ? projectUPlayerContext.GetCurrServerTime() : DateTime.Now);
		RepeatedField<int> nodeParam = m_nodeConfig.NodeParam;
		int num = 0;
		int p = 0;
		for (int i = 0; i < nodeParam.Count; i++)
		{
			IChasmNodeBase nodeInfo2 = ChasmUIUtil.GetNodeInfo(nodeParam.get_Item(i));
			if (nodeInfo2 != null)
			{
				num = ((num <= 0 && ChasmUIUtil.CanNodeGetReward(nodeInfo2._0024uid(), out p)) ? nodeInfo2._0024uid() : num);
			}
		}
		m_ctrlState.SetToUIStateExtra((flag2 && num > 0) ? "CanGet" : text);
		m_timeText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ChasmBossUnlock2), UIUtility.TimeSpanToString3(dateTime - dateTime2, "00:00:00"));
		ConfigDataChasmNodeInfo configDataChasmNodeInfo = ConfigDataLoader.Instance.GetConfigDataChasmNodeInfo(num);
		if (configDataChasmNodeInfo != null)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(configDataChasmNodeInfo.DropId, out var p2);
			if (p2 != null && p2.Count > 0)
			{
				m_rewardIcon.sprite = AssetUtility.GetSprite(p2.get_Item(0).ItemConfig.ItemIcon);
				m_rewardNumTxt.text = p2.get_Item(0).m_count.ToString();
			}
		}
	}
}
