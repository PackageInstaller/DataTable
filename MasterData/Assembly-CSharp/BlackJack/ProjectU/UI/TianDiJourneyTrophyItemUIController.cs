using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiJourneyTrophyItemUIController : UIControllerBase
{
	private GameObjectPool<TianDiJourneyTrophyItemPartUIController> m_itemPool;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_name;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemParent;

	[AutoBind("./WinPointGroup/ExpProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progress;

	[AutoBind("./BorderImage/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_taskProgressTxt;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool = new GameObjectPool<TianDiJourneyTrophyItemPartUIController>();
		GameObject p = m_itemParent.GetChild(0).gameObject;
		m_itemPool.Setup(p, m_itemParent.gameObject);
		p.SetActiveSafely(p2: false);
	}

	public void UpdateView(BadgeType p1, int p2, Action<BadgeType, int, Vector3> p3)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (m_itemParent.childCount < 1 || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		UpdateName(p1, p2);
		bool p4 = false;
		int num = -1;
		m_itemPool.Deactive();
		ConfigDataMissionSetInfo configDataMissionSetInfo = ConfigDataLoader.Instance.GetConfigDataMissionSetInfo(p2);
		for (int i = 0; i < configDataMissionSetInfo.MissionList.Count; i++)
		{
			m_itemPool.Allocate(out p4).UpdateView(p1, configDataMissionSetInfo.MissionList.get_Item(i), p3);
			if (projectUPlayerContext.GamePlayer._0024tyD(configDataMissionSetInfo.MissionList.get_Item(i)))
			{
				num = i;
			}
		}
		float num2 = (float)(num + 1) * 1f / (float)configDataMissionSetInfo.MissionList.Count;
		float num3 = 0f;
		if (num < configDataMissionSetInfo.MissionList.Count - 1)
		{
			ConfigDataMissionInfo configDataMissionInfo = ((num >= 0) ? ConfigDataLoader.Instance.GetConfigDataMissionInfo(configDataMissionSetInfo.MissionList.get_Item(num)) : null);
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = projectUPlayerContext.GamePlayer._0024oyD(configDataMissionSetInfo.MissionList.get_Item(num + 1));
			int num4 = ConfigDataLoader.Instance.GetConfigDataMissionInfo(configDataMissionSetInfo.MissionList.get_Item(num + 1))?._0024zJb(0) ?? 1;
			int num5 = iLBGamePlayerProcessingMissionBase?._0024Ije() ?? 1;
			if (configDataMissionInfo != null)
			{
				if (num5 < configDataMissionInfo._0024zJb(0) || num4 < configDataMissionInfo._0024zJb(0))
				{
					Debug.LogError("历程奖杯界面，分任务条件不是递增 ID=" + configDataMissionSetInfo.MissionList.get_Item(num + 1));
				}
				else
				{
					num5 -= configDataMissionInfo._0024zJb(0);
					num4 -= configDataMissionInfo._0024zJb(0);
				}
			}
			num3 = (float)num5 * 1f / (float)configDataMissionSetInfo.MissionList.Count / (float)num4;
		}
		m_progress.fillAmount = num2 + num3 * 0.95f;
		int num6 = 0;
		int index = ((num < configDataMissionSetInfo.MissionList.Count - 1) ? (num + 1) : (configDataMissionSetInfo.MissionList.Count - 1));
		bool flag = projectUPlayerContext.GamePlayer._0024tyD(configDataMissionSetInfo.MissionList.get_Item(index));
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase2 = projectUPlayerContext.GamePlayer._0024oyD(configDataMissionSetInfo.MissionList.get_Item(index));
		int num7 = ConfigDataLoader.Instance.GetConfigDataMissionInfo(configDataMissionSetInfo.MissionList.get_Item(index))?._0024zJb(0) ?? 1;
		if (flag)
		{
			num6 = num7;
		}
		else if (iLBGamePlayerProcessingMissionBase2 != null)
		{
			num6 = Mathf.Min(iLBGamePlayerProcessingMissionBase2._0024Ije(), num7);
		}
		m_taskProgressTxt.text = num6.ToString();
	}

	private void UpdateName(BadgeType p1, int p2)
	{
		switch (p1)
		{
		case BadgeType.BadgeType_Activity:
		{
			foreach (KeyValuePair<int, ConfigDataActivityBadgeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataActivityBadgeInfo())
			{
				if (item.Key == p2)
				{
					m_name.text = ConfigDataUtils._0024Shb(item.Value.NameStrKey);
				}
			}
			break;
		}
		case BadgeType.BadgeType_Arena:
		{
			foreach (KeyValuePair<int, ConfigDataArenaBadgeInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataArenaBadgeInfo())
			{
				if (item2.Key == p2)
				{
					m_name.text = ConfigDataUtils._0024Shb(item2.Value.NameStrKey);
				}
			}
			break;
		}
		case BadgeType.BadgeType_Campaign:
		{
			foreach (KeyValuePair<int, ConfigDataCampaignBadgeInfo> item3 in ConfigDataLoader.Instance.GetAllConfigDataCampaignBadgeInfo())
			{
				if (item3.Key == p2)
				{
					m_name.text = ConfigDataUtils._0024Shb(item3.Value.NameStrKey);
				}
			}
			break;
		}
		case BadgeType.BadgeType_Collection:
		{
			foreach (KeyValuePair<int, ConfigDataCollectionBadgeInfo> item4 in ConfigDataLoader.Instance.GetAllConfigDataCollectionBadgeInfo())
			{
				if (item4.Key == p2)
				{
					m_name.text = ConfigDataUtils._0024Shb(item4.Value.NameStrKey);
				}
			}
			break;
		}
		case BadgeType.BadgeType_GrowUp:
		{
			foreach (KeyValuePair<int, ConfigDataGrowUpBadgeInfo> item5 in ConfigDataLoader.Instance.GetAllConfigDataGrowUpBadgeInfo())
			{
				if (item5.Key == p2)
				{
					m_name.text = ConfigDataUtils._0024Shb(item5.Value.NameStrKey);
				}
			}
			break;
		}
		}
	}
}
