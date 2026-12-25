using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PeakArenaSeasonDataMapUIController : UIControllerBase
{
	private GameObjectPool<PeakArenaSeasonDataMapItemUIController> m_mapCtrlPools = new GameObjectPool<PeakArenaSeasonDataMapItemUIController>();

	[AutoBind("./MapGroup1/Viewport/Content/ItemGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_mapItemProto;

	[AutoBind("./MapGroup1/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mapCtrlPools.Setup(m_mapItemProto, m_mapRoot);
	}

	public void ShowUI(int p1)
	{
		PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo = GameStaticVar.gamePlayer._0024jYD(p1);
		List<PeakArenaBattleMapInfo> list = new List<PeakArenaBattleMapInfo>();
		foreach (int arenaBattleScene in ConfigDataLoader.Instance.GetArenaBattleScenes())
		{
			if (peakArenaPlayerSeasonInfo != null && peakArenaPlayerSeasonInfo.MapInfos.ContainsKey(arenaBattleScene))
			{
				list.Add(peakArenaPlayerSeasonInfo.MapInfos.get_Item(arenaBattleScene));
				continue;
			}
			list.Add(new PeakArenaBattleMapInfo
			{
				MapId = arenaBattleScene
			});
		}
		List<PeakArenaBattleMapInfo> list2 = (from peakArenaBattleMapInfo in list
			orderby peakArenaBattleMapInfo.BattleNum descending, peakArenaBattleMapInfo.WinNum descending, peakArenaBattleMapInfo.MapId descending
			select peakArenaBattleMapInfo).ToList();
		m_mapCtrlPools.Deactive();
		foreach (PeakArenaBattleMapInfo item in list2)
		{
			m_mapCtrlPools.Allocate().FillInfo(item);
		}
	}
}
