using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TravelDispatchFoodSelectUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./BlockRaycastArea", AutoBindAttribute.InitState.Inactive, false)]
	public ButtonEx m_btnBg;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	[AutoBind("./BGImages/EmptyText", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_txtEmpty;

	[AutoBind("./ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_foodScrollRect;

	[AutoBind("./ScrollRect/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public VerticalLayoutGroup m_foodLayout;

	[AutoBind("./ScrollRect/ViewPort/Content/Item", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_prefabFoodCard;

	[AutoBind("./FakeDishArea", AutoBindAttribute.InitState.Inactive, false)]
	public Button m_btnFakeArea;

	[AutoBind("./FakeDishArea/clickRect", AutoBindAttribute.InitState.Inactive, false)]
	public ButtonEx m_prefabFakeCard;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public bool IsShow { get; private set; }

	public GameObjectPool<TravelDispatchFoodCard> CardPool { get; private set; }

	public GameObjectPool<TravelDispatchFoodTinyFakeCard> FakeCardPool { get; private set; }

	public event Action<TravelDispatchFoodCard> EventOnFoodCardClicked;

	public event Action<TravelDispatchFoodTinyFakeCard> EventOnFoodTinyFakeCardClicked;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		CardPool = new GameObjectPool<TravelDispatchFoodCard>();
		CardPool.Setup(m_prefabFoodCard, m_foodLayout.gameObject);
		FakeCardPool = new GameObjectPool<TravelDispatchFoodTinyFakeCard>();
		FakeCardPool.Setup(m_prefabFakeCard.gameObject, m_btnFakeArea.gameObject);
		SetButtonClickListener("m_btnBg", delegate
		{
			Hide();
		});
		SetButtonClickListener("m_btnClose", delegate
		{
			Hide();
		});
	}

	public void Show(float _1)
	{
		if (!IsShow)
		{
			transform.SetPositionY(_1);
			m_panelStateCtrl.SetToUIStateExtra("Show");
			m_btnBg.SetActiveSafely(_1: true);
			IsShow = true;
			List<ConfigDataHomeTravelFoodFixInfo> foodCfgsToShow = TravelUIUtility.GetFoodCfgsToShow();
			RefreshCards(foodCfgsToShow);
			RefreshFakeCards();
		}
	}

	public void Hide()
	{
		m_panelStateCtrl.SetToUIStateExtra("Close");
		m_btnBg.SetActiveSafely(_1: false);
		IsShow = false;
	}

	private void RefreshCards(List<ConfigDataHomeTravelFoodFixInfo> _1)
	{
		TravelDispatchUITask travelDispatchUITask = UIManager.Instance.FindUITaskWithName(typeof(TravelDispatchUITask).Name) as TravelDispatchUITask;
		m_txtEmpty.SetActiveSafely(_1.Count == 0);
		CardPool.Deactive();
		for (int i = 0; i < _1.Count; i++)
		{
			ConfigDataHomeTravelFoodFixInfo configDataHomeTravelFoodFixInfo = _1.get_Item(i);
			int foodId = configDataHomeTravelFoodFixInfo.ID;
			ConfigDataItemInfo foodItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(foodId);
			int bagAmount = m_playerContext.GamePlayer._0024MOd(foodId, ItemType.ItemType_HomeFood);
			int num = Enumerable.Count(travelDispatchUITask.m_allFoods, (int num3) => num3 == foodId);
			int num2 = Mathf.Max(0, bagAmount - num);
			TravelDispatchFoodCard travelDispatchFoodCard = CardPool.Allocate();
			travelDispatchFoodCard.SetFoodInfo(foodItemInfo, configDataHomeTravelFoodFixInfo, num2, bagAmount);
			travelDispatchFoodCard.SetCardClickListener((UIControllerBase uIControllerBase) =>
			{
				TravelUITask.Log($"clicked {foodId} {ConfigDataUtils._0024kGb(foodItemInfo.ItemNameStrKey)} {bagAmount}");
				if (EventOnFoodCardClicked != null)
				{
					EventOnFoodCardClicked(uIControllerBase as TravelDispatchFoodCard);
				}
			});
		}
	}

	private void RefreshFakeCards()
	{
		try
		{
			FakeCardPool.Deactive();
			UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(TravelDispatchUITask).Name);
			TravelDispatchUITask travelDispatchUITask = null;
			if (uITaskBase != null)
			{
				travelDispatchUITask = uITaskBase as TravelDispatchUITask;
			}
			if (travelDispatchUITask == null || travelDispatchUITask.m_detailUICtrl == null)
			{
				m_btnFakeArea.gameObject.SetActiveSafely(_1: false);
				return;
			}
			m_btnFakeArea.gameObject.SetActiveSafely(_1: true);
			m_btnFakeArea.transform.position = travelDispatchUITask.m_detailUICtrl.m_foodLayout.transform.position;
			(m_btnFakeArea.transform as RectTransform).sizeDelta = (travelDispatchUITask.m_detailUICtrl.m_foodLayout.transform as RectTransform).sizeDelta;
			(m_prefabFakeCard.transform as RectTransform).sizeDelta = (travelDispatchUITask.m_detailUICtrl.m_foodPrefab.transform as RectTransform).sizeDelta;
			for (int i = 0; i < travelDispatchUITask.m_detailUICtrl.m_detailFoodSlotItems.Count; i++)
			{
				TravelDispatchFoodTinyCard travelDispatchFoodTinyCard = travelDispatchUITask.m_detailUICtrl.m_detailFoodSlotItems.get_Item(i);
				TravelDispatchFoodTinyFakeCard travelDispatchFoodTinyFakeCard = FakeCardPool.Allocate();
				travelDispatchFoodTinyFakeCard.transform.position = travelDispatchFoodTinyCard.transform.position;
				travelDispatchFoodTinyFakeCard.m_slot = travelDispatchFoodTinyCard.m_slot;
				travelDispatchFoodTinyFakeCard.SetCardClickListener((UIControllerBase uIControllerBase) =>
				{
					if (EventOnFoodTinyFakeCardClicked != null)
					{
						EventOnFoodTinyFakeCardClicked(uIControllerBase as TravelDispatchFoodTinyFakeCard);
					}
				});
			}
		}
		catch (Exception ex)
		{
			TravelDispatchUITask.Log(ex.ToString());
		}
	}

	public TravelDispatchFoodCard FindCardById(int _1)
	{
		return CardPool.GetList().Find((TravelDispatchFoodCard travelDispatchFoodCard) => travelDispatchFoodCard.gameObject.activeSelf && travelDispatchFoodCard.m_foodId == _1);
	}
}
