using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorHeroListUI : UIControllerBase
{
	public int m_selectedCharId;

	private readonly List<StaticActor> m_actorList = new List<StaticActor>(128);

	private Dictionary<int, CharacterShowInfo> m_showInfoDic = new Dictionary<int, CharacterShowInfo>();

	private List<GameObject> m_activeItemList = new List<GameObject>();

	private EquipSeparatorData m_equipData;

	[AutoBind("./HeroLoopscrollview", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollview;

	[AutoBind("./HeroLoopscrollview/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./HeroLoopscrollview", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_heroObjectPool;

	public event Action<StaticActor> EventOnClcikHeroItem;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_scrollview.prefabPoolName = "MissonItem";
		m_scrollview.content = m_content.GetComponent<RectTransform>();
		PoolInfo poolInfoByName = m_heroObjectPool.GetPoolInfoByName(m_scrollview.prefabPoolName);
		poolInfoByName.prefab = AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterItemResPath);
		poolInfoByName.poolSize = 30;
		m_heroObjectPool.EventOnPoolObjectCreated += OnCreateActorObject;
		m_heroObjectPool.CreatePools();
	}

	public void UpdateView(bool _1, IEnumerable<IStaticActor> _1 = null, int _1 = 0)
	{
		m_showInfoDic.Clear();
		FillActorList(_1);
		int count = m_actorList.Count;
		m_scrollview.totalCount = count;
		m_selectedCharId = _1;
		if (_1 != 0)
		{
			int num = 0;
			for (int i = 0; i < m_actorList.Count; i++)
			{
				if (m_actorList.get_Item(i)._0024MIC() == _1)
				{
					num = i;
					break;
				}
			}
			m_scrollview.RefillCells(num / 4 * 4, _1);
		}
		else
		{
			m_scrollview.RefillCells((!_1) ? m_scrollview.StartItemIndex : 0, _1);
		}
	}

	public void SetEquipSeparatorData(EquipSeparatorData _1)
	{
		m_equipData = _1;
	}

	public void SetSelectUI(int _1)
	{
		m_selectedCharId = _1;
		m_scrollview.GetActiveGameObjectListInContext(m_activeItemList);
		foreach (GameObject activeItem in m_activeItemList)
		{
			CharacterListItemUIController component = activeItem.GetComponent<CharacterListItemUIController>();
			if ((bool)component)
			{
				component.SetSelect(component.ShowInfo.m_info._0024MIC() == _1);
			}
		}
	}

	private void OnCreateActorObject(string _1, GameObject _1)
	{
		CharacterListItemUIController component = _1.transform.GetComponent<CharacterListItemUIController>();
		if ((bool)component)
		{
			UnityEngine.Object.Destroy(component);
		}
		component = GameObjectUtility.AddControllerToGameObject<CharacterListItemUIController>(_1);
		component.Init();
		component.RegisterItemClickEvent(OnClickActorItem);
		component.RegisterItemNeedFillEvent(OnFillActorItem);
		component.transform.localScale = Vector3.one;
		component.transform.SetPositionZ(0f);
	}

	private void OnClickActorItem(UIControllerBase _1)
	{
		CharacterListItemUIController characterListItemUIController = _1 as CharacterListItemUIController;
		if (!(characterListItemUIController == null))
		{
			StaticActor info = characterListItemUIController.ShowInfo.m_info;
			if (EventOnClcikHeroItem != null)
			{
				EventOnClcikHeroItem(info);
			}
		}
	}

	private void OnFillActorItem(UIControllerBase _1)
	{
		CharacterListItemUIController characterListItemUIController = _1 as CharacterListItemUIController;
		if (characterListItemUIController == null)
		{
			return;
		}
		int num = characterListItemUIController.ItemIndex();
		if (num < m_actorList.Count)
		{
			StaticActor staticActor = m_actorList.get_Item(num);
			CharacterShowInfo showInfo = GetShowInfo(staticActor);
			characterListItemUIController.Initialize(showInfo, num, CharacterListItemUIController.CharacterListItemType.EquipSeparator);
			characterListItemUIController.SetIsChuanGongActor(staticActor._0024oLD() == StaticActorSourceFromType.ESKongFu);
			characterListItemUIController.SetIsSpecialActor(EquipSeparatorWrapper.IsSpecialChar(staticActor));
			characterListItemUIController.SetSelect(staticActor._0024MIC() == m_selectedCharId);
			characterListItemUIController.SetIsInPvpTeam(m_equipData.IsShowTeamFlag(staticActor._0024MIC()));
			characterListItemUIController.SetForbid(m_equipData.IsForbid(staticActor._0024MIC()));
			if (m_equipData.PvpTeamData != null)
			{
				characterListItemUIController.SetIsInSparePvpTeam(m_equipData.PvpTeamData.m_spareTeamList.Contains(staticActor._0024MIC()));
				EquipSeparatorType equipSeparatorType = Singleton<EquipSeparatorDataManager>.Instance.GetEquipSeparatorType();
				characterListItemUIController.SetIsLackEquipInPvpTeam(GameStaticVar.gamePlayer._0024qVd(equipSeparatorType, staticActor._0024MIC(), out var _, out var _, out var _));
			}
			else
			{
				characterListItemUIController.SetIsInSparePvpTeam(_1: false);
			}
		}
	}

	private CharacterShowInfo GetShowInfo(StaticActor _1)
	{
		if (!m_showInfoDic.TryGetValue(_1._0024MIC(), out var value))
		{
			value = new CharacterShowInfo(_1, _1: true);
			m_showInfoDic.Add(_1._0024MIC(), value);
		}
		return value;
	}

	private void FillActorList(IEnumerable<IStaticActor> _1)
	{
		if (_1 == null)
		{
			return;
		}
		m_actorList.Clear();
		foreach (IStaticActor item2 in _1)
		{
			if (item2 is StaticActor item)
			{
				m_actorList.Add(item);
			}
		}
	}
}
