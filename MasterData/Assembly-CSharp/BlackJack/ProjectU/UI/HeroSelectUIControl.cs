using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HeroSelectUIControl : UIControllerBase
{
	public int m_isAscend = 1;

	private readonly List<CharacterShowInfo> m_HeroList = new List<CharacterShowInfo>();

	public List<int> m_curChrIds;

	public int m_maxSel;

	public CharacterSortType m_characterSortType;

	public Action EventOnReturn;

	private const string PoolName = "HeroItem";

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBGButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./Detail/SelectScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_listContent;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnConfirm;

	[AutoBind("./Detail/SelectScrollView/Viewport", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemRoot;

	[AutoBind("./Detail/SelectScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./Detail/SelectScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopScrollRect m_scrollRect;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public UIProcess CreateShowUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_commonUIState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void Show(List<int> _1, int _1 = -1)
	{
		m_HeroList.Clear();
		foreach (IStaticActor item2 in (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024QmD())
		{
			if (ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(item2._0024MIC()) != null)
			{
				CharacterShowInfo item = new CharacterShowInfo(item2 as StaticActor);
				m_HeroList.Add(item);
			}
		}
		m_characterSortType = CharacterSortType.Lv;
		m_curChrIds = _1;
		m_maxSel = ((_1 > 0) ? _1 : _1.Count);
		UpdateView();
	}

	public void UpdateView()
	{
		m_HeroList.Sort(HeroListItemCompare);
		UpdateListGroup();
	}

	public void UpdateListGroup(bool _1 = true)
	{
		m_scrollRect.totalCount = m_HeroList.Count;
		m_scrollRect.RefillCells((!_1) ? m_scrollRect.StartItemIndex : 0, _1);
	}

	public static int CompareBool(bool _1, bool _1)
	{
		if (_1)
		{
			if (!_1)
			{
				return -1;
			}
		}
		else if (_1 && !_1)
		{
			return 1;
		}
		return 0;
	}

	private int HeroListItemCompare(CharacterShowInfo _1, CharacterShowInfo _1)
	{
		int num = CompareBool(m_curChrIds.Contains(_1.m_info._0024MIC()), m_curChrIds.Contains(_1.m_info._0024MIC()));
		if (num != 0)
		{
			return num;
		}
		int num2 = 0;
		int num3 = (_1.m_confInfo.InitStar - _1.m_confInfo.InitStar) * m_isAscend;
		int num4 = 0;
		int num5 = _1.m_confInfo.Rarity - _1.m_confInfo.Rarity;
		num5 *= m_isAscend;
		int num6 = _1.m_confInfo.ID - _1.m_confInfo.ID;
		num6 *= m_isAscend;
		if (_1.m_info != null && _1.m_info != null)
		{
			num2 = _1.m_info._0024bFC() - _1.m_info._0024bFC();
			num2 *= m_isAscend;
			num3 = _1.m_info._0024BFC() - _1.m_info._0024BFC();
			num3 *= m_isAscend;
			IStaticActor staticActor = m_playerContext.GamePlayer._0024qmD(_1.m_info._0024MIC());
			IStaticActor staticActor2 = m_playerContext.GamePlayer._0024qmD(_1.m_info._0024MIC());
			num4 = (staticActor2._0024dJC() - staticActor._0024dJC()) * m_isAscend;
			int num7 = (int)staticActor._0024EFC();
			int num8 = (int)staticActor2._0024EFC();
			if (CharacterUtil.IsURLCollectionChr(staticActor._0024MIC()))
			{
				num7++;
			}
			if (CharacterUtil.IsURLCollectionChr(staticActor2._0024MIC()))
			{
				num8++;
			}
			num5 = num8 - num7;
			num5 *= m_isAscend;
		}
		switch (m_characterSortType)
		{
		case CharacterSortType.Lv:
			if (num2 != 0)
			{
				return num2;
			}
			if (num3 != 0)
			{
				return num3;
			}
			if (num5 != 0)
			{
				return num5;
			}
			if (num4 != 0)
			{
				return num4;
			}
			if (num6 != 0)
			{
				return num6;
			}
			break;
		case CharacterSortType.StarLv:
			if (num3 != 0)
			{
				return num3;
			}
			if (num2 != 0)
			{
				return num2;
			}
			if (num5 != 0)
			{
				return num5;
			}
			if (num4 != 0)
			{
				return num4;
			}
			if (num6 != 0)
			{
				return num6;
			}
			break;
		case CharacterSortType.Rarity:
			if (num5 != 0)
			{
				return num5;
			}
			if (num2 != 0)
			{
				return num2;
			}
			if (num3 != 0)
			{
				return num3;
			}
			if (num4 != 0)
			{
				return num4;
			}
			if (num6 != 0)
			{
				return num6;
			}
			break;
		case CharacterSortType.Power:
			if (num4 != 0)
			{
				return num4;
			}
			if (num2 != 0)
			{
				return num2;
			}
			if (num3 != 0)
			{
				return num3;
			}
			if (num5 != 0)
			{
				return num5;
			}
			if (num6 != 0)
			{
				return num6;
			}
			break;
		}
		if (num2 != 0)
		{
			return num2;
		}
		if (num3 != 0)
		{
			return num3;
		}
		if (num5 != 0)
		{
			return num5;
		}
		return _1.m_confInfo.ID - _1.m_confInfo.ID;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterItemResPath), m_heroItemRoot.transform);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(gameObject);
		GameObjectUtility.AddControllerToGameObject<CharacterListItemUIController>(gameObject);
		gameObject.SetActiveSafely(_1: false);
		m_easyObjectPool.GetPoolInfoByName("HeroItem").prefab = gameObject;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		m_btnConfirm.AddClickListener(OnConfirm);
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!("HeroItem" != _1))
		{
			CharacterListItemUIController component = _1.GetComponent<CharacterListItemUIController>();
			component.BindFields();
			component.Init();
			component.RegisterItemNeedFillEvent(OnRewardItemFill);
			component.EventOnHeroItemClick = (Action<CharacterListItemUIController>)Delegate.Combine(component.EventOnHeroItemClick, new Action<CharacterListItemUIController>(HeroIconClick));
		}
	}

	private void OnRewardItemFill(UIControllerBase _1)
	{
		CharacterListItemUIController characterListItemUIController = _1 as CharacterListItemUIController;
		if (!(characterListItemUIController == null))
		{
			int itemIndex = characterListItemUIController.ScrollItemCtrl.ItemIndex;
			characterListItemUIController.Initialize(m_HeroList.get_Item(itemIndex), itemIndex);
			int selectIndex = m_curChrIds.IndexOf(characterListItemUIController.ShowInfo.m_info._0024MIC());
			characterListItemUIController.SetSelectIndex(selectIndex);
			characterListItemUIController.SetCollectionActive(_1: false);
		}
	}

	public void OnSelectChar(int _1)
	{
		int num = m_curChrIds.IndexOf(_1);
		if (num >= 0)
		{
			m_curChrIds.set_Item(num, 0);
			return;
		}
		num = m_curChrIds.IndexOf(0);
		if (num >= 0)
		{
			m_curChrIds.set_Item(num, _1);
		}
		else if (m_curChrIds.Count < m_maxSel)
		{
			m_curChrIds.Add(_1);
		}
	}

	private void HeroIconClick(CharacterListItemUIController _1)
	{
		OnSelectChar(_1.ShowInfo.m_confInfo.ID);
		UpdateListGroup(_1: false);
	}

	public void OnConfirm()
	{
		if (EventOnReturn != null)
		{
			EventOnReturn();
		}
	}
}
