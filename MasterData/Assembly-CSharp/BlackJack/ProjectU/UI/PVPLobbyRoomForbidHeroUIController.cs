using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyRoomForbidHeroUIController : ScrollItemBaseUIController
{
	private int m_heroId;

	private CharacterShowInfo m_showInfo;

	public Action<int> EventOnHeroDelete;

	public Action EventOnHeroAdd;

	public CharacterListItemUIController m_actorCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_heroStateCtrl;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_heroItemDummy;

	[AutoBind("./None", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_addBtn;

	[AutoBind("./ForbiddenTip/DeleteButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_deleteBtn;

	public void Init(GameObject _1)
	{
		Init(this, _1: false);
		m_deleteBtn.OnClick.AddListener(OnDeleteBtnClick);
		m_addBtn.OnClick.AddListener(OnAddBtnClick);
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(_1, m_heroItemDummy);
		m_actorCtrl = GameObjectUtility.AddControllerToGameObject<CharacterListItemUIController>(gameObject);
	}

	public void UpdateView(int _1)
	{
		if (m_heroId != _1)
		{
			m_showInfo = null;
			if (_1 > 0)
			{
				ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(_1);
				m_showInfo = new CharacterShowInfo(configDataCharacterStarGrowInfo);
			}
		}
		m_heroId = _1;
		m_heroStateCtrl.SetToUIStateExtra((_1 > 0) ? "Normal" : "None");
		m_deleteBtn.gameObject.SetActive(PVPLobbyRoomUtil.IsHost());
		if (m_showInfo != null)
		{
			m_actorCtrl.Initialize(m_showInfo, ItemIndex, CharacterListItemUIController.CharacterListItemType.Cfg);
			m_actorCtrl.SetLevelAndStarGroup(_1: false);
		}
	}

	private void OnDeleteBtnClick()
	{
		if (EventOnHeroDelete != null)
		{
			EventOnHeroDelete(m_heroId);
		}
	}

	private void OnAddBtnClick()
	{
		if (EventOnHeroAdd != null)
		{
			EventOnHeroAdd();
		}
	}
}
