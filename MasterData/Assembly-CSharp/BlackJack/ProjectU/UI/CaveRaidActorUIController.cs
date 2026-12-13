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
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>(ConstDefine.m_characterItemResPath), m_attachRoot.transform);
		m_actorCtrl = GameObjectUtility.AddControllerToGameObject<CharacterListItemUIController>(gameObject);
		CharacterListItemUIController actorCtrl = m_actorCtrl;
		actorCtrl.EventOnHeroItemClick = (Action<CharacterListItemUIController>)Delegate.Combine(actorCtrl.EventOnHeroItemClick, new Action<CharacterListItemUIController>(OnActorItemClick));
	}

	public void UpdateView(int _1)
	{
		m_actorId = _1;
		CharacterShowInfo characterShowInfo = new CharacterShowInfo(GameStaticVar.gamePlayer._0024qmD(_1) as StaticActor);
		m_actorCtrl.Initialize(characterShowInfo, 0, CharacterListItemUIController.CharacterListItemType.MonterRiver);
	}

	public void SetSelect(bool _1)
	{
		m_actorCtrl.SetSelect(_1);
	}

	public void SetState(EState _1, bool _1 = false, bool _1 = true, Action<bool> _1 = null)
	{
		m_state = _1;
		m_mainStateCtrl.SetToUIStateExtra(GetStateName(_1), _1, _1, _1);
	}

	private void OnActorItemClick(CharacterListItemUIController _1)
	{
		if (actionOnClicked != null)
		{
			actionOnClicked(this);
		}
	}

	private string GetStateName(EState _1)
	{
		return _1 switch
		{
			EState.Normal => "Normal", 
			EState.Dead => "Dead", 
			EState.Done => "Done", 
			_ => string.Empty, 
		};
	}
}
