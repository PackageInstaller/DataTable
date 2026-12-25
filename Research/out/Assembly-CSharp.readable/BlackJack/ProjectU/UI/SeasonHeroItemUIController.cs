using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SeasonHeroItemUIController : UIControllerBase
{
	public Action<int> ActionOnHeroItemClick;

	private CharacterListItemUIController m_heroItemCtrl;

	private RedPointComponent m_heroRedPoint;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemDummy;

	[AutoBind("./TextGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_winRate;

	[AutoBind("./TextGroup/Text3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_battleTimes;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroItemCtrl = PeakArenaSeasonDataUtils.CreateCharacterListItemCtrl(m_heroItemDummy);
		m_heroRedPoint = m_heroItemCtrl.GetComponent<RedPointComponent>();
	}

	public void FillInfo(CharacterShowInfo p1, int p2, int p3)
	{
		m_battleTimes.SetTextSafely(p2.ToString());
		float num = ((p2 > 0) ? (1f * (float)p3 / (float)p2) : 0f);
		m_winRate.SetTextSafely(num.ToString("P1"));
		m_heroItemCtrl.Initialize(p1, -1, CharacterListItemUIController.CharacterListItemType.PVPSeasonData);
		m_heroItemCtrl.SetCheckBtnActive(p1: true);
		m_heroItemCtrl.EventOnHeroItemClick = OnHeroItemClick;
		m_heroItemCtrl.EventOnCheckBtnClick = OnHeroItemClick;
		if (m_heroRedPoint != null)
		{
			m_heroRedPoint._0024NPb(RedPointSystem.E_UIList.E_MAIN_PEAKARENA_SEASONDATA_HERO_ITEM);
			m_heroRedPoint._0024OPb(0, p1.m_confInfo.ID, p3: false);
			m_heroRedPoint._0024nPb();
		}
	}

	private void OnHeroItemClick(CharacterListItemUIController p1)
	{
		ActionOnHeroItemClick?.Invoke(p1.ShowInfo.m_confInfo.ID);
	}
}
