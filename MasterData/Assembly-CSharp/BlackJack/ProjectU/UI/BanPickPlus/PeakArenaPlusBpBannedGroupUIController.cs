using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI.BanPickPlus;

public class PeakArenaPlusBpBannedGroupUIController : UIControllerBase
{
	private GameObjectPool<PeakArenaPlusBpBannedHeroUIController> m_bannedHeroUIPool = new GameObjectPool<PeakArenaPlusBpBannedHeroUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemRoot;

	[AutoBind("./HeroItem1", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_heroItemProto;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bannedHeroUIPool.Setup(m_heroItemProto, m_heroItemRoot);
	}

	public void UpdateBannedHeroUI(List<int> _1)
	{
		m_bannedHeroUIPool.Deactive();
		foreach (int item in _1)
		{
			m_bannedHeroUIPool.Allocate().UpdateHeroItem(item);
		}
	}
}
