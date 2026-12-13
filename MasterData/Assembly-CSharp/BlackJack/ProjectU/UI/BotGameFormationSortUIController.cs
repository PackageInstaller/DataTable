using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BotGameFormationSortUIController : UIControllerBase
{
	private List<int> m_actorIdList = new List<int>();

	private Dictionary<int, CharacterListItemUIController> m_heroItemDic = new Dictionary<int, CharacterListItemUIController>();

	private GameObjectPool<CharacterListItemUIController> m_heroItemPool = new GameObjectPool<CharacterListItemUIController>();

	private List<GameObject> m_numObjList = new List<GameObject>();

	private List<Vector3> m_numPosList = new List<Vector3>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/SelectScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemRoot;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBgButton;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmButton;

	[AutoBind("./Detail/Num", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_numRoot;

	public event Action<int> EventOnHeroItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterItemResPath), m_heroItemRoot.transform);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(gameObject);
		GameObjectUtility.AddControllerToGameObject<CharacterListItemUIController>(gameObject);
		m_heroItemPool.Setup(gameObject.gameObject, m_heroItemRoot);
		gameObject.SetActiveSafely(_1: false);
		m_numObjList.Clear();
		m_numPosList.Clear();
		foreach (GameObject child in m_numRoot.GetChildren())
		{
			m_numObjList.Add(child);
			m_numPosList.Add(child.transform.localPosition);
			child.SetActiveSafely(_1: false);
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void InitPanel(List<int> _1)
	{
		m_heroItemPool.Deactive();
		m_heroItemDic.Clear();
		m_actorIdList.Clear();
		for (int i = 0; i < _1.Count; i++)
		{
			if (_1.get_Item(i) == 0)
			{
				continue;
			}
			CharacterShowInfo characterShowInfo = ((GameStaticVar.gamePlayer._0024ahD(_1.get_Item(i)) is StaticActor staticActor) ? new CharacterShowInfo(staticActor) : null);
			if (characterShowInfo != null)
			{
				m_actorIdList.Add(_1.get_Item(i));
				bool _2 = false;
				CharacterListItemUIController characterListItemUIController = m_heroItemPool.Allocate(out _2);
				if (_2)
				{
					characterListItemUIController.BindFields();
					characterListItemUIController.Init();
					characterListItemUIController.EventOnHeroItemClick = (Action<CharacterListItemUIController>)Delegate.Combine(characterListItemUIController.EventOnHeroItemClick, new Action<CharacterListItemUIController>(OnHeroItemClick));
				}
				characterListItemUIController.Initialize(characterShowInfo, i, CharacterListItemUIController.CharacterListItemType.CharacterChg);
				characterListItemUIController.SetCollectionActive(_1: false);
				m_heroItemDic.set_Item(_1.get_Item(i), characterListItemUIController);
			}
		}
	}

	public void UpdatePanel(Dictionary<int, int> _1)
	{
		foreach (GameObject numObj in m_numObjList)
		{
			numObj.SetActiveSafely(_1: false);
		}
		foreach (CharacterListItemUIController value in m_heroItemDic.Values)
		{
			value.SetSelectIndex(_1: false);
		}
		foreach (KeyValuePair<int, int> item in _1)
		{
			if (m_heroItemDic.ContainsKey(item.Value))
			{
				m_heroItemDic.get_Item(item.Value).SetSelectIndex(_1: true);
				GameObject valueSafely = m_numObjList.GetValueSafely(item.Key);
				if (valueSafely != null)
				{
					valueSafely.SetActiveSafely(_1: true);
					valueSafely.transform.localPosition = m_numPosList.GetValueSafely(m_actorIdList.IndexOf(item.Value));
				}
			}
		}
	}

	private void OnHeroItemClick(CharacterListItemUIController _1)
	{
		if (EventOnHeroItemClick != null)
		{
			EventOnHeroItemClick(_1.ShowInfo.m_confInfo.ID);
		}
	}
}
