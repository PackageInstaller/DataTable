using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATPanelJinDanZengliUIController : OPATPanelBaseUIController
{
	private GameObjectPool<OPATPanelJinDanZengliMissionItem> m_pool = new GameObjectPool<OPATPanelJinDanZengliMissionItem>();

	private List<ConfigDataJinDanZengLiInfo> m_jinDanConfigs = new List<ConfigDataJinDanZengLiInfo>();

	private ActivityParam m_param = new ActivityParam();

	public override void UpdateInfo(ILBOperationalActivityBase p1)
	{
		base.UpdateInfo(p1);
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (!(p1 is ILBJinDanZengLiOperationalActivityBase iLBJinDanZengLiOperationalActivityBase) || gamePlayer == null)
		{
			return;
		}
		m_jinDanConfigs.Clear();
		foreach (KeyValuePair<int, ConfigDataJinDanZengLiInfo> item in ConfigDataLoader.Instance.GetAllConfigDataJinDanZengLiInfo())
		{
			ConfigDataJinDanZengLiInfo value = item.Value;
			if (value.RelatedActivityId == iLBJinDanZengLiOperationalActivityBase._0024eke())
			{
				m_jinDanConfigs.Add(value);
			}
		}
		m_jinDanConfigs.Sort(JinDanSortFun);
		for (int i = 0; i < m_jinDanConfigs.Count; i++)
		{
			OPATPanelJinDanZengliMissionItem oPATPanelJinDanZengliMissionItem = m_pool.Refresh(i, out var p2);
			if (p2)
			{
				oPATPanelJinDanZengliMissionItem.ButtonClickCallBack = OnMissionItemClick;
			}
			oPATPanelJinDanZengliMissionItem.UpdateView(m_jinDanConfigs.get_Item(i));
		}
		m_pool.DeactiveFrom(m_jinDanConfigs.Count);
	}

	protected override void OnInit()
	{
		base.OnInit();
		ScrollRect component = base.transform.Find("ListScrollView").GetComponent<ScrollRect>();
		Transform transform = base.transform.Find("ListScrollView/Viewport/Content/ListItem");
		transform.SetActiveSafely(p2: false);
		m_pool.Setup(transform.gameObject, component.content.gameObject);
	}

	private void OnMissionItemClick(int p1)
	{
		if (m_onPanelItemClickCb != null)
		{
			m_param.P1 = p1;
			m_onPanelItemClickCb(ActivityInfo, m_param);
		}
	}

	private int JinDanSortFun(ConfigDataJinDanZengLiInfo p1, ConfigDataJinDanZengLiInfo p2)
	{
		int num = (GameStaticVar.gamePlayer._0024tyD(p1.MissionId) ? 1 : 0);
		int num2 = (GameStaticVar.gamePlayer._0024tyD(p2.MissionId) ? 1 : 0);
		int num3 = (GameStaticVar.gamePlayer._0024TyD(p1.MissionId) ? 1 : 0);
		int num4 = (GameStaticVar.gamePlayer._0024TyD(p2.MissionId) ? 1 : 0);
		if (num != num2)
		{
			return num - num2;
		}
		if (num3 != num4)
		{
			return num4 - num3;
		}
		return p1.ID - p2.ID;
	}
}
