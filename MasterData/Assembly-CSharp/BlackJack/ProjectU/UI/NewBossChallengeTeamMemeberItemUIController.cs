using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengeTeamMemeberItemUIController : UIControllerBase
{
	private CharacterShowInfo m_showInfo = new CharacterShowInfo();

	private StaticActor m_actor;

	private CharacterListItemUIController m_charItemUIController;

	public Action<StaticActor> EventOnHeroClick;

	public Action<StaticActor> EventOnHeroDetailClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./HeroItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemGameObject;

	[AutoBind("./CheckButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_checkBtn;

	private CharacterListItemUIController charItemUIController
	{
		get
		{
			if (null == m_charItemUIController)
			{
				GameObject p = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterItemResPath), m_heroItemGameObject.transform);
				m_charItemUIController = GameObjectUtility.AddControllerToGameObject<CharacterListItemUIController>(p);
				m_charItemUIController.EventOnHeroItemClick = (CharacterListItemUIController characterListItemUIController) =>
				{
					if (EventOnHeroClick != null && m_actor != null)
					{
						EventOnHeroClick(m_actor);
					}
				};
				m_charItemUIController.SetCheckBtnActive(p1: false);
			}
			return m_charItemUIController;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_checkBtn.OnClick.AddListener(() =>
		{
			if (EventOnHeroDetailClick != null && m_actor != null)
			{
				EventOnHeroDetailClick(m_actor);
			}
		});
	}

	public void UpdateView(StaticActor p1)
	{
		m_actor = p1;
		m_stateCtrl.SetToUIStateExtra((p1 != null) ? "Normal" : "Add");
		if (p1 != null)
		{
			m_showInfo._0024gTb(p1);
			charItemUIController.Initialize(m_showInfo, 0, CharacterListItemUIController.CharacterListItemType.MonterRiver);
		}
	}
}
