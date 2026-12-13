using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueEnterRelicsSelectUIController : UIControllerBase
{
	private List<int> m_allRefinerIds = new List<int>();

	private List<int> m_allRelicIds = new List<int>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Root/SetOffButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_startBtn;

	[AutoBind("./Root/SetOffButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_startBtnState;

	[AutoBind("./Root/MiddleGroup/refiner/HeroScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopHorizontalScrollRect m_refinerScroll;

	[AutoBind("./Root/MiddleGroup/refiner/HeroScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_refinerPool;

	[AutoBind("./Root/MiddleGroup/refiner/HeroScrollView/HeroGroup", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_refinerPrefab;

	[AutoBind("./Root/MiddleGroup/Relic/RelicScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopHorizontalScrollRect m_relicScroll;

	[AutoBind("./Root/MiddleGroup/Relic/RelicScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_relicPool;

	[AutoBind("./Root/MiddleGroup/Relic/RelicScrollView/ItemGroup", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_relicPrefab;

	public int SelectRefinerId { get; private set; }

	public int SelectRelicId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_refinerPool.CreatePools();
		m_relicPool.CreatePools();
		m_refinerPool.EventOnPoolObjectCreated += OnRefinerPoolObjectCreate;
		m_relicPool.EventOnPoolObjectCreated += OnRelicPoolObjectCreate;
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanelInfo(bool _1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		ConfigDataXiyouGameInfo configDataXiyouGameInfo = ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(XiYouRogueEnterUIUtil.GameId);
		if (gamePlayer != null && configDataXiyouGameInfo != null)
		{
			gamePlayer._0024Lae(XiYouRogueEnterUIUtil.GameId);
			m_allRefinerIds.Clear();
			m_allRefinerIds.AddRange(configDataXiyouGameInfo.AllMonsterRefinerIdList);
			m_allRelicIds.Clear();
			m_allRelicIds.AddRange(configDataXiyouGameInfo.AllRelicIdList);
			m_allRefinerIds.Sort(RefinerSortFun);
			m_allRelicIds.Sort(RelicSortFun);
			_ = m_refinerScroll.horizontalNormalizedPosition;
			int startItemIndex = m_refinerScroll.StartItemIndex;
			startItemIndex = Mathf.Clamp(startItemIndex, 0, m_allRefinerIds.Count - 1);
			UpdateScroll(m_refinerScroll, startItemIndex, m_allRefinerIds.Count);
			_ = m_relicScroll.horizontalNormalizedPosition;
			int startItemIndex2 = m_relicScroll.StartItemIndex;
			startItemIndex2 = Mathf.Clamp(startItemIndex2, 0, m_allRelicIds.Count - 1);
			UpdateScroll(m_relicScroll, startItemIndex2, m_allRelicIds.Count);
			UpdateStartBtnState();
		}
	}

	public static bool IsRelicUnlock(int _1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		ConfigDataXiyouGameInfo configDataXiyouGameInfo = ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(XiYouRogueEnterUIUtil.GameId);
		if (gamePlayer == null || configDataXiyouGameInfo == null)
		{
			return false;
		}
		return gamePlayer._0024nae(XiYouRogueEnterUIUtil.GameId).Contains(_1);
	}

	public static bool IsRefinerUnlock(int _1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		ConfigDataXiyouGameInfo configDataXiyouGameInfo = ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(XiYouRogueEnterUIUtil.GameId);
		if (gamePlayer == null || configDataXiyouGameInfo == null)
		{
			return false;
		}
		return gamePlayer._0024Mae(XiYouRogueEnterUIUtil.GameId).Contains(_1);
	}

	private void UpdateScroll(LoopHorizontalScrollRect _1, int _1, int _1)
	{
		_1.enabled = true;
		float horizontalNormalizedPosition = _1.horizontalNormalizedPosition;
		_1.totalCount = _1;
		_1.RefillCells(_1);
		_1.horizontalNormalizedPosition = ((_1 == 0) ? 0f : horizontalNormalizedPosition);
		for (int i = 0; i < 5; i++)
		{
			_1.horizontalNormalizedPosition = _1.horizontalNormalizedPosition;
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(_1.content);
		float x = _1.GetComponent<RectTransform>().rect.size.x;
		float x2 = _1.content.rect.size.x;
		if (x2 < x)
		{
			_1.enabled = false;
			_1.content.anchoredPosition = new Vector2((x - x2) / 2f, _1.content.anchoredPosition.y);
		}
	}

	private int RefinerSortFun(int _1, int _1)
	{
		bool flag = IsRefinerUnlock(_1);
		bool flag2 = IsRefinerUnlock(_1);
		if (flag != flag2)
		{
			if (!flag)
			{
				return 1;
			}
			return -1;
		}
		return _1 - _1;
	}

	private int RelicSortFun(int _1, int _1)
	{
		bool flag = IsRelicUnlock(_1);
		bool flag2 = IsRelicUnlock(_1);
		if (flag != flag2)
		{
			if (!flag)
			{
				return 1;
			}
			return -1;
		}
		return _1 - _1;
	}

	private void OnRefinerPoolObjectCreate(string _1, GameObject _1)
	{
		XiYouRogueEnterRefinerItemUIController xiYouRogueEnterRefinerItemUIController = GameObjectUtility.AddControllerToGameObject<XiYouRogueEnterRefinerItemUIController>(_1);
		xiYouRogueEnterRefinerItemUIController.Init(xiYouRogueEnterRefinerItemUIController);
		xiYouRogueEnterRefinerItemUIController.EventOnUIItemClick = OnRefinerItemClick;
		xiYouRogueEnterRefinerItemUIController.EventOnUIItemNeedFill = OnRefinerItemFill;
	}

	private void OnRefinerItemClick(UIControllerBase _1)
	{
		XiYouRogueEnterRefinerItemUIController xiYouRogueEnterRefinerItemUIController = _1 as XiYouRogueEnterRefinerItemUIController;
		if (!IsRefinerUnlock(xiYouRogueEnterRefinerItemUIController.RefinerId))
		{
			return;
		}
		if (SelectRefinerId == xiYouRogueEnterRefinerItemUIController.RefinerId)
		{
			SelectRefinerId = 0;
		}
		else
		{
			SelectRefinerId = xiYouRogueEnterRefinerItemUIController.RefinerId;
		}
		for (int i = 0; i < m_refinerScroll.content.childCount; i++)
		{
			XiYouRogueEnterRefinerItemUIController component = m_refinerScroll.content.GetChild(i).GetComponent<XiYouRogueEnterRefinerItemUIController>();
			if (null != component)
			{
				component.UpdateSelect(SelectRefinerId);
			}
		}
		UpdateStartBtnState();
	}

	private void OnRefinerItemFill(UIControllerBase _1)
	{
		XiYouRogueEnterRefinerItemUIController xiYouRogueEnterRefinerItemUIController = _1 as XiYouRogueEnterRefinerItemUIController;
		xiYouRogueEnterRefinerItemUIController.UpdateView(m_allRefinerIds.get_Item(xiYouRogueEnterRefinerItemUIController.ItemIndex));
		xiYouRogueEnterRefinerItemUIController.UpdateSelect(SelectRefinerId);
	}

	private void OnRelicPoolObjectCreate(string _1, GameObject _1)
	{
		XiYouRogueEnterRelicItemUIController xiYouRogueEnterRelicItemUIController = GameObjectUtility.AddControllerToGameObject<XiYouRogueEnterRelicItemUIController>(_1);
		xiYouRogueEnterRelicItemUIController.Init(xiYouRogueEnterRelicItemUIController);
		xiYouRogueEnterRelicItemUIController.EventOnUIItemClick = OnRelicItemClick;
		xiYouRogueEnterRelicItemUIController.EventOnUIItemNeedFill = OnRelicItemFill;
	}

	private void OnRelicItemClick(UIControllerBase _1)
	{
		XiYouRogueEnterRelicItemUIController xiYouRogueEnterRelicItemUIController = _1 as XiYouRogueEnterRelicItemUIController;
		if (!IsRelicUnlock(xiYouRogueEnterRelicItemUIController.RelicId))
		{
			return;
		}
		if (SelectRelicId == xiYouRogueEnterRelicItemUIController.RelicId)
		{
			SelectRelicId = 0;
		}
		else
		{
			SelectRelicId = xiYouRogueEnterRelicItemUIController.RelicId;
		}
		for (int i = 0; i < m_relicScroll.content.childCount; i++)
		{
			XiYouRogueEnterRelicItemUIController component = m_relicScroll.content.GetChild(i).GetComponent<XiYouRogueEnterRelicItemUIController>();
			if (null != component)
			{
				component.UpdateSelect(SelectRelicId);
			}
		}
		UpdateStartBtnState();
	}

	private void OnRelicItemFill(UIControllerBase _1)
	{
		XiYouRogueEnterRelicItemUIController xiYouRogueEnterRelicItemUIController = _1 as XiYouRogueEnterRelicItemUIController;
		xiYouRogueEnterRelicItemUIController.UpdateView(m_allRelicIds.get_Item(xiYouRogueEnterRelicItemUIController.ItemIndex));
		xiYouRogueEnterRelicItemUIController.UpdateSelect(SelectRelicId);
	}

	private void UpdateStartBtnState()
	{
		bool flag = SelectRefinerId > 0 && SelectRelicId > 0;
		m_startBtnState.SetToUIStateExtra(flag ? "Common" : "Gray");
	}
}
