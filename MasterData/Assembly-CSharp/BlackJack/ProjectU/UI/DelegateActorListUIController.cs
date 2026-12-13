using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DelegateActorListUIController : UIControllerBase
{
	[AutoBind("./HeroListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private LoopVerticalScrollRect m_scrollRect;

	[AutoBind("./SortButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_sortBtn;

	[AutoBind("./SortButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_sortText;

	[AutoBind("./CoverNoticImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_emptyObj;

	[AutoBind("./HeroListScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemProto;

	public Action<int, bool> actionOnHandleActorClick;

	public Func<int, bool, int> funcOnCalcActorConditionFit;

	public Action actionOnSortBtnClick;

	public Func<int, bool> funcOnSetRecommendState;

	public Action<List<int>> actionAfterSortByCondition;

	public bool m_isMissionOfCharacterFregment;

	public ESortType m_sortType;

	private List<int> m_selectActorIdList = new List<int>();

	private Dictionary<int, DelegateActorUIController> m_itemCtrlMap = new Dictionary<int, DelegateActorUIController>();

	private List<int> m_actorIdList = new List<int>();

	public List<int> SelectActorIdList => m_selectActorIdList;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_sortBtn.onClick.AddListener(OnSortBtnClicked);
		m_scrollRect.prefabPool.EventOnPoolObjectCreated += OnActorItemCreate;
		m_scrollRect.prefabPool.CreatePools();
		m_itemProto.SetActiveSafely(_1: false);
	}

	private void OnActorItemCreate(string _1, GameObject _1)
	{
		DelegateActorUIController delegateActorUIController = GameObjectUtility.AddControllerToGameObject<DelegateActorUIController>(_1);
		delegateActorUIController.Init(delegateActorUIController);
		delegateActorUIController.EventOnUIItemNeedFill = OnItemNeedFill;
	}

	private void OnItemNeedFill(UIControllerBase _1)
	{
		DelegateActorUIController delegateActorUIController = _1 as DelegateActorUIController;
		if (delegateActorUIController == null || delegateActorUIController.ItemIndex >= m_actorIdList.Count)
		{
			Debug.LogError("mentorCtrl == null || mentorCtrl.ItemIndex >= m_actorIdList.Count");
			return;
		}
		int num = m_actorIdList.get_Item(delegateActorUIController.ItemIndex);
		delegateActorUIController.UpdateView(num, m_isMissionOfCharacterFregment);
		delegateActorUIController.SetSelect(m_selectActorIdList.Contains(num));
		delegateActorUIController.actionOnClicked = OnActorItemClick;
		delegateActorUIController.ShowRecommendIcon(funcOnSetRecommendState?.Invoke(num) ?? false);
		m_itemCtrlMap.set_Item(num, delegateActorUIController);
	}

	private void OnActorItemClick(int _1)
	{
		if (actionOnHandleActorClick != null)
		{
			actionOnHandleActorClick(_1, m_selectActorIdList.Contains(_1));
		}
	}

	private void OnSortBtnClicked()
	{
		if (actionOnSortBtnClick != null)
		{
			actionOnSortBtnClick();
		}
		else
		{
			m_sortType++;
			if (m_sortType >= ESortType.Max)
			{
				m_sortType = ESortType.Condition;
			}
		}
		UpdateListInternal();
	}

	public void UpdateView(int _1, List<int> _1, List<int> _1)
	{
		m_isMissionOfCharacterFregment = DelegateUIUtility.IsMissionActorPiece(_1);
		m_actorIdList = _1;
		ClearSelectionState();
		if (_1 != null)
		{
			m_selectActorIdList.AddRange(_1);
		}
		UpdateListInternal();
	}

	public void UpdateView(List<int> _1)
	{
		m_isMissionOfCharacterFregment = false;
		m_actorIdList.Clear();
		m_actorIdList.AddRange(_1);
		ClearSelectionState();
		UpdateListInternal();
	}

	public void ClearSelectionState()
	{
		foreach (int selectActorId in m_selectActorIdList)
		{
			if (m_itemCtrlMap.ContainsKey(selectActorId))
			{
				m_itemCtrlMap.get_Item(selectActorId).SetSelect(_1: false);
			}
		}
		m_selectActorIdList.Clear();
	}

	public void SelectActor(int _1, bool _1)
	{
		if (_1)
		{
			if (!m_selectActorIdList.Contains(_1))
			{
				m_selectActorIdList.Add(_1);
			}
			if (m_itemCtrlMap.ContainsKey(_1))
			{
				m_itemCtrlMap.get_Item(_1).SetSelect(_1: true);
			}
		}
		else
		{
			m_selectActorIdList.Remove(_1);
			if (m_itemCtrlMap.ContainsKey(_1))
			{
				m_itemCtrlMap.get_Item(_1).SetSelect(_1: false);
			}
		}
	}

	public void UpdateListInternal()
	{
		m_itemCtrlMap.Clear();
		UpdateSort();
		m_scrollRect.totalCount = m_actorIdList.Count;
		m_scrollRect.RefillCells();
	}

	private void UpdateSort()
	{
		switch (m_sortType)
		{
		case ESortType.Quality:
			m_sortText.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Character_Rarity);
			m_actorIdList.Sort(OnSortByQuality);
			break;
		case ESortType.Condition:
			m_sortText.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Delegate_ConditionFit);
			m_actorIdList.Sort(OnSortByCondition);
			actionAfterSortByCondition?.Invoke(m_actorIdList);
			break;
		case ESortType.BattlePowerDown:
			m_sortText.SetTextSafely(ConfigDataUtils._0024KGb(StringTableId.StringTableId_Character_Power));
			m_actorIdList.Sort(OnSortByPowerDown);
			break;
		case ESortType.BattlePowerUp:
			m_sortText.SetTextSafely(ConfigDataUtils._0024KGb(StringTableId.StringTableId_Character_Power));
			m_actorIdList.Sort(OnSortByPowerUp);
			break;
		case ESortType.Max:
			break;
		}
	}

	private int OnSortByQuality(int _1, int _1)
	{
		GamePlayer obj = (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer as GamePlayer;
		IStaticActor staticActor = obj._0024ahD(_1);
		IStaticActor staticActor2 = obj._0024ahD(_1);
		if (m_isMissionOfCharacterFregment)
		{
			int num = staticActor._0024FbC();
			int num2 = staticActor2._0024FbC();
			if (num == 6 && num2 != 6)
			{
				return 1;
			}
			if (num != 6 && num2 == 6)
			{
				return -1;
			}
		}
		int num3 = (int)staticActor2._0024IbC();
		if (CharacterUtil.IsURLCollectionChr(_1))
		{
			num3++;
		}
		int num4 = (int)staticActor._0024IbC();
		if (CharacterUtil.IsURLCollectionChr(_1))
		{
			num4++;
		}
		int num5 = num3.CompareTo(num4);
		if (num5 == 0)
		{
			num5 = _1.CompareTo(_1);
		}
		return num5;
	}

	private int OnSortByCondition(int _1, int _1)
	{
		IStaticActor staticActor = null;
		IStaticActor staticActor2 = null;
		if (m_isMissionOfCharacterFregment)
		{
			staticActor = GameStaticVar.gamePlayer._0024ahD(_1);
			staticActor2 = GameStaticVar.gamePlayer._0024ahD(_1);
			int num = staticActor._0024FbC();
			int num2 = staticActor2._0024FbC();
			if (num == 6 && num2 != 6)
			{
				return 1;
			}
			if (num != 6 && num2 == 6)
			{
				return -1;
			}
		}
		int value = funcOnCalcActorConditionFit(_1, arg2: false);
		int num3 = funcOnCalcActorConditionFit(_1, arg2: false).CompareTo(value);
		if (num3 == 0)
		{
			int value2 = funcOnCalcActorConditionFit(_1, arg2: true);
			num3 = funcOnCalcActorConditionFit(_1, arg2: true).CompareTo(value2);
			if (num3 == 0)
			{
				IStaticActor staticActor3 = ((staticActor != null) ? staticActor : GameStaticVar.gamePlayer._0024ahD(_1));
				num3 = ((staticActor2 != null) ? staticActor2 : GameStaticVar.gamePlayer._0024ahD(_1))._0024GfC().CompareTo(staticActor3._0024GfC());
				if (num3 == 0)
				{
					num3 = _1.CompareTo(_1);
				}
			}
		}
		return num3;
	}

	private int OnSortByPowerUp(int _1, int _1)
	{
		if (!(PlayerContextBase.GetInstance() is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		IStaticActor staticActor = projectUPlayerContext.GamePlayer._0024ahD(_1);
		IStaticActor staticActor2 = projectUPlayerContext.GamePlayer._0024ahD(_1);
		int num = staticActor?._0024GfC() ?? 0;
		return (staticActor2?._0024GfC() ?? 0) - num;
	}

	private int OnSortByPowerDown(int _1, int _1)
	{
		if (!(PlayerContextBase.GetInstance() is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		IStaticActor staticActor = projectUPlayerContext.GamePlayer._0024ahD(_1);
		IStaticActor staticActor2 = projectUPlayerContext.GamePlayer._0024ahD(_1);
		int num = staticActor?._0024GfC() ?? 0;
		int num2 = staticActor2?._0024GfC() ?? 0;
		return num - num2;
	}
}
