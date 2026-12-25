using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CaveRaidActorUIController : ScrollItemBaseUIController
{
	public enum EState
	{
		Normal,
		Done,
		Dead
	}

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./AttachRoot", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_attachRoot;

	public Action<CaveRaidActorUIController> actionOnClicked;

	private CharacterListItemUIController m_actorCtrl;

	private int m_actorId;

	private EState m_state;

	public int actorId => m_actorId;

	public bool isSelected => m_actorCtrl.IsSelected;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject p = GameObjectInstanteUtil.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>(ConstDefine.m_characterItemResPath), m_attachRoot.transform);
		m_actorCtrl = GameObjectUtility.AddControllerToGameObject<CharacterListItemUIController>(p);
		CharacterListItemUIController actorCtrl = m_actorCtrl;
		actorCtrl.EventOnHeroItemClick = (Action<CharacterListItemUIController>)Delegate.Combine(actorCtrl.EventOnHeroItemClick, new Action<CharacterListItemUIController>(OnActorItemClick));
	}

	public void UpdateView(int p1)
	{
		m_actorId = p1;
		CharacterShowInfo p2 = new CharacterShowInfo(GameStaticVar.gamePlayer._0024snD(p1) as StaticActor);
		m_actorCtrl.Initialize(p2, 0, CharacterListItemUIController.CharacterListItemType.MonterRiver);
	}

	public void SetSelect(bool p1)
	{
		m_actorCtrl.SetSelect(p1);
	}

	public void SetState(EState p1, bool p2 = false, bool p3 = true, Action<bool> p4 = null)
	{
		m_state = p1;
		m_mainStateCtrl.SetToUIStateExtra(GetStateName(p1), p2, p3, p4);
	}

	private void OnActorItemClick(CharacterListItemUIController p1)
	{
		if (actionOnClicked != null)
		{
			actionOnClicked(this);
		}
	}

	private string GetStateName(EState p1)
	{
		return p1 switch
		{
			EState.Normal => "Normal", 
			EState.Dead => "Dead", 
			EState.Done => "Done", 
			_ => string.Empty, 
		};
	}
}
