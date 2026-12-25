using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SeasonTopHeroItemUIController : UIControllerBase
{
	private CharacterListItemUIController m_heroItemCtrl;

	public Action<int> ActionOnHeroItemClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemDummy;

	[AutoBind("./TextGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_staticValue;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroItemCtrl = PeakArenaSeasonDataUtils.CreateCharacterListItemCtrl(m_heroItemDummy);
	}

	public void UpdateInfo(PeakArenaCharacterSeasonInfo p1, PeakArenaStaticsQueryType p2)
	{
		if (p1 == null)
		{
			m_mainState.SetToUIStateExtra("None");
			return;
		}
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p1.CharId);
		if (staticActor == null)
		{
			staticActor = PeakArenaSeasonDataUtils.GetPeakArenaPublicBoxStaticActorWithPast(p1.CharId) as StaticActor;
		}
		m_heroItemCtrl.Initialize(new CharacterShowInfo(staticActor as StaticActor), -1, CharacterListItemUIController.CharacterListItemType.PVPSeasonData);
		m_heroItemCtrl.EventOnHeroItemClick = OnHeroItemClick;
		int num = p1._0024FKb(p2);
		m_staticValue.SetTextSafely(num);
		m_mainState.SetToUIStateExtra((num > 0) ? "Common" : "None");
	}

	private void OnHeroItemClick(CharacterListItemUIController p1)
	{
		ActionOnHeroItemClick?.Invoke(p1.ShowInfo.m_confInfo.ID);
	}
}
