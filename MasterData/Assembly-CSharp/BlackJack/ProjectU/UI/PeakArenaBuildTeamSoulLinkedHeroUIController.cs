using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaBuildTeamSoulLinkedHeroUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroIcon;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroBgIcon;

	[AutoBind("./PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void FillInfo(int _1)
	{
		if (_1 == 0)
		{
			m_mainState.SetToUIStateExtra("Empty");
			return;
		}
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(Math.Abs(_1));
		UIUtility.SetSmallHeadIcon(m_heroIcon, m_heroBgIcon, staticActor._0024QeC());
		ActorSignCareerCtrl.SetInfo(staticActor as StaticActor, m_propertyDummy.transform);
		m_mainState.SetToUIStateExtra((_1 > 0) ? "Normal" : "Conflict");
	}
}
