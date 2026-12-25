using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GuildBuildTeamHeroItemUIController : UIControllerBase
{
	private enum GuildBuildTeamHeroItemType
	{
		Normal,
		Add,
		Lock
	}

	public Action<GuildBuildTeamHeroItemUIController> EventOnHeroItemClick;

	public Action<GuildBuildTeamHeroItemUIController> EventOnAddItemClick;

	public Action<GuildBuildTeamHeroItemUIController> EventOnLockItemClick;

	public Action<GuildBuildTeamHeroItemUIController> EventOnHeroCheckClick;

	public GuildBuildTeamUITask.GuildBuildTeamHeroUIData m_data;

	private GuildBuildTeamHeroItemType m_currType;

	private CharacterListItemUIController charItemUIController;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_heroItemCommonUIStateController;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_heroItemButtonEx;

	[AutoBind("./HeroItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemGameObject;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_heroItemButtonEx", OnHeroItemButtonClick);
		GameObject p = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterItemResPath), m_heroItemGameObject.transform);
		charItemUIController = GameObjectUtility.AddControllerToGameObject<CharacterListItemUIController>(p);
		charItemUIController.EventOnHeroItemClick = (CharacterListItemUIController characterListItemUIController2) =>
		{
			if (EventOnHeroItemClick != null)
			{
				EventOnHeroItemClick(this);
			}
		};
		CharacterListItemUIController characterListItemUIController = charItemUIController;
		characterListItemUIController.EventOnCheckBtnClick = (Action<CharacterListItemUIController>)Delegate.Combine(characterListItemUIController.EventOnCheckBtnClick, (Action<CharacterListItemUIController>)((CharacterListItemUIController characterListItemUIController2) =>
		{
			if (EventOnHeroCheckClick != null)
			{
				EventOnHeroCheckClick(this);
			}
		}));
		charItemUIController.SetCheckBtnActive(p1: true);
	}

	public void UpdateView(GuildBuildTeamUITask.GuildBuildTeamHeroUIData p1)
	{
		m_data = p1;
		m_currType = GuildBuildTeamHeroItemType.Normal;
		UpdateState();
		CharacterShowInfo p2 = new CharacterShowInfo(p1.sActor, p2: true);
		charItemUIController.Initialize(p2, 0, CharacterListItemUIController.CharacterListItemType.MonterRiver);
	}

	public void UpdateAdd()
	{
		m_currType = GuildBuildTeamHeroItemType.Add;
		UpdateState();
	}

	public void UpdateLock()
	{
		m_currType = GuildBuildTeamHeroItemType.Lock;
		UpdateState();
	}

	private void UpdateState()
	{
		switch (m_currType)
		{
		case GuildBuildTeamHeroItemType.Normal:
			m_heroItemCommonUIStateController.SetToUIStateExtra("Normal");
			break;
		case GuildBuildTeamHeroItemType.Add:
			m_heroItemCommonUIStateController.SetToUIStateExtra("Add");
			break;
		case GuildBuildTeamHeroItemType.Lock:
			m_heroItemCommonUIStateController.SetToUIStateExtra("Lock");
			break;
		}
	}

	private void OnHeroItemButtonClick(UIControllerBase p1)
	{
		switch (m_currType)
		{
		case GuildBuildTeamHeroItemType.Normal:
			if (EventOnHeroItemClick != null)
			{
				EventOnHeroItemClick(this);
			}
			break;
		case GuildBuildTeamHeroItemType.Add:
			if (EventOnAddItemClick != null)
			{
				EventOnAddItemClick(this);
			}
			break;
		case GuildBuildTeamHeroItemType.Lock:
			if (EventOnLockItemClick != null)
			{
				EventOnLockItemClick(this);
			}
			break;
		}
	}
}
