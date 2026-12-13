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

	public override void UpdateInfo(ILBOperationalActivityBase _1)
	{
		base.UpdateInfo(_1);
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (!(_1 is ILBJinDanZengLiOperationalActivityBase iLBJinDanZengLiOperationalActivityBase) || gamePlayer == null)
		{
			return;
		}
		m_jinDanConfigs.Clear();
		foreach (KeyValuePair<int, ConfigDataJinDanZengLiInfo> item in ConfigDataLoader.Instance.GetAllConfigDataJinDanZengLiInfo())
		{
			ConfigDataJinDanZengLiInfo value = item.Value;
			if (value.RelatedActivityId == iLBJinDanZengLiOperationalActivityBase._0024pIe())
			{
				m_jinDanConfigs.Add(value);
			}
		}
		m_jinDanConfigs.Sort(JinDanSortFun);
		for (int i = 0; i < m_jinDanConfigs.Count; i++)
		{
			OPATPanelJinDanZengliMissionItem oPATPanelJinDanZengliMissionItem = m_pool.Refresh(i, out var _2);
			if (_2)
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
		transform.SetActiveSafely(_1: false);
		m_pool.Setup(transform.gameObject, component.content.gameObject);
	}

	private void OnMissionItemClick(int _1)
	{
		if (m_onPanelItemClickCb != null)
		{
			m_param.P1 = _1;
			m_onPanelItemClickCb(ActivityInfo, m_param);
		}
	}

	private int JinDanSortFun(ConfigDataJinDanZengLiInfo _1, ConfigDataJinDanZengLiInfo _1)
	{
		int num = (GameStaticVar.gamePlayer._0024rxD(_1.MissionId) ? 1 : 0);
		int num2 = (GameStaticVar.gamePlayer._0024rxD(_1.MissionId) ? 1 : 0);
		int num3 = (GameStaticVar.gamePlayer._0024RxD(_1.MissionId) ? 1 : 0);
		int num4 = (GameStaticVar.gamePlayer._0024RxD(_1.MissionId) ? 1 : 0);
		if (num != num2)
		{
			return num - num2;
		}
		if (num3 != num4)
		{
			return num4 - num3;
		}
		return _1.ID - _1.ID;
	}
}
